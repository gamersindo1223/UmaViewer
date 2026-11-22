"""Build an installed-live regression plan and validate checkpointed engine observations.

Python -I required. plan reads the current live_inventory catalog and locally installed
bundles, never downloads or launches Unity. run is explicit and uses a reviewed external
arm/enter/leave guard. Missing, unsupported, interrupted and unrun cases never pass.
"""
from __future__ import annotations
import argparse
import gc
from collections import Counter
import ctypes
import gzip
import hashlib
import importlib.util
import json
import math
from pathlib import Path
import re
import sys
import time

SCHEMA = "umaviewer-live-catalog-regression/v1"
FLOOR = 2 * 1024 ** 3


def local_module(name, filename):
    spec = importlib.util.spec_from_file_location(name, Path(__file__).with_name(filename))
    module = importlib.util.module_from_spec(spec)
    sys.modules[name] = module
    spec.loader.exec_module(module)
    return module


def read(path):
    def reject(value):
        raise ValueError("Nonfinite JSON: " + value)
    with Path(path).open(encoding="utf-8-sig") as stream:
        return json.load(stream, parse_constant=reject)


def write(path, value):
    with Path(path).open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(value, stream, ensure_ascii=True, allow_nan=False, indent=2)
        stream.write("\n")


def sha(path):
    digest = hashlib.sha256()
    with Path(path).open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def source_snapshot():
    project = Path(__file__).resolve().parents[2]
    paths = [project / "Config.json"]
    for folder in (project / "Assets", project / "ProjectSettings", project / "Packages"):
        paths.extend(path for path in folder.rglob("*") if path.is_file() and
                     (folder.name != "Assets" or path.suffix in (".cs", ".shader", ".hlsl", ".cginc", ".asmdef", ".asmref", ".unity")))
    return {path.relative_to(project).as_posix(): sha(path) for path in sorted(set(paths))}


def memory():
    class Status(ctypes.Structure):
        _fields_ = [("length", ctypes.c_ulong), ("load", ctypes.c_ulong)] + [
            (name, ctypes.c_ulonglong) for name in ("total_physical", "physical", "total_commit", "commit",
                                                  "total_virtual", "virtual", "extended")]
    value = Status(); value.length = ctypes.sizeof(value)
    if not ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(value)):
        raise ctypes.WinError()
    return {"physical": value.physical, "commit": value.commit}


def enough_memory(value):
    return all(type(value.get(key)) is int and value[key] >= FLOOR for key in ("physical", "commit"))


def record_headroom(attempt, phase):
    value = memory()
    with (attempt / "memory.jsonl").open("a", encoding="utf-8") as stream:
        stream.write(json.dumps({"phase": phase, "time_ns": time.time_ns(), **value}) + "\n")
    return enough_memory(value)


def finite(value):
    try:
        return isinstance(value, (int, float)) and not isinstance(value, bool) and math.isfinite(value)
    except OverflowError:
        return False


def key_lists(tree):
    """Retain every active/disabled channel; property name is provenance, not support."""
    result = []
    def walk(value, path):
        if isinstance(value, dict):
            keys = value.get("thisList")
            if isinstance(keys, list) and keys and all(isinstance(k, dict) and "frame" in k for k in keys):
                result.append({"path": path, "count": len(keys), "disabled": bool(value.get("_attribute", 0) & 1),
                               "play_mode": value.get("_playMode"), "frames": [k["frame"] for k in keys]})
                return
            for name, child in value.items():
                if name not in ("curve", "m_Curve"):
                    walk(child, path + "." + name if path else name)
        elif isinstance(value, list):
            for i, child in enumerate(value):
                walk(child, f"{path}[{i}]")
    walk(tree, "")
    return result


def project_sheet(tree, record_id, file_name, path_id):
    channels = key_lists(tree)
    cameras = []
    for ordinal, group in enumerate(tree.get("multiCameraPosKeys") or []):
        cameras.append({"ordinal": ordinal, "source": group.get("MultiCameraNo"), "name": group.get("name"),
                        "disabled": bool((group.get("keys") or {}).get("_attribute", 0) & 1),
                        "keys": [{name: key.get(name) for name in ("frame", "enableMultiCamera", "maskType", "fadeTime",
                            "cullingLayer", "attribute", "BgColorType", "updateMainCamera", "lineThickness")}
                            for key in (group.get("keys") or {}).get("thisList", [])]})
    uv = [{"name": g.get("name"), "count": len((g.get("keys") or {}).get("thisList", [])),
           "disabled": bool((g.get("keys") or {}).get("_attribute", 0) & 1)} for g in tree.get("uvScrollLightList") or []]
    return {"record_id": record_id, "serialized_file": file_name, "path_id": path_id, "name": tree.get("m_Name"),
            "phase": tree.get("SheetType"), "variation": tree.get("SheetVariationId"),
            "expected_actors": len(tree.get("charaMotSeqList") or []),
            "enabled": tree.get("enableAtRuntime"), "is_variation": tree.get("IsVariationSheet"),
            "duration": tree.get("TotalTimeLength"), "channels": channels, "cameras": cameras, "uv_groups": uv,
            "raw_key_count": sum(c["count"] for c in channels)}


def collect_rosters(catalog, inventory):
    return local_module("live_catalog_rosters", "live_roster_evidence.py").load_catalog_roster_evidence(catalog)


def variation_roster(show, settings, sheet, recommendations):
    """Select only characters explicitly named by native variation rules, retain native dresses."""
    rows = [dict(row) for row in recommendations]
    if not rows: return None, "recommended_roster_unavailable"
    if any(r.get("chara_type") != 1 for r in rows): return None, "unsupported_mob_roster"
    rules = []
    for row in (settings or {}).get("rows", []):
        if row.get("type_name") == "SheetVariationByPositionChara":
            try: rules.append(tuple(int(value) for value in row["params"][:3]))
            except (TypeError, ValueError): return None, "invalid_variation_rule"
    target = sheet.get("variation", 0)
    def selected(cast):
        value = 0
        by_position = {r["position_id"]: r["chara_id"] for r in cast}
        for position, character, variation in rules:
            if by_position.get(position) == character: value = variation
        return value
    if selected(rows) == target: return rows, None
    # Try each authored selector in order; never synthesize an unrelated performer.
    for position, character, variation in rules:
        if variation != target: continue
        candidate = [dict(r) for r in rows]
        member = next((r for r in candidate if r["position_id"] == position), None)
        if member is None: continue
        member["chara_id"] = character
        if selected(candidate) == target: return candidate, None
    return None, "worksheet_variant_not_selected_by_authored_roster"


def assemble_cases(catalog, sheets, timelines, probes, rosters=None, context_overrides=None):
    """No cohort or variation is dropped because it cannot currently be loaded."""
    context_overrides = context_overrides or {}
    roster_helper = local_module("live_catalog_rosters", "live_roster_evidence.py") if rosters and "tables" in rosters else None
    docs = {d["id"]: d for d in catalog["settings_documents"]}
    assets = {a["record_id"]: a for a in catalog["reachable_assets"]}
    cases = []
    for show in catalog["shows"]:
        if not show.get("cohorts"):
            continue
        related = set(show["resource_record_ids"])
        candidates = [s for s in sheets if s["record_id"] in related]
        # Each raw worksheet has a row, even if native last-per-phase selection shadows it.
        for doc_id in show["settings_ids"] or [None]:
            for sheet in candidates or [None]:
                blockers = []
                if doc_id is None: blockers.append("missing_settings")
                if not show.get("master"): blockers.append("missing_master_live_row")
                if sheet is None: blockers.append("missing_or_unreadable_worksheet")
                if sheet is not None and not sheet.get("enabled"): blockers.append("worksheet_disabled")
                if sheet is not None and sheet.get("phase") != 1: blockers.append("unsupported_sequential_phase")
                missing = [rid for rid in related if assets.get(rid, {}).get("availability") != "local_unprobed"]
                if missing: blockers.append("missing_local_dependencies")
                if show.get("dependency_issues"): blockers.append("unresolved_dependency_names")
                duration = (sheet or {}).get("duration")
                owners = [t for t in timelines if t["record_id"] in related]
                if not duration:
                    lengths = {t.get("duration") for t in owners if finite(t.get("duration")) and t["duration"] > 0}
                    duration = next(iter(lengths)) if len(lengths) == 1 else None
                if not finite(duration) or duration <= 0: blockers.append("duration_unresolved")
                case_id = hashlib.sha256(json.dumps([show["music_id"], doc_id, (sheet or {}).get("record_id"),
                    (sheet or {}).get("serialized_file"), (sheet or {}).get("path_id")], sort_keys=True).encode()).hexdigest()[:24]
                settings = docs.get(doc_id)
                roster_evidence = None
                if roster_helper is not None:
                    info = roster_helper.classify_roster(show, rosters)
                    context = context_overrides.get(case_id)
                    if case_id not in context_overrides and info["recommendation_count"]:
                        context = {"kind": "recommended", "initial_sheet_variation": 0}
                    roster_evidence = roster_helper.select_explicit_context(show, settings, sheet, rosters, context=context)
                    roster = roster_evidence["roster"]
                    blockers.extend(roster_evidence["blockers"])
                    # Source-compatible casts can still need unsupported runtime adapters. Keep
                    # these obligations explicit rather than let a cast-count success imply support.
                    blockers.extend("roster_adapter_required:" + name for name in roster_evidence["runtime_adapter_requirements"]
                                    if name != "native_absent_second_dress_sentinel")
                else:
                    roster, roster_issue = (None, None) if rosters is None else variation_roster(show, settings,
                        sheet or {}, rosters.get(show["music_id"], []))
                    if roster_issue: blockers.append(roster_issue)
                stage_rows = [row for row in (settings or {}).get("rows", []) if row.get("type_name") == "Bg"]
                stage = stage_rows[0]["params"][0] if len(stage_rows) == 1 else None
                if stage is None: blockers.append("stage_unresolved")
                cases.append({"id": case_id, "music_id": show["music_id"], "cohorts": show["cohorts"],
                    "master": show.get("master"), "settings_id": doc_id,
                    "settings_csv": (settings or {}).get("source_csv"), "settings_sha256": (settings or {}).get("sha256"),
                    "sheet": sheet, "duration": duration, "stage": stage, "missing_record_ids": missing,
                    "roster": roster, "roster_evidence": roster_evidence,
                    "roster_provenance": roster_evidence["roster_provenance"] if roster_evidence else "master live_recommend_formation + authored SheetVariationByPositionChara",
                    "initial_sheet_variation": ((roster_evidence or {}).get("context") or {}).get("initial_sheet_variation", 0),
                    "blockers": blockers, "resource_resolution_issues": show.get("resource_resolution_issues", []),
                    "status": "blocked" if blockers else "unrun", "runtime_verified": False})
    return cases


def projection_cache(prior, source_id):
    if prior.get("schema") != SCHEMA or prior.get("source_id") != source_id:
        raise ValueError("Prior plan source identity differs")
    probes = {p["record_id"]: p for p in prior.get("probes", [])
              if p.get("status") == "parsed" and not p.get("errors") and p.get("source", {}).get("sha256")}
    sheets = {(s["record_id"], s["serialized_file"], s["path_id"]): s
              for c in prior.get("cases", []) if (s := c.get("sheet")) is not None and s["record_id"] in probes}
    return probes, list(sheets.values())


def plan(args):
    inv = local_module("live_catalog_inventory", "live_inventory.py")
    catalog_path = Path(args.catalog).resolve(strict=True)
    if not enough_memory(memory()): raise RuntimeError("Memory floor prevents catalog planning")
    catalog = inv.load_evidence(catalog_path, "catalog")
    inv.verify_sources(catalog["sources"])
    out = inv.new_output(args.out)
    index = inv.AssetIndex(inv.read_json(catalog_path / "asset_index.json.gz"), catalog["data_root"])
    config = inv.read_json(catalog["sources"]["config"]["path"])
    unity = inv.unity_module()
    sheets, timelines, probes = [], [], []
    cached, cached_sheets, prior = {}, [], None
    if args.prior_plan:
        prior = read(args.prior_plan)
        cached, cached_sheets = projection_cache(prior, catalog["source_id"])
    targets = inv.probe_candidates(catalog, index, "timelines")
    started = time.monotonic()
    for at, rid in enumerate(targets):
        if args.seconds and time.monotonic() - started >= args.seconds:
            probes.extend({"record_id": rest, "status": "budget_unrun"} for rest in targets[at:])
            break
        current_memory = memory()
        if not enough_memory(current_memory):
            probes.extend({"record_id": rest, "status": "memory_unrun"} for rest in targets[at:])
            break
        row = index.by_id[rid]
        if rid in cached:
            old = cached[rid]
            source = inv.fingerprint(index.path(row))
            if (old["asset_name"] != row["n"] or old["source"].get("index_content_hash") != row["h"]
                    or source["size"] != old["source"]["size"] or source["sha256"] != old["source"]["sha256"]):
                raise ValueError("Cached projection source changed: " + rid)
            probes.append({**old, "source_reverified": source, "projection_reused": True})
            sheets.extend(s for s in cached_sheets if s["record_id"] == rid)
            timelines.extend(t for t in prior.get("timelines", []) if t["record_id"] == rid)
            continue
        loaded, source = inv.load_bundle(index, row, config, unity, args.max_bundle_bytes)
        probe = {"record_id": rid, "asset_name": row["n"], "source": source, "status": source["status"], "errors": []}
        if loaded is not None:
            env, _ = loaded
            scripts = {}
            for obj in env.objects:
                if obj.type.name == "MonoScript":
                    scripts[(obj.assets_file.name, obj.path_id)] = obj.read_typetree()
            for obj in env.objects:
                if obj.type.name != "MonoBehaviour": continue
                try:
                    tree = obj.read_typetree()
                    pointer = tree.get("m_Script", {})
                    script = scripts.get((obj.assets_file.name, pointer.get("m_PathID")), {}) if pointer.get("m_FileID") == 0 else {}
                    if script.get("m_Namespace") != "Gallop.Live.Cutt": continue
                    kind = script.get("m_ClassName")
                    if kind == "LiveTimelineWorkSheet":
                        sheets.append(project_sheet(tree, rid, obj.assets_file.name, obj.path_id))
                    elif kind == "LiveTimelineData":
                        timelines.append({"record_id": rid, "name": tree.get("m_Name"), "duration": tree.get("timeLength"),
                                          "worksheets": tree.get("worksheetList"), "camera_count": tree.get("multiCameraSettings")})
                except Exception as error:
                    probe["errors"].append({"path_id": obj.path_id, "error": f"{type(error).__name__}: {error}"})
            del env, loaded
            gc.collect()
        probes.append(probe)
        if at % 10 == 0: print(f"Timeline {at + 1}/{len(targets)}", file=sys.stderr, flush=True)
    inv.verify_sources(catalog["sources"])
    roster_evidence = collect_rosters(catalog, inv)
    overrides = read(args.contexts) if getattr(args, "contexts", None) else {}
    if not isinstance(overrides, dict): raise ValueError("Roster contexts must map case IDs to explicit context objects")
    cases = assemble_cases(catalog, sheets, timelines, probes, roster_evidence, overrides)
    unknown = set(overrides) - {case["id"] for case in cases}
    if unknown: raise ValueError("Roster context IDs not in this catalog: " + ", ".join(sorted(unknown)))
    write(out / "roster-evidence.json", roster_evidence)
    document = {"schema": SCHEMA, "complete_data_projection": all(p.get("status") == "parsed" and not p.get("errors") for p in probes),
        "catalog": str(catalog_path), "catalog_sha256": sha(catalog_path / "catalog.json"),
        "source_id": catalog["source_id"], "sources": catalog["sources"], "cohorts": catalog["cohorts"],
        "planner_sha256": sha(__file__),
        "roster_helper_sha256": sha(Path(__file__).with_name("live_roster_evidence.py")),
        "contexts": {"path": str(Path(args.contexts).resolve()), "sha256": sha(args.contexts)} if getattr(args, "contexts", None) else None,
        "prior_plan": {"path": str(Path(args.prior_plan).resolve()), "sha256": sha(args.prior_plan)} if args.prior_plan else None,
        "cases": cases, "probes": probes, "timelines": timelines, "raw_worksheets": len(sheets),
        "counts": dict(Counter(case["status"] for case in cases)), "elapsed_seconds": time.monotonic() - started,
        "limitations": ["No official pixel equality claim.", "Data parse is not native Unity deserialization or runtime support.",
                         "Raw worksheets remain separate, including disabled/shadowed variants."]}
    write(out / "plan.json", document)
    print(json.dumps({"plan": str(out / "plan.json"), "cohorts": catalog["cohorts"], "worksheets": len(sheets),
                      "cases": len(cases), "counts": document["counts"]}))
    return 0 if document["complete_data_projection"] else 3


def validate_observations(case, terminal, rows, cleanup, diagnostics=None):
    issues = []
    if not isinstance(diagnostics, dict) or diagnostics.get("schema") != SCHEMA or \
            diagnostics.get("scope") != "guard-arm-through-cleanup" or diagnostics.get("complete") is not True:
        issues.append("full_attempt_diagnostics_incomplete")
    else:
        for key in ("warnings", "errors", "messages"):
            count = diagnostics.get(key)
            if type(count) is not int or count < 0:
                issues.append("invalid_diagnostic_" + key)
            elif count and key in ("warnings", "errors"):
                issues.append("console_" + key)
    if case.get("blockers"): issues.append("case_has_unresolved_blockers")
    if terminal.get("status") != "completed": issues.append("recording_not_completed")
    if terminal.get("error") or terminal.get("assertions"): issues.append("terminal_assertions")
    if finite(case.get("duration")) and (not finite(terminal.get("duration")) or abs(terminal["duration"] - case["duration"]) > .0001):
        issues.append("authored_duration_mismatch")
    if cleanup.get("confirmed") is not True or cleanup.get("nativeUnchanged") is not True:
        issues.append("cleanup_unconfirmed")
    previous = None; count = 0; first_time = last_time = None
    for row in rows:
        count += 1
        if row.get("schema") != SCHEMA: issues.append("frame_schema")
        if row.get("music_id") != case["music_id"] or str(row.get("stage")) != str(case["stage"]): issues.append("frame_identity")
        if row.get("sheet") != case["sheet"]["name"]: issues.append("worksheet_mismatch")
        if row.get("sequence") != count - 1: issues.append("sequence_gap")
        for key in ("time", "timeline_time", "audio_time", "duration"):
            if not finite(row.get(key)): issues.append("nonfinite_" + key)
        if finite(row.get("time")) and finite(row.get("timeline_time")):
            if abs(row["time"] - row["timeline_time"]) > .0001: issues.append("timeline_clock_mismatch")
        if previous is not None:
            if row.get("unity_frame", -1) != previous.get("unity_frame", -1) + 1: issues.append("render_frame_gap")
            if finite(row.get("time")) and finite(previous.get("time")) and row["time"] <= previous["time"]:
                issues.append("clock_not_advancing")
        for camera in row.get("cameras", []):
            if len(camera.get("position", [])) != 3 or not all(finite(x) for x in camera.get("position", [])):
                issues.append("camera_position_invalid")
            if len(camera.get("rotation", [])) != 4 or not all(finite(x) for x in camera.get("rotation", [])):
                issues.append("camera_rotation_invalid")
            if not finite(camera.get("fov")) or not 0 < camera["fov"] < 180: issues.append("camera_fov_invalid")
        if not row.get("cameras"): issues.append("missing_output_camera")
        if "actors" in row:
            if not row["actors"] or any(not all(finite(x) for x in actor.get("position", [])) or len(actor.get("position", [])) != 3 for actor in row["actors"]):
                issues.append("actor_pose_invalid")
        for source in row.get("insets", []):
            if "expected_active" in source and source.get("active") != source["expected_active"]:
                issues.append("inset_activation_mismatch")
            if not source.get("active"): continue
            if type(source.get("expected_cull")) is not int or type(source.get("culling_mask")) is not int:
                issues.append("inset_culling_missing")
            if not source.get("enabled") or not source.get("target_valid"): issues.append("inset_target_invalid")
            if source.get("expected_cull") != source.get("culling_mask"): issues.append("inset_culling_mismatch")
            if source.get("mask") == 1 and source.get("line_thickness") != -1: issues.append("all_mask_not_full_frame")
            if not finite(source.get("fade")) or not 0 <= source["fade"] <= 1: issues.append("inset_fade_invalid")
        for light in row.get("uv", []):
            for key in ("clock", "power", "speed_x", "speed_y", "offset_x", "offset_y"):
                if not finite(light.get(key)): issues.append("uv_nonfinite_" + key)
            if light.get("matches_expected") is not True: issues.append("uv_publication_mismatch")
        if row.get("errors"): issues.append("frame_assertions")
        if first_time is None: first_time = row.get("time")
        last_time = row.get("time"); previous = row
    if count == 0: issues.append("no_frames")
    if terminal.get("frames") != count: issues.append("frame_count_mismatch")
    if not finite(first_time) or first_time > .1: issues.append("missing_start")
    if not finite(last_time) or not finite(terminal.get("duration")) or last_time < terminal["duration"] - .1:
        issues.append("missing_end")
    if terminal.get("console_errors", 0): issues.append("console_errors")
    if terminal.get("console_warnings", 0): issues.append("console_warnings")
    unsupported = terminal.get("unsupported", [])
    return {"schema": SCHEMA, "case_id": case["id"], "status": "failed" if issues else "unsupported" if unsupported else "passed",
            "issues": sorted(set(issues)), "unsupported": unsupported, "frames": count,
            "first_time": first_time, "last_time": last_time, "official_pixel_equality": False}


def unwrap(value):
    if not isinstance(value, dict) or value.get("success") is False or value.get("ok") is False or value.get("isError"):
        raise RuntimeError("Engine operation failed: " + str(value))
    if value.get("success") is True and isinstance(value.get("data"), dict):
        value = value["data"].get("result")
    if isinstance(value, str): value = json.loads(value)
    if not isinstance(value, dict): raise RuntimeError("Missing structured engine acknowledgement")
    if value.get("error") or value.get("success") is False or value.get("ok") is False:
        raise RuntimeError("Engine operation failed: " + str(value))
    return value


def checkpoint(out, case_id, status, **data):
    with (out / "checkpoint.jsonl").open("a", encoding="utf-8") as stream:
        stream.write(json.dumps({"case_id": case_id, "status": status, **data}, allow_nan=False) + "\n")
        stream.flush()


def read_checkpoint(path):
    states = {}
    if Path(path).is_file():
        with Path(path).open(encoding="utf-8") as stream:
            for line in stream:
                row = json.loads(line)
                if "case_id" not in row or "status" not in row: raise ValueError("Malformed checkpoint")
                states[row["case_id"]] = row
    return states


def prepare_guard(template, root, run_id, data_only=False):
    def replace_once(text, old, new):
        if text.count(old) != 1:
            raise ValueError("Reviewed guard template changed: " + old)
        return text.replace(old, new, 1)
    for pattern, replacement in ((r'^const string root = .*?;$', 'const string root = ' + json.dumps(root) + ';'),
                                 (r'^string runId = .*?;$', 'string runId = ' + json.dumps(run_id) + ';')):
        template, count = re.subn(pattern, lambda match: replacement, template, flags=re.M)
        if count != 1: raise ValueError("Reviewed guard root/run ID declaration changed")
    if data_only:
        template = replace_once(template, 'string previousAuditMarker = UnityEditor.SessionState.GetString(key, "");',
            'string previousAuditMarker = UnityEditor.SessionState.GetString(key, "");\n'
            'const string startupEnvironment = "UMA_FIDELITY_DATA_ONLY_STARTUP";\n'
            'string savedStartupEnvironment = Environment.GetEnvironmentVariable(startupEnvironment, EnvironmentVariableTarget.Process);')
        template = replace_once(template, 'touched = true;', 'touched = true;\n'
            '    Environment.SetEnvironmentVariable(startupEnvironment, "1", EnvironmentVariableTarget.Process);')
        template = replace_once(template, 'Try("original config references",',
            'Try("scan startup environment", () => Environment.SetEnvironmentVariable(startupEnvironment, savedStartupEnvironment, EnvironmentVariableTarget.Process));\n'
            '        Try("original config references",')
    return template


def validate_run_arguments(args):
    if any(type(value) is not int or value <= 0 for value in (args.timeout, args.fps, args.width, args.height)):
        raise ValueError("Positive timeout, fps and capture dimensions required")
    if args.width * args.height > 64 * 1024 * 1024:
        raise ValueError("Capture exceeds diagnostic pixel limit")


def run(args):
    # Explicit opt-in, reviewed external guard template, one new guarded Play per case.
    validate_run_arguments(args)
    plan_path = Path(args.plan).resolve(strict=True); document = read(plan_path)
    if document.get("schema") != SCHEMA: raise ValueError("Unsupported plan")
    inv = local_module("live_catalog_inventory", "live_inventory.py")
    inv.verify_sources(document["sources"])
    guard_path = Path(args.guard).resolve(strict=True)
    guard = guard_path.read_text(encoding="utf-8-sig")
    for marker in ('"UmaViewer.ExternalJPGuard"', 'DisableDomainReload', 'SnapshotNative', 'originalReadGuard', 'Config.local-only.json'):
        if marker not in guard: raise ValueError("Not the reviewed local-only guard template")
    out = Path(args.out).resolve()
    if args.resume:
        state = read(out / "run.json")
        if (state["plan_sha256"] != sha(plan_path) or state["guard_sha256"] != sha(guard_path)
                or state.get("observer_sha256") != sha(Path(__file__).with_name("live_catalog_observer.cs.txt"))
                or state.get("console_sha256") != sha(Path(__file__).with_name("live_catalog_console.cs.txt"))
                or state.get("runner_sha256") != sha(__file__)):
            raise ValueError("Plan, guard or observer changed; cannot resume")
    else:
        out = inv.new_output(out)
        write(out / "run.json", {"schema": SCHEMA, "plan": str(plan_path), "plan_sha256": sha(plan_path),
                                "guard": str(guard_path), "guard_sha256": sha(guard_path),
                                "observer_sha256": sha(Path(__file__).with_name("live_catalog_observer.cs.txt")),
                                "console_sha256": sha(Path(__file__).with_name("live_catalog_console.cs.txt")),
                                "runner_sha256": sha(__file__)})
    states = read_checkpoint(out / "checkpoint.jsonl")
    mcp = local_module("live_catalog_unity", "unity_mcp.py")
    client = mcp.UnityMcp(timeout=90)
    control = 'var g=AppDomain.CurrentDomain.GetData("UmaViewer.ExternalJPGuard") as Func<string,object>; if(g==null)return new {error="Guard unavailable"}; return g(ACTION);'
    selected = [c for c in document["cases"] if not args.music_id or c["music_id"] in args.music_id]
    if args.music_id and set(args.music_id) - {c["music_id"] for c in selected}:
        raise ValueError("Requested music ID is not in this plan")
    template = Path(__file__).with_name("live_catalog_observer.cs.txt").read_text(encoding="utf-8")
    console_template = Path(__file__).with_name("live_catalog_console.cs.txt").read_text(encoding="utf-8")
    console_control = 'var g=AppDomain.CurrentDomain.GetData("UmaViewer.LiveCatalogConsole") as Func<string,object>; if(g==null)return new {error="Diagnostic owner unavailable"}; var state=Newtonsoft.Json.Linq.JObject.FromObject(g("status")); if((string)state["runId"]!=RUN_ID)throw new InvalidOperationException("Foreign diagnostic owner"); return g(ACTION);'
    for case in selected:
        prior = states.get(case["id"], {})
        if prior.get("status") in ("running", "cleanup_unconfirmed", "source_changed"):
            raise RuntimeError("Prior attempt needs explicit cleanup inspection before resuming: " + str(prior))
        if states.get(case["id"], {}).get("status") in ("passed", "unsupported", "blocked", "failed"): continue
        if case["blockers"]:
            checkpoint(out, case["id"], "blocked", reasons=case["blockers"]); continue
        inv.verify_sources(document["sources"])
        headroom = memory()
        if not enough_memory(headroom):
            checkpoint(out, case["id"], "memory_unrun", memory=headroom); break
        state = client.resource("mcpforunity://editor/state")
        data = state.get("data") or {}
        if state.get("success") is not True or not data.get("advice", {}).get("ready_for_tools"):
            raise RuntimeError("Unity readiness was not confirmed")
        if data.get("editor", {}).get("play_mode", {}).get("is_playing") or data.get("tests", {}).get("is_running"):
            raise RuntimeError("Another Play or test session owns Unity")
        attempt = out / (case["id"] + "-" + str(time.time_ns()))
        attempt.mkdir()
        root = attempt.as_posix()
        before = source_snapshot()
        write(attempt / "source-before.json", before)
        arm = prepare_guard(guard, root, attempt.name, getattr(args, "data_only_startup", False))
        (attempt / "arm.cs.txt").write_text(arm, encoding="utf-8")
        request = {"schema": SCHEMA, "case": case, "catalog": document["catalog"], "out": root,
                   "fps": args.fps, "width": args.width, "height": args.height}
        write(attempt / "request.json", request)
        observer = template.replace("$REQUEST", "System.IO.File.ReadAllText(" + json.dumps((attempt / "request.json").as_posix()) + ")")
        (attempt / "observer.cs.txt").write_text(observer, encoding="utf-8")
        diagnostic_request = {"out": root, "run_id": attempt.name, "case_id": case["id"]}
        write(attempt / "console-request.json", diagnostic_request)
        diagnostic_body = console_template.replace("$REQUEST", "System.IO.File.ReadAllText(" +
            json.dumps((attempt / "console-request.json").as_posix()) + ")")
        (attempt / "console.cs.txt").write_text(diagnostic_body, encoding="utf-8")
        diagnostic_control = console_control.replace("RUN_ID", json.dumps(attempt.name))
        checkpoint(out, case["id"], "running", attempt=root)
        armed = False; diagnostic_started = False; failure = None
        try:
            # The collector remains attached through guard cleanup; normal logging is unchanged.
            diagnostic_started = True
            started = unwrap(client.execute(diagnostic_body))
            write(attempt / "console-start.json", started)
            if started.get("started") is not True or started.get("runId") != attempt.name:
                raise RuntimeError("Full-attempt diagnostic ownership was not confirmed")
            # Keep cleanup enabled even if an acknowledgement is lost after the arm side effect.
            armed = True
            result = unwrap(client.execute(arm)); write(attempt / "armed.json", result)
            if not result.get("armed") or not result.get("safe"): raise RuntimeError("Guard not safely armed")
            armed = True
            write(attempt / "enter.json", unwrap(client.execute(control.replace("ACTION", '"enter"'))))
            deadline = time.monotonic() + args.timeout
            while True:
                if not record_headroom(attempt, "startup"): raise RuntimeError("Memory floor reached during startup")
                diagnostics = unwrap(client.execute(diagnostic_control.replace("ACTION", '"status"')))
                if diagnostics.get("errors", 0) or diagnostics.get("write_error"):
                    raise RuntimeError("Console error during guarded startup")
                status = unwrap(client.execute(control.replace("ACTION", '"status"')))
                if status.get("runId") != attempt.name or not status.get("safe") or not status.get("armed"):
                    raise RuntimeError("Guard ownership changed")
                if status.get("playing") and status.get("mainReady"):
                    ready = unwrap(client.execute('return new {ready=UmaViewerMain.Instance != null && UmaViewerMain.Instance.InitializationComplete && UmaViewerBuilder.Instance != null && UmaViewerBuilder.Instance.ShaderList != null && UmaViewerBuilder.Instance.ShaderList.Count > 0 && UmaViewerUI.Instance != null && UmaViewerMain.Instance.Lives != null && UmaViewerMain.Instance.Lives.Count > 0};'))
                    if ready.get("ready") is True: break
                if time.monotonic() > deadline: raise TimeoutError("Guarded startup timed out")
                time.sleep(1)
            write(attempt / "observer-start.json", unwrap(client.execute(observer)))
            while not (attempt / "terminal.json").is_file():
                if not record_headroom(attempt, "live"): raise RuntimeError("Memory floor reached during live")
                if (attempt / "console-attempt.jsonl").is_file():
                    with (attempt / "console-attempt.jsonl").open(encoding="utf-8") as messages:
                        for line in messages:
                            # A writer may still be flushing its newest line; only complete records
                            # are actionable. The final receipt still validates all diagnostics.
                            if not line.endswith("\n"): continue
                            item = json.loads(line)
                            if item.get("type") in ("Error", "Exception", "Assert"):
                                raise RuntimeError("Console error during guarded live: " + item.get("message", ""))
                if time.monotonic() > deadline: raise TimeoutError("Live observer timed out")
                time.sleep(1)
        except BaseException as error:
            failure = f"{type(error).__name__}: {error}"
            write(attempt / "driver-error.json", {"error": failure})
        finally:
            if armed:
                # Observer owns only this new live; leave keeps safe Config until all OnDestroy work ends.
                try:
                    owned = unwrap(client.execute('var g=AppDomain.CurrentDomain.GetData("UmaViewer.ExternalJPGuard") as Func<string,object>; return g == null ? new {absent=true} : g("status");'))
                    if owned.get("runId") != attempt.name:
                        raise RuntimeError("Guard unavailable or not this attempt; no foreign state was changed")
                    client.execute('var stop=AppDomain.CurrentDomain.GetData("UmaViewer.LiveCatalogObserver") as Action; stop?.Invoke(); return new {stopped=true};')
                    write(attempt / "leave.json", unwrap(client.execute(control.replace("ACTION", '"leave"'))))
                    deadline = time.monotonic() + 120
                    while not [p for p in attempt.glob("cleanup-*.json") if not p.name.startswith("cleanup-before")]:
                        if time.monotonic() > deadline: raise TimeoutError("Guard cleanup receipt missing")
                        time.sleep(1)
                except BaseException as error:
                    failure = (failure or "") + f"; cleanup: {error}"
            if diagnostic_started:
                # Never detach on an unconfirmed Play teardown. The callback stays reachable for recovery.
                try:
                    receipts = [read(p) for p in attempt.glob("cleanup-*.json") if not p.name.startswith("cleanup-before")]
                    diagnostic_action = "finish" if receipts and receipts[-1].get("confirmed") else "cancel" if not armed else None
                    if diagnostic_action is None:
                        raise RuntimeError("Guard cleanup is unconfirmed; full-attempt diagnostics retained")
                    completed = unwrap(client.execute(diagnostic_control.replace("ACTION", json.dumps(diagnostic_action))))
                    write(attempt / "console-stop.json", completed)
                except BaseException as error:
                    failure = (failure or "") + f"; diagnostics: {error}"
        diagnostics = read(attempt / "console-attempt.json") if (attempt / "console-attempt.json").is_file() else {}
        receipts = [read(p) for p in attempt.glob("cleanup-*.json") if not p.name.startswith("cleanup-before")]
        cleanup = receipts[-1] if receipts else {}
        if not cleanup.get("confirmed") or not cleanup.get("nativeUnchanged"):
            checkpoint(out, case["id"], "cleanup_unconfirmed", attempt=root, error=failure); break
        after = source_snapshot()
        write(attempt / "source-after.json", after)
        changed = [path for path in sorted(set(before) | set(after)) if before.get(path) != after.get(path)]
        write(attempt / "source-preservation.json", {"changed": changed, "files_before": len(before), "files_after": len(after)})
        if changed:
            checkpoint(out, case["id"], "source_changed", attempt=root, changed=changed)
            break
        if failure and "Memory floor" in failure:
            checkpoint(out, case["id"], "memory_blocked", attempt=root, error=failure)
            break
        if not (attempt / "terminal.json").is_file():
            checkpoint(out, case["id"], "failed", attempt=root, error=failure or "no terminal"); continue
        terminal = read(attempt / "terminal.json")
        with (attempt / "frames.jsonl").open(encoding="utf-8") as stream:
            validation = validate_observations(case, terminal, (json.loads(line) for line in stream), cleanup, diagnostics)
        if failure:
            validation["status"] = "failed"; validation["issues"].append(failure)
        write(attempt / "validation.json", validation)
        checkpoint(out, case["id"], validation["status"], attempt=root, issues=validation["issues"])
    states = read_checkpoint(out / "checkpoint.jsonl")
    result = [{"case_id": c["id"], "music_id": c["music_id"], **states.get(c["id"], {"status": "unrun"})} for c in document["cases"]]
    write(out / ("summary-" + str(time.time_ns()) + ".json"), {"schema": SCHEMA, "cases": result,
        "counts": dict(Counter(c["status"] for c in result)), "official_pixel_equality": False})
    print(json.dumps(dict(Counter(c["status"] for c in result))))
    return 0 if all(c["status"] == "passed" for c in result) else 2


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    p = commands.add_parser("plan")
    p.add_argument("--catalog", required=True); p.add_argument("--out", required=True)
    p.add_argument("--max-bundle-bytes", type=int, default=256 * 1024 * 1024)
    p.add_argument("--prior-plan", help="Reuse completed projections only after source identity and each native bundle SHA are reverified")
    p.add_argument("--contexts", help="JSON case-ID map of explicit recommended/story/snapshot/free-choice roster contexts; no automatic cast substitutions")
    p.add_argument("--seconds", type=int, default=0, help="Optional between-bundle time budget; all unrun bundles remain explicit")
    r = commands.add_parser("run")
    r.add_argument("--plan", required=True); r.add_argument("--out", required=True); r.add_argument("--guard", required=True)
    r.add_argument("--data-only-startup", action="store_true", help="Guarded editor only: omit unrelated browser thumbnails/menu rows, retain all live data/rendering")
    r.add_argument("--resume", action="store_true"); r.add_argument("--music-id", type=int, nargs="*")
    r.add_argument("--timeout", type=int, default=900); r.add_argument("--fps", type=int, default=60)
    r.add_argument("--width", type=int, default=960); r.add_argument("--height", type=int, default=540)
    args = parser.parse_args(argv)
    if not sys.flags.isolated: parser.error("Use Python -I")
    return plan(args) if args.command == "plan" else run(args)


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except (RuntimeError, ValueError, OSError) as error:
        print(f"{type(error).__name__}: {error}", file=sys.stderr)
        raise SystemExit(2)
