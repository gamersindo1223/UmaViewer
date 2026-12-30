# AGENTS.md — UmaViewer working rules

Project-specific rules for anyone (human or agent) changing this repository. Read this before editing
rendering, live-stage, or database code.

---

## 1. The game's own files are the SOURCE OF TRUTH. Never hardcode what you can read.

This project re-implements a shipped game. Every value that the game itself authors — colours, timings,
scales, paths, counts, offsets, channel ordinals, material properties — is available on disk. Read it.

**Do not invent a value and do not approximate one "for now" if the real one is readable.** A literal that
reproduces an authored value is a latent bug: it silently diverges the moment the data changes, and it hides
the fact that the real value was never understood.

### Where the truth lives

| What | Where |
|---|---|
| Types, field offsets, method RVAs (55,516 types) | `D:\il2cppdumper\_dump_oct\artifacts\dump.cs` |
| Authentic string literals (all resource path formats) | `D:\il2cppdumper\_dump_oct\stringliterals.json` |
| Live-stage protocol, channel enum, `music_id`→stage map | `D:\il2cppdumper\LIVE_STAGE_PROTOCOL.md` |
| Per-song authored timelines (`.cutt` worksheets) | the game's bundles, loaded in-engine |
| Master data (formations, dresses, songs) | `master.mdb` (plaintext SQLite, via `UmaDatabaseController`) |
| Compiled shaders (DXBC) | `D:\il2cppdumper\_dump_oct\shaders\{dxbc,asm,disasm}\` |
| Decompiled game code (Hex-Rays) | `D:\il2cppdumper\WindowsApp\decoded_windows\` + `_tools\get_body.py <RVA>` |
| Asset paths actually present | `UmaViewerMain.AbList` / `AbChara` in-engine |

### The rules that follow from this

- **Read, don't guess.** If a value is authored, load it. If a path is needed, resolve it from the asset
  index (`AbList`) rather than assuming a folder.
- **"Unreadable" is a claim to re-check, not a licence to invent.** The shader note *"the game's bright-pass
  HLSL is compiled/unreadable"* was WRONG — the DXBC was on disk, and the shipped shader contained invented
  arithmetic (a `/max(br,1e-4)` normalisation the game does not have, and a removed `scene²` term). Both were
  found only by actually disassembling the binary. Before writing "compiled/unreadable" or "approximation",
  look for the DXBC/bundle; it is usually there.
- **Mark genuine reconstructions explicitly.** Where a value truly cannot be decoded, name it, say why, and
  keep it live-tunable (a `public static` knob) rather than buried in a literal — and list it in
  `ai-docs/not_working.md` §"Hardcoded / eyeballed values to revisit".
- **Do not hardcode content that is data.** No baked-in character rosters, colour palettes, per-song rates,
  or "magic" frame indices when the authored table/keys are loadable.
- **Provenance in comments.** When you do decode a value, cite where it came from (RVA, JSON key, DXBC
  program, master.mdb table) so the next reader can re-verify instead of re-guessing.

---

## 2. Verify in the engine; a compile is not a verification

- A change is not done when it compiles. It is done when it is **measured** against the reference.
- Use the frame-by-frame harness (`_dump_oct/perframe/`: capture + `perframe_cmp.py`) and report numbers,
  not impressions.
- Beware protocol traps that invalidate measurements — each of these produced a wrong conclusion at least
  once:
  - **Setting `Director._liveCurrentTime` alone does NOT seek.** `Director.Update`, while `_syncTime == false`,
    re-derives the time from the AUDIO clock:
    `else if (liveMusic.sourceList[0].time > 0.01) { _liveCurrentTime = liveMusic.sourceList[0].time; ... }`.
    A bare assignment is overwritten the next frame, so a capture silently records wherever the music
    happens to be. Symptom: the readback is the SAME for every requested time and every capture is
    byte-identical — yet the numbers still look plausible, which is what makes it dangerous. **Always move
    the audio clock too and assert the readback**:
    `Time.timeScale=0; UmaViewerAudio.Stop(d.liveMusic); UmaViewerAudio.SetTime(d.liveMusic, t);`
    `d._liveCurrentTime=t; d._syncTime=true;` — then verify `d._liveCurrentTime` actually equals `t`
    (helper: `_dump_oct/perframe` harness `seek.py`). Any per-frame measurement taken without this
    readback assertion should be discarded.
  - `Director._liveCurrentTime` applies on the **next** editor frame; render in a separate call from the seek
    or you capture the previous time (this produced runs of identical frames).
  - The live **self-terminates after ~90 s of wall-clock** regardless of `Time.timeScale`; capture in chunks
    and reload when it goes away (this produced black "results").
  - `Camera.Render()` into a RenderTexture **excludes `ScreenSpaceOverlay` canvases** (fade, lyrics, HUD), so
    a naive capture makes fade frames look like large brightness errors. Use
    `Gallop.Live.LiveCaptureUtility` with explicit layer options.
  - A **frozen** capture (`Time.timeScale = 0`) cannot validate a *playback* symptom (e.g. animation jitter).
- Control your measurements: for A/B, alternate the variants across reloads so drift cancels, and repeat an
  identical configuration to establish noise. Runtime `SetValue` on statics was observed to give
  inconsistent results — prefer swapping the file and reloading.

---

## 3. Working agreements

### Custom Models acceptance criteria

Apply these to every non-Uma character, existing or new, across all supported games.

- Keep game-specific code and shaders in separate folders or files per game. Keep shared code
  independent of character names; isolate any necessary model-specific fixes.
- Every character needs its own correct icon. Use a local source portrait or automatically render
  and cache one from that character. Initials are temporary, not a passing result.
- Check shaders in the viewer and beside native performers under changing Live lights. Preserve
  authored materials while matching the stage's lighting, shadows and transparency.
- Verify lip sync against the native performer's displayed mouth poses during singing and rest.
  Keep native vocals unchanged and CGSS face sync on by default with an Off toggle.
- Check that companions follow their authored motion and attachments instead of freezing in place.
- Verify hair, clothing, tails and accessories during motion and settling. Preserve working physics.

Track [open model issues](ai-docs/not_working.md#custom-models-open-checks) separately from verified fixes.

### General

- **Keep reusable scripts out of temporary folders.** Put project helpers and test runners in
  version-controlled `tools/` (Live checks in `tools/fidelity/`), Unity editor scripts in
  `Assets/Editor/`, and fixtures in the corresponding test tree. Never rely on `%TEMP%`,
  `AppData/Local/Temp`, or a previous run directory for scripts, templates or required inputs.
  Document commands relative to the checkout. Keep private configuration, assets and generated
  evidence outside Git in a persistent workspace, with an explicit path and a fresh run directory.
  A tool may use disposable scratch space internally, but a clean checkout must retain the workflow.

- **Do not git commit** unless explicitly asked. Leave the tree dirty; the owner commits.
- Prefer the smallest change that is faithful. If a fix needs a decoded value, get the value first.
- Update `ai-docs/CLAUDE.md` (what was fixed + provenance) and `ai-docs/not_working.md` (what is still broken) with the same
  change. If you could not verify something, say so there rather than implying it works.
- When a user reports a visual bug, reproduce it before fixing it, and identify which channel/code path owns
  it. Do not patch the symptom (e.g. do not "boost intensity" to cover a missing layer).
