"""Local read-only code lookup and pinned live-catalog inspection; use Python -I -B."""
import argparse
import importlib.util
import json
import os
from pathlib import Path
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[1]
SCOPES = {"runtime": ("Assets/Scripts",), "shaders": ("Assets/Resources", "Assets/Shaders"),
          "tests": ("Assets/Tests", "tests"), "tools": ("tools",),
          "docs": ("docs", "README.md", "CLAUDE.md", "not_working.md", "AGENTS.md")}
SUFFIXES = {".cs", ".shader", ".hlsl", ".cginc", ".compute", ".py", ".md", ".txt"}
IGNORED = {".git", "__pycache__", "node_modules", "Library", "Temp", "obj", "bin"}
MAX_BYTES = 2 * 1024 * 1024  # Search budget, not a native content limit.


def sources(root, scope):
    root = Path(root).resolve(strict=True)
    paths = sum(SCOPES.values(), ()) if scope == "all" else SCOPES[scope]
    for relative in paths:
        start = root / relative
        if start.is_symlink() or not start.exists():
            continue
        walks = [(start.parent, [], [start.name])] if start.is_file() else os.walk(start, followlinks=False)
        for directory, dirs, files in walks:
            dirs[:] = sorted(d for d in dirs if d not in IGNORED and not (Path(directory) / d).is_symlink())
            for name in sorted(files):
                path = Path(directory) / name
                if not path.is_symlink() and path.suffix.lower() in SUFFIXES and path.resolve().is_relative_to(root):
                    yield path


def find_text(root, text, scope="runtime", limit=50, ignore_case=False):
    if not text or not 1 <= limit <= 500:
        raise ValueError("Supply nonempty literal text and limit 1..500")
    root = Path(root).resolve(strict=True)
    needle = text.casefold() if ignore_case else text
    result = {"matches": [], "skipped_files": [], "truncated": False, "read_only": True}
    for path in sources(root, scope):
        relative = path.relative_to(root).as_posix()
        if path.stat().st_size > MAX_BYTES:
            result["skipped_files"].append({"path": relative, "reason": "file_size_budget"})
            continue
        try:
            lines = path.read_text(encoding="utf-8-sig").splitlines()
        except UnicodeError:
            result["skipped_files"].append({"path": relative, "reason": "not_utf8"})
            continue
        for number, line in enumerate(lines, 1):
            if needle not in (line.casefold() if ignore_case else line):
                continue
            if len(result["matches"]) == limit:
                result["truncated"] = True
                return result
            result["matches"].append({"path": relative, "line": number, "text": line})
    return result


def git_status(root):
    def git(*args):
        return subprocess.run(["git", "-C", str(root), *args], check=True, capture_output=True,
                              text=True, encoding="utf-8", errors="replace", timeout=30,
                              env=dict(os.environ, GIT_OPTIONAL_LOCKS="0")).stdout
    return {"branch": git("branch", "--show-current").strip(),
            "status": git("status", "--porcelain=v1", "--untracked-files=normal").splitlines(),
            "diff_stat": git("diff", "--stat", "--no-ext-diff"), "read_only": True}


def inventory_module():
    # Load trusted project code, never a module from the supplied evidence directory.
    spec = importlib.util.spec_from_file_location("helper_inventory", ROOT / "tools/fidelity/live_inventory.py")
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def live_catalog(directory, music_id=None, keyword=None):
    catalog = inventory_module().load_evidence(directory, "catalog")
    shows = catalog.get("shows")
    if not isinstance(shows, list):
        raise ValueError("Catalog has no shows array")
    selected = []
    for show in shows:
        title = " ".join(str(t.get("title", "")) for t in show.get("titles", []))
        if music_id is not None and show.get("music_id") != music_id:
            continue
        if keyword and keyword.casefold() not in (str(show.get("music_id", "")) + " " + title).casefold():
            continue
        selected.append(show)
    if music_id is not None and not selected:
        raise ValueError("Requested music ID is absent from this catalog selection")
    return {"source_id": catalog["source_id"], "catalog_show_count": len(shows), "shows": selected,
            "scope": "pinned_offline_catalog", "evidence_files_verified": True,
            "current_native_sources_rechecked": False, "runtime_verified": False,
            "reference_pixels_verified": False, "read_only": True}


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    sub = parser.add_subparsers(dest="command", required=True)
    sub.add_parser("status", help="Read Git status and diff statistics; no Git writes")
    find = sub.add_parser("find", help="Bounded literal source search")
    find.add_argument("text")
    find.add_argument("--scope", choices=(*SCOPES, "all"), default="runtime")
    find.add_argument("--limit", type=int, default=50)
    find.add_argument("--ignore-case", action="store_true")
    live = sub.add_parser("live", help="Inspect a hash-verified existing live catalog")
    live.add_argument("--catalog", required=True)
    live.add_argument("--music-id", type=int)
    live.add_argument("--keyword")
    args = parser.parse_args(argv)
    if not sys.flags.isolated or not sys.dont_write_bytecode:
        parser.error("Use python -I -B tools/code_helper.py ...")
    try:
        if args.command == "status":
            result = git_status(ROOT)
        elif args.command == "find":
            result = find_text(ROOT, args.text, args.scope, args.limit, args.ignore_case)
        else:
            if args.music_id is not None and args.music_id <= 0:
                raise ValueError("music-id must be positive")
            result = live_catalog(args.catalog, args.music_id, args.keyword)
        print(json.dumps(result, ensure_ascii=True, allow_nan=False, indent=2))
        return 0
    except (OSError, ValueError, KeyError, RuntimeError, subprocess.SubprocessError) as error:
        print(f"Code helper failed: {error}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
