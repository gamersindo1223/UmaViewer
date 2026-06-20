I have confirmed all the key facts I need. Critical findings:

1. **`_isMultiCameraEnable` IS reset per-frame** — line 327 in `AlterUpdate(liveTime)`, which runs before `AlterLateUpdate` (line 353 calls `AlterUpdate_MultiCamera`). So the per-frame re-arm the report flagged as "verify" is actually fine.
2. **`MultiCamera.Initialize()` already creates a disabled Camera at depth -3** — nothing enables it or sets a rect.
3. **The hide-filter pattern** (StageController lines 136-153) is exactly the un-hide special-case spot to mirror for lasers.
4. **`MultiCameraComposite.cs` exists** as a near-stub.
5. **No laser/washlight channel files exist** in UmaViewer (Grep only hit BlinkLight/UVScroll references, no Laser/WashLight C#).

I have everything needed to write the consolidated plan.

---

# UmaViewer Port Plan — Diagonal Wash-Light Beams + MultiCamera Split-Screen

Both are real, faithfully-driving-but-not-rendering subsystems. Below is the minimal implementation-ready path for each, with exact UmaViewer integration points (verified against the current source) and a post-implementation in-engine risk checklist.

═══════════════════════════════════════════════════════════════
## 1. BEAMS (the green diagonal wash-light streaks)
═══════════════════════════════════════════════════════════════

### Decision: probe FIRST, then branch. It is conditionally a timeline-channel port.

Per CLAUDE.md the loaded live10129 scene has **0 `StageBeamLight`/`Laser` renderers** — meaning the beam GEOMETRY (the game's per-ray prefab with `RayController` children + `StageBeamLight` material) is almost certainly not in the bundles. The timeline LOGIC is fully decoded and portable, but logic with no geometry renders nothing. So the very first action is an in-engine probe, not code:

**STEP 0 — Probe (do this before writing any channel):** in `Director.InitializeLive`/`StageController.InitializeStage`, log whether `worksheet.laserList` (ch 45) and `worksheet.WashLightList` (ch 44) deserialize any groups for song 1083, and whether any stage object/material named `*laser*`/`*beam*`/`*wash*` (or shader `Gallop/3D/Live/Stage/StageBeamLight`/`Laser`) loaded from the bundle. This mirrors the UVScrollLight/spotlight3d probes already done. The result picks the branch:

---

### BRANCH A — laser groups + a beam prefab/material DO load → **timeline-channel port** (preferred, all authentic)

Mirror the already-shipped UVScrollLight port exactly (it is the closest precedent in the repo).

**Channel name + key fields (authentic, from decoded):**
- Worksheet field: **`laserList`** : `List<LiveTimelineLaserData>` — add to `LiveTimelineWorkSheet.cs` (sits beside the existing `WashLightList`/`spotlight3dList` fields).
- Channel enum: **`LiveTimelineKeyDataType.Laser = 45`** (add to `LiveTimelineDefine.cs`; also `WashLight = 44` for branch C).
- Group container `LiveTimelineLaserData`: `keys`, **`_objectIndex`**, **`_materialIndex`** (which stage emitter object + material the group binds).
- Key `LiveTimelineKeyLaserData` (extends `LiveTimelineKeyWithInterpolate`): `objectPosition`, `objectRotate`, `objectScale` (emitter TRS); `formation` (`LaserFormation`: Off/One/Linear_2..5/Circle_2..5/LightOnly); `rotate`; `degRootYaw`; `degLaserPitch`; `posInterval`; `blink`(`LaserBlink`)+`blinkPeriod`; `RaycastDistance`(=5.0). Attribute bits: `ENABLE_RENDER=0x10000`, `ENABLE_RAYCAST=0x20000`, `DISABLE_ROOT_LIGHT=0x40000`.

**New files (mirror the UVScrollLight set under the same folders):**
- `Cutt/LiveTimelineDataList/LiveTimelineKeyLaserData.cs` + `…DataList.cs` + group `LiveTimelineLaserData.cs`
- `Cutt/UpdateInfo/LaserUpdateInfo.cs`
- `Lighting/LaserController.cs` + `Lighting/RayController.cs` — translate from the decompiled bodies in `decoded_windows\_work\LaserController.bodies.txt` (all 7 methods: `Initialize`, `Setup`, `AlterUpdate`/`AlterLateUpdate`, `UpdateInfo`, `UpdateBlink`, formation aim). `RayController` geometry/raycast bodies are [signature]-only in the dump (RVAs given) — pull/reconstruct: each ray = one renderer+material aimed by `_dirForward`/`_dirRight` basis, spaced by `posInterval`, blink via a 256-entry `_randomBlinkArray`.

**Integration points (exact):**
- `LiveTimelineControl.cs` → add `AlterUpdate_Laser(workSheet, _currentFrame)` to the `AlterLateUpdate` dispatch list (right after `AlterUpdate_UVScrollLight` at **line 356**). Grouped dispatch mirroring `AlterUpdate_UVScrollLight`/`AlterUpdate_BlinkLight`; invoke `OnUpdateLaser` → `StageController.UpdateLaser` → `_laserControllerArray[updateInfo.Id].Apply(updateInfo)`.
- `StageController.cs` → add a lazy `SetupLaser`/`TickLasers` pair (mirror the existing UVScroll lazy-Setup + `TickUVScrollLights`), and route `_objectIndex`/`_materialIndex` to the loaded `_laserObjects[]`/`_laserMaterials[]`.
- `StageController.InitializeStage` (the hide filter at **lines 140–153**) → add a `laser`/`beam` **un-hide special-case** in the exact spot the `uv_light`/`uv_neon` case sits (line 140), so the beam objects aren't deactivated by the `name.Contains("light")` filter.
- Drive only **`_MulColor0`** (green tint), **`_ColorPower`** (on/off + pulse), **`_AppTime`** (noise scroll) on the instanced beam material — UmaViewer already renders the real compiled `StageBeamLight` shader, so no shader port is needed if the material exists.

---

### BRANCH B — NO laser groups / no beam prefab authored (LIKELY, given "0 beam renderers") → **procedural beam-cone reconstruction**

This is missing CONTENT, not a hidden object. You synthesize the beams. There is no authentic placement data, so treat as a reconstruction (flag every value 🔧).

**Geometry — build a tapered quad strip per beam (NOT a closed cone mesh; the game uses flat ray quads):**
- Per beam: a long camera-facing quad (billboard) `RaycastDistance`(~5) units long, narrow→slightly-wider taper, UV.Y = 0 at the emitter → 1 at the tip (the `StageBeamLight` shader keys all its decay/center math off UV0.Y).
- Place/aim from the **existing wash-light fixtures** if any loaded (re-use their transforms as emitters); otherwise hand-place a small rig at the authentic stage-light positions and aim diagonally. Orient each frame to face `MainCameraTransform` (the game's `AlterLateUpdate` does this camera-facing).
- Spawn under the stage root in `StageController.InitializeStage`, behind the existing spotlight-rig spawn (line 192–195) is the natural home.

**StageBeamLight material setup (use the real shader if present; else replicate additive look):**
- Shader `Gallop/3D/Live/Stage/StageBeamLight`, Transparent, `ZWrite Off`, `Cull Off`, **additive `One/One`**.
- Set: `_MulColor0` = green tint (🔧, e.g. ~(0.2,1.0,0.4)); `_ColorPower` driven 0↔1 for pulse; `_CornDecaySharp`=2, `_CornDecayStartUV0Y`=0, `_CornDecayLengthUV0Y`=1 (length-axis falloff); `_CenterBrightLevel`=3, `_CenterBrightThreshold`=0.03, `_CenterBrightPow`=3 (hot core); `_NoiseSpeedU/V`=1 + feed `_AppTime` for flicker. These are the **real .shaderlab defaults** (the `_assets\shaders` block); the SHADERS.md `[0,0,0,0]` is a serialized-override artifact, not the default — use the shaderlab values.
- **No DXBC disasm exists** for StageBeamLight, so the exact fragment math is inferred from property names only. If the compiled shader is NOT in the project, write a simple additive URP unlit replica (UV.Y decay × center-bright core × scrolling-noise × `_MulColor0` × `_ColorPower`).

**Recommendation:** Run STEP 0. If no laser groups → consider Branch B only if the green diagonals are visually important; otherwise the cheaper authentic win is **Branch C**: port the **WashLight channel (ch 44, `WashLightList`)** if it deserializes — `WashLightController` (decoded, 10 bodies incl. `UpdateFloorProjection`) gives authentic moving floor light-pools (a procedural floor-projection quad raycast onto the stage floor). That is real authored data, unlike the synthesized beams.

### BEAM RISK LIST (verify in-engine after implementing)
- **Probe result is the gate:** does `laserList` (and `WashLightList`) actually deserialize ≥1 group for song 1083? Log group/key counts. If 0 → Branch A is impossible; don't write the channel.
- Does any `StageBeamLight`/`Laser` material + a per-ray mesh actually load from the live10129 bundles? (If not, even Branch A needs synthesized geometry.)
- Branch B: confirm additive `One/One` blend doesn't compound with **LiveBloom** into a full-frame wash (the project already fought this — check `washFrac`/blowout the way the bloom A/B did; keep `_ColorPower`/`_MulColor0` LDR).
- Beams must orient to **`CameraTimeline1`/`MainCameraTransform`**, NOT the inactive `Camera` object (documented capture trap).
- Verify the `laser`/`beam` un-hide case doesn't accidentally un-hide the undriven generic `light` objects the filter intentionally hides (foot/wash/spot).
- If using the real compiled shader: confirm `_AppTime` is actually fed (noise frozen otherwise) and the material is the **instanced** copy, not the shared bundle material.

═══════════════════════════════════════════════════════════════
## 2. MULTICAMERA SPLIT-SCREEN
═══════════════════════════════════════════════════════════════

### Decision: pure CONSUMER wiring — the driving half is already ported and correct. Use `camera.rect` viewport stacking (URP-friendly, ~30 lines). Do NOT port the RT+blit composite pipeline for v1.

**What already works (verified):** `Director.InitializeMultiCamera` (Director.cs:578) spawns `cameraNum` `MultiCamera_{i}` objects each with a disabled `Camera` at depth -3 (`MultiCamera.Initialize`, MultiCamera.cs:57). `LiveTimelineControl.AlterUpdate_MultiCameraPosition` (line 1527) and `…LookAt` (1624) correctly drive each cached camera's position/lookAt/fov/near/far/roll/mask and set `_isMultiCameraEnable = true` when the current pos key has `enableMultiCamera`. `_isMultiCameraEnable` **is** reset per-frame — confirmed at **line 327** in `AlterUpdate(liveTime)`, which runs before `AlterLateUpdate`→`AlterUpdate_MultiCamera` (line 353). So the report's "verify it re-arms" concern is resolved: it does.

**What's missing:** nobody enables the cameras, gives them a viewport rect, or disables them when multicam turns off. `_isMultiCameraEnable` is consumed nowhere for output.

### Exact approach — `camera.rect` viewport, no new shaders/RTs

**Detect active:** a panel is live when the current `multiCameraPosKeys[i]` key has **`enableMultiCamera == true`** (this is the per-frame split-screen enable; it is NOT the `cameraSwitcherKeys` main-cam switch — those are separate). Panel COUNT = `data.multiCameraSettings.cameraNum`.

**Panel rect math (portable, matches the game's shader):** the game's composite vertex shader does `uv = uv*_Transform.xy + _Transform.zw`, i.e. **`_Transform.xy` = panel size, `_Transform.zw` = panel offset** in 0..1 screen space. The explicit rect is NOT serialized on the pos key — it's derived at runtime from slot index + `cameraNum` + `maskType`. For v1, drive `camera.rect` from a layout table keyed by `cameraNum` (store as a `Vector4 _transform` = (size.x,size.y,pos.x,pos.y) so it stays portable to a future faithful blit):
- `cameraNum==2` → `(0,0,0.5,1)`, `(0.5,0,0.5,1)`
- `cameraNum==3` → main full or large + 2 insets (the official `frame_2164` composition)
- `cameraNum==4` → quadrants
- `camera.rect = new Rect(_transform.z, _transform.w, _transform.x, _transform.y)`.

**Integration point — `AlterUpdate_MultiCameraPosition` (LiveTimelineControl.cs, inside the `if (enableMultiCamera)` block at line 1553), after the existing pos/fov/roll assignment (~line 1597):**
```
Camera cam = _multiCameraCache[i].camera;
cam.rect    = PanelRect(i, cameraNum);        // layout table
cam.enabled = true;
cam.depth   = mainCamera.depth + 1 + i;        // panels draw over the main live cam
cam.clearFlags = CameraClearFlags.Depth;       // MultiCamera.Setup already chose Depth — keep (main frame shows through); SolidColor for hard borders
// copy live URP camera data (bloom/DOF volume + renderer) onto cam so grade matches
```
Drop the `MultiCamera.Setup()` RT path entirely for v1 (don't call `SetTargetBuffers` — leave the camera rendering to the backbuffer with a rect).

**Disable pass (the critical missing half) — in `AlterUpdate_MultiCamera` (line 1647), AFTER `AlterUpdate_MultiCameraPosition`:** if `!_isMultiCameraEnable`, loop every `_multiCameraCache[i].camera.enabled = false` and `.rect = full (0,0,1,1)`. Because `_isMultiCameraEnable` is freshly reset each frame (line 327) and only set true when a pos key enables it, this cleanly hides panels whenever multicam is off. (Also reset rect to full on the disabled cameras so a later non-multicam enable doesn't inherit a stale viewport.)

**Divider line / mask (`_lineColor`/`_lineThickness`/`_lineAntialiasing`/`maskRoll`/`maskType` from the pos key): SKIP for v1** (hard rect edges). These need the faithful blit path.

### Path B (faithful, only if hard edges/animated wipes are later required)
Port `MultiCamera.MakeRenderTexture` (allocate `_compositeTexture` per cam at screen res), call `Setup()` so each cam renders to its RT, import the 3 `MultiCamera/*` shaders (`MultiCameraComposite`/`FinalComposite`/`OneShotFade` — none are in the project), and port `MultiCameraComposite.AfterRenderingCallback` (decoded, `_work\MultiCameraComposite.bodies.txt` @0x49A6440) as a URP `ScriptableRendererFeature` blit driving `_Transform`=`_transformParameter`, `_FadeValue`, `_LineThickness/Color/Antialiasing` in render order. **Mirror the existing `LiveBloomRenderFeature`** (already a custom URP feature in this repo) for the blit. This adds the animated `sincos` divide mask + `fadeTime`(0.05) cross-dissolves. UmaViewer's `MultiCameraComposite.cs` is currently a near-stub (only the `DivideLineType` enum) — it would need the full field set + callback.

### MULTICAMERA RISK LIST (verify in-engine after implementing)
- **Does song 1083 actually trigger it?** The 2 `multiCameraPosKeys` exist, but confirm at least one key has `enableMultiCamera == true` at some frame — if none do, the split never shows (it may be authored but never enabled in this song). Log the frame range where `_isMultiCameraEnable` goes true.
- `cameraNum` value: confirm what `multiCameraSettings.cameraNum` is for 1083 (the layout table must cover it; default fallback if unmapped).
- **Grade parity:** panels must get the same bloom/DOF/grade as the main live cam — with `camera.rect` they render to the same backbuffer but a per-camera URP volume/renderer may differ; verify the panels aren't ungraded/over-bright.
- **Depth/clear ordering:** with `clearFlags=Depth`, confirm the main live cam renders first (lower depth) and panels overlay correctly without clearing the whole frame; watch for the panel clearing the main frame (use a higher depth, not SolidColor full-screen).
- The cameras are `MultiCamera_{i}` (depth was -3) — confirm raising depth above the main cam doesn't fight the `_activeCameraIndex` main-camera switcher (`UpdateMainCamera`, Director.cs:597).
- Confirm capture is of **`CameraTimeline1`/`MainCameraTransform`** output (the real live frame) so the panels are actually visible in the screenshot, not the inactive `Camera` object.
- Reset-rect-on-disable: verify a multicam→single transition restores full-frame (no leftover viewport) on the multicam cameras AND that the main cam was never given a partial rect.

═══════════════════════════════════════════════════════════════
### Shared notes
- Both are **producer-complete / consumer-missing**: MultiCamera's drivers are fully ported (just wire the consumer); Beams' channel logic is decoded but needs an in-engine probe first to know if geometry exists (Branch A) or must be synthesized (Branch B).
- The `StageController.InitializeStage` hide-filter (lines 140–153) is the established un-hide pattern for any new stage-light channel.
- Watch the LiveBloom interaction on anything additive (beams) — the project has repeatedly hit full-frame wash; keep tints LDR and re-run the bloom A/B wash check.

**Key UmaViewer files:** `Assets\Scripts\umamusume\Gallop\Live\Director.cs` (InitializeMultiCamera:578), `…\Cutt\LiveTimelineControl.cs` (AlterUpdate_MultiCamera:1647 / Position:1527 / `_isMultiCameraEnable` reset:327 / dispatch list:353–356), `…\MultiCamera.cs` (Initialize:57, Setup:68), `…\MultiCameraComposite.cs` (stub), `…\StageController.cs` (InitializeStage hide-filter:140–153, spotlight spawn:192), `…\Cutt\LiveTimelineWorkSheet.cs` (worksheet fields), `…\Cutt\LiveTimelineDefine.cs` (channel enum). **Decoded refs:** `decoded_windows\_work\LaserController.bodies.txt`, `…\Lighting\WashLightController.cs`, `…\Live\MultiCameraComposite.cs` + `_work\MultiCameraComposite.bodies.txt`, `…\_assets\shaders\MultiCamera__MultiCameraComposite.shaderlab` + `_assets\shaders_disasm\MultiCamera__MultiCameraComposite.dxasm.txt`, `…\_assets\shaders\*StageBeamLight*.shaderlab`.
