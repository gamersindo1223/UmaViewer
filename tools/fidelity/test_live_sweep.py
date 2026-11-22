"""Unit tests for live_sweep: predicates, fingerprints and run diffs. No Unity required.

Fixtures mirror the receipt shapes the guarded runner actually emits (verified against the
live-nonlegacy-regression-20261119-11 receipt): live-observations rows with a `live` object,
owned-diagnostic-interval with liveFrames/listener counts/logs, and result.json.
"""
import importlib.util
import math
from pathlib import Path
import unittest

spec = importlib.util.spec_from_file_location("live_sweep", Path(__file__).with_name("live_sweep.py"))
sweep = importlib.util.module_from_spec(spec); spec.loader.exec_module(sweep)

IDENTITY = [0.0, 0.0, 0.0, 1.0]
TURNED = [0.0204796, 0.0043949, 0.0000629, 0.9997807]   # run11's measured Chest rotation at t=3.299


def observation(time, setup=True, music=1004, actors=18, native=True, stage=True):
    return {"live": {"musicId": music, "time": time, "setupComplete": setup, "nativeRendering": native,
                     "stagePresent": stage, "actors": actors, "paused": False}}


def passing():
    live = {"music_id": 1004, "members": 18}
    result = {"native_preserved": True, "cleanup": [{"errors": []}], "error": None}
    interval = {"frameCount": 130, "zeroListeners": 0, "multipleListeners": 0, "logs": [],
                "liveFrames": [{"rotation": IDENTITY}, {"rotation": TURNED}]}
    observations = [observation(0.0, setup=False), observation(1.0), observation(2.0), observation(3.3)]
    return live, result, interval, observations


class PredicateTests(unittest.TestCase):
    def evaluate(self, live, result, interval, observations):
        return sweep.evaluate(live, result, interval, observations)

    def test_real_run11_shape_passes_every_predicate(self):
        checks = self.evaluate(*passing())
        self.assertEqual({k for k, (ok, _) in checks.items() if not ok}, set())
        self.assertEqual(set(checks), set(sweep.PREDICATES))

    def test_each_predicate_is_independent_and_named(self):
        cases = {
            "startup_completed": lambda l, r, i, o: o.__setitem__(slice(None), [observation(0, setup=False)]),
            "actor_count": lambda l, r, i, o: o.__setitem__(slice(None), [observation(1, actors=3), observation(2, actors=3)]),
            "native_rendering": lambda l, r, i, o: o.__setitem__(slice(None), [observation(1, stage=False), observation(2, stage=False)]),
            "clock_advancing": lambda l, r, i, o: o.__setitem__(slice(None), [observation(2.0), observation(2.0)]),
            "bones_moving": lambda l, r, i, o: i.__setitem__("liveFrames", [{"rotation": IDENTITY}, {"rotation": IDENTITY}]),
            "single_listener": lambda l, r, i, o: i.__setitem__("multipleListeners", 1),
            "no_runtime_diagnostics": lambda l, r, i, o: i.__setitem__("logs", [{"type": "Warning", "message": "x"}]),
            "cleanup_confirmed": lambda l, r, i, o: r.__setitem__("native_preserved", False),
        }
        for predicate, breaker in cases.items():
            with self.subTest(predicate=predicate):
                live, result, interval, observations = passing()
                breaker(live, result, interval, observations)
                failed = {k for k, (ok, _) in self.evaluate(live, result, interval, observations).items() if not ok}
                self.assertIn(predicate, failed)

    def test_frozen_bind_pose_fails_even_when_clock_advances(self):
        # The exact symptom fixed this week: the song clock ran but nonlegacy bodies did not move.
        live, result, interval, observations = passing()
        interval["liveFrames"] = [{"rotation": IDENTITY}] * 11
        checks = self.evaluate(live, result, interval, observations)
        self.assertTrue(checks["clock_advancing"][0])
        self.assertFalse(checks["bones_moving"][0])

    def test_wrong_music_id_is_not_credited_as_startup(self):
        live, result, interval, observations = passing()
        observations[:] = [observation(1, music=1001), observation(2, music=1001)]
        self.assertFalse(self.evaluate(live, result, interval, observations)["startup_completed"][0])

    def test_missing_receipts_fail_rather_than_skip(self):
        live, _, _, observations = passing()
        checks = self.evaluate(live, None, None, observations)
        for name in ("single_listener", "no_runtime_diagnostics", "cleanup_confirmed", "bones_moving"):
            self.assertFalse(checks[name][0], name)

    def test_zero_frames_with_no_listener_failures_still_fails(self):
        live, result, interval, observations = passing()
        interval["frameCount"] = 0
        self.assertFalse(self.evaluate(live, result, interval, observations)["single_listener"][0])

    def test_quaternion_double_cover_is_zero_angle(self):
        q = [0.1, 0.2, 0.3, math.sqrt(1 - 0.14)]
        self.assertAlmostEqual(sweep.quaternion_angle(q, [-x for x in q]), 0.0, places=5)


class FingerprintAndCompareTests(unittest.TestCase):
    def row(self, music_id, **broken):
        live, result, interval, observations = passing()
        live["music_id"] = music_id
        observations[:] = [observation(t, music=music_id) for t in (1.0, 2.0, 3.3)]
        if broken.get("bones"): interval["liveFrames"] = [{"rotation": IDENTITY}] * 2
        if broken.get("warn"): interval["logs"] = [{"type": "Warning", "message": "atlas missing"}]
        checks = sweep.evaluate(live, result, interval, observations)
        return sweep.fingerprint(live, checks, result, interval)

    def test_fingerprint_status_and_first_diagnostic(self):
        self.assertEqual(self.row(1004)["status"], "passed")
        bad = self.row(1004, warn=True)
        self.assertEqual(bad["status"], "failed")
        self.assertEqual(bad["first_diagnostic"], "[Warning] atlas missing")

    def test_unrun_live_is_not_passed(self):
        live, _, _, observations = passing()
        checks = sweep.evaluate(live, None, None, observations)
        self.assertEqual(sweep.fingerprint(live, checks, None, None)["status"], "unrun")

    def test_compare_reports_regression_improvement_and_membership(self):
        baseline = [self.row(1001), self.row(1004, bones=True), self.row(1007)]
        current = [self.row(1001, warn=True), self.row(1004), self.row(1010)]
        report = sweep.compare(baseline, current)
        self.assertEqual([r["music_id"] for r in report["regressions"]], [1001])
        self.assertEqual(report["regressions"][0]["predicates"], ["no_runtime_diagnostics"])
        self.assertEqual([r["music_id"] for r in report["improvements"]], [1004])
        self.assertEqual(report["only_in_baseline"], [1007])
        self.assertEqual(report["only_in_current"], [1010])

    def test_persistent_failure_is_reported_not_hidden_as_unchanged_pass(self):
        report = sweep.compare([self.row(1004, warn=True)], [self.row(1004, warn=True)])
        self.assertEqual(report["unchanged_failures"], [1004])
        self.assertEqual(report["regressions"], [])

    def test_summary_counts_failing_predicates(self):
        summary = sweep.summarize([self.row(1001), self.row(1004, warn=True), self.row(1007, bones=True)])
        self.assertEqual(summary["status"], {"passed": 1, "failed": 2})
        self.assertEqual(summary["failing_predicate_counts"], {"no_runtime_diagnostics": 1, "bones_moving": 1})

    def test_lost_transport_is_a_harness_error_not_a_broken_live(self):
        # The pilot control (1004, a known-good live) failed only because MCP disconnected.
        live, _, interval, observations = passing()
        result = {"native_preserved": True, "cleanup": [{"errors": []}],
                  "error": '{"success": false, "error": "No Unity instances are currently connected. Start Unity"}'}
        checks = sweep.evaluate(live, result, interval, observations)
        self.assertEqual(sweep.fingerprint(live, checks, result, interval)["status"], "harness_error")

    def test_a_real_runtime_diagnostic_is_not_misread_as_transport(self):
        live, result, interval, observations = passing()
        result["error"] = "Ordinary startup emitted a diagnostic; retained raw console and runtime state"
        interval["logs"] = [{"type": "Error", "message": "Shader error X4571"}]
        checks = sweep.evaluate(live, result, interval, observations)
        self.assertEqual(sweep.fingerprint(live, checks, result, interval)["status"], "failed")


class BindingTests(unittest.TestCase):
    """Binds the REAL reviewed templates into a private copy; a wrong bind would silently drive
    the wrong live, so assert the exact identity and that the originals are untouched."""
    HARNESS = Path("C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed")

    def setUp(self):
        import tempfile, shutil
        source = self.HARNESS / "scripts"
        if not (source / "play_ordinary_live_20261116_03.cs.txt").is_file():
            self.skipTest("reviewed external harness not present on this machine")
        self.root = Path(tempfile.mkdtemp())
        (self.root / "scripts").mkdir()
        for stem in ("play_ordinary_live", "observe_ordinary_live"):
            shutil.copy(source / f"{stem}_20261116_03.cs.txt", self.root / "scripts")
        self.originals = {p.name: p.read_bytes() for p in (self.root / "scripts").iterdir()}
        self.addCleanup(shutil.rmtree, self.root)

    def test_binds_exact_live_and_guard(self):
        guard = self.root / "sweep-guard-x"
        bound = sweep.bind_scripts(self.root, guard, 1105, "x")
        play = bound["play_ordinary_live"].read_text(encoding="utf-8")
        observe = bound["observe_ordinary_live"].read_text(encoding="utf-8")
        self.assertIn("const int musicId = 1105;", play)
        self.assertNotIn("musicId = 1004", play)
        for text in (play, observe):
            self.assertIn(guard.as_posix(), text)
            self.assertNotIn(sweep.GUARD_MARKER, text)
        self.assertIn("must not use crowd environment overrides", play)
        for name, data in self.originals.items():
            self.assertEqual((self.root / "scripts" / name).read_bytes(), data, "reviewed template modified")

    def test_refuses_changed_template_instead_of_guessing(self):
        template = self.root / "scripts" / "play_ordinary_live_20261116_03.cs.txt"
        template.write_text(template.read_text(encoding="utf-8").replace(sweep.MUSIC_ID_LINE, "const int musicId = 7;"),
                            encoding="utf-8")
        with self.assertRaises(RuntimeError):
            sweep.bind_scripts(self.root, self.root / "g", 1105, "y")

    def test_never_overwrites_a_prior_binding(self):
        sweep.bind_scripts(self.root, self.root / "g", 1105, "z")
        with self.assertRaises(FileExistsError):
            sweep.bind_scripts(self.root, self.root / "g", 1105, "z")


if __name__ == "__main__":
    unittest.main()
