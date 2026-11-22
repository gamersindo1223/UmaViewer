---
name: live-analyzer
description: Inspect UmaViewer live songs, authored settings, roster sources and worksheet coverage using local read-only fidelity tools. Use for catalog-wide investigations, not as a substitute for engine or pixel verification.
---

# UmaViewer live-analyzer

Related upstream: [zuoy865-stack/UmaViewer](https://github.com/zuoy865-stack/UmaViewer),
reviewed at `e2549ba4de9d88a696cb1bef82a85f1bb464ed0a`. That fork supplies a
`live-analyzer` skill and `live_reader.py`; it does not supply a separate
`code-helper` package. No reuse license was found. This skill is independently
written around this project's existing tools; upstream code is **not vendored**.

## Existing pinned evidence

```bash
python -I -B tools/code_helper.py live --catalog "D:/captures/current-catalog"
python -I -B tools/code_helper.py live --catalog "D:/captures/current-catalog" --keyword "song title"
python -I -B tools/code_helper.py find "LiveResourceResolver" --scope runtime
```

`--music-id` accepts a positive ID discovered in that catalog. Keep all worksheet
variants, disabled/shadowed entries and unresolved dependencies in the report.
The catalog is a snapshot, not a fresh game-state observation.

## Fresh offline evidence

Use `python -I -B tools/fidelity/live_inventory.py --help` and its `catalog`,
`probe` and `report` subcommand help. Supply the configured local installation,
matching `dump.cs`, string literals and new external output directories.
`python -I -B tools/fidelity/live_roster_evidence.py --config Config.json` reads
raw recommendation, fixed-member and story rows with preservation receipts.
These commands do not authorize Config, native database or bundle writes.

- Follow `AGENTS.md`: read authored values and exact asset-index identities. Do
  not infer a background ID from a convenient CSV column, count `_vol`/`_pan`
  fields as singers, or treat GameObject names as decoded camera timelines.
- Run Python with `-I -B` from trusted project code, never an extracted directory.
  No downloads or automatic package installation. UnityPy and the existing
  sqlite3mc DLL are needed only by applicable native inventory operations, not
  the pinned-catalog helper. Do not replace the DLL with a fork copy.
- Maintain at least 2 GiB available physical memory and commit headroom. Process
  native bundles in bounded batches and report skipped work honestly.
- Use `tools/fidelity/README.md` for guarded Unity tests. Freeze source writes,
  assert audio and Director seek readbacks and capture in a separate frame.
  Source/schema, runtime behavior, full playback and matched pixels are distinct
  claims. This inspection skill cannot certify 1:1 visual parity.
