"""Focused offline census tests: no game/Unity calls, downloads or capture imports."""
import argparse
import importlib.util
import json
from pathlib import Path
import sqlite3
import subprocess
import sys
import tempfile
import unittest
from unittest import mock

TOOL = Path(__file__).resolve().parents[1] / "tools/fidelity/live_inventory.py"
spec = importlib.util.spec_from_file_location("live_inventory_under_test", TOOL)
inv = importlib.util.module_from_spec(spec)
spec.loader.exec_module(inv)


def metadata_fixture():
    types = {
        inv.LIVE_NS + ".LiveTimelineWorkSheet": {"name": "LiveTimelineWorkSheet", "namespace": inv.LIVE_NS,
            "kind": "class", "parent": "ScriptableObject", "fields": [
                {"name": "enableAtRuntime", "type": "bool"}, {"name": "SheetType", "type": "SheetIndex"}]},
        inv.LIVE_NS + ".SomeKey": {"name": "SomeKey", "namespace": inv.LIVE_NS, "kind": "class", "parent": "",
            "fields": [{"name": "blend", "type": "Blend"}]},
        inv.LIVE_NS + ".Blend": {"name": "Blend", "namespace": inv.LIVE_NS, "kind": "enum", "parent": "",
            "fields": [], "values": [{"name": "Zero", "value": 0, "sentinel": False}, {"name": "Add", "value": 7, "sentinel": False}]},
    }
    values = [{"name": "Some", "value": 7, "sentinel": False}, {"name": "Max", "value": 23, "sentinel": True}]
    return {"types": types, "channel_enum": {"values": values}, "channel_count_excluding_sentinels": 1}


class InventoryTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="live_inventory_test_")
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)

    def test_import_is_side_effect_free_and_has_no_capture_dependencies(self):
        source = TOOL.read_text(encoding="utf-8")
        self.assertNotIn("import generate_gacha_schema", source)
        self.assertNotIn("import unity_mcp", source)
        self.assertNotIn("import game_bridge", source)
        completed = subprocess.run([sys.executable, "-I", str(TOOL), "--help"], capture_output=True, timeout=20)
        self.assertEqual(completed.returncode, 0, completed.stderr)
        self.assertEqual(list(self.root.iterdir()), [])

    def test_output_must_be_fresh_and_json_exclusive(self):
        out = inv.new_output(self.root / "evidence")
        with self.assertRaises(inv.InventoryError):
            inv.new_output(out)
        inv.write_json(out / "one.json", {"v": 1})
        with self.assertRaises(FileExistsError):
            inv.write_json(out / "one.json", {"v": 2})
        self.assertEqual(inv.read_json(out / "one.json"), {"v": 1})
        (self.root / "Assets").mkdir()
        with self.assertRaises(inv.InventoryError):
            inv.new_output(self.root / "Assets" / "no")

    def test_strict_json_rejects_nonfinite_but_raw_authoring_retained(self):
        p = self.root / "bad.json"
        p.write_text('{"x": NaN}')
        with self.assertRaises(inv.InventoryError):
            inv.read_json(p)
        value = inv.json_tree({"x": float("inf"), "bytes": b"\x00\xff"})
        inv.write_json(self.root / "raw.json.gz", value)
        self.assertEqual(inv.read_json(self.root / "raw.json.gz"), {"x": {"$float": "inf"}, "bytes": {"$bytes_hex": "00ff"}})

    def test_sqlite_explicit_readonly_and_missing_never_created(self):
        p = self.root / "test.db"
        con = sqlite3.connect(p)
        con.execute("CREATE TABLE t (n INTEGER)")
        con.execute("INSERT INTO t VALUES (7)")
        con.commit()
        con.close()
        before = inv.fingerprint(p)
        with inv.sqlite_readonly(p) as read:
            self.assertEqual(read.execute("SELECT n FROM t").fetchone()[0], 7)
            with self.assertRaises(sqlite3.OperationalError):
                read.execute("DELETE FROM t")
        self.assertEqual(before, inv.fingerprint(p))
        missing = self.root / "never.db"
        with self.assertRaises(FileNotFoundError):
            with inv.sqlite_readonly(missing):
                pass
        self.assertFalse(missing.exists())

    def test_master_left_join_counts_missing_and_duplicate_titles(self):
        p = self.root / "master.db"
        con = sqlite3.connect(p)
        con.executescript('CREATE TABLE live_data(music_id INTEGER,has_live INTEGER);'
            'INSERT INTO live_data VALUES (1,1),(2,1),(3,0);'
            'CREATE TABLE text_data(id INTEGER,category INTEGER,"index" INTEGER,text TEXT);'
            "INSERT INTO text_data VALUES (16,16,1,'A'),(16,17,1,'Alias'),(99,99,2,'Wrong category');")
        con.close()
        shows, stats = inv.read_master(p)
        self.assertEqual(len(shows), 3)
        self.assertEqual(stats["left_join_row_count"], 4)
        self.assertEqual(stats["missing_titles"], [2, 3])
        self.assertEqual(stats["multiple_titles"], [1])
        self.assertEqual(stats["has_live_counts"], {"1": 2, "0": 1})

    def test_index_rows_and_cycles_missing_ambiguities_preserved(self):
        rows = [{"i": 1, "n": "a", "h": "AA1", "d": "b;missing"},
                {"i": 2, "n": "b", "h": "BB2", "d": "a"},
                {"i": 3, "n": "B", "h": "BB3", "d": None}]
        index = inv.AssetIndex(rows, self.root)
        closure, missing = index.closure(["1"])
        self.assertEqual(closure, ["1", "2", "3"])
        self.assertEqual(index.resolve("b")["status"], "ambiguous")
        self.assertTrue(any(r["name"] == "missing" for r in missing))
        self.assertEqual(index.path(rows[0]), self.root / "AA" / "AA1")
        with self.assertRaises(inv.InventoryError):
            index.path({"h": "../escape"})
        with self.assertRaises(inv.InventoryError):
            index.path({"h": "C:/escape"})

    def test_bundle_xor_matches_local_algorithm_and_preserves_header(self):
        raw = bytes(range(256)) * 4
        row = {"e": -124325}
        config = {"ABKeyText": "a1 b2 c3"}
        mask = bytes(b ^ k for b in bytes.fromhex(config["ABKeyText"]) for k in row["e"].to_bytes(8, "little", signed=True))
        expected = raw[:256] + bytes(b ^ mask[i % len(mask)] for i, b in enumerate(raw[256:], 256))
        encoded = inv.decode_bundle(raw, row, config)
        self.assertEqual(encoded, expected)
        self.assertEqual(inv.decode_bundle(encoded, row, config), raw)
        self.assertEqual(inv.decode_bundle(raw, {"e": 0}, {}), raw)

    def test_csv_preserves_variation_duplicate_types_and_unknown_codes(self):
        parsed = inv.csv_document('id,type,param1,param2\r\r\n1,0,"other_cut",\r\r\n2,1,765,7\r\r\n3,1,765,9\r\r\n4,99,a,b\r\r\n')
        self.assertEqual(len(parsed["rows"]), 4)
        self.assertFalse(parsed["issues"])
        rows = [{"n": "Cutt/other_cut/other_cut", "h": "AA", "d": ""},
                {"n": "stage/765/variant007", "h": "BB", "d": ""}]
        index = inv.AssetIndex(rows, self.root)
        fmt = {"Cutt": [{"value": "Cutt/{0}/{0}", "index": 0}],
               "Bg": [{"value": "stage/{0}/variant{1:d03}", "index": 1}]}
        resolved = [inv.resolve_setting(r, {0: "Cutt", 1: "Bg"}, fmt, index) for r in parsed["rows"]]
        self.assertEqual(resolved[0]["resources"][0]["status"], "resolved")
        self.assertEqual(resolved[1]["resources"][0]["requested"], "stage/765/variant007")
        self.assertEqual(resolved[2]["resources"][0]["status"], "missing")
        self.assertIn("unknown_settings_type", resolved[3]["issues"])

    def test_exact_namespace_and_sentinels_not_legacy_count(self):
        def declaration(ns, kind, name, contents):
            return f"// Namespace: {ns}\npublic {kind} {name} // TypeDefIndex: 1\n{{\n\t// Fields\n{contents}\n}}\n"
        correct = declaration(inv.LIVE_NS, "enum", "LiveTimelineKeyDataType",
            "public const LiveTimelineKeyDataType Foo = 4;\npublic const LiveTimelineKeyDataType Max = 37;")
        required = declaration("", "enum", inv.SETTINGS_TYPE, "public const DataType Cutt = 0;")
        required += declaration(inv.LIVE_NS, "class", "LiveTimelineWorkSheet", "public int version; // 0x18")
        required += declaration(inv.LIVE_NS, "class", "LiveTimelineData", "public int timeLength; // 0x20")
        wrong = declaration("Cutt", "enum", "LiveTimelineKeyDataType", "public const LiveTimelineKeyDataType Max = 91;")
        p = self.root / "dump.cs"
        p.write_text(wrong + correct + required)
        schema = inv.parse_dump(p)
        self.assertEqual(schema["channel_count_excluding_sentinels"], 1)
        self.assertEqual(schema["channel_enum"]["values"][1]["value"], 37)
        p.write_text(wrong + required)
        with self.assertRaisesRegex(inv.InventoryError, "missing Gallop.Live.Cutt.LiveTimelineKeyDataType"):
            inv.parse_dump(p)

    def test_authored_prefix_literals_and_no_synthesized_default_variation(self):
        literals = [{"index": 1, "value": "3d/Env/Live/Common/Projector/"}]
        fmts = inv.resource_formats(literals)
        self.assertEqual(fmts["ProjectorTexture"][0]["operation"], "append_param0")
        self.assertEqual(fmts["Cutt"], [])
        with self.assertRaises(inv.InventoryError):
            inv.net_format("stage/{0}/{1:d03}", ["123"])
        self.assertEqual(inv.net_format("{0:D4}_{1:000}", ["8", "3"]), "0008_003")

    def test_nested_key_lists_disabled_sheets_and_intervals(self):
        tree = {"enableAtRuntime": 0, "IsVariationSheet": 1, "SheetVariationId": 9,
            "groups": [{"name": "a", "keys": {"thisList": [{"frame": 10, "blend": 7}, {"frame": 3, "blend": 0}]}},
                       {"name": "b", "keys": {"thisList": [{"frame": 21, "blend": 7}]}}],
            "empty": {"thisList": []}, "curve": {"m_Curve": [{"time": 1.5, "value": 2}]}, "timeLength": 120}
        paths = {"": "LiveTimelineWorkSheet", "groups[].keys.thisList[]": "SomeKey",
                 "groups[].keys.thisList[].frame": "int", "empty.thisList[]": "SomeKey",
                 "empty.thisList[].frame": "int"}
        summary = inv.summarize_tree(tree, paths, metadata_fixture(), "file", [])
        self.assertEqual(summary["counts"]["keys"], 3)
        self.assertEqual(len(summary["key_sequences"]), 3)
        self.assertEqual(summary["key_sequences"][0]["frame_interval"], [3, 10])
        self.assertTrue(summary["key_sequences"][0]["out_of_order"])
        self.assertEqual(summary["top_scalars"]["timeLength"], 120)
        blend = next(b for b in summary["branches"] if b["path"] == "groups[].keys.thisList[].blend")
        self.assertEqual(blend["declared_type"], "Blend")
        self.assertEqual(blend["values"], [{"value": 0, "count": 1}, {"value": 7, "count": 2}])
        script = {"status": "resolved", "assembly": "uma", "namespace": inv.LIVE_NS, "class": "LiveTimelineWorkSheet"}
        features = inv.feature_rows(summary, script, "MonoBehaviour")
        self.assertTrue(any(x["kind"] == "key_type" for x in features))
        field = next(x for x in summary["fields"] if x["name"] == "groups")
        self.assertEqual(field["key_count"], 3)

    def test_node_budget_and_nonfinite_frames_explicit(self):
        tree = {"keys": [{"frame": float("nan")}, {"frame": 7}]}
        result = inv.summarize_tree(tree, {}, metadata_fixture(), "f", [])
        self.assertEqual(result["key_sequences"][0]["nonfinite_or_invalid_frames"], 1)
        self.assertEqual(result["key_sequences"][0]["frame_interval"], [7, 7])
        partial = inv.summarize_tree(tree, {}, metadata_fixture(), "f", [], max_nodes=1)
        self.assertTrue(partial["issues"])

    def test_script_identity_and_pointer_file_scope_never_path_only(self):
        local = inv.pointer_ref({"m_FileID": 0, "m_PathID": 42}, "CAB-A", [])
        ext = inv.pointer_ref({"m_FileID": 1, "m_PathID": 42}, "CAB-A", [{"path": "archive:/CAB-B/CAB-B"}])
        self.assertNotEqual(local["target_serialized_file"], ext["target_serialized_file"])
        self.assertEqual(ext["status"], "external_unresolved")
        self.assertEqual(inv.pointer_ref({"m_FileID": 1, "m_PathID": 0}, "f", [])["status"], "null")
        self.assertEqual(inv.pointer_ref({"m_FileID": -1, "m_PathID": 42}, "f", [])["status"], "invalid_external_index")
        a = inv.script_identity({"m_AssemblyName": "a", "m_Namespace": "Gallop.Live.Cutt", "m_ClassName": "Same"}, local)
        b = inv.script_identity({"m_AssemblyName": "a", "m_Namespace": "Cutt", "m_ClassName": "Same"}, local)
        self.assertNotEqual(inv.script_name(a), inv.script_name(b))
        self.assertEqual(inv.script_identity(None, ext)["status"], "unresolved")

    def test_hash_manifest_missing_tamper_and_source_drift_fail(self):
        out = inv.new_output(self.root / "evidence")
        doc = {"phase": "catalog", "source_id": "one"}
        inv.write_json(out / "catalog.json", doc)
        inv.finish(out, doc)
        self.assertEqual(inv.load_evidence(out, "catalog"), doc)
        (out / "catalog.json").write_text('{}')
        with self.assertRaises(inv.InventoryError):
            inv.load_evidence(out, "catalog")
        p = self.root / "source"
        p.write_bytes(b"first")
        sources = {"x": inv.fingerprint(p)}
        p.write_bytes(b"other")
        with self.assertRaises(inv.InventoryError):
            inv.verify_sources(sources)

    def test_greedy_union_ties_and_unknown_explicit(self):
        result = inv.greedy_cover({"b": {"x", "y"}, "a": {"x", "z"}, "c": {"w"}}, {"w", "x", "y", "z", "unknown"})
        self.assertEqual(result["selected"][0]["candidate"], "a")
        self.assertEqual(result["covered_count"], 4)
        self.assertEqual(result["uncovered"], ["unknown"])
        self.assertEqual(result["unknown"], ["unknown"])
        limited = inv.greedy_cover({"a": ["x"], "b": ["y"]}, limit=1)
        self.assertEqual(limited["uncovered"], ["y"])
        self.assertIsNone(inv.RUNTIME["implemented_feature_count"])
        self.assertEqual(inv.RUNTIME["verification_status"], "unverified")

    def test_official_and_expanded_keep_missing_resources_separate(self):
        index = inv.AssetIndex([{"n": "resource", "h": "AA", "d": ""}], self.root)
        shows = [{"music_id": 1, "master": {"has_live": 1}, "titles": [], "official_has_live": True}]
        docs = [{"id": "doc", "kind": "song_settings", "music_id": 2, "rows": [
            {"line": 2, "type_name": "Cutt", "resources": [{"status": "missing", "record_ids": [], "requested": "absent"}]}]}]
        result = inv.attach_shows(shows, docs, index)
        self.assertEqual(len(result), 2)
        self.assertEqual(result[0]["cohorts"], ["official_has_live"])
        self.assertEqual(result[0]["settings_status"], "missing_or_unextracted")
        self.assertEqual(result[1]["cohorts"], ["expanded_authored_settings"])
        self.assertTrue(result[1]["resource_resolution_issues"])


    def test_timeline_candidates_follow_authored_custom_cutt_dependencies(self):
        rows = [{"record_id": "cut", "n": "cutt/custom_intro/custom_intro", "h": "AA", "d": "cutt/custom_intro/variant;motion/one"},
                {"record_id": "var", "n": "cutt/custom_intro/variant", "h": "BB", "d": ""},
                {"record_id": "motion", "n": "motion/one", "h": "CC", "d": ""},
                {"record_id": "bg", "n": "stages/unusual_variant007", "h": "DD", "d": ""}]
        index = inv.AssetIndex(rows, self.root)
        catalog = {"shows": [{"resource_record_ids": ["cut", "var", "motion", "bg"],
            "timeline_root_record_ids": ["cut"], "root_record_ids": ["cut", "bg"]}]}
        self.assertEqual(inv.probe_candidates(catalog, index, "timelines"), ["cut", "var"])
        self.assertEqual(set(inv.probe_candidates(catalog, index, "dependencies")), {"cut", "var", "motion", "bg"})

    def test_missing_local_and_parser_unavailable_not_extracted(self):
        index = inv.AssetIndex([{"n": "source", "h": "AATEST", "d": ""}], self.root)
        loaded, status = inv.load_bundle(index, index.rows[0], {}, None, 100)
        self.assertIsNone(loaded)
        self.assertEqual(status["status"], "missing_local")
        file = index.path(index.rows[0])
        file.parent.mkdir()
        file.write_bytes(b"not a bundle")
        loaded, status = inv.load_bundle(index, index.rows[0], {}, None, 100)
        self.assertEqual(status["status"], "parser_unavailable")
        self.assertEqual(status["sha256"], inv.fingerprint(file)["sha256"])
        loaded, status = inv.load_bundle(index, index.rows[0], {}, None, 2)
        self.assertEqual(status["status"], "budget_skipped")

    def test_transitive_prior_shards_and_mixed_sources_rejected(self):
        def evidence(name, priors):
            out = inv.new_output(self.root / name)
            doc = {"phase": "probe", "source_id": "same", "priors": priors, "bundles": []}
            inv.write_json(out / "probe.json", doc)
            inv.finish(out, doc)
            return out
        a = evidence("a", [])
        b = evidence("b", [{"path": str(a), "manifest": inv.fingerprint(a / "manifest.json")}])
        loaded = inv.gather_probe_inputs([b, a], "same")
        self.assertEqual({p for p, _ in loaded}, {a, b})
        with self.assertRaises(inv.InventoryError):
            inv.gather_probe_inputs([b], "different")

    def test_key_features_accumulate_all_groups_not_first_sheet(self):
        summary = {"key_sequences": [
            {"key_count": 2, "element_type": "SomeKey", "normalized_path": "group[].keys.thisList"},
            {"key_count": 3, "element_type": "SomeKey", "normalized_path": "group[].keys.thisList"}], "branches": []}
        script = {"status": "resolved", "assembly": "game", "namespace": inv.LIVE_NS, "class": "LiveTimelineWorkSheet"}
        features = inv.feature_rows(summary, script, "MonoBehaviour")
        key = next(x for x in features if x["kind"] == "key_type")
        self.assertEqual(key["occurrences"], 5)
        field = next(x for x in features if x["kind"] == "timeline_field")
        self.assertEqual(field["occurrences"], 5)

    def test_empty_probe_report_cannot_claim_source_or_runtime_coverage(self):
        out = inv.new_output(self.root / "catalog")
        schema = metadata_fixture()
        doc = {"phase": "catalog", "source_id": "fixture", "settings_documents": [],
            "cohorts": {"official_has_live": 1, "expanded_authored_settings": 0},
            "shows": [{"music_id": 1, "official_has_live": True, "settings_ids": [], "resource_record_ids": ["missing"],
                "root_record_ids": [], "titles": [], "cohorts": ["official_has_live"],
                "settings_status": "missing_or_unextracted", "resource_resolution_issues": []}]}
        inv.write_json(out / "schema.json.gz", schema)
        inv.write_json(out / "catalog.json", doc)
        inv.finish(out, doc)
        result = inv.report(argparse.Namespace(catalog=out, probe=[], representatives=0, out=self.root / "report"))
        self.assertEqual(result["summary"]["raw_worksheets"], 0)
        self.assertEqual(result["unknown_or_uncovered"]["unprobed_bundles"], ["missing"])
        self.assertEqual(result["unknown_or_uncovered"]["known_missing_local_at_catalog"], [])
        self.assertIsNone(result["baseline_key_type_comparison"])
        self.assertEqual(result["representative_key_type_union"]["universe_count"], 0)
        self.assertEqual(result["shows"][0]["extraction_status"], "partial_or_unknown")
        self.assertEqual(result["runtime"]["verification_status"], "unverified")
        self.assertIsNone(result["runtime"]["implemented_feature_count"])


    def test_unreferenced_shader_carrier_does_not_become_show_feature(self):
        cat = inv.new_output(self.root / "catalog")
        schema = metadata_fixture()
        doc = {"phase": "catalog", "source_id": "carrier-test", "settings_documents": [],
            "cohorts": {}, "shows": [{"music_id": 1, "official_has_live": True, "settings_ids": [],
                "resource_record_ids": ["stage", "shared"], "root_record_ids": ["stage"], "titles": [],
                "cohorts": ["official_has_live"], "settings_status": "missing_or_unextracted", "resource_resolution_issues": []}]}
        inv.write_json(cat / "schema.json.gz", schema)
        inv.write_json(cat / "catalog.json", doc)
        inv.finish(cat, doc)
        probe = inv.new_output(self.root / "probe")
        def obj(oid, rid, file, pid, name, pointer=None, root=False):
            refs = [] if pointer is None else [{"path": "shader", "file_id": 1, "path_id": pointer,
                "target_serialized_file": "Shared", "status": "external_unresolved"}]
            return {"id": oid, "record_id": rid, "serialized_file": file, "path_id": pid,
                "unity_type": "Material" if rid == "stage" else "Shader", "status": "extracted",
                "container_paths": ["material"] if root else [], "name": name,
                "summary": {"references": refs, "key_sequences": [], "counts": {}, "issues": []},
                "features": [{"id": "shader:" + name, "kind": "shader", "detail": name}] if rid == "shared" else []}
        stage = obj("stage", "stage", "Stage", 1, "root", 2, True)
        used, unused = obj("used", "shared", "Shared", 2, "Used"), obj("unused", "shared", "Shared", 3, "Unused")
        probe_doc = {"phase": "probe", "source_id": "carrier-test", "priors": [], "bundles": [
            {"record_id": "stage", "source": {"status": "parsed"}, "objects": [stage]},
            {"record_id": "shared", "source": {"status": "parsed"}, "objects": [used, unused]}]}
        inv.write_json(probe / "probe.json", probe_doc)
        inv.finish(probe, probe_doc)
        out = self.root / "report"
        result = inv.report(argparse.Namespace(catalog=cat, probe=[probe], representatives=0, out=out))
        features = inv.read_json(out / "features.json.gz")
        self.assertEqual([x["detail"] for x in features], ["Used"])
        self.assertEqual(result["shows"][0]["bundle_carrier_feature_count_excluded_from_union"], 1)
        self.assertEqual(result["shows"][0]["pptr_reachable_object_count"], 2)

    def test_compact_probe_retains_full_summary_and_schema_offline(self):
        from types import SimpleNamespace
        class Reader:
            path_id = 11
            byte_size = 16
            type = SimpleNamespace(name="MonoBehaviour")
            assets_file = SimpleNamespace(name="CAB")
            serialized_type = SimpleNamespace(node=None)
            def read_typetree(self):
                return {"m_Name": "test", "m_Script": {"m_FileID": 0, "m_PathID": 0},
                    "keys": [{"frame": 1}, {"frame": 4}]}
        env = SimpleNamespace(objects=[Reader()], assets=[SimpleNamespace(name="CAB", externals=[], unity_version="fixture")])
        out = inv.new_output(self.root / "probe")
        args = argparse.Namespace(retain_bundles=False, max_object_bytes=100, max_nodes=100)
        result = inv.extract_bundle(env, b"source", {"record_id": "one", "n": "fixture"},
            {"sha256": "abc"}, out, metadata_fixture(), args)
        obj = result["objects"][0]
        self.assertEqual(obj["status"], "extracted")
        self.assertNotIn("lists", obj["summary"])
        full = inv.read_json(out / obj["summary_path"])
        self.assertEqual(full["key_sequences"][0]["frames_authored_order"], [1, 4])
        self.assertTrue((out / obj["raw_tree_path"]).is_file())
        self.assertEqual(obj["script"]["status"], "unresolved")


    def test_baseline_novelty_does_not_count_carriers_or_runtime_support(self):
        cat = inv.new_output(self.root / "catalog")
        schema = metadata_fixture()
        doc = {"phase": "catalog", "source_id": "baseline-test", "settings_documents": [], "cohorts": {},
               "reachable_assets": [{"record_id": "missing", "availability": "missing_local", "asset_name": "absent"}],
               "shows": [{"music_id": i, "official_has_live": True, "settings_ids": [],
                "resource_record_ids": [str(i), "missing"], "root_record_ids": [str(i)], "titles": [],
                "cohorts": ["official_has_live"], "settings_status": "missing_or_unextracted", "resource_resolution_issues": []}
                for i in (1, 2)]}
        inv.write_json(cat / "schema.json.gz", schema)
        inv.write_json(cat / "catalog.json", doc)
        inv.finish(cat, doc)
        probe = inv.new_output(self.root / "probe")
        bundles = []
        for i, keytypes in [(1, ["Common"]), (2, ["Common", "Extra"])]:
            obj = {"id": str(i), "record_id": str(i), "serialized_file": str(i), "path_id": 1,
                "status": "extracted", "live_kind": "LiveTimelineWorkSheet", "unity_type": "MonoBehaviour",
                "container_paths": ["worksheet"], "summary": {"references": [], "counts": {}, "key_sequences": []},
                "features": [{"id": "key_type:" + name, "kind": "key_type", "detail": name} for name in keytypes]}
            bundles.append({"record_id": str(i), "source": {"status": "parsed"}, "objects": [obj]})
        inv.write_json(probe / "probe.json", {"phase": "probe", "source_id": "baseline-test", "priors": [], "bundles": bundles})
        inv.finish(probe, {"phase": "probe", "source_id": "baseline-test"})
        result = inv.report(argparse.Namespace(catalog=cat, probe=[probe], representatives=0,
            baseline_music_id=1, out=self.root / "report"))
        self.assertEqual(result["baseline_key_type_comparison"]["observed_key_type_count"], 1)
        self.assertEqual(result["baseline_key_type_comparison"]["unobserved_in_baseline"], ["key_type:Extra"])
        self.assertEqual(result["baseline_key_type_comparison"]["incremental_greedy_union"]["selected"][0]["candidate"], "2")
        self.assertEqual(len(result["unknown_or_uncovered"]["known_missing_local_at_catalog"]), 1)
        self.assertEqual(result["runtime"]["verification_status"], "unverified")


if __name__ == "__main__":
    unittest.main()
