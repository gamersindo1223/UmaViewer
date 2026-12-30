# Fidelity tools

These tools provide evidence for a render comparison; they do not certify the whole game by themselves.
Run commands from the workspace root. Captures should be stored outside `Assets` to avoid large import
queues. The current evidence directory is documented in `docs/LIVE_FIDELITY_STATUS.md`.

## Script retention and deferred automation — 2026-12-13

The legacy external ordinary-Play runner is deferred. Do not reconstruct it as part of unrelated
viewer work. Temporary folder paths in older entries below describe historical runs only. They are
not prerequisites for using the viewer, and are not a license to start unprotected automated Play.

Keep runnable tools, helper modules and required templates in version control under `tools/` or
`tools/fidelity/`; Unity editor utilities belong under `Assets/Editor/`. Never put the only copy of
any script in `%TEMP%`, `AppData/Local/Temp`, or a generated run directory. Pass durable private
inputs and a new output directory explicitly. Keep private configs, models and receipts out of Git.

## All-live sweep, varyings and native-body tools — 2026-11-22

`live_sweep.py` drives the reviewed **external** ordinary-Play guard sequentially and records eight
independent runtime predicates per live. It does not certify pixels. `summary` aggregates the retained last
attempts; `compare` reports predicate regressions/improvements and lives present in only one run. A transport
failure is a harness result, not a live failure. The full 62-live run remains pending.

```bash
python -I -B -m unittest discover -s tools/fidelity -p test_live_sweep.py -v
python -I -B tools/fidelity/live_sweep.py summary --run D:/captures/live-sweep
python -I -B tools/fidelity/live_sweep.py compare --baseline D:/captures/live-sweep-before --current D:/captures/live-sweep-after
```

Engine execution additionally requires `--harness`, `--reviewed-guard`, `--native`, `--seed`, `--instance`
and an output directory; optional `--catalog`, `--music-id`, `--resume` and `--transport-retries` have the
semantics in `live_sweep.py --help`. Do not replace the external guard with unprotected Play, and do not run
it during a user-owned preview.

`live_native_effect_varyings.py` generates each LiveNativeEffect shader's varyings struct from the fields its
own programs write/read. `--check` writes nothing. The current generated maximum is seven interpolators;
this source invariant still needs Unity's per-shader compile receipt before live1025 can be promoted.

```bash
python -I -B tools/fidelity/live_native_effect_varyings.py --check
```

`native_body_disasm.py` (post-push working-tree tool) reads an October PE snapshot with `pefile`+`capstone`,
resolves relative calls/jumps and annotates RIP-relative addresses. It performs no game or Unity operation.
It assisted the partial `BgLiveWave` decode; it is not evidence that the wave runtime is implemented.

```bash
python -I -B tools/fidelity/native_body_disasm.py --pe D:/il2cppdumper/_dump_oct/GameAssembly_dump.dll --rva 0x52E1A40 0x52E19B0
```

Attribution, exact commit inventory and current acceptance limits: `docs/SESSION_FINDINGS_20261122.md`.

## Latest direct Unity verification — 2026-11-15

Main's owned additive-scene invocation passed111/111native initialization/layout cases and20/20preview
animation cases, zero failures/skips/unexpected warnings/errors, while retaining dirtyVersion2loaded
and unchanged. These invoke the actual compiled fixture methods in Unity with setup/teardown, real
controllers/curves and an explicit installed layout witness; they are not a general TestRunner job or
installed-model/browser/live/gacha/export playback. Exact receipts and preservation scope are in
`docs/LIVE_INTEGRATION_VERIFICATION.md` and the external `native-init-layout-additive-01` /
`preview-animation-cases-additive-01` evidence. Latest full compiler914sources/0errors/36warnings.

Only reviewed synchronous synthetic diagnostics may use `run_additive_diagnostic.py` against an owned
anonymous additive scene: preserve original scene handles/root IDs/dirty flags, exact static references,
Config OS read-lock and all source/native fingerprints. It does not authorize Play, general tests,
saving/discarding user changes or broad scene mutation. Full workflow/capture verification remains pending.

## Earlier sequential repair verification — 2026-11-15

Latest full offline compiler remains913sources/0errors/**36warnings** (`compile-quality-lock-2026-11-15-01`).
Protected Unity job `f1821b076bbf4fb999b4759424ac9fca` passed**106/106,0failed/0skipped,rootPassed** for
quality/roster/database after the actual SaveData lock was reproduced. Ordinary Play now explicitly uses
viewer-native-constructor quality/display policy; strict saved-reference APIs still reject locked sources.
Actual guarded1004empty-cast rerun passes SQLite5 and confirms the requested help paragraph is absent,
but reaches a separate scaled/rotated presentation-layout exception before preload. Full live startup
is **not** accepted. The next sequential repair owns that layout, not another DB workaround.

`docs/LIVE_INTEGRATION_VERIFICATION.md` links exact results. External `play-guard-02` preserved original
Config/source/settings/package bytes+mtimes and native meta/master/SaveData.db+sidecars, restored clean
Version2 and released owned locks. Original Config is fingerprinted/write-locked, never parsed/copied;
only ABKeyText is admitted privately from a proven generated local-only seed. Pre-fix guard01 did not
fingerprint SaveData and is not retroactively credited for it. Expected negative-test warnings remain
reported separately from valid-run diagnostics. Prior facial28/28androster42/42runs below remain bounded
historical results, not full suite/catalog or native-pixel parity.

## Earlier sequential repair verification — 2026-11-14

`docs/LIVE_INTEGRATION_VERIFICATION.md` records the current exact-source boundary: full offline
compilation913sources/0errors/**36warnings**, protected facial rerun **28/28passed**, and protected
roster/database run **42/42passed**, each0failed/0skipped/rootPassed. The preceding26/28facial failure
is retained, not overwritten. Receipt root:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/`.
These engine runs preserve Config/source/settings/package bytes+mtimes and restore clean Version2
without saving. Their synthetic fixtures need no native input or Play. Facial console-after had no
errors/warnings; the roster run retains one explicitly expected stale-reference negative-test warning.
Actual ordinary preload→LiveScene→Play, full lives/shaders/natural playback and matched pixels remain
unmeasured; compiled routing assertions are not scene execution.

The external `scripts/run_selected_protected_tests.py` there preserves clean-scene isolation and the
original Config OS read-lock **without parsing Config contents**. Its seven local protection/acceptance
tests pass; original scripts/guards remain unchanged. Do not reuse the older isolation runner unchanged
when its original-Config reads conflict with current protection instructions. Check current scene/test
ownership and source freeze before every engine run; a prior clean scene is not standing authorization
to discard later user changes. The local-headroom waiver applies only to the explicit current
continuation and is not a permanent change to these tools' defaults.

## Checkpointed all-live regression runner

`live_catalog_regression.py` reads a fresh `live_inventory.py catalog` output, then parses every locally
available timeline candidate one bundle at a time. It retains official and expanded cohorts, raw
worksheet variants, dependency gaps, camera masks and active/disabled channels. Source presence is
never reported as runtime success. Both physical-memory and commit headroom must remain at least2GiB.

```bash
python -I tools/fidelity/live_catalog_regression.py plan --catalog D:/captures/current-catalog --out D:/captures/new-live-plan
# Optional reuse: --prior-plan D:/captures/previous-live-plan/plan.json
# Each cached native source SHA is rechecked; partial probes are never reused as complete.
python -I -m unittest discover -s tests -p test_live_catalog_regression.py -v
```

`--data-only-startup` is an explicit Editor-only scan mode. It omits unrelated browser thumbnails and
menu rows, not native model/live data or rendering. It is rejected without the local-only JP guard;
the guard snapshots/restores its process flag. Normal/player startup is unchanged.

Engine execution is opt-in, sequential, and requires the **reviewed external local-only JP Play guard**
(`arm.cs.txt`, with exact Config/scene/options/native-fingerprint restoration). The runner does not
silently invent, install or bypass that guard. Use a new output directory; optional `--music-id` limits
execution but leaves every other case explicitly unrun. `--resume` verifies the same plan/guard/observer/
runner hashes and never resumes an unconfirmed-cleanup attempt automatically.

```bash
python -I tools/fidelity/live_catalog_regression.py run --plan D:/captures/new-live-plan/plan.json --guard D:/captures/reviewed-guard/arm.cs.txt --out D:/captures/new-live-run
```

Each attempt retains its request, guard body, observer body, console, per-frame JSONL, terminal result
and cleanup receipt. `checkpoint.jsonl` is append-only. Memory cancellation stops only that guarded
attempt and retains all later cases as unrun. A pre-unlock cleanup report is not final confirmation.
Native recommended rosters are checked without random fallback; only authored variation selectors may
change a selected character. Unsupported mob/dress/variant cases stay blocked. The external observer
never alters clocks inside render callbacks; it records fixed-step behavior and optional transition
screenshots outside those callbacks. Audio is explicitly paused during this traversal, so it is not an
audible synchronization test. Unasserted active channels are listed, not accepted by omission.

Engine roster planning now retains `live_roster_evidence.py` receipts: native-order fixed-member
append, explicit story sets with packed runtime slots, editable dress allowlists, singer permissions
and successor conditions. Optional `plan --contexts path.json` supplies a case-ID map of explicit
recommended/story/snapshot/free-choice contexts. Unspecified cases use the recommendation policy only
when recommendation rows exist; no selector silently replaces a character to obtain a variant.
Native no-second-dress `-1` is preserved. Motion-group length is never an actor count.

Every engine attempt now records `console-attempt.jsonl` and a complete diagnostic receipt from before
guard arm through cleanup. Actual warnings/errors fail acceptance, including startup/teardown messages;
normal Unity logging remains enabled. Missing receipts fail closed. Import/unit-test success still is
not proof that an entire scene rendered correctly.

Current status and measured limits: `docs/LIVE1004_RENDERING_REPAIR.md`, `docs/LIVE_CATALOG_COVERAGE.md`.
The observer is compile-tested; full-scene execution remains memory-blocked, not runtime-accepted.

## Current verification boundary — 2026-11-11

Current runtime and regression sources compile externally with the installed Unity compiler and cached
references: 403 runtime files, 104 test files, zero errors and zero warnings. Python suites pass 176/176
and capture-verifier tests pass 73/73. This does not execute the new Unity/NUnit/GPU tests. The latest
full engine run (1,723/1,723) predates the newer channel integrations; the later 91-case song-part run
and native part/target imports are separately verified.

The Unity MCP endpoint is currently unavailable. Do not reopen/recover scenes automatically or replace
the guard with unprotected startup. Resume engine tests using the established clean-scene isolation and
original Config read-lock once the editor is available. Last all-worksheet schema count is 4,701 missing
groups, before newer carriers; only a fresh actual-engine reimport may update it. Full-duration all-case
playback and official pixels are still incomplete. Exact receipts and the settings timestamp exception:
`docs/LIVE_INTEGRATION_VERIFICATION.md` and `docs/ALL_LIVE_NATIVE_AUDIT.md`.

## Unity bridge

```bash
python tools/fidelity/unity_mcp.py resource mcpforunity://editor/state
python tools/fidelity/unity_mcp.py tool read_console --arguments '{"action":"get","types":["error"],"count":20}'
python tools/fidelity/unity_mcp.py code < inspection.cs.txt
```

The client handles SSE notifications separately from responses, returns as soon as its response event
arrives, and treats nested Unity `success:false` as an error. A transport connection is not proof that
Unity's main-thread command pump responds.

## Local gacha sequence recorder

`record_gacha.py` and checked-in `record_gacha.cs.txt` replace the lost temporary camera-target driver.
They never start/stop Play, install a runtime/Editor component, or clear scenes. Start from an
initialized, unpaused Play session yourself. Existing gacha sessions, lives, armed recorders, active
asset/scene loaders, loading screens, roster markers, and non-default simulation/audio clocks are
rejected. Dirty Edit scenes are reported and left untouched; clean Edit scenes are also rejected.

Prepare offline (the output directory must not already exist):

```bash
python tools/fidelity/record_gacha.py prepare --cards 108902 --outdir D:/captures/gacha-new-single
python tools/fidelity/record_gacha.py prepare --cards 102701 100701 108902 102701 100701 108902 102701 100701 108902 102701 --outdir D:/captures/gacha-new-ten
```

These are explicit example selections, not a built-in roster or a draw. Exactly **one or ten** local
card IDs are required in slot order; duplicates remain separate slots. Loading uses
`GachaReplayCatalog.Build`, `GachaPreviewRequest.Single/Ten`, and `LoadPreview`. Availability is checked
against the local master/index/files. No account/currency operation, result RNG, downloads or
native-game bridge is used. Native intro is on by default; `--no-include-introduction` disables it.
Native opener/presentation defaults come from `GachaPreviewRequest`, not the recorder.

The engine owner can submit the retained source through the existing strict client:

```bash
python tools/fidelity/unity_mcp.py code < D:/captures/gacha-new-single/request.cs.txt
python tools/fidelity/record_gacha.py wait D:/captures/gacha-new-single --timeout 900
python tools/fidelity/record_gacha.py validate D:/captures/gacha-new-single
python tools/fidelity/record_gacha.py cancel D:/captures/gacha-new-single --reason "Stop this capture"
```

Alternatively, `record` with the same arguments as `prepare` creates a **different new directory**,
submits once through `unity_mcp.py`, waits, and validates. `prepare`, `wait`, `validate`, and `cancel`
are filesystem-only; only `record` (or explicit `submit(client, request)`) contacts Unity.

### Render, clocks, and ownership

- The handler attaches to `RenderPipelineManager.endCameraRendering` before loading. Forwarding the
  loader's native coroutine yields allows setting the session's `camera.targetTexture` as soon as
  its camera exists, **before its first render**. The RT is `R8G8B8A8_UNorm`, explicitly
  `D24_UNorm_S8_UInt`/depth24, non-sRGB, single-sample. The format is support-checked and read back:
  Unity's depth24 constructor alone selected D32S8 on the measured D3D11 device. Only `ReadPixels`
  from that normally rendered target is used: no `Camera.Render`,
  `LiveCaptureUtility`, `WaitForEndOfFrame`, manual `Advance`, or private reflection/mutation.
- On the **same coroutine tick** as `LoadPreview` completion, `PlayPause` holds the first pose at cut/
  presentation time zero. Only then is `captureDeltaTime = 1f / 30f` set. Frame zero asserts both
  clocks are zero; its `deltaTime` can still be the last loader delta. Subsequent player frames must
  be consecutive and read back 30fps cadence.
- `EditorApplication.update` resumes after frame zero and acknowledges tap waits after
  `--wait-tap-hold-frames` (default 6 = 0.2 seconds of captured intervals). Including the initial wait
  frame gives 7 tap-wait images. This is a capture interaction setting, **not game timing**. Voice
  waits auto-continue in the session; the recorder never calls `Continue` for voice. Cut time may
  freeze/jump while presentation time advances; both are recorded separately. Frame count is not
  inferred from `duration * 30`.
- Controls, event detachment, `Stop`, restoration and disposal are outside render callbacks. The
  recorder never pauses the Editor. Success/failure/cancel stops only its own new session and
  restores capture settings, with camera/builder/ownership readbacks. Prior preview objects are not
  destroyed. Session-owned clone destruction is deferred by native `Stop`; this is not a heap audit.
- Load/overall/render-stall wall limits default to 180/900/30 seconds (`--load-timeout`, `--timeout`,
  `--stall-timeout`). `--max-frames` is a failure safety limit, not interval completion. Cancellation,
  Play exit, assembly reload, console errors and lost frames fail closed. A dead/unresponsive Editor
  cannot acknowledge cleanup: `driver.json` reports `cleanupConfirmed:false`, requests cancellation,
  and exits nonzero without fabricating engine success. Keep the Editor available until cleanup.

### Outputs, scope, and pending engine smoke

- `request.json`, `request.cs.txt`, `schema.json`: exact selection/settings, retained source/hash,
  and schema. A retained exclusive `engine.claim` blocks repeated execution of that request.
- `frames.jsonl`, `frame_000000.png`, ...: consecutive player IDs, independent clocks/wait types,
  cut instance/result/card, camera transform/FOV, actor `Position`/head/blink, shader eye arrays,
  authored prop-name/root activity, nameplate roots/visibility, audio sample/time/gain/playing state,
  image hashes and RT metadata. Duplicate cut names remain distinct by instance ID.
- `commands.jsonl`: public presentation events and all recorder controls with their source frames.
  Nameplate elapsed time is **derived** from `PresentationCommand`, not read from private state.
  The current runtime has no public comment presenter: state is explicitly unavailable, while
  comment commands and unsupported-overlay warnings are retained. Missing eye/blink data stays null.
- `console.jsonl`: warnings/errors/assertions/exceptions from preflight through cleanup, with stack
  traces. Terminal manifests also retain session warnings.
- `recording.json`: native terminal state and final cleanup. `driver.json` reports orchestration
  failures/unconfirmed cleanup; `validation.json` records successful offline validation.

Scope is **local preview sequence**, not official visual/audio parity. Screen-space overlays are
excluded; native camera-space nameplates are included when supplied by the runtime. There is no
audio waveform capture, native DSP/mixing claim, or verified PNG transfer function. `--metadata-only`
validation skips image evidence. Old accepted manifests remain read-only references; they lack this
schema/cleanup contract and are not promoted by the validator.

```bash
python -m unittest discover -s tests -p 'test_gacha_capture.py' -v
# Optional compile-only API test using existing assemblies; never launches Unity:
UMAVIEWER_OFFLINE_UNITY_DATA="C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data" python -m unittest discover -s tests -p 'test_gacha_capture.py' -v
```

Tests cover request exclusivity, failure statuses/nested MCP errors, frame-zero/cadence, wait clocks,
tap versus voice controls, readbacks, PNG/manifest integrity, timeouts/cancellation, and cleanup.
The template compiled offline against existing Unity 2022.3.62f3 assemblies; **not engine verification**.
The engine owner must smoke-test one/ten slots, intro on/off, completion, mid-load cancel and stalled
rendering. Specifically verify that editor update handles queued resume/tap before the next player
render; if it does not, this implementation fails instead of accepting duplicate/late frames. Depth24
allocation/readback and camera-space overlay composition also require that smoke test.

## Consecutive viewer frames

In the Editor, with the next live not yet running:

```csharp
Gallop.Live.LiveFrameRecorder.Arm(
    "D:/captures/unique-session/port", 120, 1920, 1080, 60, 720);
```

Then enter Play. This example simulates from the start and records two seconds starting at show frame
720 (12 seconds). Parameters are requested count, width, height, FPS and first frame. The recorder
checks every render-frame ID, expected show time and timeline readback. Successful capture pauses the
editor so the scene remains available for inspection. `LiveFrameRecorder.Cancel()` restores state.

Outputs:

- `frame_000000.png`, ...: stage plus authored fade, without lyrics/HUD.
- `frames.jsonl`: per-frame time, scene, cast, camera, render format and validation details.
- `recording.json`: requested interval/cadence/count and terminal completion status.

The current recorder declares `scope: interval`; it does not assert complete-live coverage. The current
integer clock, cleanup/output path and evaluated timeline checks have been exercised by bounded live
recordings, including the61-frame118–119 s before/after/repeat runs documented in
`docs/FOG_DOF_FILM_VERIFICATION.md`. They are not a complete official/viewer sequence.

## Official bridge

```bash
python tools/fidelity/game_bridge.py status
python tools/fidelity/game_bridge.py screenshot --channel-order RGBA --arguments '{"path":"D:/captures/unique-frame.png"}'
python tools/fidelity/game_bridge.py convert-raw --channel-order RGBA --arguments '{"path":"D:/captures/existing.raw","output":"D:/captures/new-corrected.png"}'
```

The client uses the existing injected bridge; it does not install or replace it. Raw captures contain
an eight-byte little-endian width/height header followed by four bytes per pixel, **without a format
tag**. `screenshot` and `convert-raw` therefore require explicit `RGBA` or `BGRA`; omission fails before
a capture request. Both validate dimensions and exact payload length and refuse output overwrites.
The decoder preserves alpha; the saved comparison PNG is RGB. Conversion does not modify the raw file.

**RGBA was independently verified on 2026-11-03**, using two known opaque ImGui colors rendered into
the captured swapchain, and rechecked after restarting the game. Title/tab controls matched 14,901 /
1,141 RGBA pixels and zero reversed-BGRA pixels. This establishes byte order for the measured processes,
not the DXGI enum, HDR mode or transfer function. See `docs/CAPTURE_FORMAT_VERIFICATION.md`.
The external `game_mcp.py` PNG converter still swaps red/blue; use this repository converter or request
raw-only output until that external server is corrected. Do not infer a format from scene appearance.

Screenshots have **no atomic show clock or consecutive-frame guarantee**. Do not manufacture a full
reference manifest from independent screenshots. Metadata must come from the matching runtime build;
do not reuse old raw offsets.

## Explicit seek diagnostics (not playback evidence)

```bash
python tools/fidelity/live_seek.py state
python tools/fidelity/live_seek.py shot 12.751 D:/captures/new-port.png --diagnostic
python tools/fidelity/game_shot.py probe
python tools/fidelity/game_shot.py shoot 12.751 D:/captures/new-official.png --channel-order RGBA --window 30 --tolerance 0.05 --diagnostic
python tools/fidelity/load_and_capture.py --music-id 1083 --times 12.751 24 --outdir D:/captures/new-session --diagnostic
```

The port must be in unpaused Play mode. Its shot helper stops/moves the audio clock, pins the live
identity, waits for evaluated timeline and later player frames, and renders in a separate request.
It deliberately leaves the scene frozen. The loader refuses an existing live or roster instead of
clearing it. Use `LiveFrameRecorder`, not independent seeks, for animation/playback comparisons.

Official shots pin `Director.get_Instance`, wait for an advancing clock, and take fresh samples
immediately around the screenshot request. Both residuals must be within the requested tolerance;
missed, frozen, expired or changed-Director captures fail. **Tolerance constrains the clock samples,
not the swapchain image's true time.** The bridge can return an earlier presented image. Output is
explicitly non-atomic/unverified and cannot become a full-live manifest. Both helpers reject overwrites
and discard unpublished files after a failed readback. Nested `ERR:` results fail even inside a
successful MCP execution envelope.

## Compare paired manifests

```bash
python tools/fidelity/compare_frames.py reference/frames.jsonl port/frames.jsonl --output comparison.json
python -m unittest discover -s tools/fidelity -p 'test_*.py' -v
```

Metadata, cast, image size, format/encoding, UI-layer choices, time and cadence must be compatible.
Missing metadata or unmatched frames invalidate certification, even when images happen to be identical.
Masks are diagnostic only: they cannot certify full-frame equality. Interval equality is separate from
full-live equality. Complete-live certification additionally requires explicitly complete `full_live`
recordings with a known terminal frame. Old evidence recorded before `recording.json` was introduced is
useful for visual inspection but intentionally cannot pass the stricter completeness gate.

## Spring trace analysis

Analyze an existing `Gallop.CharacterSpringTrace` v1 directory offline, without advancing simulation:

```bash
python -I tools/fidelity/analyze_spring_trace.py --help
```

The caller must supply position/rotation thresholds; no visual acceptance tolerance is invented.
The streaming report separates same-frame after-solve→late/render pairs, unique Unity frames,
internal/superseded solve calls, unpaired boundaries and focus loss/regain. Parent-relative values use
the recorded root-parent TRS, not a verified actor/model matrix. An optional ordered supplied-delta
export is preparation for replay, not proof that replay ran. Malformed/nonfinite/identity/phase issues
stay explicit. Historical reanalysis is documented in `docs/TAIL_EAR_STABILITY_VERIFICATION.md`.

## Tests

`Assets/Tests/Editor/UmaViewer.Fidelity.Editor.Tests.asmdef` contains Unity regression/GPU tests.
Offline roster tests are additional and do not replace scene loading or visual comparison.
Do not combine pass counts from separate executions into a fictitious single green engine run.
