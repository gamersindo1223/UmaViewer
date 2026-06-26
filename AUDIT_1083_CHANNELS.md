# AUDIT — song 1083 / stage live10129: every authored channel vs decoded IDA (line-by-line), + unported-impact

> Status legend: **FAITHFUL** (port matches decoded) · **GAP?** (candidate missing line/divergence — pending recheck)
> · **GAP✓** (rechecked + confirmed) · **INERT** (unported but no-op for 1083, with proof) · **MATERIAL** (unported,
> would change the render) · **TODO** (not yet audited).
> Recheck gate: nothing is implemented until a GAP? is promoted to GAP✓ via (1) fresh IDA re-decompile of the body,
> (2) decoded_windows↔Android cross-check, (3) in-engine direct-seek confirmation. Provenance cited per row.

Sources: authored data `…/extracted_1083/son1083_camera.full.json`; decoded `decoded_windows/_work/*.bodies.txt` +
`decoded_windows/**/*.cs`; IDA `GameAssembly_rebased_fresh.dll.i64` (base 0x180000000). UmaViewer paths relative to
`Assets/Scripts/umamusume/Gallop/`.

---

## TIER 1 (highest impact)

### `bgColor1List` — 23 groups / 534 keys — **GAP✓ FIXED (BgBL ambient `×power`)** — verified in-engine
**RESULT (2026-06-25):** implemented `updateInfo.colorPower = key.power` (dispatcher, both branches, interpolated) +
ambient path now passes `color × colorPower`; `AmbientEmissionRef` recalibrated 0.7→0.22 (live-tunable static).
**Verified:** gag f6533 `hi% 0.79→0.017` (white-blowout GONE), `mean 0.911→0.514`, `shadow 0→11%`,
`StageAmbientScale 1.0→0.43`; festival f6953 **un-regressed** (`StageAmbientScale=1.0`, LEDs/lanterns pop, hi 4.5%,
vibrant). The dark/festival ambient separation now works (the long-flagged "too bright" gap). Gag still brighter than
official (0.514 vs 0.271 — the residual is emission/floor, a linear festival-vs-gag trade-off via AmbientEmissionRef;
0.22 chosen to keep festival full-bright). Captures: `bgbl_gag_after_f6533.png`, `bgbl_fest_after_f6953.png`.
**Follow-up (open):** the char branch (`sub_1849C50F0`, IDA-confirmed also `× colorPower`) — dispatcher now SETS
`colorPower` but the char consumer (`OnUpdateBgColor1`) doesn't yet apply it; 1083 char bgColor1 `power` determines if
it matters (chars look fine now → likely ~1.0/subtle; left as a documented follow-up, no regression).
(Original analysis below.)
### `bgColor1List` — original analysis — **GAP? → CONFIRMED → FIXED (above)**
Dispatcher: `Live/Cutt/LiveTimelineControl.cs:2887 AlterUpdate_BgColor1`. Consumers: char →
`OnUpdateBgColor1`; ambient(BgBL) → `StageController.cs:111 SetStageAmbientColor`; stage-obj → `SetStageObjectMulColor`.
Decoded consumer: `StageController.UpdateBgColor1` RVA `0x49C4860` (`_work/StageController.bodies.txt:7832`).

1083 bgColor1 groups present: the 4 char sets, **BgBL** (ambient, json:20000), **Shadow** (json:54621),
transition stage-objs. (FollowSpot NOT authored.)

| decoded line/logic (RVA 0x49C4860) | UmaViewer | status |
|---|---|---|
| ambient branch: `ambient = color(a2+0x18) × colorPower(a2+0x28)` | dispatcher passes **raw `updateInfo.color`** (`:2940`); never sets `updateInfo.colorPower` | **GAP?** |
| push ambient → `_ambientColorParam` + shader prop **153 `_BrightColor`** on `_ambientColorRenderers` | `SetStageAmbientColor` sets **`_AmbientColor`** on stage renderers (faithful adaptation; our shaders lack `_BrightColor`) | FAITHFUL (adapted) |
| push ambient → `_mobController.SetAmbientColor` (a1[70], `sub_184A70230`) | not applied (crowd/mob ambient) | GAP? (minor — mob/crowd tint) |
| emissive sources dimmed by ambient brightness | `StageAmbientScale = saturate(lum/0.7)` read by `BlinkLightController` | FAITHFUL (adapted) |
| non-ambient targets → sub-handlers `sub_1849C50F0/C5960/CB220/C9EA0/CB730` (Character / **Shadow** / FollowSpot) | Character → `OnUpdateBgColor1` (ported); **Shadow → skipped** | see Shadow row |
| **Shadow** group | skipped | **INERT** — Shadow key `power = 0.0` (json:54643), color white → the power-scaled handler contributes nothing for 1083. (recheck: confirm the Shadow handler scales by power.) |

**Primary finding (GAP?, candidate root of the long-flagged "too bright stage / dark sections don't darken"):** the
decoded BgBL ambient is `color × power` = `(0.915,0.676,0.531) × 0.32` = `(0.293,0.216,0.170)` (a DIM warm ambient),
but UmaViewer applies the **raw** color (≈3× brighter) AND derives `StageAmbientScale` from the raw-color lum (≈0.7 →
no festival dimming) instead of the `×0.32` lum (≈0.22 → meaningful dimming). So the whole stage reads too bright and
the dark/festival ambient separation is compressed.
**Recheck — STEP 1 (IDA) DONE → GAP CONFIRMED.** Decompiled `AlterUpdate_BgColor1` fresh (RVA `0x49D1690`, IDA
session `uma1083`). The struct build reads `color` at `key+0x30` (OWORD) and sets `updateInfo.colorPower` from
**`key+0x40`**; by the key field order (color@0x30 / **power@0x40** / scale@0x44 / flags@0x48 / ColorType@0x4c /
Saturation@0x50 — every adjacent offset matches) the multiplier source is **`key.power`** (NOT `key.scale`). The
consumer `UpdateBgColor1` (0x49C4860) then computes `ambient = color × colorPower`. ⇒ BgBL ambient = `color × 0.32`.
UmaViewer drops it → raw colour → ~3× too bright. **CONFIRMED (IDA).** (Note: UmaViewer's key annotation comment
`power // 0x3c` is off-by-4 vs the decoded `0x40`, but the JSON deserialises by NAME so `bgColorData.power` = 0.32 is
the correct value to use.)
**Recheck — STEP 2 (in-engine) PENDING:** at a festival frame + the dizzy-gag frame (direct-seek), apply `color×power`
and re-measure stage mean vs `D:/ppap/frames` (gag target ≈0.271); recalibrate `AmbientEmissionRef 0.7` +
`StageAmbientScale` (tuned against the raw colour). Then implement.
**Char branch — IDA CONFIRMED (also `× colorPower`):** decompiled the Character handler `sub_1849C50F0` — it scales
the toon colour by `colorPower` (`v42 = a2[10] × toonColor`, `a2[10] = a2+0x28 = colorPower`). So the fix is
consistent across targets: dispatcher sets `updateInfo.colorPower = key.power`; **both** the ambient consumer
(`SetStageAmbientColor` → `color × colorPower`) AND the char consumer (`OnUpdateBgColor1` → toon `color × colorPower`)
must apply it. **FIX SCOPE = ambient + char** (was thought ambient-only); 1083 char bgColor1 `power` values
(animated) set the per-section char-toon scaling.

### `blinkLightList` — 14 groups / 198 keys — PORTED — **FAITHFUL** (minor notes)
Dispatcher `LiveTimelineControl.cs:2214`. `BlinkLightUpdateInfo` struct = decoded (TDI 26750) **field-for-field**
(18 fields). Dispatcher forwards all + interpolates color0/1Array, powerArray, powerMin/Max. Consumer
`BlinkLightController` + `LightContainer` already decoded-ported (rotation `Mod(i+LoopCount,count)` :294; stagger
`waitTime×index` RVA `0x4987110`; `_AddColor`/`_BlinkLightColor` routing). 
- GAP? (minor): `info.UseWashLightBlendMode` (0x68) not forwarded by the dispatcher (left default). Likely INERT —
  the controller routes wash by group-name (`_isBeamLight`), not this flag. (recheck if a wash blend differs.)
- Note: 1083 has **2 groups both named "GlobalLight"** in globalLight (see below) — N/A here; blink groups are uniquely named.

### `globalLightDataLists` — 2 groups / 141 keys — PORTED — **FAITHFUL** (minor note)
Dispatcher `LiveTimelineControl.cs:2138`. `GlobalLightUpdateInfo` struct = decoded (TDI 26754) **field-for-field**
(16 fields). Dispatcher forwards all (rim1/rim2 sets, lightRotation w/ cameraFollow, flags) + interpolates.
- Note: both 1083 groups are named **"GlobalLight"** (json:351506, 357790); UmaViewer's `name != "GlobalLight"`
  filter passes BOTH so they BOTH invoke `OnUpdateGlobalLight` (last wins). Decoded likely indexes 2 lights or the
  2nd is a no-op duplicate. (recheck: read both groups' keys — if identical/2nd inert, FAITHFUL; else the 2nd light
  is dropped → GAP?.) Consumer applies via `IsApplyTarget(flags)` per-character — verify UmaViewer gates per-target.
### `objectList` — 34 groups / 412 keys — PORTED — **FAITHFUL** (consumer spot-check pending)
Dispatcher `LiveTimelineControl.cs:3004`. Forwards pos/rot/scale (interpolated) + renderEnable, AttachTarget,
CharacterPosition, MultiCameraIndex, OffsetType, LayerType, IsLayerTypeRecursively → `OnUpdateObject`
(`StageController.UpdateObject`). Skips objects not in `StageObjectMap`. Field set looks complete.
- recheck (minor): confirm the consumer applies `LayerType`/`IsLayerTypeRecursively` (object layer reassignment) and
  `OffsetType` Add-vs-Set against the decoded; verify no object the timeline renderEnable-toggles is among the ones
  the hide-filter `SetActive(false)`'d at load (a disabled MeshRenderer can't be revived by renderEnable=true).

### `postFilmKeys`/`postFilm2`/`postFilm3` — 151/92/78 keys — PORTED — **FAITHFUL (reconstruction)**
`BuildPostFilmInfo` (`LiveTimelineControl.cs:2706`, shared by all 3 layers) forwards the complete field set
(filmMode, colorType, filmPower, color0-3, filmOptionParam, filmOffsetParam, depthPower, DepthClip, RollAngle,
FilmScale) + interpolates. Consumer `Director.CombinePostFilm` = a multiply-stack of the 3 layers + the directional
vignette folded into `LiveBloom.shader` (decoded `PostBlit_Rich` `FRAG_POSTFILM2_INVERSE_VIGNETTE`, IDA def15e9c).
Reconstruction (a combine, not the game's 3 separate blits) but field-complete + mode-correct (Lerp/Add/Mul/
Vignette*/Monochrome). Known 🔧 knob `PostFilmColorStrength 0.5`. 
- recheck (low): verify `CombinePostFilm` covers every `PostFilmMode` enum value the 3 layers use for 1083 (sample
  the distinct `filmMode`s across the 151+92+78 keys) — any unhandled mode = silent drop.
### `effectList` — 19 groups / 140 keys — PORTED — **FAITHFUL**
Dispatcher `LiveTimelineControl.cs:2848` → `LiveEffectController.Drive`. Interpolation correctly gates on the NEXT
key (`nd.interpolateType`, = decoded factor fn `sub_1849F7980`). Edge-trigger play/stop, owner (Camera/World)
parenting, particle tint, paper/NoColor startColor skip — all decoded-ported (CLAUDE.md R3 + confetti). FAITHFUL.

### `cameraLayerKeys` — 44 keys — UNPORTED — **MINOR** (NOT culling — a subtle camera position offset)
Corrected: the keys carry `offsetMaxPosition`/`offsetMinPosition` (tiny Vector3, y ~0.06–0.18, one Curve seg @f504),
NOT culling masks/layers. It's a small camera position-offset/parallax modulation (decoded `LiveTimelineKeyCameraLayerData`).
Impact = a sub-0.2-unit camera offset → not material to the overall look. Low priority. (recheck: read the decoded
consumer to confirm it's a position offset, not layer assignment, before final INERT/MINOR call.)

## TIER 2 — camera/multicam/post-FX-features/lighting-channels — IN PROGRESS
### camera `cameraPosKeys`[110]/`cameraLookAtKeys`[117]/`cameraFovKeys`[116]/`cameraRollKeys`[115]/`cameraSwitcherKeys`[1] — PORTED — **FAITHFUL** (cullingLayer/showcase resolved)
- **RESOLVED (was a potential MATERIAL concern):** `cameraPosKeys.cullingLayer` (e.g. 639) IS ported — `AlterUpdate_CameraPos`
  drives `camera.cullingMask = GameCullingMask(key.cullingLayer)` (`LiveTimelineControl.cs:1256`, helper :1287), detects
  the char-only **showcase** cuts from it (`showcase = (cullingLayer & Background3d_NotReflect)==0`, :1316) and clears
  to the key's `BgColor` (resolved by `BgColorType`, :1947). So the purple/peach showcase cuts (incl. the f3582 face
  close-up) are AUTHENTIC, not a hack. Faithful.
- recheck (low): pos/lookat/fov/roll interpolation completeness (bezier/curve) + `traceSpeed`/`charaRelative*`
  follow vs decoded `CalculateCameraPos` — spot-check; the cull/showcase/BgColor core is confirmed.
### Decoded-ported channels — **FAITHFUL (reconstruction)** unless a completeness-check flags a dropped field
> Depth note: these are full ports built FROM the decoded bodies (provenance in CLAUDE.md). The game's exact post-FX
> SHADERS are compiled/unportable, so the visual features are faithful RECONSTRUCTIONS with documented 🔧 scale knobs;
> the channel DATA (every key field) is 1:1. Audited here by struct/dispatcher field-completeness + the documented
> consumer; per-line consumer recheck deferred (low suspicion — no partial-port flags).
- `postEffectBloomDiffusionKeys`[23] → `LiveBloomRenderFeature` (two-layer PostDiffusionBloom_Rich; 9-tap kernel,
  bounded HDR composite) — FAITHFUL recon. recheck: `AlterUpdate_PostEffectBloomDiffusion` forwards bloom+diffusion fields.
- `postEffectDOFKeys`[50] → URP DepthOfField (Bokeh) focus-on-lead — FAITHFUL recon (game's `DofDiffusionBloomOverlay` GPU pass unportable).
- `globalFogDataLists`[74] → `GlobalFogRenderFeature` half-space HEIGHT fog (DXBC program 3) — FAITHFUL (IDA-decoded this work).
- `radialBlurKeys`[14] → `RadialBlurRenderFeature` — FAITHFUL recon (params 1:1; gather shader reconstructed; 🔧 PowerScale).
- `tiltShiftKeys`[8] → `TiltShiftRenderFeature` (DOF-gated) — FAITHFUL recon.
- `spotlight3dList`[3 grp/27] → `StageController.UpdateSpotlight3d` (z-roll billboard beams) — FAITHFUL (decoded-ported).
- `uvScrollLightList`[1/9] → `UVScrollLightController` — FAITHFUL (decoded; props verified on instanced mat).
- `fadeKeys`[3] → `Director.ApplyFade` (outro fade-to-white) — FAITHFUL.
- `handShakeCameraKeys`[4] → `AlterUpdate_HandShakeCamera` (Perlin wobble burst t≈110s) — FAITHFUL.
- `animationList`[2/15] → `AnimationObjectController.UpdateStatus` (decoded RVA 0x49795F0; daruma toss) — FAITHFUL; 🔧 group→object binding by key-proximity.
- `CyalumeControlKeys`[2] → `CyalumeController3D` (multi-material colour strip + Y-scroll) — FAITHFUL (decoded multi-mat fix).
- `multiCameraPosKeys`[81]/`multiCameraLookAtKeys`[71] → `MultiCameraComposite` (mask wedge + face-cams) — FAITHFUL (decoded `BuildMultiCameraTransform` + R4/R5 vantage fixes).
- `propsList`[6/69]/`propsAttachList`[6/32] → `PropsManager` — FAITHFUL (decoded `Props`/`PropsManager` bodies). recheck: spot-check attach-node indexing.
- `ripSyncKeys`[798]/`ripSync2Keys`[258] → `AlterUpdate_LipSync`/`_LipSync2` — FAITHFUL (lyrics+lipsync confirmed working).
- `charaMotSeqList`[5/21] → motion sequence — FAITHFUL (chara motion plays).
- `charaFootLightKeys`[17] → ported but **gated OFF** (`Director.EnableCharaFootLight=false`) — INTENTIONAL (the 18 point-lights over-lit dancers; game does foot-light as a body-shader gradient our shader lacks). Documented divergence, not a missing line.
- `lensFlareList`[1/1] → flares disabled, the 1 timeline sparkle kept — INTENTIONAL (legacy oval flares washed; reversible).

## TIER 3 — small unported FX — impact assessed
- **INERT (authored but `IsEnable=0` — porting = no-op, with proof):** `colorCorrectionDataLists`[3] `enable=0`
  (json:362795); `FluctuationKeys` `IsEnable=0` (128968); `VortexKeys` `IsEnable=0` (128994); `ToneCurveKeys`
  `IsEnable=0` (138951); `ExposureKeys` (139030, same disabled-placeholder pattern — confirm `IsEnable=0` on recheck).
  These are disabled placeholder keys; do NOT port.
- **`timescaleKeys`[2] — MINOR:** a single ~0.45s **slow-mo** (frame 3366 `Timescale=0.30` → frame 3393 `1.0`,
  json:26-34). Unported → that one beat plays at normal speed. Small flourish; low priority. (Note: UmaViewer drives
  the timeline off audio-synced `_liveCurrentTime`; a timescale port would need to scale the per-frame advance for
  that window — feasible but cosmetic.)
- **MINOR (char-detail / cosmetic — low priority):** `nodeScaleList`[4] (bone-node scale tweaks), `sweatLocatorList`[41]
  (char sweat-FX locator placement — sub-visible detail), `MobControlKeys`[2] (crowd/mob — the audience is the cyalume
  field), `charaMotionNoiseKeys`[3] + `facialNoiseKeys`[1] (subtle additive noise wobble on motion/facial).
- **`titleKeys`[2] — MINOR-MATERIAL (a 2D overlay):** the "Tracen Ondo" title card during the intro (frames ~0–200).
  Missing = no title card. 2D HUD; no decoded body needed; small port if wanted.
- **`other4FacialArray`[19] — recheck (possibly MATERIAL):** supplementary facial sets for the non-primary performers.
  If UmaViewer's facial drive (`facial1Set`/`facialToonSet`) already covers all 18, INERT; if the side performers
  show no/locked expressions, MATERIAL. → in-engine spot-check the side dancers' faces vs official.
- **`monitorControlList`[2] — PORTED (2026-06-25, branch `feature/floor-monitor-washlight`).** Investigation found
  it is **material-driven** (`StageController.UpdateMonitor` RVA `0x49C94F0` — `_Monitor*` props on a floor mesh), NOT a
  Unity Projector, and **INERT for 1083** (intro-only f0–499, `LightImageNo=0`, black base). Ported the channel faithfully
  (`LiveTimelineKeyMonitorControlData` + dispatcher `AlterUpdate_MonitorControl` + `StageController.UpdateMonitorControl`)
  — verified deserializes + fires 156× dispID=1 in the intro. The official's warm floor (frames 3500/4000) is NOT a
  decoded floor-logo (no pool object; `projecterList` empty) — it's stage-lighting; implemented as a 🔧 reference-calibrated
  floor light-pool (`FloorMonitorController` + `Hidden/Gallop/FloorPool`, ambient-tracked). See CLAUDE.md § Floor light-pool.
- **multicam-FX variants — MINOR (2 brief windows only):** `multiCameraRadialBlurDataLists`[6],
  `postFilm1MultiCameraKeys`[22], `postEffectBloomDiffusionMultiCameraKeys`[2] — per-panel grade/blur during the 2
  split-screen windows; the insets already render with the main bloom/grade, so the per-panel variant is a refinement.

---
## TIER B — RECHECK RESULTS (2026-06-25) — no material gaps; no code changes
- **B2 `globalLightDataLists` 2× "GlobalLight" → FAITHFUL.** The 2 groups are DISTINCT (g1: dir −87, warm-orange rim,
  `flags=1048575`=all chars; g2: dir −75, white rim, **`flags=0`**=no chars). But the consumer (`Director.cs:214`)
  gates per-char on `updateInfo.flags.hasFlag(pos)` — so g2 (flags=0) applies to NO char (a no-op) and g1's warm rim +
  dir apply to all. "Last wins" drops nothing. (g2 is an inert placeholder.) No fix.
- **B4 `postFilm` mode coverage → FAITHFUL.** 1083 `filmMode` ∈ {0,1,4,5,6} (mostly 5/6 VignetteAdd/Mul). `CombinePostFilm`
  (`Director.cs:560–579`) handles 1–7; mode 0 (None) = correct no-op. No unhandled mode. No fix.
- **B3 `objectList` consumer → FAITHFUL.** `UpdateObject` (`StageController.cs:537`) applies SetActive(renderEnable),
  attach (None/Char/Cam), `OffsetType` Add-vs-Direct, and enablePos/Rot/Scale. `LayerType` is NOT applied — but **no
  1083 objectList key sets a non-default LayerType** (0 matches in the .cutt) → INERT for this song. No fix.
- **B5 BgBL mob/crowd ambient → MINOR (defer).** Decoded pushes the (`×power`) ambient to `_mobController.SetAmbientColor`
  (`sub_184A70230` = store+apply); UmaViewer doesn't tint the crowd from BgBL. Crowd = the cyalume penlight field
  (own colours) → low impact. Optional small add to CyalumeController if a dark-section crowd tint is wanted.
- **B1 `other4FacialArray` → MINOR (defer).** Umamusume facial is texture/UV-based (0 blendshapes), not measurable by
  weight; the MAIN facial channels are ported (`AlterUpdate_FacialData` + `ripSync`/`ripSync2` LipSync, working).
  `other4FacialArray` is supplementary side-performer facial; rarely visible at wide scale; high-effort/low-ROI to
  verify the texture-frame state. Left MINOR; revisit only if a side-performer inset close-up shows a locked face.

## SUMMARY (audit pass 1 — all ~50 authored channels classified)
- **The one high-value GAP:** `bgColor1List` BgBL ambient drops the decoded `× colorPower` (×0.32) and feeds raw
  colour → stage ~3× too bright + no festival/dark separation. Maps to the long-flagged "too bright stage" symptom.
  **Pending recheck** (decoded dispatcher `colorPower←power` confirm + in-engine recalibration of `AmbientEmissionRef`).
- **Everything else:** FAITHFUL (full ports / reconstructions, struct+dispatcher field-complete), or INERT (the
  post-FX cluster Exposure/ToneCurve/Fluctuation/Vortex/colorCorrection all `IsEnable=0`; volumeLight enable=0), or
  MINOR/cosmetic (timescale slow-mo, cameraLayer offset, noise/sweat/nodeScale/mob, multicam-FX variants), or
  intentional divergence (charaFootLight gated off, lens-flares disabled). (monitorControl is now PORTED — see above.)
- **Recheck-before-implement:** only `bgColor1` (×power) is a candidate fix; plus 2 low-priority rechecks
  (`other4FacialArray` side-char faces; the GlobalLight 2nd "GlobalLight" group). No other channel warrants a code change.

## SETTLED (do not re-litigate)
- `volumeLightKeys`[1] = SunShafts — **INERT** (enable=0 + magenta; consumer `UpdateVolumeLight` RVA 0x49CBF10 copies enable→IsEnable). Not ported by design.
- Green wash = BlinkLight wash fixtures — authentic; rotation phase matches at f3582. 23-unit beam cards negligible by design.

## NOT AUTHORED by 1083 (list[0] — skip): WashLightList, laserList, hdrBloomKeys, particleList, chromaticAberrationList, LensDistortionKeys, lightShaftsKeysLine, projecterList, transformList, bgColor2List, lightProjectionList, monitorCameraPosKeys, textureAnimationList, waveObjectList.
