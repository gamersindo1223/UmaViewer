# Blur and stage-light verification — 2026-11-03

Scope: the reported excessive blur, missing `paper_lantern_*_*_01` illumination, and intermittent
`yagura_001` strip lighting. Three source-backed defects were corrected. This is **not a claim of
complete scene/shader parity**, and a brightened screenshot is not the acceptance criterion.

Later2026-11-03 follow-up: `FOG_DOF_FILM_VERIFICATION.md` records the missing authored DOF auto-disable
boundary, fog exponential-base repair, and the three native inverse/depth film layers responsible for
most of the remaining darkness. Combined engine suite229/229 passes; capsule and RGBA verification are
separate documents. The evidence below remains the record of the earlier three lighting/kernel fixes.

## 1. DOF vertical taps extended four times too far

`LiveDof.shader` used `step * (1 + 1.5*k)` on both axes. The game's WeightedBlur vertex program emits
`uv +/- step`, but both pixel programs multiply the loop increment by **(1.5, 0, -1.5, 0)**.
Consequently horizontal taps expand to +/-1, +/-2.5, +/-4 steps; the vertical pass samples the **same
+/-1 pair three times**. The correction changes only this increment. Authored `BlurSpread=1.75` and
`BlurRadiusScale=1` were not reduced.

Provenance:
- `D:/il2cppdumper/_dump_oct/shaders/asm_dof34/Gallop__ImageEffects__WeightedBlur.0.txt:39` (vertex).
- Corresponding `.1.txt` and `.2.txt`:31–51 (pixel). Both byte-match programs in `shader_dec.bundle`.
- `BlurBltMixed`, old Windows RVA **0x4B92910**, uploads H=`spread/aspect/512`, V=`spread/288` in landscape;
  native pass 1 preserves CoC, then pass 0 writes alpha 1. No compensating vertical shader increment.
- At spread 1.75/1080p, V reach is **6.5625 px**, not 26.25 px. This is kernel support, not an
  image-wide perceptual blur ratio.

GPU impulse verification of the production shader, with a two-pixel step:
- Before: vertical samples at offsets 2, 5 and 8 each return approximately 1/7.
- After: offset 2 returns approximately 3/7; offsets 5 and 8 return zero. Horizontal results unchanged.
- Tests also cover center CoC, per-sample CoC weights, and alpha behavior.

At paused t=103.98333, removing diffusion changed **zero pixels**. DOF removal changed RGB MAE 11.6358
and the initial background probe's Laplacian variance from 325.94 to 2478.69. Bloom removal changed
MAE 2.4913. Four interleaved full-effect baselines were byte-identical. These are feature-isolation
measurements, not official parity scores.

The first shader-reimport gag-shot A/B also changed face-overlay pixels. Those whole-frame brightness
changes cannot be assigned solely to blur; the later sequential run, not that frozen gag overlay,
is the playback evidence.

## 2. Lantern cards faced away from the camera

The port used `objectPosition - cameraPosition` and camera-up. Native
`BillboardController.AlterLateUpdate`, old Windows RVA **0x4979DC0**, uses **camera - object** projected
onto the object's own up plane. FixHorizon retains the resulting yaw; AlwaysCamera copies rotation.
The native distance, degenerate-direction and rotation-change gates are preserved.

Provenance: `D:/il2cppdumper/WindowsApp/decoded_windows/_work/BillboardController.bodies.txt:148–283`.

At asserted t=12.0, applying only the native rotations to the 130 lantern billboards restored visible
light cards: **246,681 changed RGB pixels**, full-frame RGB MAE **1.9571**. Restoring the old rotations
returned a **byte-identical baseline**. No intensity, material color, culling mode, or body `_AddColor`
was changed. The solid paper lanterns and `yagura_001` use Stage/Default; separate emitter meshes supply
light. Do not reintroduce the old blanket `_AddColor` boost.

The initial same test at t=103.98333 changed zero pixels because the relevant lantern cards did not
contribute to that close-up. That result did not prove the orientation path correct.

## 3. Tower UV-light time was incorrectly used as brightness

The old port had the correct native field-load order but **incorrect property-ID names**:

| Native property | Controller field | Correct name |
|---|---|---|
| 151 | +0x3C colorPower | `_ColorPower` |
| 259 / 260 | +0x40 / +0x44 offset X/Y | `_UVScrollOffsetX/Y` |
| 257 / 258 | +0x48 / +0x4C speed X/Y | `_UVScrollX/Y` |
| 68 | +0x50 elapsed time | `_AppTime` |

Names were read directly with the running game's **`Gallop.ShaderManager.GetPropertyName`** and agree
with dump enum constants. Native writes verified in the matching old Windows binary at
`UVScrollLightController.Update` **0x4A1AE50**, including the `movss xmm2` operands missed by Hex-Rays.

The old port swapped speed/offset names, left `_AppTime=0`, and wrote elapsed time into
`_ColorPowerMultiply`. Thus it could zero lighting at a key start and progressively overbrighten it,
instead of animating the texture. The fix preserves `_ColorPowerMultiply` as authored and sends
key-relative time to `_AppTime`.

A controlled t=12 test used authored multiplier **1.0**, read from the original loaded material, not
an invented replacement. Elapsed time was **3.38333344** and speed X **-1**. The native mapping restores
individual tower bulbs rather than a saturated band. Upper-strip crop mean RGB changed 152.35→77.02;
that is a local A/B measurement, **not** a target brightness. The baseline restored exactly.

The tower also has separate blink-driven bulbs and UV-scroll geometry. This repair does not establish
that every intermittent strip report has the same cause; unrecorded times still need reference checks.

## Verification artifacts

All evidence below is under `D:/il2cppdumper/_dump_oct/perframe/`:

- `main_ab_nov02_ityby4wb/`: validated actual official cast, pre-fix 120-frame 102–103.98333s sequence,
  effect isolation, GPU impulse before/after, lantern-facing tests, emitter and mesh readbacks.
- `main_ab_nov02_360fnlg1/`: corrected DOF/billboard 120-frame same-cast sequence;
  `blur-billboard-sequential-comparison.json` has 120 paired frames with no metadata/cadence issues.
  `native-shader-property-names.json` is in the preceding `ityby4wb` directory.
  `uv-mapping-wide12/` contains native-mapping A/B and restored baseline.
- `main_ab_nov02_wmqal50p/port/`: final three-fix **240/240 unique 1920×1080 frames**,
  t=11.000000–14.983334, zero frame gaps, zero Director/timeline mismatch.
- `main_ab_nov02_360fnlg1/engine-tests-172.json`: **172/172 Unity EditMode tests passed, zero skipped**.
  The first run with five new UV tests failed on the expected EditMode material-instancing log;
  the fixture now explicitly expects that exact log and destroys its owned instance.
- Python capture/verifier suite: **63/63 passed**, including stopped-audio sample-cursor checks.

The casts were loaded from the official runtime snapshot: 5 playable + 13 mobs, not recommendations.
Body/head/hair/tail prefab paths and post-load objects were checked. Capture files are outside Assets.
No commit or push was performed.

## Measurement and completion limits

- Official swapchain PNGs have non-atomic clock sampling and include HUD/lyrics. The raw header lacks
  DXGI metadata, but two opaque overlay-color controls subsequently verified **RGBA**, disproving the
  historical BGRA converter. See `CAPTURE_FORMAT_VERIFICATION.md`; use corrected reference PNGs.
- The comparison above is sequential viewer before/after; no full 146-second official/viewer pair exists.
- Native combined DOF/bloom scheduling, authored focus/quality modes, signed focal-size handling,
  camera/character height semantics, and other rendering differences remain open.
- After the completed recordings, the main editor again stopped answering command pings. No forced
  restart or blind UI input was attempted. The temporary `umaviewer_liveid.txt=0` file created for
  diagnostics was removed; normal auto-load behavior is restored. The last live's temporary
  download-disable flag is runtime-only and may remain until Play exits; no saved Config.json change.
