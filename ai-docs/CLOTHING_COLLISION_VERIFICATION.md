# Clothing collision verification — 2026-11-04

## Native skirt layer implemented and measured

The viewer now loads the game's `SkirtParamDataAsset` for the resolved body/cloth asset, binds to the
surviving body skeleton after merge/scale, and runs the native skirt correction with explicit early
pose preparation and late constraint evaluation. All18 selected actors load their authored assets;
all180 skirt chains are linked. No clothing enlargement or arbitrary collision-radius multiplier was
added. Existing unrelated spring/ordinary-collider tuning remains unchanged.

### Source contract

- Parameter schema, ordered bone pairs, knee/ankle radii, influence angles, character override and
  scale flags come from `ast_bdy*_skirt*` bundles resolved through `UmaViewerMain.AbList`.
- Native `Create`0x44DC500, `CreateLinkCySpring`0x44DBE40, `_UpdateSkirtArg`0x44DD8C0 and
  `UpdateSkirt`0x44DD150 define binding, ownership and transform order.
- General-dress overrides take precedence over automatic radius scaling. Native scaling is
  `floor(defaultRadius*ModelScale*1000 + 1e-6)/1000`, from0x44DCDB0/0x1F66620.
- Unlinked pairs receive positive evaluation as a local rotation around negative X. Linked pairs
  receive the plane normal rotated by `Evaluation-OffsetAngle`; ordinary spring integration then
  applies a single plane projection followed by length restoration.
- Outgoing edges use their parent's authored radius and collider list. Radius is authored value /
  legacy scale × that bone's lossyScale.y. Body `GetCySpringCorrectScale(false)`0x4C99E80 returns1;
  head scaling is different and was not generalized onto body skirts.
- Explicit update orders (-10000 preparation/+10000 solve, also in importer metadata) bracket live
  animation/formation. Existing particle objects and facial physics references are preserved.
- Skirt binding uses the retained body `Position` hierarchy, not a container-wide name search: the
  latter could select duplicate head/tail Hip transforms awaiting deferred destruction.

### Independent native verification

The shipped plugin was found at the game's `Plugins/x86_64/CySpringPlugin.dll`:
SHA256 `6d7cdc40f8dd99af08ac0bfeac2bb38a41706181e49cdda62b9a6f65f752ff27`.
Its loaded image was copied using read-only process access, then analyzed/emulated offline. No plugin
is redistributed and no production dependency on it was added.

`NativeSkirtUpdate` export RVA0x40E3→0xB190, calculation0xB670; linked kernel export0x28E2→0x8740.
Machine instructions confirmed the exact float rotation arguments missing from Hex-Rays output.
The emulator executes copied native skirt instructions, substituting only the CRT double
acos/sin/cos calls because Unicorn lacks the CRT's FMA instructions. This is not a claim of bit-exact
shipped CRT transcendental rounding.

-40 deterministic cases:39 returned reference results, one inside-sphere emulator failure retained
  explicitly rather than treated as an expected NaN/result.
-All39 returned cases pass the C# reference tests, including ordered limb checks, negative evaluation,
  influence boundaries, translations/rotations, untouched sentinels and zero/parallel degeneracies.
-The180 actual viewer working states at116.98333 s also match native-instruction results: zero failed
  evaluations, maximum angular difference0.0007955°, mean0.0000362°.
-Full combined suite after face-light integration: **307/307 Unity EditMode tests passed**, zero skips.

### Playback and actual mesh intersections

Three clean, same-cast120-frame recordings cover115–116.98333 s: corrected → no-controller baseline →
corrected repeat. All are1920×1080 with no cadence/clock/manifest issues. The baseline omits only the
`InitializeSkirt` call, explicitly recorded, then the corrected source was restored byte-for-byte.
A later final run includes native outgoing-edge collision mapping and face lighting and is also valid.

At116.98333 s, `SkinnedMeshRenderer.BakeMesh` captured all18 body meshes. Triangles are classified by
mean skirt/leg bone weight (leg region: Thigh/Knee; excluding mixed opposite-region weight>=0.05),
deduplicated by vertex triplet, then tested for proper non-coplanar triangle crossings. This measures
geometry, **not rendered visibility or penetration depth**; shared endpoints/coplanar touches are excluded.

| Region threshold | No controller | Corrected | Corrected repeat | Final integrated |
|---|---:|---:|---:|---:|
| Mean region weight>=0.5 | 1,807 | 67 | 67 | 67 |
| Mean region weight>=0.75 | 1,434 | 5 | 5 | 5 |

All measured crossings disappear for the tested dress31 actors. Remaining stricter crossings belong
to two small skirt triangles at the left-thigh edge of Chara1009/dress32, controlled by FLL/FL/L skirt
bones. Their count is repeatable; the new skirt calculation is no longer missing, but **complete
clipping elimination is not proven**. Do not expand radii to hide these residual solver/skin differences.

Playback RGB MAE: baseline→corrected mean0.496514 (max0.932121); corrected→repeat mean0.109303
(max0.278730). At the final frame0.335294 versus repeat0.207773; geometry counts, not these pixel scores,
are the clipping evidence. Dress32 leg/skirt vertex positions repeat exactly for the captured endpoint.

### Evidence and retained failures

Under `D:/il2cppdumper/_dump_oct/perframe/`:
- `skirt_native_nov03_y141eatf/`: source extracts, asset index/decrypted parameter inspection, native
  fixtures/generator/emulator, initial failed lifecycle tests and passing results.
- `skirt_plugin_read_r72cr8yr/`: read-only loaded-plugin image and provenance.
- `skirt_corrected_odxq8qrv/`: corrected120-frame sequence, geometry, runtime working snapshot,
  native-runtime comparison, playback and geometry comparisons.
- `skirt_baseline_4_7zksz_/`: explicitly recorded no-controller baseline and geometry.
- `skirt_corrected_gui288b9/`: corrected repeat, repeat noise and identical intersection counts.
- `skirt_corrected_0ziusyav/`: final integrated120-frame replay, validation and geometry.
- `face_shadow_nov04_fym152h9/engine-tests-307.json`: latest full-suite result.

The initial live run `main_ab_nov02_i66de98u` hit destroyed duplicate-Hip references and is invalid
verification; it led to surviving-skeleton binding and importer-order regression tests. Earlier test
runs also caught reset ordering and duplicate-helper cleanup defects. A test-only collider probe could
not instantiate from the Editor test assembly; it was removed in favor of real sphere-collider tests.
These failures are retained and are not counted as passing skirt verification.

## Earlier bounded repair: capsule endpoints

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

## Earlier finding — native skirt layer was missing

The restarted official game's current metadata was used to inspect all 18 active live models:
`_skirtController` is non-null, model enable flags are true, `_isInitialized` is true, skirt/native
working arrays are present, and center/left-knee/right-knee transforms exist. All reads were bracketed
by **1.396333 s** Director readings. This is positive applicability evidence, not a per-frame branch
trace or proof that every spring is linked.

`SkirtController`/`SkirtParamDataAsset` consumption was absent before the repair above. Native sources:
- `ModelController.InitSkirtControl` **0x4C9CD10**, authored resource-path getter **0x52C6150**.
- `SkirtController.Create` **0x44DC500**, `UpdateSkirt` **0x44DD150**, `_UpdateSkirtArg` **0x44DD8C0**.
- `UpdateSkirtNativePluginOne` **0x4516520**, fallback knee-angle calculation **0x4516AF0**.
- The plugin branch calls `CySpringPlugin.NativeSkirtUpdate`; the managed fallback's math is readable.
- `NativeSkirtWorking`/`NativeSkirtArg` and serialized knee/ankle radii, influence angles, bone links and
  character overrides are in the matching dump. They are data to load, not a fixed costume table.

Evidence: `live_restarted_nov03_f8_m16k7/native-skirt-applicability.json`,
`skirt-selected-bodies.txt`, `skirt-kernel-bodies.txt`. Its scalar dump accidentally displays
`_isScaleCollisionEnabled` as float; read that field as a byte, not a radius/scale.

Remaining port deviations include unrelated name-based radius scaling, skipped inner colliders,
child-specific spring force settings, topology/connection handling, missing angle-limit enforcement and
full solver parity. Linked skirt scheduling is explicit now; the complete native cloth solver is not
ported and all-pose/all-costume clipping elimination is not claimed.
