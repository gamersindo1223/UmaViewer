Confirmed. The `indirectLightShaftsSettings` and `MonitorCameraSettings` are declared as data fields but have no AlterUpdate driver or render consumer. The MultiCamera positions are parsed but cameras aren't enabled for split-screen compositing (CLAUDE.md notes this). I have everything I need.

## Camera + Post-FX subsystem inventory (decoded reconstruction vs UmaViewer)

### Two distinct camera trees in the decoded dump
- **`Camera\` folder** = the `KeyframeCamera` system (race/storyboard cameras: `CameraKey_Fov/Roll/Shake/Target/Pivot/DOF/Bloom/Exposure/ToneCurve/ColorCorrection/ChromaticAberration/LensDistortion/RadialBlur/SunShaft/PostFilm/GroundBlur/MultiMask/Prefab` + facial keys). This is a *separate* per-keyframe camera animation system, not the live-stage post-FX pipeline. Bodies are mostly `[signature]`-only (56 ctor/OnLoad bodies un-pulled per `Camera\NEEDS.md`). **Not used by the live stage** — the live uses the LiveTimeline `cameraPosKeys`/`cameraLookAtKeys`/`cameraFovKeys`/`cameraRollKeys` channels (already ported in UmaViewer).
- **`ImageEffect\` folder** = the actual post-FX `*Param` blocks fed to the URP passes. The live-stage channels are the LiveTimeline `LiveTimelineKey<X>Data` classes, dispatched by `AlterUpdate_<X>`.

### Master table: post-FX + camera subsystems

| Subsystem | Decoded body available? | Wired in UmaViewer? |
|---|---|---|
| **Bloom** (DofDiffusionBloomOverlay / PostEffectBloomDiffusion) | Yes — `DofDiffusionBloomOverlayParam.cs`, `LiveTimelineKeyPostEffectBloomDiffusionData` [decompiled] | **Yes** — custom `LiveBloomRenderFeature` + `LiveBloom.shader`, `AlterUpdate_PostEffectBloomDiffusion`, config JSON |
| **DOF** (PostEffectDOF) | Yes — `CameraKey_DOF` + `LiveTimelineKeyPostEffectDOFData` [decompiled] | **Yes** — `AlterUpdate_PostEffectDOF` → `Director.ApplyDOF` → URP DepthOfField (Bokeh) |
| **PostFilm** (vignette/grade) | Yes — `LiveTimelineKeyPostFilmData` [decompiled] | **Yes** — `AlterUpdate_PostFilm` → `ApplyPostFilm` → URP Vignette/ColorAdjustments |
| **Tonemapping / ColorAdjustments base grade** | n/a (game disables Exposure/ToneCurve/CC) | **Yes** — URP Neutral tonemap + neutralized ColorAdjustments |
| **GlobalFog** | Yes — `GlobalFogParam.cs` + `LiveTimelineKeyGlobalFogData` (5×[decompiled]) | **No** — enum entry only (id 49), no worksheet field / driver |
| **ColorCorrection** (+ PreColorCorrection) | Yes — `ColorCorrectionParam.cs` (full LUT bake) + `LiveTimelineKeyColorCorrectionData` [decompiled] | **No** — enum only (id 61/62) |
| **IndirectLightShafts** (god-rays) | Yes — `IndirectLightShaftsParam.cs` + `LiveTimelineKeyLightShaftsData` (4×[decompiled]) | **No** — `LiveTimelineIndirectLightShaftsSettings` struct exists as dead data, no driver |
| **SunShafts** (god-rays, alt) | Yes — `SunShaftsParam.cs` + `SunShaftsHelper.cs` | **No** |
| **RadialBlur** | Yes — `RadialBlurParam.cs` + `LiveTimelineKeyRadialBlurData` (8×[decompiled]) | **No** — enum only (id 15) |
| **ChromaticAberration** | Yes — `ChromaticAberrationParameter.cs` + `…Data` [decompiled] | **No** — enum only (id 73) |
| **LensDistortion** | Yes — `LensDistortionParam.cs` + `…Data` [decompiled] | **No** — enum only (id 100) |
| **Fade** (screen fade) | Yes — `LiveTimelineKeyFadeData` [decompiled] | **No** — enum only (id 40) |
| **Exposure** | Yes — `ExposureParam.cs` + `…Data` [decompiled] | **No** — game disables it; enum only (id 92) |
| **ToneCurve** | Yes — `ToneCurveParam.cs` + `…Data` [decompiled] | **No** — game disables it; enum only (id 91) |
| **TiltShift** | Yes — `TiltShiftParam.cs` + `…Data` [decompiled] | **No** |
| **TransmittedLight** | Yes — `TransmittedLightParam.cs` + `…Data` [decompiled] | **No** |
| **Vortex / Fluctuation / Hatching / Aura / LetterBox / HdrBloom / ColorGrading** | Yes — all `[decompiled]` params + keys | **No** |
| **Monitor cameras** (MonitorCameraLayer/Pos/LookAt) | Yes — 3 channel keys [decompiled] | **No** — `LiveTimelineMonitorCameraSettings` struct is dead data |
| **MonitorControl** (projector/screen subsystem) | Yes — `LiveTimelineKeyMonitorControlData` (7×[decompiled]) | **No** (floor-pool/logo spike deferred per CLAUDE.md) |
| **MultiCamera** (split-screen post-FX variants: PostFilm/DOF/Bloom/CC/TiltShift/RadialBlur/TransmittedLight) | Yes — all [decompiled] | **Partial** — positions parsed, cameras not enabled / no compositing |

Note: UmaViewer's `LiveTimelineKeyDataType` enum (`LiveTimelineDefine.cs`) uses the **older Android channel numbering** (ColorCorrection=61, GlobalFog=49, LensDistortion=100) which differs from the Windows dump (67/50/109) — relevant if porting deserialization. The unported channels are simply skipped by the deserializer (no worksheet field → no consumer).

### Prioritized: visually-significant authored-but-unported subsystems

**Cheap URP-override ports** (single param block → a URP Volume override, mirror the existing `ApplyDOF`/`ApplyPostFilm` pattern: add worksheet field + `…DataList` + `AlterUpdate_X`):

1. **GlobalFog** — HIGH value, LOW cost. `GlobalFogParam` maps almost 1:1 onto Unity `RenderSettings.fog` (DistanceFog/HeightFog, FogColor, StartDistance, FogMode, density/start/end, all with a `Lerp`). A festival night stage with authored fog would add depth/atmosphere to wide shots. Smallest, highest-impact win.
2. **ColorCorrection** — MEDIUM value, MEDIUM cost. Full per-channel tone-curve LUT bake is reconstructable (the `UpdateParameters` LUT-bake body is fully decompiled), but the game keys `IsEnable=0` for this live (per CLAUDE.md), so likely a no-op for 1083 — low priority unless another song enables it.
3. **RadialBlur** — MEDIUM value, LOW-MEDIUM cost. Maps to a URP radial/zoom-blur custom pass or a cheap shader; used for impact/zoom beats. `RadialBlurParam` is fully decompiled (8 bodies). Worth it if 1083 authors RadialBlur keys (needs a key-count check in the .cutt).
4. **ChromaticAberration + LensDistortion** — LOW-MEDIUM value, LOW cost. Both map directly to URP `ChromaticAberration` and `LensDistortion` Volume overrides (trivial). Subtle; only matters if authored. Cheapest possible adds.
5. **Fade** — LOW-MEDIUM cost. Screen fade-to-color (intro/outro/transition). A full-screen quad or URP color override; simple but needs the channel ported.

**Large subsystem ports** (new render passes / multi-camera infrastructure — defer):

6. **LightShafts / SunShafts** (volumetric god-ray beams) — the green diagonal wash-light beams the official frames show. No URP-native equivalent; needs a god-ray render pass (`IndirectLightShaftsParam` is a texture-scroll shaft system, not screen-space radial). CLAUDE.md already flags the beam *geometry* as missing content too. Large.
7. **Monitor cameras + MonitorControl** (projector/screen subsystem) — the floor spotlight-pool + center logo. Requires the `CustomProjector`/`ProjectorManager`/`ProjectorRenderPass` + monitor-camera render-to-texture stack. Explicitly deferred in CLAUDE.md. Large.
8. **MultiCamera split-screen compositing** — `MultiCamera_0/1` cameras + screen-region compositing for the multi-panel inset shots. Positions already parse; needs activation + a compositing pass. Sizeable.

### Key file paths
- Decoded params: `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\ImageEffect\*.cs`
- Decoded channel keys: `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\LiveTimeline\LiveTimelineKey*Data.cs` (all `[decompiled]`)
- Keyframe-camera system (separate, race cameras): `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\Camera\` (mostly `[signature]`, see `NEEDS.md`)
- UmaViewer post-FX setup: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Director.cs` (`SetupLivePostProcessing` L385, `ApplyDOF` L452, `ApplyPostFilm` L485)
- UmaViewer dispatchers: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineControl.cs` (`AlterUpdate_*` — post-FX ones: `PostFilm` L2055, `PostEffectBloomDiffusion` L2117, `PostEffectDOF` L2148)
- UmaViewer worksheet channels: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineWorkSheet.cs` (L913-981 — no fog/CC/radialblur/chroma/lensdistort/fade/exposure/tonecurve/monitor fields)
- UmaViewer channel enum (older Android numbering): `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineDefine.cs` (L458-548)
- Dead-data settings structs (no driver): `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineData.cs` (`LiveTimelineIndirectLightShaftsSettings` L94, `LiveTimelineMonitorCameraSettings` L134)
