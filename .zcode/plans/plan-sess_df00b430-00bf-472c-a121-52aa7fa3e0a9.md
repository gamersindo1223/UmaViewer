## Fix the 6 reported live-stage defects (all decoded, none guessed)

### Verified root causes

| Report | Root cause |
|---|---|
| washlight all green | Port invents `_AddColor = palette × BulbSteadyGlow(1.3)` on wash **housings**. Measured live: `_AddColor = (0.454, 1.300, 0.229, 1.300)` = green. The game's `BlinkLightController.Update` has **no `_AddColor` path at all** (only `_BlinkLightColor`/`_MulColor0`/`_AppTime`); `_AddColor` is authored `(0,0,0)` on every `Stage/Default` material and driven by no channel. |
| object_001 all green | **Not object_001.** Bundle decode (UnityPy, `dat/RN/RNWOVCRZ…`) proves its mesh is healthy: UV0 u 0.251–0.999, v 0.002–0.960, 8541/9725 verts white. The earlier "collapsed UVs / black colours" reading was a float32-vs-half2 decode artifact. `object_001` contributes **0 pixels** at every beat. The green objects are the wash fixtures + `light000/001/002_stand_light_b_*_reflection`, driven by the same invented `_AddColor` path. |
| cyalume_r018_front cut off / teleports | `frameCount = 32` is a hardcoded guess. The atlas is **1024×1024 = 16 strips of 1024×64**; the prefab's authored `_animationFrameCount` is **16** and the mesh UV0 v-span is exactly **1/16**. With `/32` the sampled window is half a frame and straddles two strips → the horizontal cut. Also the offset sign is inverted (port `+frame/N`, game `1 − frame/N`) and the rate is wrong (`t*30` vs game `elapsed*60/40*PlaySpeed*N`). |
| Chara_1038 teleports to y 29.6 | Authored key at **frame 778 has `Position = (0, 29.6, 0)`**, `interpolateType = None` → the port snaps to it raw. The game gates this through `isEnabledOffset` + `offsetMaxPosition` (threshold 158, ramp ×0.03125, /−28) which the port declares but **never reads**. No parent object involved (`ParentObjectName` empty on all 936 keys). |
| 2 camera left/right panels missing | **Not a bug at t=12.751.** Authored data enables only group 0 at frames 714–787; group 1's first enabled key is frame 778. One panel is correct there. Real gap: `fadeTime` ignored (`fadeValue` hardcoded 1.0) and `multiCameraLayerKeys` dropped. |
| blur/bloom too much | **Bloom contributes exactly zero** at t=12.751 (frame peaks ~0.78 linear, below the authored 0.8 gate) — `full` and `noBloom` captures are byte-identical. **Diffusion is 100% of it**: +25.3 mean luma, +27 at p50 *and* p95 (a flat veil, not a glow), −37% sharpness, and a cyan-white colour shift. Two causes: (a) `live_bloom_config.json` overrides `iterations` to **2** while the decoded game runs **one** H+V pair; (b) the authored `diffusionThreshold=0.2` subtractive gate passes essentially every pixel in the port's scene, so the wide blur is added back at full `DiffBlend=1.0`. |

### Implementation

**1. `BlinkLightController.cs` — remove the invented `_AddColor` housing drive**
- `ResolveColorProperty`: stop routing `ColorIndex == -1` bodies to `_AddColor` (the game excludes them at Initialize via the `light(?<index>\d\d\d)_` regex **and** a `GetComponent<Light>()` requirement).
- `ColorIndex < 0` branch: `continue` unconditionally; delete the `BulbSteadyGlow` write and the now-unused field.
- Provenance: decoded `Lighting/BlinkLightController.cs:407-442`, `SHADER_FINDINGS.md:216-222`.

**2. `CyalumeController3D.cs` — authored frame count + game offset formula**
- Read `_animationFrameCount` from the prefab (base-class field already present) instead of the `32` literal; fall back to `tex.height / frameHeight` only if 0.
- Offset becomes `1 − frame/N` (decoded `sub_184A6D780`).
- Frame from authored choreography where available: `(int)((t − StartTime) * 60/40 * PlaySpeed * N) % N`; keep the uniform-rate fallback, documented as a reconstruction until `CyalumeControlKeys` is loaded.
- Do **not** write `_MainTex_ST.xy` — the game writes only the offset, and the authored scale is `(1,1)`.

**3. `LiveTimelineControl.cs` — formation height-remap + world position**
- Implement `isEnabledOffset` / `offsetMaxPosition` / `offsetMinPosition` using the decoded math from `AlterUpdate_FormationOffset` (threshold 158.0, ramp `×0.03125`, `/ −28.0`), so the authored y=29.6 key is remapped instead of applied raw.
- Write `position` (world) instead of `localPosition`, matching `Transform::set_position_Injected`; pass `worldPositionStays: false` on the reparent so a key value is never reinterpreted through a parent.
- Add the missing `OnLoad` `ver` migration (`posXZ/posY` → `Position`) so legacy keys don't collapse to the origin.

**4. Blur/bloom — stop the diffusion veil**
- `live_bloom_config.json`: `iterations` **2 → 1** (matches the decoded single H+V pair; the C# default and the shader comment both already say 1 — the JSON was overriding them).
- Re-measure diffusion at a **valid** camera beat (t=12.751 is inside geometry, so absolute numbers there are unusable). If the veil persists at a valid beat, the next decoded lever is the composite's `DiffBlend` (`cb0[139].y`) rather than a new fudge — the port currently hardcodes 1.0 and that register is documented as undecoded.
- Do **not** clamp/scale the authored `diffusionThreshold`; it is authored data.

**5. Multicam — drive `fadeValue` from the authored `fadeTime`**
- Replace the hardcoded `1f` with a ramp over `fadeTime`; deserialize `multiCameraLayerKeys` so that channel isn't silently dropped. No change to panel count.

**6. Verify in-engine, then document**
- Capture: t=12.751 (1 panel, diffusion), t=13.988 (chara y), t=56.245 (cyalume), plus a wide beat for washlight colour.
- Confirm: wash housings carry `_AddColor = (0,0,0)`, cyalume V-window is exactly 1/16, chara y is the remapped value, and diffusion delta is materially smaller.
- Update `CLAUDE.md` + `not_working.md` with provenance, and explicitly retract the "object_001 mesh corrupted" finding as a decode artifact.

### Not doing
- No git push.
- No change to the beams' `Blend One One` / `Cull Off` (both faithful).
- No port of `WashLightController`, the projector subsystem, or the other 20 unported post passes.
