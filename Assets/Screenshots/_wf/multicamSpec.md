I now have everything needed for a complete, accurate report. The UmaViewer `MultiCamera` cameras are created and driven (position/lookat/fov) but never enabled, never given a viewport/target, and never composited — the composite material/RT path and the `_isMultiCameraEnable` flag never reach rendering. Let me compile the deliverable.

---

# Multi-Camera / Split-Screen Subsystem — Research Report

## (1) The exact compositing mechanism the game uses

It is **NOT viewport `Rect` slicing**. Each MultiCamera renders into its **own RenderTexture**, and the panels are composited by drawing a **full-screen quad per camera through the `MultiCamera/MultiCameraComposite` material**, where a **Vector4 `_Transform` remaps the UVs/clip-space to place that camera's image into a sub-rectangle of the screen**. Confirmed by both the decompiled bodies and the shader disassembly.

**Render-target stage** — `Gallop.Live.MultiCamera` (decoded `Common\MultiCamera.cs` + `_work\MultiCamera.bodies.txt`):
- Fields: `_framebufferCompositeTexture` (+0x20), `_compositeTexture` (+0x28), `_compositeMaterial[]` (+0x30).
- `MakeRenderTexture()` (RVA 0x49A7E40) allocates **two RenderTextures** (the framebuffer-composite and the composite) sized from screen — each camera renders to RT, not to a screen viewport.

**Composite stage** — `Gallop.Live.MultiCameraComposite` (decoded `Live\MultiCameraComposite.cs` + `_work\MultiCameraComposite.bodies.txt`). This is the load-bearing class. Fields that define each panel:
| field | offset | meaning |
|---|---|---|
| `_compositeTexture` (RenderTexture) | 0x28 | this camera's rendered image (the `_MainTex`) |
| `_material[]` (Material[]) | 0x30 | the `MultiCameraComposite` materials |
| `_timelineIndex` (int) | 0x38 | which multicam slot (0..cameraNum-1) |
| `_fadeValue` (float, 0..1 clamped) | 0x50 | → shader `_FadeValue` (panel opacity / cross-fade) |
| `_lineType` (DivideLineType) | 0x54 | Fade vs Color divider |
| `_lineThickness` (float, default 0.015) | 0x58 | → `_LineThickness` (divider line) |
| `_lineColor` (Color) | 0x5C | → `_LineColor` |
| `_lineAntialiasing` (float, default 0.1) | 0x6C | → `_LineAntialiasing` |
| **`_transformParameter` (Vector4)** | **0x70** | **→ shader `_Transform` = the panel's screen rectangle** |
| `_renderCamera` (Camera) | 0x80 | the camera whose RT this composites |
| `_isScreenDivide` (bool) | 0x90 | whether the divide-line is drawn |

The actual draw is in `AfterRenderingCallback` (RVA 0x49A6440), a URP `RenderPipelineManager`-style after-render hook: when `_fadeValue > 0` it sets `_MainTex` (id 283), the `_Transform` Vector4 from `_transformParameter` at +0x70 (id 343), `_LineThickness` from +0x88/0x92 (id 344), line color/AA (id 345), then blits the quad via `sub_185873DD0`. So **each composite is an additive/overlay full-screen blit, masked to a rect by `_Transform`, drawn in render-order set by `InitializeRenderOrder`/`UpdateCameraDepthRenderOrder`**.

**Shader proof of the rect mechanism** — `_assets\shaders_disasm\MultiCamera__MultiCameraComposite.dxasm.txt`, vertex program 0:
```
mad r1.xy, v1.xy, cb2[0].xy, cb2[0].zw   // uv = uv*_Transform.xy + _Transform.zw
```
So **`_Transform.xy` = panel SCALE (size, e.g. 0.5,0.5 for a quarter), `_Transform.zw` = panel OFFSET (position) in 0..1 screen space** — this is exactly the per-panel screen rectangle. The pixel shader then `ge/le` clamps to `[0,1]` (`mul r0.w, r1.x...`) so anything outside the rect is discarded (alpha 0), and uses `cb2[2]` (mask offset/roll, the `sincos` block) for the rotatable wipe/divide mask. `_LineThickness` (cb1[4]) + smoothstep build the antialiased divider line between panels.

**Final stage** — `MultiCameraFinalComposite` (`_finalCompositeTexture`, `_clearMaterial`, `_monitorTexture`, `FadeType`) composites the accumulated composite RT to the screen / monitor texture via `MultiCamera/MultiCameraFinalComposite` (`_MainTex`, `_FadeValue` only). `MultiCamera/MultiCameraOneShotFade` is the one-shot screen fade (`_MainTex`,`_FadeValue`).

**Orchestrator** — `MultiCameraInitializer` (`Live\MultiCameraInitializer.cs`): loads prefabs (`MultiCameraPrefabPath`, `MultiCameraCompositePrefabPath`), `Initialize(Camera[] cameras, int cameraNum)` builds one `MultiCamera`, `cameraNum` `MultiCameraComposite[]` and `MultiCameraFinalComposite[]`.

## (2) What is authored in a 1083-style `.cutt`

- **Layout count comes from `LiveTimelineMultiCameraSettings.cameraNum`** (`LiveTimelineData.multiCameraSettings`, decoded `LiveTimelineMultiCameraSettings.cs`, single int `cameraNum` @0x10). That's the panel count.
- **Per-camera channels** (worksheet, `LiveTimelineWorkSheet.cs`):
  - `multiCameraLayerKeys` (List, ch 55 / `MultiCameraLayer`)
  - `multiCameraPosKeys` (List, ch 56 / `MultiCameraPos`)
  - `multiCameraLookAtKeys` (List, ch 57 / `MultiCameraLookAt`)
  - plus per-camera post: `postFilm1/2/3MultiCameraKeys`, `postEffectBloomDiffusionMultiCameraKeys`, `multiCameraColorCorrection/TiltShift/RadialBlur`, `postEffectDOFMultiCameraKeys`, `MultiCameraTransmittedLightDataList`.
  - These are **Lists indexed by camera slot** (one timeline per panel).
- **The panel-rect / divide cosmetics are authored per-key on `LiveTimelineKeyMultiCameraPositionData`** (`LiveTimelineKeyMultiCameraPositionData.cs`, ch 56, extends `LiveTimelineKeyCameraPositionData`):
  - `enableMultiCamera` (bool @0xA0) — **the per-frame enable flag** (split-screen is ON when the current pos key has this set).
  - `fadeTime` (0.05), `lineThickness`, `LineType` (DivideLineType), `LineColor`, `LineAntialiasing` (0.1), `maskType` (MaskType), `updateMainCamera`, `roll`, `fov` (20 default), `maskRoll`, `maskOffset` (Vector2), `MaskCentralAngle`.
  - **NOTE:** the explicit panel `Rect` (the `_Transform` scale/offset) is **not a serialized field on the pos key** — it's derived at runtime by the C# from the camera slot index / `cameraNum` / `maskType` and written to `MultiCameraComposite._transformParameter`. The pos key carries the *divider/mask* cosmetics and the *enable*; the layout rect is computed.
- **Switcher:** `cameraSwitcherKeys` (ch 11 / `CameraSwitcher`), key = `LiveTimelineKeyCameraSwitcherData` with a single `int cameraIndex` — selects which *timeline* camera is the active main output. This is the **main camera switcher, separate from multicam enable**; multi-camera split is gated by `enableMultiCamera` on the pos key, not by the switcher.
- Per the CLAUDE.md note, song 1083 authors `multiCameraPosKeys` with **2 keys** but the panels never render in UmaViewer.

## (3) UmaViewer: what exists vs what's missing

**Exists (driving logic is ported and faithful):**
- `Director.InitializeMultiCamera` (Director.cs:578): reads `multiCameraSettings.cameraNum`, spawns a `MultiCameras` root with `cameraNum` `MultiCamera_{i}` GameObjects, each gets a `MultiCamera` + `Camera` (depth -3, **`enabled = false`**), calls `control.SetMultiCamera`.
- `LiveTimelineControl.SetMultiCamera` builds `_multiCameraCache[]` (CacheCamera per cam).
- `AlterUpdate_MultiCamera` → `AlterUpdate_MultiCameraPosition` + `AlterUpdate_MultiCameraLookAt` (LiveTimelineControl.cs:1527-1656): correctly drive each cached camera's **position, lookAt, fov, near/far, roll**, set `_isMultiCameraEnable = true` when a key has `enableMultiCamera`, and read `maskOffset`/`maskRoll`.
- `AlterUpdate_CameraSwitcher` (line 1123) + `OnUpdateCameraSwitcher` → `Director` sets `_activeCameraIndex` (the main-cam switch works).
- `MultiCamera.cs` exists: `Initialize()` adds a disabled Camera; `Setup(depth, colorBuffer, depthBuffer)` exists and calls `SetTargetBuffers`. Mask transform plumbing (`OnPreCull`/`OnPostRender`) is from DereViewer.

**Missing (the entire compositing/output half):**
1. **No RenderTextures**: `MultiCamera.MakeRenderTexture()` not ported; `_framebufferCompositeTexture`/`_compositeTexture` declared but never allocated. `Setup()` is never called, so cameras have no target.
2. **The cameras are never enabled** — created with `enabled=false`, and nothing flips them on when `_isMultiCameraEnable` becomes true.
3. **`MultiCameraComposite` is a stub** — UmaViewer's `MultiCameraComposite.cs` contains only the `DivideLineType` enum. None of: `_transformParameter`/`_Transform`, `_fadeValue`, `_lineThickness/Color/AA`, `AfterRenderingCallback`, render-order, or the composite blit.
4. **No `MultiCameraFinalComposite`, no `MultiCameraInitializer`, no composite material/shaders** — `MultiCamera/MultiCameraComposite` / `MultiCameraFinalComposite` / `MultiCameraOneShotFade` shaders are not imported into the project.
5. **No `_Transform` panel-rect computation** (the layout from cameraNum/maskType).
6. So `_isMultiCameraEnable` is set but **consumed nowhere** — the split-screen never appears on screen.

## (4) Concrete, minimal URP-friendly recommendation

You do NOT need to port the game's RT+blit composite pipeline to get split-screen on screen. URP **`Camera.rect` viewport stacking** is the practical equivalent and is far simpler. Two paths:

**Path A — minimal (viewport-Rect stacking, recommended first):**
Drive the panel rects from the same `_Transform` math the game's vertex shader uses (`scale = _Transform.xy`, `offset = _Transform.zw`), but feed them to `camera.rect` instead of a blit. In `AlterUpdate_MultiCameraPosition`, after computing pos/lookAt/fov, when `liveTimelineKeyMultiCameraPositionData.enableMultiCamera`:
1. Compute a panel `Rect` for slot `i`. The game derives it from `cameraNum` + `maskType`; for a first pass hardcode a layout table keyed by `cameraNum` (e.g. 2 → left/right `(0,0,0.5,1)`,`(0.5,0,0.5,1)`; 3 → the 1083 main+2-inset; 4 → quadrants). Expose it as `_Transform` (xy=size, zw=pos) so it stays portable to Path B later.
2. `cam.rect = panelRect;`
3. `cam.enabled = true;` `cam.depth = mainCamera.depth + 1 + i;` (so panels draw over the main live cam)
4. `cam.clearFlags = CameraClearFlags.Depth;` (the existing `MultiCamera.Setup` already chose `Depth` — keep it so the main live frame shows through, OR `SolidColor` per panel if you want hard borders).
5. Match grade: copy the live volume/URP renderer settings onto these cameras (or add them to the same URP camera stack) so bloom/DOF match.
When the current key has `enableMultiCamera == false` (or no multicam pos keys are active), set every `_multiCamera[i].GetCamera().enabled = false` and restore the main camera to full-frame. Add this disable pass at the top of `AlterUpdate_MultiCamera` (reset `_isMultiCameraEnable = false` each frame — it's already reset in `AlterUpdate` setup at line 327, verify it re-arms per frame, currently it's only set true and never re-set false inside the per-frame multicam loop).
- Divider line: draw it as a thin UI/quad overlay using `_lineColor`/`_lineThickness`/`_lineAntialiasing` from the pos key, or skip for v1.
- This gets the official `frame_2164`-style 3-panel inset composition rendering with ~30 lines, no new shaders.

**Path B — faithful (RT + composite blit), only if Path A's hard rect edges aren't enough):**
Port `MultiCamera.MakeRenderTexture` (allocate `_compositeTexture` per camera at screen res), call `Setup()` so each cam renders to its RT, import the three `MultiCamera/*` shaders, port `MultiCameraComposite.AfterRenderingCallback` as a URP `ScriptableRendererFeature`/`Blit` that draws each camera's RT through the composite material with `_Transform = _transformParameter`, `_FadeValue`, `_LineThickness/Color/Antialiasing`, in render order. This gives the authentic animated wipes, fade cross-dissolves (`fadeTime` 0.05, `FadeType`), and the rotatable `sincos` divide mask (`maskRoll`/`MaskCentralAngle`). Match the existing `LiveBloomRenderFeature` pattern (already a custom URP feature in this repo) for the blit feature.

**Recommendation:** Implement **Path A** now (camera.rect + enable + per-frame disable, layout table by `cameraNum`). The driving channels are already ported and correct, so this is purely wiring the consumer. Promote to Path B only if the producers later need the animated divide-line / fade-mask cosmetics.

**Key files** — decoded: `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\Live\MultiCameraComposite.cs`, `…\_work\MultiCameraComposite.bodies.txt` (AfterRenderingCallback @0x49A6440), `…\Live\MultiCamera.cs` (+ `_work\MultiCamera.bodies.txt`), `…\LiveTimeline\LiveTimelineKeyMultiCameraPositionData.cs`, `…\LiveTimelineMultiCameraSettings.cs`, `…\_assets\shaders_disasm\MultiCamera__MultiCameraComposite.dxasm.txt` (the `_Transform` UV-rect proof), `…\_assets\shaders\MultiCamera__MultiCameraComposite.shaderlab`. UmaViewer: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Director.cs` (InitializeMultiCamera:578, switcher:318), `…\MultiCamera.cs`, `…\MultiCameraComposite.cs` (stub), `…\Cutt\LiveTimelineControl.cs` (AlterUpdate_MultiCamera:1647, Position:1527, LookAt:1624, CameraSwitcher:1123, SetMultiCamera:1491).
