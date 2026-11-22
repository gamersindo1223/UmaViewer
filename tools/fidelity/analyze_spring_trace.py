"""Streaming CharacterSpringTrace v1 diagnostics, not playback replay or native/visual parity.

Run with python -I. Thresholds are explicit caller inputs; parent-relative TRS is only a
model-space proxy (v1 has no actor matrix, parent identity, shear, or scene identity).
"""
import argparse
from collections import Counter
from contextlib import ExitStack
import hashlib
import json
import math
from pathlib import Path
import sys

SCHEMA = "umaviewer-spring-trace/v1"
PHASES = "begin reset before-prepare after-prepare before-simulate integrate after-simulate late render".split()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def finite(value):
    try:
        return type(value) in (int, float) and math.isfinite(value)
    except OverflowError:
        return False


def decode(text):
    def pairs(items):
        result = {}
        for key, value in items:
            require(key not in result, "duplicate JSON key: " + key)
            result[key] = value
        return result
    def constant(value):
        raise ValueError("nonfinite JSON constant: " + value)
    def number(value):
        parsed = float(value)
        require(finite(parsed), "nonfinite JSON number: " + value)
        return parsed
    return json.loads(text, object_pairs_hook=pairs, parse_constant=constant, parse_float=number)


def vector(value, axes="xyz"):
    require(isinstance(value, dict) and all(finite(value.get(k)) for k in axes), "invalid/nonfinite vector")
    return tuple(value[k] for k in axes)


def unit(value):
    size = math.hypot(*value)
    require(finite(size) and size > 0, "invalid quaternion")
    return tuple(x / size for x in value)


def multiply(a, b):
    x, y, z, w = a
    X, Y, Z, W = b
    return (w*X+x*W+y*Z-z*Y, w*Y-x*Z+y*W+z*X, w*Z+x*Y-y*X+z*W, w*W-x*X-y*Y-z*Z)


def inverse(q):
    return (-q[0], -q[1], -q[2], q[3])


def angle(a, b):
    a, b = unit(a), unit(b)
    if a == b or a == tuple(-x for x in b):
        return 0.0
    q = multiply(inverse(a), b)
    return math.degrees(2 * math.atan2(math.hypot(*q[:3]), abs(q[3])))


def pose(row, particle, relative):
    position, rotation = vector(particle["world"]), unit(vector(particle["worldRotation"], "xyzw"))
    if relative:
        origin, scale = vector(row["parentPosition"]), vector(row["parentScale"])
        require(all(x != 0 for x in scale), "zero parent scale: model-space proxy unavailable")
        q = inverse(unit(vector(row["parentRotation"], "xyzw")))
        position = multiply(multiply(q, (*[x-y for x, y in zip(position, origin)], 0)), inverse(q))[:3]
        position = tuple(x/s for x, s in zip(position, scale))
        rotation = multiply(q, rotation)
    return position, rotation


def validate_row(row):
    require(isinstance(row, dict), "sample is not an object")
    for key in "sequence frame spring camera steps".split():
        require(type(row.get(key)) is int, "invalid integer: " + key)
    require(row["sequence"] >= 0 and row["frame"] >= 0 and row["steps"] >= 0 and row["spring"] != 0, "invalid counters/identity")
    require(row.get("phase") in PHASES and isinstance(row.get("root"), str) and row["root"], "invalid phase/root")
    require((row["phase"] == "render") == (row["camera"] != 0), "camera/phase mismatch")
    for key in "time delta unscaledDelta requestedDelta timeVariable wallTime fov".split():
        require(finite(row.get(key)) and row[key] >= 0, "invalid/nonfinite clock: " + key)
    for key in "focused active enabled external skirtOwned physics ikEnabled".split():
        require(type(row.get(key)) is bool, "invalid boolean: " + key)
    for key in "parentPosition parentScale cameraPosition".split():
        vector(row.get(key))
    for key in "parentRotation cameraRotation".split():
        unit(vector(row.get(key), "xyzw"))
    require(isinstance(row.get("particles"), list) and row["particles"], "missing particles")
    for i, p in enumerate(row["particles"]):
        require(isinstance(p, dict) and isinstance(p.get("bone"), str) and p["bone"], "invalid particle")
        require(type(p.get("parent")) is int and -1 <= p["parent"] < i and type(p.get("collision")) is bool, "invalid particle topology")
        for key in "position previous world local restPosition".split():
            vector(p.get(key))
        for key in "worldRotation localRotation restRotation".split():
            unit(vector(p.get(key), "xyzw"))


def analyze(directory, position_threshold, rotation_threshold_degrees, *, dt_sink=None, expected=None):
    """One JSON object at a time; particle snapshots retained only for the current frame.

    dt_sink, if supplied, receives ordered per-spring simulation calls, not render deltas.
    It must be caller-owned; the CLI creates outputs exclusively and never changes inputs.
    """
    require(all(finite(x) and x >= 0 for x in (position_threshold, rotation_threshold_degrees)), "finite nonnegative thresholds required")
    directory = Path(directory).resolve()
    issues, notes, identities, states, metrics, cameras = {}, Counter(), {}, {}, {}, Counter()
    counts = Counter(dict.fromkeys(PHASES, 0))
    per_spring = {}
    def issue(code, where, count=1):
        item = issues.setdefault(code, {"count": 0, "first": str(where)})
        item["count"] += count
    report = dict(schema="umaviewer-spring-analysis/v1", source=str(directory), scope="offline-self-consistency-and-pose-writes", valid=False,
                  issues=issues, observations=notes, counts=counts, metrics=metrics, springs=identities, perSpringCounts=per_spring,
                  thresholds=dict(position=position_threshold, rotationDegrees=rotation_threshold_degrees),
                  replay=dict(executed=False, deltasRetained=dt_sink is not None), parity=False,
                  limits=["No scene/per-sample actor identity or live logical clock in v1; cross-scene identity is unverified.",
                          "Relative metrics use each sample's root-parent TRS, not a true actor matrix; parent changes/shear are unrecorded.",
                          "End placeholders excluded; zero-delta calls do not prove cached pose application (weight/distance state absent).",
                          "timingUnchanged compares endpoints only. Reports compare independently; matching metrics do not prove matching configurations or parity.",
                          "Preparation/after-simulate pairs are validated. Positive calls without integrate can be legitimate weight/distance/root skips, which v1 cannot disambiguate.",
                          "Repeated complete substeps and per-camera renders are observations, not duplicate integration errors; boundary-frame omissions are reported separately."])
    try:
        raw = (directory / "trace.json").read_bytes()
        report["traceSha256"] = hashlib.sha256(raw).hexdigest()
        meta = decode(raw)
        require(isinstance(meta, dict) and meta.get("schema") == SCHEMA, "unsupported trace schema")
        for key in "firstFrame lastFrame requestedFrames samples charaId".split():
            require(type(meta.get(key)) is int and meta[key] >= 0, "invalid trace counter: " + key)
        require(meta["requestedFrames"] > 0 and meta["samples"] > 0 and meta["lastFrame"] >= meta["firstFrame"], "invalid trace interval")
        for key in "actor unityVersion".split():
            require(isinstance(meta.get(key), str) and meta[key] and meta[key] != "<destroyed>", "missing trace identity: " + key)
        for key in "captureDelta timeScale".split():
            require(finite(meta.get(key)) and meta[key] >= 0, "invalid trace clock: " + key)
        for key in "timingUnchanged runInBackground".split():
            require(type(meta.get(key)) is bool, "invalid trace flag: " + key)
        if meta.get("status") != "completed": issue("trace_not_completed", meta.get("status"))
        if meta.get("reason"): issue("trace_reported_reason", meta["reason"])
        if not meta["timingUnchanged"]: issue("timing_changed", "trace.json")
        if meta["lastFrame"] - meta["firstFrame"] != meta["requestedFrames"]: issue("interval_count_mismatch", "trace.json")
        for key, value in (expected or {}).items():
            if meta.get(key) != value: issue("expected_identity_mismatch", key)
        report["normalTimingReported"] = meta["timingUnchanged"] and meta["captureDelta"] == 0 and meta["timeScale"] == 1
        events = meta.get("focusEvents")
        require(isinstance(events, list) and events, "missing focus events")
        lost = False
        focus = dict(losses=0, regains=0, roundTrips=0, events=events)
        previous_event = None
        for event in events:
            require(isinstance(event, dict) and type(event.get("frame")) is int and meta["firstFrame"] <= event["frame"] <= meta["lastFrame"] and finite(event.get("wallTime")) and type(event.get("focused")) is bool, "invalid focus event")
            if previous_event:
                require(event["frame"] >= previous_event["frame"] and event["wallTime"] >= previous_event["wallTime"] and event["focused"] != previous_event["focused"], "duplicate/reordered focus event")
                if not event["focused"]: focus["losses"] += 1; lost = True
                else: focus["regains"] += 1; focus["roundTrips"] += int(lost); lost = False
            else: require(event["frame"] == meta["firstFrame"], "missing initial focus state")
            previous_event = event
        focus["status"] = "loss-and-regain" if focus["roundTrips"] else "no-roundtrip"
        report["focus"] = focus
        report["trace"] = meta
    except (OSError, ValueError, TypeError, UnicodeError, RecursionError) as error:
        issue("invalid_metadata", error)
        report["invalidMetadata"] = "Raw metadata omitted; traceSha256 identifies the unchanged input when readable."
        return report

    def measure(before, after):
        values = {}
        try:
            for relative, label in ((False, "world"), (True, "parentRelative")):
                distances, rotations = [], []
                for p, q in zip(before["particles"], after["particles"]):
                    if p["bone"] == "<end>": continue
                    a, ar = pose(before, p, relative); b, br = pose(after, q, relative)
                    distances.append(math.dist(a, b)); rotations.append(angle(ar, br))
                require(distances and all(finite(x) for x in distances + rotations), "nonfinite/empty comparison")
                values[label + "Position"] = max(distances)
                values[label + "RotationDegrees"] = max(rotations)
        except (ValueError, OverflowError, ZeroDivisionError) as error:
            issue("comparison_unavailable", f'{after["sequence"]}: {error}')
            return
        for name, value in values.items():
            key = after["phase"] + "." + name
            stat = metrics.setdefault(key, dict(springSamples=0, unityFrames=0, maximum=0.0, aboveThreshold=0, exactZero=0, minNonzero=None))
            stat["springSamples"] += 1
            if stat.get("_frame") != after["frame"]: stat["unityFrames"] += 1; stat["_frame"] = after["frame"]
            stat["aboveThreshold"] += int(value > (rotation_threshold_degrees if "Rotation" in name else position_threshold))
            stat["exactZero"] += int(value == 0)
            if value > 0: stat["minNonzero"] = min(value, stat["minNonzero"] or value)
            if value > stat["maximum"]:
                stat["maximum"] = value
                stat["maximumAt"] = {k: after[k] for k in ("sequence", "frame", "spring", "root", "camera")}

    frame, last_wall, event_index, lines = None, -1, 0, 0
    digest = hashlib.sha256()
    def flush():
        interior = meta["firstFrame"] < frame < meta["lastFrame"]
        for sid in identities:
            s = states.get(sid)
            if not s or not s["late"]:
                if interior: issue("missing_late_or_spring_frame", f"{frame}/{sid}")
                else: notes["boundarySpringFramesWithoutLate"] += 1
            if not s: continue
            if interior and s["late"] and not s["render"]: issue("missing_render_observation", f"{frame}/{sid}")
            if s["stage"] != "idle": issue("incomplete_phase_pair", f"{frame}/{sid}: {s['stage']}")
            if s["ready"]: notes["preparationsWithoutFollowingSimulation"] += 1
            if s["post"] is not None and not s["observed"]:
                notes["unpairedInteriorSolves" if interior else "unpairedBoundarySolves"] += 1
            notes["multipleSolveSpringFrames"] += int(s["solves"] > 1)
        if states and any(s["solves"] for s in states.values()): counts["framesWithSimulation"] += 1
        counts["unityFrames"] += 1
        counts["springFrames"] += len(states)

    try:
        with (directory / "samples.jsonl").open("rb") as stream:
            for lines, raw in enumerate(stream, 1):
                digest.update(raw)
                row = decode(raw); validate_row(row)
                sid, phase, f = row["spring"], row["phase"], row["frame"]
                require(row["sequence"] == lines - 1, "duplicate/reordered/missing sequence")
                require(meta["firstFrame"] <= f <= meta["lastFrame"] and (frame is None or f >= frame) and row["wallTime"] >= last_wall, "reordered/out-of-range frame or wall clock")
                if frame != f:
                    if frame is not None:
                        flush()
                        if f > frame + 1: issue("frame_gap", frame + 1, f - frame - 1)
                    frame, states = f, {}
                last_wall = row["wallTime"]
                require(f >= events[event_index]["frame"], "sample precedes current focus event frame")
                while event_index + 1 < len(events) and events[event_index + 1]["wallTime"] <= last_wall: event_index += 1
                if row["focused"] != events[event_index]["focused"] or f < events[event_index]["frame"]: issue("focus_state_mismatch", lines)
                for key in ("actor", "charaId", "scene"):
                    if key in row and row[key] != meta.get(key): issue("sample_identity_mismatch", f"{lines}: {key}")
                topology = [(p["bone"], p["parent"]) for p in row["particles"]]
                if sid not in identities:
                    require(phase == "begin" and f == meta["firstFrame"], "spring missing initial begin")
                    identities[sid] = dict(root=row["root"], topology=topology)
                else: require(phase != "begin" and identities[sid] == dict(root=row["root"], topology=topology), "duplicate begin or changed spring/particle identity")
                s = states.setdefault(sid, dict(stage="idle", ready=False, post=None, observed=False, late=False, render=set(), solves=0, integrated=None, reset=0))
                counts[phase] += 1
                per_spring.setdefault(sid, Counter())[phase] += 1
                counts["samples"] += 1
                if phase == "before-prepare":
                    require(s["stage"] == "idle", "duplicate/out-of-order before-prepare")
                    if s["post"] is not None and not s["observed"]: notes["supersededSubstepSolves"] += 1
                    s.update(stage="prepare", post=None)
                elif phase == "after-prepare":
                    require(s["stage"] == "prepare", "after-prepare without before-prepare")
                    s.update(stage="idle", ready=True)
                elif phase == "before-simulate":
                    require(s["stage"] == "idle", "duplicate/out-of-order before-simulate")
                    if s["post"] is not None and not s["observed"]: notes["supersededSubstepSolves"] += 1
                    if not s["ready"]:
                        if row["external"]: issue("simulation_without_prepare", lines)
                        else: notes["automaticPreparationNotObservedThisFrame"] += 1
                    s.update(stage="simulate", dt=row["requestedDelta"], ambient=row["delta"], start=row["sequence"], integrated=None, ready=False, post=None)
                elif phase == "integrate":
                    require(s["stage"] == "simulate" and s["integrated"] is None and s["dt"] == row["requestedDelta"], "duplicate/out-of-order/mismatched integrate")
                    require(s["dt"] > 0, "zero-delta integration")
                    s["integrated"] = row["steps"]
                    counts["integrationIterations"] += row["steps"]
                    counts["integrationEventsWithZeroIterations"] += int(row["steps"] == 0)
                elif phase == "after-simulate":
                    require(s["stage"] == "simulate" and s["dt"] == row["requestedDelta"], "after-simulate without matching before-simulate")
                    s.update(stage="idle", post=row, observed=False, solves=s["solves"] + 1)
                    counts["zeroDeltaSimulationCalls"] += int(s["dt"] == 0)
                    counts["positiveCallsWithoutIntegrationEvent"] += int(s["dt"] > 0 and s["integrated"] is None)
                    counts["requestedDeltaDiffersFromAmbient"] += int(s["dt"] != s["ambient"])
                    dt = report.setdefault("suppliedDelta", dict(calls=0, minimum=s["dt"], maximum=s["dt"], sumAcrossSpringCalls=0.0))
                    total = dt["sumAcrossSpringCalls"]
                    if total is not None:
                        total += s["dt"]
                        if not finite(total):
                            issue("supplied_delta_sum_overflow", f"line {lines}: aggregate unavailable; individual deltas retained")
                            total = None
                    dt.update(calls=dt["calls"]+1, minimum=min(dt["minimum"], s["dt"]), maximum=max(dt["maximum"], s["dt"]), sumAcrossSpringCalls=total)
                    if dt_sink is not None:
                        dt_sink.write(json.dumps(dict(frame=f, spring=sid, root=row["root"], occurrence=s["solves"], sourceSequence=s["start"], requestedDelta=s["dt"], integrateEvents=int(s["integrated"] is not None), iterations=s["integrated"], observedResets=s["reset"], replayExecuted=False), allow_nan=False) + "\n")
                    s["reset"] = 0
                elif phase == "reset":
                    require(s["stage"] != "prepare", "reset inside preparation phase pair")
                    if s["post"] is not None and not s["observed"]: notes["solvesInvalidatedByResetBeforeObservation"] += 1
                    s["post"] = None; s["reset"] += 1
                elif phase in ("late", "render"):
                    require(s["stage"] == "idle", "observation inside incomplete phase pair")
                    if phase == "late":
                        require(not s["late"], "duplicate late phase")
                        s["late"] = True
                    else:
                        cameras[row["camera"]] += 1
                        render_key = row["camera"]
                        notes["repeatedSameCameraObservations"] += int(render_key in s["render"])
                        s["render"].add(render_key)
                        if not s["late"]:
                            if f == meta["firstFrame"]: notes["boundaryRenderBeforeLate"] += 1
                            else: issue("render_before_late", lines)
                    if s["post"] is not None:
                        measure(s["post"], row); s["observed"] = True
                    else: notes[phase + "WithoutSameFrameSolve"] += 1
    except (OSError, ValueError, TypeError, KeyError, UnicodeError, RecursionError, OverflowError) as error:
        issue("invalid_sample_prefix_only", f"line {lines}: {error}")
    if frame is not None: flush()
    if counts["samples"] != meta["samples"]: issue("sample_count_mismatch", f"{counts['samples']} / {meta['samples']}")
    if frame is None or frame < meta["lastFrame"] - 1: issue("missing_terminal_frames", frame)
    if notes["unpairedInteriorSolves"]: issue("unpaired_interior_solves", "no later same-frame pose observation", notes["unpairedInteriorSolves"])
    if not metrics: issue("no_same_frame_pose_pairs", "no measured after-simulate -> late/render pairs")
    for stat in metrics.values():
        stat.pop("_frame", None)
        stat["nonzeroAtOrBelowThreshold"] = stat["springSamples"] - stat["aboveThreshold"] - stat["exactZero"]
    report.update(valid=not issues, renderCameraEvents=dict(cameras), samplesRead=lines,
                  samplesSha256=digest.hexdigest(), samplesHashCoversWholeFile="invalid_sample_prefix_only" not in issues)
    return report


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path)
    parser.add_argument("--position-threshold", type=float, required=True)
    parser.add_argument("--rotation-threshold-degrees", type=float, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--retain-dt", type=Path)
    for key in ("actor", "scene", "chara-id"): parser.add_argument("--expect-" + key, type=int if key == "chara-id" else str)
    args = parser.parse_args()
    expected = {k: v for k, v in dict(actor=args.expect_actor, scene=args.expect_scene, charaId=args.expect_chara_id).items() if v is not None}
    with ExitStack() as stack:
        for output_path in (args.output, args.retain_dt):
            if output_path is not None:
                require(not output_path.resolve().is_relative_to(args.directory.resolve()), "outputs must be outside the trace input directory")
                require(not output_path.exists(), "output already exists: " + str(output_path))
        require(args.retain_dt is None or args.output.resolve() != args.retain_dt.resolve(), "report and dt paths must differ")
        output = stack.enter_context(args.output.open("x", encoding="utf-8"))
        sink = stack.enter_context(args.retain_dt.open("x", encoding="utf-8")) if args.retain_dt else None
        result = analyze(args.directory, args.position_threshold, args.rotation_threshold_degrees, dt_sink=sink, expected=expected)
        output.write(json.dumps(result, indent=2, allow_nan=False))
        return 0 if result["valid"] else 2


if __name__ == "__main__":
    try:
        sys.exit(main())
    except (OSError, ValueError) as error:
        print(f"{type(error).__name__}: {error}", file=sys.stderr)
        sys.exit(2)
