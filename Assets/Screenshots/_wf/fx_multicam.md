This is the final clarifying piece. There are TWO different mask systems in the binary:

1. **Race mode** (`Gallop/3D/Race/MultiCamera/CameraMask`): a stencil-based mask MESH (uses `_StencilComp`/`_Stencil`/`_StencilOp`, Geometry-500 queue, opaque) — this is the DereViewer-style attach-mask-prefab approach the UmaViewer `MultiCamera.cs` was copied from.

2. **Live mode** (`MultiCamera/MultiCameraComposite`): an **analytic screen-space blit** — NO mask mesh, NO stencil. The mask shape is computed mathematically in the pixel shader from the `_Transform` Vector4. This is what the Live timeline (channel 56, our song 1083) actually uses.

I have fully decoded the analytic mask math from the DXBC. I have all the information needed for the deliverable.

---

# DELIVERABLE: Authentic Uma Musume Live Multi-Camera Split-Screen Composite

## Headline finding — there are TWO multicam mask systems; the Live one is NOT a mask mesh

Your UmaViewer `MultiCamera.cs` (the DereViewer-derived one with `_maskTransform`/`_maskRenderer`/`AttachMask`/`OnPreCull`) is a port of the **Race-mode** stencil-mesh system (`Gallop/3D/Race/MultiCamera/CameraMask` — uses `_StencilComp`/`_Stencil`/`_StencilOp`, a real mask MESH rendered into the stencil buffer). **The Live timeline does not use that.**

The **Live** system (channel 56 `MultiCameraPos`, what song 1083 uses) is `Gallop.Live.MultiCamera` + `Gallop.Live.MultiCameraComposite` and composites with an **analytic screen-space blit**: each MultiCamera renders to its own RT, then `MultiCameraComposite.AfterRenderingCallback` blits that RT to a shared composite texture through the `MultiCamera/MultiCameraComposite` shader, where the **mask shape is computed in the pixel shader from a single `_Transform` Vector4** — there is no mask mesh, no stencil, no prefab to load. This is decisive for your port: you do NOT need to reconstruct or load any mask-shape asset.

## How the composite actually works (decoded, authentic)

**Per-frame flow (`MultiCameraComposite.AfterRenderingCallback`, RVA 0x49A6440):**
1. The pass is registered as an `AfterRendering` render callback on the composite's `_renderCamera` (URP `RenderPipelineManager`-style hook). It runs only when `_isInitialize` (v5+32) is set and `_fadeValue` (v5+80) > 0.
2. It sets these material properties by shader-property-ID on `_material` (`sub_1845D9A90(N)` resolves the IDs):
   - `_FadeValue` (the per-key `fadeTime`-driven fade)
   - **`_Transform`** ← `_transformParameter` (field 0x70, from v5+112) — the Vector4 that carries the mask geometry
   - `_LineColor` ← (from v5+92 / field 0x5C)
   - `_LineThickness`, `_LineAntialiasing`
3. It computes the on-screen quad transform (handles orientation/aspect via `sub_1858829E0`/`sub_185883100` matrix math) and **blits the camera RT through `_material` onto the composite RT** (`sub_185873DD0` = the CommandBuffer Blit/DrawMesh-with-material call, args = src, dst, material, pass index `v5+84`).
4. After all per-camera composites, `MultiCameraFinalComposite` blits the combined composite RT to the screen (just a fade-modulated copy — its pixel shader is `sample × _FadeValue` on alpha, nothing else).

**`MultiCamera.Initialize` (RVA 0x37E9EE0)** creates N camera contents (one per `cameraNum`), each gets its own Camera + RenderTexture, sets culling layer 10 (`sub_1845763A0(10)`), and (when in portrait, `*(...+368)==2`) swaps in alternate composite materials. `InitializeCamera` (0x37E9270) just copies fov/clip from the main camera. No mask object is ever instantiated.

## The mask math (decoded from the DXBC pixel shader — this is the whole "shape")

The shape is a **rotated rectangle with an antialiased / colored divide-line border**, built analytically. From `MultiCamera__MultiCameraComposite.dxasm.txt`:

**Vertex shader** — transforms the quad to clip space (CB1 = object/MVP, CB0[76..79] = VP), then builds 3 UV sets from `_Transform` (CB2[0..3]):
- `o1.xy` = base UV: `v1.xy * _Transform.xy + _Transform.zw` (a **scale+offset of the screen UV** — this is where `maskOffset` and the inset scale live; `_Transform.xy` = scale, `.zw` = offset).
- `_Transform[3].y` (CB2[3].y) is tested `< 0` to optionally **flip V** (`1 - v`) — an orientation flag.
- `o1.zw` and `o2.xy` = the **same UV rotated by ±angle** about (0.5,0.5), where the angle = `(CB2[2].w ± CB2[2].z) * 2π`. So **`maskRoll`/`maskCentralAngle` are packed into `_Transform[2].zw`** and used to rotate two "edge" UV sets that define the slanted divide line. (`sincos` of `angle*6.283185`, rotate about center, re-bias +0.5.)

**Pixel shader (program 1, the Fade/`DivideLineType.Fade` variant):**
- `t = _LineThickness*0.5 + 0.5` (CB1[4].x = `_LineThickness`).
- Computes distance of the two rotated UV edges (`v1.w`, `v2.y`) to the line, takes `min`, and produces a **smooth 0..1 line-band alpha** via `(t - min)/t` clamped — this is the **antialiased divide line**.
- Multiplies by 4 box tests `uv.xy >= 0 && uv.xy <= 1` (the `ge ... and 0x3f800000` blocks) → **hard rectangular crop** of the inset to the masked region.
- Final `alpha = lineBand * insideRect * _FadeValue` (CB1[1].x = `_FadeValue`); `rgb = sample(_MainTex, uv)` with mip bias CB0[5].x.

**Program 2 (the Color variant, `DivideLineType.Color`)** is the same crop but, inside the line band, **draws `_LineColor` (CB1[5].xyz)** with a smoothstep falloff over `_LineAntialiasing` (CB1[6].x) on each side — i.e. a solid colored border between panels instead of a fade.

So: `_Transform` = `(scaleX, scaleY, offsetX, offsetY)` for the UV with the **roll/central-angle folded into a second cbuffer slot** the engine packs from `maskRoll`/`maskOffset`/`MaskCentralAngle`. The "mask shape" for the Live multicam is always **a rotatable, offsettable, antialiased rectangle split by a divide line** — there is no per-`maskType` mesh in the Live path. (The `LiveTimelineKeyMultiCameraPositionData.maskType` enum in the live key is the *Race* MaskType {Default, AutoPlayAgent, ExcludeLog} = 0/1/2 in the Common enum — it is NOT a shape selector for the Live composite; the Live shape comes entirely from `maskOffset`/`maskRoll`/`MaskCentralAngle`/`lineThickness`/`fov`.)

## Assets/shaders needed

- **Shaders (must be authored in URP HLSL — the compiled DXBC is unportable, but the logic above is fully decoded):**
  - `MultiCamera/MultiCameraComposite` — 2 pixel variants (Fade + Color divide-line). Props: `_MainTex`, `_FadeValue`, `_LineThickness`, `_LineColor`, `_LineAntialiasing`, `_Transform (Vector4)`. ZTest Off, ZWrite Off, Overlay queue.
  - `MultiCamera/MultiCameraFinalComposite` — trivial: `rgb = sample(_MainTex)`, `a = sample.a * _FadeValue`. (You can skip this and just Blit the final composite RT directly if you don't need the global fade.)
- **No mask meshes / no mask prefabs / no stencil setup needed for the Live path.** This is the key simplification — flag confirmed: **the mask shapes are computed, not loadable assets.** (If you ever do the Race split, that one DOES need a stencil mask mesh.)
- `cameraNum` comes from `LiveTimelineMultiCameraSettings.cameraNum` (UmaViewer already reads `data.multiCameraSettings.cameraNum`). Each of the `multiCameraPosKeys` channels (UmaViewer: `sheet.multiCameraPosKeys[i]`) is one inset camera.

## Minimal URP implementation plan

You already have the drivers wired (`AlterUpdate_MultiCameraPosition` at LiveTimelineControl.cs:1538 positions/aims/fovs each `_multiCamera[i]` and lerps `maskOffset`/`maskRoll`). The only missing piece is the **RT + masked-blit composite**, which the code itself flags at lines 1609-1644 (`_enableMultiCameraSplit = false`). Replace the `EnableMultiCameraPanel` viewport-rect placeholder with:

1. **Per inset camera → its own RT.** In `MultiCamera.Setup`, instead of `camera.rect`, give each `_multiCamera[i]._camera` a `targetTexture` (screen-sized or half-res `RenderTexture`, ARGB32, no MSAA), `clearFlags = SolidColor` transparent, `renderPostProcessing = true` so insets get bloom/DOF/grade. Enable the camera (it's currently force-disabled).

2. **A `ScriptableRendererFeature` (`MultiCameraCompositeFeature`)** that runs at `RenderPassEvent.AfterRenderingPostProcessing` on the MAIN live camera. In its pass, for each active inset i:
   - Build the `_Transform` Vector4 = `(insetScaleX, insetScaleY, offsetX, offsetY)` from `maskOffset` (and the inset's on-screen size). Set `_LineThickness`, `_LineColor`, `_LineAntialiasing`, `_FadeValue` from the lerped key values; set the roll angle (from `maskRoll`/`MaskCentralAngle`) into the second packed slot the shader rotates by.
   - `Blit(insetRT[i], cameraColorTarget, compositeMaterial, passIndex)` where passIndex selects Fade (0) vs Color (1) per `LineType`. Because the shader's box-crop + line-band already does the masking, this draws only the masked inset region over the main frame, with the antialiased / colored divide line — exactly the authentic look.

3. **Port the two shaders** to URP HLSL using the decoded math above (the rotated-UV + box-crop + smooth line-band in the pixel shader; the ±angle rotation about (0.5,0.5) in the vertex/UV setup). They are tiny (the disasm is ~30 ALU ops).

4. **Drive `_Transform`:** the engine packs `maskOffset` → `_Transform.zw`, the inset's normalized size → `_Transform.xy`, and `maskRoll`/`MaskCentralAngle` → the rotation slot. For a first pass you can derive the inset size/position from your existing `MultiCameraPanelRect` (the rect → scale+offset), then layer in `maskRoll` rotation. This keeps the panel placement you already tuned but renders it as a **rotatable masked inset with a proper divide line** instead of a raw axis-aligned viewport — which is precisely what fixes the "frames the wrong thing when rolled" problem noted at lines 1638-1642.

5. Flip `_enableMultiCameraSplit = true` once the feature is registered; gate the feature off in `ExitLive` like the bloom feature.

## Reference file paths
- Authentic bodies: `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\Live\MultiCamera.cs`, `Live\MultiCameraComposite.cs`, `Live\MultiCameraFinalComposite.cs`, `Live\MultiCameraInitializer.cs`, `Common\MaskType.cs`, `LiveTimeline\LiveTimelineKeyMultiCameraPositionData.cs`, `LiveTimeline\LiveTimelineMultiCameraSettings.cs`
- Decoded shader math: `_assets\shaders_disasm\MultiCamera__MultiCameraComposite.dxasm.txt` (the mask logic), `MultiCamera__MultiCameraFinalComposite.dxasm.txt`; shaderlab property lists in `_assets\shaders\MultiCamera__*.shaderlab`
- Race (stencil-mesh) variant for contrast: `_assets\shaders\Gallop__3D__Race__MultiCamera__CameraMask.shaderlab`
- UmaViewer side to edit: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\MultiCamera.cs`, `MultiCameraComposite.cs` (near-stub, only has the `DivideLineType` enum), and `Cutt\LiveTimelineControl.cs` (`AlterUpdate_MultiCameraPosition` :1538, `EnableMultiCameraPanel` :1646, gate `_enableMultiCameraSplit` :1644)

**Key RVAs (for pulling more bodies):** `MultiCameraComposite.AfterRenderingCallback` 0x49A6440 (the blit), `MultiCameraComposite.Initialize` 0x49A6950/0x49A69F0, `set_TransformParameter` 0x49A71C0, `MultiCamera.Initialize` 0x37E9EE0, `MultiCameraFinalComposite.AfterRenderingCallback` 0x49A71D0, `LiveTimelineKeyMultiCameraPositionData.ctor` 0x4A450A0.
