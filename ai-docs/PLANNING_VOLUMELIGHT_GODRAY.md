> # ⛔ SUPERSEDED / INVALID — DO NOT IMPLEMENT (gate failed 2026-06-24)
> **The premise below is DECODED-FALSE.** This doc assumed the green wash is the `volumeLightKeys`/SunShafts
> god-ray. Verified against the dump (IDA + the 1083 `.cutt`): for song 1083 the SunShafts channel has a single
> frame-0 key with **`enable=0`** (effect OFF for the whole song) and **`color1=(1.0,0.0,0.838)` = magenta**, NOT
> green. The decoded consumer `StageController.UpdateVolumeLight` (RVA `0x49CBF10`) copies `enable`→`IsEnable`,
> gating `SunShaftsParam.get_IsValidity` — so porting this would render NOTHING (or magenta).
> **The green wash is actually the BlinkLight wash fixtures** (`blinklight_wash_a` container 0 = `(0.349,1.0,0.176)`),
> which are already loaded + active + driven. See CLAUDE.md → `### Green wash = BlinkLight wash fixtures` for the
> corrected mechanism and the remaining (visual-fidelity-only) work. Kept for historical context / the decoded
> SunShafts spec, in case a future stage actually enables the channel.

# HANDOFF PLAN — Port the volumeLight / SunShafts god-ray (the prominent green washlight wash) for song 1083

> Self-contained implementation spec for another AI/engineer. No prior session context required. UmaViewer is a
> Unity URP reimplementation of Umamusume live concerts; this targets song **1083 / stage live10129**, matched 1:1
> against the official recording in `D:/ppap/frames` (offset: official `frame_N ≈ liveTimeline._currentFrame + 24`).

## 0. Goal & why
Official **frame_3606** (≈ `_currentFrame` 3582) shows a **prominent soft diagonal GREEN wash** on the left of the
stage. UmaViewer is missing it. **Already verified — do NOT redo:**
- The washlight *fixtures* + *beam billboards* (`swing_/arm_/stand_washlight_*`, `light00N_washlight_a_*_billboard`,
  shader `Gallop/3D/Live/Stage/LightBlink`) are **loaded, active, on layer 25 (in the main camera mask), and driven
  HDR-green** by `BlinkLightController` — they render when framed. They are **thin** side-truss cards and are NOT the
  soft wide diagonal wash. **The beam cards (Part A) are working — do not change their brightness/orientation.**
- The soft diagonal green wash IS the decoded **`volumeLightKeys` channel** (authored for 1083, 1 group, **UNPORTED**)
  = a Unity-StandardAssets **SunShafts god-ray** (radial light scatter from an off-screen "sun", tinted green).

**This task = port that channel + the SunShafts effect, data-driven from the channel, reconstruction scales
documented in CLAUDE.md.**

## 1. Decoded mechanism (provenance)
Decode trees (read-only): `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\`
(Windows/Steam build, matches our binary) and `…\Android\decoded\…\extracted_1083\son1083_camera.full.json`
(the 1083 `.cutt` dump). IDA database for fresh decompiles: `…\WindowsApp\GameAssembly_rebased_fresh.dll.i64`
(open via the ida-pro idalib MCP; base `0x180000000`, so RVA `0xX` → VA `0x180000000 + 0xX`).
- **Channel key** `Gallop.Live.Cutt.LiveTimelineKeyVolumeLightData` — decoded at
  `decoded_windows/LiveTimeline/LiveTimelineKeyVolumeLightData.cs` (TypeDefIndex 26702, `dataType=38`). A
  god-ray / "komorebi" key. Fields (verbatim, with offsets):
  `Vector3 sunPosition@0x30; Color color1@0x3C (the volume tint / representative colour); float power@0x4C;
  float komorebi@0x50; float blurRadius@0x54; float ColorRate@0x58; float ScreenColorPower@0x5C;
  float EffectColorPower@0x60; bool enable@0x64; bool isEnabledBorderClear@0x65; string BlinkLightName@0x68;
  int BlinkLightNameHash@0x70; int BlinkLightContainerIndex@0x74; float BlinkLightBrightnessPower@0x78;
  bool IsAdjustedBlinkLightColor@0x7C`. Attribute bits: `ATTR_BLUR_ALPHA=0x10000`, `ATTR_SYNC_BLINKLIGHT=0x20000`.
  Ctor defaults: `power=1, komorebi=1, color1=white, BlinkLightBrightnessPower=1, IsAdjustedBlinkLightColor=true`.
- **UpdateInfo** `VolumeLightUpdateInfo` — `decoded_windows/LiveTimeline/VolumeLightUpdateInfo.cs` (TDI 26745):
  `sunPosition, color1, power, komorebi, ColorRate, blurRadius, ScreenColorPower, EffectColorPower, enable,
  isEnabledBorderClear, IsEnabledBlurAlpha`.
- **Consumer** `StageController.UpdateVolumeLight` — RVA `0x49CBF10` (decompile VA `0x1849CBF10`). Field-by-field
  copy of the key params into a SunShafts `GallopImageEffect`'s `.Settings`, driving `_volumeLightSunShaftsComponent`
  (`StageController` field `+0x350`). Gist: `effect.enabled = key.enable`, then copy sunPosition/color1/power/
  komorebi/blurRadius/ScreenColorPower/EffectColorPower + the border/blur-alpha flags into the SunShafts settings.
- **Shader** `Gallop/ImageEffects/SunShaftsComposite` — DXBC at
  `decoded_windows/_assets/shaders_disasm/Gallop__ImageEffects__SunShaftsComposite.dxasm.txt` (7 programs). This is
  **Unity Standard-Assets SunShafts** (3-pass: depth/bright-pass → radial blur → composite). Program map below.
- **1083 data:** `son1083_camera.full.json` → `volumeLightKeys` = 1 group (struct-of-arrays JSON; parse with
  PowerShell `ConvertFrom-Json -AsHashtable`). **GATE (do first, see §6): confirm `color1` is green at the
  green-beam frames before building the shader.**

### DXBC program map (cite line ranges from the `.dxasm.txt`)
- **prog 0** (vs, L6-50): composite full-screen VS; `o1.xy = uv`.
- **prog 1** (ps, L53-110): **COMPOSITE**. `dir = sunScreenPos[cb142].xy − uv; dir *= cb141.xy (aspect);
  d = length(dir); invD = 1/(d+1e-5); radialW = saturate(invD·cb139.y)·cb139.x; …combine with blurred-shaft t0 +
  depth…; scene = t1; o0 = result · lerp(sunColor[cb140], scene, blend[cb143.z])`. cb140 = sun/shaft colour
  (= channel `color1`), cb143.z = composite blend.
- **prog 2** (vs, L114-156): **RADIAL-BLUR VS**. `o1.zw = (sunScreenPos[cb142].xy − uv) · cb141.xy` = the per-pixel
  STEP vector toward the sun (cb141 = blurRadius·texel, grows per iteration). `o1.xy = uv`.
- **prog 3** (ps, L159-202): **RADIAL BLUR** (no alpha). `w = max(cb143.x·cb143.y, 1); acc=0; for j in 0..5 { acc +=
  sample(t0, uv)·w; uv += v1.zw; } o0 = acc/6`. 6 taps along the sun direction.
- **prog 4** (ps, L205-245): **bright/DEPTH-PASS, border-clear variant** (inverse). Clears the screen border to avoid
  edge streaks when `isEnabledBorderClear`.
- **prog 5** (ps, L248-285): **bright/DEPTH-PASS** (normal). `m = saturate((scene[t1] − cb139.z)·cb140)·cb144.x;
  o0 = sample(t0)·cb143.w + m` (extract pixels brighter than threshold cb139.z, × tint cb140 × intensity cb144.x,
  additively over the prior buffer t0). The SunShafts "use-color/threshold" extraction.
- **prog 6** (ps, L288-333): **RADIAL BLUR, alpha-weighted variant** (when `IsEnabledBlurAlpha`/ATTR_BLUR_ALPHA):
  same 6-tap march but normalizes by the accumulated alpha (`o0 = acc / (1+Σ sample.a)`).
- **cbuffer → channel mapping** (the C# feature sets these): `cb142.xy` = sun **screen** pos (project `sunPosition`
  world→viewport via the live camera); `cb140` = `color1` (× tint/intensity); `cb139.z` = bright-pass threshold
  (from `ScreenColorPower`/`komorebi` — calibrate, §5); `cb144.x` = `power`-derived intensity; `cb141.xy` = blur step
  = `blurRadius · ofs` (grows per iteration); `cb143` = (.x·.y = radial-blur weight, .z = composite blend, .w =
  bright-pass buffer weight); `cb139.x/.y` = composite radial falloff (`radialW = saturate(invDist·.y)·.x`). Exact
  unit→RT scales are the compiled bits → **reconstruction knobs (document in CLAUDE.md)**.

## 2. Files to create / edit (mirror existing channel ports)
**The cleanest template is the GlobalFog channel + render feature** (just ported, same shape):
- `Assets/Scripts/umamusume/Gallop/Live/Cutt/LiveTimelineDataList/LiveTimelineKeyGlobalFogData.cs` — data-class +
  DataList + group + UpdateInfo struct + delegate pattern.
- `Assets/Scripts/umamusume/Gallop/Live/Cutt/LiveTimelineControl.cs` — worksheet field `globalFogDataLists`, event
  `OnUpdateGlobalFog`, grouped dispatcher `AlterUpdate_GlobalFog` (~line 2402; called from the AlterUpdate master
  ~line 381). Also see `AlterUpdate_Spotlight3d` for an object-driving channel.
- `Assets/Scripts/umamusume/Gallop/RenderPipeline/GlobalFogRenderFeature.cs` + `GlobalFog.shader` — the URP
  ScriptableRendererFeature + Blit-pass pattern, per-frame `SetParams(...)` statics, live-scoped `Active`/`Disable()`,
  and the inset/showcase-camera skips (`MultiCameraCompositeRenderFeature.IsInsetCamera`).
- `Assets/Scripts/umamusume/Gallop/Live/Director.cs` — `ApplyGlobalFog` consumer (~line 693), the
  `OnUpdateGlobalFog += …` subscription in the live setup, the `Disable()` in `ExitLive`. `ApplyDOF` shows using the
  live camera for a per-frame screen-space param.

**New/edited files for this task:**
1. NEW `Assets/Scripts/umamusume/Gallop/Live/Cutt/LiveTimelineDataList/LiveTimelineKeyVolumeLightData.cs`:
   `LiveTimelineKeyVolumeLightData : LiveTimelineKeyWithInterpolate` (fields from §1), `…DataList :
   LiveTimelineKeyDataListTemplate<…>`, group `LiveTimelineVolumeLightData : ILiveTimelineGroupDataWithName`
   (`keys` + DEFAULT_NAME), `struct VolumeLightUpdateInfo` (fields from §1) + `delegate void
   VolumeLightUpdateInfoDelegate(ref VolumeLightUpdateInfo)`.
2. EDIT `LiveTimelineControl.cs`: add worksheet field matching the `.cutt` name (json key is **`volumeLightKeys`** —
   verify), `event VolumeLightUpdateInfoDelegate OnUpdateVolumeLight`, grouped dispatcher `AlterUpdate_VolumeLight`
   (mirror `AlterUpdate_GlobalFog`: resolve the active key per group, interpolate `color1`/`power`/`sunPosition`/
   `blurRadius` when the next key is Curve, invoke `OnUpdateVolumeLight`), call it from the AlterUpdate master list.
3. NEW `Assets/Scripts/umamusume/Gallop/RenderPipeline/SunShafts.shader` — 3 passes ported from the DXBC (§1 program
   map): Pass "BrightPass" (prog 5; + a border-clear branch from prog 4 if you wire `isEnabledBorderClear`), Pass
   "RadialBlur" (prog 3; alpha variant prog 6 optional), Pass "Composite" (prog 1). Use the URP Blit.hlsl scaffold
   (see `GlobalFog.shader` / `LiveBloom.shader` for the `#include` set, `Vert`, `Varyings`, `SAMPLE_TEXTURE2D_X`).
   World→screen for the sun is CPU-side; the shader gets `_SunScreenPos` (float2/4), `_SunColor`, `_SunThreshold`,
   `_SunIntensity`, `_BlurStep` (float2, set per radial iteration), `_Blend`, plus camera depth
   (`DeclareDepthTexture.hlsl`) if you gate the bright-pass to far/sky depth (the SunShafts depth mask).
4. NEW `Assets/Scripts/umamusume/Gallop/RenderPipeline/SunShaftsRenderFeature.cs` — mirror `GlobalFogRenderFeature`:
   static `Active`/`Disable()`; static `SetParams(Vector2 sunScreenPos, Color sunColor, float intensity, float
   blurRadius, float threshold, int iterations, float blend)`; `renderPassEvent = BeforeRenderingPostProcessing`;
   skip inset/showcase cams; allocate a **quarter-res** ping-pong RT pair; `Execute`: (a) bright-pass blit
   (camera→bufA), (b) loop `iterations` (≈3) radial-blur blits (bufA→bufB→bufA), each growing `blurRadius`
   (`_BlurStep` derives per-pixel from `_SunScreenPos` in the vs; grow blurRadius per iteration), (c) composite blit
   (camera + blurred buffer → camera target). Dispose RTs.
5. EDIT `Director.cs`: `ApplyVolumeLight(ref VolumeLightUpdateInfo info)` — project `info.sunPosition` (world) →
   viewport via the live camera (`Camera.WorldToViewportPoint`); if `info.enable && info.power>0` →
   `SunShaftsRenderFeature.SetParams(sunVP, info.color1, info.power·<scale>, info.blurRadius·<scale>,
   <thresholdFrom info>, <iterations>, <blend>)` and `Active=true`, else `SunShaftsRenderFeature.Disable()`.
   Subscribe `OnUpdateVolumeLight += ApplyVolumeLight` in the live post setup; `Disable()` in `ExitLive`.
6. EDIT `Assets/Resources/RenderPipeline/UMAUniversalRenderPipelineAsset_Renderer.asset` — register the new feature:
   add a `MonoBehaviour` block (copy the `GlobalFogRenderFeature` block at the top of the file — its `m_Script` GUID
   is the feature's `.cs.meta` GUID, `shader:` GUID is `SunShafts.shader.meta`), add the new block's `&fileID` to
   `m_RendererFeatures:`, and **set `m_RendererFeatureMap:` to empty** (delete the hex blob) so URP's
   `ValidateRendererFeatures()` rebuilds it on load. **Verify no URP errors after reload.** *(Fallback if the asset
   edit destabilizes the pipeline: fold a single-pass radial gather into `LiveBloom.shader`'s `FragComposite` +
   `LiveBloomRenderFeature` statics — same trick used for the Fix-C vignette — and document it as a reconstruction.
   The faithful 3-pass feature is preferred; only fall back if registration breaks rendering.)*

## 3. Not-hardcoded / 1:1 principle (user-set, mandatory)
- Colour / position / power / blurRadius come from the **decoded channel** (data-driven), never C# literals.
- Where the game's exact unit is compiled/unportable (intensity→RT, blurRadius→texel, bright-pass threshold,
  iteration count, downsample factor, radial-falloff scale), use the **smallest reconstruction knob**, calibrate to
  `D:/ppap/frames`, and **document each in CLAUDE.md** with the `✅ authentic / 🔧 reconstruction` tag + provenance
  (DXBC program / RVA / json key), exactly like the GlobalFog `Density`/`MaxFactor` and LiveBloom `BloomScale` knobs.

## 4. Verification (no-churn in-engine protocol — IMPORTANT)
Verified in the running Unity Editor via the UnityMCP `execute_code` tool (capture `CameraTimeline1`):
- **Capture** into an **ARGBHalf** RenderTexture @1080p (NEVER ARGB32 — disables HDR). Project is **Gamma**
  colorspace → the raw float capture is display-space; compare directly to the official sRGB PNGs.
- **Freeze** with `Time.timeScale=0`; **ALWAYS restore `Time.timeScale=1` before any reload** (a stale 0 wedges the
  scene-transition loader). Set `Application.runInBackground=true`.
- **Fast-forward gently: `timeScale≤2`, NEVER 5** (5 plays the whole 146s song in ~29s and tears the live down).
  **KNOWN ISSUE: after many reloads the editor degrades and the live tears down mid-fast-forward — do a fresh Unity
  restart for a stable run before attempting to reach f3582.** Seeking by setting `_liveCurrentTime` does NOT work
  (the Director re-syncs from audio each frame); play forward and freeze.
- C# edits force a **domain reload** (drops the live ~2 min) → batch all C# edits, reload once via `refresh_unity`.
  **Shader-only edits do NOT reload the domain** (the live survives) → calibrate shader/feature statics at runtime.
- **Targets:** at f3582 (official frame_3606) the green god-ray reads as a **soft wide diagonal green wash** from the
  left, matching the official; it fades where `enable`/`power` drops; the festival is NOT globally green-washed; the
  dancers/LEDs un-regressed; console clean (no URP renderer-feature errors after the asset edit). Also check a
  no-volumeLight frame (no green tint leak) and `ExitLive` (model viewer unaffected).

## 5. Reconstruction knobs to add to CLAUDE.md (with before/after once calibrated)
`SunShaftsRenderFeature`: `Iterations` (≈3), `Downsample` (≈4), `IntensityScale` (power→RT), `BlurScale`
(blurRadius→texel step), `ThresholdScale` (bright-pass), `RadialFalloff` (composite). All 🔧, calibrated to
`D:/ppap/frames` frame_3606. The channel values (color1/sunPosition/power/blurRadius/enable) are ✅ data-driven.

## 6. Execution order
1. **Port the channel + a caching stub consumer ONLY** (files 1, 2, and a stub `Director.ApplyVolumeLight` that just
   stores the latest `VolumeLightUpdateInfo`). Reload once. In-engine, read the cached `color1`/`sunPosition` at the
   green frames (f3300–3700) to **CONFIRM color1 is green + where the sun projects** (the GATE). If NOT green, stop
   and re-investigate (the green wash would be a different element).
2. Then build the shader + feature + registration (files 3-6) and calibrate vs frame_3606.

## 7. Constraints
- **Do NOT `git add` / `git commit` / `git push`** — standing user rule; leave all edits uncommitted.
- Live-scoped only (disable in `ExitLive`); the model viewer must stay unaffected.
- Cite every value's provenance (DXBC program / RVA / json key); reconstruction knobs → CLAUDE.md.
- The washlight beam cards (already-correct "Part A") are OUT OF SCOPE — do NOT modify `BlinkLightController` gains
  or the beam orientation for this task.
