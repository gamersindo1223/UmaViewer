# Character teleport correction — 2026-11-04

## Reproduction and owner

Reported log: `[LiveTime] t = 56.347s (reference frame ~3409)`.
The F1 label adds28 reference lead-in frames; the actual timeline is around frame3380–3381.
The discontinuity begins earlier, on the captured step **56.0999985→56.1166649 s** (frames3366→3367).

Recorded natural fixed-step playback from show start, retaining frames3330–3420 /55.5–57.0 s:
- Song1083, stage10129, checked official selected roster:18 actors, control mode on, liveMode1.
- `LiveFrameRecorder` records91 consecutive1920×1080 frames per run.
- A transient `beginCameraRendering` observer records all actors' container, animated `Position`, head,
  parent, visibility/layer, motion state/time, formation keys and camera pose after normal LateUpdates.
- It is a final-pose observer, not an instrumentation trace of every individual update subphase.

The formation containers stay fixed across the unexpected step. The body animation clock rewinds:
- Slots0/1/3: **56.1→21.6883335** on their normal body clips.
- Slot2 / character1007 / dress52: jump clip **12.4666653→9.73833275**.
- The back dancers' shared motion clock also resets almost to zero.
- Disabled legacy AnimationStates retain weight/time; their presence in the trace does not mean that
  multiple clips are playing simultaneously.

This is **motion interval accounting**, not a new formation key, reparent, camera cut or visibility issue.
The actual authored formation transitions at frames3338 and3393 remain unchanged.

## Source of truth and minimal repair

Loaded viewer keys and read-only current official-game metadata agree:

| Motion group | Active motion-key frame | Clip-head frame |
|---|---:|---:|
| 0,1,3 | 1301 | 1301 |
| 2 / jump clip | 3202 | 584 |
| 4 / back dancers | 0 | 0 |

Every group has its next key at3393 with clip-head3393. All inspected keys have playSpeed1, loopfalse,
and native `_isTimescaleDisabled=false`. Exactly two authored rate keys exist: **3366→0.3f** and
**3393→1.0f**. These values are evidence/test fixtures, not new production constants.

Matched old Windows native sources:
- `LiveTimelineMotionSequence.GetAnimationTime` **RVA0x4A47290**, bounded body at
  `WindowsApp/decoded_windows/_work/LiveTimelineMotionSequence.bodies.txt:1679–1861`.
- `GetCurrentTimescale` **0x49FABD0→0x49FAC40** defaults to **1** before the first authored key.
- `IsDefaultTimescale` **0x49FD730** includes keys at the current end frame when selecting its path.

The native clock includes the whole interval beginning at the selected motion key. Each elapsed section
uses its authored rate, or1 before the first rate key; the clip-head offset is separate.

The port's reverse interval accumulator set `has_key=true` after any rate key became active, suppressing
its only default-speed fallback. When no rate key preceded the motion start, this discarded the entire
unscaled prefix. The minimal repair:
1. Mark the interval fully covered when a preceding rate key reaches the motion start.
2. Always add any remaining uncovered prefix at default speed.

Only `LiveTimelineMotionSequence.AlterUpdate` is changed. No position clamps, timestamp condition,
roster override, authored-rate change, camera adjustment, or formation/physics workaround.

## Measured playback

At frames3366→3367, animated `Position` world-space displacement:

| Slot / character | Original | Corrected |
|---|---:|---:|
| 0 /1008 | 1.153337 | 0.000590 |
| 1 /1009 | 6.163697 | 0.000681 |
| 2 /1007 | 2.669557 | 0.004450 |
| 3 /1041 | 5.976776 | 0.000186 |
| 4–17 / shared back-dancer clip | ≈0.048330 | ≈0.006842 |

Container displacement is0 at that step. Across the full first before/after interval, camera positions
and container positions match exactly; visibility, layer and active state also match. The corrected
third performer remains in the intended close-up rather than dropping to the bottom of the tower shot.

Alternating reload order: original→corrected→original repeat→corrected repeat. The original repeat
reproduces all recorded Position/head/container/camera positions exactly. Pixel RGB is not deterministic:
original-repeat mean MAE8.90476 (maximum38.86382), versus original→corrected mean15.15518. Do not use
those whole-scene scores to claim rendering parity; direct pose/timing readbacks isolate this defect.

All four runs completed91/91 frames with no cadence, image, clock or metadata validation issues. The
corrected repeat matches the first correction **exactly** for all recorded Position/head/container/camera
positions, including the measured displacements above. Corrected-repeat pixel mean MAE7.84236 remains
nonzero (maximum28.65394); the second baseline→corrected change mean is15.08608. This is not pixel parity.

Nine separately evaluated rewind/repeated-time samples cover56.1,56.1166649,56.347,56.35,56.55 and57 s.
Every sampled time shared with the sequential trace has **zero Position/head/container/camera position
difference**, including rewinding from57 to56.35 and repeating56.35. Exact56.347 Director/timeline clocks
agree with audio sample2704656/48000=56.347. Seeks wait for timeline evaluation and two later player
frames before the separate render request. A completed recorder initially awaited deferred destruction;
rewind was blocked until its restored state was checked and a frozen player tick completed that cleanup.

At the final sequential57-second endpoint, all18 skirt controllers remain initialized,180 chains linked,
and all370 inspected skirt-bone world positions finite. No new Unity console errors were returned. This
is a stability check, not a new clothing-intersection or whole-native-physics equivalence measurement.

## Regression tests

`LiveTimelineMotionSequenceTests` drives the production `Initialize`/`AlterUpdate` and Unity's legacy
`Animation.Sample` against a synthetic animated Position curve. Seventeen cases cover empty/future
rate tracks, exact first-key boundary, preexisting rate, multiple/stopped/accelerated intervals, shared
and per-character head offsets, zero speed, loop wrapping, rewind/repeat, and the actual song1083 keys.
- Corrected full Unity EditMode suite: **324/324 passed, zero skipped**.
- Restore original code with the same corrected fixtures: **9/17 fail,8/17 pass**, including the exact
 56.1166649 rewinds to21.6883335 /9.73833275 /0.00499947.
- Python fidelity suite: **73/73 passed**.
- Initial refresh returned stale assemblies (0 targeted /307 existing tests); neither proved the new
  code. The first imported fixture run had17 failures from incomplete synthetic vector curves and
  cached clip length. Fixture repairs add all vector curves and use a fresh short clip; no production
  behavior was changed to satisfy those fixture mistakes. Failure output is preserved.

## Evidence

`D:/il2cppdumper/_dump_oct/perframe/teleport56_nov04_gzaf_ssn/`:
- `port-before/`, `port-after/`, `port-baseline-repeat/`, `port-repeat/` and their recording manifests.
- `playback-transform-trace.jsonl`, variant `playback-*-trace.jsonl`.
- `formation-keys.json`, `motion-timescale-keys.json`, `official-authored-timing.json`.
- `native-motion-findings.md`, `motion-sequence-{before,after}.cs.txt`.
- `comparison-*.json`, `engine-tests-original.json`, `engine-tests-final.json`.
- `before-after-slow4x.mp4`: left original/right corrected, both playback slowed4× for inspection.

## Limits

- Official authored inputs were read while the real game remained paused at142.557236 s. No verified
  official same-cast pose/screenshot at56.347 was obtained; native algorithm/keys are the reference for
  this bounded timing repair, not a same-time official full-image comparison.
- `skirt_native_nov03_y141eatf/current-clothing-baseline.json` at56.3468246 is old **viewer** evidence,
  not an official pose. `ref/r_0056.png` has different cast/costumes and no exact Director-clock bracket.
- Native uses per-frame single-precision accumulation/cache and a path-dependent fractional-frame rate.
  The viewer retains its existing continuous double-precision interval calculation. Native
  `_isTimescaleDisabled` wiring is also separate; all offending keys have that flagfalse.
- This is not a complete motion state-machine/dress/crossfade port, all-song parity, a rendering-brightness
  repair, or elimination of remaining skirt clipping. Frozen rewind diagnostics are separate from the
  sequential playback evidence.

## Cleanup and review

The final corrected source is restored after the alternating baseline run. A focused independent
production/test review found no blocking issues. Runtime download behavior and timeScale were restored,
the task-owned live-id0 override removed, and Unity's resource confirms **Edit mode, no compilation in
progress**, in the original Version2 scene. Trace delegates detach when leaving Play mode. No saved
scene/config changes, commit or push were made. `git diff --check` passes; pre-existing dirty work is
preserved.
