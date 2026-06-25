# Implementation Plan — Faithful MultiCamera Split-Screen Composite (UmaViewer, live10129 / song 1083)

> Self-contained handoff doc. The implementer has **no prior conversation context** — everything needed is here.
> Read this whole file before touching code.

---

## 0. NON-NEGOTIABLE RULES (read first)

1. **NEVER `git add` / `git commit` unless the user explicitly tells you to.** Make edits, leave the working
   tree dirty, report what changed. The user stages/commits themselves.
2. **No hardcoded / eyeballed values.** Source every number from the decoded game data (paths below). The ONE
   reconstruction unknown here (the `maskRoll→_Transform` mapping) must be tuned against the official reference
   frame, and any tuning constant must be a clearly-flagged `// 🔧 TUNING` field, not a magic literal.
3. **Shader `Pass` blocks: each `#pragma` on its OWN line.** The compact one-line
   `Pass { … HLSLPROGRAM #pragma … ENDHLSL }` form silently fails to compile → runtime "invalid pass index N".
4. **Editing a `.shader` does NOT trigger a C# domain reload** (only a shader recompile) → a running live
   SURVIVES a shader-only `refresh`. **Editing `.cs` DOES** reload the domain → the live drops + the Unity-MCP
   bridge disconnects for ~2 min. So: batch C# edits, compile once, then reload the live to verify.
5. **You cannot start a live programmatically.** `UmaViewerUI.DebugAutoLoadLive(musicId)` is fundamentally
   broken — its synthetic roster's characters AND the live cameras are destroyed by the `LoadLiveSceneAsync`
   scene transition (cascading NREs: ClearColorSetButtons → InitCharaMotionSequence → InitializeCamera). Do NOT
   sink time into guarding it. **The user must load song 1083 via the in-game UI** (Play → menu → Live mode →
   song 1083 → select chars → start). Ask them to do it + leave it running when you need to verify.

---

## 1. Context & Goal

UmaViewer is a Unity 2022.3 / URP app that re-renders Uma Musume concert "lives" for 1:1 fidelity with the real
game. Target: **stage `live10129` / song `1083`**. The MultiCamera **split-screen** (inset panels over the main
stage view) is AUTHORED by 1083 (`cameraNum=2`, ~24 `enableMultiCamera` keys spanning t≈12–98s) and the
position/look-at DRIVERS are already ported — but rendering is **GATED OFF** because the insets are **rolled
MASK wedges** (not axis-aligned rectangles), so a plain viewport-rect frames the wrong region.

**Goal:** port the game's `MultiCameraComposite` faithfully — render each inset camera to a RenderTexture, then
composite it through a **rolled wedge-mask + antialiased divider-line** shader over the main view, exactly as
the game does in `AfterRenderingCallback`.

---

## 2. Source-of-truth (decoded game reconstruction)

**Decoded Windows/Steam tree (matches our binary, use FIRST):**
`D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\`
- `Live\MultiCameraComposite.cs`, `Common\MultiCameraComposite.cs` — the composite MonoBehaviour (fields +
  method signatures). Field map: `_compositeTexture` (RenderTexture, 0x28), `_material[]` (0x30), `_lineType`
  (`DivideLineType`, 0x54), `_lineThickness` (0x58), `_lineColor` (Color, 0x5C), `_lineAntialiasing` (0x6C),
  `_transformParameter` (Vector4, 0x70), `_renderCamera` (0x80), `_isScreenDivide` (0x90).
- `Live\MultiCameraInitializer.cs` — per-inset init.
- `_assets\shaders\MultiCamera__MultiCameraComposite.shaderlab` — Properties: `_MainTex`, `_FadeValue`,
  `_LineThickness`, `_LineColor`, `_LineAntialiasing`, `_Transform` (Vector4). **2 passes** (Fade / Color).
- `_assets\shaders_disasm\MultiCamera__MultiCameraComposite.dxasm.txt` — the per-instruction DXBC (the mask math,
  decoded in §4).
- `_work\MultiCameraComposite.bodies.txt` — Hex-Rays bodies (already pulled; key facts in §4). NOTE
  `set_TransformParameter` (0x49A71C0) is a **trivial setter** (just stores the Vector4) — the mapping is in
  the CALLER, which is NOT in this file (see §5, the open unknown).
- Body-pull tool: `python D:\coding-essentials\apps\python\python3.12\python.exe <decoded>\_tools\get_body.py 0x<RVA>`.

**1083 authentic timeline values:**
`D:\coding-essentials\project\Il2cppDumperUmamusume\Android\decoded\MaybeUseful\extracted_1083\son1083_camera.full.json`
→ `multiCameraPosKeys` (2 groups). Per active key: `maskType` (10 mostly; also 0/1/4/5), `maskRoll`
(±14.68 / ±24.0 / ±148.8 °), `maskOffset` (x ≈ ±0.23, y ≈ 0), `MaskCentralAngle` (≈ 77.8°), `DivideLineType`
(Fade=0 / Color=1), `_lineColor` (warm ≈ (1.0, 0.55, 0.37) on most keys), `_lineThickness` (≈0.015),
`_lineAntialiasing` (≈0.1). Sample: frame 2128 → cam1 `maskType=10, maskRoll=-148.8, maskOffset=(0.23,0),
Color`; cam0 `maskType=5, maskRoll=14.68, maskOffset=(-0.11,0), Fade`.

**Official reference recording (ground truth for tuning):** `D:\ppap\frames\frame_NNNN.png` (8657 frames, 60fps).
Mapping: official `frame_N` ≈ UmaViewer `t = (N−24)/60`, i.e. UmaViewer frame `F` ↔ official `frame_(F+24)`. The
split-screen is clearly active at official **`frame_2164`** (UmaViewer F≈2140, t≈35.7s) — use it for A/B tuning.

---

## 3. Existing UmaViewer wiring to REUSE (do not re-invent)

`D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\`
- `Cutt\LiveTimelineControl.cs`:
  - `_multiCameraCache` (`CacheCamera[]`) — the cached inset cameras (already populated).
  - `AlterUpdate_MultiCamera` / `AlterUpdate_MultiCameraPosition` / `…LookAt` (~lines 1500–1690) — already drive
    each inset camera's **position + aim** from the keys, and set `_isMultiCameraEnable`. They already extract
    `maskOffset` / `maskRoll` / (and `maskType`) per key.
  - `EnableMultiCameraPanel(camera, index)` + `_enableMultiCameraSplit` (≈line 1654, currently `false`) +
    `DisableMultiCameraPanels()` — the gated v1 viewport-rect path. **This is what you replace.**
  - The `MultiCamera` objects in-scene are named `MultiCamera_0` / `MultiCamera_1` (`Gallop.Live.MultiCamera`),
    `depth=-3`, disabled by default; `mc.GetComponentInChildren<Camera>()` is the inset cam.
- `Cutt\LiveTimelineDataList\LiveTimelineKeyMultiCameraPositionData.cs` — key data; **mask fields already
  exist**: `maskType`, `maskRoll`, `maskOffset`, `MaskCentralAngle` (0xE0), the line fields, `DivideLineType`.
  (Verify the exact field names in this file; add any missing ones by mirroring the decoded key data.)
- `Director.cs` — `MainCameraTransform` (the live output camera `CameraTimeline1`), `ExitLive()` (where every
  live-scoped render feature is `Disable()`d — add the new one here too).
- **Render-feature pattern to MIRROR exactly:**
  `RenderPipeline\RadialBlurRenderFeature.cs` + `RadialBlur.shader`, and `TiltShiftRenderFeature.cs` +
  `TiltShift.shader`. Same skeleton: static `Active` + param fields, `Create()` (loads the shader, makes the
  material, makes the pass at `RenderPassEvent.BeforeRenderingPostProcessing` — for multicam use **AfterRendering**
  / a late event so it draws over the composed scene), `AddRenderPasses`/`SetupRenderPasses` (gate to
  `CameraType.Game` + `postProcessEnabled`, capture `renderer.cameraColorTargetHandle`), a `ScriptableRenderPass`
  whose `Execute` does `Blitter.BlitCameraTexture(...)`.
- **Renderer asset to register on:** `Assets\Resources\RenderPipeline\UMAUniversalRenderPipelineAsset_Renderer.asset`.
  Register via editor code (mirror how RadialBlur/TiltShift were added): `AssetDatabase.LoadAssetAtPath<
  ScriptableRendererData>(path)`, `ScriptableObject.CreateInstance<TheFeature>()`, set its `shader` SerializedField,
  `AssetDatabase.AddObjectToAsset`, append to the `m_RendererFeatures` SerializedProperty, call the internal
  `ScriptableRendererData.ValidateRendererFeatures()`, `SetDirty` + `SaveAssets`. **Do NOT call
  `AssetDatabase.Refresh()` afterwards** — it triggers a reload that unloads the live's asset bundles.

---

## 4. The decoded composite mechanism (what to reproduce)

### 4a. `AfterRenderingCallback` (RVA 0x49A6440, body in `_work\MultiCameraComposite.bodies.txt`)
Runs after the main scene render. For each inset, IF `_isInitialize && _fadeValue > 0`:
1. On the inset's command buffer, set the composite material's:
   - shader prop **343** (`_Transform`) = `_transformParameter` (the Vector4 at field 0x70). `SetVector`.
   - shader prop **344** (`_LineColor`) = `_lineColor`. `SetColor`.
   - (`_isScreenDivide` selects a keyword variant.)
2. Build the blit (full-screen) of `_compositeTexture` (the inset's rendered RT = `_MainTex`) using
   `_material[_lineType]` — i.e. **`_lineType` (Fade=0 / Color=1) selects the pass/material variant** — over the
   main framebuffer (under the UI). The inset camera is rendered to `_compositeTexture` first
   (`set targetTexture` + render), then this masked blit overlays it.

### 4b. The wedge-mask shader (from `MultiCamera__MultiCameraComposite.dxasm.txt`)
`_Transform` (= `_transformParameter`) is a **Vector4 `(tx, ty, z, w)`**:
- `tx, ty` (cb2[2].xy) = a UV offset added to the sample/centre.
- `z` (cb2[2].z) = wedge CENTRE angle, in **turns** (×2π → radians).
- `w` (cb2[2].w) = wedge HALF-angle, in turns.

**Vertex shader** outputs:
- `sampleUV = vertUV + (tx,ty)` — used to sample `_MainTex` (the inset RT).
- Two ROTATED coords from the centred UV `c = sampleUV − 0.5`:
  - `angle1 = (z + w)·2π`, `angle2 = (z − w)·2π`; `(s,co)=sincos(angle)`.
  - rotated coord = `( c.y·s − c.x·co , c.x·s + c.y·co ) + 0.5`.
  - Pass the **y component** of each rotation to the pixel shader as the two **signed half-plane distances**
    (`line1 = rot1.y`, `line2 = rot2.y`).

**Pixel shader** (`o0.xyz = sample _MainTex at sampleUV`; alpha = the mask):
- `half = _LineThickness·0.5 + 0.5`.
- inside wedge ⟺ `min(line1, line2) ≥ half` (i.e. on the correct side of BOTH lines) — gives the hard region.
- **AA divider line / feather:** ramp the alpha across `_LineThickness` using `_LineAntialiasing` near the line
  boundary (`d = min(line1,line2)`; `edge = saturate((d − (half−aa)) / aa)` style smoothstep).
- **RT-bounds clip:** `sampleUV` must be in `[0,1]` on both axes (`saturate`-equality test) — outside → alpha 0.
- `alpha = wedgeMask · rtBoundsMask · edgeAA · _FadeValue`.
- **Color pass (`_lineType==1`)** additionally draws the divider line itself in `_LineColor` along the boundary
  band; **Fade pass (`_lineType==0`)** just feathers the edge (no coloured line). Make two shader passes.

Reference HLSL skeleton (translate faithfully; verify against the dxasm line-by-line):
```hlsl
// vertex extras
float2 suv = IN.uv + _Transform.xy;
float2 c   = suv - 0.5;
float a1 = (_Transform.z + _Transform.w) * 6.2831853;
float a2 = (_Transform.z - _Transform.w) * 6.2831853;
float s1,co1; sincos(a1,s1,co1);  float s2,co2; sincos(a2,s2,co2);
OUT.sampleUV = suv;
OUT.line1 = (c.y*s1 - c.x*co1) + 0.5;   // pass .y of each rotation
OUT.line2 = (c.y*s2 - c.x*co2) + 0.5;
// fragment
half half_ = _LineThickness*0.5 + 0.5;
half d = min(IN.line1, IN.line2);
half wedge = step(half_, d);                                   // inside both half-planes
half aa    = smoothstep(half_-_LineAntialiasing, half_, d);    // feather
half inRT  = (IN.sampleUV.x>=0 && IN.sampleUV.x<=1 && IN.sampleUV.y>=0 && IN.sampleUV.y<=1) ? 1 : 0;
half alpha = wedge * aa * inRT * _FadeValue;                   // adjust per the dxasm
half3 col  = SAMPLE_TEXTURE2D_X(_MainTex, sampler_LinearClamp, IN.sampleUV).rgb;
// Color pass: blend the divider line in _LineColor near d==half_.
return half4(col, alpha);
```
**Composite over the main view via alpha** (the feature blits with this alpha; the main camera color is the
backdrop). Use a standard SrcAlpha/OneMinusSrcAlpha overlay, or do the blend in the composite blit.

---

## 5. THE ONE OPEN UNKNOWN — the `_transformParameter` mapping

`set_TransformParameter` is a trivial setter, so the CALLER builds the Vector4 from the key's `maskRoll /
maskOffset / MaskCentralAngle / maskType`. That caller body was NOT located in the decoded `_work` dump. Two
ways to resolve it, in order of preference:
1. **Find the caller in the decoded binary:** search the decoded `_work\*.bodies.txt` + `LiveTimeline*` /
   `MultiCamera*` bodies for where `set_TransformParameter` (or material prop 343 / `_Transform`) is fed; pull
   adjacent bodies with `get_body.py`. Look for `sincos` / `* 0.0027777` (1/360) / `MaskCentralAngle` usage.
2. **Reconstruct + TUNE (fallback):** start from
   `_transformParameter = (maskOffset.x, maskOffset.y, maskRoll/360, MaskCentralAngle/720)`
   — z = centre angle in turns, w = half of the central angle in turns — then **A/B against official
   `frame_2164`** and adjust the angle scale / sign / offset until the rolled inset matches. Expect 1–2 rounds.
   Flag the scale factors as `// 🔧 TUNING` statics so they're tweakable without recompiling the shader.

The `maskType` enum (0/1/4/5/10) likely selects preset wedge widths / configs; 1083 is mostly `maskType=10`.
If reconstruction can't reproduce a type, log it and handle the 1083-used types first.

---

## 6. Files to CREATE / MODIFY

**CREATE** (all under `Assets\Scripts\umamusume\Gallop\Live\RenderPipeline\` — `.meta` auto-generated):
- `MultiCameraComposite.shader` — `Hidden/Gallop/MultiCameraComposite`, 2 passes (Fade / Color) per §4b. Mirror
  the include/`Vert`/`Varyings`/`_BlitTexture` setup from `RadialBlur.shader` / `LiveBloom.shader`.
- `MultiCameraCompositeRenderFeature.cs` — mirror `RadialBlurRenderFeature.cs`. Static params: `Active`, and a
  small list/array of per-inset state `{ RenderTexture rt; Vector4 transform; int lineType; Color lineColor;
  float lineThickness, lineAntialiasing, fadeValue; }`. The pass renders nothing itself for the insets (the
  insets render to their RTs via their cameras); it just **blits each active inset RT, masked, over the camera
  color**. Register on the renderer asset (§3). `RenderPassEvent` = `AfterRenderingPostProcessing` (so it's over
  the final composed/graded/bloomed frame, under UI).

**MODIFY:**
- `Cutt\LiveTimelineControl.cs` — replace the `EnableMultiCameraPanel` viewport-rect body: when an inset is
  active, (a) ensure it renders to a per-inset `RenderTexture` (`camera.targetTexture = rt`, allocate at screen
  res, `camera.enabled = true`, depth below the main cam so it renders first), (b) push to the feature this
  frame: `transform = BuildTransform(key)`, `lineType`, `lineColor`, `lineThickness`, `lineAntialiasing`,
  `fadeValue`. Flip the gate (`_enableMultiCameraSplit = true`) ONLY once the composite works. Add a
  `BuildTransform(key)` helper implementing §5. Reuse `_multiCameraCache` + the existing position/aim drivers.
  In `DisableMultiCameraPanels` / when inactive: clear `targetTexture`, disable the inset cam, set feature
  `Active=false`.
- `Director.cs` — in `ExitLive()`, `MultiCameraCompositeRenderFeature.Disable()` + release the inset RTs.
- `LiveTimelineKeyMultiCameraPositionData.cs` — confirm/add the mask + line fields if any are missing.

---

## 7. Verification

- Compile clean (Unity-MCP `read_console`, filter `error CS`, expect 0). Confirm the shader loads with **2
  passes** (`Shader.Find("Hidden/Gallop/MultiCameraComposite").passCount == 2`).
- Ask the user to load song 1083 via the UI and leave it running (you cannot start it — §0.5).
- Drive via Unity-MCP `execute_code` on the PAUSED live (`EditorApplication.isPaused = true`; reflect the
  `LiveTimelineControl`, call `AlterUpdate(t)` + `AlterLateUpdate()`); render the real output camera
  `Director.MainCameraTransform`'s `Camera` (`CameraTimeline1`) to a RenderTexture → PNG. (Static seeks can land
  the camera slightly inconsistently — capture a few nearby frames.)
- Target frame: UmaViewer **F≈2140** (t≈35.7s) ↔ official **`D:\ppap\frames\frame_2164.png`**. Confirm the two
  rolled insets render the masked inset views with the divider line; A/B the wedge shape vs the official and
  tune `BuildTransform` (§5) until it matches.
- Live-scope everything: after `ExitLive`, the model viewer (non-live) must be unaffected.

---

## 8. Quick gotcha checklist
- [ ] Shader passes: `#pragma` on own lines (else "invalid pass index").
- [ ] Register the feature on the renderer asset WITHOUT `AssetDatabase.Refresh()` (unloads bundles).
- [ ] C# edit ⇒ domain reload ⇒ live drops + MCP down ~2 min; shader-only edit ⇒ live survives.
- [ ] Don't auto-start the live (DebugAutoLoadLive is broken) — user loads via UI.
- [ ] No magic numbers; the `_Transform` mapping is the only reconstruction — tune vs `frame_2164`, flag it 🔧.
- [ ] Never `git add`/`commit` unless told.
- [ ] Reference `CLAUDE.md` (repo root) + `not_working.md` for the broader fidelity state; the prior
      MultiCamera notes are under the "MultiCamera split-screen" sections of `CLAUDE.md`.
