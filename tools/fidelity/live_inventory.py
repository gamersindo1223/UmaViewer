"""OFFLINE source census; run with Python -I. No engine, network or viewer imports.

catalog --config ... --master ... --dump ... --strings ... --out NEW
probe --catalog DIR --phase timelines --out NEW
probe --catalog DIR --phase dependencies --prior PROBE --limit 250 --out NEW
report --catalog DIR --probe PROBE [--probe OTHER] --out NEW

Each output is fresh and immutable. Source occurrence is NOT implementation.
Gallop.Live.Cutt metadata is required; the unrelated Cutt namespace is rejected.
"""
from __future__ import annotations
import argparse
from collections import Counter, defaultdict, deque
from contextlib import contextmanager
import csv
import ctypes
from datetime import datetime, timezone
import gzip
import hashlib
import io
import json
import math
from pathlib import Path
import re
import sqlite3
import sys
import time

VERSION = 1
FORMAT = "umaviewer.offline-live-inventory"
LIVE_NS = "Gallop.Live.Cutt"
CHANNEL_TYPE = LIVE_NS + ".LiveTimelineKeyDataType"
SETTINGS_TYPE = "Master3dLive.LiveSettings.DataType"
RUNTIME = {"import_status": "unsupported_by_offline_probe", "verification_status": "unverified",
           "implemented_feature_count": None,
           "reason": "Source occurrences and copied carriers do not demonstrate runtime implementation."}

class InventoryError(RuntimeError):
    pass

def require(condition, message):
    if not condition:
        raise InventoryError(message)

def canonical(value):
    return json.dumps(value, sort_keys=True, ensure_ascii=True, allow_nan=False, separators=(",", ":"))

def digest(value):
    return hashlib.sha256(canonical(value).encode()).hexdigest()

def read_json(path):
    def reject(value):
        raise InventoryError(f"Non-finite JSON constant: {value}")
    path = Path(path)
    opener = gzip.open if path.suffix == ".gz" else open
    with opener(path, "rt", encoding="utf-8-sig") as stream:
        return json.load(stream, parse_constant=reject)

def write_json(path, value):
    path = Path(path)
    if path.suffix == ".gz":
        with path.open("xb") as raw, gzip.GzipFile(fileobj=raw, mode="wb", mtime=0) as zipped:
            zipped.write(canonical(value).encode())
    else:
        with path.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(value, stream, ensure_ascii=True, allow_nan=False, indent=2)
            stream.write("\n")

def new_output(path):
    path = Path(path).absolute()
    require(not path.exists() and not path.is_symlink(), "Output must be NEW, not even an existing empty directory")
    require(path.parent.is_dir(), "Output parent must already exist")
    require(not any(p.lower() in {"assets", "packages", "library"} for p in path.resolve().parts),
            "Evidence must be outside Unity asset/import directories")
    path.mkdir()
    return path.resolve()

def fingerprint(path):
    path = Path(path).resolve(strict=True)
    require(path.is_file(), f"Not a source file: {path}")
    before = path.stat()
    sha = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            sha.update(block)
    after = path.stat()
    require((before.st_size, before.st_mtime_ns) == (after.st_size, after.st_mtime_ns), f"Source changed: {path}")
    return {"path": str(path), "size": after.st_size, "mtime_ns": after.st_mtime_ns, "sha256": sha.hexdigest()}

def database_identity(path):
    return {"file": fingerprint(path), "sidecars": [fingerprint(p) for suffix in ("-wal", "-shm", "-journal")
                                                  if (p := Path(str(path) + suffix)).is_file()]}

def verify_sources(sources, *, verify_tool=True):
    for role, item in sources.items():
        if role == "tool" and not verify_tool:
            continue
        if item is None:
            continue
        now = database_identity(item["file"]["path"]) if "file" in item else fingerprint(item["path"])
        require(now == item, f"Source changed: {role}")

def snapshot_id(sources):
    def hashes(v):
        if isinstance(v, dict):
            return {k: hashes(x) for k, x in v.items() if k not in {"path", "mtime_ns"}}
        if isinstance(v, list):
            return [hashes(x) for x in v]
        return v
    return digest(hashes(sources))

@contextmanager
def sqlite_readonly(path):
    con = sqlite3.connect(Path(path).resolve(strict=True).as_uri() + "?mode=ro", uri=True)
    try:
        con.row_factory = sqlite3.Row
        con.execute("PRAGMA query_only=ON")
        require(con.execute("PRAGMA query_only").fetchone()[0] == 1, "SQLite query_only failed")
        con.execute("BEGIN")
        yield con
    finally:
        con.close()

def config_bytes(config, key):
    value = config.get(key)
    require(isinstance(value, str) and value.strip(), f"Missing configured {key}; no default guessed")
    try:
        return bytes.fromhex(value)
    except ValueError as error:
        raise InventoryError(f"Malformed configured {key}") from error

class NativeReadonly:
    """sqlite3mc READONLY + query_only + stmt_readonly; never C#'s READWRITE Open.

    Algorithm provenance: UmaDatabaseController.ReadMetaFromEncryptedDb/GenFinalKey.
    Library is explicitly selected locally; this is SQLite, NOT a game/engine call.
    """
    def __init__(self, path, library, config):
        self.lib = ctypes.CDLL(str(Path(library).resolve(strict=True)))
        p, n, s = ctypes.c_void_p, ctypes.c_int, ctypes.c_char_p
        definitions = {
            "sqlite3_open_v2": (n, [s, ctypes.POINTER(p), n, s]), "sqlite3_close": (n, [p]),
            "sqlite3_db_readonly": (n, [p, s]), "sqlite3mc_config": (n, [p, s, n]),
            "sqlite3_key": (n, [p, s, n]), "sqlite3_exec": (n, [p, s, p, p, p]),
            "sqlite3_prepare_v2": (n, [p, s, n, ctypes.POINTER(p), p]),
            "sqlite3_stmt_readonly": (n, [p]), "sqlite3_step": (n, [p]),
            "sqlite3_finalize": (n, [p]), "sqlite3_column_count": (n, [p]),
            "sqlite3_column_name": (s, [p, n]), "sqlite3_column_type": (n, [p, n]),
            "sqlite3_column_text": (p, [p, n]), "sqlite3_column_blob": (p, [p, n]),
            "sqlite3_column_bytes": (n, [p, n]), "sqlite3_column_int64": (ctypes.c_int64, [p, n]),
            "sqlite3_column_double": (ctypes.c_double, [p, n]),
        }
        for name, (result, args) in definitions.items():
            fn = getattr(self.lib, name)
            fn.restype, fn.argtypes = result, args
        self.db = p()
        try:
            require(self.lib.sqlite3_open_v2(str(Path(path).resolve(strict=True)).encode(),
                    ctypes.byref(self.db), 0x1, None) == 0, "Native readonly open failed")
            require(self.lib.sqlite3_db_readonly(self.db, b"main") == 1, "Native database is not readonly")
            base = config_bytes(config, "DBBaseKeyText")
            key = config_bytes(config, "GlobalDBKeyText" if config.get("Region") == 0 else "DBKeyText")
            require(len(base) >= 13, "DB base key too short")
            key = bytes(v ^ base[i % 13] for i, v in enumerate(key))  # GenFinalKey algorithm.
            self.lib.sqlite3mc_config(self.db, b"cipher", 3)  # ReadMetaFromEncryptedDb(cipherIndex=3).
            require(self.lib.sqlite3_key(self.db, key, len(key)) == 0, "Database key setup failed")
            require(self.lib.sqlite3_exec(self.db, b"PRAGMA query_only=ON", None, None, None) == 0,
                    "Native query_only failed")
            require(next(self.rows("PRAGMA query_only"))["query_only"] == 1, "Native query_only not enabled")
            require(self.lib.sqlite3_exec(self.db, b"BEGIN", None, None, None) == 0, "Snapshot begin failed")
        except BaseException:
            self.close()
            raise

    def rows(self, sql):
        st = ctypes.c_void_p()
        require(self.lib.sqlite3_prepare_v2(self.db, sql.encode(), -1, ctypes.byref(st), None) == 0,
                "Native query preparation failed (key/schema)")
        try:
            require(self.lib.sqlite3_stmt_readonly(st) == 1, "Write statement rejected")
            columns = [self.lib.sqlite3_column_name(st, i).decode() for i in range(self.lib.sqlite3_column_count(st))]
            while True:
                rc = self.lib.sqlite3_step(st)
                if rc == 101:
                    break
                require(rc == 100, "Native readonly query failed")
                row = {}
                for i, name in enumerate(columns):
                    kind = self.lib.sqlite3_column_type(st, i)
                    if kind == 5:
                        value = None
                    elif kind == 1:
                        value = self.lib.sqlite3_column_int64(st, i)
                    elif kind == 2:
                        value = self.lib.sqlite3_column_double(st, i)
                    else:
                        ptr = (self.lib.sqlite3_column_blob if kind == 4 else self.lib.sqlite3_column_text)(st, i)
                        value = ctypes.string_at(ptr, self.lib.sqlite3_column_bytes(st, i))
                        if kind != 4:
                            value = value.decode("utf-8")
                    row[name] = value
                yield row
        finally:
            self.lib.sqlite3_finalize(st)

    def close(self):
        if getattr(self, "db", None):
            self.lib.sqlite3_close(self.db)
            self.db = None

    def __enter__(self):
        return self

    def __exit__(self, *args):
        self.close()


def read_meta(path, library, config):
    with Path(path).open("rb") as stream:
        plain = stream.read(16) == b"SQLite format 3\0"
    require(plain or library, "Encrypted metadata requires a local sqlite3mc library")
    context = sqlite_readonly(path) if plain else NativeReadonly(path, library, config)
    with context as con:
        query = con.execute if plain else con.rows
        schema = [dict(r) for r in query("SELECT name,sql FROM sqlite_master WHERE type='table' ORDER BY name")]
        rows = [dict(r) for r in query("SELECT * FROM a ORDER BY n,h")]
        info = [dict(r) for r in query("SELECT * FROM i")] if any(r["name"] == "i" for r in schema) else []
    require(all({"n", "h", "d"} <= r.keys() for r in rows), "Unrecognized asset index schema")
    return rows, {"schema": schema, "info": info, "open_mode": "readonly", "query_only": True,
                  "decoder": "sqlite3" if plain else "sqlite3mc", "row_count": len(rows)}


def read_master(path):
    with sqlite_readonly(path) as con:
        schema = [dict(r) for r in con.execute("SELECT name,sql FROM sqlite_master WHERE type='table' ORDER BY name")]
        names = {r["name"] for r in schema}
        require("live_data" in names, "master lacks live_data")
        raw = [dict(r) for r in con.execute("SELECT * FROM live_data ORDER BY music_id")]
        require(len({r["music_id"] for r in raw}) == len(raw), "Duplicate master music_id")
        titles, joined = defaultdict(list), []
        if "text_data" in names:
            # LEFT JOIN retains untitled rows; duplicate title matches never multiply songs.
            # Category predicate provenance: UmaDatabaseController.ReadAllLiveData (id=16).
            sql = ('SELECT l.music_id,t.id AS title_id,t.category AS title_category,t.text AS title '
                   'FROM live_data l LEFT JOIN text_data t ON t."index"=l.music_id AND t.id=16 '
                   'ORDER BY l.music_id,t.category')
            joined = [dict(r) for r in con.execute(sql)]
            for row in joined:
                if row["title"] is not None:
                    titles[row["music_id"]].append(row)
        tables = {}
        for table in schema:
            if "live" in table["name"].lower():
                quoted = '"' + table["name"].replace('"', '""') + '"'
                tables[table["name"]] = {"schema": table["sql"], "rows": [dict(r) for r in con.execute("SELECT * FROM " + quoted)]}
    shows = [{"music_id": r["music_id"], "master": r, "titles": titles[r["music_id"]],
              "official_has_live": r.get("has_live") == 1} for r in raw]
    return shows, {"row_count": len(raw), "left_join_row_count": len(joined),
                   "has_live_counts": dict(Counter(str(r.get("has_live")) for r in raw)),
                   "missing_titles": [s["music_id"] for s in shows if not s["titles"]],
                   "multiple_titles": [s["music_id"] for s in shows if len(s["titles"]) > 1],
                   "title_join": "LEFT JOIN text_data ON index=music_id AND id=16",
                   "open_mode": "readonly", "tables": tables}


def parse_dump(path):
    """Exact namespaces, fields and enum values; no C# execution or ordinal guesses."""
    types, current, namespace, fields = {}, None, "", False
    decl = re.compile(r"^(?:public|private|internal|protected).*?\b(class|struct|enum)\s+([^ :]+)(?:\s*:\s*(.*?))?\s*// TypeDefIndex: (\d+)")
    field_re = re.compile(r"^\s*(?:public|private|protected|internal)\s+(?:(?:readonly|static)\s+)*(.+?)\s+([^ ;=]+);\s*// (0x[0-9A-Fa-f]+)")
    enum_re = re.compile(r"^\s*public const .+?\s+(\w+)\s*=\s*(-?(?:0x[0-9a-fA-F]+|\d+));")
    with Path(path).open(encoding="utf-8-sig") as stream:
        for line_no, line in enumerate(stream, 1):
            if line.startswith("// Namespace:"):
                namespace, current = line.partition(":")[2].strip(), None
            match = decl.match(line)
            if match:
                kind, name, parent, index = match.groups()
                qualified = f"{namespace}.{name}" if namespace else name
                keep = namespace.startswith("Gallop.Live") or qualified.startswith("Master3dLive")
                current = {"name": name, "namespace": namespace, "kind": kind, "parent": parent,
                           "type_def_index": int(index), "line": line_no, "fields": [], "values": []} if keep else None
                if current is not None:
                    require(qualified not in types, f"Duplicate metadata type: {qualified}")
                    types[qualified] = current
                fields = False
            if current is None:
                continue
            if "// Fields" in line:
                fields = True
            elif "// Methods" in line or "// Properties" in line:
                fields = False
            if fields and (match := enum_re.match(line)):
                name, value = match.groups()
                current["values"].append({"name": name, "value": int(value, 0), "line": line_no,
                    "sentinel": name.lower() in {"max", "count", "invalid", "none", "num"}})
            elif fields and (match := field_re.match(line)):
                declared, name, offset = match.groups()
                current["fields"].append({"name": name, "type": declared, "offset": offset,
                    "static": bool(re.search(r"\bstatic\b", line)), "line": line_no})
    for name in (CHANNEL_TYPE, SETTINGS_TYPE, LIVE_NS + ".LiveTimelineWorkSheet", LIVE_NS + ".LiveTimelineData"):
        require(name in types, f"Wrong/incomplete metadata namespace; missing {name}")
    return {"types": types, "channel_enum": types[CHANNEL_TYPE], "settings_enum": types[SETTINGS_TYPE],
            "channel_count_excluding_sentinels": sum(not x["sentinel"] for x in types[CHANNEL_TYPE]["values"]),
            "namespace_guard": LIVE_NS, "ordinal_mapping": "This dump only; no legacy enum merged"}


def literal_strings(path):
    data = read_json(path)
    out = []
    entries = data.items() if isinstance(data, dict) else enumerate(data)
    for index, value in entries:
        if isinstance(value, dict):
            value = value.get("value", value.get("Value", value.get("string")))
        if isinstance(value, str):
            out.append({"index": index, "value": value})
    return out


# Select AUTHORED literals, not fabricated paths. Method/parameter semantics from
# LIVE_STAGE_PROTOCOL.md sections 1-2 and Master3dLive.LiveSettings in artifacts/dump.cs.
FORMAT_PATTERNS = {
    "settings": r"^Live/Settings/\{0:[^}]+\}$",
    "Cutt": r"^Cutt/\{0\}/\{0\}$",
    "Bg": r"^3d/Env/Live/live\{0\}/[^/]+controller\{1:[^}]+\}$",
    "Camera": r"^Live/Camera/\{0\}/[^/]+\{0\}$",
    "UVMovie": r"^Live/UVMovie/\{0\}/\{0\}$",
    "MirrorScanLightMaterial": r"^3d/Env/Live/Common/MirrorScanLight/Materials/[^/]+\{0:[^}]+\}$",
    "ProjectorTexture": r"^3d/Env/Live/Common/Projector/\{0\}$",
    "AudienceAnimation": r"^3d/Env/Live/Common/Cyalume_audience/Motions/\{0\}$",
}


def resource_formats(literals):
    result = {kind: [r for r in literals if re.fullmatch(pattern, r["value"], re.I)]
              for kind, pattern in FORMAT_PATTERNS.items()}
    # These ResourcePath methods concatenate their argument with an authored prefix.
    for kind in ("AudienceAnimation", "ProjectorTexture"):
        prefix_pattern = FORMAT_PATTERNS[kind].replace(r"\{0\}", "")
        result[kind].extend({**r, "operation": "append_param0"} for r in literals
                            if re.fullmatch(prefix_pattern, r["value"], re.I))
    return result


def net_format(template, values):
    def replace(match):
        idx, spec = int(match[1]), match[2]
        require(idx < len(values) and values[idx] != "", "Missing authored path parameter")
        value = values[idx]
        if not spec:
            return str(value)
        require(re.fullmatch(r"(?:[dD]\d+|0+)", spec), f"Unsupported authored format: {spec}")
        width = int(spec[1:]) if spec[0] in "dD" else len(spec)
        require(re.fullmatch(r"-?\d+", str(value)) is not None, "Noninteger path parameter")
        return f"{int(value):0{width}d}"
    result = re.sub(r"\{(\d+)(?::([^}]+))?\}", replace, template)
    require("{" not in result and "}" not in result, "Unparsed authored format")
    return result


class AssetIndex:
    def __init__(self, rows, data_root):
        self.rows, self.by_name, self.by_base, self.by_id = rows, defaultdict(list), defaultdict(list), {}
        self.data_root = Path(data_root).resolve()
        for sequence, row in enumerate(rows):
            row.setdefault("record_id", str(row.get("i", sequence)))
            require(row["record_id"] not in self.by_id, "Duplicate asset record_id")
            self.by_id[row["record_id"]] = row
            name = row.get("n")
            if isinstance(name, str) and name:
                self.by_name[name.casefold()].append(row["record_id"])
                self.by_base[name.rsplit("/", 1)[-1].casefold()].append(row["record_id"])

    def path(self, row):
        token = row.get("h")
        require(isinstance(token, str) and re.fullmatch(r"[A-Za-z0-9]{2,128}", token), "Unsafe asset content token")
        path = (self.data_root / token[:2] / token).resolve()
        require(path.is_relative_to(self.data_root), "Asset token escapes data root")
        return path

    def resolve(self, name, basename=False):
        exact = self.by_name.get(name.casefold(), [])
        if exact:
            return {"status": "resolved" if len(exact) == 1 else "ambiguous", "record_ids": exact, "method": "exact_index_name"}
        candidates = self.by_base.get(name.rsplit("/", 1)[-1].casefold(), []) if basename else []
        return {"status": "candidate" if len(candidates) == 1 else "ambiguous" if candidates else "missing",
                "record_ids": candidates, "method": "basename_candidate" if candidates else "not_in_index"}

    def closure(self, roots):
        pending, seen, missing = deque(sorted(set(roots))), set(), []
        while pending:
            rid = pending.popleft()
            if rid in seen:
                continue
            require(rid in self.by_id, f"Unknown asset record: {rid}")
            seen.add(rid)
            deps = self.by_id[rid].get("d")
            if deps is not None and not isinstance(deps, str):
                missing.append({"from": rid, "reason": "invalid_dependency_column"})
                continue
            for dependency in (deps or "").split(";"):
                if not dependency:
                    continue
                result = self.resolve(dependency)
                if result["status"] != "resolved":
                    missing.append({"from": rid, "name": dependency, **result})
                pending.extend(result["record_ids"])
        return sorted(seen), missing


def decode_bundle(raw, row, config):
    if not row.get("e"):
        return raw
    # UmaAssetBundleStream.Read + UmaDatabaseEntry.FKey: first 256 bytes untouched;
    # repeating base-key XOR little-endian 64-bit per-entry key thereafter.
    base = config_bytes(config, "ABKeyText")
    key_int = row["e"]
    require(type(key_int) is int and -(1 << 63) <= key_int < (1 << 64), "Invalid bundle key")
    key = (key_int & ((1 << 64) - 1)).to_bytes(8, "little")
    mask = bytes(a ^ b for a in base for b in key)
    require(mask, "Empty bundle decoder key")
    out = bytearray(raw)
    for residue, xor in enumerate(mask):
        start = 256 + ((residue - 256) % len(mask))
        out[start::len(mask)] = bytes(out[start::len(mask)]).translate(bytes(i ^ xor for i in range(256)))
    return bytes(out)


def unity_module():
    try:
        import UnityPy
        return UnityPy
    except ImportError:
        return None


def load_bundle(index, row, config, unity, max_bytes):
    path = index.path(row)
    if not path.is_file():
        return None, {"status": "missing_local", "path": str(path)}
    stat = path.stat()
    if max_bytes and stat.st_size > max_bytes:
        return None, {"status": "budget_skipped", "path": str(path), "size": stat.st_size, "byte_limit": max_bytes}
    raw = path.read_bytes()
    after = path.stat()
    require((stat.st_size, stat.st_mtime_ns) == (after.st_size, after.st_mtime_ns), f"Bundle changed: {path}")
    source = {"status": "local", "path": str(path), "size": len(raw), "sha256": hashlib.sha256(raw).hexdigest(),
              "index_content_hash": row["h"], "index_size": row.get("l"),
              "index_size_matches": row.get("l") in (None, len(raw)),
              "index_hash_algorithm": "not_assumed; SHA256 independently measured", "encrypted": bool(row.get("e"))}
    if unity is None:
        return None, {**source, "status": "parser_unavailable"}
    try:
        decoded = decode_bundle(raw, row, config)
        source["decoded_sha256"] = hashlib.sha256(decoded).hexdigest()
        require(decoded.startswith((b"UnityFS\0", b"UnityWeb\0", b"UnityRaw\0")), "Not a recognized Unity bundle")
        # Bytes-only loading. Never invoke external PPtr dereferencing/disk loading.
        env = unity.load(decoded)
        return (env, decoded), {**source, "status": "parsed"}
    except Exception as error:
        return None, {**source, "status": "parse_failed", "error": f"{type(error).__name__}: {error}"}


def csv_document(text):
    stream = io.StringIO(text.lstrip("\ufeff").replace("\r\r\n", "\n"), newline="")
    rows = list(csv.reader(stream, strict=True))
    nonblank = [(i + 1, r) for i, r in enumerate(rows) if r and any(c for c in r)]
    if not nonblank:
        return {"header": [], "rows": [], "blank_rows": len(rows), "issues": ["empty_csv"]}
    _, header = nonblank[0]
    issues, result = [], []
    if len(set(header)) != len(header):
        issues.append("duplicate_header")
    for line, cells in nonblank[1:]:
        if len(cells) != len(header):
            issues.append(f"row_width:{line}:{len(cells)}:{len(header)}")
        result.append({"line": line, "cells": cells, "values": dict(zip(header, cells))})
    return {"header": header, "rows": result, "blank_rows": len(rows) - len(nonblank), "issues": issues}


def resolve_setting(row, enum, formats, index):
    values = row["values"]
    code = values.get("type", "")
    kind = enum.get(int(code)) if re.fullmatch(r"-?\d+", code) else None
    params = [values[k] for k in sorted((k for k in values if re.fullmatch(r"param\d+", k)), key=lambda k: int(k[5:]))]
    result = {**row, "type_value": int(code) if re.fullmatch(r"-?\d+", code) else None,
              "type_name": kind, "params": params, "resources": [], "issues": []}
    if kind is None:
        result["issues"].append("unknown_settings_type")
    authored = formats.get(kind, [])
    if authored:
        for template in authored:
            try:
                if template.get("operation") == "append_param0":
                    require(params and params[0], "Missing authored path parameter")
                    path = template["value"] + params[0]
                else:
                    path = net_format(template["value"], params)
                result["resources"].append({"requested": path, "literal": template,
                                            "relationship": "authored_setting", **index.resolve(path)})
            except InventoryError as error:
                result["issues"].append(str(error))
    else:
        for value in params:
            if value and not re.fullmatch(r"[-+\d.]+", value):
                result["resources"].append({"requested": value, "relationship": "unverified_parameter_candidate",
                                            **index.resolve(value, basename=True)})
        result["resource_semantics"] = "unknown_or_nonresource; raw parameters retained"
    return result


def container_paths(env):
    result = defaultdict(list)
    for obj in env.objects:
        if obj.type.name != "AssetBundle":
            continue
        try:
            entries = obj.read_typetree().get("m_Container", [])
            if isinstance(entries, dict):
                entries = entries.items()
            for name, entry in entries:
                ptr = entry.get("asset", {})
                if ptr.get("m_FileID") == 0:
                    result[(obj.assets_file.name, ptr.get("m_PathID"))].append(name)
        except Exception:
            continue
    return result


def collect_settings(index, config, formats, schema, out, unity, max_bytes):
    enum = {v["value"]: v["name"] for v in schema["settings_enum"]["values"] if not v["sentinel"]}
    candidates = [r for r in index.rows if isinstance(r.get("n"), str)
                  and "live" in r["n"].lower() and "settings" in r["n"].lower()]
    documents, bundles = [], []
    for row in candidates:
        loaded, source = load_bundle(index, row, config, unity, max_bytes)
        bundle = {"record_id": row["record_id"], "asset_name": row["n"], "source": source}
        bundles.append(bundle)
        if loaded is None:
            continue
        env, _ = loaded
        containers = container_paths(env)
        for obj in env.objects:
            if obj.type.name != "TextAsset":
                continue
            try:
                tree = obj.read_typetree()
                text = tree.get("m_Script", "")
                if isinstance(text, bytes):
                    text = text.decode("utf-8-sig")
                require(isinstance(text, str), "Non-text settings TextAsset")
                name = tree.get("m_Name", "")
                parsed = csv_document(text)
                doc_id = digest([row["record_id"], obj.assets_file.name, obj.path_id])
                folder = out / "settings" / doc_id
                folder.mkdir(parents=True, exist_ok=False)
                encoded = text.encode("utf-8", errors="surrogatepass")
                with (folder / "source.csv").open("xb") as stream:
                    stream.write(encoded)
                doc = {"id": doc_id, "record_id": row["record_id"], "asset_name": row["n"],
                       "serialized_file": obj.assets_file.name, "path_id": obj.path_id, "name": name,
                       "container_paths": containers.get((obj.assets_file.name, obj.path_id), []),
                       "music_id": int(name) if re.fullmatch(r"\d+", name) else None,
                       "sha256": hashlib.sha256(encoded).hexdigest(),
                       "source_csv": str(folder.relative_to(out) / "source.csv"), **parsed}
                if "type" in parsed["header"]:
                    doc["rows"] = [resolve_setting(r, enum, formats, index) for r in parsed["rows"]]
                doc["kind"] = "song_settings" if doc["music_id"] is not None and "type" in parsed["header"] else "auxiliary_settings"
                documents.append(doc)
            except Exception as error:
                bundle.setdefault("object_errors", []).append({"path_id": obj.path_id, "error": f"{type(error).__name__}: {error}"})
    return documents, bundles


def finish(out, document):
    files = {}
    for path in sorted(out.rglob("*")):
        if path.is_file():
            files[path.relative_to(out).as_posix()] = fingerprint(path)
    write_json(out / "manifest.json", {"format": FORMAT, "version": VERSION, "phase": document["phase"],
        "source_id": document["source_id"], "files": files, "status": "complete_offline_phase", "runtime": RUNTIME})


def load_evidence(directory, phase):
    directory = Path(directory).resolve(strict=True)
    manifest = read_json(directory / "manifest.json")
    require(manifest.get("format") == FORMAT and manifest.get("version") == VERSION and manifest.get("phase") == phase,
            "Evidence format/version/phase mismatch")
    require(manifest.get("status") == "complete_offline_phase", "Incomplete evidence")
    expected = set(manifest["files"])
    actual = {p.relative_to(directory).as_posix() for p in directory.rglob("*") if p.is_file()}
    require(actual == expected | {"manifest.json"}, "Unmanifested or missing evidence files")
    for relative, source in manifest["files"].items():
        path = (directory / relative).resolve()
        require(path.is_relative_to(directory), "Evidence path escapes directory")
        now = fingerprint(path)
        require((now["sha256"], now["size"]) == (source["sha256"], source["size"]), f"Evidence tampered: {relative}")
    document = read_json(directory / (phase + ".json"))
    require(document.get("source_id") == manifest["source_id"], "Evidence identity mismatch")
    return document


def attach_shows(shows, documents, index):
    known = {s["music_id"]: s for s in shows}
    for doc in documents:
        if doc["kind"] == "song_settings" and doc["music_id"] not in known:
            known[doc["music_id"]] = {"music_id": doc["music_id"], "master": None, "titles": [], "official_has_live": False}
    for mid, show in known.items():
        docs = [d for d in documents if d["kind"] == "song_settings" and d["music_id"] == mid]
        show["settings_ids"] = [d["id"] for d in docs]
        show["settings_status"] = "present" if docs else "missing_or_unextracted"
        show["cohorts"] = (["official_has_live"] if show["official_has_live"] else []) + (["expanded_authored_settings"] if docs else [])
        roots, timeline_roots, issues = set(), set(), []
        for doc in docs:
            for row in doc["rows"]:
                for ref in row.get("resources", []):
                    roots.update(ref["record_ids"])
                    if row.get("type_name") == "Cutt":
                        timeline_roots.update(ref["record_ids"])
                    if ref["status"] != "resolved":
                        issues.append({"document": doc["id"], "line": row["line"], **ref})
        show["root_record_ids"], show["timeline_root_record_ids"] = sorted(roots), sorted(timeline_roots)
        show["resource_record_ids"], show["dependency_issues"] = index.closure(roots)
        show["resource_resolution_issues"] = issues
        show["runtime"] = RUNTIME
    return sorted(known.values(), key=lambda s: s["music_id"])


def catalog(args):
    config_path = Path(args.config).resolve(strict=True)
    config = read_json(config_path)
    persistent = Path(config.get("MainPath", ""))
    require(persistent.is_absolute() and persistent.is_dir(), "Config.MainPath must identify a local directory")
    standalone = config.get("WorkMode") == 1
    meta = Path(args.meta) if args.meta else persistent / ("meta_umaviewer" if standalone else "meta")
    master = Path(args.master) if args.master else persistent / "master" / ("master_umaviewer.mdb" if standalone else "master.mdb")
    library = Path(args.sqlite_library) if args.sqlite_library else config_path.parent / "Assets/Plugins/sqlite3mc_x64.dll"
    schema = parse_dump(args.dump)
    formats = resource_formats(literal_strings(args.strings))
    require(formats["Cutt"] and formats["Bg"], "Authored Cutt/Bg path literals missing")
    sources = {"master": database_identity(master), "meta": database_identity(meta),
               "config": fingerprint(config_path), "dump": fingerprint(args.dump), "strings": fingerprint(args.strings),
               "sqlite_library": fingerprint(library) if library.is_file() else None}
    build_paths = [Path(p) for p in args.build_file]
    if not build_paths:
        root = persistent.parent.parent
        for path in [root / "GameAssembly.dll", root / "UnityPlayer.dll", persistent.parent / "globalgamemanagers",
                     persistent.parent / "il2cpp_data/Metadata/global-metadata.dat"]:
            if path.is_file():
                build_paths.append(path)
    for i, path in enumerate(build_paths):
        sources[f"build_{i}"] = fingerprint(path)
    identity = snapshot_id(sources)
    rows, meta_info = read_meta(meta, library if library.is_file() else None, config)
    index = AssetIndex(rows, persistent / "dat")
    shows, master_info = read_master(master)
    out = new_output(args.out)
    unity = unity_module()
    documents, settings_bundles = collect_settings(index, config, formats, schema, out, unity, args.max_bundle_bytes)
    shows = attach_shows(shows, documents, index)
    related = sorted({r for s in shows for r in s["resource_record_ids"]})
    assets = []
    for rid in related:
        row = index.by_id[rid]
        try:
            path = index.path(row)
            availability = "local_unprobed" if path.is_file() else "missing_local"
            size = path.stat().st_size if path.is_file() else None
        except InventoryError:
            path, availability, size = None, "invalid_index_content_token", None
        assets.append({"record_id": rid, "asset_name": row["n"], "index_content_hash": row["h"],
                       "path": str(path) if path else None, "availability": availability, "size": size,
                       "sha256": None, "hash_status": "measured_when_probed"})
    verify_sources(sources)
    document = {"format": FORMAT, "version": VERSION, "phase": "catalog", "tool": fingerprint(__file__), "created_utc": datetime.now(timezone.utc).isoformat(),
                "source_id": identity, "sources": sources, "data_root": str(index.data_root),
                "config_summary": {k: config.get(k) for k in ("MainPath", "WorkMode", "Region", "Version")},
                "parser": {"UnityPy": getattr(unity, "__version__", None)},
                "master_accounting": {k: v for k, v in master_info.items() if k != "tables"},
                "meta_accounting": meta_info, "settings_bundles": settings_bundles,
                "settings_documents": documents, "shows": shows, "reachable_assets": assets,
                "cohorts": {"official_has_live": sum(s["official_has_live"] for s in shows),
                    "expanded_authored_settings": sum(bool(s["settings_ids"]) for s in shows),
                    "settings_textassets": len(documents),
                    "expanded_not_official": [s["music_id"] for s in shows if s["settings_ids"] and not s["official_has_live"]]},
                "runtime": RUNTIME, "limitations": [
                    "Source presence is not deserialization, runtime import, or fidelity.",
                    "Expanded settings variants are separate from official has_live; viewer UI membership unverified.",
                    "Runtime-computed paths and branches are not proven by index dependency closure.",
                    "Probe phases record explicit budgets, candidates, missing sources and unreadable objects.",
                    "Build and dump hashes are separate; matching build generation is not asserted."]}
    write_json(out / "schema.json.gz", schema)
    write_json(out / "formats.json", formats)
    write_json(out / "asset_index.json.gz", rows)
    write_json(out / "master_tables.json.gz", master_info["tables"])
    write_json(out / "catalog.json", document)
    finish(out, document)
    return document


def schema_tree(node):
    if node is None:
        return None
    names = ("m_Type", "m_Name", "m_ByteSize", "m_Index", "m_MetaFlag", "m_Version", "m_TypeFlags", "m_RefTypeHash")
    value = {name: getattr(node, name, None) for name in names}
    value["children"] = [schema_tree(child) for child in node.m_Children]
    return value


def schema_paths(node):
    paths = {}
    def visit(current, path):
        paths[path] = current["m_Type"]
        for child in current["children"]:
            if child["m_Type"] == "Array":
                for element in child["children"]:
                    if element["m_Name"] == "data":
                        visit(element, path + "[]")
            else:
                visit(child, (path + "." if path else "") + child["m_Name"])
    if node:
        visit(node, "")
    return paths


def json_tree(value):
    """Retain authored nonfinite floats explicitly; never emit invalid JSON."""
    if isinstance(value, dict):
        return {str(k): json_tree(v) for k, v in value.items()}
    if isinstance(value, (list, tuple)):
        return [json_tree(v) for v in value]
    if isinstance(value, bytes):
        return {"$bytes_hex": value.hex()}
    if isinstance(value, float) and not math.isfinite(value):
        return {"$float": repr(value)}
    require(value is None or isinstance(value, (str, bool, int, float)), f"Unsupported tree value {type(value).__name__}")
    return value


def pointer_ref(pointer, local_file, externals):
    fid, pid = pointer.get("m_FileID"), pointer.get("m_PathID")
    result = {"file_id": fid, "path_id": pid, "target_serialized_file": None}
    if type(fid) is not int or type(pid) is not int:
        return {**result, "status": "invalid_pointer"}
    if pid == 0:
        return {**result, "status": "null"}
    if fid == 0:
        return {**result, "status": "local", "target_serialized_file": local_file}
    if 0 < fid <= len(externals):
        external = externals[fid - 1]
        return {**result, "status": "external_unresolved", "external": external,
                "target_serialized_file": external["path"].replace("\\", "/").rsplit("/", 1)[-1]}
    return {**result, "status": "invalid_external_index"}


def script_identity(script, pointer):
    if script is None:
        return {"status": "unresolved", "reference": pointer}
    return {"status": "resolved", "assembly": script.get("m_AssemblyName"),
            "namespace": script.get("m_Namespace"), "class": script.get("m_ClassName"),
            "name": script.get("m_Name"), "properties_hash": script.get("m_PropertiesHash"),
            "execution_order": script.get("m_ExecutionOrder"), "reference": pointer}


def script_name(script):
    if not script or script.get("status") != "resolved":
        return None
    return f"{script.get('assembly')}::{script.get('namespace')}.{script.get('class')}"


def declared_field(schema, class_hint, field):
    types = schema["types"]
    qualified = class_hint if class_hint in types else LIVE_NS + "." + class_hint
    seen = set()
    while qualified in types and qualified not in seen:
        seen.add(qualified)
        current = types[qualified]
        for item in current["fields"]:
            if item["name"] == field:
                return item["type"]
        parent = current.get("parent") or ""
        qualified = parent if parent in types else current["namespace"] + "." + parent
    return None


def enum_for(schema, typename):
    if not typename:
        return None
    item = schema["types"].get(typename, schema["types"].get(LIVE_NS + "." + typename))
    return item if item and item["kind"] == "enum" else None


BRANCH_NAME = re.compile(r"(?:type|mode|flag|attribute|enable|disable|variation|sheet|mask|layer|wrap|blend|interpolat|easing|index|^is[A-Z_]|^use[A-Z_])", re.I)


def summarize_tree(tree, paths, metadata, local_file, externals, *, max_nodes=1000000):
    """All nested groups/lists; frame keys are not curve time keys. Raw data retained.

    Branch candidates are typed bool/enums or named selectors, NOT executed branches.
    """
    lists, keys, refs, branches = [], [], [], defaultdict(Counter)
    branch_types, scalars, issues, type_cache = {}, {}, [], {}
    count = {"nodes": 0, "fields": 0, "lists": 0, "groups": 0, "keys": 0}
    def walk(value, path, normal):
        count["nodes"] += 1
        if count["nodes"] > max_nodes:
            return
        if isinstance(value, dict):
            count["fields"] += len(value)
            if {"m_FileID", "m_PathID"} <= value.keys():
                refs.append({"path": path, **pointer_ref(value, local_file, externals)})
                return
            for name, child in value.items():
                if count["nodes"] > max_nodes:
                    break
                child_path = (path + "." if path else "") + name
                child_norm = (normal + "." if normal else "") + name
                if not isinstance(child, (dict, list, tuple, bytes)):
                    if child_norm not in type_cache:
                        declared = declared_field(metadata, paths.get(normal, ""), name)
                        type_cache[child_norm] = (declared, enum_for(metadata, declared))
                    declared, enum = type_cache[child_norm]
                    if declared == "bool" or enum or isinstance(child, bool) or BRANCH_NAME.search(name):
                        branches[child_norm][canonical(json_tree(child))] += 1
                        branch_types[child_norm] = {"declared_type": declared, "serialized_type": paths.get(child_norm),
                                                  "enum": enum["values"] if enum else None}
                    if not normal:
                        scalars[name] = json_tree(child)
                walk(child, child_path, child_norm)
        elif isinstance(value, (list, tuple)):
            count["lists"] += 1
            direct_keys = [v for v in value if isinstance(v, dict) and ("frame" in v or "_frame" in v)]
            frames = [v.get("frame", v.get("_frame")) for v in direct_keys]
            valid = [v for v in frames if type(v) in (int, float) and math.isfinite(v)]
            is_key_list = bool(direct_keys) or paths.get(normal + "[].frame") is not None or paths.get(normal + "[]._frame") is not None
            item = {"path": path, "normalized_path": normal, "length": len(value),
                    "element_type": paths.get(normal + "[]"), "key_count": len(direct_keys)}
            lists.append(item)
            if is_key_list:
                deltas = Counter(b - a for a, b in zip(valid, valid[1:]))
                keys.append({**item, "frames_authored_order": json_tree(frames),
                    "frame_interval": [min(valid), max(valid)] if valid else None,
                    "adjacent_delta_counts": [[k, v] for k, v in sorted(deltas.items())],
                    "nonfinite_or_invalid_frames": len(frames) - len(valid),
                    "out_of_order": any(b < a for a, b in zip(valid, valid[1:])),
                    "unique_frames": len(set(valid)), "unit": "authored_frame; no timeLength conversion"})
                count["keys"] += len(direct_keys)
            elif any(isinstance(v, dict) for v in value):
                count["groups"] += len(value)
            for i, child in enumerate(value):
                if count["nodes"] > max_nodes:
                    break
                walk(child, f"{path}[{i}]", normal + "[]")
    walk(tree, "", "")
    if count["nodes"] > max_nodes:
        issues.append("node_budget_exceeded; raw tree retained, summary incomplete")
    branch_rows = [{"path": p, **branch_types[p],
                    "values": [{"value": json.loads(k), "count": v} for k, v in sorted(c.items())],
                    "classification": "source_branch_candidate_not_executed"} for p, c in sorted(branches.items())]
    fields = []
    for name, value in tree.items():
        sequences = [k for k in keys if k["path"] == name or k["path"].startswith((name + ".", name + "["))]
        fields.append({"name": name, "serialized_type": paths.get(name),
            "direct_list_length": len(value) if isinstance(value, (list, tuple)) else None,
            "nested_key_list_count": len(sequences), "key_count": sum(k["key_count"] for k in sequences),
            "key_intervals": [{"path": k["path"], "interval": k["frame_interval"]} for k in sequences if k["key_count"]]})
    count["top_fields"] = len(tree)
    count["timeline_key_groups"] = len(keys)
    return {"counts": count, "fields": fields, "lists": lists, "key_sequences": keys, "branches": branch_rows,
            "references": refs, "top_scalars": scalars, "issues": issues,
            "group_count_semantics": "groups counts all non-key dictionary-list elements (including curves); timeline_key_groups counts key containers"}


def feature_rows(summary, script, obj_type):
    features = {}
    def add(kind, detail, occurrences=1):
        key = kind + ":" + canonical(detail)
        if key in features:
            features[key]["occurrences"] += occurrences
        else:
            features[key] = {"id": key, "kind": kind, "detail": detail, "occurrences": occurrences}
    identity = script_name(script)
    if identity:
        add("component", identity)
    else:
        add("unity_type", obj_type)
    if script and script.get("namespace") == LIVE_NS:
        for key in summary["key_sequences"]:
            if key["key_count"]:
                add("key_type", key.get("element_type") or {"unknown_path": key["normalized_path"]}, key["key_count"])
                add("timeline_field", {"script": identity, "field": key["normalized_path"]}, key["key_count"])
        for branch in summary["branches"]:
            # List branch values may contain target IDs. They remain source signatures;
            # no minimum/maximum value is invented, and raw counts stay inspectable.
            for value in branch["values"]:
                add("branch", {"script": identity, "field": branch["path"], "value": value["value"]}, value["count"])
    return list(features.values())


def extract_bundle(env, decoded, row, source, out, metadata, args):
    # Every archive has its own new directory. Authored paths are metadata only,
    # never filesystem destinations; no archive extract-all operation is used.
    source_id = digest([row["record_id"], source["sha256"]])
    folder = out / "bundles" / source_id
    folder.mkdir(parents=True, exist_ok=False)
    if args.retain_bundles:
        with (folder / "source.bundle").open("xb") as stream:
            stream.write(decoded)
    containers, scripts, externals = container_paths(env), {}, {}
    file_rows = []
    for asset in env.assets:
        external = [{"path": x.path, "guid": bytes(x.guid).hex(), "type": x.type} for x in asset.externals]
        externals[asset.name] = external
        file_rows.append({"name": asset.name, "externals": external, "unity_version": getattr(asset, "unity_version", None)})
    for obj in env.objects:
        if obj.type.name == "MonoScript":
            try:
                scripts[(obj.assets_file.name, obj.path_id)] = obj.read_typetree()
            except Exception:
                pass
    objects, schemas = [], {}
    for obj in sorted(env.objects, key=lambda o: (o.assets_file.name, o.path_id)):
        local = obj.assets_file.name
        object_id = digest([row["record_id"], local, obj.path_id])
        record = {"id": object_id, "record_id": row["record_id"], "serialized_file": local,
                  "path_id": obj.path_id, "unity_type": obj.type.name, "byte_size": obj.byte_size,
                  "container_paths": containers.get((local, obj.path_id), []), "runtime": RUNTIME}
        objects.append(record)
        try:
            node = schema_tree(obj.serialized_type.node)
            if node:
                schema_id = digest(node)
                if schema_id not in schemas:
                    schemas[schema_id] = node
                    write_json(folder / ("schema_" + schema_id + ".json.gz"), node)
                record["schema_id"] = schema_id
                record["schema_path"] = (folder / ("schema_" + schema_id + ".json.gz")).relative_to(out).as_posix()
            else:
                record["schema_status"] = "missing_type_tree"
            if args.max_object_bytes and obj.byte_size > args.max_object_bytes:
                record["status"] = "object_budget_skipped"
                continue
            tree = obj.read_typetree()
            record["name"] = tree.get("m_Name")
            if obj.type.name == "MonoScript":
                record["script_declaration"] = json_tree(tree)
            if obj.type.name == "MonoBehaviour":
                pointer = pointer_ref(tree.get("m_Script", {}), local, externals[local])
                target = scripts.get((pointer["target_serialized_file"], pointer["path_id"]))
                record["script"] = script_identity(target, pointer)
            paths = schema_paths(node)
            if record.get("script", {}).get("status") == "resolved":
                paths[""] = record["script"]["class"]
            summary = summarize_tree(tree, paths, metadata, local, externals[local], max_nodes=args.max_nodes)
            summary_path = folder / ("summary_" + object_id + ".json.gz")
            write_json(summary_path, summary)
            record["summary_path"] = summary_path.relative_to(out).as_posix()
            # Full per-list/branch/key-order data is retained once in the per-object
            # summary. Main manifests stay bounded rather than repeating millions
            # of curve-list dictionaries and enum declarations.
            record["summary"] = {k: v for k, v in summary.items() if k not in {"lists", "branches", "fields", "key_sequences"}}
            record["summary"]["key_sequences"] = [{k: v for k, v in sequence.items()
                if k not in {"frames_authored_order", "adjacent_delta_counts"}} for sequence in summary["key_sequences"]]
            record["features"] = feature_rows(summary, record.get("script"), obj.type.name)
            if obj.type.name == "Shader":
                shader_name = tree.get("m_ParsedForm", {}).get("m_Name", tree.get("m_Name"))
                if shader_name:
                    detail = {"name": shader_name}
                    record["features"].append({"id": "shader:" + canonical(detail), "kind": "shader", "detail": detail, "occurrences": 1})
            if obj.type.name == "Material":
                record["material"] = {k: json_tree(v) for k, v in tree.items() if k in (
                    "m_Shader", "m_ShaderKeywords", "m_ValidKeywords", "m_InvalidKeywords", "m_SavedProperties",
                    "m_CustomRenderQueue", "m_LightmapFlags", "m_EnableInstancingVariants", "m_DoubleSidedGI")}
            raw_path = folder / ("object_" + object_id + ".json.gz")
            write_json(raw_path, json_tree(tree))
            record["raw_tree_path"] = raw_path.relative_to(out).as_posix()
            record["raw_tree_sha256"] = fingerprint(raw_path)["sha256"]
            record["status"] = "extracted" if not summary["issues"] else "summary_partial_raw_retained"
            if record.get("script", {}).get("namespace") == LIVE_NS:
                record["live_kind"] = record["script"]["class"]
                if record["live_kind"] == "LiveTimelineWorkSheet":
                    record["worksheet"] = {k: json_tree(tree.get(k)) for k in (
                        "enableAtRuntime", "enableAtEdit", "SheetType", "SheetVariationId", "IsVariationSheet",
                        "targetCameraIndex", "TotalTimeLength", "version")}
                    record["worksheet"]["filtering"] = "none; disabled and variation sheets retained"
                if record["live_kind"] == "LiveTimelineData":
                    record["timeline"] = {"timeLength_raw": tree.get("timeLength"), "version": tree.get("version"),
                        "duration_interpretation": "not_converted; timeLength is not a key-frame count",
                        "worksheet_references": [r for r in summary["references"] if r["path"].startswith("worksheetList")]}
        except Exception as error:
            record["status"] = "extraction_failed"
            record["error"] = f"{type(error).__name__}: {error}"
    return {"record_id": row["record_id"], "asset_name": row["n"], "source": source,
            "directory": folder.relative_to(out).as_posix(), "serialized_files": file_rows, "objects": objects,
            "object_status_counts": dict(Counter(o["status"] for o in objects)),
            "schema_count": len(schemas), "runtime": RUNTIME}


def probe_candidates(document, index, phase):
    related = {r for show in document["shows"] for r in show["resource_record_ids"]}
    timeline = set()
    for show in document["shows"]:
        closure, _ = index.closure(show["timeline_root_record_ids"])
        roots = [index.by_id[r]["n"].split("/")[0].casefold() for r in show["timeline_root_record_ids"]]
        timeline.update(r for r in closure if index.by_id[r]["n"].split("/")[0].casefold() in roots)
    # Structural stage roots and settings first in dependency phases; content roots
    # are authored settings, never hardcoded controller000 or cutt_son conventions.
    roots = {r for show in document["shows"] for r in show["root_record_ids"]}
    targets = timeline if phase == "timelines" else related
    return sorted(targets, key=lambda r: (0 if r in timeline else 1 if r in roots else 2,
                                          index.by_id[r]["n"], r))


def probe(args):
    catdir = Path(args.catalog).resolve(strict=True)
    document = load_evidence(catdir, "catalog")
    verify_sources(document["sources"], verify_tool=False)
    config = read_json(document["sources"]["config"]["path"])
    index = AssetIndex(read_json(catdir / "asset_index.json.gz"), document["data_root"])
    metadata = read_json(catdir / "schema.json.gz")
    targets = probe_candidates(document, index, args.phase)
    if args.asset_name:
        explicit = set()
        for name in args.asset_name:
            match = index.resolve(name)
            require(match["status"] == "resolved", f"Asset name must resolve uniquely: {name}")
            explicit.update(match["record_ids"])
        require(explicit <= set(targets), "Named assets must belong to the authored candidate closure")
        targets = [rid for rid in targets if rid in explicit]
    prior_ids, priors = set(), []
    for prior_path, prior in gather_probe_inputs(args.prior, document["source_id"]):
        priors.append({"path": str(prior_path), "manifest": fingerprint(prior_path / "manifest.json")})
        prior_ids.update(r["record_id"] for r in prior["bundles"]
                         if r["source"]["status"] == "parsed"
                         and all(o["status"] == "extracted" for o in r["objects"]))
    remaining = [r for r in targets if r not in prior_ids]
    selected = remaining[args.offset:args.offset + args.limit] if args.limit else remaining[args.offset:]
    out = new_output(args.out)
    unity = unity_module()
    bundles, started = [], time.monotonic()
    for sequence, rid in enumerate(selected):
        if args.seconds and time.monotonic() - started >= args.seconds:
            break
        row = index.by_id[rid]
        try:
            loaded, source = load_bundle(index, row, config, unity, args.max_bundle_bytes)
            if loaded is None:
                bundle = {"record_id": rid, "asset_name": row["n"], "source": source, "objects": []}
            else:
                bundle = extract_bundle(*loaded, row, source, out, metadata, args)
        except Exception as error:
            bundle = {"record_id": rid, "asset_name": row["n"], "source": {
                "status": "extraction_failed", "error": f"{type(error).__name__}: {error}"}, "objects": []}
        bundles.append(bundle)
        if sequence % 10 == 0:
            print(f"Probe {sequence + 1}/{len(selected)} {row['n']}: {bundle['source']['status']}", file=sys.stderr, flush=True)
    verify_sources(document["sources"], verify_tool=False)
    attempted = {r["record_id"] for r in bundles}
    report = {"format": FORMAT, "version": VERSION, "phase": "probe", "probe_phase": args.phase,
        "source_id": document["source_id"], "created_utc": datetime.now(timezone.utc).isoformat(),
        "catalog": str(catdir), "catalog_manifest": fingerprint(catdir / "manifest.json"), "priors": priors,
        "parser": {"UnityPy": getattr(unity, "__version__", None)},
        "tool": fingerprint(__file__),
        "limits": {k: getattr(args, k) for k in ("offset", "limit", "seconds", "max_bundle_bytes", "max_object_bytes", "max_nodes", "retain_bundles", "asset_name")},
        "candidate_record_ids": targets, "selected_record_ids": selected,
        "prior_record_ids": sorted(prior_ids & set(targets)),
        "unattempted_record_ids": [r for r in targets if r not in attempted and r not in prior_ids],
        "bundles": bundles, "bundle_status_counts": dict(Counter(r["source"]["status"] for r in bundles)),
        "elapsed_seconds": time.monotonic() - started, "runtime": RUNTIME,
        "limitations": ["Time budget is checked between bundles, not a native parser timeout.",
                        "Serialized-file dependencies and raw PPtrs are retained; no external auto-loading.",
                        "Metadata bundle closure is a candidate set, not proof every bundled object is runtime-reachable.",
                        "No raw worksheet is filtered by enableAtRuntime, position, variation or sheet index."]}
    write_json(out / "probe.json", report)
    finish(out, report)
    return report


def greedy_cover(candidates, universe=None, limit=0):
    """Deterministic greedy union, no implication of optimality or unknown coverage."""
    sets = {str(key): set(values) for key, values in candidates.items()}
    observed = set().union(*sets.values()) if sets else set()
    required = observed if universe is None else set(universe)
    uncovered, selected = set(required), []
    while uncovered and sets and (not limit or len(selected) < limit):
        key = min(sets, key=lambda k: (-len(sets[k] & uncovered), k))
        gain = sorted(sets[key] & uncovered)
        if not gain:
            break
        selected.append({"candidate": key, "new_feature_count": len(gain), "new_features": gain})
        uncovered.difference_update(gain)
        del sets[key]
    return {"algorithm": "deterministic_greedy_not_minimum_proof", "selected": selected,
            "universe_count": len(required), "covered_count": len(required - uncovered),
            "uncovered": sorted(uncovered), "unknown": sorted(required - observed)}


def key_channel_candidates(metadata, key_type):
    # Enum names and key-type names are separate authored systems. Exact normalized
    # name correspondence is a CANDIDATE only; never guess ordinal shifts or aliases.
    if not key_type:
        return []
    token = re.sub(r"^LiveTimelineKey|Data$", "", key_type)
    return [v for v in metadata["channel_enum"]["values"] if not v["sentinel"] and v["name"] == token]


def gather_probe_inputs(paths, source_id):
    documents, pending, seen = [], deque(Path(p).resolve() for p in paths), set()
    while pending:
        path = pending.popleft()
        if path in seen:
            continue
        seen.add(path)
        probe_doc = load_evidence(path, "probe")
        require(probe_doc["source_id"] == source_id, "Probe source identity mismatch")
        for prior in probe_doc.get("priors", []):
            require(fingerprint(Path(prior["path"]) / "manifest.json")["sha256"] == prior["manifest"]["sha256"],
                    "Prior manifest changed")
            pending.append(Path(prior["path"]).resolve())
        documents.append((path, probe_doc))
    return documents


def report(args):
    catdir = Path(args.catalog).resolve(strict=True)
    catalog_doc = load_evidence(catdir, "catalog")
    metadata = read_json(catdir / "schema.json.gz")
    catalog_assets = {a["record_id"]: a for a in catalog_doc.get("reachable_assets", [])}
    probes = gather_probe_inputs(args.probe, catalog_doc["source_id"])
    bundles, objects, locations = {}, {}, {}
    for path, probe_doc in probes:
        for bundle in probe_doc["bundles"]:
            rid = bundle["record_id"]
            prior = bundles.get(rid)
            if prior and prior["source"].get("sha256") and bundle["source"].get("sha256"):
                require(prior["source"]["sha256"] == bundle["source"]["sha256"], "Conflicting bundle source digests")
            if not prior or len(bundle["objects"]) >= len(prior["objects"]):
                bundles[rid] = bundle
            for obj in bundle["objects"]:
                previous = objects.get(obj["id"])
                if previous and previous.get("raw_tree_sha256") and obj.get("raw_tree_sha256"):
                    require(previous["raw_tree_sha256"] == obj["raw_tree_sha256"], "Conflicting raw object evidence")
                if not previous or obj.get("raw_tree_sha256"):
                    objects[obj["id"]] = obj
                    locations[obj["id"]] = str(path)
    # Main report only needs compact counts/key intervals/references. Complete
    # summaries remain immutable in their probe evidence, including older inline v1.
    for obj in objects.values():
        summary = obj.get("summary", {})
        for key in ("lists", "branches", "fields"):
            summary.pop(key, None)
        for sequence in summary.get("key_sequences", []):
            sequence.pop("frames_authored_order", None)
            sequence.pop("adjacent_delta_counts", None)
    by_target, by_record = defaultdict(list), defaultdict(list)
    for oid, obj in objects.items():
        by_target[(obj["serialized_file"], obj["path_id"])].append(oid)
        by_record[obj["record_id"]].append(oid)
    edges, adjacency = [], defaultdict(set)
    for oid, obj in objects.items():
        for ref in obj.get("summary", {}).get("references", []):
            if ref["status"] == "null":
                continue
            targets = by_target.get((ref.get("target_serialized_file"), ref.get("path_id")), [])
            if ref["file_id"] == 0:
                targets = [t for t in targets if objects[t]["record_id"] == obj["record_id"]]
            status = "resolved" if len(targets) == 1 else "ambiguous" if targets else "unresolved"
            edges.append({"from": oid, "field": ref["path"], "pointer": ref, "targets": targets, "status": status})
            adjacency[oid].update(targets)
    feature_index = {}
    show_features, show_summaries = {}, []
    settings = {d["id"]: d for d in catalog_doc["settings_documents"]}
    for show in catalog_doc["shows"]:
        if not show["official_has_live"] and not show["settings_ids"]:
            continue
        mid = str(show["music_id"])
        relevant = {oid for rid in show["resource_record_ids"] for oid in by_record[rid]}
        roots = {oid for rid in show["root_record_ids"] for oid in by_record[rid] if objects[oid]["container_paths"]}
        reached, queue = set(), deque(sorted(roots))
        while queue:
            oid = queue.popleft()
            if oid in reached:
                continue
            reached.add(oid)
            queue.extend(adjacency[oid] - reached)
        present = set()
        worksheets, carrier_features = [], set()
        def register(feature, oid=None):
            fid = feature["id"]
            present.add(fid)
            entry = feature_index.setdefault(fid, {"id": fid, "kind": feature["kind"], "detail": feature["detail"],
                "shows": set(), "official_shows": set(), "objects": set(), "runtime": RUNTIME})
            entry["shows"].add(mid)
            if show["official_has_live"]:
                entry["official_shows"].add(mid)
            if oid:
                entry["objects"].add(oid)
        for oid in sorted(relevant):
            obj = objects[oid]
            for feature in obj.get("features", []):
                # All authored raw timeline variants belong in the source census.
                # Other shader/component carrier siblings are NOT evidence that a
                # song uses the system; retain them in graph/probe, not the union.
                if obj.get("live_kind") or oid in reached:
                    register(feature, oid)
                else:
                    carrier_features.add(feature["id"])
            if "worksheet" in obj:
                worksheets.append({"object": oid, "name": obj.get("name"), **obj["worksheet"],
                    "counts": obj["summary"]["counts"], "key_types": sorted({k["element_type"] for k in obj["summary"]["key_sequences"]
                        if k["key_count"] and k.get("element_type")}), "source_status": obj["status"]})
        for sid in show["settings_ids"]:
            for row in settings[sid]["rows"]:
                if "type_value" in row:
                    detail = {"type_name": row["type_name"], "type_value": row["type_value"]}
                    register({"id": "setting_type:" + canonical(detail), "kind": "setting_type", "detail": detail})
        missing = [rid for rid in show["resource_record_ids"] if rid not in bundles]
        failed = [rid for rid in show["resource_record_ids"] if rid in bundles and bundles[rid]["source"]["status"] != "parsed"]
        known_missing = [rid for rid in show["resource_record_ids"]
                         if catalog_assets.get(rid, {}).get("availability") == "missing_local"]
        partial = [oid for oid in relevant if objects[oid]["status"] != "extracted"]
        unresolved = [e for e in edges if e["from"] in relevant and e["status"] != "resolved"]
        show_features[mid] = present
        show_summaries.append({"music_id": show["music_id"], "titles": show["titles"], "cohorts": show["cohorts"],
            "settings_status": show["settings_status"], "worksheet_count": len(worksheets), "worksheets": worksheets,
            "observed_feature_count": len(present), "feature_signature_sha256": digest(sorted(present)),
            "candidate_object_count": len(relevant), "root_object_count": len(roots),
            "bundle_carrier_feature_count_excluded_from_union": len(carrier_features - present),
            "pptr_reachable_object_count": len(reached), "bundle_companions_not_proven_reachable": len(relevant - reached),
            "pptr_reachable_objects": sorted(reached), "unprobed_record_ids": missing, "unavailable_record_ids": failed,
            "known_missing_local_record_ids_at_catalog": known_missing,
            "partial_objects": sorted(partial), "unresolved_reference_count": len(unresolved),
            "resource_resolution_issues": show["resource_resolution_issues"],
            "extraction_status": "partial_or_unknown" if (missing or failed or partial or unresolved or not worksheets
                or show["resource_resolution_issues"] or show["settings_status"] != "present") else "extracted_candidates",
            "runtime": RUNTIME})

    features = []
    for item in feature_index.values():
        item = {**item, "shows": sorted(item["shows"]), "official_shows": sorted(item["official_shows"]),
                "objects": sorted(item["objects"])}
        item["show_count"], item["official_show_count"] = len(item["shows"]), len(item["official_shows"])
        features.append(item)
    kinds = {"key_type": 0, "setting_type": 1, "component": 2, "shader": 3, "timeline_field": 4, "branch": 5, "unity_type": 6}
    prioritized = sorted(features, key=lambda x: (kinds.get(x["kind"], 99), -x["official_show_count"], -x["show_count"], x["id"]))
    for rank, feature in enumerate(prioritized, 1):
        feature["priority_rank"] = rank
        if feature["kind"] == "key_type" and isinstance(feature["detail"], str):
            feature["channel_name_candidates"] = key_channel_candidates(metadata, feature["detail"])
            feature["channel_mapping_status"] = "name_correspondence_only; native dataType getter not executed"
    structural = {f["id"] for f in features if f["kind"] != "branch"}
    key_features = {f["id"] for f in features if f["kind"] == "key_type"}
    baseline_mid = getattr(args, "baseline_music_id", None)
    baseline = None
    if baseline_mid is not None:
        baseline_key = str(baseline_mid)
        require(baseline_key in show_features, "Baseline music id is absent from the probed catalog")
        present = show_features[baseline_key] & key_features
        baseline = {"music_id": baseline_mid, "observed_key_type_count": len(present),
            "unobserved_in_baseline": sorted(key_features - present),
            "incremental_greedy_union": greedy_cover({k: v & (key_features - present) for k, v in show_features.items()},
                                                      limit=args.representatives),
            "scope": "source key types only; not runtime imports or proof of branch completeness"}
    key_types = {f["detail"] for f in features if f["kind"] == "key_type" and isinstance(f["detail"], str)}
    corresponding = {c["name"] for key in key_types for c in key_channel_candidates(metadata, key)}
    unobserved = [v for v in metadata["channel_enum"]["values"] if not v["sentinel"] and v["name"] not in corresponding]
    output = {"format": FORMAT, "version": VERSION, "phase": "report", "source_id": catalog_doc["source_id"],
        "created_utc": datetime.now(timezone.utc).isoformat(), "catalog": str(catdir), "tool": fingerprint(__file__),
        "catalog_manifest": fingerprint(catdir / "manifest.json"),
        "probe_inputs": [{"path": str(path), "manifest": fingerprint(path / "manifest.json")} for path, _ in probes],
        "cohorts": catalog_doc["cohorts"], "shows": show_summaries,
        "summary": {"probed_bundles": len(bundles), "objects": len(objects),
            "raw_worksheets": sum("worksheet" in obj for obj in objects.values()),
            "disabled_raw_worksheets": sum(obj.get("worksheet", {}).get("enableAtRuntime") == 0 for obj in objects.values()),
            "variation_raw_worksheets": sum(bool(obj.get("worksheet", {}).get("IsVariationSheet")) for obj in objects.values()),
            "observed_features": len(features), "observed_key_types": len(key_types),
            "source_channel_values": len(metadata["channel_enum"]["values"]),
            "source_channels_excluding_sentinels": metadata["channel_count_excluding_sentinels"],
            "bundle_status_counts": dict(Counter(b["source"]["status"] for b in bundles.values()))},
        "feature_union_scope": "All raw live timeline variants plus PPtr-reachable dependencies; unreferenced carrier siblings excluded.",
        "representative_structural_union": greedy_cover({k: v & structural for k, v in show_features.items()}, limit=args.representatives),
        "representative_full_union": greedy_cover(show_features, limit=args.representatives),
        "representative_key_type_union": greedy_cover({k: v & key_features for k, v in show_features.items()}, limit=args.representatives),
        "baseline_key_type_comparison": baseline,
        "unknown_or_uncovered": {"channels_without_exact_key_type_name_correspondence": unobserved,
            "channel_mapping_warning": "Missing key/name correspondence does not prove absence; aliases/getters unknown.",
            "unprobed_bundles": sorted({rid for s in show_summaries for rid in s["unprobed_record_ids"]}),
            "unavailable_bundles": sorted({rid for s in show_summaries for rid in s["unavailable_record_ids"]}),
            "known_missing_local_at_catalog": [catalog_assets[rid] for rid in sorted({rid for s in show_summaries
                for rid in s["known_missing_local_record_ids_at_catalog"]})],
            "partial_objects": sorted({oid for s in show_summaries for oid in s["partial_objects"]}),
            "unresolved_references": [e for e in edges if e["status"] != "resolved"],
            "runtime_implementation": "all features unsupported/unverified by this offline probe"},
        "runtime": RUNTIME, "limitations": [
            "Greedy union covers observed source signatures, not runtime completeness or optimal set cover.",
            "All disabled/variation worksheets counted; first-sheet-only historical sweeps not used.",
            "Enum sentinels excluded dynamically; no hardcoded coverage denominator.",
            "Bundle companions and PPtr-reachable objects differ; dynamic string dependencies may remain.",
            "Raw fields do not prove port deserialization or implementation.",
            "timeLength/TotalTimeLength remain authored scalars; no frame count inferred from seconds."]}
    out = new_output(args.out)
    write_json(out / "report.json", output)
    write_json(out / "features.json.gz", prioritized)
    write_json(out / "dependency_graph.json.gz", {"objects": [{"id": oid, "record_id": obj["record_id"],
        "unity_type": obj["unity_type"], "name": obj.get("name"), "script": obj.get("script"),
        "source_evidence_directory": locations[oid], "raw_tree_path": obj.get("raw_tree_path"),
        "schema_path": obj.get("schema_path"), "summary_path": obj.get("summary_path"), "status": obj["status"]} for oid, obj in objects.items()], "edges": edges})
    finish(out, output)
    return output


def nonnegative(value):
    if re.fullmatch(r"\d+", value) is None:
        raise argparse.ArgumentTypeError("Expected nonnegative integer")
    return int(value)


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = parser.add_subparsers(dest="command", required=True)
    cat = sub.add_parser("catalog", help="Read-only catalog before viewer deserialization")
    cat.add_argument("--config", required=True)
    cat.add_argument("--master")
    cat.add_argument("--meta")
    cat.add_argument("--sqlite-library")
    cat.add_argument("--dump", required=True)
    cat.add_argument("--strings", required=True)
    cat.add_argument("--build-file", action="append", default=[])
    cat.add_argument("--max-bundle-bytes", type=nonnegative, default=256 * 1024 * 1024)
    cat.add_argument("--out", required=True)
    cat.set_defaults(run=catalog)
    pro = sub.add_parser("probe", help="Bounded raw typetree and dependency extraction")
    pro.add_argument("--catalog", required=True)
    pro.add_argument("--phase", choices=("timelines", "dependencies"), required=True)
    pro.add_argument("--prior", action="append", default=[])
    pro.add_argument("--offset", type=nonnegative, default=0)
    pro.add_argument("--limit", type=nonnegative, default=0, help="Zero means all candidates")
    pro.add_argument("--seconds", type=nonnegative, default=0, help="Budget checked between bundles")
    pro.add_argument("--max-bundle-bytes", type=nonnegative, default=256 * 1024 * 1024)
    pro.add_argument("--max-object-bytes", type=nonnegative, default=64 * 1024 * 1024)
    pro.add_argument("--max-nodes", type=nonnegative, default=1000000)
    pro.add_argument("--retain-bundles", action="store_true")
    pro.add_argument("--asset-name", action="append", default=[], help="Select exact index names from this phase's candidate set")
    pro.add_argument("--out", required=True)
    pro.set_defaults(run=probe)
    rep = sub.add_parser("report", help="Source signatures and union, never runtime coverage")
    rep.add_argument("--catalog", required=True)
    rep.add_argument("--probe", action="append", default=[])
    rep.add_argument("--representatives", type=nonnegative, default=0)
    rep.add_argument("--baseline-music-id", type=nonnegative, help="Compare source key-type union against one authored show")
    rep.add_argument("--out", required=True)
    rep.set_defaults(run=report)
    args = parser.parse_args(argv)
    try:
        result = args.run(args)
        print(canonical({"output": str(Path(args.out).resolve()), "phase": result["phase"],
            "source_id": result["source_id"], "summary": result.get("summary", result.get("cohorts", result.get("bundle_status_counts")))}))
        return 0
    except (InventoryError, OSError, ValueError, sqlite3.Error) as error:
        print(f"Offline inventory failed: {error}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
