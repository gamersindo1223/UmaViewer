I now have everything needed. Note: the `formations` referenced in StageController (`group.formations` at +496) and `SourceIndex/TargetIndex` (formation +40/+44) don't appear directly in the `LiveTimelineLaserData` field map (which exposes `_objectIndex`/`_materialIndex` at 0x28/0x2C) — the SourceData class at Common/SourceData.cs has the matching get_TargetIndex pattern. The wiring is clear enough for the deliverable. Let me compile the findings.

---

# STAGE BEAM / LASER / WASH-LIGHT SUBSYSTEM — Research Findings

## File inventory (all under `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\`)

**Laser timeline channel (LiveTimeline\):**
- `LaserUpdateInfo.cs` — **[signature]** struct (per-frame info passed to controller)
- `LaserFormation.cs` — **[decompiled enum]** (Off/One/Linear_2..5/LightOnly/Circle_2..5)
- `LaserBlink.cs` — **[decompiled enum]** (None/All/Random/Ascending/Descending On/Off/Max)
- `LaserUpdateInfoDelegate.cs` — **[signature]** delegate
- `LiveTimelineKeyLaserData.cs` — **[decompiled]** (the key class, dataType=45)
- `LiveTimelineLaserData.cs` — **[decompiled]** (group container)
- `LiveTimelineKeyLaserDataList.cs` (referenced, list type)

**Laser controllers:**
- `Lighting\LaserController.cs` — **[signature]** (the runtime rig; bodies fully present in `_work\LaserController.bodies.txt` as **[decompiled]** Hex-Rays for all 7 methods)
- `Common\LaserController.cs` — **[decompiled]** (a tiny unrelated `Global.LaserController` holding `LASER_RAY_COUNT_DIC` only)
- `Common\RayController.cs` (`Global.RayController`) — **[signature]** accessors decompiled, the geometry/raycast method bodies are [signature] only (RVAs given)

**Wash-light channel + controller (the actual diagonal-wash candidate):**
- `Lighting\WashLightController.cs` — **[decompiled]** (10 of 69 method bodies, including the core projection logic)
- `LiveTimeline\LiveTimelineKeyWashLightData.cs` — **[decompiled]** (dataType=44)
- `LiveTimeline\LiveTimelineWashLightData.cs` — **[decompiled]** group container
- `LiveTimeline\WashLightUpdateInfo.cs` / `WashLightUpdateInfoDelegate.cs` — [signature]

**Spotlight3d (separate, already known/deferred in CLAUDE.md):**
- `Lighting\Spotlight3dController.cs`, `LiveTimeline\LiveTimelineKeySpotlight3dData.cs` + DataList + `LiveTimelineSpotlight3dData.cs` + `Spotlight3dUpdateInfo.cs`/Delegate (dataType=76)

**No file matched `StageBeamLight`/`BeamLight`/`MovingLight` as a C# class** — "StageBeamLight" exists ONLY as a shader (3 variants). There is no dedicated `BeamLightController`; the beam geometry is driven by `LaserController` + `RayController`.

**No StageBeamLight disasm:** `_assets\shaders_disasm\` contains no `.dxasm.txt` files at all (Glob returned nothing) — fragment math is NOT available; only the `.shaderlab` property blocks exist.

---

## (1) Beam/laser timeline channel — EXACT names

- **Channel enum:** `LiveTimelineKeyDataType.Laser = 45` (and `WashLight = 44`, `Spotlight3d = 76`).
- **Worksheet field:** `LiveTimelineWorkSheet.laserList` (type `List<LiveTimelineLaserData>`, offset 0x1F0). The wash channel is `WashLightList` (0x1E8); spotlight is `spotlight3dList` (0x2C8).
- **Group container:** `LiveTimelineLaserData` — fields `keys` (LiveTimelineKeyLaserDataList @0x20), **`_objectIndex` (0x28)**, **`_materialIndex` (0x2C)**. These select which stage laser-emitter object + material the group binds to.
- **Key-data class:** `LiveTimelineKeyLaserData` (dataType 45), inherits `LiveTimelineKeyWithInterpolate`. Fields:
  - `objectPosition` (Vector3, 0x30), `objectRotate` (0x3C), `objectScale` (0x48) — emitter local transform
  - `formation` (`LaserFormation`, 0x54) — beam count/layout
  - `rotate` (Vector3, 0x58) — per-beam rotate
  - `degRootYaw` (float, 0x64) — root yaw sweep
  - `degLaserPitch` (float, 0x68) — beam pitch
  - `posInterval` (float, 0x6C) — spacing between beams
  - `blink` (`LaserBlink`, 0x70) + `blinkPeriod` (0x74) — strobe pattern
  - `RaycastDistance` (float, 0x78, default 5.0)
  - Attribute bits: `ATTR_ENABLE_RENDER=0x10000`, `ATTR_ENABLE_RAYCAST=0x20000`, `ATTR_DISABLE_ROOT_LIGHT=0x40000`
- **Dispatcher:** `LiveTimelineControl.AlterUpdate_Laser` (RVA 0x49F2D60) → invokes `OnUpdateLaser` (`LaserUpdateInfoDelegate` @0x898) → `StageController.UpdateLaser` → routes by `updateInfo.Id` into `_laserControllerArray[index].Apply(updateInfo)` (= `LaserController.UpdateInfo`, RVA 0x4993540).

## (2) Controller / geometry approach the game uses

The game does **NOT** build a procedural cone mesh for lasers. It uses a **prefab + per-beam billboard renderers**:

- `StageController.SetupLaserObject(timeline)` (RVA 0x49BFE20) iterates `liveTimelineData.laserDataList`. For each group it walks `group.formations`; each formation has `SourceIndex`(+40)/`TargetIndex`(+44) selecting from `_laserObjects[]` (the spawned laser prefabs, 0xA0) and `_laserMaterials[]` (0xB0). It constructs a `LaserController` per formation via `controller.Setup(_laserObjects[src], stageTransform, laserRoot, _laserMaterials[dst])`.
- `LaserController.Initialize` (RVA 0x4992C60, fully decompiled in `_work\LaserController.bodies.txt`): instantiates the laser **prefab** under the laser root, resolves a controller child + an array of **`RayController` children** (`_rayControllerArray` @0x38) and **root-light `Renderer[]`** (`_lightRendererArray` @0x40), assigns the passed `material` to each ray, and builds a `_randomBlinkArray` (256 entries seeded by `Random.Range(0,2)`).
- Each beam = one `RayController` (`Common\RayController.cs`): holds a single `Renderer` + `Material`, a `_rotate`, `_dirForward`/`_dirRight` basis, `_distLevel`. Its `UpdateFormation(formation, index)`, `UpdatePitch(degPitch)`, `UpdatePositionInterval`, `UpdateRenderEnabled`, and `Raycast(...)` methods aim/space/toggle the beam. So **geometry = a pre-authored mesh in the prefab (a long quad/cone strip), one per ray, oriented by the RayController** — material-driven, not generated. `LaserController.AlterUpdate`/`AlterLateUpdate` (0x49928E0/0x49925D0) advance the blink phase and face the target camera; `UpdateBlink` (0x49932B0) implements the 7 blink patterns (All toggles, Random samples `_randomBlinkArray`, Ascending/Descending walk a counter `_blinkCount`).
- **Material/shader:** the laser-beam material is `Gallop/3D/Live/Stage/StageBeamLight` (or `…Cutoff`/`…Fadeout`). (There is also a separate plain `Gallop/3D/Live/Stage/Laser` shader.) Note: laser materials come from the stage prefab's `_laserMaterials[]`, not hardcoded.

**The WASH light is a different mechanism** (this is most likely the "diagonal green wash" the user wants): `WashLightController` (MonoBehaviour) builds a **procedural floor-projection quad mesh** that it raycasts from the fixture down onto the stage floor (`UpdateFloorProjection` — projects 4 corner rays onto a floor `Plane`, writes world hit verts back into the mesh, fades by edge + height) plus an optional **camera-facing projection** (`UpdateCameraProjection` — clips to the near frustum plane, dims by `dot(beamForward, toCamera)` vs `cos(borderAngle)`). It is a light-cookie *projection onto the floor*, NOT a visible volumetric beam cone. Key fields: `_projectionSide` (0.1 default), `_distance`, edge fade-out start/end (forward/back/left/right), `_cameraProjectionColorPowerRateBorderAngle` (32°), `…RateMin` (0.5). Driven via `StageController.UpdateWashLight` → per-controller (by id) or broadcast.

## (3) StageBeamLight shader properties

All three variants share the same core block (from the `.shaderlab` + SHADERS.md). Transparent, `ZWrite Off`, `Cull Off`, queue Transparent, `Mirror=StageAdd` (additive). Defaults from the shaderlab:

| uniform | type | default |
|---|---|---|
| `_MainTex` | 2D | white |
| `_MulColor0` | Color | (1,1,1,1) — **primary beam tint (this is what the timeline drives, e.g. green)** |
| `_MulColor1` | Color | (1,1,1,1) — secondary/gradient tint |
| `_NoiseTex` | 2D | white |
| `_NoiseSpeedU` / `_NoiseSpeedV` | Float | 1.0 / 1.0 — scrolling noise (flicker/haze) |
| `_ColorPowerMultiply` | Float | 1.0 |
| `_CornDecaySharp` | Range(0.5,5) | 2.0 — cone edge falloff sharpness |
| `_CornDecayPow` | Range(0,5) | 1.0 |
| `_CornDecayStartUV0Y` | Range(0,1) | 0.0 — where along the beam length decay starts |
| `_CornDecayLengthUV0Y` | Range(0.0001,1) | 1.0 — length of the decay region |
| `_CornDecaySaturate` | Range(0.1,4) | 4.0 |
| `_CornDecayDelta` | Range(0,0.1) | 0.02 |
| `_CenterBrightThreshold` | Range(0.0001,0.2) | 0.03 — bright core width |
| `_CenterBrightPow` | Range(0,5) | 3.0 |
| `_CenterBrightLevel` | Range(0,10) | 3.0 — core brightness |
| `_CenterBrightNoiseOffRate` | Range(0,1) | 0.8 |
| `_CenterBrightNoiseOffPow` | Range(0,10) | 4.0 |
| `_CenterBrightSaturate` | Range(0.1,4) | 4.0 |
| `_CenterRiseThreshold` | Range(0.0001,0.2) | 0.03 |
| `_CenterRisePow` | Range(0,5) | 1.0 |
| `_CenterRiseVertex` | Range(0,0.3) | 0.03 |
| `_ColorPower` | Float | 1.0 — overall intensity (driven for on/off + pulse) |
| `_AppTime` | Float | 0.0 — app time fed in for noise animation |
| `_SrcBlend` / `_DstBlend` | Float (BlendMode) | 1.0 / 1.0 (One/One = additive) |

Variant extras: **`…Cutoff`** adds `_CutoffHeight` (Float). **`…Fadeout`** adds `_FadeoutHeightStart`, `_FadeoutHeightEnd`, `_FadeoutHeightLength`. (SHADERS.md lists defaults as `[0,0,0,0]` because it dumps the serialized material override, not the shaderlab default — the `.shaderlab` values above are the real declared defaults.) **No DXBC disasm exists**, so the exact fragment math (how `_CornDecay*` shapes the cone, how `_CenterBright*` builds the hot core) is inferable from the property names only: a length-axis (UV0.Y) decay ramp × a center-bright core × noise-scrolled flicker × `_MulColor0` × `_ColorPower`, additively blended.

## (4) Recommendation — how to render the green diagonal wash beams in URP

**The "green diagonal beams" are most likely the LASER channel (dataType 45), not WashLight.** WashLight is a floor-cookie projection (light pool on the ground), and Spotlight3d is already covered/deferred. The diagonal volumetric streaks are authored as the **Laser** rig using the `StageBeamLight` shader. Two things must both be true to show them, and per CLAUDE.md *neither* currently is (the project notes "NO `StageBeamLight`/`Laser` renderer exists in the loaded scene (0 found)" — the beam geometry is not instantiated).

What EXISTS vs what must be RECONSTRUCTED:

- **EXISTS (portable, all decoded):**
  - The full timeline channel: enum (45), worksheet field `laserList`, group `LiveTimelineLaserData` (`_objectIndex`/`_materialIndex`), key `LiveTimelineKeyLaserData` (formation/blink/yaw/pitch/posInterval/scale + attribute bits), and the `AlterUpdate_Laser`→`UpdateLaser` dispatch. This mirrors the already-ported BlinkLight/UVScrollLight pattern (a `LiveTimelineKeyLaserData`/`…DataList`/group + `LaserController` + worksheet field + `AlterUpdate_Laser`).
  - `LaserController` logic is **fully decompiled** in `_work\LaserController.bodies.txt` (formation aim, blink patterns, camera-facing) — directly translatable.
  - The `StageBeamLight` shader **property contract** (above) — UmaViewer already renders the game's real compiled shaders, so if a `mtl_*_beam`/`mtl_*_laser` material + the beam-strip mesh are present in the live10129 bundles, you only need to drive `_MulColor0` (the green tint), `_ColorPower` (on/off + pulse), and `_AppTime`.

- **MUST BE RECONSTRUCTED / VERIFIED (the blocker):**
  - **The beam GEOMETRY/prefab.** The game uses a pre-authored prefab (`LaserPrefabToken` in StageController) containing the per-ray quad/cone meshes + `RayController` children + the `StageBeamLight` material. The decoded tree does **not** ship that prefab, and CLAUDE.md confirms the loaded scene has 0 beam renderers. So you must first determine whether live10129's bundles actually contain a laser/beam prefab and `_laserObjects`/`_laserMaterials` (check whether `laserList` deserializes any groups for song 1083 — if the `.cutt` has no laser groups, the beams are simply not authored for this stage and would need to be synthesized, not "un-hidden"). The `RayController` geometry/raycast method bodies are also [signature]-only (RVAs given) and would need pulling.
  - **The shader fragment math** is unavailable (no disasm). If you must author the beam mesh yourself, reconstruct the cone as a long tapered quad strip and replicate the look from the property semantics (length-axis decay via `_CornDecay*`, hot center via `_CenterBright*`, additive One/One blend), since you cannot use the original HLSL.

**Concrete recommendation:** First run an in-engine probe to check whether `worksheet.laserList` deserializes any groups for song 1083 and whether a laser prefab/material loads from the live10129 bundles (same approach already used for UVScrollLight/spotlight3d).
- If **laser groups + prefab exist**: port the Laser channel exactly like UVScrollLight/BlinkLight (new `LiveTimelineKeyLaserData`/`…DataList`/group, `LaserController`+`RayController` from the decompiled bodies, worksheet `laserList`, `AlterUpdate_Laser`→`UpdateLaser`), add a `laser`/`beam` un-hide special-case to the StageController name filter, and drive `_MulColor0`/`_ColorPower`/`_AppTime`. This is a real timeline channel port, not a tweak.
- If **no laser groups are authored** for this stage (likely, given "0 beam renderers found"): the green diagonals are missing CONTENT, not a hidden object — they would have to be synthesized (procedural `StageBeamLight`-material beam strips placed/aimed by hand), which is a large reconstruction with no authentic placement data. In that case treat it the same as the deferred volumetric wash-light beams in CLAUDE.md, or drive the cheaper **WashLight** floor-projection channel (dataType 44) if `WashLightList` does deserialize, to at least get the authentic moving floor light pools.
