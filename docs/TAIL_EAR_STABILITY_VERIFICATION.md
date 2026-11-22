# Tail/ear stability investigation — 2026-11-06

## Scope and status

The user reports tails/ears becoming unstable with camera pans and Alt+Tab. The approved work
covers shared animation ownership, completing gacha, then catalog-wide live-system coverage.
These measurements establish a gacha pose-writer defect. They do not certify complete Alt+Tab
recovery, live-mode repair, or native spring-solver equivalence.

## Reproduction: a later Animator write invalidates the spring result

Evidence: `D:/il2cppdumper/_dump_oct/perframe/gacha_nov06_egdky3zo/`.
CharacterSpringTrace observes existing preparation/integration/final-render phases. It does not
advance simulation, change cameras, force a timestep or change background execution. Each run
observed900 Unity frames with captureDeltaTime0, timeScale1, runInBackgroundtrue. Paired samples
count eligible springs, not unique Unity frames. Actor: Cheval1089/card108902/outfit30.

| Run | Paired spring samples | Changed after solve | Maximum post-solve bone displacement |
|---|---:|---:|---:|
| spring-natural-baseline |831|825|59.1895883 Unity world units|
| spring-natural-ik-off |936|918|58.2365413|
| spring-natural-manual-animator |831|0|0|
| spring-natural-manual-animator-repeat |816|0|0|

Each comparison is within one frame: post-spring transform versus the later diagnostic LateUpdate.
Changed-count tolerance1e-5 world units; manual-only maxima are exactly0. See
spring-animator-isolation-summary.json and retained samples.jsonl. Interventions were runtime
isolation on the same loaded rig, not fresh-load final-build certificates. Disabled body/face
Animators still support explicit Play/Update(0) with controller state preserved. Speed0 alone does
not prevent automatic pose writes. BipedIK was also disabled; IK-only isolation proves it is not
the sole cause.

The manual-only repeat observed focus true→false at frame22739, but no focus-regain event. This
is not an Alt+Tab round-trip result. No image parity follows from these transform measurements.

## Implementation under verification

- GachaAnimationOwnership saves/suspends body/face automatic Animator evaluation and generic IK;
  preserves controller state and restores original settings on disposal.
- DynamicBone honors explicit default-mode dt; zero time applies cached pose without integration;
  disabled/inactive calls are inert. Reset clears accumulated time/root displacement without
  rebuilding particles or invalidating facial particle references.
- Gacha rebases history after destination animation/formation/height. Ordinary preparation excludes
  skirt-owned springs. CharacterSpringOwner now coordinates both gacha and live prepare/solve
  phases with explicit logical ticks and saved external-clock ownership. The new combined
  integration has not yet been verified in the engine.
- A separate ear rest-pose mismatch was measured: cached driven rest rotation changed after
  preparation by up to48.1061 degrees in the manual-Animator trace. Facial spring-bound transforms
  now receive current rest positions/rotations before gathering, without changing history or
  particle identity. This new change still needs integrated engine verification.
- CameraOrbit is saved/suspended/restored with replay ownership. Disabling Camera alone leaves
  CameraOrbit writing Camera.main.fieldOfView after authored gacha FOV evaluation.
- UmaViewerMain.DebugAutoLoadMusicId defaults0, not1083. The old debug default launched Tracen Ondo
  on Play while gacha was being prepared; explicit diagnostic live selection remains available.

## Native provenance and limits

Older Windows native code and the named October metadata are different builds. Use indexed
WindowsApp/decoded_windows/_tools/get_body.py with its matching binary. Named October metadata
is _dump_oct/artifacts/dump.cs, not the unrelated _dump_oct/dump.cs.

- ModelController late begin/end: older0x4C95E20/0x4C95D80; October0x5194EA0/0x5194E00.
- CySpringUpdater begin/end/apply: older0x4B0F120/0x4B0F250/0x4B0F100;
  October0x50866E0/0x5086810/0x50866C0. Positive SmoothDeltaTime gates integration; cached application
  is separate. Reserved warmup precedes the gate.
- Visibility: older0x51172D0/0x511AF30/0x511BBD0; October0x56547E0/0x565A330/0x565B110. Reappearance
  reapplies computed results; it does not integrate once per rendering camera.
- The inspected native kernel is frame-stepped, not dt*FPS DynamicBone. Its TimeScale/SpringRate/
  DynamicRatio, limits/connections and wind are not implemented merely by fixing explicit dt.
  No invented damping, catch-up clamp or reset-on-camera-pan was added.

## Reusable offline analysis — 2026-11-06 continuation

`tools/fidelity/analyze_spring_trace.py` now streams the retained v1 traces and separates paired spring
samples from Unity frames, superseded same-frame solves, rendering cameras and focus events.21 focused
synthetic trace tests pass after the independent-review corrections.
Independent reanalysis exactly reproduces all four world-position counts/maxima
above; reports and ordered per-spring supplied-delta exports are retained at
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-spring-analysis-reviewfix-8c43z5sp/`.

Parent-relative maximum displacement is0.8009953 baseline/0.8009544 IK-off, versus0 in both manual-only
runs. This uses recorded spring-root-parent TRS, not a verified actor/model transform. No new native or
visual parity follows. Supplied delta ranges include0.003908–0.120995 baseline and0.009788–0.3333333
manual repeat; the exports do not claim a deterministic replay was executed.

New evidence limit: each run contains9 superseded same-frame solves. Manual repeat spans901
sample-bearing frame IDs but899 late/render frames;3 terminal solves have no later paired observation.
Those omissions are now explicit, not silently counted as a complete900-frame presentation trace.
Endpoint timing settings remain unchanged, but v1 does not prove every intermediate setting or record
per-sample actor/scene identity. None of the four traces contains focus loss AND regain.

The native GameTime graph and live Legacy/direct facial paths do not justify blindly applying gacha's
Animator cutoff to live. Reproduce competing live writers first. A new test-only regression covers a
linked spring enabled between PrepareFrame/SolveFrame. It failed in the fresh1,064-test D3D11 run:
three simulation diagnostic samples were emitted although no spring had been prepared. SkirtController
now retains the per-tick prepared spring set and gates constraint/integration writes; reset/release
clear the set. The new regression passes in the subsequent47-case targeted D3D11 run (45 passed,
2 unrelated Animator-fixture setup failures,0 skipped). No damping, rate, angle/radius or native
 dynamics parameter was changed; broad playback/focus recovery remains unverified.

## Original-editor PlayerLoop test scheduling — 2026-11-07

The fresh1,081-case suite initially failed only the synthetic Animator post-disposal automatic-write
check (1,079 passed/1 failed/1 native-index skip). Reproduction returned52.1200523, exactly the distance
from the untouched test sentinel to expected animation position. A diagnostic then measured frame11
before the final yield,11 after yield1,11 after yield2: no player tick occurred. Animator remained enabled,
active, initialized, AlwaysAnimate with retained state/time0.375; manual-owned phase assertions passed.
UTF1.1.33 EditModeRunner advances this coroutine on EditorApplication.update even after EnterPlayMode.

The test now waits for actual Time.frameCount advances at every intended crossing with a10s wall
watchdog, no forced Animator evaluation or timing/tolerance changes. All15 ownership tests then pass in
the original editor. This repairs the test protocol, not production GachaAnimationOwnership; a fresh
full-suite run remains required. Evidence: `.../Uma-gacha-batch-harness-0k9j9_bk/animator-frame-diagnostic-result-nov07.json`
and `animator-real-frames-tests-result-nov07.json` under `C:/Users/Lenovo/AppData/Local/Temp/`.

## Current integrated natural playback — 2026-11-07

Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-safeplan-qo0uha6k/`, traces
`spring-natural-current1/` and `spring-natural-focus1/` plus their `*-analysis.json` files.
Cheval108902/outfit30 loads fresh with current ownership code, natural captureDelta0/timeScale1 and
unchanged runInBackgroundtrue. Camera is the authored replay camera, not a frozen capture.

-900requested frames:1,116 paired spring samples/372paired frames; late and render world/parent-relative
 position AND rotation maxima exactly0. Three superseded solves and3unpaired boundary solves are
 explicit.1,581late/render observations have no solve because replay reached a held wait.
-6,000requested-frame restart:1,761pairs/587paired frames; all pose-write maxima exactly0. One real
 focus loss at frame112314 after reaching the held wait, no regain;16,236late/render observations
 have no same-frame solve. Windows Default Lock Screen was observed active. This is NOT Alt+Tab
 playback recovery, and no synthetic focus event or blind input was injected.

Both analyses are valid self-consistency reports, not native solver equivalence or controlled A/B
pan/stationary acceptance. Supplied deltas span0..0.33333334; retained sequences were not replayed.
Final cleanup confirms no trace/replay owner, Edit/unpaused, timing/background restored, no runtime
render features, clean original scene, unchanged771source files and native database hashes.

## Latest regression rerun — 2026-11-07

The fresh current Unity suite passes1,149/1,150 with0failures/1installed-comment/index skip.
Actual-player-frame ownership tests pass;809source/settings/Config hashes are stable and test
inputs restored. This supersedes prior full-suite totals, not the natural spring measurements:
no new pan/stationary or real focus-roundtrip trace was captured by this test run.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-mcp-recheck-wi_kbp5n/full-current/`.

## Current continuation check — 2026-11-07

Full original-editor regression after the live-binding changes:1,132tests,1,131passed/0failed/
1installed-comment/index-dependent skip. The actual-player-frame ownership tests are included;
no new natural spring capture or focus-roundtrip result follows.807source/settings/Config hashes
remain unchanged after tests. Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-verify-e10jepp3/`.

Current desktop observation lists ZCode active and Lock Screen inactive, but Unity accessibility
state repeatedly fails to return a usable window/tree. The earlier active lock screen is historical,
not proof the desktop is still locked. No blind key input or synthetic focus event was sent; real
focus loss AND regain and stationary/pan controls are still open. Native loading waits whenever
physical-memory headroom is below the existing2GiB floor.

## Remaining verification

Fresh full Unity tests and integrated single/ten captures; actual focus loss AND regain; stationary/
pan controls; live non-skirt ordering; disabled physics and cut/seek/re-enable history; authored
reset/rate controls and facial rest-pose order. Preserve separate parameter, playback and reference
claims. Final cleanup must be read back after the last engine run.

The user reports Unity MCP stops answering when the main window is unfocused. A timeout is not
proof the MCP service is down. Do not restart/reconfigure it or substitute repeated polling for
checking editor focus/readiness.
