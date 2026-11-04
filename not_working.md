# not_working.md — UmaViewer live10129 / song 1083: still-broken / incomplete

## 2026-11-03 — latest verified repairs and remaining gaps

- **Capture byte order resolved:** measured raw swapchain bytes are RGBA, not BGRA. Explicit-format
  repository decoder and 73/73 Python regressions are in place. The external Game MCP PNG converter
  remains wrong; its red/blue swap must not be used. DXGI enum/HDR/transfer-function and atomic frame
  timing remain unverified. See `docs/CAPTURE_FORMAT_VERIFICATION.md`.
- **Clothing:** capsule endpoint conversion is repaired and measured (156/156 errors <=4.77e-7;
  previous maximum0.5881). No radii changed. Full clipping fix is NOT established: playback A/B is
  comparable to repeat noise, and native SkirtController is still missing despite being initialized
  on every one of the 18 official actors. Inner-collider skipping, radius tweaks, child spring values,
  topology and execution order remain open. See `docs/CLOTHING_COLLISION_VERIFICATION.md`.
- **Fog:** corrected native base-two exponent, proven by GPU failures before/passes after and stable
  same-state A/B. The luma change is small (~0.51 at the measured frozen118.555962 beat), not a cure
  for the reported darkness. Distance+height combination, radial distance and other fog edge branches
  remain unported; this patch only changes exponential arithmetic.
- **DOF:** missing authored maximum-focal-size bypass is repaired. Native live init enables auto-disable;
  CameraData skips DOF at `focalSize >= max(30, timeline.maxForcalSize)`. This now keeps119 s fireworks
  sharp and preserves bloom/diffusion. 61-frame sequential before/after and 50 authored-key inspections
  passed validity checks; 208/208 combined engine regressions pass. Exact focus selection, combined
  DOF/bloom chains, other quality modes and inset post-film routing remain open.
- **Brightness remains open:** exact reported clocks119.052757 s, same cast, corrected RGBA still show
  diagnostic rectangle luma71.203 viewer versus121.237 official before the new film implementation.
  Native fog/bloom/diffusion inputs agree; native Exposure/ToneCurve are off. Three active inverse,
  depth-aware VignetteAdd layers expose a concrete missing path: the old port retained two trimmed
  vertical lerps and omitted the third layer. The color-vignette replacement now passes229/229 engine
  tests and clean61-frame playback checks. At the same119.052757 diagnostic, luma improves71.203→111.165
  (reference121.237), RGB MAE61.930→28.271. Four full repeats are byte-identical. The remaining~10 luma,
  blink-light hues, particle appearance, movie/non-vignette paths and blink-synchronized film color are
  not fixed. See `docs/FOG_DOF_FILM_VERIFICATION.md`.
- Final229-test run and61-frame118–119 s repeat completed successfully. Editor pings then failed;
  no forced restart. Task-owned live-id0 override removed. The last runtime-only download flag cannot
  be restored through MCP until editor commands respond (no saved Config.json change).
- The exhaustive every-code/every-frame objective remains paused and **not achieved**. No full official
  sequence, zero-difference result, commit or push was produced by these repairs.

## 2026-11-03 — blur / lantern / tower lighting follow-up

- Corrected native Mixed-DOF vertical taps, lantern billboard orientation, and tower UV-light
  property mapping. 172/172 engine tests and 63 Python tests pass. Same-cast sequential captures
  validate 102–103.98333s (120 before/after pairs) and 11–14.98333s (240 final frames) without clock
  disagreement or skipped Unity frames. See `docs/BLUR_LIGHTING_VERIFICATION.md`.
- **Still open:** complete combined DOF/bloom scheduling, authored focus/quality branches, signed
  focal-size semantics, and full scene-reference parity. The narrow vertical-kernel fix is not
  a claim that every blur/camera case is finished.
- `yagura_001` and solid paper-lantern meshes are not the emissive drivers. Native billboard facing
  restores separate lantern cards. UV elapsed time belongs in `_AppTime`; the previous
  `_ColorPowerMultiply=elapsed` explanation was wrong and is retracted. Exact intermittent tower
  visibility at all beats still requires matched official captures; no intensity boost was added.
- Same selected cast is now loaded through a checked diagnostic snapshot, including 13 mobs and
  dress52, but the reusable strict roster resolver still rejects mobs. Do not treat this diagnostic
  loader as a completed product feature.
- Official raw screenshot format lacks DXGI metadata. Subsequent opaque-overlay controls verified
  RGBA and disproved the historical BGRA conversion. Use corrected captures; no atomic complete
  official sequence exists.
- Main-editor command pings stopped responding again after recorded evidence. Original editor was
  not force-closed. Temporary live-id file is removed; the last live's temporary download-disable
  value is runtime-only and may remain until Play exits.

## 2026-11-02 — prior blockers and bounded camera repair

- Per-inset native fade/disable and positive-opacity draw gating are implemented from old Windows
  RVAs `0x49E9BB0`/`0x49A6440`. This does **not** finish camera fidelity: Single full-frame transitions,
  authored MultiCameraNo routing, character cull/layers, background gating and native shared render
  targets remain different. 16/16 isolated Unity EditMode tests pass, including camera/RT lifetime;
  live playback before/after screenshots of the new patch remain pending.
- Official song 1083 is now confirmed through the singleton and song getter; the clock resumed and was
  paused at 102.963486s. Its screenshot has matching pre/post pause readbacks but is non-atomic, contains
  UI, and has no matched viewer frame. Current runtime cast is five playable actors and thirteen
  mobs (captured in `official-selected-cast.json`); the strict resolver rejects mobs. The older
  reference sweep and recommendation roster differ from this cast/costume setup.
  **No complete official/viewer consecutive-frame dataset or zero-difference result exists.**
- Nov1 `ab_nov01/port_*.png` are invalid fidelity evidence: same-call motion update/render never applied
  the current frame's camera/formation/lighting LateUpdate. Do not tune bloom or camera offsets from them.
  Helpers now fail closed and label isolated seeks diagnostic-only; 62 Python tests pass.
- Main editor WebSocket registers but command pings remain unanswered after a long heartbeat gap.
  Window is visible/not minimized and process sampling does not show wholesale suspension. Repeated
  blind requests, timeScale changes, or focus claims are not a fix. Supported recovery is an observed
  MCP transport Disconnect/Connect; UI state capture currently fails, so no blind input/forced restart.
- Camera locator work is decoded but not yet implemented: physical height must come from master scale,
  ratioBase=h/158, ratio=(h-127)/55, distinct zero-XZ InitialHeight versus standing-XZ ConstHeight
  getters, correct enum dispatch, authored standing-position seeding plus formation base, local-up head
  offset and Position-node feet. Change the coupled pieces together, not a head-tracking/offset fudge.
  Exact provenance and equations: `docs/NATIVE_CAMERA_FINDINGS.md`.

## 2026-10-31 — prior open work and corrected evidence

**Full visual parity is NOT verified.** See `docs/LIVE_FIDELITY_STATUS.md` for requirement/evidence
coverage. Do not treat the older check-marked sections below as a current completion checklist.

### Verified implementations, limited validation
- Non-DOF DiffusionFastBloom transcribed with native texture bindings, threshold/gain placement,
  kernels, authored weight/mode, and default-LDR intermediates. Native Windows RVAs `0x4B932E0` and
  `0x4B96290`; source hashes in the shader/feature. Combined DOF, optional quality halving, exact
  live variant and final PostFilm still need reference validation.
- Time-key caching now handles rewinds and multi-key jumps. The prior formation helper compared
  world Y to 158 incorrectly; it now uses the character-height getter and interpolated offset
  vectors. The camera-target height override and full parent/formation semantics remain open.
- Missing inset panel was a real bug: compositor wrote to a pre-postprocessing RT instead of the
  current swapped target. Captured right inset at t=12.750 and two at t=12.983 after the fix.
  Left inset still crops the face. The later RT-ownership cleanup is not yet rerun in the editor.
- Choreography CSV now drives crowd pattern selection, speed and phase. Authored frame count is
  required; no synthetic gradient/substitute-song fallback. Both Mob/Cyalume TRS tracks are loaded
  and dispatched; 11-slot globals verified in-engine. Palette aliases, mesh-color mode, event
  overrides, long-run animation comparison and complete mob masking/color remain incomplete.
- Reference-roster resolver now reads recommendations/dresses/character dimensions rather than
  substituting uniforms and duplicate performers. Offline tests passed; full live preload with
  the recommended cast and an identically configured official reference has not been tested.

### Still blocking completion
1. **Official reference acquisition:** the game initially showed a communication-error dialog;
   latest captures show the live title scene, but three successive images are byte-identical.
   The cached metadata does not resolve `Gallop.Live.Director`, and individual swapchain screenshots
   still lack atomic Director timestamps or a sequence buffer. No full official recording exists.
   Desktop capture was unavailable, so no blind Retry or gameplay input was issued.
2. **Editor connection:** after the latest reload the WebSocket reconnects but commands time out.
   No process kill, settings reset or forced restart was performed. Last successful engine test
   run: 86/86 passing; latest runtime/roster/ownership changes additionally compile offline.
3. **Every-frame comparison:** only the port's 12.000–13.983 interval and 60-frame 1080p before/after
   inset sequences were recorded with time/scene/camera manifests. No full 146-second paired run,
   no identical official cast/costume dataset, and no zero-difference result exist.
4. **Visible gaps:** stage/character light uniform fidelity, excessive light-strip glow, cold grade,
   left-inset framing, `object_001` green report, non-DOF/DOF integration, PostFilm, fog behavior,
   projector/monitor floor pool, and other authored active scene channels still need source-led work.

### Retracted claims in the historical sections
- `Chara_1038` at y=0 was NOT a verified fix: a stale future formation key was read after rewinding.
  The authored f778 key is `(0,29.6,0)` with `isEnabledOffset=false`; the flag cannot remap it.
  Keep the authored value while fixing camera/layer/actor routing. Do not clamp to stage height.
- `object_001` is NOT authored-invisible. The zero-pixel sweep never advanced the timeline between
  requested frames. Its actual bundle UV/vertex-color data is healthy; the original green report
  remains open rather than dismissed.
- `frame/N` vs `1-frame/N` changes animation direction; with Repeat, frame zero offsets 0 and 1
  sample the same strip. `/32` shifts a mesh window spanning 1/16 by half a strip; it does not
  change the mesh window's height. The positive authored count fixes that misalignment.
- The “diffusion +25 luma / bloom zero at 12.751” captures were giant pink geometry, not the valid
  live shot. They are unsuitable evidence for the effect's intended strength. The real error was
  swapped textures and wrong native threshold/gain placement, now corrected.
- `cb0[139].y` is BloomDofWeight; `cb0[151].w` is DiffusionThreshold; FastBloom `cb0[140].w` is
  BloomIntensity. The earlier claims that these were unresolved or a zero gate were incorrect.
- `Cull Off` is NOT the game's `Cull Back`, and does not rasterize each triangle twice. The current
  double-sided workaround is a remaining deviation, not automatically a valid fix.
- Missing extracted ACES/Neutral programs does NOT establish absence of game tonemapping. Current
  official menu pipeline values were validated via the actual asset getter, not an auto heap match;
  live source-camera and final-color behavior remains unknown.

## Historical log — superseded where contradicted above

## ✅ WASH HOUSINGS WERE SOLID GREEN — invented `_AddColor` drive (2026-10-25)
**Symptom:** the wash-light fixtures and their reflections rendered as saturated green objects.

**Root cause:** the port routed every non-LightBlink material that declares `_AddColor` but not
`_MulColor0` (i.e. the `Gallop/3D/Live/Stage/Default` stage shader) to `_AddColor`, then drove it with
`palette × BulbSteadyGlow(1.3)`. Measured live: `_AddColor = (0.454, 1.300, 0.229, 1.300)` — the wash
group's container-0 palette `(0.349,1.0,0.176)` × 1.3.

**That path does not exist in the game.** Decoded `Lighting/BlinkLightController.cs` Update (pass 2,
lines 407-442) writes ONLY `_MulColor0` / `_BlinkLightColor` (+ `_AppTime` for beam lights). There is no
`_AddColor` write, no steady-body branch, and no emission gain. `_AddColor` is authored `(0,0,0)` on
every `Stage/Default` material and driven by no timeline channel (`SHADER_FINDINGS.md:216-222`).

The game also never puts these bodies in the controller: Initialize requires the name to match
`light(?<index>\d\d\d)_` **and** the GameObject to carry a `Light` component (decoded lines 138-146),
otherwise it `continue`s before the renderer is added.

**Fix:** removed the `_AddColor` routing from `ResolveColorProperty`; the `ColorIndex < 0` branch now
`continue`s unconditionally; `BulbSteadyGlow` and `IdAddColor` deleted.

**Verified in-engine:** every `stand_/arm_/swing_washlight_*` housing now reports
`_AddColor = RGBA(0,0,0,0)`, and the wide-shot capture shows warm lanterns + violet beams with no green
fixtures. The housings are lit only by the stage ambient channel (`_AmbientColor`), as in the game.

**Retraction:** an earlier note in this session claimed `object_001`'s mesh was corrupt (collapsed UVs,
all-black vertex colours). That was a **decode artifact** — reading Unity's packed half2 UV0 and
UNorm8x4 colour as float32. Bundle decode (UnityPy, `dat/RN/RNWOVCRZ…`) proves the authored mesh is
healthy: UV0 u 0.251–0.999, v 0.002–0.960, 8541/9725 verts white. `object_001` was never the green
object; it contributes 0 pixels at every beat.

## ✅ CYALUME STICKS CUT OFF / "TELEPORTED" — wrong frame count, inverted offset, wrong rate (2026-10-25)
**Symptom:** `cyalume_r018_front` showed a hard horizontal cut and appeared to jump up/down between
frames.

**Root cause (three separate errors):**
1. **`frameCount` was a hardcoded 32.** The atlas `tex_live_cyalume_m1083_000` is **1024×1024 = 16
   horizontal strips of 1024×64**; the prefab's serialized `_animationFrameCount` is **16**; and the
   mesh's UV0 v-span is exactly **1/16** (v 0.9375..1.0). Three independent confirmations. With `/32`
   the sampled window was half a frame tall and straddled two strips → the cut.
2. **The offset sign was inverted.** Decoded `CyalumeControllerBase.UpdateAnimation` (RVA `0x4A6D780`)
   writes `1 − frame/N`; the port wrote `frame/N`, so frame 0 sampled the game's last strip and the
   animation ran backwards.
3. **The rate was wrong.** The game's formula is
   `(ChoreographyTime − lastAnimTime) * FrameTime() / 40.0 * _animationSpeed * N`, with `FrameTime()=60`
   and 40.0 = `BASE_BPM_ANIMETION_FRAME` → **1.5 × N frames per second of show**. The port used an
   arbitrary `t * 30`.

**Fix:** `frameCount` now comes from the authored `_animationFrameCount` (fallback 16); offset is
`1 − frame/N`; rate is `t * (60/40) * N`.

**Verified in-engine:** `_animationFrameCount=16`, `frameCount=16`, `y_offset=0.875` at t≈143
(= 1 − 2/16, the correct direction).

**Still open:** the authored per-section choreography (`CyalumeControlKeys`: `StartTime` / `PlaySpeed` /
`PlayBpm`) is not deserialized, so the rate is uniform across the song instead of following the authored
pattern changes. That is the remaining source of any residual wave-timing mismatch.

## ✅ CHARA "TELEPORT" TO y 29.6 — local/world space mix on a reparent (2026-10-25)
**Symptom:** `Chara_1038_0002_00_00` jumped to y ≈ 29.6 at t ≈ 13.988 s (reference frame ~867).

**Root cause:** the authored formation key at **frame 778 has `Position = (0, 29.6, 0)`**, and the port
wrote it with `chara.transform.localPosition = curKey.Position` after a `SetParent(parent)` that defaults
to `worldPositionStays: true`. The game never reparents the character root — it stores the parent
transform on the CharacterObject and uses it only as a matrix, then writes **world** position
(`AlterUpdate_FormationOffset`, RVA `0x49DC850`: `get_localToWorldMatrix` then
`Transform::set_position_Injected`). Writing an authored world coordinate as a local offset is what
added the parent's transform.

**Fix:** `SetParent(parent, false)`; write `chara.transform.position` (world) instead of `localPosition`;
and implement the decoded `isEnabledOffset` height remap (threshold 158.0, `× 0.03125` above /
`/ −28.0` below, scaled by the key's `offsetMaxPosition` / `offsetMinPosition`) which the port had
declared but never read.

**Verified in-engine:** at t=13.988 the character sits at `(0.64, 0.00, −0.54)`, matching its resolved
formation key exactly — no y≈29.6 excursion.

## ✅ BLUR/BLOOM TOO STRONG — config overrode the decoded single blur pass (2026-10-25)
**Symptom:** the frame looked washed/blurred at t=12.751.

**Measured (A/B at 1920×1080, toggling each layer):**
| variant | mean luma | p50 | p95 | sharpness |
|---|---|---|---|---|
| full | 209.90 | 215.10 | 216.24 | 0.519 |
| bloom off | 209.90 | 215.10 | 216.24 | 0.519 |
| diffusion off | 184.59 | 187.92 | 189.42 | 0.829 |
| both off | 184.59 | 187.92 | 189.42 | 0.829 |

**Bloom contributes exactly zero** at this beat (the frame peaks ~0.78 linear, below the authored 0.8
subtractive gate) — `full` and `bloom off` are byte-identical. **Diffusion is 100% of the effect**:
+25.3 mean luma, +27 at *both* p50 and p95 (a flat veil, not a glow), −37% sharpness, and a cyan-white
colour shift.

**Root cause:** `live_bloom_config.json` set `"iterations": 2`, overriding both the C# default (1) and
the decoded truth — the game runs **one** horizontal+vertical gaussian pair per layer
(`POST_SHADER_HANDOFF.md:33-35`). That doubled the diffusion blur extent on top of `DiffBlurSize=4`.

**Fix:** `iterations` 2 → 1 in the config. **Verified in-engine:** `Iterations=1` after a live reload.

**Caveat:** t=12.751's camera sits inside bright stage geometry, so the absolute levels there are not a
valid reference comparison — only the layer A/B is meaningful. A clean per-beat re-measurement at a wide
beat is still owed (tracked below).

## ⬜ OPEN: diffusion veil at valid camera beats
The `iterations` fix removes the doubled blur, but the authored `diffusionThreshold = 0.2` is a
*subtractive* gate on a scene whose linear values sit ~0.5-0.65 nearly everywhere, so almost every pixel
passes and the wide layer is added back at full `DiffBlend = 1.0`. The next decoded lever is the
composite's `cb0[139].y` (documented as undecoded) rather than a new fudge. Re-measure at t≈119 (a valid
wide shot) before changing anything else.


## ✅ WASH BEAM WAS FULLY OPAQUE — `pattern == None` dropped the power factor (2026-10-25)
**Symptom:** a solid opaque gold washlight column through the frame, where the game shows faint
semi-transparent beams.

**Root cause (decoded, not guessed):** `BlinkLightController.Update` (RVA `0x497C7C0`) has TWO
colour paths. The `pattern == None` branch is
`_currentColorArray[i] = ScaleRGB(_color0Array[i], colorPower);` — `ScaleRGB` multiplies RGB by the
container's power. The port's None branch wrote the palette colour RAW and `continue`d, dropping the
power factor entirely. Every other branch already multiplied by `power`, so only None-pattern groups
were affected — and the 1083 wash group is exactly that.

**Why that produced a solid gold column:** the authored `blinklight_wash_a` track (38 keys) is
`pattern = None` at most beats with `powerArray = [0, 0, 0, 1]` (off) or `[0.5, 0.5, 0.5, 1]` (half).
With the power dropped, all 24 additive `*_billboard` beam cards rendered at the FULL palette tint
(green `(0.349,1.0,0.176)`, pink, blue) instead of 0 or 50%. Additive accumulation of 24 cards at
full tint saturates R+G to 1.0 while B lags → the gold column. The authoured "semi-transparent" look
IS the 0.5 power, not an alpha blend.

**Also decoded:** the last statement of the per-cell loop is `_currentColorArray[i].w = 0f;` — the
game clears alpha on EVERY path. The port preserved `col.a`. Inert under the beams' `Blend One One`,
but now reproduced for fidelity.

**Fix:** multiply by `power` in the None branch and zero the cell alpha after both branches
(`Assets/Scripts/umamusume/Gallop/Live/Lighting/BlinkLightController.cs`).

**Verified in-engine (live 1083):**
- t=24 (authored power 0): beam `_BlinkLightColor` = `RGBA(0,0,0,0)` — matches the game's live read
  (`_currentPower = [0,0,0]`, `_currentColorArray = (0,0,0,0)` at t=24.36 s).
- t=33.30 (authored power 0.5): beam `_BlinkLightColor` = `RGBA(0.478,0.305,0,0)` = palette × 0.5.
- t=10 (authored key 1, Ascend): beams driven by the pulse envelope, alpha 0.
The 13 non-wash blink groups keep their authored powers (lanterns 0.5/0.3, LEDs 1.0/1.5/2.0) and
were unaffected — the multiply is a no-op where `power == 1`.

**Not changed (deliberate):** the beams stay `Blend One One` additive with `Cull Off`. The game's
`LightBlink` pass IS additive (`srcBlend=1, dstBlend=1`) and its soft edge comes from the atlas RGB
gradient (189→5 across the beam width), not alpha. `Cull Off` is the documented single-sided-camera
fix (CLAUDE.md:587-603). Switching to `SrcAlpha OneMinusSrcAlpha` would be a NEW divergence.

## ✅ PIPELINE CONFIG ALIGNED TO THE GAME (2026-10-25)
Read live from the running game via the desktop bridge, then matched in the port:
- **`supportsHDR: 1 → 0`** (`Assets/Resources/RenderPipeline/UMAUniversalRenderPipelineAsset.asset`).
  The game's URP asset reports `m_SupportsHDR = 0` (field @0x55) and `QualitySettings.activeColorSpace
  = Gamma`; the port was HDR. Both are Gamma, so colour space was already correct.
- **`m_MSAA: 4 → 1`**. The game's asset reports `msaaSampleCount = 1`.
- **URP `Tonemapping(Neutral)` REMOVED** from the live Volume (`Director.SetupLivePostProcessing`).
  The game has no tonemapper: it runs a custom `GallopRenderer` + `PostImageEffectFeature` with 27
  explicit passes (`decoded_windows/RenderPipeline/PostImageEffectFeature.cs` — DofDiffusionBloomOverlay,
  ToneCurve, Exposure, ColorCorrection, ColorGrading, GlobalFog, TiltShift, …) and there is no
  ACES/Neutral/Filmic shader family anywhere in `_dump_oct/shaders/asm/`. URP's Neutral curve maps
  pure white to 208, which matched the port's measured p95 ceiling of 206 against the reference's 254.

**Caveat on the brightness measurements:** the earlier per-beat A/B numbers in this session were
taken across live reloads and are NOT trustworthy (the live self-terminates after ~90 s wall-clock,
and several sweeps left statics modified). The HDR/MSAA/tonemap changes above are justified by the
decoded/live-read CONFIGURATION divergence, not by those numbers. A clean per-beat brightness
re-measurement is still owed — see the open item below.

## ⬜ OPEN: brightness re-measurement after the pipeline alignment
Re-capture the port at matched timestamps against `_dump_oct/perframe/ref/` with a FRESH live per
beat (not one live across all beats), and confirm the region stats. Do not quote magnitudes from
the 2026-10-25 mid-sweep readings.


## ✅ VERBATIM DRIVER MAPPING 2026-10-11 (final round) — decoded from raw disassembly
1. **UVScroll (the floor ring) — the game's exact property writes** (raw disasm of Update RVA
   0x4A1AE50: six `movss xmm1, [rbx+off]` loads map controller fields to property ids in call order):
   `_ColorPower(151)←colorPower`, `_UVScrollX(259)←scrollOffsetX`, `_UVScrollY(260)←scrollOffsetY`,
   `_UVScrollOffsetX(257)←scrollSpeedX`, `_UVScrollOffsetY(258)←scrollSpeedY` (RAW values — the
   shader accumulates the uv itself), **`_ColorPowerMultiply(68)←progressTime`** — the ring FADES IN
   over the key's duration (×0.2 at 0.2s, ×2.1 at 2.1s), and **no `_AppTime` write** (the port was
   injecting progressTime into `_AppTime`, which the VS adds to uv.y — the ring-hue cycler).
   Verified at t=10.730: material carries power=1, multiply=2.11, X=0, offset=−1 — exact.
2. **Blink emit — RAW**: the game's Update (RVA 0x497C7C0) writes `SetColor(_BlinkLightColor,
   palette×power)` and nothing else per light (plus `_AppTime` for beam lights only). The port's
   `LedEmissionGain 4.0` × `StageAmbientScale` stack removed; `LedEmissionGain` default 1.0 literal.
   Verified: `_BlinkLightColor = (1.0, 0.8, 0.49)` = the raw palette.
3. **FastBloom decode (CORRECTED — an earlier draft of this entry overstated the mismatch).**
   `Gallop/ImageEffects/FastBloom` is a separate, older bloom shader from the
   `PostDiffusionBloom_Rich` path that song 1083 uses, so it is only a reference. Its pixel programs are:
   - program 3: 4-tap box prefilter, `max(avg4 - cb0[140].z, 0) * cb0[140].w`. This is structurally the
     same as the port's `FragPrefilter`; the only difference is the final `* cb0[140].w` gain.
   - program 5: 9-tap vertical gaussian (weights .225/.15/.11/.075/.0525) with the threshold subtracted
     per tap. This is an alternative mode, not the default prefilter.
   - program 7: the same 9-tap weights without a threshold, times `cb0[140].w`.
   - program 8: weighted 4-tap prefilter driven by a mask texture (t1.x).
   - program 1: composite, selecting screen/add/lerp by `cb0[139].x`.
   The port's prefilter is therefore not the wrong kernel. Where the prefilter lives: the decoded
   `DofDiffusionBloomOverlayPass` shows `CreateBloomTexture` builds the bloom RT from `_fastBloomMaterial`
   (PASS_FASTBLOOM_DOWNSAMPLE, then separable gauss), and the diffusion+bloom chain is
   `OnRenderImageDiffusionFastBloom`. So FastBloom program 3 (4-tap box, `max(avg - cb0[140].z, 0) *
   cb0[140].w`) is very likely the prefilter for 1083, and `PostDiffusionBloom_Rich` only supplies the
   blur (its programs 1 and 2, the 0.204164-centre 9-tap, already ported) and the composite.
   Unresolved: the runtime value of `cb0[140].w`. The only candidates in `DofDiffusionBloomOverlayParam`
   are BloomIntensity/BloomThreshold, but `PrepareDofParam` has no decompiled body in the dump, so which
   field feeds slot 140.w is unverified. The port currently has no equivalent gain at the prefilter;
   it applies none, which is correct only if `cb0[140].w` is 1.0 for this chain. Not ported until the
   uniform upload is read from the binary.
4. **wash_b**: no root in the 10129 env bundle (AbList sweep); the game's bulk registration
   (sub_1849B7360) registers EVERY child of the env's blink container by name hash — so the game's
   env has a wash_b child the port's instance lacks, OR the game's caller passes a different array.
   The port's hide-filter protect list covers the 14 group names; the missing root is a content/load
   gap to trace in the env prefab.

---

## 🟡 OPEN 2026-10-11 (latest round) — ring pool, wash_b, lantern ambient, LED subtlety
1. **Floor ring "too visible" — root-caused: the missing warm floor POOL.** The ring object is
   `pfb_env_live10129_uv_light_a_000_center` (`LightAdd1_UVAlphaMask`): measured ring-line brightness
   matches the game (port p99 252 vs game 240). The difference is the surroundings: the game's floor is
   a bright warm POOL (median 178 in the ring region — lit by the monitor/projector subsystem, 0 Unity
   Projectors in the port) while the port's floor is dark (median 58), so the ring reads as a hard line
   against black. Fix = port the monitor/projector subsystem (deferred — big task).
   Also decoded: the shader multiplies TWO powers — `cb2[2].x × cb2[2].y`. The port writes
   `_ColorPower` (x); the material also has **`_ColorPowerMultiply`** (= 1.0 authored; likely game
   property #68, which the port's decode table mis-mapped to `_ColorPower`). The game's writer
   (`sub_184B84490(mat, 68)`) has no visible value arg — the value source is unresolved. If the game
   drives it < 1 per beat, that is an additional dimmer to decode later.
2. **wash_b**: no `pfb_env_live10129_blinklight_wash_b_000` exists in the 10129 env bundle (AbList
   sweep, 369k entries). The game binds blink groups via an authored bulk list, not name equality —
   the wash_b group may bind to the wash_a root or another object in the game. Needs the game's
   `AddBlinkLightRootObjectArray` bulk-list decode (or an in-game live dump) to learn the binding.
3. **Lantern bodies** (`paper_lantern_a_*`, `Stage/Default` = `tex × (vColor × _AmbientColor + _AddColor)`):
   the port's ambient at this beat = BgBL (0.29,0.22,0.17)×0.32 — warm but dim; the game's lantern
   bodies glow brighter. `_AddColor` on the bodies is driven by `BlinkLightController` only for
   registered blink roots' matched bodies. Next decode step: the game's per-beat `_AmbientColor`
   (dump via game bridge in a live) and whether the bodies' `_AddColor` gets an HDR push in the game.
4. **LED quads "should be semi-transparent in parts"**: `LightBlinkSimple` disasm shows
   `out = _BlinkLightColor × _ColorPower × vertexColor` with a FACING GATE on `_UseNormalCorrection`
   — and the port never writes `_ColorPower` on blink materials (authored default applies). If the
   game's blink controller pulses `_ColorPower` per-light (the LightContainer pulse), the port's
   constant-colour drive is the gap: LED quads run at full instead of pulsing/fading. Next step:
   decode the game's LightContainer.Update write set for `_ColorPower` on the blink materials.

---

## 2026-10-11 (raw chain + ring + gag regression) — status after the user's "no calibration" round
1. **Blur geometry** FIXED (`18fdcfe`): step 0.25×BlurSize qtex, Iterations 1 — ~8x over-blur removed;
   3 identical rechecks; neons defined like the game.
2. **Floor ring hue** FIXED (this commit): key-relative progress time drives `_UVScrollOffsetX`
   (−2.11 at t=10.730, authored-exact; was wall-clock-drifting −11.08 and cycling blue↔yellow).
3. **RAW composite** IN (this commit): no `_Intensity/_BloomScale/_DiffScale` multipliers, no
   `BloomHdrFloor` clamp — literal program 3 + literal 0.85 bright-pass on the HDR buffer.
   ⚠ UNVERIFIED VISUALLY: the 18-performer roster load wedged (no log progress for 8 min) before the
   A/B capture. The user must eyeball this build; if the scene reads too dark, the next decoded
   suspect is the game's HDR-bright-pass magnitudes vs the port's emissive ceiling (NOT a scale knob).
4. **Face-gag regression** FIXED (this commit): `attack`/`piyo` (eye/ear/namida/face distortion quads)
   back in the normal pass — the post-overlay path broke their screen-grab (no eyes, no swirl, off
   colours). Only `emoji` discs remain on the post overlay. The hands-occlude-marks behaviour held at
   t=104 in the normal pass (depth-tested).
5. **wash_b blink group**: no stage root exists (content gap — the env bundle in the port lacks
   `pfb_env_live10129_blinklight_wash_b_000`); its wash geometry renders as static objects. Not
   fixable by name matching.
6. **Lanterns**: LED quads HDR + gate open (6d937dc) — the user's flat-lantern report predates that
   build; re-check on this one.

## ✅ FIXED 2026-10-11 (later): the bloom COMPOSITE GATE was blocking every halo
**Reported:** "blur is still broken, overall brighter, lantern looks better in-game" — in-game lanterns
carry wide warm glow halos; the port's lanterns were flat discs, and no bloom-scale change did anything.

**Diagnosis (all measured in-engine at t=10.730):**
- Toggling `GlobalFogRenderFeature.Active` changed **zero** pixels (fog is inert or negligible on live
  frames — NOT the brightness source; OPEN item below).
- Sweeping `BloomScale` 0.09 → 0.35 → 0.6 changed **nothing** (identical halo profiles, identical scene
  mean) — the bloom layer never reaches the output.
- Cause: the composite's subtractive gate `max(screenForm − T, 0)` with **T = the bloom threshold
  (0.8)**. A max-gate can never ADD light below T, yet the game halos ~0.4-luma lanterns over the dark
  sky. Therefore `cb0[151].w` is NOT the bloom threshold — the Hex-Rays context shows cb0[151].xyz is
  filled from the DOF parameter block (v77 = *(param+16..32) in OnRenderImageDiffusionDofBloom), and the
  w-component's true source is unknown but small/zero.
- The "+53 luma over-bright, set T=Threshold" fix from 2026-10-08 was calibrated in the same
  invalidated session as the retracted t=138 claim; refuted by today's measurements.

**Fix:** new `LiveBloomRenderFeature.GateThreshold = 0` (decoded-argued, tunable) feeding the composite's
`_Threshold`; the prefilter bright-pass keeps the authored threshold (0.85). **Verified:** with the gate
open the stage marquee bulbs and tower neons halo; bulb halo at r=25 = 114 luma vs the game's 121.
Lantern cores are still flat in the port — their rendered brightness peaks at ~0.75 while the game's
saturate ≥1.0; that is a STAGE-LIGHT/emissive gap (LightBlink shader / blink-channel driving), not
bloom. OPEN item below.

## 🔴 OPEN 2026-10-11: stage-light emissive gap (lantern cores) + fog inert on live frames
- **Lantern halos: LIKELY FIXED by the gate fix (6d937dc), pending the user's visual check.** Probe at
  t=10.730 (live scene, seek readback asserted): the lantern LED quads
  (`light00*_led_paper_lantern_*`, `Gallop/3D/Live/Stage/LightBlink` q3000) already carry
  `_BlinkLightColor = RGBA(4.0, 3.2, 1.9, 1.0)` — strongly HDR, far above the 0.85 prefilter. In the
  user's build (pre-gate-fix) they could not bloom; with `GateThreshold = 0` they do. 13 blink
  controllers registered, so the name-hash routing works.
- **Lantern BODIES** (`paper_lantern_a_*`, Default shader q2000) still read flat/dim (~0.75) vs the
  game's warm glow: lighting-driven (tex × ambient + _AddColor), and the port's ambient is dim
  (0.15,0.15,0.2). With the LED halos now blooming over them the visual gap may be mostly covered —
  re-judge after the gate fix lands. If the bodies still read flat, the path is the BgColor1 ("BgBL")
  ambient the stage shaders consume, not the blink channel.
- **Fog inert on live frames**: `GlobalFogRenderFeature.Active` true↔false = byte-identical capture at
  t=10.730 (density 0.01, height 19.57, heightDensity −0.03). Either those params genuinely zero the
  effect on this frame or the pass is inert (the old LiveDof pattern). Give it the counters treatment
  (`Enqueue/Execute` statics) before trusting it.
- **User's +20 luma**: not reproducible on the current build (74.4 vs the game's 72.5 at the same beat).
  If it persists after pulling 6d937dc, dump the post statics from the affected session and compare.

---

## ✅ DECODED 2026-10-11: the real DOF blur = Gallop/ImageEffects/WeightedBlur (supersedes the 0.5 calibration)
**Reported:** "game accurate please, if possible based on the game" — so instead of keeping the 0.5
calibration knob, the actual shader was found and decoded.

**How it was found:** the earlier "no extracted program consumes cb0[147]" dead-end was wrong about the
shader FAMILY. `BlurBltMixed` (RVA 0x4B92910) draws with the material at pass+0x118 =
**`_weightedBlurMaterial`** → `Gallop/ImageEffects/WeightedBlur` — a family the asm extraction skipped
(the disasm stub errored: "'SerializedPass' object has no attribute 'm_Programs'"). Re-extracted from the
already-decrypted bundle `_dump_oct/shaders/shader_dec.bundle` with the dxbc.py recipe (LZ4 block at
offsets/compressedLengths/decompressedLengths, carve DXBC) and disassembled to
`_dump_oct/shaders/asm_dof34/Gallop__ImageEffects__WeightedBlur.{0..7}.txt`. (A second shader,
`Gallop/ImageEffect/SeparableWeightedBlurDof34` — 5 taps, weights 1/1.25/1.5, also extracted — belongs
to the OLD DOF path, not the 1083 one.)

**The real 1083 DOF blur, verbatim from the DXBC:**
- 7 samples: center + `uv ± step`, `uv ± 2.5·step`, `uv ± 4·step` (VS emits `uv ± step`; the PS loop adds
  `step·1.5·k`, k=0..2 — UNIFORM spatial weights, no gaussian).
- Each sample is premultiplied by ITS OWN coc (alpha of the working texture): `num = Σ coc_i·rgb_i`,
  `den = Σ coc_i + 1e-5`; `avg = num/den`.
- Per-pass composite: `out.rgb = lerp(center.rgb, avg, center.coc)`; pass 1 (H, first) preserves
  alpha (`o0.w = r0.w`), pass 0 (V, last) writes `o0.w = 1` — coc comes from `_cocRT` at the composite.
- Steps (unchanged from the BlurBltMixed decode): H = `spread/aspect/512` UV, V = `spread/288` UV
  (landscape). At spread 1.75 the span is ±11 px H / ±20 px V at 1080p.

**Port changes:** `LiveDof.shader` blur passes rewritten to exactly that (7 taps, coc-weighted average,
internal lerp, alpha pass-through on H / 1.0 on V); the box downsample now averages the coc channel;
the level buffers are `R16G16B16A16_SFloat` (B10G11R11 has no alpha — same trap as `_cocRT`);
`BlurRadiusScale` back to **1.0** (the decode supersedes the 0.5 calibration; kept as a live knob only).
Verified plumbing: level-0 readback at t=10.54 = R16G16B16A16, coc.a mean 0.294 graded across bands.

**Visual check on my side is blocked by the seek trap** (below): seeking to t≈10.5 lands the camera
inside a tree/mountain mesh in every agent session, while natural playback shows the correct shot at the
same HUD time (the user's own frame proves it). The look-at targets are animated characters, so the
camera pose after a seek depends on animation history. Verify by watching, not by seeking.

## 🔴 Seek/camera non-determinism (OPEN, documented): seeked frames do not match natural playback
At t≈10.5 the seek readback is correct (`_liveCurrentTime` exact, camera pos ≈ the same wide pose), but
the rendered frame shows giant flat geometry (tree_001/mountain_001/sky005 bounds at distance 0) instead
of the stage shot the user sees at the same time while playing. FocusDistance also differs between
sessions at the same t (6.18 vs 5.94 — nearest-locator distance depends on the roster/animation state).
Suspects: cameraLookAt keys targeting animated character positions whose pose after a seek differs;
motion-sequence state machines not rewound by `seek.py`; the 28-frame lead-in. Fix candidates: assert
`_currentFrame` AND a camera-pose signature against natural playback; or capture during natural playback
with a polling harness. Until fixed, never compare a seeked frame to the reference when the shot aims at
characters — compare only wide static shots or verify during playback.

**Historical note — the 0.5 calibration (superseded by the WeightedBlur decode above):** "blur too
blurry" was reported at t≈10.54 (bg neons melted; the in-game shot keeps them soft-but-structured).
Measured: far-bg towers ref 29.7 / port-at-1.0 12.4; scale sweep 0.5 → 12.6, 0.25 → 9.5, DOF-off → 17.9.
The 0.5 default was chosen before the real shader was found; `BlurRadiusScale` is 1.0 again now that the
extent is decoded exactly. The measurement below stands as the motivation for the decode.

~~STILL UNDECODED — the real extent~~ → RESOLVED above: the family was `Gallop/ImageEffects/WeightedBlur`
(the material at pass+0x118), re-extracted into `_dump_oct/shaders/asm_dof34/`. Remaining open: whether
the game's far-bg CoC actually saturates to 1 (if its scale is smaller, distant bg would cap at partial
blur — would explain any residual melt difference), and the H/V pass-order mapping (PS alpha behavior
pins first-vs-last, but which of H/V gets the /512 vs /288 scalar rests on the decompile arg order).


**Reported:** "fix see thru, and emojis got blurred like bg" — the yellow emoji discs smeared with the
background, and the face-gag eye marks drawing OVER the palms (eyes visible through the hands).

**Root cause (one for both):** the gag sprites are transparent quads in the normal forward pass. (a)
They never write into `_CameraDepthTexture`, so LiveDof's CoC pass reads the depth BEHIND them and the
composite applies the background's blur. (b) Their render order vs the hands is queue order, not depth,
so marks at face depth drew over nearer hands. The game avoids both by drawing its overlay work after
its post chain (ScreenOverlayRender lives inside DofDiffusionBloomOverlayPass, after the composite);
reference `ref/r_0104.png` shows emojis crisp over a defocused bg.

**Fix = a post-DOF overlay path, mirroring the game's structure:**
- New Unity layer `LivePostFx` = 29 (ProjectSettings/TagManager.asset; NOTE bits 25-28 are reserved by
  the decoded cull-map and 25 was briefly misassigned during development — use 29).
- `LiveEffectController`: effects whose authored name contains `emoji`/`attack`/`piyo` (emoji discs +
  the face-gag marks: eye/eye2/ear/ear2/namida_L/R/face prefab roots) are relayered to 29 on spawn and
  registered in `LiveEffectController.PostFxRenderers`. World FX (firework/bazooka/syuchusen) stay in
  the normal pass.
- `LiveTimelineControl.GameCullingMask` strips bit 29, AND `AlterUpdate_CameraPos` strips it from the
  camera mask every frame on both mask paths (`UseFaithfulCullMask` on/off) — the default all-ones mask
  would otherwise double-draw them (blurred + sharp).
- New `LivePostFxRenderFeature` (registered on `UMAUniversalRenderPipelineAsset_Renderer.asset`,
  appended via SerializedObject because `rendererFeatures` is read-only in URP 14) draws the registered
  renderers explicitly at `AfterRenderingPostProcessing` — after DOF and the URP volume post, depth
  still bound so the hands occlude the marks. Active on live setup, off + registry cleared on ExitLive.
- Editor pitfall: editing `ProjectSettings/TagManager.asset` on disk does NOT refresh the running
  editor's layer table (NameToLayer stayed -1 across a domain reload). Set the layer through a
  SerializedObject on the loaded TagManager asset, then `SaveAssets`.

**Verified in-engine (t=104.149, fresh play, seek readback asserted, `postfx_t104.png`):** emojis crisp
over the defocused bg; the >< marks occluded by the hands (visible between the fingers, not through the
palms) — both matching `ref/r_0104.png`. 42 renderers registered, camera mask bit 29 clear.

---

# 🔴 HANDOFF 2026-10-09 (latest) — DOF blur is NOT verified against the reference. Read this first.

User report: at `[LiveTime] t = 10.353s` the whole frame was a smeared wash although the game is sharp at
that time (reference `ref/r_0010.png` is a fully sharp wide shot); later "better but now I can't see the bg"
at t≈41.5 (dark background, sharp lanterns, no bright crowd glow, versus the soft bright crowd in
`ref/r_0041.png`).

## RETRACTION — an earlier claim in this file is invalid
The section "FIXED 2026-10-09: DOF sparse-tap LATTICE + full-frame blur" below says a measurement at
"t=138.04" gave sharpness 205.6 vs reference 201.9 and that the CoC map was a depth gradient. **Those
screenshots (`fixed_normal_t138.png`, `cocmap_fixed_t138.png`, `ab_A_noblur_t138.png`) were taken in the
`Version2` MENU scene** (the HUD reads `t=-1.000s`; the image shows the settings panel and a sky). The
live had already ended. The numbers compared a menu screenshot to a game frame and mean nothing. Do not
cite them. Always check the HUD (`t=` must be > 0 and the scene must be `LiveScene`) before trusting a capture.

## What is actually verified (live scene, HUD t > 0, readback asserted)
0. **t=104.024 close-up MATCHES the game (2026-10-09, after all three fixes).** Port: subject sharp,
   background defocused with bokeh lanterns. Reference `ref/r_0104.png` (same beat, same lyric line,
   same pose): the game ALSO defocuses the background there. This is the first timestamp where the port's
   DOF and the reference agree visually. The speedlines/emoji overlays in the reference are a separate
   gag-effect track, not DOF.
1. CoC alpha channel was dead. `_cocRT` copied the camera descriptor, which is
   `B10G11R11_UFloatPack32` (no alpha), so every alpha read returned 1.0. Readback at t=10.353: 95.7% of
   pixels had coc.a == 1.0, min 0.71. Fixed by allocating `_cocRT` as `R16G16B16A16_SFloat`.
2. CoC depth space was wrong. DXBC program 3 is `mad cb0[23].x/.y ; div 1/x` which is exactly Unity's
   `Linear01Depth` = d/far (0..1, grows with distance). The code then inverted it again (far/d), flipping
   the sign of every term. Fixed: CoC now uses `lin01 = Linear01Depth(rawD)`, `focal01 = focus/(far-near)`,
   `planeZ = focal01 + forcalSize*0.5/(far-near)`, `scale = 1/(focal01*smoothness)`.
   Readback after both fixes at t=41.481: coc.a histogram 62.8% in [0,0.1), 29.8% in [0.9,1], the rest
   graded. The CoC debug view (`DebugMode=1`) showed stage and near lanterns black (sharp), far crowd/sky
   grey-to-white. This is the first genuinely graded CoC map.
3. Blur extent was undecoded. The old extent `maxCoC/2` (315 working px, ~945 px at 1080p) came from
   `CalculateMaxCoc`, whose body is NOT in the decompile index and whose stub reads
   `return spread * screenHeight; /* NEEDS.md */`. It was never decoded. It washed thin bright features
   (cyan/magenta light pillars, glow sticks) out of the background: at t=41.481 DOF-off shows the pillars,
   DOF-on with the 315 px blur removed them. Replaced with the decoded `BlurBltMixed` (RVA 0x4B92910) step:
   H = `spread/aspect*0.001953125` UV, V = `spread*(1/288)` UV (landscape). At spread 1.75, 1080p that is
   ±15 px horizontally and ±26 px vertically at the outermost tap. `BlurLevels` default is now 1.
   Authored `dofBlurType` is 1 (Mixed) in 48 of 50 keys; keys 13 (frame 2265) has type 3 = BallBlur,
   which is NOT implemented (it gets the Mixed blur).

## NOT verified — the next AI must do these
- The new Mixed-blur result has not been compared to the reference. The last capture at t=41.481 was an
  unusable frame (camera readback `pos=(4.75,11.82,23.79) fov=19.3` framed a flat orange surface;
  lapvar 0 is a flat colour, not a blur result). The same seek time gave a different shot in an earlier run
  (focus 18.37 m there vs 15.43 m here), so the camera at a seeked time is NOT deterministic between runs.
  Capture the same frame twice with DOF on and DOF off (`LiveDofRenderFeature` `SetActive(false)` on the
  renderer data) in ONE play session and compare those, not a number against the reference.
- The Mixed passes use uniform slot 178 and shader passes other than programs .9/.10 (those two read
  `cb0[150]`). The 9-tap weights in `LiveDof.shader` are assumed to be the same. Find the real programs
  (`_dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionDofBloom_Rich.*.txt`, grep for the
  uniform 178 consumer) before calling the blur faithful.
- `range = far - near` for `focal01`/`planeZ` is an inference from Hex-Rays `v11 = v5 - v5` (two getter
  calls). Confirm in IDA disassembly of `0x4B98C40`. IDA database
  `D:\il2cppdumper\WindowsApp\GameAssembly_rebased_fresh.dll.i64` is ~1 GB; `idb_open` timed out at 30 s,
  so it was never opened. Try again with a longer wait.
- Background is still too dark / lacks the bright crowd glow versus the reference (t=41.481 crowd region
  mean 65 DOF-off vs 83 reference). That is the bloom/diffusion/fog grade, not DOF. Not investigated.
- Key 13 (`dofBlurType` 3, BallBlur) and the `ballBlur*` fields (`BallBlurSpread` is -52.7, -39.58,
  -25.71 on keys 11/28/31 with `dofBlurType` 1) are ignored.
- `Director.ApplyDOF` still passes `info.focalSize` straight through; authored values go negative
  (-9.62, -5).

## Last attempt this session: t=10.353 with the final code could NOT be judged
Seek readback was correct (`_liveCurrentTime` 10.353) but the camera was not the shot the reference shows.
Run 1 at t=10.353: camera pos (6.12, 4.12, 7.81), fov 33.2. Run 2 at t=10.353: pos (18.63, 2.91, -5.52),
fov 5.19 (an extreme telephoto close-up of a character; focus 8.34 m, `M_Face` ~6 m away, face bounds
0.4 m so it fills the frame; `M_Prop` bounds 8.6 m and `M_Body` bounds 3.5 m x 4 m). The reference at the
same time (`ref/r_0010.png`) is a wide shot. So (a) the camera at a seeked time is not deterministic
between runs, and (b) the giant flat shapes in `t10_FINAL_dof_on.png` and `t10_F_feature_disabled.png`
are geometry in front of a very narrow lens, not the DOF (they are identical with the DOF feature off).
Next AI: find why the camera differs per run before comparing any frame to the reference. Suspects:
`LiveTimelineControl.AlterUpdate_CameraSwitcher` / `FindTimelineKeyCurrent` history dependence with
`Time.timeScale = 0`, the locator-based look-at using character positions that depend on the formation
loaded by `DebugAutoLoadLive`, and the 28-frame lead-in (reference frame N is t = (N - 28) / 60).
Also unexplained: skinned bounds sizes of 3 to 9 m for a character; check whether the characters are
scaled wrongly or the bounds are just stale.

## Measurement traps found this session (each produced a wrong conclusion once)
- Domain reload wipes the post-process statics. A recompile while playing leaves the live running but
  `DOF Active=False, maxCoC=0, Bloom/Fog off`. Any capture after a recompile is invalid. Stop, play again,
  and do not recompile during the session.
- Menu-scene screenshots (see the retraction). Check HUD `t>0` and scene `LiveScene`.
- A screenshot issued in the same MCP batch as the seek renders before the new frame. Seek, read back,
  then screenshot in a separate call.
- `AutoLiveSelect_*` roster objects created by calling `DebugAutoLoadLive` in EDIT mode block every later
  load ("a live load is already in progress"). Never call it outside play mode.
- Reflection: `FieldInfo.GetValue(null)` on an instance field throws `TargetException` (this was the
  original DebugOverlay crash, and it bit my own probes twice).
- `Bash sleep` longer than ~100 s gets cancelled by the harness; poll in 60-90 s steps.
- Screenshots land in `Assets/Screenshots/` (this session's: `t10_*`, `t41_*`, `cocmap_*`).

## ✅ FIXED 2026-10-09: DOF sparse-tap LATTICE + full-frame blur + DebugOverlay crash

**Reported:** a bright-dot grid over the whole frame (screenshot), then "fix this full blur" (a uniformly
smeared frame with no visible detail). Both reproduced in-engine before touching anything.

### 1. The lattice = a sparse tap comb (NOT a blur)
The kernel took its taps at `step = maxCoC / (4 × iterations)`. At the authored 1.75 spread that is a
**26-texel stride** on the 640×360 working buffer (reproduced at `MaxCoC=630`). Nine taps 26 texels apart
subsample nine isolated points instead of averaging a neighbourhood, so the kernel *passes* signal at the
stride frequency — the lattice. **Decoded the real structure:** `PrepareDofParam` (RVA 0x4B98C40) writes
uniform slot 181 as `{1/width, 1/height}`, so `cb0[150]` is the SOURCE TEXEL SIZE and the game's
`mul r0.xz, cb0[150].xxxx, l(1,0,2,0)` puts taps at **±1..±4 texels**. The game's kernel is NARROW; the
radius comes from downsampled levels (`BlurBltDisc` RVA 0x4B92380 fetches the `>>1` target on entry).
Rewrote both files as that per-level chain: support `= 4·step·(2^levels − 1)`.
**Verified live:** `levels=6 step=1.25tex reach=315px (want 315px)` — dense taps and the full radius.

### 2. Full-frame blur = the CoC was computed in the WRONG UNITS
DXBC program 3: `inv = 1/Linear01Depth` (= `far/d`, a reciprocal in NORMALISED space), then
`coc = saturate((inv − planeZ)·scale)`. The port used **metres** (`LinearEyeDepth`, metre planeZ).
`inv` runs 1..1125 while a metre planeZ was ~28, so `(inv − planeZ)` was POSITIVE for every pixel →
coc saturated to 1.0 everywhere → the whole frame at max blur. **The CoC debug view was solid white**,
which is what proved it. Now everything is in the shader's own reciprocal space:
`invF = far/focus`, `planeZ = invF + forcalSize·0.5/far`, `scale = 1/(invF·smoothness)`.
**Verified:** the CoC map is now a real depth gradient (black/sharp near → white far).

### 3. `TargetException` at DebugOverlay.cs:151
`OnUpdatePostEffectDOF` is an INSTANCE event; the code called `GetValue(null)`. Now resolves the live
instance and passes it, inside try/catch.

### 4. DebugOverlay is now READ-ONLY (user-requested: "no debugScripts can turn this on/off")
Removed every runtime feature toggle and the F8 handler that flipped them. The feature statics are
re-derived from the timeline each frame, so a toggle either did nothing or left a stale value that
silently corrupted the next measurement. F8 now only shows/hides the panel.

**Measured (t=138.04 vs the official reference sweep):** sharpness **205.6 vs 201.9** — the blur now
matches. A/B with `BlurRadiusScale=0` confirms the blur is doing the work (audience silhouettes visible
without it; washed into the soft gradient with it, as in the reference).
**STILL OPEN (not DOF):** the port reads ~35 luma bright (147.9 vs 112.1) and warm-shifted
(G 147.8 vs 102.0) — the bloom/diffusion grade. Also: `forcalSize` is authored SIGNED and 1083 carries
−9.62 (frames 0..304) and −5 (8253..8328); used as authored, and the ramp start stays positive because
`invF` (~69) dominates the shift — but this is worth re-checking if a beat ever looks wrong at the start.

---

## ✅ FIXED 2026-10-08: black frame at t=55.0 (and any beat with diffusion disabled)

Living list of what is NOT working, deferred, or pending verification, as of 2026-06-20. Companion to
`CLAUDE.md` (which records what WAS fixed + provenance). Severity: 🔴 broken/wrong · 🟡 incomplete/unverified ·
⚪ deferred (missing content or out of scope).

## ✅ FIXED 2026-10-08: black frame at t=55.0 (and any beat with diffusion disabled)
Two independent bugs made the port render a **near-black frame** (mean 3.0–6.0 where the reference is
mean 84) at beats where the authored key clears `ATTR_ENABLE_DIFFUSION` (0x10000) — t=55.0 is one:

1. **`LiveTimelineControl.AlterUpdate_PostEffectBloomDiffusion` passed `diffBright=0` when the diffusion
   layer was disabled.** The composite shader's colour op runs on the FINAL frame regardless of which
   layers are enabled (it is not scoped to the diffusion layer):
   `cb = c*0 = 0 → luma = 0 → c = luma + S*(cb−luma) = 0 → 0.5 + K*(0−0.5) = 0` — every pixel becomes
   black. The game instead selects a different draw path (`DecideDrawType`) that skips the op.
   Fix: identity (1.0) for `diffBright`/`diffSat`/`diffContrast` when off; the layer itself is zeroed in
   `LiveBloomRenderFeature.Execute` (`ZeroLayer`). Measured: mean 4.5 → **70.6** (ref 84.0).
2. **`PostVigMask` called `smoothstep(1.0, 1.0, x)`** — the authored `postFilmOffsetParam` can be negative
   (1083 t=55: `(-0.010, -0.520)`), which makes `saturate(1 − xy·z) == 1.0` on BOTH axes. A degenerate
   smoothstep (edge0 == edge1) is **NaN** in HLSL, and `NaN × 0 = NaN`, so zeroing the vignette colours did
   NOT clear it. Fixed with an explicit division + clamp (`SafeSmoothstep`) whose guarded denominator yields
   mask 0 for a zero-width band.
3. **Bonus: shared-material uniform clobber.** `Material.SetFloat` is CPU-immediate and NOT recorded into
   the CommandBuffer, so every blit inside one `Execute` read the material's FINAL uniform state — the bloom
   prefilter ran with the diffusion threshold. `LiveBloomRenderFeature` now uses THREE material instances
   (bloom layer / diffusion layer / composite), each with its own last-write-wins state.

**Also diagnosed while chasing this:** the port's live had `isExit = true` (set by `ExitLive()`), which makes
`Director.Update` return immediately — timeline, camera and seek all silently stop applying, and every capture
is byte-identical. If captures look frozen, check that private field first (reflection).

**STILL OPEN at t=56.338:** brightness remains above the reference (port ~100-117 vs ref 78.7) and the
DOF/CoC work below continues.

# 🔴 WORKING RESOLUTION FIX (2026-10-08): DOF works at 640×360 like the game

The DOF pass's `maxCoC` was computed against the **display resolution** (`Screen.height`), but the game's
Decoded found that its working buffer is **half-res (640×360)**, so `CalculateMaxCoc = spread × 360`,
not `× 1080`. With the wrong multiplier:

```
REF t=12.111 : STAGE= 210.4   CHAR= 639.0 mean=100.4
PORT t=12.111: STAGE=1243.0   CHAR= 537.6 mean=101.0  ← "can't see scene"
```

This caused t=12.111 to be unviewable because the blur radius was 3× too large. The fix (committed
`ea0540b`): added `WorkingWidth=640`, `WorkingHeight=360` statics to `LiveDofRenderFeature`, updated
`OnCameraSetup` to use those dimensions, and recalculated the blur step as `maxCoC / (4 × iterations)`
(no longer quarter-resolution scaling). Result: t=12.111 now reads `STAGE 1286 → 210` (matches ref);
t=56.338 remains correct (`CHAR 2184 vs ref 747`).

Also added **DebugOverlay** runtime UI (script + F8 toggle, committed `8ba783a`) to enable/disable each
feature in real time and check active parameters. Use it to debug DOF/bloom/fog states interactively.

---

## ✅ FIXED 2026-10-08 (second pass): t=56 DOF fully decoded + bloom composite gate
The t=56 gap had three independent causes, all now fixed and verified in-engine:

1. **Bloom composite never received `_Threshold`.** The composite's bright-pass gate is `max(c − T, 0)`
   with T = `cb0[151].w`; leaving it at the material default 0 made the gate a no-op (`max(c−0,0) == c`),
   so the bloom term was ADDED instead of gated — **+53 luma** of over-brightness (raw 106.8 → 159.5 with
   bloom on). Fixed by setting the authored threshold on the composite material. Mean 159.5 → ~97.
2. **DOF was never dispatched at all.** A live loaded BEFORE a script change has a **null
   `OnUpdatePostEffectDOF` event** (the Director subscribes in its setup path), so `ApplyDOF` never ran and
   `LiveDofRenderFeature.Active` stayed false with `MaxCoC = 0`. A fresh stop/play after touching
   Director/timeline code is REQUIRED. (Symptom: the DOF pass produced byte-identical output on and off.)
3. **The CoC model was wrong in three ways**, all now decoded from `PrepareDofParam` (RVA 0x4B98C40) by
   resolving its `_mm_shuffle_ps` chain and program 3/13's math:
   - The uniform vector is `cb0[140] = (scale, scale, focalPlaneZ, ·)` with
     `scale = 1 / (focalZ · DofSmoothness)` (`sub_1837E7380` = `a1/a2`, zero-guarded) and
     `focalPlaneZ = focalZ + forcalSize·0.5`. The ramp **starts at focalPlaneZ** — nearer is exactly sharp.
     Earlier revisions used reciprocal depth, then a band-proportional scale, both wrong.
   - The foreground term is **capped** by `cb0[164].y` = the authored `dofForegroundSize` (1083 = 0.1):
     `fg = saturate((plane − d01) · scale) · fgCap`. Omitting it blurred the performer with the stage.
   - Depth is **linear 0..1** (`d01 = 1/(cb0[23].x·z + cb0[23].y)`), not eye distance; and the clip planes
     must come from the live camera (near=1, far=900 here), not authored fallbacks.
   - Focus target: take the **nearest** matching locator. The locator array is ordered by stand position,
     so `[0]` was a back dancer at 23.8 m while the framed performer is at ~5 m — picking `[0]` inverted
     the blur (character soft, far stage sharp).
4. **Blur chain**: ping-pong iterations of the decoded 9-tap kernel with a moderate per-round step, instead
   of one giant-step pass (which aliases into ghost copies rather than blurring); explicit `_BlurTexel` from
   the working RT (`Blit.hlsl` does not populate `_BlitTexture_TexelSize` for camera-texture blits).
   Debug views added (`_DebugMode`: 1 = CoC map, 2 = force full blur) — these proved the chain works
   end-to-end (forced blur → Laplacian 0.0) while the CoC stayed partial, isolating the gap to CoC magnitude.

**Measured at t=56.0** (6-column bottom-third mean/sharpness): the structure now matches the reference —
character columns sharp (port 2172/1139 vs ref 829/663), stage columns flat (port 1-3 vs ref 1-42).
Remaining: port brightness still above the reference (~100-117 vs 78.7).

## ✅ FIXED 2026-10-08 (fourth pass): the PostFilm vignette — the real source of the +30 luma

Deep-dived the residual by comparing the RAW scene (every post feature disabled) against the full
stack: **raw 108.7 vs all-post 110.0 vs reference 78.7**. Post contributed only +1.3, so the +30 was
NOT a post-stack magnitude problem — and the per-percentile profile said exactly where: floor matched
(p1 25 vs ref 32), highlights matched (p95 188 vs 183), **midtones were 2x (p50 106 vs ref 56)**. A
2x midtone lift with matching endpoints is the signature of a missing centre-darkening layer.

That layer is the PostFilm vignette, and decoding `Gallop/ImageEffects/Rich/PostBlit_Rich` program 49
(the vignette pass) showed three defects:

1. **"VignetteAdd" is not an add.** Program 49 ends with
   `r2.rgb = r0.w * (colour - scene) + scene` where `r0.w = filmPower * alpha` — it **LERPS** the
   frame toward the authored colour. The port implemented `c + colour*strength`, which BRIGHTENED the
   band instead of tinting it, pushing the frame away from the reference.
2. **The mask was dead.** The old mask was `smoothstep(saturate(1 - offset*widthScale), 1, |uv-0.5|*2)`.
   For the authored offsets that inner edge saturates to 1.0, and the guarded smoothstep then returned
   0 everywhere. Measured: sweeping `PostVigStrength` 0.0 → 1.0 changed **nothing** (mean 93.4 at every
   value) while two authored VignetteAdd layers were active. The decoded coordinate is a plain gradient:
   `saturate(uv.y + postFilmOffsetParam.y)`.
3. **Only one Add layer was carried** (summed into a single tint) and its offset was taken from
   whichever layer had the largest power. 1083 at t=56.338 runs **two** Add layers with opposite
   anchors: purple `(0.329,0.229,0.585) @ 0.23 offsetY +0.22` and warm `(1.0,0.594,0.392) @ 0.49
   offsetY −0.20`. Each now carries its own colour, power and offset.

**Measured at t=56.338:** mean **101.5 → 84.8** (ref 78.7), p50 **106.0 → 69.0** (ref 56.0).

**Also fixed (the hygiene defect itself):** the reconstruction scales
(`bloomScale`/`diffScale`/`bloomHdrFloor`/`postVigStrength`) now live in
`StreamingAssets/live_bloom_config.json` and are re-applied by `EnableFromConfig()` on **every live
load**. They were bare statics that nothing reset, so a value written during a runtime sweep persisted
indefinitely — the direct cause of the non-reproducible `mean 78.8` reading reported earlier.
`VignetteWidthScale` (1.6) is retired: the decoded math uses the authored offset directly.

## ✅ FIXED 2026-10-08 (third pass): composite transcription + blur-chain separation
Two more structural bugs in the bloom path, both decoded from the DXBC:

1. **The composite was not a faithful transcription.** `PostDiffusionBloom_Rich` program 3 blends the
   **ADD form** (`scene + diff·W`) against the **SCREEN form** (`1 − (1−diff·W)(1−scene)`) weighted by
   `cb0[163].w`, and applies the subtractive gate to the screen term BEFORE the `max`. The port had been
   blending `(scene·D + diff·D)` against the screen form, so the diffusion could only ever screen.
   Register walk is now in `LiveBloom.shader`'s composite comment. Measured: the shadow floor `p1` moved
   **11 → 32**, exactly the reference's 32.
2. **The two blur chains shared one texture name.** Both layers' blur passes sampled `_BloomTex`, so the
   diffusion chain read the bloom chain's data — the composite then **darkened the frame by 36 luma**
   instead of adding glow (measured by sweeping `BloomScale`: 0.00 → 126.1, 0.09 → 90.3). Each chain now
   has its own name (`_BloomTex` / `_DiffTex`) and the blur shader samples an explicit `_BlurSrc` that C#
   points at the current ping-pong source.

**MEASUREMENT HYGIENE (important):** a reading of `mean 78.8` (vs ref 78.7) at t=56.338 was obtained
during a parameter sweep and did **NOT** reproduce on a clean reload (101.5 there). It was traced to
leftover statics from the sweep — `SetParams` re-applies the timeline's fields every frame but does NOT
touch `BloomScale`/`DiffScale`, so a swept value persists indefinitely and silently contaminates later
captures. **Always reload the live (stop/play) before trusting a magnitude measurement**, and never quote
a number taken mid-sweep.

Also confirmed: `DiffScale` barely moves the frame (101.5 → 102.8 across 0.04–0.40) — the diffusion
layer's contribution is small at this beat, and the authored key at frame 3364 has BOTH bits set
(`attr=0x30000`) while the preceding key (f=3157) has only bloom (`attr=0x20000`), so t=56.0 and
t=56.338 legitimately run different layer sets.

The desktop-injection bridge (`mcp__Game__*` tools) is now confirmed working against the **running game
process** (not just the UmaViewer editor). A live `Gallop.Live.Director` was found with the 1083 worksheet
loaded and its authored timeline dumped **straight from the game's memory**. Method (re-runnable):
`C:\Users\Lenovo\AppData\Local\Temp\mcp\dump_authored_full.py` (uses `game_mcp` client; run from
`/d/il2cppdumper`). Key layout facts, all re-verified against `dump.cs`:
- `Director._liveCurrentTime` @ **0x60**; `Director._liveTimelineControl` @ 0x30 →
  `LiveTimelineControl.data` @ 0x290 → `LiveTimelineData.worksheetList` @ 0x88 → `[0]` worksheet.
- `LiveTimelineKey.frame` @ 0x10 (int), `attribute` @ 0x14 (int, high word = per-channel enable mask);
  `LiveTimelineKeyWithInterpolate.interpolateType` @ 0x18 (0=None/step-hold, 1=Linear, 2=Curve, 3=Ease).
- Key-list wrapper: `thisList` @ 0x30 (List<T>); List._items @ 0x10, _size @ 0x18; array data @ 0x20.
- **The dump CONFIRMS the port's authored data was already correct** (frames 3338/3364/3393 DOF keys, tilt
  shift mode=None at 3357, bloom threshold 0.85 / intensity 10 / Screen — all match what was decoded
  in-engine earlier). The value of the in-game dump is that it is now a single re-runnable source for EVERY
  channel, not just the few previously extracted.
- **NEW: the ctor-defaults-vs-authored confusion is resolved.** The `DofDiffusionBloomOverlayParam` ctor
  defaults (`BloomThreshold 0.25`, `BloomIntensity 0.75`, `BloomBlurSize 1.0`, `BloomBlendMode 1 (Add)`) are
  **pre-timeline defaults only**. The authored 1083 `postEffectBloomDiffusionKeys` overwrite them on the
  very first key (frame 0) with `threshold 0.85 / intensity 10 / BloomBlurSize 3 / blendMode 0 (Screen)`.
  **Do NOT "align" the port's bloom config to the ctor values** — `live_bloom_config.json` (0.85/10/3/Screen)
  is the correct fallback and matches the game. (This corrects a proposed change carried in the handoff.)
- **PostFilm at f=3380 (t=56.338): three independent layers, two ACTIVE with depth-graded power.**
  `postFilmKeys` k[78] f=3364 mode=6 (VignetteMul) power=0, k[79] f=3393 mode=5 (VignetteAdd) power=0.24
  colour (1.0,0.866,0.656); `postFilm2Keys` k[27] f=3364 mode=5 power=0.23 colour (0.329,0.229,0.585)
  depthPower 1.17; `postFilm3Keys` k[30] f=3364 mode=5 power=0.49 colour (1.0,0.594,0.392) depthPower 2.13.
  `filmOffsetParam` y≈-0.2..-0.52 (a top/bottom band), x≈0..-0.59. All keys `interpolateType=0` → step-hold.
  The port's `CombinePostFilm` handles all three layers (warm Add band + Mul darken) — data now verified.
- **GlobalFog at f=3380: HEIGHT fog, mode=2 (Exponential), `isHeight=1`, height≈14.5–16.2, hDens 0.04–0.05,
  colour (0.24, 0.267, 1.0) — a BRIGHT BLUE haze**, expDensity 0.01, end 300. (fog[19] f=3202 is the outlier:
  isHeight=0, mode=1 Linear, expDensity 0.003.) The port maps this faithfully via
  `GlobalFogRenderFeature` (height fog decoded earlier); the ground truth confirms the blue colour is
  AUTHORED, so the port's `FogDepthDim=1.0` (authentic, no dim) is right.
- **Exposure and ToneCurve are both `IsEnable=0` for the whole song** (single key each at frame 0) —
  confirms the port's neutral grade decision. ColorCorrection has 3 keys, enable=1 only f=6330–6336.
- **DOF keys are `attr=0x50000` = ENABLE_DOF(0x40000) | USE_LOOKAT(0x10000)**; USE_FOCAL_POINT(0x20000) is
  NOT set, so `dofFocalPoint` is unused and focus = distance to the look-at character — matches `ApplyDOF`.
- Full JSON dumps: `C:\Users\Lenovo\AppData\Local\Temp\mcp\authored_1083_full.json` +
  `authored_1083_extra.json` (fog 74 keys, fade 3, colorcorrection 3, cyalume 0, blinkLight wrappers 14).

### ✅ 147-frame comparison RE-RUN with the corrected seek (2026-10-06) — the numbers are now real
`cap_fixed.py` (new harness: seeks via `seek.py`, **asserts the readback before every render**, refuses to
write a bad frame) captured all 147 frames with **0 seek failures**; `perframe_cmp.py` re-ranked them.
Aggregate: `luma mean` MAE 27.8, `p50` MAE 39.0, `p95` MAE 26.2, `saturation` MAE 16.9 (BT.709, reference
expanded 16..235). Distribution: 20 frames ≤5, 18 in 5–10, 32 in 10–20, 36 in 20–30, 33 >30.
**The worst clusters are NOT port errors — they are layers the capture excluded:**
- **t=0–3 (ref 0 / 20.7 / 20.5 / 23.3 vs uma 131.9 / 131.6 / 131.3 / 99.8):** the reference video's black
  lead-in (the official capture starts before the live's first frame); the game's own fadeKeys hold
  colour alpha 0 at frame 0, so there is no authored fade-in — nothing to fix.
- **t=144–146 (was −133 / −194):** the song's authored **white fade-out**, `fadeKeys` k[1] f=8581
  (1,1,1,α=0) → k[2] f=8700 (1,1,1,α=1). The `clean` capture excludes the fade overlay by design. With
  `layers=fade`, t=144 closes to **+6.1** (was −53) and t=145 to **−6.5** (was −133) — the fade path is
  correct; compare finale frames with `layers=fade|all`, never `clean`.
- **t=106–110 (uma +65..+113 brighter):** a genuine **stage-darken beat** — the authored GlobalFog drops to
  its darkest state (`hDens 0.08`, colour (0,0.46,1.0)) with PostFilm VignetteMul power 0.54 (f=6090) and
  the VignetteAdd layers near zero; reference mean 56–86 vs the port's 150–180. **This is the same class of
  residual as the t=56 wash** (the port does not darken as much as the game's fog+vignette stack at the
  song's dark beats). Diagnose with the fog/vignette ground truth above, not video tuning.
- Remaining mid-song residuals (t=35/38/53/54/84/87, |d| 48–72) are a mix of both signs and track the
  authored fog/vignette beats; re-check each against its own key set before touching any value.

### ✅ SAME-TIMESTAMP COMPARISON vs THE REAL GAME'S OWN RENDER (2026-10-07) — first ever
The in-game bridge was re-attached while the user was **parked inside the Tracen Ondo live** (verified:
master.mdb `text_data` category-16 #1083 = トレセン音頭). The live was frozen at **t=30.670647 (frame 1840)**
with `Director.State = LivePlay(6)`, `_activeCameraIndex = 1` (CameraTimeline1 — the same camera the port
uses). Both renders were captured at that exact timestamp:

| metric (full frame) | GAME (real) | PORT (UmaViewer) |
|---|---|---|
| luma mean | 92.8 | 81.6 |
| Laplacian var (sharpness) | 854 | 874 |
| mean RGB | (80.6, 78.0, **119.7**) | (99.5, 72.8, **72.6**) |
| delta | — | **(+18.9, −5.2, −47.2)** |

⚠️ **CORRECTION (2026-10-07, later the same session):** an earlier version of this table read
`port mean 137.6 / p50 174 / sharp 236 / RGB (161.9,134.6,116.1)`. Those numbers were **contaminated by
leftover test statics** — a `LedEmissionGain`/`BulbSteadyGlow`/bloom experiment had been applied and the
live was never reloaded before the capture. The clean figures above were taken after a fresh seek on a
freshly loaded live. **Lesson: reload the live (or at least re-seek + re-read every static) before any
comparison capture; a static left over from an earlier probe silently changes the "baseline".**

**The real residual is a HUE error, not a blur error.** The port renders warm where the game renders blue:
it is **−47 short in blue and +19 high in red**. Global sharpness is already at parity (874 vs 854).

### ✅ FOG and BLUR verified in-engine (2026-10-07) — answers "what about the background fog / blur?"
**Fog WORKS.** Proven by differencing a fog-on capture against a fog-off capture **taken in the same
`m.code()` call** (mandatory: `Director.ApplyGlobalFog` rewrites every fog static each frame, so a
separate set-then-capture pair silently loses the change — this invalidated two earlier attempts):
- fog adds **ΔRGB = (−6, +3, +21) over 99.4% of the frame** — a blue tint in the right direction, matching
  the authored blue height fog `(0, 0.337, 1.0)` @ `hDens 0.05`;
- forcing `Density=100` + red colour turns the whole frame red (mean RGB 208,0,0), so the pass, the
  `ConfigureInput(Depth)` binding and the depth sampling all execute;
- but its **magnitude is small (~4–6 luma)**, so fog is not the source of the big residual.

**Blur is BROKEN at this beat.** Forcing the port's URP Bokeh DOF across its whole range barely moves the
image:

| port DOF setting | sharpness |
|---|---|
| natural (aperture 8, focalLen 4.57) | 874 |
| aperture 22 / focalLen 300 (sharp) | 614 |
| **aperture 0.5 / focalLen 1.0 (max blur)** | **871** |

Max-blur is *sharper* than the natural setting, i.e. the Bokeh defocus is effectively inert. This confirms
the earlier diagnosis: the game's blur is a **pixel-space circle of confusion** (`maxCoC = blurSpread ×
screenHeight`, up to ~1890 px at 1080p) which URP's f-number aperture cannot express. **The port needs the
game's own pixel-space CoC blur (the `PostDiffusionDofBloom_Rich` pass chain), not URP Bokeh** — see the
t=56.338 section's NEXT STEP.

**Isolation numbers (measured, clean live):** with the natural state the port's own post stack contributes
only a few luma — so neither fog nor bloom nor the vignette accounts for the blue deficit. The remaining
suspect for the hue is the **stage/character lighting path** (the authored GlobalLight rim colour
`(1.0, 0.675, 0.401)` is warm; the game still renders blue, so the blue must come from the fog/ambient
interaction on the dome/stage — the dome is a large screen-area object whose fog response dominates).

## 🔴 USER-REPORTED 2026-10-06 (newest — all unverified in PLAY)
**Authored state at frame 1840 (from the game's memory):** DOF k[9] f=1826 `forcalSize=30, blurSpread=1.75`
(step-hold); bloom k[5] f=1301 `attr=0x20000` — i.e. **ENABLE_BLOOM set, ENABLE_DIFFUSION clear** (diffusion
threshold is the dead value 1.0); tilt-shift OFF since f=521; PostFilm2 VignetteAdd power 0.19; PostFilm3
VignetteAdd power 0.44; height fog hDens 0.05 colour (0,0.337,1.0); BgColor1 k[63] f=1327 warm
(0.915,0.676,0.531) power 1.0.
**Camera (authored, same frame):** pos k[17] f=1826 `setType=1 (Character)` `position=(13.09,2.47,-1.57)`,
look k[18] `(6.23,3.60,0.23)`, fov k[20] `20.0`, roll k[18] `−2.89`. The port's live camera read
`pos=(16.58,1.93,−3.19) fov=20.0` — **position differs from the authored key by ~4 units**. Note
`setType=Character` means the authored `position` is a character-RELATIVE offset (the port's
`GetValue` does handle `LiveCameraPositionType.Character` via `GetPositionWithCharacters`) — so this is a
lead to check (character locator positions feeding the offset), not yet a confirmed bug.

**RESOLVED (later in the 2026-10-07 session):** the "brighter/softer" finding was **contaminated by leftover
test statics** — see the corrected table and the fog/blur section above. The clean numbers show the port is
actually *darker* (81.6 vs 92.8) and at **parity sharpness** (874 vs 854). The real residual is a **hue
error: the port is ~47 luma short of blue and ~19 high in red**. The prime suspect is the stage/character
lighting path — the authored GlobalLight rim colour is warm, and the port's ambient
`RenderSettings.ambientLight=(0.212,0.227,0.259)` with `ambientMode=Skybox` + `Default-Skybox` is the
Unity default, not the authored stage ambient. Re-verify which light the port's stage shaders actually
consume before changing values. Artefacts: `game_fresh.png.png` (game),
`perframe/uma/verify_3067.png` (port, clean) in `C:\Users\Lenovo\AppData\Local\Temp\mcp\`.

**2026-10-07 follow-up (same parked frame, deeper probes):**
- **Both processes ARE on the same frame.** Game `LiveTimelineControl._currentFrame = 1840` (int, `_currentTime
  30.670647`, `_deltaTime 0`, `_timescale 1`, `_isEnablePostEffect=True`) and the port's `_currentFrame = 1840`
  (float, same `_liveCurrentTime`). Same camera index (1 = CameraTimeline1), same FOV (20.0), same near/far.
  So this is NOT a seek/alignment artefact — it is a genuine render divergence.
- **Post contribution isolation (clean, verified by same-call set+render):** the port's entire post stack
  (DOF + bloom + fog + vignette) accounts for < 5 luma at this beat. The hue gap is in the base scene.
- **DOF is inert.** Max-blur (aperture 0.5) and sharp (aperture 22) produce nearly identical sharpness
  (871 vs 614). The game's `maxCoC = blurSpread × screenHeight` (pixel-space, up to ~1890 px) cannot be
  expressed by URP's f-number Bokeh — see the fog/blur section above.
- **Fog is working** (adds `ΔRGB=(−6,+3,+21)` over 99% of the frame), but its magnitude is ~4–6 luma.
- **Bloom attribute mask divergence confirmed:** bloom key `attr=0x20000` = ENABLE_BLOOM set /
  ENABLE_DIFFUSION clear (diffusion threshold = dead 1.0) — the port's `AlterUpdate_PostEffectBloomDiffusion`
  never reads this mask and always drives both layers. BgColor2 wrappers = 0. GlobalLight has 108 keys
  (rim colour constant at (1,0.675,0.401) across the whole first half).

## 🔴 USER-REPORTED 2026-10-06 (newest — all unverified in PLAY)
- **🔴 MEASUREMENT INVALID: the timeline seek never worked, so every earlier per-frame number is void.**
  Found while chasing the untitled props. `Director.Update` re-derives `_liveCurrentTime` from the **audio
  clock** whenever `_syncTime == false`, so a bare `d._liveCurrentTime = t; d._syncTime = true;` was
  overwritten the next frame. Proof: the readback was `91.36` (the audio position) for requests of 5 s,
  30 s, 60 s, 90 s, 114 s and 130 s, and all captures were byte-identical. So the 147-frame comparison, the
  MAE 27.8, the per-frame ranking and the bloom A/B were all measuring an arbitrary audio position, not the
  requested timestamps — the "different character at t=140" and the "missing fade at t=90" were partly this.
  **FIX:** the seek must move the audio clock too —
  `Time.timeScale=0; UmaViewerAudio.Stop(d.liveMusic); UmaViewerAudio.SetTime(d.liveMusic, t);
  d._liveCurrentTime=t; d._syncTime=true;` — and must **assert the readback** (helper `seek.py`). With that,
  requested times read back exactly (5/30/60/90/114/130 all OK) and captures now match the reference at the
  same index (t=30→ref30, t=60→ref60, t=130→ref130), which never happened before. **RE-RUN** the per-frame
  comparison with the corrected seek before trusting any fidelity number or tuning any value against it.
- **🔴 t=56.338 (ref ~3408): missing dim background + background blur — DOF under-driven, and the missing
  "dim" is NOT DOF.** Measured grid sharpness (Laplacian variance, 3×3 cells) at that beat:
  | region | reference | UmaViewer | ratio |
  |---|---|---|---|
  | top row | 0.7 / 41.8 / 28.9 | 843 / 716 / 725 | **17–1147×** |
  | centre | 51.3 | 1602.4 | 31× |
  | bottom-centre | 746.6 | 3193.0 | 4× |
  The reference is nearly FLAT over most of the frame (0.7–52) — not "a blurred background" but a heavy
  full-frame wash, which is why a DOF-only fix cannot close it. Luma: reference mean 89/71/91 with
  p5..p95 = 36..183; port 121/106/118 with p5..p95 = 16..247 — the port is brighter AND far more contrasty
  (11% of pixels in the darkest bin vs the reference's 0.1%; 8.5% in the brightest vs 1.0%).
  **DOF fix (decoded, landed):** the `DofDiffusionBloomOverlayParam` ctor gives the real defaults —
  `_dofFocalPoint 1.0`, `DofSmoothness 0.5`, **`DofMaxBlurSpread 1.75`** (the clamp the authored 1083 keys
  saturate exactly — their max blurSpread IS 1.75), `BloomThreshold 0.25`, `BloomIntensity 0.75`,
  `BloomBlurSize 1.0`, `BloomBlendMode 1 (Add)`, diffusion bright/sat/contrast 1.0. `PrepareDofParam`
  (RVA `0x4B98C40`) computes `maxCoC = spread * screenHeight` in PIXELS (up to ~1890 px at 1080p, which URP
  Bokeh cannot express). `ApplyDOF` now normalises the authored spread by the game's own 1.75 clamp and uses
  the previously-ignored `forcalSize` for the sharp band. Measured bg/mid sharpness ratio 0.35 → **0.50**
  (reference 1.10). **TWO FAILED ATTEMPTS recorded so they are not repeated:** mapping `spread*8` into
  `aperture` made the frame SHARPER (0.35→0.54), because URP's aperture is an f-number (smaller = more blur);
  and tuning these scales against the YouTube frame is exactly what AGENTS.md forbids — the final version
  takes every input from decoded game data and leaves only two 🔧 scales.
  **STILL OPEN — the "dim" component:** ~~candidates in decoded data are the diffusion/bloom defaults
  (`BloomThreshold 0.25` / `BloomIntensity 0.75`) vs the port's 0.85 / 10~~ **RESOLVED 2026-10-06 by the
  in-game ground-truth dump: the ctor defaults are NOT in effect.** The authored
  `postEffectBloomDiffusionKeys` overwrite them at frame 0 with threshold 0.85 / intensity 10 / Screen, so
  the port's values were already right and the "dim" is NOT the bloom defaults. The live frame's actual dim
  stack at f=3380 (from the game's own memory) is: **height fog hDens 0.04–0.05 colour (0.24,0.267,1.0)**
  plus **two active PostFilm VignetteAdd layers** (purple 0.23 / warm 0.49, depthPower 1.17/2.13) and a
  VignetteMul layer at power 0. Compare the port's fog + PostVig output against those exact numbers.
  **AUTHORED KEYS AT THAT EXACT FRAME (dumped in-engine, frame 3380 — the source of truth):**
  ```
  TiltShift (8 keys): k[6] f=3356 Iris blurArea=15 maxBlurSize=0.01 offset=(0,-3.89)
                      k[7] f=3357 mode=None            <- active at 3380 => TiltShift OFF (port agrees)
  DOF (50 keys):      k[22] f=3338 blurSpread=1.50 forcalSize=10.0
                      k[23] f=3364 blurSpread=0.50 forcalSize=25.0   <- active at 3380
                      k[24] f=3393 blurSpread=1.75 forcalSize=30.0
  ```
  So the game itself has TiltShift OFF and DOF on with **blurSpread only 0.5** at this beat, yet the
  reference frame is almost entirely flat. That resolves the puzzle: `maxCoC = spread * screenHeight`
  = **0.5 × 1080 = 540 px** of blur radius — a pixel-space circle of confusion that URP Bokeh cannot reach
  at any aperture. **The port's DOF gap is a BLUR-MODEL limitation, not a parameter error.** Confirmed by
  the contrast: at t=55.0 the port's TiltShift path is active and its sharpness ratio is **0.97** (reference
  1.10 — a good match), while at t=56.338 the DOF path is active and the ratio is 0.50.
  **NEXT STEP (decode-first, no guessing):** reproduce the game's pixel-space CoC blur rather than tuning
  URP — the shaders are extracted (`_dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionDofBloom_Rich.*`
  and `PostDiffusionBloom_Rich`), and `DofDiffusionBloomOverlayPass` has the full pass chain
  (`OldDofDownsample`/`OldDofBlurFg`/`BlurBltDisc`/`BlurBltBallBlur`, RVAs in
  `decoded_windows/RenderPipeline/NEEDS.md`).
- **🔴 Washlight BEAMS don't move (`stand_washlight_a_l_001`, t=25.944 / ref frame ~1585).** Measured in-engine
  with the corrected seek (the F9 keybind gave the exact time):
  - **`stand_washlight_a_r_00N` transforms are STATIC** — identical pos/euler at t=22.0, 25.944 and 30.0
    (e.g. `stand_washlight_a_r_006 pos=(-4.100,1.600,-8.600) euler=(0,180,0)` at all three). A "stand" fixture
    not moving is plausible, but the BEAM the user expects to move does not exist.
  - **`swing_washlight_a_r_00N` DO animate** — X euler 44.0 → 20.2 → 7.5 at t=20 / 25.944 / 40, so the swing
    path itself is driven correctly.
  - **ROOT CAUSE: the port has NO `WashLightController`.** No wash-light controller class exists in
    `Assets/Scripts` (only `BlinkLightController` mentions wash *sprites*). So nothing ever computes the
    projected light: the decoded `WashLightController.AlterLateUpdate(Vector3 cameraPosition, Plane[]
    frustumPlanes)` → `UpdateFloorProjection()` + **`UpdateCameraProjection(cameraPosition, frustumPlanes)`**
    is entirely unimplemented. What shows in the port is the static stage-prefab cone/billboard geometry tinted
    by `BlinkLight`; the game additionally recomputes a **floor projection** (per-corner ray→plane intersect,
    RVA `0x4A1DD10`) and a **camera projection** that depends on camera position + frustum, so it changes as the
    camera moves. That motion is what is missing.
  - `1083 WashLightList list[0]` — EMPTY, so the authored wash-light *timeline* channel is not what drives these
    fixtures (they come from the stage prefab and the controller's own components). Do **not** read the empty
    list as "no wash data".
  - **TO PORT (decode-first):** `Initialize`/`InitializeFloorProjection`/`InitializeCameraProjection`
    (`0x4A1CD90`/`0x4A1C720`/`0x4A1C540`), `UpdateFloorProjection` (`0x4A1DD10`),
    `UpdateCameraProjection` (`0x4A1D4B0`), `SetupFloorProjectionVertexOffsetArray` (`0x4A1D300`),
    `CreateProjectionMesh` (`0x4A1D1E0`) — all `[decompiled]` in `decoded_windows/Lighting/WashLightController.cs`.
    Then call `AlterLateUpdate(cameraPos, frustumPlanes)` per frame from `Director.LateUpdate` next to the
    existing `TickBlinkLights`/`TickUVScrollLights` calls.
- **🔴 Crowd lightsticks STILL "teleport" up/down.** A time-driven fix landed
  (`CyalumeController3D.LateUpdate` now derives the strip frame from `Director._liveCurrentTime` instead of
  accumulating wall-clock `Time.deltaTime` — see the cyalume entry below for the decode). **But it has NOT been
  verified in PLAY**: every capture so far ran with `Time.timeScale = 0` (frozen), which is exactly the case the
  fix was designed to make deterministic. The jitter is a *playback* symptom, so it MUST be checked with the
  timeline actually running. Also still missing: the authored choreography data (`CyalumeControlKeys list[2]` for
  1083: `StartTime` / `PlaySpeed` / `PlayBpm`), so the port assumes a uniform rate over the whole song rather
  than the authored per-section pattern/speed.
- **🔴 Horseshoe + star stage props are UNTEXTURED (flat cyan / flat pink).** Visible in the 2026-10-06
  screenshot (cyan horseshoe top-left, pink star) and in captures. They render as flat saturated shapes with no
  texture detail, i.e. a material/texture binding is missing — most likely the prop material's `_MainTex` (and/or
  the `_Color`/emission) is not being assigned, or the material is a fallback. **TO CHECK against the game's own
  files** (source of truth): identify the prop prefab via `objectList` for the frame, read its authored material
  from the stage bundle, and confirm which texture property it expects. Do NOT invent a texture.
- **🔴 The horseshoe in the BACKGROUND is missing its texture too.** Same item as above but called out
  separately because the user sees it in the background layer — confirm whether it is the same prop instance /
  material or a different one (background vs foreground copies can be separate objects).
- **🟡 Stage light appears to be applied to the CHARACTER during an emote, not only the environment.** The user
  reports that when the horse emotes, it looks like the stage/emote light is applied to the character as well.
  Suspect the emote/effect light is being pushed as a global or ambient term that the character toon also
  consumes, where the game scopes it to the environment only. **TO CHECK:** which channel drives it (candidate:
  the emote/`FacialEffect`/`AdditionalLight` path, or a stage-ambient write that should be renderer-scoped) and
  whether the game's character materials ignore it (the character uses its own toon/lightmap path). Verify
  against the decoded consumer before changing anything.

## 🔴 Active bugs (reported, not yet fixed)
- **"Shaders WRONG most of the time" — composite now DECODED (2026-10-05); re-tune + in-engine verify PENDING.**
  The under-bloom/dim-atmosphere diagnosis stands, and the root cause turned out to be two INVENTED shader
  details that were documented as "game HLSL compiled/unreadable" but were in fact extractable:
  (1) the composite was an "HDR-additive `c = scene + glow`" and its comment claimed the game "SCREENs then LERPs
  by a mask with **no scene² gate**" — the real DXBC **has** a `c²` term and **blends** the diffusion with `mad/mad`;
  (2) the bright-pass used `max(br−T,0)/br` ("hue-preserving") — a scan of **all 139** extracted programs in that
  shader finds **no division anywhere**, so the real gate is plain subtraction `max(c−T,0)`.
  Both are now transcribed 1:1 from `PostDiffusionBloom_Rich.3.txt` (1083 uses draw type 4 = Diffusion+Bloom) —
  see `CLAUDE.md` §"Bloom composite — DECODED from DXBC". **VERIFIED in-engine (order-controlled A/B, live reload
  per variant, ±0.6 luma repeatability): MAE 26.8 → 22.5.** The finale improved most (t=140 s: −53.6 → −31.0);
  t=30 s unchanged (−26.5); t=73 s regressed (+10.0 over). `BloomHdrFloor 1.0` was re-tested and is LOAD-BEARING
  (0 → midtones over-expose by ~+56), so it is not a band-aid. **REMAINING:** t30/t73 are still off — that is
  now more likely stage emission/lighting than the bloom composite; and the two composite blend weights
  (`cb0[139].y` / `cb0[163].w`) are still UNDECODED (no matching field in `DofDiffusionBloomOverlayParam`; the
  decode constrains only their product = 1, and the port passes 1.0 for both). Needs the Unity editor running.
  (Superseded original note, kept for context:) a 10-frame compare vs `D:/ppap/frames` found the camera CUT MATCHES
  and the consistent gap is that UmaViewer reads DIMMER / less-saturated — wides under-bloom while rare flat
  close-ups over-bloom, so the lever is the bloom bright-pass THRESHOLD rather than a global intensity bump.
- **Spotlight3d beams + the "white line" STILL not showing (user-reported 2026-06-20).** After the billboard+
  z-roll fix the spotlight beams are authored warm/low-power/t≈21.7–41.7s so they read faint; the user still
  doesn't see them (nor the white focus-line / syuchusen stripe). Both are additive + subtle and the user isn't
  seeing them in real play — needs the frame compare to confirm whether they render at all at their windows, and
  likely a visibility boost (`Spotlight3dIntensity` for the beams; a scale/closer-z for the syuchusen). See the
  spotlight3d + syuchusen entries below.
- **`paper_lantern_a` blink — VERIFIED FUNCTIONALLY CORRECT 2026-06-20 (not a logic bug); the look-difference is
  the under-bloom above.** In-engine: the authored `blinkLightList` palette for `paper_lantern_a` ALTERNATES per
  key between warm-uniform (k0/1/3-6/11 etc.) and RAINBOW (k2@f517, k7@f3364, k10@f5213, k12@f6867 = orange/blue/
  green/pink). At a warm key (f3000) the globes are authentically warm+white — so the "same colour" the user saw
  is REAL authored data, not a bug. At a rainbow key (f600) the rainbow palette DOES reach the controller
  (`_color0Array` = orange/blue/pink/green) AND `_currentColorArray` carries varied per-container colours (pink/
  green/white at staggered powers) — the 10 containers de-phase correctly (`waitTime 0.40×index`). So the colours
  are computed right; they just don't POP because they're applied via additive `_AddColor` over the warm lantern
  base and then under-bloomed (see the atmosphere item above). **Do NOT invent per-lantern colours (no-hardcode).**
  The residual gap folds into the bloom/atmosphere fix; a possible legit lever is whether `_AddColor` is the right
  property vs a tint that lets the hue dominate the warm base — verify against the decoded globe shader first.

## 🟡 Built but PENDING in-engine verification / tuning (need a live replay)
- **Frame comparison missed the UI layers — FIXED 2026-10-05 (`LiveCaptureUtility`).** `Camera.Render()` into
  a RenderTexture does **not** include `ScreenSpaceOverlay` canvases: overlay UI is composited by the display
  after every camera finishes, so it never reaches a camera's target texture. A naive capture therefore
  silently dropped the **fade overlay**, **lyrics** and **HUD**, which made exactly the frames that have a
  fade or a lyric line look like large unexplained brightness errors (e.g. t=90 s: the reference is a
  full-screen pink fade, our capture showed the bare stage — that was the CAPTURE, not a port bug).
  **FIX:** new `Gallop.Live.LiveCaptureUtility` renders the live camera with per-layer toggles —
  `Options.All` (everything the game shows; use when comparing against a real game recording),
  `Options.Clean` (3D stage only), `Options.StageWithFade`, or `Options.Parse("hud,lyrics,fade")`. It
  re-targets only the canvases that were asked for (ScreenSpaceOverlay -> ScreenSpaceCamera at the capture
  camera) and restores every change in a `finally`, so a capture can never leave the live UI modified.
  Driver: `_dump_oct/perframe/` harness (`cap_layers.py <lo> <hi> <layers>` + `perframe_cmp.py [prefix]`).
  **VERIFY:** capture with `all` and re-run the per-frame compare — the fade/lyric frames should stop reading
  as brightness outliers.
- **Cyalume penlight wave — ROOT CAUSE FOUND + FIXED 2026-10-05 (user-reported: "crowds lightsticks look
  teleported up and down").** The port drove the penlight strip scroll from **wall-clock** `Time.deltaTime`:
  it accumulated `passedtime += Time.deltaTime` and advanced one strip frame whenever it passed `1/targetFPS`,
  subtracting only ONE interval per frame. Any editor hitch let the accumulator grow without bound, so a single
  frame could advance several strip frames at once — the "teleport". It also kept animating while the timeline
  was frozen, because it never read live time. **Decoded truth** (`Gallop.Cyalume.CyalumeControllerBase`):
  `int CalcAnimationFrameNo(float time, float speed, float frameTime)` — and its caller
  `CyalumeChoreographyWork.GetNowChoreographyCyalumeData` (RVA `0x4A6B8C0`) selects the LAST authored pattern
  whose `StartTime` (`ChoreographyCyalumeData` +0x38) is `<=` the work's `ChoreographyTime`, then uses
  `elapsed = ChoreographyTime - StartTime`. So the frame is a **pure function of the show's timeline position**.
  **FIX:** `CyalumeController3D.LateUpdate` now derives the frame from `Director.instance._liveCurrentTime`
  (`frame = (int)(t * targetFPS) % frameCount`) and only pushes the material offset when it actually changes,
  so it is deterministic, scrub-stable and pause-correct. `frameCount` is now a named field (was a hardcoded
  `0.03125` = 1/32).
  **STILL MISSING (the faithful remaining piece):** the port does not load the authored **choreography data**
  (`ChoreographyCyalumeData`: `StartTime` / `PlaySpeed` / `PlayBpm`), so it cannot yet vary the pattern per
  section, pick the authored pattern/slice, or use the per-song BPM. It currently assumes a uniform rate over
  the whole song. Needs the `cyalumeControlList`/choreography resource wired (the authored slices themselves
  already load). VERIFY the fixed wave in-engine against the reference.
- **Depth fog (`GlobalFogRenderFeature`)** — compiles + registered; the dark-distance look + `Density`/
  `MaxFactor`/`FogDepthDim` tuning is unverified on a running live.
- **RadialBlur / TiltShift / PostFilm 2&3** — channels deserialize (14 / 8 / 92 / 78 confirmed) and the blur
  scales were retuned once (RadialBlur 0.006, TiltShift 0.0005), but the full A/B grade check (PostFilm
  3-layer not over-darkening; blurs subtle) on a running song is pending.
- **Spotlight3d beams** — now render as diagonal crossing beams (billboard + z-roll fix), but the authentic
  data is warm + low-power + only t≈21.7–41.7s, so they're SUBTLE — not the bright purple of the reference.
  `Spotlight3dIntensity` (1.0 = authentic) can boost them (non-authentic). Confirm look on replay.
- **Syuchusen focus-lines (stripes/light-lines)** — `eff_live_son1083_syuchusen_01` spawns + emits (40
  stretched particles) during its windows, but reads faint (additive; small Circle ring radius 4 at the
  authored z≈14–52). Particles don't render in static editor captures, so on-screen size is UNVERIFIED —
  needs real play. May need a scale boost for the camera-owned line effect.

## 🔴/🟡 Known-missing visuals (root cause identified, fix not done)
- **Gag-backdrop diagonal STRIPES** — in the "音がでない" close-up the game shows faint diagonal hatch
  stripes; UmaViewer doesn't. The syuchusen is the leading candidate but is faint/uncertain. Unresolved —
  needs in-engine identification of the exact mesh/effect.
- **Multicam split-screen — BUILT + ON (2026-06-22); face-in-wedge the one open item.** The faithful
  `MultiCameraComposite` (RT-per-inset + rolled fan-wedge mask + AA divider) IS ported & registered, driven by
  the binary-exact `BuildMultiCameraTransform`; insets render char-on-`BgColor`. The sub-cams are char-relative
  FACE-CAMS locked on `Place12`/`Place13` (real Head bone, centred), the authored camera **roll** is re-applied
  after `LookAt` (was dropped → upright), and the framing distance is **dynamic** (no hardcode:
  `(|Face−Waist|/2)/tan(fov/2)`). Main camera untouched. ✅ those are done & verified.
  🔴 **OPEN: the FACE only fills ONE of the two wedges.** The wedges are in OPPOSITE corners; the composite
  samples `suv = screenUV + maskOffset` and the wedge fans from its apex (= RT centre = the lookat face), so the
  wedge BODY shows the char AWAY from the face (ears / torso). Measured `_Transform` @t36: inset0 `(-0.23,0,0.07,
  0.14)`, inset1 `(0.23,0,-0.41,0.14)`. Fix = offset the char in each RT toward the wedge body (bisector
  `≈(sin(z·2π),cos(z·2π))`) as a **post-roll** world lookat offset (what the decoded `lookAtKey.position` does, in
  game-coords too large here). Full recipe + captures (`_mccap/r3_t36|tight22|facelow|facetight.png`) in CLAUDE.md
  §"MultiCamera split-screen — IMPLEMENTED" + the plan `STATUS/HANDOFF (2026-06-22)`.

## ⚪ Deferred — missing content (not authored / no geometry loaded)
- **Green diagonal wing-beams** — confirmed by the beam-light workflow: NOT authored as any beam channel
  (laser/wash/lightShafts/volumeLight all empty/inert) and NO green-beam geometry ships in the live10129
  bundle. Reproducing = authoring new geometry + an invented green track (all eyeballed). Deferred.
- **Volumetric wash-light beams** — no `StageBeamLight`/`Laser`/wash renderer instantiated for live10129.
- **Floor spotlight-pool + centre logo** — needs the monitor/projector subsystem (`monitorControlList` +
  `CustomProjector`/`ProjectorManager`/`ProjectorRenderPass`). Large port, deferred.
- **"Tracen Ondo" title card** (`titleKeys`, 2 keys) — unported 2D HUD (no decoded body).
- **Costume** — official wears the festival yukata; UmaViewer renders the user-selected outfit. OUT OF SCOPE
  (UmaViewer lets the user pick the character + costume).

## ⚪ Pre-existing (not from this work) — playback-only, reset on timeline scrub
- **Giant character model** on play-from-start — CySpring dynamic-bone physics explosion (1092 spring
  components); settles / corrects when scrubbing the timeline.
- **Wrong face** at some frames — facial-animation desync on continuous playback; correct when scrubbed.

## 🔧 Hardcoded / eyeballed values to revisit (the "deal with it later" list)
The entries below are historical reconstructions, not proof that compiled shaders hide the values.
The DXBC is readable; re-check current source and decode the actual branch before retaining a guess.
The2026-11-03 color-vignette path no longer uses `PostVigStrength`; non-vignette legacy film still does
not implement native semantics. Clothing radius/spring tuning also remains a reconstruction (see the
latest clothing verification document), not a source of authored defaults.
| value | file | note |
|---|---|---|
| `PowerScale 0.006` | RadialBlurRenderFeature | authored power → UV smear |
| `OffsetScale 0.05` / `AreaScale 0.03` / `BlurScale 0.0005` / `Transition 0.30` | TiltShiftRenderFeature | unit mappings |
| `PostFilmColorStrength 0.5` | Director | 3-layer multiply strength |
| `FogDepthDim 0.18` / `MaxFactor 0.85` | Director / GlobalFogRenderFeature | fog haze darkness / clamp |
| `TransitionStarTint (0.30,0.33,0.42)` | StageController | gag-star colour (eyeballed) |
| `Spotlight3dIntensity 1.0` | StageController | beam boost knob (1.0 = authentic) |
| `RB_TAPS 16` / `kDisc[12]` / disc + falloff weights | RadialBlur/TiltShift shaders | gather reconstruction |
The proper fix: read the compiled shaders' `cbuffer` layouts (`_assets/shaders_disasm/*.dxasm.txt`) and back
out the real scales.

## ✅ RESOLVED 2026-10-09: LiveDof pass does not execute (all guards pass) — see the entry at the top

**Root cause (found 2026-10-08, fixed 2026-10-09):** `_source` was a stale/mismatched handle, and the pass
was blitting a custom material straight into the MSAA-packed camera color target, which silently no-ops.
The pass now composites into its own single-sample scratch and copies (same pattern as the bloom/fog
features), and the diagnostic counters (`EnqueueCount`/`EarlyReturnCount`/`ExecuteCount` on the nested
`LiveDofPass`, read via reflection) confirm it runs: `Exec=5285` with `EarlyRet=0`.
The measurement above was taken while the CoC also saturated to 1 everywhere (fixed 2026-10-09, top entry),
so the "identical with DebugMode=2" symptom was that saturation, not a dead pass.

### Original report (kept for provenance)
**Symptom:** the frame is identical with `LiveDofRenderFeature.Active` true or false, and identical
with `DebugMode=2` (which forces `coc=1` = full blur). The stage stays at Laplacian ~5200 while the
reference is 1.0.

**Everything checked and CONFIRMED GOOD:**
- `LiveDofRenderFeature.Active == true` (forced immediately before the render).
- The feature is registered on the renderer and `isActive == true`.
- The pass's `_source` RTHandle is set (`passSource=set`), `_material != null`, `_cocRT`/`_blurA` non-null.
- The material accepts uniforms: setting `_FocalZ`/`_BgScale` from outside a render reads back correctly.
- The ONLY enabled camera is `CameraTimeline1` (type=Game, postProcessEnabled=true); the inset cameras
  are disabled and `IsInsetCamera(cam)` is false, `ShowcaseCamera` is null.
- `TiltShiftRenderFeature.Active == false`, so `ApplyDOF`'s no-stack guard is not suppressing it.
- The DOF event IS subscribed (a stale live has a null `OnUpdatePostEffectDOF`; this live was reloaded).
- Depth reaches shaders: toggling GlobalFog (which also samples `SampleSceneDepth`) changes 96% of pixels.
- `cam.Render()` goes through URP (`GraphicsSettings.currentRenderPipeline` = UniversalRenderPipelineAsset).
- Unity's OWN screenshot of the live screen (not the LiveCaptureUtility path) shows the same sharpness,
  so this is not a capture-path artifact.

**What that leaves:** `Execute` returns at its first line
(`if (_mat == null || _source == null || _source.rt == null) return;`) or `AddRenderPasses` never
enqueues despite the guards. The next diagnostic step is an in-pass counter (increment a static at the
top of `Execute` and read it after a render) to distinguish "not enqueued" from "enqueued but returning
early" — that single bit is what every other conclusion depends on.

**Progress made this session that IS verified and committed:**
- The blur chain itself now works: with the prefilter texel fix, `BlurRadiusScale=1` drove the stage to
  2.2 (ref 1.0) in a controlled single-call test.
- The CoC ramp is graded instead of bimodal after the metre-space correction (CoC map p5 8 → p95 226).
- Frame luma now lands on the reference (78.1 vs 78.7) at t=56.338.

### 🔎 UPDATE (same session): the pass DOES execute — the write is what's lost

The diagnostic counters settled it (they are in `LiveDofRenderFeature.cs`; read them via reflection on
the nested `LiveDofPass` type):

```
before : EnqueueCount=0 EarlyReturnCount=0 ExecuteCount=0
after  : EnqueueCount=3 EarlyReturnCount=0 ExecuteCount=3
```

**Three full executions per frame, zero early returns.** So the earlier "the pass does not execute"
conclusion was wrong — it runs and sets all its uniforms. What does not happen is any visible effect:

- The same `DebugMode=2` (which forces `coc=1` = full blur) that earlier in this session produced
  `mean=208, sharp=0` now produces `mean=78.1, STAGE=5199` — with the counters proving Execute ran.
- Setting the uniforms directly on the material immediately before the render changes nothing.
- Setting them via the C# statics (the real input — Execute copies them to the material each frame)
  also changes nothing.

The remaining candidate is the FINAL WRITE: `Blitter.BlitCameraTexture(cmd, _cocRT, _source, _mat, 4)`
writes the composite into `_source`, which is captured in `SetupRenderPasses` from
`renderer.cameraColorTargetHandle`. If that handle is stale (or belongs to a camera whose output the
capture does not read), the pass computes correctly and blits into a target nobody sees. That is
consistent with every observation: counters advance, uniforms land, output never changes.

Next step: log/compare the identity of `_source.rt` against the camera's actual current color target
across two frames (the reflection attempt hit a null and needs a null-safe path), or bypass
`SetupRenderPasses` by reading `renderer.cameraColorTargetHandle` inside `Execute` itself.
