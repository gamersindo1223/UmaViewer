"""All-lives ordinary-playback sweep: independent per-live predicates, fingerprints and run diffs.

The deterministic catalog runner (live_catalog_regression.py) drives timelines with paused audio.
This sweep covers the OTHER path: the actual user flow (UI Play -> preload -> scene -> natural
clock) where startup/resource/listener faults live. Pure functions here are unit-tested without
Unity; `run` drives the reviewed external local-only guard, one fresh guarded Play per live.

Python -I required. Nothing here certifies pixels: a passing live means its runtime contract held.
"""
from __future__ import annotations

import argparse
import json
import math
from pathlib import Path
import re
import sys
import time

SCHEMA = "umaviewer-live-sweep/v1"

# Each predicate is independent and named, so a failing live says WHICH contract broke.
PREDICATES = (
    "startup_completed",       # Director reached _isLiveSetup on the expected music id
    "native_rendering",        # native renderer + requested stage actually present
    "actor_count",             # at least the authored member count of actors loaded
    "clock_advancing",         # natural song clock strictly increased while observed
    "bones_moving",            # a sampled bone rotated: not a frozen bind pose
    "single_listener",         # exactly one active AudioListener on every observed render frame
    "no_runtime_diagnostics",  # zero warnings/errors from guard arm through teardown
    "cleanup_confirmed",       # guard restored scene/config, native files unchanged
)


def finite(value):
    return isinstance(value, (int, float)) and not isinstance(value, bool) and math.isfinite(value)


def quaternion_angle(a, b):
    """Degrees between unit quaternions given as [x,y,z,w]; tolerant of sign double-cover."""
    dot = abs(sum(x * y for x, y in zip(a, b)))
    return math.degrees(2 * math.acos(min(1.0, dot)))


def evaluate(live, result, interval, observations, minimum_rotation=1e-3):
    """Return {predicate: (passed, detail)} from one guarded run's retained receipts.

    `live` is the catalog row; `result`/`interval`/`observations` are the runner's own files.
    A missing receipt fails its predicate rather than being skipped.
    """
    checks = {}
    lives = [o.get("live") for o in observations if isinstance(o, dict) and o.get("live")]
    ready = [l for l in lives if l.get("setupComplete")]
    checks["startup_completed"] = (
        bool(ready) and all(l.get("musicId") == live["music_id"] for l in ready),
        f"setup samples={len(ready)}")
    checks["native_rendering"] = (
        bool(ready) and all(l.get("nativeRendering") and l.get("stagePresent") for l in ready),
        "native+stage" if ready else "no ready sample")
    actors = max((l.get("actors", 0) for l in ready), default=0)
    checks["actor_count"] = (actors >= max(1, live.get("members", 1)), f"actors={actors} authored={live.get('members')}")
    times = [l["time"] for l in ready if finite(l.get("time"))]
    advancing = len(times) >= 2 and all(b >= a for a, b in zip(times, times[1:])) and times[-1] > times[0]
    checks["clock_advancing"] = (advancing, f"t={times[0]:.3f}->{times[-1]:.3f}" if times else "no clock")
    frames = (interval or {}).get("liveFrames") or []
    rotations = [f["rotation"] for f in frames if len(f.get("rotation") or []) == 4]
    moved = max((quaternion_angle(rotations[0], r) for r in rotations[1:]), default=0.0)
    checks["bones_moving"] = (moved > minimum_rotation, f"max chest rotation={moved:.4f} deg over {len(rotations)} samples")
    if interval is None:
        checks["single_listener"] = (False, "no diagnostic interval")
        checks["no_runtime_diagnostics"] = (False, "no diagnostic interval")
    else:
        zero, many, total = interval.get("zeroListeners"), interval.get("multipleListeners"), interval.get("frameCount")
        checks["single_listener"] = (
            zero == 0 and many == 0 and isinstance(total, int) and total > 0,
            f"frames={total} none={zero} multiple={many}")
        logs = interval.get("logs")
        checks["no_runtime_diagnostics"] = (
            isinstance(logs, list) and not logs,
            "clean" if logs == [] else f"{len(logs or [])} logs; first: {first_message(logs)}")
    cleanup = (result or {}).get("cleanup") or []
    checks["cleanup_confirmed"] = (
        bool(result) and result.get("native_preserved") is True and len(cleanup) == 1 and not cleanup[0].get("errors"),
        "preserved" if result and result.get("native_preserved") else "unconfirmed")
    return checks


def first_message(logs):
    if not logs: return None
    row = logs[0]
    return f"[{row.get('type')}] {str(row.get('message', ''))[:160]}"


def fingerprint(live, checks, result, interval):
    """Stable, comparable summary of one live. Numbers that legitimately jitter between runs
    (frame counts, wall clock) are kept for reading but never diffed as regressions."""
    return {
        "schema": SCHEMA,
        "music_id": live["music_id"],
        "status": status(checks, result),
        "predicates": {name: bool(checks[name][0]) for name in PREDICATES if name in checks},
        "detail": {name: checks[name][1] for name in PREDICATES if name in checks},
        "error": (result or {}).get("error"),
        "first_diagnostic": first_message((interval or {}).get("logs")),
    }


def status(checks, result):
    if result is None: return "unrun"
    if is_transport_failure((result or {}).get("error")): return "harness_error"
    return "passed" if all(checks[name][0] for name in PREDICATES) else "failed"


# A lost MCP session/transport is a harness fault, never evidence about the live itself.
TRANSPORT_MARKERS = ("No Unity instances are currently connected", "Session not found",
                     '"success": false, "message": null, "data": null', "TimeoutError")


def is_transport_failure(error):
    return bool(error) and any(marker in str(error) for marker in TRANSPORT_MARKERS)


def compare(baseline, current):
    """Per-live diff. A regression is a predicate that passed before and fails now; an
    improvement is the reverse. Lives present in only one run are reported, never assumed."""
    report = {"regressions": [], "improvements": [], "unchanged_failures": [], "only_in_baseline": [], "only_in_current": []}
    base, cur = {r["music_id"]: r for r in baseline}, {r["music_id"]: r for r in current}
    for music_id in sorted(set(base) | set(cur)):
        if music_id not in cur: report["only_in_baseline"].append(music_id); continue
        if music_id not in base: report["only_in_current"].append(music_id); continue
        a, b = base[music_id]["predicates"], cur[music_id]["predicates"]
        broke = [p for p in PREDICATES if a.get(p) and not b.get(p)]
        fixed = [p for p in PREDICATES if not a.get(p) and b.get(p)]
        if broke: report["regressions"].append({"music_id": music_id, "predicates": broke,
                                                "detail": {p: cur[music_id]["detail"].get(p) for p in broke}})
        if fixed: report["improvements"].append({"music_id": music_id, "predicates": fixed})
        if not broke and not fixed and cur[music_id]["status"] == "failed":
            report["unchanged_failures"].append(music_id)
    return report


def summarize(rows):
    counts = {}
    for row in rows: counts[row["status"]] = counts.get(row["status"], 0) + 1
    failing = {}
    for row in rows:
        for name, passed in row.get("predicates", {}).items():
            if not passed: failing[name] = failing.get(name, 0) + 1
    return {"total": len(rows), "status": counts, "failing_predicate_counts": failing}


def read_json(path):
    path = Path(path)
    return json.loads(path.read_text(encoding="utf-8")) if path.is_file() else None


def read_rows(directory):
    path = Path(directory) / "sweep.jsonl"
    if not path.is_file(): return []
    rows = {}
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.strip():
            row = json.loads(line); rows[row["music_id"]] = row  # last attempt per live wins
    return list(rows.values())


# ---------------------------------------------------------------------------- engine run
# The reviewed external harness (guard prep + guarded ordinary-Play runner) lives outside the
# repo, beside its protected guard template. This tool only binds per-live inputs and judges
# the receipts the runner writes; it never arms Play itself or bypasses that guard.

MUSIC_ID_LINE = "const int musicId = 1004; // User's regression witness, never a production whitelist."
GUARD_MARKER = "play-startup-guard-20261116-03"
GUARD_PATH = re.compile(r'"([^"\n]*/' + re.escape(GUARD_MARKER) + r')"')


def bind_scripts(harness, guard, music_id, attempt_tag):
    """Write play/observe scripts bound to one guard and one live. Fails if the reviewed
    templates changed, rather than silently driving a different scene."""
    scripts = Path(harness) / "scripts"
    marker = Path(guard).as_posix()
    bound = {}
    for stem in ("play_ordinary_live", "observe_ordinary_live"):
        text = (scripts / (stem + "_20261116_03.cs.txt")).read_text(encoding="utf-8")
        # The templates embed their guard as an absolute path string. Find it in the text rather
        # than rebuilding it from `harness`, which would only match by coincidence of location.
        found = set(GUARD_PATH.findall(text))
        if len(found) != 1: raise RuntimeError("Reviewed guard marker changed in " + stem)
        old = found.pop()
        if text.count(old) != 1: raise RuntimeError("Reviewed guard marker changed in " + stem)
        text = text.replace(old, marker)
        if stem == "play_ordinary_live":
            if text.count(MUSIC_ID_LINE) != 1: raise RuntimeError("Reviewed music-id line changed")
            text = text.replace(MUSIC_ID_LINE, f"const int musicId = {int(music_id)}; // sweep-bound live")
            # Normal Play must resolve crowd data from its persistent registration, never a test override.
            text = ('if(!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(Gallop.Live.LiveNativeCrowdProfile.BinaryEnvironment))\n'
                    '    ||!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(Gallop.Live.LiveNativeCrowdProfile.MetadataEnvironment)))\n'
                    '    throw new InvalidOperationException("Sweep must not use crowd environment overrides");\n') + text
        path = scripts / f"{stem}_sweep_{attempt_tag}.cs.txt"
        with path.open("x", encoding="utf-8") as stream: stream.write(text)
        bound[stem] = path
    return bound


def run_one(args, live, attempt_tag):
    import subprocess
    harness = Path(args.harness)
    guard = harness / f"sweep-guard-{attempt_tag}"
    out = Path(args.out) / "attempts" / attempt_tag
    out.parent.mkdir(parents=True, exist_ok=True)
    prep = [sys.executable, "-I", "-B", str(harness / "scripts" / "prepare_private_play_guard.py"),
            "--reviewed-guard", args.reviewed_guard, "--out", str(guard),
            "--native", args.native, "--seed", args.seed]
    subprocess.run(prep, check=True, capture_output=True, text=True)
    scripts = bind_scripts(harness, guard, live["music_id"], attempt_tag)
    runner = [sys.executable, "-I", "-B", str(harness / "scripts" / "run_guarded_live_lifecycle_20261116.py"),
              "--project", args.project, "--instance", args.instance, "--guard", str(guard),
              "--play-code", str(scripts["play_ordinary_live"]), "--observe-code", str(scripts["observe_ordinary_live"]),
              "--out", str(out), "--source-freeze-confirmed", "--continuation-headroom-waiver",
              "--load-timeout", str(args.load_timeout), "--observe-through-diagnostics"]
    completed = subprocess.run(runner, capture_output=True, text=True, timeout=args.attempt_timeout)
    (Path(args.out) / "attempts" / f"{attempt_tag}.log").write_text(
        completed.stdout + "\n--- stderr ---\n" + completed.stderr, encoding="utf-8")
    result = read_json(out / "result.json")
    interval = read_json(out / "owned-diagnostic-interval.json")
    observations = read_json(out / "live-observations.json") or []
    checks = evaluate(live, result, interval, observations)
    row = fingerprint(live, checks, result, interval)
    row["attempt"] = attempt_tag; row["receipts"] = str(out)
    return row


def engine_catalog(args):
    """The viewer's own playable list, read in-engine so the sweep matches what the user sees."""
    from importlib import util
    spec = util.spec_from_file_location("unity_mcp", Path(args.project) / "tools/fidelity/unity_mcp.py")
    mcp = util.module_from_spec(spec); spec.loader.exec_module(mcp)
    client = mcp.UnityMcp(timeout=60)
    client.tool("set_active_instance", instance=args.instance)
    reply = client.execute(
        'var main=UmaViewerMain.Instance;'
        'if(main==null||!main.InitializationComplete)return new{ready=false};'
        'return new{ready=true,lives=main.Lives.Select(l=>new{music_id=l.MusicId,members=l.MemberCount,name=l.SongName}).ToArray()};')
    data = (reply.get("data") or {}).get("result") or {}
    if not data.get("ready"): raise RuntimeError("Viewer catalog unavailable: enter Play once so UmaViewerMain initializes")
    return data["lives"]


def run(args):
    out = Path(args.out); out.mkdir(parents=True, exist_ok=True)
    catalog_path = out / "catalog.json"
    if catalog_path.is_file():
        catalog = json.loads(catalog_path.read_text(encoding="utf-8"))
    else:
        catalog = json.loads(Path(args.catalog).read_text(encoding="utf-8")) if args.catalog else engine_catalog(args)
        catalog_path.write_text(json.dumps(catalog, indent=2), encoding="utf-8")
    done = {row["music_id"] for row in read_rows(out) if row["status"] != "unrun"} if args.resume else set()
    selected = [live for live in catalog if not args.music_id or live["music_id"] in args.music_id]
    for index, live in enumerate(selected):
        if live["music_id"] in done: continue
        print(f"[{index + 1}/{len(selected)}] live {live['music_id']} {live.get('name', '')}", flush=True)
        for attempt in range(1 + args.transport_retries):
            tag = f"{live['music_id']}-{int(time.time())}"
            try:
                row = run_one(args, live, tag)
            except Exception as error:  # A harness failure is recorded per live; the sweep continues.
                row = {"schema": SCHEMA, "music_id": live["music_id"], "status": "harness_error",
                       "predicates": {}, "detail": {}, "error": str(error), "attempt": tag}
            with (out / "sweep.jsonl").open("a", encoding="utf-8") as stream:
                stream.write(json.dumps(row, ensure_ascii=False) + "\n")
            if row["status"] != "harness_error": break
            print(f"    harness/transport fault, retrying: {str(row.get('error'))[:140]}", flush=True)
            time.sleep(15)  # Let the MCP session re-establish before a fresh guarded attempt.
        print(f"    -> {row['status']}" + (f": {row.get('error') or row.get('first_diagnostic')}" if row["status"] != "passed" else ""), flush=True)
    print(json.dumps(summarize(read_rows(out)), indent=2))
    return 0


def main(argv=None):
    if not sys.flags.isolated: raise SystemExit("python -I required")
    # Song names are Japanese; a cp1252 console would abort the sweep mid-run on print.
    sys.stdout.reconfigure(encoding="utf-8")
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = parser.add_subparsers(dest="command", required=True)
    c = sub.add_parser("compare", help="Diff two sweep runs per live")
    c.add_argument("--baseline", required=True); c.add_argument("--current", required=True)
    s = sub.add_parser("summary", help="Summarize one sweep run")
    s.add_argument("--run", required=True)
    r = sub.add_parser("run", help="Guarded ordinary Play for every listed live, sequentially, resumable")
    r.add_argument("--out", required=True); r.add_argument("--harness", required=True)
    r.add_argument("--reviewed-guard", required=True); r.add_argument("--native", required=True)
    r.add_argument("--seed", required=True); r.add_argument("--project", default=str(Path(__file__).resolve().parents[2]))
    r.add_argument("--instance", required=True)
    r.add_argument("--catalog", help="JSON list of {music_id, members, name}; default reads the viewer in-engine")
    r.add_argument("--music-id", type=int, nargs="*", help="Restrict to these lives; others stay unrun")
    r.add_argument("--resume", action="store_true", help="Skip lives that already have a completed row")
    r.add_argument("--load-timeout", type=int, default=240); r.add_argument("--attempt-timeout", type=int, default=900)
    r.add_argument("--transport-retries", type=int, default=1, help="Fresh guarded retries after a harness/transport fault")
    args = parser.parse_args(argv)
    if args.command == "compare":
        print(json.dumps(compare(read_rows(args.baseline), read_rows(args.current)), indent=2))
    elif args.command == "summary":
        print(json.dumps(summarize(read_rows(args.run)), indent=2))
    elif args.command == "run":
        return run(args)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
