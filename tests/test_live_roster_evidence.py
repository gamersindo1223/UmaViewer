"""Offline fixtures only. No Unity, native database writes, downloads, or Config edits."""
import copy
import importlib.util
import json
from pathlib import Path
import sqlite3
import tempfile
import unittest
from unittest import mock

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location("live_roster_evidence", ROOT / "tools/fidelity/live_roster_evidence.py")
rosters = importlib.util.module_from_spec(spec)
spec.loader.exec_module(rosters)


def member(position=1, character=201, *, music=41, dress=12, second=0, **extra):
    return {"id": position, "music_id": music, "position_id": position, "chara_type": 1,
            "chara_id": character, "dress_id": dress, "dress_color": 0,
            "second_dress_id": second, "second_dress_color": 0, **extra}


def fixed(identity=1, character=301, order=2, *, music=41, **extra):
    return {"id": identity, "music_id": music, "order": order, "chara_id": character,
            "dress_id1": 302, "dress_id2": -1, "dress_color1": 0, "dress_color2": 0, **extra}


def source(*, count=2, recommendations=None, fixed_rows=None, story=None, restrictions=None, extras=None):
    tables = {name: [] for name in rosters.TABLE_COLUMNS}
    tables["live_data"] = [{"music_id": 41, "live_member_number": count, "song_chara_type": 1}]
    tables["live_recommend_formation"] = recommendations if recommendations is not None else [member()]
    tables["live_fix_member_data"] = fixed_rows if fixed_rows is not None else [fixed()]
    tables["story_live_position"] = story or []
    tables["live_dress_restrict_data"] = restrictions or []
    tables["live_extra_data"] = extras or []
    return {"schema": rosters.SCHEMA, "tables": tables}


def show():
    return {"music_id": 41}


def settings(*rules):
    return {"rows": [{"type_name": "SheetVariationByPositionChara", "params": [str(x) for x in rule], "line": i + 2}
                     for i, rule in enumerate(rules)]}


def sheet(variation=0, **extra):
    return {"variation": variation, **extra}


def context(kind="recommended", **extra):
    return {"kind": kind, "initial_sheet_variation": 0, **extra}


def select(evidence=None, *, request=None, document=None, worksheet=None):
    return rosters.select_explicit_context(show(), settings() if document is None else document,
        sheet() if worksheet is None else worksheet, source() if evidence is None else evidence,
        context=context() if request is None else request)


class FixedAppendTests(unittest.TestCase):
    def test_append_copies_editable_then_native_list_never_overlays_or_sorts_order(self):
        editable = [member(1), member(2, 202)]
        tail = [fixed(9, 303, 1), fixed(2, 302, 80)]
        before = copy.deepcopy((editable, tail))
        result = rosters.append_fixed_members(editable, tail, music_id=41)
        self.assertEqual([m["chara_id"] for m in result], [201, 202, 303, 302])
        self.assertEqual([m["position_id"] for m in result], [1, 2, 3, 4])
        self.assertEqual([m["runtime_slot"] for m in result], [0, 1, 2, 3])
        self.assertEqual([m["source_order"] for m in result[2:]], [1, 80])
        self.assertEqual((editable, tail), before)
        result[0]["source_row"]["chara_id"] = 999
        self.assertEqual(editable[0]["chara_id"], 201)
        self.assertFalse(result[2]["authored_order_matches_runtime_position"])

    def test_both_dress_ids_colors_and_raw_negative_sentinel_survive(self):
        tail = [fixed(dress_color1=4, dress_color2=5), fixed(2, 302, 3, dress_id2=777)]
        result = rosters.append_fixed_members([member()], tail, music_id=41)
        self.assertEqual([(m["dress_id"], m["second_dress_id"], m["dress_color"], m["second_dress_color"])
                          for m in result[1:]], [(302, -1, 4, 5), (302, 777, 0, 0)])
        self.assertTrue(all(m["chara_type"] == 1 and m["is_fixed"] and not m["editable"] for m in result[1:]))
        self.assertEqual(result[1]["source_row"], tail[0])

    def test_repeated_character_identity_is_valid(self):
        result = rosters.append_fixed_members([member(1), member(2)], [fixed(character=201, order=3)], music_id=41)
        self.assertEqual([m["chara_id"] for m in result], [201, 201, 201])

    def test_rejects_holes_duplicates_or_already_appended_cast(self):
        for rows in ([member(2)], [member(1), member(1)], [member(is_fixed=True)], [member(True)]):
            with self.subTest(rows=rows), self.assertRaises(ValueError):
                rosters.append_fixed_members(rows, [], music_id=41)

    def test_wrong_music_and_missing_fixed_fields_fail_without_partial_return(self):
        for tail in ([fixed(music=42)], [{k: v for k, v in fixed().items() if k != "dress_id2"}]):
            with self.subTest(tail=tail), self.assertRaises(ValueError):
                rosters.append_fixed_members([member()], tail, music_id=41)
        with self.assertRaises(ValueError):
            rosters.append_fixed_members([member(music=42)], [], music_id=41)


class StoryContextTests(unittest.TestCase):
    def test_sparse_source_position_packs_to_first_runtime_slot(self):
        rows = [member(4, set_id=8, vocal_chara_id=0)]
        result = rosters.pack_story_members(rows, music_id=41, set_id=8)
        self.assertEqual(result[0]["position_id"], 1)
        self.assertEqual(result[0]["runtime_slot"], 0)
        self.assertEqual(result[0]["source_position_id"], 4)
        self.assertEqual(result[0]["source_set_id"], 8)
        self.assertEqual(result[0]["source_row"], rows[0])
        self.assertFalse(result[0]["editable"])

    def test_ordered_rows_are_packed_without_character_deduplication(self):
        rows = [member(7, set_id=9, vocal_chara_id=401), member(3, set_id=9, vocal_chara_id=0)]
        result = rosters.pack_story_members(rows, music_id=41, set_id=9)
        self.assertEqual([m["source_position_id"] for m in result], [3, 7])
        self.assertEqual([m["position_id"] for m in result], [1, 2])
        self.assertEqual([m["chara_id"] for m in result], [201, 201])
        self.assertEqual(result[1]["vocal_chara_id"], 401)
        self.assertEqual([row["position_id"] for row in rows], [7, 3])

    def test_story_capacity_does_not_silently_truncate_or_fill(self):
        rows = [member(i + 1, set_id=9, vocal_chara_id=0) for i in range(rosters.STORY_MODEL_CAPACITY + 1)]
        with self.assertRaisesRegex(ValueError, "capacity"):
            rosters.pack_story_members(rows, music_id=41, set_id=9)
        self.assertEqual(rosters.pack_story_members([], music_id=41, set_id=9), [])

    def test_story_does_not_append_theater_fixed_members(self):
        evidence = source(count=1, story=[member(4, set_id=9, vocal_chara_id=0)])
        result = select(evidence, request=context("story", set_id=9))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(len(result["roster"]), 1)
        self.assertFalse(result["fixed_append_applied"])
        self.assertEqual(result["fixed_member_count"], 0)

    def test_no_recommendations_does_not_select_story_by_itself(self):
        evidence = source(count=1, recommendations=[], fixed_rows=[], story=[member(4, set_id=9, vocal_chara_id=0)])
        result = rosters.select_explicit_context(show(), settings(), sheet(), evidence)
        self.assertEqual(result["classification"], "selection_required")
        self.assertIsNone(result["roster"])
        self.assertEqual(result["available_contexts"], [{"music_id": 41, "kind": "story", "set_id": 9}])
        recommended = select(evidence)
        self.assertEqual(recommended["blockers"], ["selection_required"])
        self.assertNotIn("content_missing", recommended["blockers"])

    def test_contexts_are_discovered_by_music_and_set_not_character_lists(self):
        evidence = source(story=[member(set_id=18, vocal_chara_id=0), member(2, set_id=18, vocal_chara_id=0),
                                member(music=42, set_id=19, vocal_chara_id=0), member(set_id=20, vocal_chara_id=0)])
        found = rosters.roster_contexts(show(), evidence, initial_sheet_variation=6)
        self.assertEqual([(v["kind"], v.get("set_id")) for v in found], [("recommended", None), ("story", 18), ("story", 20)])
        self.assertTrue(all(v["initial_sheet_variation"] == 6 for v in found))

    def test_wrong_or_mixed_music_set_rejected_not_filtered(self):
        evidence = source(story=[member(set_id=9, vocal_chara_id=0), member(music=42, set_id=9, vocal_chara_id=0)])
        result = select(evidence, request=context("story", set_id=9))
        self.assertIn("story_set_music_mismatch", result["blockers"])
        self.assertIsNone(result["roster"])
        self.assertIn("explicit_story_set_unavailable", select(evidence, request=context("story", set_id=77))["blockers"])

    def test_story_selector_uses_packed_position_not_source_position(self):
        evidence = source(count=1, recommendations=[], fixed_rows=[], story=[member(4, set_id=9, vocal_chara_id=0)])
        result = select(evidence, request=context("story", set_id=9), document=settings((1, 201, 8)), worksheet=sheet(8))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["roster"][0]["source_position_id"], 4)


class SelectionTests(unittest.TestCase):
    def test_recommended_candidate_has_raw_sentinel_and_no_support_claim(self):
        result = select()
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["blockers"], [])
        self.assertEqual(result["member_count"], 2)
        self.assertEqual(result["roster"][1]["second_dress_id"], -1)
        self.assertIn("native_absent_second_dress_sentinel", result["runtime_adapter_requirements"])
        self.assertFalse(result["runtime_verified"])
        self.assertFalse(result["reference_cast_verified"])
        self.assertEqual(result["entry_reachability"], "unproven")

    def test_count_checks_master_after_append_and_does_not_pad(self):
        result = select(source(count=3))
        self.assertIn("roster_member_count_mismatch", result["blockers"])
        self.assertEqual(result["member_count"], 2)
        self.assertNotEqual(result["classification"], "candidate")
        result = select(worksheet=sheet(expected_actors=3))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["motion_group_count"], 3)
        self.assertEqual(result["member_count"], 2)
        self.assertFalse(result["runtime_expansion_required"])

    def test_expansion_rows_are_informational_not_inferred_from_motion_length(self):
        document = settings()
        row = {"type_name": "CharacterExpansion", "params": ["1", "2"], "line": 8}
        document["rows"].append(row)
        result = select(document=document, worksheet=sheet(motion_group_count=5))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["member_count"], 2)
        self.assertEqual(result["motion_group_count"], 5)
        self.assertEqual(result["character_expansion_rows"], [row])
        self.assertTrue(result["runtime_expansion_required"])
        self.assertEqual(len(result["roster"]), 2)

    def test_allowlist_rejects_editable_not_fixed_and_never_substitutes(self):
        allowed = [{"id": 1, "music_id": 41, "dress_id": 12}]
        evidence = source(restrictions=allowed)
        result = select(evidence)
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["roster"][1]["dress_id"], 302)
        evidence["tables"]["live_recommend_formation"][0]["dress_id"] = 13
        before = copy.deepcopy(evidence)
        result = select(evidence)
        self.assertIn("editable_dress_not_in_allowlist", result["blockers"])
        self.assertEqual(result["roster"][0]["dress_id"], 13)
        self.assertEqual(result["incompatible_editable_dresses"], [{"runtime_slot": 0, "column": "dress_id", "dress_id": 13, "allowed_dress_ids": [12]}])
        self.assertEqual(evidence, before)

    def test_allowlist_checks_positive_secondary_but_not_absent_sentinels(self):
        evidence = source(restrictions=[{"id": 1, "music_id": 41, "dress_id": 12}])
        for secondary, permitted in [(0, True), (-1, True), (12, True), (14, False)]:
            evidence["tables"]["live_recommend_formation"][0]["second_dress_id"] = secondary
            result = select(evidence)
            self.assertEqual("editable_dress_not_in_allowlist" not in result["blockers"], permitted)

    def test_explicit_story_is_not_an_editable_theater_allowlist_context(self):
        evidence = source(count=1, story=[member(4, dress=99, set_id=9, vocal_chara_id=0)],
                          restrictions=[{"id": 1, "music_id": 41, "dress_id": 12}])
        result = select(evidence, request=context("story", set_id=9))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["roster"][0]["dress_id"], 99)

    def test_selector_cannot_change_recommendation_to_obtain_target(self):
        evidence = source()
        before = copy.deepcopy(evidence)
        result = select(evidence, document=settings((1, 999, 8)), worksheet=sheet(8))
        self.assertIn("worksheet_variant_not_selected_by_explicit_context", result["blockers"])
        self.assertEqual(result["roster"][0]["chara_id"], 201)
        self.assertEqual(evidence, before)

    def test_last_matching_one_based_selector_wins(self):
        document = settings((1, 201, 5), (2, 301, 7), (1, 999, 9))
        result = select(document=document, worksheet=sheet(7))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["sheet_selection"]["matching_rule_ordinals"], [0, 1])
        self.assertEqual(result["sheet_selection"]["selected_sheet_variation"], 7)

    def test_explicit_initial_and_no_match_negative_condition_base(self):
        result = select(document=settings((1, 999, 8)), request=context(initial_sheet_variation=4), worksheet=sheet(4))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["sheet_selection"]["matching_rule_ordinals"], [])
        self.assertEqual(result["entry_reachability"], "unproven")
        missing = rosters.select_explicit_context(show(), settings(), sheet(), source(), context={"kind": "recommended"})
        self.assertIn("initial_sheet_variation_required", missing["blockers"])

    def test_invalid_positions_and_noninteger_rules_fail_not_select_default(self):
        for rule in [(0, 201, 8), (3, 201, 8), (1, 201, -2), (1, "oops", 4), (1, "2.0", 4)]:
            with self.subTest(rule=rule):
                result = select(document=settings(rule))
                self.assertNotEqual(result["classification"], "candidate")
        for value in (True, -1, 2 ** 31, None):
            self.assertNotEqual(select(request=context(initial_sheet_variation=value))["classification"], "candidate")

    def test_snapshot_is_explicit_editable_cast_fixed_appended_only_once(self):
        explicit = [member(character=888)]
        request = context("snapshot", name="captured cast", members=explicit)
        result = select(request=request, document=settings((1, 888, 6)), worksheet=sheet(6))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual([m["chara_id"] for m in result["roster"]], [888, 301])
        self.assertFalse(result["reference_cast_verified"])
        self.assertEqual(explicit, [member(character=888)])

    def test_free_choice_requires_named_policy_and_complete_explicit_rows(self):
        evidence = source(recommendations=[])
        for invalid in (context("free_choice"), context("free_choice", policy="declared diagnostic")):
            self.assertNotEqual(select(evidence, request=invalid)["classification"], "candidate")
        result = select(evidence, request=context("free_choice", policy="declared diagnostic", members=[member(character=888)]))
        self.assertEqual(result["classification"], "candidate")
        self.assertEqual(result["diagnostic_policy"], "declared diagnostic")
        self.assertFalse(result["reference_cast_verified"])
        self.assertEqual(result["roster"][0]["chara_id"], 888)

    def test_permissions_preserved_as_evidence_not_cast_substitution_pool(self):
        evidence = source()
        evidence["tables"]["live_permission_data"] = [{"music_id": 41, "chara_id": 999}]
        result = select(evidence)
        self.assertEqual([m["chara_id"] for m in result["roster"]], [201, 301])
        self.assertEqual(result["source_classification"]["permission_rows"], [{"music_id": 41, "chara_id": 999}])

    def test_successor_context_is_not_an_inherited_cast(self):
        extra = {"id": 1, "music_id": 42, "group_id": 1, "condition_type": 1,
                 "condition_value_1": 888, "condition_value_2": 1, "next_music_id": 41}
        evidence = source(recommendations=[], fixed_rows=[], extras=[extra])
        evidence["tables"]["live_recommend_formation"] = [member(music=42)]
        result = select(evidence)
        self.assertEqual(result["classification"], "selection_required")
        self.assertIsNone(result["roster"])
        self.assertEqual(result["source_classification"]["successor_from"], [extra])

    def test_mob_secondary_and_colors_have_adapter_requirements_not_fake_support(self):
        evidence = source(recommendations=[member(chara_type=2, second=88, dress_color=4)])
        result = select(evidence)
        self.assertTrue({"mob_model", "secondary_dress", "dress_colors"} <= set(result["runtime_adapter_requirements"]))
        self.assertFalse(result["runtime_verified"])
        self.assertEqual(result["roster"][0]["chara_type"], 2)

    def test_missing_master_mismatch_and_unknown_context_are_not_candidates(self):
        evidence = source()
        evidence["tables"]["live_data"] = []
        self.assertIn("missing_or_ambiguous_master_live_row", select(evidence)["blockers"])
        result = rosters.select_explicit_context({"music_id": 41, "master": {"live_member_number": 7}}, settings(), sheet(), source(), context=context())
        self.assertIn("catalog_master_evidence_mismatch", result["blockers"])
        self.assertIn("unknown_explicit_context_kind", select(request=context("invented"))["blockers"])
        self.assertIn("context_music_id_mismatch", select(request=context(music_id=99))["blockers"])

    def test_missing_member_metadata_and_invalid_numbers_are_never_filled(self):
        for column, value in [("dress_id", None), ("chara_id", True), ("chara_type", 0), ("second_dress_id", -2)]:
            evidence = source()
            evidence["tables"]["live_recommend_formation"][0][column] = value
            self.assertNotEqual(select(evidence)["classification"], "candidate")

    def test_result_is_json_safe_and_does_not_mutate_any_input(self):
        evidence, request, document, worksheet = source(), context(), settings((1, 201, 8)), sheet(8)
        before = copy.deepcopy((evidence, request, document, worksheet))
        result = select(evidence, request=request, document=document, worksheet=worksheet)
        json.dumps(result, allow_nan=False)
        self.assertEqual((evidence, request, document, worksheet), before)
        result["roster"][0]["source_row"]["chara_id"] = 999
        result["source_classification"]["dress_allowlist"].append({})
        result["context"]["kind"] = "changed"
        self.assertEqual((evidence, request, document, worksheet), before)


class ReadOnlyEvidenceTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="uma-roster-evidence-")
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.installation = self.root / "native fixture # unicode \u99ac"
        (self.installation / "master").mkdir(parents=True)
        self.master = self.installation / "master/master.mdb"
        self.config = self.root / "Config.json"
        self.config.write_text(json.dumps({"MainPath": str(self.installation), "WorkMode": 0}), encoding="utf-8")
        con = sqlite3.connect(self.master)
        try:
            for table, columns in rosters.TABLE_COLUMNS.items():
                # Fixture only: never connect a test write handle to the real Config/native tree.
                schema = ','.join('"' + column + '" INTEGER NOT NULL' for column in columns)
                if table == "live_fix_member_data":
                    schema += ',PRIMARY KEY("id")'
                con.execute('CREATE TABLE "' + table + '" (' + schema + ')')
            for table, rows in source().get("tables").items():
                for row in rows:
                    columns = rosters.TABLE_COLUMNS[table]
                    con.execute('INSERT INTO "' + table + '" (' + ','.join('"' + name + '"' for name in columns)
                                + ') VALUES (' + ','.join('?' for _ in columns) + ')', [row[name] for name in columns])
            con.commit()
        finally:
            con.close()

    def preserved(self, receipt, *, opened):
        self.assertTrue(receipt["unchanged"])
        self.assertEqual(receipt["before"], receipt["after"])
        self.assertEqual(receipt["changed"], [])
        self.assertEqual(receipt["connection_opened"], opened)
        self.assertEqual(receipt["connection_closed"], opened)
        self.assertIn("master-wal", receipt["before"])
        self.assertIn("master-shm", receipt["before"])
        self.assertIn("master-journal", receipt["before"])

    def test_success_reads_all_six_sources_and_master_with_closed_readonly_handle(self):
        real_connect = sqlite3.connect
        handles, calls = [], []
        def connect(*args, **kwargs):
            calls.append((args, kwargs))
            handle = real_connect(*args, **kwargs)
            handles.append(handle)
            return handle
        before_files = sorted(str(p) for p in self.root.rglob("*"))
        with mock.patch.object(rosters.sqlite3, "connect", side_effect=connect):
            evidence = rosters.load_roster_evidence(self.config)
        self.preserved(evidence["source_preservation"], opened=True)
        self.assertTrue(evidence["source_preservation"]["query_only"])
        self.assertEqual(evidence["status"], "read_complete")
        self.assertEqual(set(evidence["tables"]), set(rosters.TABLE_COLUMNS))
        self.assertIn("?mode=ro&immutable=1", calls[0][0][0])
        self.assertTrue(calls[0][1]["uri"])
        self.assertIn("%23", calls[0][0][0])
        self.assertFalse(evidence["runtime_verified"])
        self.assertEqual(before_files, sorted(str(p) for p in self.root.rglob("*")))
        with self.assertRaises(sqlite3.ProgrammingError):
            handles[0].execute("SELECT 1")

    def test_query_failure_closes_handle_and_exception_carries_before_after(self):
        handles = []
        real_connect = sqlite3.connect
        def connect(*args, **kwargs):
            handle = real_connect(*args, **kwargs)
            handles.append(handle)
            return handle
        with mock.patch.object(rosters.sqlite3, "connect", side_effect=connect), \
                mock.patch.object(rosters, "_read_tables", side_effect=sqlite3.DatabaseError("fixture query failed")), \
                self.assertRaises(rosters.RosterEvidenceError) as caught:
            rosters.load_roster_evidence(self.config)
        self.preserved(caught.exception.source_preservation, opened=True)
        self.assertIn("fixture query failed", str(caught.exception))
        self.assertEqual(caught.exception.evidence["status"], "read_failed")
        with self.assertRaises(sqlite3.ProgrammingError):
            handles[0].execute("SELECT 1")

    def test_connection_open_failure_fingerprints_and_creates_no_database(self):
        self.master.unlink()  # this newly-created fixture, never the native installation
        with self.assertRaises(rosters.RosterEvidenceError) as caught:
            rosters.load_roster_evidence(self.config)
        self.preserved(caught.exception.source_preservation, opened=False)
        self.assertIsNone(caught.exception.source_preservation["before"]["master"])
        self.assertFalse(self.master.exists())

    def test_missing_table_is_not_silently_empty_source(self):
        con = sqlite3.connect(self.master)
        try:
            con.execute("DROP TABLE live_permission_data")
            con.commit()
        finally:
            con.close()
        with self.assertRaises(rosters.RosterEvidenceError) as caught:
            rosters.load_roster_evidence(self.config)
        self.assertIn("Missing native table", str(caught.exception))
        self.preserved(caught.exception.source_preservation, opened=True)

    def test_config_must_supply_absolute_existing_main_path_and_work_mode(self):
        for value in ({}, {"MainPath": "relative", "WorkMode": 0},
                      {"MainPath": str(self.installation)}, {"MainPath": str(self.installation), "WorkMode": True}):
            self.config.write_text(json.dumps(value), encoding="utf-8")
            with self.subTest(value=value), self.assertRaises(rosters.RosterEvidenceError) as caught:
                rosters.load_roster_evidence(self.config)
            self.assertTrue(caught.exception.source_preservation["unchanged"])
            self.assertFalse(caught.exception.source_preservation["connection_opened"])

    def test_standalone_uses_its_configured_filename_not_native_fallback(self):
        self.config.write_text(json.dumps({"MainPath": str(self.installation), "WorkMode": 1}), encoding="utf-8")
        with self.assertRaises(rosters.RosterEvidenceError) as caught:
            rosters.load_roster_evidence(self.config)
        self.assertIn("master_umaviewer.mdb", str(caught.exception))
        self.assertTrue(self.master.is_file())
        self.master.rename(self.master.with_name("master_umaviewer.mdb"))
        evidence = rosters.load_roster_evidence(self.config)
        self.assertTrue(evidence["sources"]["master"]["file"]["path"].endswith("master_umaviewer.mdb"))

    def test_nonempty_wal_or_journal_refused_but_fingerprinted(self):
        for suffix in ("-wal", "-journal"):
            sidecar = Path(str(self.master) + suffix)
            sidecar.write_bytes(b"fixture not safe to ignore")
            with self.subTest(suffix=suffix), self.assertRaises(rosters.RosterEvidenceError) as caught:
                rosters.load_roster_evidence(self.config)
            self.preserved(caught.exception.source_preservation, opened=False)
            self.assertIn("Immutable read refused", str(caught.exception))
            sidecar.unlink()

    def test_catalog_identity_checks_config_and_mainpath_master_not_override(self):
        evidence = rosters.load_roster_evidence(self.config)
        catalog = {"sources": copy.deepcopy(evidence["sources"])}
        loaded = rosters.load_catalog_roster_evidence(catalog)
        self.preserved(loaded["source_preservation"], opened=True)
        catalog["sources"]["master"]["file"]["sha256"] = "different"
        with self.assertRaises(rosters.RosterEvidenceError) as caught:
            rosters.load_catalog_roster_evidence(catalog)
        self.assertIn("Catalog source differs", str(caught.exception))
        self.preserved(caught.exception.source_preservation, opened=False)

    def test_modified_source_is_reported_even_when_query_also_fails(self):
        def changed_during_query(connection):
            self.config.write_text(self.config.read_text(encoding="utf-8") + "\n", encoding="utf-8")
            raise ValueError("first failure")
        with mock.patch.object(rosters, "_read_tables", side_effect=changed_during_query), \
                self.assertRaises(rosters.RosterEvidenceError) as caught:
            rosters.load_roster_evidence(self.config)
        receipt = caught.exception.source_preservation
        self.assertFalse(receipt["unchanged"])
        self.assertEqual(receipt["changed"], ["config"])
        self.assertTrue(receipt["connection_closed"])
        self.assertIn("first failure", receipt["read_error"])
        self.assertEqual(caught.exception.evidence["status"], "source_preservation_failed")

    def test_source_change_on_success_is_also_refused(self):
        original = rosters._read_tables
        def changed_after_query(connection):
            result = original(connection)
            self.config.write_text(self.config.read_text(encoding="utf-8") + " ", encoding="utf-8")
            return result
        with mock.patch.object(rosters, "_read_tables", side_effect=changed_after_query), \
                self.assertRaises(rosters.RosterEvidenceError) as caught:
            rosters.load_roster_evidence(self.config)
        self.assertFalse(caught.exception.source_preservation["unchanged"])
        self.assertTrue(caught.exception.source_preservation["connection_closed"])

    def test_actual_fixed_query_retains_native_return_order_not_order_column(self):
        con = sqlite3.connect(self.master)
        try:
            con.execute('UPDATE live_fix_member_data SET "order"=90')
            con.execute('INSERT INTO live_fix_member_data VALUES (2,41,1,401,402,-1,0,0)')
            con.execute('UPDATE live_data SET live_member_number=3')
            con.commit()
        finally:
            con.close()
        evidence = rosters.load_roster_evidence(self.config)
        query = evidence["table_metadata"]["live_fix_member_data"]["query"]
        self.assertNotIn("ORDER BY", query.upper())
        result = select(evidence)
        self.assertEqual([row["chara_id"] for row in result["roster"]], [201, 301, 401])
        self.assertEqual([row["source_order"] for row in result["roster"][1:]], [90, 1])

    def test_keyboard_interrupt_still_closes_and_attaches_preservation(self):
        with mock.patch.object(rosters, "_read_tables", side_effect=KeyboardInterrupt), self.assertRaises(KeyboardInterrupt) as caught:
            rosters.load_roster_evidence(self.config)
        self.preserved(caught.exception.source_preservation, opened=True)


if __name__ == "__main__":
    unittest.main()
