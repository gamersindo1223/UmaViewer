"""Read-only native roster evidence and explicit, non-substituting live contexts.

This is an offline planner, not a Unity importer or proof of an official capture's
cast. Run standalone with Python -I. It never opens Config/native files for writing.

Integration: load_catalog_roster_evidence(catalog) once, then call
select_explicit_context(show, settings, sheet, evidence, context=...) for EVERY
existing case. Keep blocked cases. A context has kind recommended/story/snapshot/
free_choice and an explicit initial_sheet_variation. Story additionally needs
set_id; snapshot/free_choice need members and a name/policy respectively. Members
are complete editable rows, not a pool to sample, repeat, or modify for a selector.
"""
from __future__ import annotations

import argparse
from collections import defaultdict
from copy import deepcopy
import hashlib
import json
from pathlib import Path
import re
import sqlite3
import sys

SCHEMA = "umaviewer-live-roster-evidence/v1"
# Native ModelData[] capacity, NOT the count of performers to fabricate/pad.
# Windows MasterStoryLivePosition.GetModelDataArray 0x4B4F650; October 0x50F02E0.
STORY_MODEL_CAPACITY = 20
MEMBER_FIELDS = ("chara_type", "chara_id", "dress_id", "dress_color",
                 "second_dress_id", "second_dress_color")
TABLE_COLUMNS = {
    "live_data": ("music_id", "live_member_number", "song_chara_type"),
    "live_recommend_formation": ("id", "music_id", "position_id") + MEMBER_FIELDS,
    "live_fix_member_data": ("id", "music_id", "order", "chara_id", "dress_id1",
                             "dress_id2", "dress_color1", "dress_color2"),
    "story_live_position": ("id", "set_id", "music_id", "position_id") + MEMBER_FIELDS + ("vocal_chara_id",),
    "live_dress_restrict_data": ("id", "music_id", "dress_id"),
    "live_permission_data": ("music_id", "chara_id"),
    "live_extra_data": ("id", "music_id", "group_id", "condition_type", "condition_value_1",
                        "condition_value_2", "next_music_id"),
}
PROVENANCE = {
    "fixed_append": "Windows LiveTheaterViewController.<ChangeLive>b__48_1 0x34712A0; October 0x3820F00: copy editable list, append non-mob fixed members",
    "fixed_query": "October stringliterals.json entry 17123; Windows GetListWithMusicId 0x3A8DB20: WHERE music_id=?, NO ORDER BY",
    "story_pack": "Windows MasterStoryLivePosition.GetModelDataArray 0x4B4F650; October 0x50F02E0: returned rows packed into consecutive slots, not position_id offsets",
    "story_query": "October stringliterals.json entry 17098: WHERE set_id=? ORDER BY position_id ASC",
    "dress_allowlist": "live_dress_restrict_data; Windows GetLiveDressRestrictionList 0x345A8B0; editable theater dress allowlist, not fixed-member replacements",
    "sheet_selector": "Windows SetSheetVariationByPositionChara 0x4963EB0 / SetData 0x4962EE0: one-based positions, last match wins, retain supplied initial value when no match",
    "successor": "live_extra_data: preserve music_id/group_id/conditions/next_music_id; successor relationship does not supply a successor cast",
}


class RosterEvidenceError(RuntimeError):
    """Failures retain the same before/after preservation receipt as successful reads."""
    def __init__(self, message, evidence):
        super().__init__(message)
        self.evidence = evidence
        self.source_preservation = evidence["source_preservation"]


def _integer(value, name, minimum=None):
    if type(value) is not int or not -(2 ** 31) <= value < 2 ** 31:
        raise ValueError("invalid_integer:" + name)
    if minimum is not None and value < minimum:
        raise ValueError("invalid_integer:" + name)
    return value


def _snapshot(path):
    """Hash without atime (reading may update it); absence is also evidence."""
    try:
        before = path.stat()
    except FileNotFoundError:
        return None
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    after = path.stat()
    if (before.st_size, before.st_mtime_ns) != (after.st_size, after.st_mtime_ns):
        raise RuntimeError("Source changed while hashing: " + str(path))
    return {"path": str(path), "size": after.st_size, "mtime_ns": after.st_mtime_ns,
            "sha256": digest.hexdigest()}


def _observe(path):
    try:
        return _snapshot(path)
    except Exception as error:
        return {"path": str(path), "error": f"{type(error).__name__}: {error}"}


def _reject_constant(value):
    raise ValueError("Nonfinite JSON: " + value)


def _read_tables(connection):
    tables, metadata = {}, {}
    for table, required in TABLE_COLUMNS.items():
        schema = connection.execute("SELECT sql FROM sqlite_master WHERE type='table' AND name=?", (table,)).fetchone()
        if schema is None:
            raise ValueError("Missing native table: " + table)
        columns = [row["name"] for row in connection.execute('PRAGMA table_info("' + table + '")')]
        missing = sorted(set(required) - set(columns))
        if missing:
            raise ValueError("Missing columns in " + table + ": " + ", ".join(missing))
        metadata[table] = {"schema": schema["sql"], "columns": columns}
        if table == "live_fix_member_data":
            # Exact native list ordering. `order` describes source metadata; neither
            # ORDER BY order nor a position overlay occurs in <ChangeLive>b__48_1.
            query = ('SELECT id,"order",chara_id,dress_id1,dress_id2,dress_color1,dress_color2 '
                     'FROM live_fix_member_data WHERE music_id=?')
            ids = [row[0] for row in connection.execute("SELECT DISTINCT music_id FROM live_fix_member_data ORDER BY music_id")]
            rows = [{"music_id": music, **dict(row)} for music in ids for row in connection.execute(query, (music,))]
        elif table == "story_live_position":
            # Do not issue a music-only query that merges unrelated authored sets.
            query = "SELECT * FROM story_live_position WHERE set_id=? ORDER BY position_id ASC"
            ids = [row[0] for row in connection.execute("SELECT DISTINCT set_id FROM story_live_position ORDER BY set_id")]
            rows = [dict(row) for set_id in ids for row in connection.execute(query, (set_id,))]
        else:
            order = {"live_data": "music_id", "live_recommend_formation": "music_id,position_id",
                     "live_dress_restrict_data": "music_id,dress_id", "live_permission_data": "music_id,chara_id",
                     "live_extra_data": "music_id,id"}[table]
            query = 'SELECT * FROM "' + table + '" ORDER BY ' + order
            rows = [dict(row) for row in connection.execute(query)]
        tables[table] = rows
        metadata[table].update(query=query, row_count=len(rows))
    return tables, metadata


def load_roster_evidence(config_path, *, expected_sources=None):
    """Load all roster sources from Config.MainPath; close and fingerprint on failure.

    expected_sources accepts catalog['sources']. Only its config/master identities
    are checked here; catalog bundle/meta checks remain the inventory owner's job.
    A nonempty WAL/journal is refused because immutable SQLite ignores journals.
    """
    paths = {"config": Path(config_path).resolve()}
    audit = {"before": {}, "after": {}, "paths": {}, "changed": [], "unchanged": False,
             "open_mode": "mode=ro&immutable=1", "query_only": False,
             "connection_opened": False, "connection_closed": False}
    result = {"schema": SCHEMA, "source_preservation": audit, "tables": {}, "table_metadata": {},
              "provenance": deepcopy(PROVENANCE), "runtime_verified": False,
              "reference_cast_verified": False, "entry_reachability": "unproven"}
    connection = None
    error = None

    def track(role, path):
        paths[role] = path
        audit["paths"][role] = str(path)
        audit["before"][role] = _observe(path)
        value = audit["before"][role]
        if isinstance(value, dict) and "error" in value:
            raise OSError(value["error"])

    try:
        track("config", paths["config"])
        with paths["config"].open(encoding="utf-8-sig") as stream:
            config = json.load(stream, parse_constant=_reject_constant)
        if not isinstance(config, dict) or not isinstance(config.get("MainPath"), str) or not config["MainPath"].strip():
            raise ValueError("Config.MainPath must explicitly identify the installed data directory")
        root = Path(config["MainPath"])
        if not root.is_absolute() or not root.is_dir():
            raise ValueError("Config.MainPath must identify an existing absolute local directory")
        # UmaDatabaseController selects these exact names by WorkMode. Never probe a
        # different installation or create a decrypted copy when the chosen file fails.
        mode = config.get("WorkMode")
        if type(mode) is not int or mode not in (0, 1):
            raise ValueError("Config.WorkMode must explicitly be Default(0) or Standalone(1)")
        master = (root / "master" / ("master_umaviewer.mdb" if mode == 1 else "master.mdb")).resolve()
        track("master", master)
        for suffix in ("-wal", "-shm", "-journal"):
            track("master" + suffix, Path(str(master) + suffix))
        result["config_summary"] = {name: config.get(name) for name in ("MainPath", "WorkMode", "Region", "Version")}
        result["sources"] = {"config": audit["before"]["config"], "master": {
            "file": audit["before"]["master"], "sidecars": [audit["before"]["master" + suffix]
                for suffix in ("-wal", "-shm", "-journal") if audit["before"]["master" + suffix] is not None]}}
        if expected_sources is not None:
            for role in ("config", "master"):
                if expected_sources.get(role) != result["sources"][role]:
                    raise ValueError("Catalog source differs from current Config.MainPath evidence: " + role)
        for role in ("master-wal", "master-journal"):
            if audit["before"][role] and audit["before"][role]["size"]:
                raise ValueError("Immutable read refused with nonempty sidecar: " + audit["paths"][role])
        if not master.is_file():
            raise FileNotFoundError("Configured master database not found: " + str(master))
        connection = sqlite3.connect(master.as_uri() + "?mode=ro&immutable=1", uri=True)
        audit["connection_opened"] = True
        connection.row_factory = sqlite3.Row
        connection.execute("PRAGMA query_only=ON")
        audit["query_only"] = connection.execute("PRAGMA query_only").fetchone()[0] == 1
        if not audit["query_only"]:
            raise RuntimeError("SQLite query_only was not enabled")
        connection.execute("BEGIN")
        result["tables"], result["table_metadata"] = _read_tables(connection)
    except BaseException as caught:
        error = caught
    finally:
        if connection is not None:
            try:
                connection.close()
                audit["connection_closed"] = True
            except Exception as close_error:
                audit["close_error"] = f"{type(close_error).__name__}: {close_error}"
                if error is None:
                    error = close_error
        for role, path in paths.items():
            audit["after"][role] = _observe(path)
        audit["changed"] = [role for role in sorted(set(audit["before"]) | set(audit["after"]))
                            if audit["before"].get(role) != audit["after"].get(role)]
        readable = all(not (isinstance(value, dict) and "error" in value)
                       for side in ("before", "after") for value in audit[side].values())
        audit["unchanged"] = readable and not audit["changed"]
    if error is not None:
        audit["read_error"] = f"{type(error).__name__}: {error}"
    if not audit["unchanged"]:
        result["status"] = "source_preservation_failed"
        raise RosterEvidenceError("Roster evidence source preservation failed", result) from error
    if error is not None:
        result["status"] = "read_failed"
        if not isinstance(error, Exception):
            error.source_preservation = audit
            raise error
        raise RosterEvidenceError(audit["read_error"], result) from error
    result["status"] = "read_complete"
    return result


def load_catalog_roster_evidence(catalog):
    """Drop-in collection boundary; never read a master override outside Config."""
    sources = catalog["sources"]
    return load_roster_evidence(sources["config"]["path"], expected_sources=sources)


def _rows(evidence, table, music_id=None):
    rows = evidence["tables"][table]
    return [row for row in rows if music_id is None or row["music_id"] == music_id]


def _master(show, evidence):
    music = _integer(show["music_id"], "music_id", 1)
    rows = _rows(evidence, "live_data", music)
    if len(rows) != 1:
        raise ValueError("missing_or_ambiguous_master_live_row")
    master = rows[0]
    _integer(master["live_member_number"], "live_member_number", 1)
    if show.get("master") is not None and any(master.get(key) != value for key, value in show["master"].items()):
        raise ValueError("catalog_master_evidence_mismatch")
    return master


def classify_roster(show, evidence):
    """Describe source availability, not a selected cast or a runtime pass."""
    music = _integer(show["music_id"], "music_id", 1)
    issues = []
    try:
        master = _master(show, evidence)
    except ValueError as error:
        master = None
        issues.append(str(error))
    expected = master["live_member_number"] if master else None
    recommended = _rows(evidence, "live_recommend_formation", music)
    fixed = _rows(evidence, "live_fix_member_data", music)
    story = defaultdict(list)
    for row in _rows(evidence, "story_live_position", music):
        story[row["set_id"]].append(row)
    total = len(recommended) + len(fixed)
    return {"music_id": music, "expected_member_count": expected,
            "classification": "selection_required" if not recommended else "recommendation_available",
            "recommendation_count": len(recommended), "fixed_count": len(fixed),
            "recommendation_plus_fixed_count": total,
            "recommendation_count_matches_master": expected is not None and total == expected,
            "story_sets": [{"music_id": music, "set_id": set_id, "count": len(rows),
                "source_position_ids": [r["position_id"] for r in rows],
                "count_matches_master": expected is not None and len(rows) == expected}
                for set_id, rows in sorted(story.items())],
            "dress_allowlist": deepcopy(_rows(evidence, "live_dress_restrict_data", music)),
            "permission_rows": deepcopy(_rows(evidence, "live_permission_data", music)),
            "song_chara_type": master.get("song_chara_type") if master else None,
            "successor_from": deepcopy([row for row in _rows(evidence, "live_extra_data") if row["next_music_id"] == music]),
            "successor_to": deepcopy(_rows(evidence, "live_extra_data", music)),
            "issues": issues, "runtime_verified": False, "reference_cast_verified": False,
            "entry_reachability": "unproven"}


def roster_contexts(show, evidence, *, initial_sheet_variation=None):
    """Discover named contexts dynamically; do not select a story set as fallback.

    With no initial value these are discovery descriptors, not executable requests.
    No per-song list, cast mutation, inherited successor cast, or free-choice pool.
    """
    info = classify_roster(show, evidence)
    common = {"music_id": info["music_id"]}
    if initial_sheet_variation is not None:
        common["initial_sheet_variation"] = _integer(initial_sheet_variation, "initial_sheet_variation", 0)
    contexts = []
    if info["recommendation_count"]:
        contexts.append({**common, "kind": "recommended"})
    contexts.extend({**common, "kind": "story", "set_id": row["set_id"]} for row in info["story_sets"])
    return contexts


def _member(row, slot, music_id, source, *, editable):
    _integer(row.get("music_id"), "member.music_id", 1)
    if row["music_id"] != music_id:
        raise ValueError("roster_music_id_mismatch")
    for name in MEMBER_FIELDS:
        _integer(row.get(name), "member." + name)
    if row["chara_type"] not in (1, 2) or row["chara_id"] <= 0 or row["dress_id"] <= 0:
        raise ValueError("invalid_roster_member_identity")
    if row["second_dress_id"] < -1 or row["dress_color"] < 0 or row["second_dress_color"] < 0:
        raise ValueError("invalid_roster_member_dress")
    result = deepcopy(row)
    result.update(position_id=slot + 1, runtime_slot=slot, source_position_id=row.get("position_id"),
                  source_set_id=row.get("set_id"), source_table=source, source_row=deepcopy(row),
                  editable=editable, is_fixed=False)
    return result


def append_fixed_members(editable_members, fixed_members, *, music_id):
    """COPY an ordered editable cast; APPEND the supplied native fixed list verbatim.

    `order` is retained, not used for insertion/sorting. Both dress IDs/colors and
    raw absent second-dress -1 survive. This function does not infer missing members.
    The caller MUST validate len(editable)+len(fixed) against live_data before use.
    """
    _integer(music_id, "music_id", 1)
    output = []
    for slot, row in enumerate(editable_members):
        _integer(row.get("position_id"), "editable.position_id", 1)
        if row.get("position_id") != slot + 1 or row.get("is_fixed", False):
            raise ValueError("editable_positions_must_be_complete_and_ordered")
        member = _member(row, slot, music_id, row.get("source_table", "explicit_editable_snapshot"), editable=True)
        # Already-projected source provenance is not nested/replaced by a second pass.
        for name in ("source_row", "source_position_id", "source_set_id"):
            if name in row:
                member[name] = deepcopy(row[name])
        output.append(member)
    for row in fixed_members:
        if row.get("music_id") != music_id:
            raise ValueError("fixed_music_id_mismatch")
        for name in TABLE_COLUMNS["live_fix_member_data"]:
            _integer(row.get(name), "fixed." + name)
        slot = len(output)
        # Native constructor receives isMob=false, not a cast character-type column.
        projected = {"music_id": music_id, "chara_type": 1, "chara_id": row["chara_id"],
                     "dress_id": row["dress_id1"], "dress_color": row["dress_color1"],
                     "second_dress_id": row["dress_id2"], "second_dress_color": row["dress_color2"]}
        member = _member(projected, slot, music_id, "live_fix_member_data", editable=False)
        member.update(source_row=deepcopy(row), source_order=row["order"], is_fixed=True,
                      authored_order_matches_runtime_position=row["order"] == slot + 1)
        output.append(member)
    return output


def pack_story_members(rows, *, music_id, set_id):
    """Pack the explicit set in returned position order, preserving original indices."""
    _integer(music_id, "music_id", 1)
    _integer(set_id, "set_id", 1)
    rows = list(rows)
    if len(rows) > STORY_MODEL_CAPACITY:
        raise ValueError("story_model_capacity_exceeded")
    for row in rows:
        if row.get("set_id") != set_id or row.get("music_id") != music_id:
            raise ValueError("story_set_music_mismatch")
        _integer(row.get("position_id"), "story.position_id", 1)
        _integer(row.get("vocal_chara_id"), "story.vocal_chara_id", 0)
    # Stable sort preserves the returned order for ties. Repeated character IDs are
    # valid; do not key a roster by chara_id, and do not pad holes with invented cast.
    return [_member(row, slot, music_id, "story_live_position", editable=False)
            for slot, row in enumerate(sorted(rows, key=lambda item: item["position_id"]))]


def select_sheet_variation(settings, members, *, initial_sheet_variation):
    """Evaluate selectors without changing a single performer or dress."""
    selected = _integer(initial_sheet_variation, "initial_sheet_variation", 0)
    if not isinstance(settings, dict) or not isinstance(settings.get("rows"), list):
        raise ValueError("missing_settings_rows")
    rules, matched = [], []
    for ordinal, row in enumerate(settings["rows"]):
        if row.get("type_name") != "SheetVariationByPositionChara":
            continue
        params = row.get("params")
        if not isinstance(params, (list, tuple)) or len(params) < 3 or any(value not in ("", None) for value in params[3:]):
            raise ValueError("invalid_variation_rule")
        numbers = []
        for value in params[:3]:
            if isinstance(value, str) and re.fullmatch(r"[+-]?\d+", value.strip()):
                value = int(value)
            numbers.append(_integer(value, "variation_rule", 0))
        position, character, variation = numbers
        if not 1 <= position <= len(members):
            raise ValueError("variation_position_outside_roster")
        rule = {"row_ordinal": ordinal, "line": row.get("line"), "position_id": position,
                "chara_id": character, "variation": variation,
                "matches": members[position - 1]["chara_id"] == character}
        rules.append(rule)
        if rule["matches"]:
            selected = variation
            matched.append(ordinal)
    return {"initial_sheet_variation": initial_sheet_variation, "selected_sheet_variation": selected,
            "matching_rule_ordinals": matched, "rules": rules}


def _adapter_requirements(members):
    requirements = set()
    for member in members:
        if member["chara_type"] != 1:
            requirements.add("mob_model")
        if member["second_dress_id"] == -1:
            requirements.add("native_absent_second_dress_sentinel")
        elif member["second_dress_id"] > 0:
            requirements.add("secondary_dress")
        if member["dress_color"] or member["second_dress_color"]:
            requirements.add("dress_colors")
        if member.get("vocal_chara_id", 0):
            requirements.add("vocal_chara_override")
    return sorted(requirements)


def select_explicit_context(show, settings, sheet, evidence, *, context=None):
    """Return an exact candidate or explicit blockers; never replace the caller's cast.

    A candidate is data/selector compatible ONLY. It is NOT runtime-ready or proof
    that the native entry screen reaches this context. Adapter requirements remain
    explicit, including raw -1; permissions are evidence, not a replacement pool.
    """
    info = classify_roster(show, evidence)
    music = info["music_id"]
    result = {"schema": SCHEMA, "music_id": music, "context": deepcopy(context),
              "classification": "selection_required", "roster": None, "blockers": list(info["issues"]),
              "source_classification": info, "available_contexts": roster_contexts(show, evidence),
              "reference_cast_verified": False, "runtime_verified": False, "entry_reachability": "unproven",
              "runtime_adapter_requirements": [], "roster_provenance": None,
              "expected_member_count": info["expected_member_count"], "fixed_append_applied": False}
    if context is None:
        result["blockers"].append("selection_required")
        return result
    if not isinstance(context, dict):
        result["blockers"].append("invalid_explicit_context")
        return result
    try:
        if context.get("music_id", music) != music:
            raise ValueError("context_music_id_mismatch")
        if "initial_sheet_variation" not in context:
            raise ValueError("initial_sheet_variation_required")
        initial = _integer(context["initial_sheet_variation"], "initial_sheet_variation", 0)
        kind = context.get("kind")
        if kind == "recommended":
            rows = _rows(evidence, "live_recommend_formation", music)
            if not rows:
                raise ValueError("selection_required")
            for row in rows:
                _integer(row.get("position_id"), "recommended.position_id", 1)
            rows = sorted(rows, key=lambda item: item["position_id"])
            if [row["position_id"] for row in rows] != list(range(1, len(rows) + 1)):
                raise ValueError("recommended_positions_not_contiguous")
            editable = [_member(row, slot, music, "live_recommend_formation", editable=True) for slot, row in enumerate(rows)]
            members = append_fixed_members(editable, _rows(evidence, "live_fix_member_data", music), music_id=music)
            result["fixed_append_applied"] = True
            result["roster_provenance"] = "master live_recommend_formation + native-order live_fix_member_data append"
        elif kind == "story":
            set_id = _integer(context.get("set_id"), "set_id", 1)
            # Native GetModelDataArray accepts set_id, not music_id. Refuse mixed
            # music sets rather than silently filtering rows from its return list.
            rows = [row for row in _rows(evidence, "story_live_position") if row["set_id"] == set_id]
            if not rows:
                raise ValueError("explicit_story_set_unavailable")
            members = pack_story_members(rows, music_id=music, set_id=set_id)
            result["roster_provenance"] = "master story_live_position explicit set; native packed runtime slots"
        elif kind in ("snapshot", "free_choice"):
            label_key = "policy" if kind == "free_choice" else "name"
            label = context.get(label_key)
            if not isinstance(label, str) or not label.strip():
                raise ValueError("explicit_" + label_key + "_required")
            rows = context.get("members")
            if not isinstance(rows, list):
                raise ValueError("explicit_members_required")
            members = append_fixed_members(rows, _rows(evidence, "live_fix_member_data", music), music_id=music)
            result["fixed_append_applied"] = True
            result["roster_provenance"] = "explicit " + kind + " (" + label + ") + native-order fixed append"
            result["diagnostic_policy"] = label if kind == "free_choice" else None
        else:
            raise ValueError("unknown_explicit_context_kind")
        result["roster"] = members
        result["member_count"] = len(members)
        result["editable_member_count"] = sum(member["editable"] for member in members)
        result["fixed_member_count"] = sum(member["is_fixed"] for member in members)
        result["runtime_adapter_requirements"] = _adapter_requirements(members)
        if len(members) != info["expected_member_count"]:
            result["blockers"].append("roster_member_count_mismatch")
        # charaMotSeqList is motion groups, not an actor roster. CharacterExpansion
        # may clone actors independently; its owner resolves that after this base
        # cast. Never reject a valid master-count cast by comparing those lengths.
        result["motion_group_count"] = (sheet or {}).get("motion_group_count", (sheet or {}).get("expected_actors"))
        result["character_expansion_rows"] = deepcopy([row for row in (settings or {}).get("rows", [])
            if row.get("type_name") == "CharacterExpansion"])
        result["runtime_expansion_required"] = bool(result["character_expansion_rows"])
        allowed = {row["dress_id"] for row in info["dress_allowlist"]}
        incompatible = []
        if allowed:
            for member in members:
                if not member["editable"]:
                    continue
                for column in ("dress_id", "second_dress_id"):
                    value = member[column]
                    if value > 0 and value not in allowed:
                        incompatible.append({"runtime_slot": member["runtime_slot"], "column": column,
                                             "dress_id": value, "allowed_dress_ids": sorted(allowed)})
        result["incompatible_editable_dresses"] = incompatible
        if incompatible:
            result["blockers"].append("editable_dress_not_in_allowlist")
        result["sheet_selection"] = select_sheet_variation(settings, members, initial_sheet_variation=initial)
        target = _integer((sheet or {}).get("variation"), "worksheet.variation", 0)
        result["worksheet_match"] = result["sheet_selection"]["selected_sheet_variation"] == target
        if not result["worksheet_match"]:
            result["blockers"].append("worksheet_variant_not_selected_by_explicit_context")
    except (ValueError, KeyError, TypeError) as error:
        result["blockers"].append(str(error))
    result["blockers"] = list(dict.fromkeys(result["blockers"]))
    result["classification"] = ("candidate" if not result["blockers"] else
                                "selection_required" if "selection_required" in result["blockers"] else "incompatible")
    return result


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--config", required=True)
    args = parser.parse_args(argv)
    if not sys.flags.isolated:
        parser.error("Use Python -I")
    try:
        result = load_roster_evidence(args.config)
        code = 0
    except RosterEvidenceError as error:
        result, code = error.evidence, 2
    print(json.dumps(result, ensure_ascii=True, allow_nan=False))
    return code


if __name__ == "__main__":
    raise SystemExit(main())
