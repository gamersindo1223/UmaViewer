---
name: code-helper
description: Read-only UmaViewer source lookup, Git status and pinned live-catalog inspection. Use to locate implementation owners or inspect existing evidence without starting Unity.
---

# UmaViewer code-helper

This is locally authored project tooling, not a package from the related fork.
Read `AGENTS.md` first. Preserve dirty work and the approved scope; never stage,
commit or push without an explicit request.

From the repository root:

```bash
python -I -B tools/code_helper.py status
python -I -B tools/code_helper.py find "ApplyFormation" --scope runtime
python -I -B tools/code_helper.py find "PreScreenMakeup" --scope all --limit 50
python -I -B tools/code_helper.py live --catalog "D:/captures/current-catalog"
```

- Search is literal, bounded and read-only. Results include path/line coordinates,
  truncation and skipped-file reasons. Configuration secrets, session databases,
  build caches and external links are outside its source-search scope.
- `live` verifies the existing inventory manifest and evidence file hashes; it does
  not refresh native sources, execute Unity, or establish playback/pixel parity.
  Select IDs from the catalog and retain blocked and disabled variants.
- The helper has no engine operations, dependency installer or network calls.
  Python standard library suffices for these commands.
- Read complete affected files before edits. For engine verification, retain
  source freeze, clean-scene isolation, original Config read-lock and the 2 GiB
  physical/commit floors in `ai-docs/LIVE_INTEGRATION_VERIFICATION.md`.
