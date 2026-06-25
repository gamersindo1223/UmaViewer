# CURRENT PLANNING — Song-1083 1:1 fidelity pass (backgrounds, washes, grade, washlights)

Goal: render song-1083 / live10129 **1:1 with the official** (`D:/ppap/frames`), reproducing **how the game
implements each thing in the decoded dump** (not eyeballed), diagnosed **frame-by-frame** (`CameraTimeline1` vs
`frame_N`, offset `N≈_currentFrame+24`). Decode trees: `…\Il2cppDumperUmamusume\WindowsApp\decoded_windows\` +
`…\Android\decoded\` (incl. `…\MaybeUseful\extracted_1083\son1083_camera.full.json`). **Do NOT git commit.**

## ✅ DONE + VERIFIED
- **Loader fix (was the blocker).** The live scene wouldn't load: `Time.timeScale=0` (left from a capture freeze)
  froze the scene-transition animation (`UmaSceneController.LoadLiveSceneAsync` `WaitUntil(!animation.isPlaying)`)
  → scene never loaded. FIX: `Time.timeScale=1`. Also added a single-flight guard to `UmaViewerUI.DebugAutoLoadLive`
  (skip if an `AutoLiveSelect_*` roster already exists) so accidental double-triggers can't stack rosters + wedge
  `UmaAssetManager.PreLoadAndRun` (whose `if (LoadCoroutine != null) return;` then no-ops every retry). **LESSON:
  always restore `timeScale=1` after a freeze-capture; never hand-call `DebugAutoLoadLive`.**
- **Symptom #1 — emoji/dizzy WASH to white + "too bright".** TWO root causes, both fixed:
  1. My additive bloom washed midtones → reverted to the **decoded BOUNDED composite** `max(scene, screen(min(scene,
     1)², saturate(glow)))` (`LiveBloom.shader`). Gag 0.911/hi0.79 → 0.704/hi0.27; festival non-regressed.
  2. The stage never darkened in dark sections → ported the **BgBL ambient group** (was SKIPPED at
     `LiveTimelineControl.cs:2884`). New `LTC.OnUpdateBgColorAmbient` → `StageController.SetStageAmbientColor` drives
     `_AmbientColor` on 71 stage renderers + `StageAmbientScale` (=`saturate(BgBL_lum/0.7)`) which dims the blink LEDs
     in `BlinkLightController`. Mirrors decoded `StageController.UpdateBgColor1` (RVA 0x49C4860).
  - **VERIFIED on clean load:** gag now char-isolated on DARK bg, **mean 0.345** (was 0.911; official ~0.28); festival
    floor warm-tinted + LEDs full (no regression). Files: `LiveBloom.shader`, `LiveTimelineControl.cs`,
    `StageController.cs`, `BlinkLightController.cs`, `UmaViewerUI.cs`. All uncommitted.

## ⏳ REMAINING (decode-first, frame-by-frame; use the no-churn capture protocol)
- **#1 residual / floor "ring":** our gag (mean 0.345) is still slightly brighter than the official's very-dark gag
  (50% shadow vs our 14%). The persistent **yellow floor-pool** ("ring" — a decal/cookie or the reflective floor
  reflecting the LEDs; NO spot light at stage centre) — verify it darkens at the gag via `StageAmbientScale`; if it's
  a stray always-on element, drive it from BgBL too. Optionally tune the `StageAmbientScale 0.7` knee darker.
- **#2 — background too DARK/flat** vs the game's lighter **purple atmospheric sky + mountains**. Read
  `globalFogDataLists` at the taiko beat; our `Director.ApplyGlobalFog` `FogDepthDim 0.18` crushes the far band where
  the game LIFTS it. Reproduce the authentic fog colour/curve; check the sky dome (`pfb_env_live_cmn_sky005`) band +
  missing mountains. Files: `Director.ApplyGlobalFog`, `GlobalFog.shader`/feature.
- **#3 — intro "Tracen Ondo"**: ours cooler + blue sky showing + no bottom-darkening; game warm + bottom-vignetted.
  Read intro `postFilm*`/`colorCorrection`/`titleKeys`; reproduce the warm tint + bottom vignette; confirm
  `CombinePostFilm` isn't dropping the intro layer; darken/warm the intro backdrop. File: `Director.cs`.
- **#4 — washlights**: `swing_/arm_/stand_washlight_*` body is green-tinted (`_AddColor` 0.45,1.30,0.23) but the game
  shows a green **wash beam/floor projection** we don't emit. Decode the washlight material/beam (`MATERIALS.md`/
  `SHADERS.md`, `BULB_GLOW_FIX.md`); reproduce. Files: `BlinkLightController.cs`, `StageController.cs`.

## No-churn capture protocol (so the loader stays alive)
Once the live is up: **never** hand-call `DebugAutoLoadLive`; **avoid** stop/play. To inspect: `Time.timeScale=0` →
`cam.Render()` `CameraTimeline1` into an **ARGBHalf** RT @1080p → **`Time.timeScale=1`** (always restore!). Reload
(stop→play once) only when a C# domain reload is unavoidable; batch C# edits first. Set `Application.runInBackground
=true`.

## Verification gates
Per-symptom A/B vs `D:/ppap/frames` (offset +24, confirm composition): gag dark/char-lit ✅, background atmospheric,
intro warm+vignetted, washlight green wash visible — **festival wides must not regress** (pops + un-washed chars).
Each value cited from decoded data (RVA / json key / dxasm). Update `CLAUDE.md` with provenance. Console clean.
