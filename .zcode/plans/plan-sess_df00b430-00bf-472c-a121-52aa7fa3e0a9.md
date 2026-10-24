## Commit the session's leftover working state into a new `broken` branch

### What I found
- `sess_540ef72a-...zcode-session` is **not a file on disk**. That session is stored in ZCode's SQLite DB (`C:\Users\Lenovo\.zcode\cli\db\db.sqlite`, 875 messages). I recovered its handoff, its `.zcode/plans/plan-sess_540ef72a-...md`, and its final todo list instead.
- The session's **code work is already committed and pushed**: `master` == `origin/master` == `5dd1391`, clean.
- The session died in a provider-error cascade (HTTP 400, >26 MB payload) on 2026-10-13. Two todos were left pending and are **already documented** in the tracked `not_working.md`: (a) which `DofDiffusionBloomOverlayParam` field feeds FastBloom `cb0[140].w` (trace `PrepareDofParam`, RVA `0x510D4D0`), (b) re-verify visuals at a clean camera frame.
- Uncommitted residue: **2 modified tracked + 107 untracked** files. No `broken` branch exists locally or remotely.
  - `Assets/Scenes/Version2.unity` is a **phantom modification** — byte-identical content, stale CRLF stat cache (`size` 2558262 vs actual 2473506, delta = line count). It will produce no diff.
  - `Packages/packages-lock.json` is the only **real** tracked change: `com.coplaydev.unity-mcp` resolved revision `df5313d8…` → `ed4e205d…`.

### Steps
1. **Create the branch** — `git switch -c broken` from `master` (`5dd1391`). No push, at any point.
2. **Add `.zcode/tmp/` to `.gitignore`** (one line, after the ZCode default block) so the ~2.9 MB of scratch crops, `mcp.py`, `state.cs` and `__pycache__/*.pyc` stay out of history permanently rather than lingering untracked. This is the only edit to an existing file.
3. **Stage** (explicit paths, no `git add -A`):
   - `Packages/packages-lock.json` — MCP package hash bump
   - `Assets/Editor/McpAutoStart.cs` + `.meta` — keeps the MCP bridge alive across editor reloads
   - `AGENTS.md` — project working rules
   - `.zcodeignore` — ZCode exclusion rules
   - `plugins/unity-mcp/` — 5 `unity-mcp-orchestrator` skill docs
   - `.zcode/plans/` — 3 plan files (incl. this session's)
   - `Assets/Screenshots/` — 42 PNG + `.meta` pairs (~47 MB, the session's A/B measurement evidence)
   - `Assets/Scenes/Version2.unity` — staged only to refresh the stat cache; no content change lands
   - `.gitignore` — the new ignore line
4. **Commit** with a message that states this is a working-state snapshot, lists the substantive additions, and names the two still-open decode threads so the branch is self-describing:
   ```
   snapshot: live-stage lighting/bloom decode working state

   Preserve the uncommitted residue from session 540ef72a (live-stage
   lighting/bloom/blur decode) on a dedicated branch. No rendering code
   changes: master already carries the decoded UVScroll/Blink/FastBloom work.

   - packages-lock.json: com.coplaydev.unity-mcp resolved revision bump
   - Assets/Editor/McpAutoStart.cs: keep the MCP-for-Unity HTTP bridge on
     across editor reloads (it otherwise silently stops after a restart)
   - AGENTS.md: project working rules (game files are the source of truth,
     verify in-engine, provenance in comments)
   - .zcodeignore, plugins/unity-mcp/, .zcode/plans/: tooling + session plans
   - Assets/Screenshots/: 42 A/B capture pairs + metas (measurement evidence)
   - .gitignore: exclude .zcode/tmp scratch

   Open threads, documented in not_working.md:
   - FastBloom cb0[140].w source field (trace PrepareDofParam, RVA 0x510D4D0)
   - visual re-verify at a clean camera frame (t=10.73 seek landed in curtains)
   - PostDiffusionBloom_Rich prefilter -> program index mapping
   ```
5. **Verify and stop:**
   - `git log --stat -1` shows the expected file set, and `Version2.unity` is absent from the diff
   - `git status` is clean (only `.zcode/tmp/` ignored)
   - `git rev-parse origin/master` still `5dd1391` — i.e. **nothing was pushed**
   - Report the branch name, commit SHA, file count and total bytes added.

### Explicitly not doing
- No `git push` (per your instruction), no force operations, no branch deletion.
- No changes to `.cs`/`.shader`/`CLAUDE.md`/`not_working.md` — the open decode threads stay as the session left them.
- No attempt to resume the `cb0[140].w` IDA trace; that is separate work.
