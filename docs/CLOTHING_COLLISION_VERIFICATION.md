# Clothing collision verification — 2026-11-03

## Bounded repair: capsule endpoints

`CySpringDataContainer.InitiallizeCollider` converted native two-endpoint capsules incorrectly:

- After placing the collider child at midpoint `c`, `child.TransformPoint(offset2)` aimed at `c+offset2`,
  not the owning bone's second endpoint. The axis must follow `offset2-offset` in owning-bone space.
- DynamicBone's `m_Height` includes both hemispherical caps. Its segment half-length is
  `m_Height/2-m_Radius`; reproducing endpoint separation `L` therefore needs `L+2r`, not `L+r`.

The correction sets midpoint, local `Quaternion.FromToRotation(Vector3.forward, offset2-offset)`,
and total height `L+2r`. Coincident endpoints explicitly use identity rotation, yielding a sphere.
The native endpoint difference is verified at old Windows **RVA 0x4501A50**,
`CySpringCollisionRuntimeData.get_CapsuleOffset`, in
`D:/il2cppdumper/WindowsApp/GameAssembly_rebased_fresh.dll.c:9119614–9119631`.
The receiver's segment equation is in `Assets/Scripts/DynamicBone/Scripts/DynamicBoneCollider.cs`.

No collision radius was increased, clothing resized, or mesh hidden by this patch.

## Engine measurements

The actual selected official roster (5 playable characters, 13 mobs; dresses 31/32/52) was loaded.
At the end of sequential playback, **116.98333 s**, every loaded capsule was compared to
`owningBone.TransformPoint(authoredOffset)` for both endpoints:

| Measurement | Before | Corrected |
|---|---:|---:|
| Capsules checked / referenced by particles | 156 / 156 | 156 / 156 |
| Capsules with endpoint error >0.001 world units | 156 | 0 |
| Maximum endpoint error, all capsules | 0.5881079 | 0.000000476837158 |
| Capsules referenced by skirt particles | 18 | 18 |
| Maximum skirt-capsule endpoint error | 0.03331225 | 0.000000476837158 |
| Radius changes between runs | — | 0 |

The loaded `radiusInLoadedData` already includes the pre-existing port radius factors; it is not a
pristine bundle radius. The comparison pairs by character/container/collider/bone, not heap pointers.

Nine new `CySpringColliderTests` cases verify real non-collinear thigh offsets, translated/rotated
parents, uniform/nonuniform parent scale, short capsules, reversed/coincident endpoints and end-cap
collision. **181/181** engine tests passed immediately after this repair; the later combined suite
with fog/DOF tests passed **208/208**, zero failures/skips. Nonuniform scale coverage proves endpoint
conversion, not ellipsoidal collision-radius support.

## Playback check and its limit

Three 120-frame runs cover **115.000–116.98333 s**, 1920×1080 at 60 FPS, simulated from live start:

- Before → corrected: mean RGB MAE **0.145379**, maximum **0.361435**.
- Corrected → identical-build repeat: mean RGB MAE **0.099888**, maximum **0.276382**.
- At 116.0 s: fix comparison MAE **0.242751**, repeat MAE **0.161271**.
- No missing frames, metadata incompatibilities, timeline-clock mismatch or cadence gaps.

The correction's geometry is verified. The similar scale of playback variation means these frames
**do not demonstrate elimination of leg/clothing penetration**. A pixel-difference score alone cannot
measure penetration, and a frozen capture cannot validate cloth dynamics.

Evidence under `D:/il2cppdumper/_dump_oct/perframe/`:
- `main_ab_nov02_r3wcjy_j/`: baseline sequence, `capsule-baseline.json`, engine tests 181.
- `main_ab_nov02_z6x9hdtx/`: corrected sequence, `capsule-corrected.json`, `capsule-comparison.json`,
  `playback-comparison.json`.
- `main_ab_nov02_unp9lasx/`: corrected repeat, `repeat-noise.json`.

## Missing native skirt layer — applicability verified, not implemented

The restarted official game's current metadata was used to inspect all 18 active live models:
`_skirtController` is non-null, model enable flags are true, `_isInitialized` is true, skirt/native
working arrays are present, and center/left-knee/right-knee transforms exist. All reads were bracketed
by **1.396333 s** Director readings. This is positive applicability evidence, not a per-frame branch
trace or proof that every spring is linked.

`SkirtController`/`SkirtParamDataAsset` consumption is absent in the viewer. Native sources:
- `ModelController.InitSkirtControl` **0x4C9CD10**, authored resource-path getter **0x52C6150**.
- `SkirtController.Create` **0x44DC500**, `UpdateSkirt` **0x44DD150**, `_UpdateSkirtArg` **0x44DD8C0**.
- `UpdateSkirtNativePluginOne` **0x4516520**, fallback knee-angle calculation **0x4516AF0**.
- The plugin branch calls `CySpringPlugin.NativeSkirtUpdate`; the managed fallback's math is readable.
- `NativeSkirtWorking`/`NativeSkirtArg` and serialized knee/ankle radii, influence angles, bone links and
  character overrides are in the matching dump. They are data to load, not a fixed costume table.

Evidence: `live_restarted_nov03_f8_m16k7/native-skirt-applicability.json`,
`skirt-selected-bodies.txt`, `skirt-kernel-bodies.txt`. Its scalar dump accidentally displays
`_isScaleCollisionEnabled` as float; read that field as a byte, not a radius/scale.

Other uncorrected port deviations include name-based radius scaling, skipped inner colliders,
child-specific spring settings, topology/connection handling, missing angle-limit enforcement and
animation/formation/simulation ordering. Do not call this a native cloth-solver port or a complete
clipping fix.
