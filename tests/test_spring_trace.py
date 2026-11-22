"""Synthetic offline measurement contracts; never loads Unity or certifies native physics."""
import copy
import importlib.util
import io
import json
import math
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

MODULE = Path(__file__).resolve().parents[1] / "tools/fidelity/analyze_spring_trace.py"
spec = importlib.util.spec_from_file_location("spring_trace", MODULE)
analyzer = importlib.util.module_from_spec(spec)
spec.loader.exec_module(analyzer)


def xyz(x=0, y=0, z=0):
    return dict(x=x, y=y, z=z)


def quat(degrees=0):
    return dict(x=0, y=0, z=math.sin(math.radians(degrees) / 2), w=math.cos(math.radians(degrees) / 2))


def row(phase, frame=10, *, dt=0.02, world=None, rotation=0, camera=0, steps=1):
    return dict(sequence=0, frame=frame, spring=-7, camera=camera, steps=steps if phase == "integrate" else 0,
        phase=phase, root="SyntheticEar", time=float(frame), delta=dt, unscaledDelta=dt,
        requestedDelta=dt if phase in ("before-simulate", "integrate", "after-simulate") else 0,
        timeVariable=dt * 60 if phase == "integrate" else 0, wallTime=float(frame), focused=True,
        active=True, enabled=True, external=True, skirtOwned=False, physics=True, ikEnabled=False,
        parentPosition=xyz(), parentScale=xyz(1, 1, 1), parentRotation=quat(),
        cameraPosition=xyz(), cameraRotation=quat(), fov=60 if camera else 0,
        particles=[dict(bone="EarTip", parent=-1, position=xyz(), previous=xyz(), world=world or xyz(),
                        local=xyz(), restPosition=xyz(), worldRotation=quat(rotation), localRotation=quat(),
                        restRotation=quat(), collision=False)])


def step(frame=10, dt=0.02, steps=1):
    phases = ["before-prepare", "after-prepare", "before-simulate"]
    if dt > 0:
        phases.append("integrate")
    return [row(p, frame, dt=dt, steps=steps) for p in phases + ["after-simulate"]]


def stable():
    return [row("begin"), *step(), row("late"), row("render", camera=5)]


class SpringTraceTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.directory = Path(self.tmp.name) / "input"
        self.directory.mkdir()

    def write(self, rows, **changes):
        rows = copy.deepcopy(rows)
        for sequence, sample in enumerate(rows):
            sample["sequence"] = sequence
        meta = dict(schema=analyzer.SCHEMA, status="completed", reason="", actor="SyntheticActor", charaId=7,
                    unityVersion="2022.3.synthetic", firstFrame=10, lastFrame=11, requestedFrames=1,
                    samples=len(rows), captureDelta=0, timeScale=1, runInBackground=False, timingUnchanged=True,
                    focusEvents=[dict(frame=10, wallTime=10.0, focused=True)])
        meta.update(changes)
        (self.directory / "trace.json").write_text(json.dumps(meta), encoding="utf-8")
        (self.directory / "samples.jsonl").write_text("".join(json.dumps(r) + "\n" for r in rows), encoding="utf-8")
        return rows

    def analyze(self, **kwargs):
        return analyzer.analyze(self.directory, 0.00001, 0, **kwargs)

    def test_original_overwrite_measures_world_and_parent_relative_position_rotation(self):
        rows = stable()
        for sample in rows[-2:]:
            sample["particles"][0]["world"] = xyz(3, 4)
            sample["particles"][0]["worldRotation"] = quat(30)
        self.write(rows)
        result = self.analyze()
        self.assertTrue(result["valid"], result["issues"])
        for phase in ("late", "render"):
            stat = result["metrics"][phase + ".worldPosition"]
            self.assertEqual((stat["maximum"], stat["aboveThreshold"], stat["springSamples"], stat["unityFrames"]), (5, 1, 1, 1))
            self.assertAlmostEqual(result["metrics"][phase + ".worldRotationDegrees"]["maximum"], 30)
            self.assertEqual(result["metrics"][phase + ".parentRelativePosition"]["maximum"], 5)

    def test_zero_delta_cache_path_and_exact_zero_are_not_integration(self):
        self.write([row("begin"), *step(dt=0), row("late"), row("render", camera=5)])
        result = self.analyze()
        self.assertTrue(result["valid"], result["issues"])
        self.assertEqual(result["counts"]["integrate"], 0)
        self.assertEqual(result["counts"]["zeroDeltaSimulationCalls"], 1)
        self.assertEqual(result["metrics"]["late.worldPosition"]["exactZero"], 1)
        self.assertEqual(result["metrics"]["late.worldRotationDegrees"]["maximum"], 0)
        self.assertFalse(result["parity"])
        self.assertFalse(result["replay"]["executed"])

    def test_parent_rigid_motion_is_not_relative_deformation(self):
        rows = stable()
        for r in rows:
            r["particles"][0]["world"] = xyz(1)
        for r in rows[-2:]:
            r["parentPosition"] = xyz(4)
            r["parentRotation"] = quat(90)
            r["particles"][0]["world"] = xyz(4, 1)
            r["particles"][0]["worldRotation"] = quat(90)
        self.write(rows)
        result = self.analyze()
        self.assertTrue(result["valid"])
        self.assertGreater(result["metrics"]["late.worldPosition"]["maximum"], 3)
        self.assertLess(result["metrics"]["late.parentRelativePosition"]["maximum"], 1e-14)
        self.assertEqual(result["metrics"]["late.parentRelativeRotationDegrees"]["maximum"], 0)

    def test_threshold_is_supplied_and_subthreshold_noise_not_hidden(self):
        rows = stable(); rows[-2]["particles"][0]["world"] = xyz(0.000001)
        self.write(rows)
        stat = self.analyze()["metrics"]["late.worldPosition"]
        self.assertEqual(stat["aboveThreshold"], 0)
        self.assertEqual(stat["nonzeroAtOrBelowThreshold"], 1)
        self.assertEqual(stat["minNonzero"], 0.000001)
        for value in (-1, float("nan"), float("inf")):
            with self.assertRaises(ValueError): analyzer.analyze(self.directory, value, 0)

    def test_focus_loss_only_and_complete_roundtrip(self):
        for regained in (False, True):
            rows = stable()
            rows += [row("late", 11), row("render", 11, camera=5), row("late", 12), row("render", 12, camera=5)]
            for r in rows:
                r["focused"] = r["frame"] == 10 or (regained and r["frame"] == 12)
            events = [dict(frame=10, wallTime=10.0, focused=True), dict(frame=11, wallTime=11.0, focused=False)]
            if regained: events.append(dict(frame=12, wallTime=12.0, focused=True))
            self.write(rows, lastFrame=13, requestedFrames=3, focusEvents=events)
            result = self.analyze()
            self.assertTrue(result["valid"], result["issues"])
            self.assertEqual(result["focus"]["roundTrips"], int(regained))
            self.assertEqual(result["focus"]["losses"], 1)

    def test_no_same_frame_pair_is_invalid_not_zero_displacement(self):
        self.write([row("begin"), *step(), row("late", 11), row("render", 11, camera=5)])
        result = self.analyze()
        self.assertFalse(result["valid"])
        self.assertIn("no_same_frame_pose_pairs", result["issues"])
        self.assertEqual(result["metrics"], {})
        self.assertEqual(result["observations"]["lateWithoutSameFrameSolve"], 1)

    def test_substeps_cameras_and_internal_iterations_count_separately(self):
        rows = [row("begin"), *step(dt=0.013, steps=3), *step(dt=0.027, steps=0), row("late"),
                row("render", camera=5), row("render", camera=6), row("render", camera=5)]
        self.write(rows)
        sink = io.StringIO()
        result = self.analyze(dt_sink=sink)
        self.assertTrue(result["valid"], result["issues"])
        self.assertEqual(result["counts"]["integrate"], 2)
        self.assertEqual(result["counts"]["integrationIterations"], 3)
        self.assertEqual(result["counts"]["integrationEventsWithZeroIterations"], 1)
        self.assertEqual(result["observations"]["multipleSolveSpringFrames"], 1)
        self.assertEqual(result["observations"]["supersededSubstepSolves"], 1)
        self.assertEqual(result["observations"]["repeatedSameCameraObservations"], 1)
        self.assertEqual(result["metrics"]["late.worldPosition"]["springSamples"], 1)
        self.assertEqual(result["metrics"]["render.worldPosition"]["springSamples"], 3)
        self.assertEqual(result["metrics"]["render.worldPosition"]["unityFrames"], 1)
        deltas = [json.loads(line) for line in sink.getvalue().splitlines()]
        self.assertEqual([d["requestedDelta"] for d in deltas], [0.013, 0.027])
        self.assertEqual([d["occurrence"] for d in deltas], [1, 2])

    def test_legal_resets_and_disabled_observations_not_duplicate_errors(self):
        rows = [row("begin"), row("reset"), row("reset"), *step(), row("late"), row("render", camera=5)]
        rows += [row("late", 11), row("render", 11, camera=5)]
        for r in rows[-2:]: r["active"] = False
        self.write(rows, lastFrame=12, requestedFrames=2)
        result = self.analyze()
        self.assertTrue(result["valid"], result["issues"])
        self.assertEqual(result["counts"]["reset"], 2)

    def test_nonfinite_fields_and_zero_parent_scale_fail_closed(self):
        for key in ("world", "position", "previous", "restPosition"):
            rows = stable(); rows[-2]["particles"][0][key]["x"] = float("nan")
            self.write(rows)
            self.assertFalse(self.analyze()["valid"], key)
        rows = stable(); rows[-2]["delta"] = float("inf")
        self.write(rows); self.assertFalse(self.analyze()["valid"])
        rows = stable(); rows[-2]["parentScale"]["x"] = 0
        self.write(rows); self.assertIn("comparison_unavailable", self.analyze()["issues"])

    def test_changed_timing_and_explicit_identity_expectations(self):
        self.write(stable(), timingUnchanged=False)
        self.assertIn("timing_changed", self.analyze()["issues"])
        self.write(stable(), captureDelta=0.02, timeScale=0.5, runInBackground=True)
        result = self.analyze()
        self.assertTrue(result["valid"])
        self.assertFalse(result["normalTimingReported"])
        self.assertEqual(result["trace"]["captureDelta"], 0.02)
        for expected in (dict(actor="other"), dict(charaId=8), dict(scene="unavailable")):
            self.assertIn("expected_identity_mismatch", self.analyze(expected=expected)["issues"])
        rows = stable(); rows[2]["actor"] = "other"
        self.write(rows); self.assertIn("sample_identity_mismatch", self.analyze()["issues"])

    def test_duplicate_out_of_order_missing_and_truncated_phases(self):
        mutations = []
        rows = stable(); rows.insert(3, copy.deepcopy(rows[2])); mutations.append(rows)
        rows = stable(); rows.insert(5, copy.deepcopy(rows[4])); mutations.append(rows)
        rows = stable(); rows.insert(-1, copy.deepcopy(rows[-2])); mutations.append(rows)
        rows = stable(); rows[1], rows[2] = rows[2], rows[1]; mutations.append(rows)
        rows = stable(); del rows[2]; mutations.append(rows)
        rows = stable(); del rows[3]; mutations.append(rows)
        for rows in mutations:
            self.write(rows)
            self.assertFalse(self.analyze()["valid"])
        self.write(stable()[:-3])
        self.assertIn("incomplete_phase_pair", self.analyze()["issues"])
        self.write(stable())
        with (self.directory / "samples.jsonl").open("a") as stream: stream.write('{"frame":')
        self.assertIn("invalid_sample_prefix_only", self.analyze()["issues"])
        (self.directory / "trace.json").write_text('{"schema":')
        self.assertIn("invalid_metadata", self.analyze()["issues"])

    def test_sequence_duplicates_json_keys_gaps_counts_and_topology(self):
        for mutation in ("sequence", "json-key", "topology", "frame-gap", "count"):
            rows = stable()
            if mutation == "topology": rows[-2]["particles"][0]["bone"] = "other"
            if mutation == "frame-gap": rows += [row("late", 13)]
            written = self.write(rows, **(dict(lastFrame=14, requestedFrames=4) if mutation == "frame-gap" else {}))
            if mutation == "sequence":
                written[-1]["sequence"] -= 1
                (self.directory / "samples.jsonl").write_text("".join(json.dumps(r) + "\n" for r in written))
            if mutation == "json-key":
                path = self.directory / "samples.jsonl"
                path.write_text(path.read_text().replace('"sequence": 0', '"sequence": 0, "sequence": 0', 1))
            if mutation == "count":
                path = self.directory / "trace.json"; meta = json.loads(path.read_text()); meta["samples"] += 1; path.write_text(json.dumps(meta))
            self.assertFalse(self.analyze()["valid"], mutation)

    def test_missing_interior_spring_or_late_and_boundary_partial(self):
        rows = stable() + step(11) + [row("render", 11, camera=5)]
        self.write(rows, lastFrame=12, requestedFrames=2)
        self.assertIn("missing_late_or_spring_frame", self.analyze()["issues"])
        rows = [row("begin"), *step(11), row("late", 11), row("render", 11, camera=5), *step(12)]
        self.write(rows, lastFrame=12, requestedFrames=2)
        result = self.analyze()
        self.assertTrue(result["valid"], result["issues"])
        self.assertEqual(result["observations"]["unpairedBoundarySolves"], 1)

    def test_equal_tick_substeps_are_legal_but_missing_preparation_is_not(self):
        rows = [row("begin"), *step(), *step(), row("late"), row("render", camera=5)]
        self.write(rows)
        self.assertTrue(self.analyze()["valid"])
        rows = [row("begin"), row("before-simulate"), row("integrate"), row("after-simulate"), row("late")]
        self.write(rows)
        self.assertIn("simulation_without_prepare", self.analyze()["issues"])

    def test_automatic_no_prepare_substep_accounts_for_replaced_unobserved_solve(self):
        for observed in (False, True):
            rows = [row("begin"), *step()]
            if observed: rows.append(row("render", camera=5))
            rows += [*step()[2:], row("late"), row("render", camera=5)]
            for r in rows: r["external"] = False
            self.write(rows)
            result = self.analyze()
            self.assertTrue(result["valid"], result["issues"])
            self.assertEqual(result["counts"]["after-simulate"], 2)
            self.assertEqual(result["observations"]["automaticPreparationNotObservedThisFrame"], 1)
            self.assertEqual(result["observations"]["supersededSubstepSolves"], int(not observed))
            self.assertEqual(result["metrics"]["late.worldPosition"]["springSamples"], 1)
        self.write([row("begin"), *step(), *step(), row("late"), row("render", camera=5)])
        self.assertEqual(self.analyze()["observations"]["supersededSubstepSolves"], 1, "prepare and simulate must not double-count")

    def test_finite_delta_aggregate_overflow_is_invalid_and_json_safe(self):
        for steps in (1, 2, 3):
            rows = [row("begin")]
            for _ in range(steps):
                block = step(dt=1e308)
                for r in block: r["timeVariable"] = 1 if r["phase"] == "integrate" else 0
                rows += block
            rows += [row("late"), row("render", camera=5)]
            self.write(rows)
            sink = io.StringIO()
            result = self.analyze(dt_sink=sink)
            self.assertEqual(result["valid"], steps == 1, result["issues"])
            self.assertEqual(result["suppliedDelta"]["calls"], steps)
            self.assertEqual(result["suppliedDelta"]["maximum"], 1e308)
            self.assertEqual(result["suppliedDelta"]["sumAcrossSpringCalls"], 1e308 if steps == 1 else None)
            if steps > 1: self.assertEqual(result["issues"]["supplied_delta_sum_overflow"]["count"], 1)
            self.assertEqual([json.loads(line)["requestedDelta"] for line in sink.getvalue().splitlines()], [1e308] * steps)
            json.dumps(result, allow_nan=False)
            output = Path(self.tmp.name) / f"overflow-{steps}.json"
            command = [sys.executable, "-I", "-B", str(MODULE), str(self.directory), "--position-threshold", "0.00001",
                       "--rotation-threshold-degrees", "0", "--output", str(output)]
            process = subprocess.run(command, capture_output=True, text=True)
            self.assertEqual(process.returncode, 0 if steps == 1 else 2, process.stderr)
            self.assertEqual(analyzer.decode(output.read_bytes())["valid"], steps == 1)

    def test_invalid_metadata_overflow_and_truncation_leave_wellformed_cli_reports(self):
        import hashlib
        for index, invalid in enumerate(("captureDelta", "unknown_nested", "truncated")):
            self.write(stable())
            path = self.directory / "trace.json"
            raw = path.read_text()
            if invalid == "captureDelta": raw = raw.replace('"captureDelta": 0', '"captureDelta": 1e309')
            elif invalid == "unknown_nested": raw = raw[:-1] + ', "extra": {"value": -1e309}}'
            else: raw = raw[:-3]
            path.write_text(raw)
            digest = hashlib.sha256(path.read_bytes()).hexdigest()
            result = self.analyze()
            self.assertFalse(result["valid"])
            self.assertIn("invalid_metadata", result["issues"])
            self.assertNotIn("trace", result)
            self.assertEqual(result["traceSha256"], digest)
            json.dumps(result, allow_nan=False)
            output = Path(self.tmp.name) / f"invalid-meta-{index}.json"
            command = [sys.executable, "-I", "-B", str(MODULE), str(self.directory), "--position-threshold", "0.00001",
                       "--rotation-threshold-degrees", "0", "--output", str(output)]
            process = subprocess.run(command, capture_output=True, text=True)
            self.assertEqual(process.returncode, 2, process.stderr)
            written = analyzer.decode(output.read_bytes())
            self.assertFalse(written["valid"])
            self.assertIn("invalid_metadata", written["issues"])
            self.assertEqual(written["traceSha256"], digest)
            self.assertEqual(path.read_text(), raw)

    def test_render_before_late_and_missing_render_are_explicit_issues(self):
        rows = stable() + [*step(11), row("render", 11, camera=5), row("late", 11)]
        self.write(rows, lastFrame=12, requestedFrames=2)
        self.assertIn("render_before_late", self.analyze()["issues"])
        self.write(stable() + [row("late", 11)], lastFrame=12, requestedFrames=2)
        self.assertIn("missing_render_observation", self.analyze()["issues"])

    def test_manifest_scene_and_sample_scene_mismatch_is_not_accepted(self):
        rows = stable(); rows[2]["scene"] = "different"
        self.write(rows, scene="recorded")
        self.assertIn("sample_identity_mismatch", self.analyze()["issues"])

    def test_streaming_never_reads_whole_samples_file(self):
        from unittest.mock import patch
        self.write(stable())
        original = Path.read_bytes
        def checked(path):
            self.assertNotEqual(path.name, "samples.jsonl")
            return original(path)
        with patch.object(Path, "read_bytes", checked):
            self.assertTrue(self.analyze()["valid"])

    def test_cli_exclusive_output_and_partial_failure_exit(self):
        self.write(stable())
        output = Path(self.tmp.name) / "report.json"
        dt = Path(self.tmp.name) / "dt.jsonl"
        command = [sys.executable, "-I", str(MODULE), str(self.directory), "--position-threshold", "0.00001",
                   "--rotation-threshold-degrees", "0", "--output", str(output), "--retain-dt", str(dt)]
        first = subprocess.run(command, capture_output=True, text=True)
        self.assertEqual(first.returncode, 0, first.stderr)
        saved = output.read_bytes()
        self.assertEqual(subprocess.run(command, capture_output=True).returncode, 2)
        self.assertEqual(output.read_bytes(), saved)
        output.unlink(); dt.unlink()
        self.write(stable(), samples=999)
        self.assertEqual(subprocess.run(command, capture_output=True).returncode, 2)
        self.assertFalse(json.loads(output.read_text())["valid"])
        output.unlink(); dt.unlink()
        inside = self.directory / "new-report.json"
        inside_command = list(command); inside_command[inside_command.index("--output") + 1] = str(inside)
        self.assertEqual(subprocess.run(inside_command, capture_output=True).returncode, 2)
        self.assertFalse(inside.exists())


if __name__ == "__main__":
    unittest.main()
