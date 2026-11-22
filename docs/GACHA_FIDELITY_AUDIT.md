# Gacha fidelity audit — 2026-11-04

## Solid gacha background and native BGM follow-up — 2026-11-08

Latest research proves Unity horizon is a real clear-policy leak: viewer copies Skybox; native gacha
clears a solid background camera atdepth5 then renders main camera depth-only at6. Default underlay
RGB#314D79/alpha0 comes from installed engine Camera reset, not guessed artwork; current Cheval108901,
108902and commonSSR colour/2D tracks are empty. Generic initial main-camera black is not that underlay.
Production fix is still pending while the user runs an unguarded live; see
[GACHA_BACKGROUND_CLEAR_VERIFICATION.md](GACHA_BACKGROUND_CLEAR_VERIFICATION.md).

Independent locator fix renders lateimaginary/cliff/clouds at19.20/19.92; exact14.43seaside materialclock
control changes1,056,894pixels with7one-byte repeat residuals. Authored2.934entrance star now reproduced;
settled3stars160x168, no visual resizing hack. BGM failed first native load on256unused HCA tail; narrow
metadata-proved loop allowance fixes it without weakening generic Mix. Actual cue10/11 PCM loop/delay,
engine output, pause/resume, backwardseek/Reset and500mslinear fade pass (maxresidual2.98e-8).
Full1399tests=1398pass/0fail/1index skip;49focused pass. Final full-scene recorder failed diagnostic
reentrant Play dispatch, so terminal/Back/replacement integration still pending. Native audio component
signals are not OS-level listening or native DSP parity. Both new guards restore nativeDB/config/editor
and836source hashes; old metadata failure is retained. Nose shading, split/2D backgrounds, remaining
post/scale/audio channels and full official-image equality stay open.

## Normal Cheval follow-up — 2026-11-08

Current full Unity1373pass/0fail/1index skip of1374. New source/runtime evidence fixes discovery hiding
swimsuit under`grand`, adds searchable bracketed character IDs, corrects commonSSR camera1000anchor
(background effects now in front at11.17), and removes five stale mouth shapes absent from current
DrivenKeyAnimation. Face/eye basis/cylinder/direction are native-backed; deferredHead binding race is
covered and fixed. Six exact/repeated seeks retain head00/head80 and zero center residual.

Do not upgrade this to whole-face parity: restored native basis reveals pronounced nose-mask shading,
whose shader branch/CPU convention is verified but official intensity/shape is not. No arbitrary nose
hiding/basis zeroing applied. Oversized-star screenshot not fully reproduced; portrait-expanded/split,
remaining post/audio/scale tracks retain limits. Both new read-only guarded runs preserve native DB and
all828source/Config/settings hashes; historical metadata failure remains recorded. See the newest
GACHA_CONTINUATION_VERIFICATION.md section and `.../umaviewer-normal-final-oi3704_d/` for evidence.

## Repair verification and outstanding fidelity — 2026-11-08

Full current Unity suite1,333cases:1,332pass/0fail/1native-index skip; skipped comment assertion
passes separately once initialized. Final fresh gates render correctly at6.271763/7.160232s; short-fixed
blush clock measures1.1s at17.900662s without changing authored red layers/counts. Both Cheval cards
and FineMotion resolve through the selector; sidebar overlap fixed, portrait HUD usable, full-window
banner origin(.5,.21875) retained. Expanded portrait controls still cover the lowest banner area.
Native mirror prefab+receiver/caster/blur produces reflected pixels with exact repeat,512x289→162x289
resize and verified owned cleanup. Sparse-key/ratio reset tests pass; MSAA/normal-shadow/XR/easing and
stateful seek gaps remain explicit. No official image equality follows from these local checks.
Mixed ten retry traverses all0..9results and returns UI, but its diagnostic missed the terminal callback;
retain timeout/missing-recorder qualification. Final original Config/source/editor state restores, while
native meta fingerprint differs: master unchanged, meta/meta-journal audit failed, no native overwrite.
Full details and receipts are in GACHA_CONTINUATION_VERIFICATION.md and
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-final-6nc417lc/`.

## Reopened visual acceptance and repair evidence — 2026-11-07

The958-frame eye/capture result below visibly contains broken stadium frames188/214 around6.26–7.15s;
not merely unpaired official pixels. Valid-only background clip selection (October0x500A280) now gives
coherent stadium/gates on first playback at6.27561/7.164817s, with10gates and no invalid clip sampled.
The clean selector/HUD hides unrelated UI; actual normal108901/body00/head80 and FineMotion102201/
body1022_00 reveal playback succeeds. Back/external Stop and final-wait audio-drain return restore UI.
Four-size banner capture verifies native portrait-expanded origin(.5,.21875), title/name/3stars; native
split composition is not certified. Portrait HUD readability/sidebar overlap need the follow-up rerun.

Controlled draw isolation attributes17.90s saturated red to authored face_alp + faceline_add mesh
particles. Native counts, gradients, shader blending and Gamma match; do not arbitrarily de-red. A
measured short-fixed clock omission (1.114126s versus1.1s) is being corrected but explains less than
one alpha byte in the line layers here, not the whole perceived redness. Official matched intensity
remains open. Sparse mirror endpoints/ratio and actual native-prefab reflected rendering need validation.
Smoke evidence/confirmed original-editor and native-data restoration:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-smoke-48r93mbp/`.

## Actual Cheval eye-playback audit — 2026-11-07

Fresh current replay completes958consecutive frames/6cuts. Independent retained-data audit finds
837active eye-slot samples with explicit step/feather uploads and0scalar mismatches:447step.4,
390authored step0throughout Cheval's reveal, feather.1in all837. Native shader identity is
Gallop/3D/Chara/ToonEye/T; shared material defaults remain.4/.1. Highlight arrays2/3/2remain finite
and coexist with scalar uploads;221within-cut changes do not prove native highlight parity.
Inactive2,037samples are excluded. Gate-exit's active group index was not retained, but all11
candidate groups agree on these scalar defaults. No cut-local time was inferred from presentation time.
Only the unsupported EyeToonStep warning disappeared (17→16); no new warning was added.

This verifies current uniform delivery in real viewer playback, not official image equality.
Current official Note replay entry has unverified account-update/download paths; no official replay
or draw was launched. Readback audit and capture records:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-cheval-evidence-audit-m9uy8ni6/output/audit.json`,
`.../umaviewer-cheval-playback-_fb03ppl/capture-warm/`.

## Native GPU execution update — 2026-11-07

The6native eye GPU cases now executed through responsive Unity MCP, initially0pass/6fail.
Their unchanged magenta clear pixels were a fixture winding/back-face-culling error, not a
measured native shading mismatch. Reversing only the test mesh produces exact expected
(.68,.34,.17,.65), confirmed at two depths. Corrected native GPU suite now passes6/6,0fail/0skip,
including presentation-to-pixel uploads and render-state restoration. Production shader/adapter
values and tolerances are unchanged. Earlier memory-only status below is historical; native
Cheval playback and official parity remain separate. Evidence:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-mcp-recheck-wi_kbp5n/`.

## Eye material shading adapter — 2026-11-07

Native October setters0x506A100/0x506A050 and UpdateFaceLight0x51A9F00 identify missing
EyeToonStep/Feather uploads to the exact eye material: `_ToonStep`/`_ToonFeather`, not uniforms
named after the serialized fields. Defaults are.4/.1; final clamps0..1/.0001..1 occur after
endpoint-default interpolation. Both publish even when the destination validity flag is false.
Current adapter applies this only to loaded EyeShader/`Gallop/3D/Chara/ToonEye/T` material slots,
including merged-face renderers; it does not modify body/hair/shared source materials.

All12new regressions fail on the old missing adapter, then all55eye+presentation tests pass after
the minimal fix. Native shader GPU fixture compiles but has not executed:180s memory preflight
remained below2GiB commit headroom, so the6case job was not dispatched. Actual Cheval
readback/pixel verification remains pending. Native-source evidence shows12valid step keys equal0
in crd108902_001. No character/card constant is embedded in the implementation. EyeSilhouette and
EyeSaturation remain stateful valid-only uploads and keep explicit unsupported warnings.

Evidence: `C:/Users/Lenovo/AppData/Local/Temp/uma_eye_native_6fcu1ntj/evidence/` and
`.../umaviewer-live-verify-e10jepp3/eye-tests-before-result.json|eye-tests-after-result.json`.
Full1,132-case regression below/elsewhere predates this adapter and requires a fresh full run.

## Current integration — 2026-11-06

Comment/eye-animation/cross-cut-audio code is now integrated but awaits fresh combined engine
verification. The Nov5 results below do not certify newer changes. A natural-playback Animator
pose-writer defect was isolated; details: TAIL_EAR_STABILITY_VERIFICATION.md. Broader live coverage
is separately tracked in LIVE_CATALOG_COVERAGE.md, not inferred from gacha or1083.

## Continuation status — 2026-11-05

Full single/ten local playback, native name/title/star banners, distinct wooden/iron gates, NPC loading,
props, decoded voice/fades and camera-local film/color-correction are integrated. Full suite546/546 and
Python73/73 pass. Two final single runs906frames repeat exactly; mixed ten2743frames reaches completion
with all result/banner indices. This is functional/local repeat verification, not official visual parity.
Remaining native spatial/DOF/audio/Flash/UI paths and failed capture attempts are explicitly documented in
`GACHA_CONTINUATION_VERIFICATION.md`; evidence root:`D:/il2cppdumper/_dump_oct/perframe/gacha_nov05_jdu0wffr/`.

## Baseline and scope

The reported Gacha animations differed strongly from the game. Reproduction in the current editor
confirmed `Shows(WIP) → Gacha` opened a completely empty ScrollRect (0 rows). There was no dedicated
gacha loader/player behind it. Generic character/skill animation browsing is a different code path.
The user's “10%” describes the experience; it is not a measured implementation-coverage percentage.

Evidence: `D:/il2cppdumper/_dump_oct/perframe/gacha_nov04_s5qgwl4i/gacha-tab-before.png`.

The installed asset index contains4,789 gacha-related entries,4,784 locally available. The five missing
entries are note thumbnails, not the common character timelines. Master catalog contains274 cards;
269 pass the new primary-model/timeline dependency preflight. Availability is not a claim that every
active effect/channel is implemented or the replay is visually verified.

## Ranked gap map

| Priority | Area | Baseline evidence | Current work / remaining scope |
|---|---|---|---|
| P0 | Gacha UI/catalog | Empty `Gacha List`; no populator in UmaViewerUI | Live-style character/outfit cards, exact icons, separate HUD/visibility lease; Back/Stop/audio-tail return verified, responsive/error/focus follow-ups pending |
| P0 | Native cut-in data | No `Gallop.CutIn.Cutt` runtime schema | Actual bundle type-tree data carriers added; common and unique SSR reference resolution verified in-engine |
| P0 | Sequence clock | Generic preview operated on current `clip_2`; equal normalized seeks across unequal clips | New shared cut/seconds clock with native30fps rounding, authored motion/camera cuts and wait events; full stateful seek fidelity still under verification |
| P0 | Correct models | Generic clip played on whichever character/costume happened to be loaded | `card_data` + default `card_rarity_data.race_dress_id`; authored secondary SSR costume groups, no ID arithmetic |
| P0 | Camera base | Generic camera/FOV used a separate FixedUpdate; no target-character timeline | Native FOV/latch decoded; character-relative base and correct hierarchy are active implementation/verification work |
| P1 | Effect lifecycle | No gacha orchestration | Typed prefab/background tracks, local time, attached transforms, stop/hide and session cleanup; unsupported conditions and Flash explicit |
| P1 | Audio | Generic default played every AWB waveform together | Native cue schedules/gains, card-filtered system voice and fades; ACF/DSP/AISAC/release/arbitration remain incomplete |
| P1 | Post effects / face light | No gacha setup; camera post-processing off | Native film1/2/9 plus4/5/6 and RGB LUT/saturation have GPU coverage; spatial variants and full cut-in DOF composition remain incomplete |
| P1 | Pause/restart/cleanup | Body controls did not own cloth/effects/audio/camera state | Session ownership and external-clock hooks; cancellation/restoration/regression tests added; engine verification ongoing |
| P1 | Common R/SR personality | No chara_type lookup | Native `SkillSettings.CharaTypeRule/CutId` + `chara_type`; motion substitution still needs runtime verification |
| P0 | Opening/gate/promotions | Absent in initial prototype | Integrated native wooden/iron stages and sequence; single/ten endpoints, alternate opener and promotion readbacks verified |
| P2 | Support-card / night variants | Absent | Audited only; newer game introduces additional sky/night paths absent in old binary |
| P2 | Normal multi-draw result UI | Absent | Separate orchestration/results/Flash/album implementation; not covered by single Note replay |

## Source-backed findings

### Models and cut lists
- Old `CreateGachaResultInfoList` RVA0x31FFB70 selects card metadata and default rarity.
- `GachaCharaHolder.CreateAdd`0x31FE1C0 receives explicit chara and default-rarity race-dress IDs.
- `CreateCutInInfoListForChara`0x3213DC0 sequences opening, common gate, optional promotion, reveal,
  and SSR card-specific skill cuts. `Execution.Note=2` includes opening/gates but omits normal results.
- `GetSSRareSkillCutInName`0x52BF150 uses card ID/subid1. The actual index resolves
  `cutt/cutin/skill/crd100101_001/crd100101_001`; do not derive chara/dress from that name.
- Common R/SR comes from `cutt/cutin/skill/gac_chr_get_r_sr_001/gac_chr_get_r_sr_001`; common SSR
  lead-in from `gac_chr_get_ssr1_001`. Runtime references point to complete body/position/facial/ear data.
- Current100101 unique reveal has seven camera cuts, two model/costume groups and9.167s authored
  duration; generic filename-cut chaining cannot represent it.

### Timeline and camera
- Native controller constructor0x483FE30 defaults to30fps; UpdateTime0x483FA30 uses ties-to-even
  frame rounding. IsEnd0x4835200 separately quantizes duration to a30fps boundary.
- KeyDataValidValuePair stores validity independently from values. Per-parameter interpolation comes
  from the destination key,0x4827C80. Serialized lists retain these fields.
- CutInTimelineMotionCamera0x485D8D0: scale X is FOV degrees; scale Y>0.0001 holds the prior pose;
  positive Z optionally supplies near plane. FOV/pose must update together, not separate FixedUpdate.
- Generated camera0x482A8E0 explicitly creates a child rotated180° around Y. Removing that rotation
  merely because an actor is behind the port camera is not a faithful fix: target/base setup matters.
- Camera-target keys index worksheet character groups, not master character IDs. Scale is updated by
 0x48170B0/0x482DCD0; callback0x41F4860→0x46F0C00 selects character-base indices.
- Native Gacha personality: SkillCutSettings.SceneId0x484FF30 maps rule1→scene3;
  GetVariationId0x4710C80 queries `chara_type(chara_id,scene,CutId,target_type)`, missing row fallback1.

### Effects, UI and audio
- `CutInOwnerGacha.OnCheckPrefabTimeline`0x46FE450 uses first-nonzero condition precedence, not AND:
  corridor-door → gate → door → character → album page. Full draw state is required for those tracks.
- `GachaMainView.AlbumAnimationData` contains authored curves. No replacement curves should be invented.
- `PartsGachaMovieListItem.OnClick`0x34E96E0 provides a currency-free Note replay route. It is not
  equivalent to normal multi-draw results or a complete paid-draw reference.
- `gacha_000` ACB contains exact named cues; run-rainbow/run-normal are distinct waves. Compound
  multi-wave cues require ACB sequence semantics; playing every AWB wave is wrong.
- `CutInHelperGacha.OnPlayVoiceGacha`0x4704690 forwarding mode8000 is not sufficient evidence for the
  actual voice sheet/variant. Until decoded, voice absence is an explicit limitation.

## Broader missing systems (separate from this delivery)

Verified current-source gaps, not historical claims recycled as new bugs:
- `LiveTimelineCharaLocator.cs`: several interface members still throw; height is `160*localScale.y`,
  ratio is1, feet derive from chestXZ/worldY0, and initial/constant-height anchors are conflated.
- `LiveTimelineControl.cs:792–803`: camera-target height baseline updater remains absent; authored
  standing-position composition/world-space/parent semantics are not fully represented.
- Native/live post stack still has unimplemented combined/quality/overlay branches and partial shader
  coverage. The already-verified fog exponent, film layers, face lighting, skirt layer and56s motion
  prefix repair are not missing again.
- Full native clothing simulation and remaining measured dress32 intersections are unresolved.
- Official capture is still non-atomic and there is no complete all-scenes/all-frames parity dataset.

## Verification discipline

Current implementation must be assessed from actual playback, not merely generated data type count.
Use matched character/card/costume, native/frame readbacks, isolated post/effect diagnostics and repeated
runs. Existing generic `Screenshot.RecordSequence` disables post-processing and scrubs one clip; it is
not valid gacha parity evidence. Preserve all failed trials and distinguish complete playback, frozen
seek checks, native-source evidence and unsupported paths.

This audit was bounded. Two broad investigation agents hit provider rate limits; it is not an exhaustive
all-code scan. Source and runtime checks above were independently retained/verified. No currency was
spent and no official account results were fabricated. No commit or push.
