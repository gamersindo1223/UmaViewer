# Live-rendering fidelity status — 2026-11-03

## Latest — capture, clothing, fog, DOF and three-layer film

- Independent opaque-color controls verified official raw **RGBA**, then rechecked after restart;
  the external Game MCP PNG converter still swaps red/blue. Explicit-format repository decoder and
 73/73 Python tests pass. See `CAPTURE_FORMAT_VERIFICATION.md`.
- Capsule endpoint mapping repaired without radius changes:156/156 loaded colliders now <=4.77e-7
  world-unit error (previous max0.5881). Clothing penetration is not fully fixed; native SkirtController
  is applicable to all18 current actors and still absent. See `CLOTHING_COLLISION_VERIFICATION.md`.
- Fog now uses native base-two exponential arithmetic; GPU tests reproduced the old failure and pass
  after correction. Same-state live luma change is small, not a brightness workaround.
- The game bypasses DOF at the authored maximum focal size. The viewer now reads that existing data
  and disables only DOF, preserving bloom/diffusion. Actual50 keys:34 below-limit enabled,16 bypassed.
- Three ordered inverse/depth color-vignette layers now use native radial/scale/roll/depth and Add/Lerp/Mul
  formulas instead of two trimmed vertical lerps. Exact reported119.052757 s diagnostic luma improves
  **71.203→111.165** (official121.237), RGB MAE**61.930→28.271** in the documented UI-free rectangle.
  No exposure/intensity gain was introduced. Remaining lighting colors, particles and~10 luma remain.
- **229/229 Unity EditMode tests pass, zero skips.** Film before/after and final repeat each contain61
  sequential1080p frames118–119 s, no validity gaps. At119 s film-change MAE43.97445 versus repeat0.061723.
  Full isolation repeats are byte-identical. Sources and limits: `FOG_DOF_FILM_VERIFICATION.md`.
- Official current paused clock119.052757; final viewer sequential clock119.0 (separate exact-time
  diagnostics use evaluated short seeks). No atomic official sequence or whole-frame equality claim.
- After the final completed replay, editor pings again failed. Task-owned live-id override removed;
  runtime-only download-disable restoration awaits editor access. No scene/config save, commit or push.
- The exhaustive every-code/every-frame objective remains **paused and unachieved**.

## Blur and named-light fixes — earlier2026-11-03

See `BLUR_LIGHTING_VERIFICATION.md` for source equations, controlled A/B evidence and limits.

- Mixed DOF vertical kernel corrected to repeat the +/-1 pair, not spread to +/-4. Horizontal
  taps and authored blur spread are unchanged; production GPU impulse tests verify both axes.
- Native lantern billboard facing restored (camera-minus-object, projected onto object-up).
  A controlled wide t=12s test changes 246,681 pixels and restores exactly after reversal.
- Tower UV-light properties corrected using the running game's `ShaderManager.GetPropertyName`:
  elapsed time -> `_AppTime`; offset -> 259/260; speed -> 257/258. The former elapsed-time
  `_ColorPowerMultiply` write was a decode error, not native behavior; authored multiplier retained.
- **172/172 Unity EditMode tests pass, 0 skips; 63/63 Python tests pass.** New tests cover GPU
  DOF taps/CoC, billboard orientation/gates, UV property mapping and preserved authored brightness.
- Actual selected cast loaded in the restored main editor (5 playable + 13 mobs), with pre/post-load
  body/head/hair/tail validation. Same-cast 102–103.98333s before/after captures have 120 frames each;
  final three-fix 11–14.98333s capture has 240 unique 1080p frames. All have zero gaps and clock errors.
  Evidence: `perframe/main_ab_nov02_{ityby4wb,360fnlg1,wmqal50p}/`.
- These are viewer A/B and native-source checks, not full official equality. Official raw capture
  lacks DXGI metadata, but subsequent opaque-color controls verified RGBA and disproved BGRA.
  Do not use the historical swapped PNGs for hue/luma comparisons; use corrected references.
- Main editor pings stopped again after completed recordings. No original-editor restart was made;
  the temporary live-ID override was removed. An isolated scene-copy check of the 24s interval is
  separate evidence, not a reason to rewrite the official-reference metadata.

## Earlier bounded progress

- Native per-inset fade/disable transcribed from old Windows `0x49E9BB0`; aggregate state no longer
  depends only on enabled keys. Compositor skips zero-opacity draws (`0x49A6440`). No framing or
  brightness constants changed. Details and next camera/locator work: `NATIVE_CAMERA_FINDINGS.md`.
- `MultiCameraSwitcherTests`: **16/16 passed, 0 skipped** under the official Unity 2022.3.62f3 EditMode
  runner in an isolated test project. The actual dispatcher test creates two inset cameras, checks
  fade-out pose updates, per-camera detach, sibling activity, retained/reused RTs and all-off completion.
  Source and runtime DLL hashes are identical to the current workspace compile. Result:
  `D:/il2cppdumper/_dump_oct/perframe/multicam_nov02_kzwgi5lw/unity-editmode-r5-results.xml`.
  The isolated project contains no live scene and does not prove playback/visual fidelity. Earlier
  setup failures are preserved in `isolated-unity*.log`, including the standalone runner's
  `Internal_CreateGameObject can only be called from the main thread` (15 pass/1 fail); they are not
  part of the successful official-runner result.
- Python fidelity suite: **62/62 passed**, including 27 new capture-helper tests. Diagnostics pin live
  identity, reject hidden `ERR` results/missed targets/frozen clocks, separate port seek from render,
  and never promote sampled official clock values into an atomic frame timestamp. The loader no
  longer destroys roster guards or freezes before setup.
- Official live song getter is 1083. Authoritative Director/LiveTimeController reads and pause/resume
  verified; screenshot at **102.963486s** has identical clock samples before/after. File and metadata:
  `D:/il2cppdumper/_dump_oct/perframe/ab_nov01/game_verified_pause_nov02.{png,json}`. This includes
  lyrics/HUD and is unpaired/non-atomic. Later runtime build-info inspection produced
  `multicam_nov02_kzwgi5lw/official-selected-cast.json`: **5 playable + 13 mob dancers**, with the
  first five `(chara,dress)` pairs `(1008,31),(1009,32),(1007,52),(1041,31),(1052,31)`.
  This is not the recommendation roster; current strict resolver rejects mob snapshots. All 18
  native height ratios match the decoded physical-height equations within 6e-8.
- **Invalidated:** Nov1 `ab_nov01/port_*.png` batch invoked motion update and rendering in one call,
  without camera/formation/light LateUpdate. Retained 14s panels in requested 24s/56s images were
  stale capture state. These are not rendering measurements or fixed-teleport evidence.
- Main editor is still registered but command pings fail; visible/not-minimized window and low CPU
  do not prove the editor-update loop is responsive. No process kill, forced restart, or blind UI
  input was attempted. Supported observed transport reconnect is blocked by UI observation timeouts.

## Sequential playback verification — native panel state

A separate temporary copy of the user's scene was used because the original editor MCP is unresponsive.
No original editor was closed. Package files were copied before accepting any API update, MCP auto-start
was disabled only in the temporary copy, and resource downloads were disabled there. Its runtime camera
source files were byte-identical to the workspace for the corrected capture.

Evidence: `D:/il2cppdumper/_dump_oct/perframe/live_nov02_ugdys_hb/`.

- `after/port-sequential/`: **180/180 unique 1920×1080 frames**, natural fixed-step simulation from
  live start, captured t=12.000000–14.983334; no Unity frame gaps, no validation errors, exactly matching
  Director/timeline readbacks. This also verifies the current recorder's integer clock and output path
  on a real live interval (not just older pre-cleanup recordings).
- `before/port-sequential/`: controlled replay with only the earlier enable-only panel behavior
  reconstructed in the temporary code. It is an explicitly recorded baseline variant, not an archived
  pre-fix executable. `baseline-variant.json` records that distinction. Also 180 complete frames.
- `paired-before-after.json`: 180 matched pairs, no metadata or cadence issues. At t=13.333333 the
  stale blue panel is removed: **810,418 changed pixels / 2,073,600 (39.08%)**, RGB MAE 41.0614
  in byte units. At t=12.750: just 4 one-code RGB pixel differences; t=13.000, 14.500 and 14.983333:
  RGB/alpha identical. These are **viewer A/B**, not official-game error scores.
- `after/camera-states.jsonl`: panel 0 is disabled and detached at t=13.133333 while panel 1 stays
  active; both are disabled/detached at t=14.466666. This directly verifies the individual-off fix.
- `repeat/port-sequential/` and `repeat-noise.json`: repeated corrected capture, 180 complete pairs;
  116 RGB-identical frames, mean RGB MAE 0.002738, worst 0.091047. At t=13.333333 repeat MAE is
  0.010760 versus 41.0614 for the fix, so the panel difference dominates measured reload noise.
  Self-comparison of the corrected interval passes metadata checks, but is **not reference parity**.

The cast here is the recommendation roster, not the official selected cast recorded above. Bloom,
light-strip brightness, cull/layer correctness and camera framing still have visible differences.

## Goal and completion gate

The requested outcome is a source-faithful UmaViewer scene/shader implementation and a complete,
consecutive official-live versus viewer frame comparison with no visible differences. **Not achieved.**
Passing tests, a subset of imported passes, or a few matching measurements are not this gate.

| Requirement | Concrete evidence | Status |
|---|---|---|
| Scene/render code mapped from the dump | Native Windows bodies, byte-matched shader passes, master rows; detailed sources below | Partial; no exhaustive all-scenes mapping |
| Faithful bloom/blur/color behavior | Native non-DOF bloom/diffusion rewrite and GPU tests | Partial; DOF variants, quality branches, PostFilm/final grade remain |
| Correct scene content/cast/costumes | Runtime-selected snapshot and checked body/head/hair/tail models; same-cast intervals recorded | Diagnostic loader verified; reusable mob resolver and complete reference dataset still missing |
| Capture every official live frame | Existing bridge only offers single swapchain snapshots; singleton/pause now verified, timestamps still non-atomic | Not implemented; one paused diagnostic, no full sequence |
| Capture every port live frame | Fixed-step recorder writes PNGs plus time/camera/scene/cast manifests | Implemented; only bounded intervals recorded so far |
| Compare matching frames, not stale seeks | `tools/fidelity/compare_frames.py` rejects time/cast/size/UI mismatch, gaps, missing files | Implemented; no complete official/port paired dataset |
| No visible difference, including animation | Playback captures show remaining grade, lighting and left-inset framing gaps | Failed/open |
| Never push unless requested | Local branch remains `broken`; no remote-writing command performed | Respected |

## Evidence captured in this pass

Evidence root: `D:/il2cppdumper/_dump_oct/perframe/fidelity_20261031/`.

- `port_probe_12s/`: 120 unique consecutive PNGs, t=11.9999886 through 13.9832916, 960×540.
  Unity frame IDs consecutive; largest step error versus 1/60 s is 2.55e-7 s. Each row asserts that
  Director and timeline clocks agree. This is natural sequential simulation at fixed dt, not isolated seeks.
- `port_probe_12s_full/`: 60 consecutive 1920×1080 frames before the inset output-target fix.
- `port_inset_targetfix/`: 60 consecutive 1920×1080 frames after that fix.
  At frame 45/t=12.749977 the right blue inset is visible; at frame 59/t=12.983307 both insets are visible.
  `inset_before_after.json` pairs all 60 frames without missing rows. This is a **port A/B**, not official parity.
  The changed-pixel fractions at those frames are 39.35% and 77.88%; left-inset face framing remains wrong.
- `official_state.png`: actual official game swapchain, 1920×1080, initially showing a communication-error
  dialog. Later `official_live_clean.png` shows the live title scene. Three captures in
  `official_progress.json` are byte-identical; the live Director is absent from the cached metadata,
  so the apparent live is not verified as advancing. No paired official sequence was obtained.
  Desktop capture returned no image, so no blind Retry input was sent.
- `official_pipeline_menu.json`: current asset obtained through `UniversalRenderPipeline.get_asset`,
  then named runtime field reads: HDR false, MSAA 1, renderScale 1, grading mode 0. This validates
  the **menu asset only**, not the live source buffer or final grading path.
- `editmode_tests_crowd_r2.json`: 86/86 Unity EditMode tests passed (0 skipped), including GPU bloom,
  timeline cache, capture restoration, choreography and crowd matrices.
- `roster_tests/tests.txt`: 38/38 current roster/query tests passed offline; no Unity preload.
- `offline_compile/runtime.log`: updated runtime compiled with Unity 2022.3.62f3's bundled compiler.
- Python verifier/client tests: **35/35 passed** after review hardened the completeness gate. Identical
  prefixes, tiny masks, missing/mistyped metadata, invalid cadence, capture-format differences and
  persistent SSE streams are covered. Interval equality is not full-live equality.

Later changes to the roster UI integration, inset render-target disposal, transactional recorder cleanup,
audio resynchronization, integer capture clock and explicit Linear-to-sRGB export have **not** been rerun
in a live editor after its command bridge stopped responding. They were compiled offline. The older
recordings lack the newly required `recording.json` and encoding fields: retain them as diagnostic
before/after evidence, not as complete-run certification.

## Implemented source-backed changes

### Native bloom and diffusion

Source native executable: `WindowsApp/GameAssembly_rebased_fresh.dll`, symbols from the matching
`WindowsApp/dump_windows.cs`; do not use newer October RVAs for these older bodies.

- `CreateBloomTexture`: RVA `0x4B932E0` (alternate overload `0x4B93BF0`).
- `OnRenderImageDiffusionFastBloom`: RVA `0x4B96290`.
- Shader bundle SHA256:
  `7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3`.
- Native bindings: `t1=_RgbTex` is unthresholded diffusion; `t2=_Bloom` is bloom. Prior port reversed them.
- FastBloom `_Parameter.w` is BloomIntensity; gain is in the horizontal pass. Positive spread first
  downsamples with threshold/gain 0/1, then extracts per vertical tap; zero spread extracts on downsample.
- `cb0[139].y` is BloomDofWeight; `cb0[163].w` is screen/add selection; `_ColorParam.w` is DiffusionThreshold.
- Separate native kernels, reference-space step sizing, default-LDR intermediates and final source-format
  preservation; draw state copied through MaterialPropertyBlock. No repeated blur iterations or tuning scales.

This does not implement every DOF-combined pass, optional quality halving, overlay/makeup callback or
PostFilm variant. Existing PostFilm remains marked unverified. Visible scene-source brightness still differs.

### Timeline/cache and formation correction

The old incremental key lookup advanced at most one key and never rewound; its last key remained forever
on backwards seeks. It now refinds whenever the requested frame lies outside its cached interval, clears
all cached neighbors when no key exists, and invalidates caches on mutation.

The previously added height helper used world Y. Native `0x49DC850` instead calls locator interface slot
0x1F (`liveCharaHeightValue`), confirmed by the `xmm0` return at `0x1849DD54F`, and adds interpolated
max/min offset vectors based on character height relative to 158 (divisors +32/-28). The current helper
matches those units; the camera-target baseline override is still not implemented.

The authored slot-1 f778 key has y=29.6 and correction disabled. Captured inset camera 1 is at y=34.23;
this is evidence for a separate inset actor placement, not license to clamp the key down to the floor.
Main/inset character layering and the report at t=56.245 still require complete native validation.

### Crowd

- Exact music-score CSV resource resolved through AbList; milliseconds and BPM/180 parsed invariantly.
- Actual 1083 rows switch at 0, 0.001, 39.150, 56.500, 86.767, 114.450 s; patterns Oioi/Lala map to
  texture pattern IDs 0/1. Renderer suffix `r018` is not texture index 18.
- Authored frame count (16 here) and `1-frame/N`, ordinary-row phase anchor, Stop/Pause commands;
  GPU-only meshes are validated by declared channels without treating unavailable CPU UVs as missing.
- `MobControlKeys` and `CyalumeControlKeys` TRS channels now deserialize and update distinct native
  11-matrix globals. Verified two groups each and matching group-2 rotation matrices at t=12.983.
- Still missing: native palette aliases, mesh-color rewriting, event overrides, full mob mask/color
  initialization and reference-side movement comparison.

### Insets and resource lifetime

`MultiCameraCompositeRenderFeature.Execute` now resolves the current camera color target because
URP PostProcessPass swaps it after SetupRenderPasses. That is the proven missing-panel bug.

URP Core 14 `RTHandles.Alloc(RenderTexture)` owns its texture; the previous wrapper disposal destroyed
camera targets during reload. Drawing with a property block now borrows the texture, and explicit
release detaches camera targets first. The latter lifetime repair needs another engine test run.

### Reference content selection

`live_recommend_formation` joined to raw `dress_data`, `chara_data` and exact asset-index entries supplies
an ordered cast. Invalid/incomplete/special unsupported data returns errors and no replacement members.
Dress 31/32 correctly uses body type 11; recommendations are explicitly distinct from a user-selected
custom reference snapshot. The previous cached four-character uniform loop is removed from debug loading.

## Retractions and measurement limits

- Earlier “y=29.6 fixed” was a stale future-key read. No verified teleport fix was demonstrated then.
- `object_001`'s mesh is healthy; its “zero pixels at every beat” test never advanced frames and cannot
  dismiss the user's green report. GPU packed UV/vertex data must not be decoded as float32 unconditionally.
- The giant pink/orange seek captures cannot measure intended bloom or diffusion. Their mean/p95 values
  and +25-luma conclusions are discarded, not calibration targets.
- Changing from two Gaussian pairs to one changes variance/extent, not a universal 2× blur radius.
- `Cull Off` is not native `Cull Back` and does not rasterize every triangle twice.
- Absence from a partial shader extraction is not evidence that the game never tonemaps.

## Blockers and next completion evidence

1. Restore a playable official live with the same ordered cast/costumes/settings and a visible game window.
2. Restore responsive Unity command handling; no destructive process restart has been attempted.
3. Extend the official capture bridge or use an authenticated frame-capture path with atomic frame/time
   pairing. A list of single screenshots cannot establish that every frame was captured.
4. Run complete 146-second fixed-step and ordinary playback sequences, compare aligned camera/scene
   content with explicitly recorded UI masks, repeated baselines and difference images.
5. Finish all active missing scene/render channels, then inventory other live scenes and quality variants.
6. Only after those requirements are covered can a no-visible-difference completion claim be considered.
