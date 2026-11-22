"""Offline helper fixtures; no Unity, native libraries or network calls."""
import importlib.util
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest
from unittest import mock

ROOT = Path(__file__).resolve().parents[1]
TOOL = ROOT / "tools/code_helper.py"
spec = importlib.util.spec_from_file_location("code_helper_under_test", TOOL)
helper = importlib.util.module_from_spec(spec)
spec.loader.exec_module(helper)


class CodeHelperTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="umaviewer_code_helper_")
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)

    def source(self, name, text):
        path = self.root / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8")
        return path

    def catalog(self):
        inv = helper.inventory_module()
        folder = self.root / "catalog"
        folder.mkdir()
        doc = {"phase": "catalog", "source_id": "fixture", "shows": [
            {"music_id": 41, "titles": [{"title": "Fixture Song"}], "official_has_live": True},
            {"music_id": 52, "titles": [], "official_has_live": False,
             "settings_status": "missing_or_unextracted"}]}
        inv.write_json(folder / "catalog.json", doc)
        inv.write_json(folder / "manifest.json", {"format": inv.FORMAT, "version": inv.VERSION,
            "phase": "catalog", "status": "complete_offline_phase", "source_id": "fixture",
            "files": {"catalog.json": inv.fingerprint(folder / "catalog.json")}})
        return folder

    def test_literal_search_and_line_numbers(self):
        self.source("Assets/Scripts/Test.cs", chr(10).join(("class A {}", "A.B();", "AxB();", "")))
        result = helper.find_text(self.root, "A.B")
        self.assertEqual(result["matches"], [{"path": "Assets/Scripts/Test.cs", "line": 2, "text": "A.B();"}])
        self.assertFalse(result["truncated"])

    def test_case_insensitive_limit_is_explicit(self):
        self.source("Assets/Scripts/Test.cs", chr(10).join(("Owner", "OWNER", "owner", "")))
        result = helper.find_text(self.root, "owner", limit=2, ignore_case=True)
        self.assertEqual(len(result["matches"]), 2)
        self.assertTrue(result["truncated"])
        self.assertEqual(len(helper.find_text(self.root, "owner")["matches"]), 1)

    def test_empty_query_and_invalid_limits_fail(self):
        for text, limit in (("", 1), ("a", 0), ("a", 501)):
            with self.subTest(text=text, limit=limit), self.assertRaises(ValueError):
                helper.find_text(self.root, text, limit=limit)

    def test_configuration_and_caches_are_not_searched(self):
        self.source("Config.json", "secret needle")
        self.source("Library/A.cs", "needle")
        self.source("Assets/Scripts/__pycache__/A.py", "needle")
        self.source("Assets/Scripts/A.cs", "needle")
        found = helper.find_text(self.root, "needle", scope="all")["matches"]
        self.assertEqual([item["path"] for item in found], ["Assets/Scripts/A.cs"])

    def test_large_and_binary_files_report_skips(self):
        self.source("Assets/Scripts/Large.cs", "needle" * 20)
        self.source("Assets/Scripts/Binary.cs", "").write_bytes(bytes((255, 254)) + b"needle")
        with mock.patch.object(helper, "MAX_BYTES", 100):
            result = helper.find_text(self.root, "needle")
        self.assertEqual(result["matches"], [])
        self.assertEqual({item["reason"] for item in result["skipped_files"]}, {"not_utf8", "file_size_budget"})

    def test_symlink_candidate_is_not_opened(self):
        path = self.source("Assets/Scripts/A.cs", "needle")
        original = Path.is_symlink
        with mock.patch.object(Path, "is_symlink", lambda value: value == path or original(value)):
            self.assertEqual(helper.find_text(self.root, "needle")["matches"], [])

    def test_git_commands_are_read_only_and_optional_locks_disabled(self):
        def run(command, **kwargs):
            self.assertEqual(kwargs["env"]["GIT_OPTIONAL_LOCKS"], "0")
            self.assertNotIn("shell", kwargs)
            return subprocess.CompletedProcess(command, 0, "fixture" + chr(10), "")
        with mock.patch.object(helper.subprocess, "run", side_effect=run) as called:
            self.assertTrue(helper.git_status(self.root)["read_only"])
        self.assertEqual([call.args[0][3:] for call in called.call_args_list], [
            ["branch", "--show-current"], ["status", "--porcelain=v1", "--untracked-files=normal"],
            ["diff", "--stat", "--no-ext-diff"]])

    def test_catalog_retains_unavailable_shows_and_no_runtime_claim(self):
        result = helper.live_catalog(self.catalog())
        self.assertEqual(result["catalog_show_count"], 2)
        self.assertEqual(len(result["shows"]), 2)
        for name in ("runtime_verified", "current_native_sources_rechecked", "reference_pixels_verified"):
            self.assertFalse(result[name])

    def test_catalog_filter_preserves_bytes_and_mtimes(self):
        folder = self.catalog()
        before = {p.name: (p.read_bytes(), p.stat().st_mtime_ns) for p in folder.iterdir()}
        self.assertEqual([s["music_id"] for s in helper.live_catalog(folder, keyword="fixture song")["shows"]], [41])
        self.assertEqual(helper.live_catalog(folder, music_id=52)["shows"][0]["music_id"], 52)
        self.assertEqual(before, {p.name: (p.read_bytes(), p.stat().st_mtime_ns) for p in folder.iterdir()})

    def test_unknown_music_id_never_substituted(self):
        with self.assertRaisesRegex(ValueError, "absent"):
            helper.live_catalog(self.catalog(), music_id=999)

    def test_tampered_evidence_rejected(self):
        folder = self.catalog()
        (folder / "catalog.json").write_text("{}", encoding="utf-8")
        with self.assertRaisesRegex(RuntimeError, "tampered"):
            helper.live_catalog(folder)

    def test_help_without_config_or_optional_packages(self):
        result = subprocess.run([sys.executable, "-I", "-B", str(TOOL), "--help"],
                                cwd=self.root, capture_output=True, text=True, timeout=20)
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertEqual(list(self.root.iterdir()), [])

    def test_isolation_required(self):
        result = subprocess.run([sys.executable, "-B", str(TOOL), "status"],
                                cwd=self.root, capture_output=True, text=True, timeout=20)
        self.assertEqual(result.returncode, 2)
        self.assertIn("-I -B", result.stderr)

    def test_skills_point_to_local_helper_and_distinguish_upstream(self):
        for name in ("live-analyzer", "code-helper"):
            text = (ROOT / ".agents/skills" / name / "SKILL.md").read_text(encoding="utf-8")
            self.assertEqual(text.splitlines()[:2], ["---", "name: " + name])
            self.assertIn("tools/code_helper.py", text)
        text = (ROOT / ".agents/skills/live-analyzer/SKILL.md").read_text(encoding="utf-8")
        self.assertIn("not vendored", text)
        self.assertIn("e2549ba4de9d88a696cb1bef82a85f1bb464ed0a", text)


if __name__ == "__main__":
    unittest.main()
