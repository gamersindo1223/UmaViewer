# Gacha continuation verification — 2026-11-05

## Native background/music/star follow-up — 2026-11-08

### Solid-colour underlay research (latest priority)
The viewer inherits `Skybox` from AnimationCamera and exposes Unity's horizon outside authored geometry.
Native gacha uses a solid background camera atdepth5 and depth-only main camera atdepth6. The installed
engine's Camera reset yields RGB#314D79/alpha0 before cut post-processing; generic main-camera black is
not the later underlay colour. Current normal108901/swimsuit108902/commonSSR have no camera-colour
keys or2D backgrounds. Source and final clear-pass proof, exact bits and implementation boundaries are
in [GACHA_BACKGROUND_CLEAR_VERIFICATION.md](GACHA_BACKGROUND_CLEAR_VERIFICATION.md). No production
clear change yet: user live in unguarded LiveScene was left untouched, with no source reload/test/Stop.

### Measured native playback and transport
Evidence roots: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-deep-kgl9laen/` and
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-audio-final-07tt6dig/`.

- Normal firstplay reaches reported19.20/19.92intervals at19.203606/19.92818s with imaginary01and all
  threealpha layers visible in front of camera. Independent position locators give cameraY18.10 and
  modelY17.72; authored geometry is not moved to hide a placement bug. Wide side sky leakage remains
  the separate solid-background defect above.
- Exact14.43s is local2.06333447/frame62/seaside; firstplay14.453267 crossesframe63 into imaginary00.
  Do not compare these as the same shot. All21seaside MeshRenderers receive raw-local `_AppTime`.
  Native-clock vs zero-clock control changes1,056,894pixels in1920x1000 crop; repeat native clock changes
  only7pixels by1byte (mean absolute1.91e-6). Three real-play frames14.183333→14.407437 confirm active
  seaside clock1.816668→2.040771; this short check is not a jitter/full-frame reference certificate.
- Giant entrance star reproduced atbanner.55/.70/.88s with authoredbase2.934; at1.68458s three stable
  quads are160x168native units. No star rescale workaround. Separate native Flash particle scaling flag
  false is respected; authored local transforms remain. Selector screenshot confirms disclaimer absent
  and both Cheval cards displayed.
- Native BGM initially failed because WaveformTable[1] ends5114514but decoder contains5114770frames.
  Both ACB/HCA agree onloop[697968,5114514); extra256frames are an unused post-loop tail. Bounded fix
  accepts that shape only with explicit matching loopmetadata and schedules authored carrier length.
  Generic cut-in Mix remains strict; no padding/resampling/guessed tail length.
- Component transport now passes with actual local cues10/11.64interleaved samples across each loop
  boundary match decoded samples exactly. Cue11has28800frame one-time delay; early outputRMS0then
  nonzero after600ms. Cue10output spans106.552375s loop end; nonzero left/right RMS. Pause settles then
  holds AudioSource.timeSamples; resume reuses clip/cursor; backwardseek rebuilds stream and replays
  only appropriate remaining delay; Reset clears source.500mslinear exit maxresidual2.98023224e-8.
  This measures engine audio output, not OS/speaker listening or full ACF/DSP/category fidelity.

### Tests, failed diagnostics and preservation
- New49-case focused suite all pass. Full final job018f753b336d40fda22519444c226bb5:
  **1399total,1398passed,0failed,1skipped**,14.0912662s. Skip requires initialized local AbList.
  Prior full invocation was memory-blocked before test dispatch (physical1,950,199,808bytes); retry
  waited for recovery without lowering2GiBfloor or stopping any user process.
- First audio diagnostic expected the decoder read-head to freeze immediately on pause; it failed.
  Native streaming prefetch is not audible position. Corrected diagnostic checks settled audible sample,
  pausedclock/silence and retained transport; passes without production change. Failed receipt retained.
- Final full-scene recorder encountered reentrant tab/Play dispatch, records0; cleanup/readback found a
  live normal replay at8.75762s with sceneBGM bound. It was returned via HUD. This is **not** a completed
  final playback certificate. Terminal/Back/post-suspension replacement integration remains to rerun.
- Guardde2624eec5cd4e46a0bf8b281978165a and0641b807a2514ca485eae1112c11ea67 both confirmedtrue:
  originalConfig bytes/object/path, clean scene/options/timing restored, nativeDB/sidecars unchanged,
  all836source/settings/Config hashes unchanged within each run. User subsequently entered their own
  unguarded LiveScene; that preview is not the guard's to stop or restore. Older metadata failure stays.
- Nose-mask shading, native split-viewport/2D composition, scale-adjust tracks and remaining post/audio
  routes are still qualified. No new whole-face or official-pixel parity claim.

## Normal Cheval report: scoped repairs and final verification — 2026-11-08

Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-normal-repair-xp3u8u7x/` (before/isolation/first
repair) and `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-normal-final-oi3704_d/` (final).

### Verified causes and results
- **One outfit:** query`grand` matched title[Grand itinéraire],not untranslated character name. Applying
  the same query to outfit tiles hid108902 while row still counted2. Separate discovery/outfit filters fix
  it: grand/[1089] show2; discovery108902 selects it while both stay visible; explicit outfit108902 shows1;
  no-match clears selection/disables Play. Bracketed IDs and normal character-list filtering verified with
  rawID,bracketedID,fullJP label; helpers also test available English aliases without downloading/inventing.
- **11.17background:** commonSSR's bgList is intentionally empty and native R3_1 hides course. The
  camera1000 locator is motion host, not final yaw180 child (October0x4FBEAB0/0x5072B60/0x4F9BB00).
  Native002/003/004 depths changed-24.81/-9.22/-7.35 to+24.81/+9.22/+7.35; rainbow/particles render.
  Render camera pose/FOV, authored offsets and stage-off policy unchanged. Actual firstplay and repeated
  backward seeks verified; intro-off swimsuit common stage uses the same positive depths.
- **Normal expression:** at21.866665/local9.5/frame285, driven_10 lists40/48/54 (count0,arraylength3).
  Old mouth additionally applied9/36/51/52/56. Metadata filtering/signedpositive weight path retains only
  40=1,48=.3,54=.8; controlled mouth-only A/B changes11,189pixels withinx869–1113/y394–565. No guessed
  smile or normalized weights. Head80 remains used at16.5,head00late; both verify centerError0.
- **Face/eye basis:** loaded head values/native Head pose now publish through effective slot MPs after
  SolveFrame. EyeCylinder0and face/eye direction match. First run revealed transient duplicateHead during
  loader coroutine made initial binding fail; final helper retries strict binding at Publish. Native final
  late centerError0/face shadowMatrixError0. Matrix comparison on eye is irrelevant: native shadow matrix
  belongs to face. Repeated six-time seek sequence preserves valid basis and exact allowed shapes.

### Acceptance limits
The mouth defect is repaired, but **whole-face visual parity is not accepted**. Publishing real F/U
exposes a prominent nose toon-mask patch. Eight same-pose isolation captures show F/U/nosevisibility
control it; shadowalpha/matrix do not. Matching native shader uses TripleMaskMap.g, face-light angular
gate and cross-product side signs; native CPU+180X conversion and0.775threshold agree. Suppressing
nose/F/U would hide native shading, not fix a demonstrated cause. Official matched inputs/pixels remain
needed. Nameplate sample1.68458s shows3normal-size stars; supplied huge-star state not fully reproduced.
The corrected SSR effect remains portrait-sized inside a wide viewer; native split composition is not
claimed. Scale-factor/head-center-adjust tracks emit explicit warnings when authored, not guessed replay.

### Tests and preservation
Final full Unity1374cases:1373passed/0failed/1installed-comment index skip. Same jobb6be2d92... recovered
after domain reload; no fabricated rerun. Earlier targeted29/29(UI17/camera8/DB4) and66/66face-related
pass, with expected in-flight source change recorded in the first facial subset. Final source stable.
Installed DB reads now use read-only/fail-if-missing; synthetic tests prove write refusal/no file creation
and retained export writer behavior. Firstguard90ad78... and finalguard40df718... both confirmedtrue,
native meta/master/sidecars unchanged,original Config/path/object/scene/options/timing restored,all828
source hashes unchanged. Previous metadata failure marker retained; no retrospective preservation claim.
Normal final reaches23.033333s and audio drains/restoresUI; swimsuit intro-off tested through reveal/Back.
Final console's4errors are diagnostic GetFloat misuse on vector/color properties, not playback errors;
failed readback attempts and all raw receipts remain in the evidence directories.

## Final repair verification — 2026-11-08

Evidence root: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-final-6nc417lc/`.

| Check | Actual result | Limit |
|---|---|---|
| Full Unity suite |1,333total;1,332pass/0fail/1skip|Installed-comment test needs initialized AbList; passed separately, not a second no-skip suite|
| Focused fixtures in full run |16particle clock,86mirror,40UI,24audio owner|Real PlayerLoop caret/error tests included with no duplicate-EventSystem logs|
| First-play stadium |6.271763/7.160232s coherent gates/stadium,UI hidden|Diagnostic pauses; no full-frame official parity|
| Cheval blush clock |17.900662s,5/1/1particles,ages1.0999993..1.0999997s|Authored red intensity preserved; official comparison unresolved|
| Native banner/HUD |57draws,origin(.5,.21875) at4sizes; portrait controls usable|Expanded portrait HUD overlaps bottom banner; native split canvas not reconstructed|
| Selector |108901normal/108902swimsuit both have artwork; sidebar ends at1620of1920px|Unity button callbacks/events tested; OS pointer injection had no effect|
| Completion |Fresh single reaches23.3666649s,2Continue events,audio tail then UI/search restore|No seek in final-source run; diagnostic pauses remain|
| Failed replacement |Actual LoadPreview(null) rejects and preserves paused prior replay/lease|Preflight only, not failure after candidate suspension|
| Native mirror |Real live10122ground_mirror000/umamusume class,512x289RT,native receiver/caster/blur|Synthetic marker/camera,not complete live/cut parity|
| Mirror pixels |3,984left/0hidden/3,981right changed pixels; left repeat byte-exact|Same target,4actual render states; native options outside this path remain open|
| Mirror resize/cleanup |Portrait RT162x289;materials/source restored,ownedRT/camera/feature destroyed,invert0|No MSAA/XR/normal-shadow acceptance|

Test transport disconnected on a normal domain reload; reconnect retrieved the SAME completed job
624bb9fbb82e4485860bcd781856ed50. Native process inputs restored and821source hashes unchanged.
Earlier UI55/56failure was a test-only deferred Destroy call in EditMode; corrected real-Play fixture
passes in full run. New particle fixture was initially unimported: the110case run did NOT include it;
full import and final details verify all16executed. Preserve these failed/partial attempts honestly.

Mixed-ten retry observes all10result indices and20common/unique cut identities, voices/comment-outs
advance normally, stored terminal115.466667s, followed by HUD/UI restoration and0remaining sessions.
First attempt timed out on a wall-clock budget spanning a long editor/desktop gap; not proven game
freeze. Retry diagnostic missed terminal because HUD released between editor observations, then
reported overall-timeout after completion. Its state sequence is traversal evidence, NOT a completed
recorder receipt. No speculative repeated-SSR change was made. Explicit lineup snapshot restored.

Final cleanup qualification: Config exact bytes/object/path, EnterPlay options, clean Version2 scene,
timeScale1/captureDelta0 and821source/settings hashes restored. Native master hash unchanged, but
meta SHA c41f6317...→4bcdc738... and meta-journal timestamp changed. Receipt e2af75... has
confirmed=false; guard unarmed/unlocked but audit dispatcher retained. Native files were NOT restored
or overwritten; do not claim native preservation passed. See native-fingerprint-diff.json.
Bounded source audit finds no meta UPDATE in the tested loading path; startup's Sqlite3MC.Open is
nevertheless READWRITE|CREATE with SELECT-only usage, not enforced read-only. Explicitly read-only
follow-up keeps hashes/mtimes stable and confirms4target content identities unchanged against older
Nov6catalog, with only3stage s-flags0→1. That baseline predates the pre-Play hash and cannot date or
explain the full c41→4bcd difference. No writer attribution is established.

## Reported stadium/UI/model repair — 2026-11-07

The958-frame capture below contains the broken stadium/sky/gates at frames188/214 around6.26–7.15s.
Its capture cadence, cleanup and eye-upload audit remain valid; they did not establish stage or full-window
UI visual acceptance. First playback with the valid-only native background reducer now shows coherent
stadium/gates at6.27561s and7.164817s:10gates,36active renderers,effectiveClip=null,viewer UI hidden.
No stage-scale or camera-offset workaround was applied (October AlterUpdate0x500A280).

Actual selector/button-event playback verifies:
- Cheval108901 enters crd108901_001 and renders body00 with authored face/eye head80 at16.5s.
- FineMotion102201 enters crd102201_001 and renders target-owned body1022_00 at15.5s; no exclusive-dress
  exception. Swimsuit108902 remains separately discoverable with its outfit artwork.
- Back restores108901selection; external Stop restores102201selection, HUD/session null and0scene replays.
- Post-seek playback through the final waits reaches23.3666649s, retains HUD during pending audio and
  automatically restores108902search afterward. This is completion/cleanup evidence, not uninterrupted
  whole-replay acceptance. Native desktop coordinate click had no effect; Unity Button pointer-event
  dispatch was verified instead, so this is not an OS-level mouse hit-test certificate.
- Name banner elapsed1.5178833s:57active draws, origin(.5,.21875), uniform scale.00520833349 at1920x1080,
  960x540,540x960,1280x800. Title/name/3stars inspected; temporary GameView slots removed/index restored.
  Portrait HUD is too small and settings overlap selector content; responsive follow-ups require rerun.

Ten stable17.9141254s renderer-isolation captures identify face_alp_01 and faceline_add_01 as the saturated
red contributors. Native5/1/1particles, static face mesh, red gradients, two-sided additive and
saturate(2*RGBA) are authored; both native/viewer use Gamma. Missing IsUseFixedTimeForShort accounts
for age1.114126s instead of native frame166-minus-play133=1.1s, not the whole redness. Timing repair
is separate from unverified official same-frame intensity; no authored color/count/shader change.

Smoke guard cleanup e063a713dea24a6aa4d5ddc81b0b74a9: original Config object/path/bytes, options, clean
Version2 scene restored; native DB/sidecars unchanged and820source/settings/Config hashes unchanged.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-smoke-48r93mbp/`.
Source follow-ups and the final full regression are newer work, not covered by this snapshot.

## Actual post-adapter Cheval playback — 2026-11-07

Fresh guarded original-editor run `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-cheval-playback-_fb03ppl/capture-warm/`
completes958consecutive960x540frames,6native cuts and the23.3666649s native terminal. Recorder
validator passes PNG/identity/cadence/waits/audio/deferred cleanup:46voice-wait,30presentation-wait,
182tap-wait frames,0clock-jump sequences,0capture errors.16known render/audio warnings remain.
Card108902 resolves character1089, body/head outfit30, authored dress108930. The90-frame WaitTap
hold is a recorder interaction, not edited native timing. Audio drain0.1305674s; wall144.3684948s.

Inspected PNGs:391upright native SSR comment;575Cheval/beach/shoreline/ring;789native title/name/3stars.
This establishes actual output, not correct official same-time composition. Per-frame eye step/feather
MPB/material readbacks and loaded `authored-eye-tracks.json` were added only to the external capture
body, whose modified hash/addendum is retained; production and original validator are unchanged.
Independent audit of retained playback verifies837active eye-slot samples:447with default step.4,
390Cheval-reveal samples with authored step0; feather.1throughout. Both scalar uploads are explicit,
with0mismatches and maximum residual exactly0. Finite highlight arrays2/3/2coexist in all837;
221within-cut changes establish dynamic data, not equality to an independent highlight baseline.
Excluded2,037inactive samples, including121stale completion-cut Cheval values. Gate-exit's exact
active group index was not captured; all11candidate groups agree on these scalar defaults, so
its23comparisons require no guessed binding or presentation-clock-derived key time.33authored
keys/15groups include12valid step0keys in Cheval's reveal and no valid feather keys. Warning-set
comparison is17→16, only EyeToonStep removed, none added; not a controlled image A/B.
Audit: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-cheval-evidence-audit-m9uy8ni6/output/audit.json`.

Two previous requests cancelled before replay acquisition and one during loading under2GiB physical
headroom, all0frames. Their cancelled manifests and cleanup receipts remain retained, never counted
as passes. Warm-cache run's active observations stayed above2GiB; a lower1.910GBphysical sample was
recorded only after terminal completion. No safety floor was lowered and no user process was stopped.

Guard cleanup25da04acf70747008f51f5dd9b68bfbc and later editor readback confirm original Config object/
path/bytes, options mask, clean Version2 scene, timing and native DB/sidecars restored;809source/settings/
Config hashes unchanged. Official game observation is Home/Menu; no matching free replay capture yet.

## Native GPU execution through Unity MCP — 2026-11-07

MCP recheck is responsive and recovered memory permitted the6native-eye GPU cases to run.
All6failed with red1rather than.56..8. A direct readback isolated fixture back-face culling:
original winding left the magenta clear color(1,0,1,1); reversed winding gave exactly
(.68,.34,.17,.65) at both tested depths using the unmodified native ToonEye shader.
Only the test mesh winding is corrected; no production shader, adapter value or tolerance change.
The corrected6case rerun passes6/6 (0fail/0skip,1.7666903s), including presentation-to-pixel
uploads and matrix/keyword/target restoration. Native test variables were restored after every
completed run. Fresh full suite after the adapter and fixture correction:1,150cases,1,149pass/
0fail/1installed-comment/index skip,25.3123831s.809source/settings/Config hashes unchanged;
process test inputs restored. This is not native Cheval playback or full official parity.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-mcp-recheck-wi_kbp5n/`.

## Eye shading continuation — 2026-11-07

Missing EyeToonStep/Feather uniform publication is reproduced by12/12failing new engine regressions.
A minimal eye-material-slot adapter now uses `_ToonStep`/`_ToonFeather`, native defaults.4/.1 and
post-interpolation clamps0..1/.0001..1 (October0x506A100/0x506A050/0x51A9F00). Post-fix eye and
presentation suite55/55passes; no shared-material/body/hair override was added. Native-shader
pixel fixture is compiled; independent review corrected its failure-path bundle cleanup, global
matrix restoration and keyword isolation, with a new state-roundtrip test. Execution remains
memory-gated:180s preflight stayed below2GiB commit headroom (0.484..0.973GB), so no GPU test
was dispatched; this is neither a failed shader test nor a pass. A second60s attempt also stayed
below the floor (1.479..1.985GBcommit), with no environment setup/test dispatch. Current Edit readback
confirms no test-variable/guard residue. Cheval's authored step0readback is still pending. Silhouette/saturation
remain stateful unsupported paths; no guessed uniforms or shader rewrite were introduced.
The1,132-case full run and single/ten captures below predate this adapter, not final acceptance.

The previously skipped installed-comment assertion also passed separately in this continuation's
initialized373,775-entry local viewer. Guard cleanup confirms original Config/scene/settings and
native DB/sidecars unchanged. This remains separate from a complete no-skip NUnit run.

## Current full-suite rerun — 2026-11-07

After the live animation/two-color material changes, the original editor ran1,132tests:
1,131passed/0failed/1installed-comment/index-dependent skip,20.9838436s. The earlier unconfigured
run had4environment skips; process-only native-path provisioning from Config exercised three of
those in this new full run and was restored afterward.807source/settings/Config hashes stayed
unchanged. The initialized native-comment assertion and local single/ten captures below remain
separate evidence; these tests are not fresh official parity or focus-recovery captures.

Report: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-verify-e10jepp3/full-native-env-tests-result.json`.
Separate Python runs:109discovered/108pass/1optional-compile skip (31.466s) and73/73fidelity utilities
(6.045s); never combine these into a Unity count.

## Fresh integrated local playback — 2026-11-07

Guarded original editor, current layout/render ownership code, normal-camera-target recorder:

| Run | Consecutive frames | Voice waits | Presentation waits | Tap waits | Warnings |
|---|---:|---:|---:|---:|---:|
| interactive-single1 |980|68|30|182|17|
| interactive-ten1 |3,025|151|93|1,001|18|

Both validate images/cadence/terminal completion/audio drain/deferred cleanup with0capture errors.
Ten observes all result/banner indices0–9 across17cut instances; terminal59.6s. The longer90-frame
interaction hold exposes complete native title/name/stars; one/two/three-star and upright SSR comment
frames were actually inspected. Nameplate placement derives from the read parent/canvas contract,
not a tuned offset; separate native UICamera composition and complete official parity remain unverified.
Voice waits vary between runs; no zero-difference repeat claim for these current captures.

The skipped `InstalledCommentDeserializesAndUsesItsOwnLabelAndLocatorTimes` assertion method also passes
once in initialized Play (373,775indexed assets), called explicitly—not a replacement full-suite count.
Final guard cleanup and later readback confirm Edit/unpaused, timing0/1, restored original Config object/
path/exact bytes, EnterPlay settings and clean scene; no active replay/trace/owned runtime feature.
Native DB/sidecars unchanged and771source/shader/assembly files stable during playback.

Evidence: `C:/Users/Lenovo/AppData/Local/Temp/Uma-gacha-batch-harness-0k9j9_bk/interactive-single1/`
and `interactive-ten1/`; guard receipts at `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-safeplan-qo0uha6k/`.
Natural spring traces have zero post-solve overwrites, but locked desktop prevented real focus regain;
see TAIL_EAR_STABILITY_VERIFICATION.md. No game gacha screen/account/purchase action was used.

## Current combined regression and authored nameplate parent — 2026-11-07

Full original-editor D3D11 run:1,094 tests,1,093 passed,0 failed,1 native-index-dependent comment skip.
Renderer lifecycle11/11, projection/stencil4/4, native layout/integration13/13 pass. The earlier synthetic
Animator failure was measured frame11/11/11 across editor yields; actual-player-frame waits fix the test
protocol, not production ownership. Result: `.../Uma-gacha-batch-harness-0k9j9_bk/full-layout-tests-result-nov07.json`.

AnNativeUiLayout reads GachaMainView FlashRootArray and its complete RectTransform chain, plus the
ordinary GameCanvas scaler identified through UIManager ancestry (not split Left/RightUIRoot siblings).
Nameplate uses explicit viewer logical orientation and separates parent UI units from Flash-local scale.
Installed readback: landscape canvas1920×1080/origin(0,-120), portrait1080×1920/origin(0,-540); no such values
are baked into production. Tests cover other anchors/scales/variable strings/counts and failed references.
Final visual placement and current native single/ten playback are now being verified independently.

## Renderer-lifetime attribution — 2026-11-07

New `.../Uma-gacha-batch-harness-0k9j9_bk/single5/` capture completes860 consecutive frames,
terminal23.3666649s,115 voice-wait/31 presentation-wait/14 tap-wait frames. Original validator passes,
audio drains, cleanup completes, wrapper returns Edit/unpaused; native DB and original source hashes
are unchanged. Different voice-wait counts from single4 are recorded, not claimed identical replay noise.

`comment-in_end.json` and `comment-out.json` establish why comment pixels are absent:31 and28 queued
draws respectively, `sameFeatureList:false`, `featureInstalled:false`, `featureStillOwnsOverlay:false`,
`overlayDisposed:false`, null pass/stencil. The current renderer contains only its8 asset-backed features,
not comment/film/correction. URP14 `UniversalRenderPipelineAsset.CreatePipeline:748–750` destroys a
renderer obtained before its first pipeline frame; later renderer-data rebuilds have the same lifetime
hazard. The presenter still owns valid geometry/animation; rendering ownership was lost.

Source correction rebinds fresh target-camera features before pass enumeration and before gacha post
sampling. It does not re-add disposed instances, mutate lists inside renderer disposal, reset Flash or
companion clocks, or change authored projection/stencil/layout values. New tests and corrected capture
are pending; metadata success alone still does not certify pixels.

First repaired run `single6/` completes1,002 consecutive frames,90 voice-wait/30 presentation-wait/
182 tap-wait frames (90-frame capture-only interaction hold),17 warnings and no capture errors. All
comment/film/correction features are installed on the live list and the pass has a960×540 stencil.
Actual frame401 shows comment pixels but vertically inverted; frame870 shows full title/name/3stars.
Source fix now removes pre-converted GPU projection passed into `CommandBuffer.SetViewProjectionMatrices`,
including restore: URP14 ScriptableRenderer:156–163 explicitly passes raw projection because this command
performs conversion itself. An asymmetric above/below-center GPU regression and fresh capture are pending.
No authored camera/layout/texture flip or timing value was changed to hide the inversion.

Second repaired run `single7/` completes1,005 consecutive frames:93 voice-wait/30 presentation-wait/
182 tap-wait,17 warnings, no capture errors, original sources/native DB hashes unchanged. Frame401
visibly contains upright comment text; both comment-state snapshots retain correct list/pass ownership.
Projection/stencil GPU4/4 and renderer-lifecycle11/11 pass in the real editor. A first lifecycle run
selected0 tests because the new file was not imported; its first import then rejected unsupported NUnit
NonParallelizable. Both invalid attempts are retained; only the subsequent actual11-case run counts.

Nameplate placement remains separate: native GachaFlashActionHolder routes the name action through
GachaMainView.FlashRootArray[1], an authored bottom-anchored RectTransform. The current presenter centers
the Flash root and omits that parent. Full native canvas/safe-area sizing must be resolved before applying
its layout; no hardcoded offset is justified by the now-visible text/stars.

The late single4 frame851 visibly contains native title/name text. Only11 frames total showed the
nameplate (up to0.33318s) because the recorder intentionally advances after6 tap-wait frames. A longer
capture-only interaction hold is needed to inspect complete entrance/stars; do not change native timing.

## Fresh single playback and newly reproduced visual gap — 2026-11-06

`C:/Users/Lenovo/AppData/Local/Temp/Uma-gacha-batch-harness-0k9j9_bk/single4/capture/` completes
**889 consecutive960×540 frames**, terminal cut23.3666649/presentation29.59989 seconds. Original
recorder validation passes:144 voice-wait,31 comment-exit/presentation-wait,14 tap-wait frames, no
clock jumps/errors, audio drain complete, cleanup confirmed. Wrapper exits to Edit/unpaused; native
DB/sidecar hashes and original project sources remain unchanged.21 unsupported/unverified warnings
remain. This is one complete current local run, not repeat/official parity.

Images were now actually inspected. Tazuna/wooden corridor and Cheval's beach/inflatable ring render,
but frames442 and529 show **no SSR comment pixels** despite public state visible/in_end or out.
Frame846 contains a rainbow banner line across the face; name/title completeness still needs later
entrance frames checked. Those are reproduced visual gaps; metadata-only success is insufficient.
Trace comment projection/render target/material ordering before changing values or claiming it works.

Mixed ten1 stopped during loading at the1GiB system-memory safeguard, with0 frames/no terminal
recorder cleanup acknowledgement. Only its owned batch process was stopped; no user processes were
changed. Retain `ten1/process-result.json` as failed evidence, not ten-pull acceptance.

## Native-content capture startup findings — 2026-11-06

Single1 stopped before Play because the external wrapper's hash reader used FileShare.Read while the
running game held the native database writable. Shared read/write/delete identity reads fixed that
harness issue without changing the database or runtime. Single2 then initialized the native viewer/
catalog but the retained recorder rejected its target before loading any replay. Zero captured frames
are retained as failed evidence; recorder cleanup was confirmed and the wrapper returned to Edit.

Actual isolated-engine probe proves the allocation mismatch:
`C:/Users/Lenovo/AppData/Local/Temp/Uma-gacha-batch-harness-0k9j9_bk/capture-target-probe.json`.
Unity's RGBA8 descriptor requested with depth24 resolves by default to D32_SFloat_S8_UInt/depth32 on
this D3D11 device. Explicit D24_UNorm_S8_UInt is supported and creates the exact depth24 target.
The recorder contract remains depth24; its explicit assignment must follow all color/sRGB setters.
Single3 proved an earlier-initializer D24 assignment is overwritten back toD32; the probe's separate
post-initializer assignment yieldsD24. The template now mirrors that order, retains support/actual
format checks, and has an ordering regression. Single4 is the native playback retry; no success yet.

## Current engine regression — 2026-11-06

Full real Unity2022.3.62f3/D3D11 rerun: **1,065 passed,0 failed,1 skipped out of1,066**.
All updated camera/eye-wait/entry cases and GPU/PlayerLoop tests ran:45 multicamera,28 eye-wait,
32 spring-owner and15 Animator-ownership cases passed. The skipped native comment test
requires an initialized local asset index; it is not counted as passed. Both initial failures were
resolved: prepared-linked-spring membership was a real scheduling bug; Animator parameter loss was
fixture source-event editing before initialization, not a reason for production parameter compensation.

XML and source-coherence records:
`C:/Users/Lenovo/AppData/Local/Temp/UmaViewer-Verify-20261106T150102Z-c8cbd6ec/artifacts/engine6/`.
The runner intentionally returns3 for incomplete skipped coverage. A fresh native-content single capture
is now being attempted with the unchanged retained recorder; no new playback/parity certificate yet.

## Resumed continuation — 2026-11-06

Eye-only wait refresh and timeline-before-eye-advance ordering are now connected to production
sampler/session paths. A coherent693-source snapshot compiled all10 assemblies with no source drift
at `C:/Users/Lenovo/AppData/Local/Temp/Uma-continuation-build-51bxw0ar/baseline-corrected/`.
That is not an engine result. Peer review then exposed a wait-entry overshoot bug: applying the held
absolute eye time a second time inside one Advance loses the pre-wait model delta. It is now corrected:
wait-entry evaluation receives that segment's complete eye budget, while the overshoot branch does not
repeat eye timeline/reset/publication. Body/springs retain elapsed-prefix time. Eight new real entry
cases cover absolute/free-running/speed/exact-boundary/locator/reset and remaining cross-cut budgets.
Existing arbitrary cross-cut/jump substep semantics and full deterministic rewind are not reimplemented.
The corrected current snapshot also compiled all10 assemblies without source drift at
`C:/Users/Lenovo/AppData/Local/Temp/Uma-continuation-build-51bxw0ar/wait-entry-corrected/`.

Fresh Python runs:73/73 fidelity passes; separate capture/catalog54 discovered,53 passed and one
optional compile-only check skipped. The first isolated engine attempt stopped BEFORE Unity launch
when full physical-copy/hash preparation exceeded900 seconds. Its files/error are retained under
`C:/Users/Lenovo/AppData/Local/Temp/UmaViewer-Verify-20261106T150102Z-c8cbd6ec/`.
No current Unity pass count, new playback certificate or original-editor cleanup claim follows.

## New continuation — 2026-11-06 (integration not yet engine-certified)

SSR comment stencil/companion playback, native animated eye clips and session-wide audio ownership
are implemented and wired into playback/waits. Required banner/comment preparation now fails
explicitly instead of quietly omitting presentation. Current combined changes need new engine tests,
GPU checks and single/ten captures;546/546 and the recordings below are historical baselines.

Natural gacha spring isolation demonstrated a later automatic Animator pose overwrite, eliminated
in two manual-only runs. See TAIL_EAR_STABILITY_VERIFICATION.md. The default debug1083 auto-load
was disabled. Full focus-loss/regain and integrated cleanup are not yet verified.

A full offline665-source compilation snapshot succeeded (10 assemblies, zero errors) at
D:/il2cppdumper/_dump_oct/perframe/offline_full_nov06_111112_rv4xyt4u/. Later edits require rerun.
Offline suites were separate:73/73 fidelity passes;29 of30 capture tests pass, one optional compiler
check skipped. The subsequent complete10-assembly snapshot also compiled without errors at
D:/il2cppdumper/_dump_oct/perframe/offline_integration_nov06_n6qjb4f9/; still not an engine test run.
No latest Unity pass count or official parity claim is available yet.

## Outcome

The former reveal-only prototype now runs the complete local sequence: wooden introduction,
single/ten iron gates, per-result reveals, native rarity banners and completion. This is not a
claim of complete game visual/audio parity. Unimplemented native paths remain explicit below.
No purchases, account draws, commits or pushes. Existing dirty live/face/skirt/motion work is preserved.

## Sources and implementation

- Sequence/context: CreateCutInInfoListForChara0x3213DC0; R/SR entry6 at0x3202C20; promotion entry24
  at0x32049D0. Unique cut/result identities, separate presentation clock and native wait handling.
- Stage: shared corridor/course, ten authored gate locators, open01/open02 clips and rarity effects;
  0x31F9180/0x31F95F0/0x46FE680. Count-camera overrides apply to2–9; ten uses authored camera motion.
- NPC/no-tail resolver:0x4C019C0. Tazuna9001/900101 and alternate9002/900201 remain distinct.
- Props/attachments:0x48C26D0/0x4899440/0x488DD00/0x489AC00. Legacy effect positional offsets
  rotate with the locator independently of orientation inheritance0x485F730. Empty unassigned
  editor tracks are skipped; missing active assets still fail.
- Facial reset runs once before additive animation. Eye parameters0x4B16080/0x4B17C00/0x4B177C0
  bind the surviving merged renderer. Seaside supplies per-renderer property68 `_AppTime`.
- Native banner atlas, nested label clocks, font/outline metrics and effect actions are loaded from
  actual bundles. Serialized AnRoot/parameter classes must compile into native assembly `Plugins`;
  MovedFrom alone did not work. The three variants contain22/35/49 authored planes, not generated stars.
- Camera-scoped film modes1/2/9 plus4/5/6 and native RGB LUT/saturation have GPU tests. No shared live
  shader changes. DXBC references/hashes are in GachaPostProcessing.shader.
- Audio follows ACB scheduled waveform occurrences/delays/gains. Voice comes from trigger8000/card
  filtering in character_system_lottery and character_system_text; fades use decoded native curves.
- Candidate replay construction retains the old session until success. Camera/head/preview snapshots
  precede loader changes, idle callbacks are suppressed, and banner bundle leases are reference-counted.

## Test results

**546/546 Unity EditMode tests passed;0failed,0skipped;8.2065185s.**
Report: `D:/il2cppdumper/_dump_oct/perframe/gacha_nov05_jdu0wffr/tests-final.json`.
**73/73 Python capture/fidelity tests passed**,14.179s.

Earlier failures are retained:20 stage failures exposed Unity fake-null component checks;10 GPU
failures exposed an extra Y flip in the analytic fixture. Both were corrected and the full suite rerun.
Compiler-only checks and older367/371/490 runs do not substitute for these current results.

## Evidence root

`D:/il2cppdumper/_dump_oct/perframe/gacha_nov05_jdu0wffr/`

### Final single-pull repeat

`target-single-a-_sgsed6c/` and `target-single-b-wirxto7o/`:960x540,30fps,R8G8B8A8_UNorm,
**906 consecutive frames each**, terminal23.3666649s,696 unique images each. Camera,actor Position,
blink and RGBA repeat deltas are0. Both complete with no recorded runtime errors. See
`target-single-repeat-comparison.json`. This establishes local repeatability, not official parity.
The recorder reads the normal rendered target and defers cleanup outside rendering callbacks.

### Final mixed ten-pull

`target-ten-a-eep1bo4b/`: explicit cards102701,100701,108902 repeated three times, then102701.
**2743 consecutive frames**,2302 unique images, terminal59.6s. All result indices0–9 and banners
for all ten are observed; no runtime errors. `validation.json` checks cadence/dimensions/endpoint.
One complete final ten-pull was captured, not two: no ten-pull repeat-parity claim.

### Focused engine checks

- Cheval108902: exact first face/ear clips; WaraiA0.5,KanasiA1,ToothHide1,brow KomariA1 at0.
  Blink1.00000012 at10,1 at12,0 at15; ring active0,scale(.75,.8,.8) at72,ring visibility swaps208.
  `cheval-first-9zvexqnx/`; pupil1/highlight arrays on merged M_Face:`merged-eye-readback.json`.
- WaitTap freezes cut22.1999989 while banner/presentation advances. Explicit Pause freezes both;
  Continue resumes. Native banner preparation reports no unavailable cards.
- Tazuna frame0: normal wooden doors on/special off/course hidden. Door rotations change by3s.
  `intro-check-5f8ca81i/door-poses.json`; ten iron gates are a separate course stage.
- Alternate9002/no-tail uses start002 and special wooden doors. Explicit promotion enters24,
  changes visible rarity1→3 and opens in gate-exit:`alternate-promotion.json`.
- SSR-first intro-off mixed ten loads. Candidate retains old session during preflight; shared banner
  resources survive replacement:`intro-off-replacement.json`.
- Another beach outfit100102 reaches11.3666668/11.5333338 wait without errors after its empty
  unassigned prop slot was identified. Not a separate prop-heavy visual parity certificate.
- UI callbacks:274 cards/135 characters/269 local; Cheval offers108901/108902. Explicit fill does
  not play; clearing a slot disables Play. Browsing108901 while108902 plays leaves the request intact.
  `selector-regression.json`. Pixel/layout verification is separate from callback checks.
- Normal preview1001 loads with external clockfalse,Animator speed1. Live1083 loads18 actors,
  external clocks0; natural time65.16444→102.86795,zero errors:`live-regression-after-gacha.json`.

## Invalid recordings retained

- `single-playback-a-0eag4a4q`/`single-playback-b-q88nde6t`: INVALID recursive Camera.Render from
  beginCameraRendering; caused SRP and collection-modified errors. INVALID_CAPTURE.json supersedes
  their apparent success and their old zero-difference report.
- `eof-single-*`: valid earlier838-frame runs, before newer eye/audio/post changes.
- `final-single-b-_08lku1r`: failed at722frames, nonconsecutive Unity frame.
- `final-single-c-xchvz9zk`: incomplete855-frame EOF capture stalled while playback continued.
  Timing restored; not counted as a complete repeat. Normal-target recording replaced this method.
- Official Nov4 one-star screenshot exists but is partly obscured and non-atomic. No same-time full
  official sequence was obtained. Saved PNGs were not all independently visually inspected through
  the available tool surface; readback/cadence checks do not certify their appearance.

## Remaining fidelity work

- SSR comment overlay; NEW/piece/normal result-summary widgets; broader Flash/TAT features.
- Animated Teary/Twinkle highlight clips/transitions. Base/driven eye parameter handling is active,
  not the full native animation controller.
- Sun shafts, move/radial blur, combined height+distance/radial fog, cut-in DOF quality/old/focal-domain
  and combined bloom scheduling; material/LUT adapters including EyeToonStep.
- Film3/7/8/movie, masked/exclusion redraw and additional correction variants.
- ACF category/bus DSP/ducking/voice arbitration, release envelopes, AISAC-modulated cues and
  cross-cut persistent audio ownership; exact audible reference comparison.
- Complete deterministic rewind of stateful spring/particle/attachment history for every content case,
  visual layout/cross-layer composition, same-cast official visual parity.
- Support-card album/night replay remains outside this character-draw delivery.

Final cleanup must be checked after the last verification: no active task replay, Edit mode,
Time.captureDeltaTime0,Time.timeScale1, restored renderer features/cameras and temporary diagnostics.
