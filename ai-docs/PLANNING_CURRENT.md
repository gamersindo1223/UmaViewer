# CURRENT PLANNING — Song-1083 1:1 fidelity pass (backgrounds, washes, grade, washlights)

Goal: render song-1083 / live10129 **1:1 with the official** (`D:/ppap/frames`), reproducing **how the game
implements each thing in the decoded dump** (not eyeballed), diagnosed **frame-by-frame** (`CameraTimeline1` vs
`frame_N`, offset `N≈_currentFrame+24`). Decode trees: `…\Il2cppDumperUmamusume\WindowsApp\decoded_windows\` +
`…\Android\decoded\` (incl. `…\MaybeUseful\extracted_1083\son1083_camera.full.json`). **Do NOT git commit.**

> **RULE — see `AGENTS.md`.** Nothing gets hardcoded if it can be read from the game's own files. The game's
> bundles / `master.mdb` / `.cutt` timelines / compiled shaders are the SOURCE OF TRUTH; a literal that
> reproduces an authored value is a bug, and an "unreadable, so I'll approximate" note must be re-checked
> (two such notes turned out to be wrong and had shipped invented arithmetic — see CLAUDE.md §Bloom composite).

## 2026-12-29 - Missing-files download confirmation popup (PLANNED)

Goal: when a JP user on a partial installation opens a Live show, Gacha replay, or character preview
that requires missing local bundles/audio, ask for explicit confirmation with a modal popup instead
of either failing silently/with a toast (when `DownloadMissingResources == false`) or silently starting
a large download batch without showing file count and total size.

### Planned behavior
- **UI component:** Reuse existing `Popup.Create(text, width, height, acceptText, onAccept, rejectText, onReject)`
  (`Assets/Scripts/UI/Popup.cs`, prefab `Resources/Prefabs/FullScreenPopup`), keeping one active popup
  (single-flight guard so repeated clicks cannot stack popups).
- **Prompt content:** Show missing file count, total estimated size (`UmaDatabaseEntry.Size` sum formatted in
  MiB), first 2–3 representative asset names (e.g. `live/musicscores/m1176/m1176_cyalume`), and target
  storage location (viewer `AssetCache`, never modifying the game's `dat/` folder).
- **Actions:**
  - **Download** — runs the existing download batch (`LiveSoundCache.Fetch` / `UmaViewerDownload.DownloadAssets` /
    `UmaAssetManager.PreLoadAndRun`) and resumes the pending Play/Preview request with the original roster/clock.
  - **Cancel** — aborts without writing any files or starting network requests; keeps current UI state intact.
  - **Region / guard rails:** Never show a download prompt when `Config.LocalRehearsal` is true (Editor guards),
    when `Config.Instance.Region != Region.Jp` (endpoints are JP-only), or during unattended headless/auto-load
    harness runs (`DebugAutoLoadMusicId` / `umaviewer_liveid.txt`).
- **Entry points to wire:**
  1. **Live playback (`UmaViewerUI.StartNativeLive` + `LiveBundlePreflight` + `LiveSoundCache` + `UmaAssetManager.PreLoadAndRun`):**
     Collect missing bundle/audio entries in a dry-run pass (without mutating `Config.Instance.DownloadMissingResources`),
     then prompt once before `soundCache.Fetch(true)` / `PreLoadAndRun` downloads missing entries (including
     multi-stage discoveries such as `cutt` -> crowd scores -> crowd textures/movies/props/audio).
  2. **Gacha replay (`GachaReplayPanel` + `GachaReplaySession.LoadCore`):**
     Replace/complement implicit download in `GachaReplayPanel` and `GachaReplaySession` (`CollectMissingGachaAssets`,
     cut-in actor/motion/highlight closures) with a single confirmation popup before fetching.
  3. **Character / Mini / Prop preview (`UmaViewerUI` -> `UmaViewerBuilder.PreviewAssets`):**
     When `PreviewAssets` finds missing bundles on JP, prompt before downloading into `AssetCache`.
- **Verification plan:** EditMode tests verifying (a) zero network calls on Cancel, (b) `Config.LocalRehearsal`
  and non-JP regions never prompt or download, (c) single-flight popup guard, and (d) Accept runs download
  into `AssetCache` without touching installed `dat/`.

## 2026-12-14 - Full Live checkpoint (feature checkout only)

The October list below is historical, not a current code inventory. `Lighting/WashLightController.cs`
now computes projections and `StageController.UpdateCyalumeControl` forwards the worksheet to the
native crowd. Neither proves correct beam motion or crowd timing. Compare moving shots before closing
those items. The current 60 Hz reference measurement uses +28 frames, not the older approximate +24.

- Confirmed in native Play: 1083, stage enabled, 18 roles, four vocal tracks, three replacement rigs.
  The Models tab exercised a slot edit, All native and Reset models. Slots 4-18 remain native.
- The first run accumulated up to 3.80 s of clock error during capture. Normal-speed playback now
  reads the backing track sample position. Recording and scrub branches keep their own timing.
  The repeat captured 1,652 frames of the actual Game view and the stereo listener mix over
  146 seconds. Median end-of-frame clock difference was 43 ms in every 30-second window;
  95th percentile 64 ms, peak 427 ms. Capture pacing is not real-time 30 fps.
- Still open: camera-by-camera visual comparison, masks/face lighting and expressions, secondary
  motion, prop contact, intro grading, fog, beams and crowd continuity. No original-checkout rollout
  before the acceptance checks pass. See `docs/OFFLINE_LIVE_MODELS.md` for the rehearsal workflow.

## 🔴 NEW USER-REPORTED (2026-10-06) — all PENDING, none verified in PLAY
0. **Washlight BEAMS don't move** (`stand_washlight_a_l_001`, t=25.944 / ref ~1585). Measured: the
   `stand_washlight_*` fixtures are static (identical at t=22/25.9/30) while `swing_washlight_*` DO animate
   (X euler 44→20.2→7.5). **Root cause: the port has NO `WashLightController`** — the decoded
   `AlterLateUpdate(cameraPos, frustumPlanes)` → `UpdateFloorProjection` + `UpdateCameraProjection`
   (RVAs `0x4A1DD10` / `0x4A1D4B0`, all `[decompiled]`) is unimplemented, so no projected beam is ever
   computed; only the static prefab cone is shown. `WashLightList` is empty for 1083, so the fixtures come
   from the stage prefab + controller, not the timeline channel. Port it, then tick it from
   `Director.LateUpdate`.
1. **Crowd lightsticks STILL teleport up/down.** A time-driven fix landed (frame now from
   `Director._liveCurrentTime`, not accumulated `Time.deltaTime`) but was only ever exercised with
   `Time.timeScale = 0` (frozen). The symptom is a *playback* one — **must be re-checked with the timeline
   running**. Still missing: authored `CyalumeControlKeys` (`StartTime`/`PlaySpeed`/`PlayBpm`), so the rate is
   currently uniform over the song.
2. **Horseshoe + star props are UNTEXTURED** (flat cyan horseshoe, flat pink star). Check the prop prefab from
   `objectList` at that frame, read its authored material from the stage bundle, and confirm which texture
   property it expects. No invented textures.
3. **Horseshoe in the BACKGROUND also missing texture** — confirm whether same prop/material as (2) or a
   separate background copy.
4. **Stage light appears applied to the CHARACTER during an emote** (should be environment-only). Suspect an
   emote/effect light being pushed as a global/ambient term the character toon also consumes. Verify against the
   decoded consumer (candidate channels: `FacialEffect` / `AdditionalLight` / a stage-ambient write that should
   be renderer-scoped) BEFORE changing anything.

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
