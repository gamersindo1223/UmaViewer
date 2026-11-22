# Live1004 camera, strip-light and character-colour repair — 2026-11-08

## Acceptance boundary

The reported defects were reproduced in the existing Unity preview before source edits. Native-backed
repairs and deterministic/GPU regressions are implemented. **After-repair full-scene playback is not yet
accepted:** guarded startup repeatedly crossed the required 2 GiB physical-memory headroom floor.
No failed or cancelled recording is counted as a pass. Bloom/exposure was not reduced to hide brightness.

Final Unity suite: **1,430 passed, 0 failed, 1 skipped, 1,431 total**. The skip is the existing
`GachaCommentOverlayTests.InstalledCommentDeserializesAndUsesItsOwnLabelAndLocatorTimes` asset-index
precondition. It is unrelated to the live repairs. Final job: `4855e460e6334e08aeb4e6f251e26a29`.
Transport disconnected during domain reload; the same job's terminal result was recovered.

Evidence root:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live1004-repair-brabtfe_/`.

## Preserved reproduction

- Logical live **1004**, stage **10112**, worksheet **son1004_Camera**, 18 actors, duration 126 s.
- `current-live-before-v2.json` retains the exact selected cast, clocks, camera state, material values and
  post settings. `current-worksheet.json` retains the loaded worksheet.
- User reference and viewer screenshots establish the symptoms, not an aligned whole-image parity score.
  Cast, resolution and capture provenance differ.
- Original game preview was not stopped or replaced. Unity's existing live was intentionally stopped only
  after the preservation/isolation phase, to make source changes safely.

## Camera: full-frame source incorrectly drawn as a half-plane

The authored `All` mask starts at frame309 with a two-second fade and culling flags127. The old path used
Up's mask geometry and forced character-only isolation. At the reported9.633s shot this produced an
unintended upper/lower composition.

Matching October binary proof:

| Owner | RVA | Contract |
|---|---|---|
| MultiCameraComposite.AfterRenderingCallback |0x4D95BA0|`!IsScreenDivide` sends `NO_MASK_THICKNESS=-1`; divided masks use `max(.001, authoredThickness)` |
| LiveTimelineControl.AlterUpdate_MultiCameraPosition |0x4DD83D0|All clears screen-divide; Single preserves capture-fade history; use virtual key culling mask |
| LiveTimelineKeyCameraPositionData.GetCullingMask |0x4E050C0|Calls native layer-mask mapper0x4E01E40 |
| Background-colour gate |0x4DD888D vicinity|Only apply key background when attribute0x40000 is set |

Changes retain genuine Up/Down/Left/Right/Fan masks, per-source fades and independent source IDs. The
compositor runs only for its recorded output owner. Source cameras retain authored layers/culling;
legacy main-camera showcase isolation remains a separate path. Teardown clears mask history.

`camera-mask-isolation.json`, `camera-mask-before.png`, and `camera-native-no-mask.png` show the controlled
pre-repair diagnosis. New GPU tests actually render both passes at fade0/.5/1 and assert **all pixels in
both halves**; a positive-thickness test preserves a genuine split. Seven GPU cases pass.

Limits: `updateMainCamera`'s full capture path, character-palette camera backgrounds, remaining main-camera
showcase heuristics, per-inset post contexts and general rotated/fan parity are not certified here.

## Strip chase: named UV groups clobbered one another

Live1004 has five separately authored UV material groups. Previously every group rediscovered the whole
stage and wrote all UV-light materials. The last stationary steel group left the rain groups at power.15,
offset0 and speed0; the authored rain groups required power1, offsetX3.5 and speedX-.2 at the sampled beat.
These are observations from this song, **not new hardcoded production values**.

Native `StageController.Initialize0x4DAA700` groups runtime material slots by exact source-material name
FNV-1. `UVScrollLightController(Material[])0x699E40` borrows its materials. Renderer construction uses
`RenderUtils.GetMaterialArray0x50D6FF0`; `Update0x4E0D7E0` writes the explicit colour/power/UV uniforms and
key-relative progress to `_AppTime`. Release0x4E0D6F0 destroys only owned instances.

`LiveUvScrollLightBinding` captures exact slots before name-based visibility handling, instances once,
shares the BgColor2 first-slot lease where appropriate and restores only its own slots on disposal.
Blink registration also borrows an existing UV-owned first material rather than cloning away from it.
No global fallback writes every UV renderer when a named group is missing.

Tests cover five groups with distinct states, non-first material slots, exact-vs-similar names, source
immutability, paused/repeated/backward clocks, borrowed-vs-owned cleanup, replacement ownership and
Blink/BgColor2 sharing. `gpu-and-uv-final` contains26/26 combined GPU/UV/character-colour passes.

Limits: continuous after-source pixels at5–7s remain unrecorded due memory cancellation. General native
shader/texture-mode parity and all stages' existing heuristic visibility paths are not certified.

## Brightness: omitted native character colour power and target routing

Controlled pre-repair isolation at14.499s:

- Removing bloom/diffusion changed about2.07million pixels, MAE38.5. This identifies a major image layer;
  it does **not** justify disabling or retuning it.
- Removing body override changed about314thousand pixels, MAE2.6; rim contribution was smaller.
- Applying verified native colour power/groups changed343,238pixels, MAE3.4619544; saturated pixels
  dropped25,036→7,860. Identical diagnostic repeat changed0pixels.

`character-colour-proof.json` and `character-colour-proof-pixels.json` retain the exact diagnostic proof.

Native `UpdateCharaColor1 0x4DB4A50` resolves per-slot current/next palette endpoints, uses a clamped colour
lerp, then multiplies **RGBA** by `colorPower`. Group routing0x4DA98C0 is:
Center1, Left2, Right4, Back0xFFFF8, Other0xFFFFE; CharaColor uses its own current/next flags, with zero
meaning All. Only current-mask slots are written. Nonempty character/dress filters use inclusive **OR**.

The viewer now carries both endpoints and serialized filter arrays; fixes the wrong UI palette enum to
the seven-value native live ColorType; reads palette strings from master `chara_data`; writes colour×power,
vertex toon power, silhouette, saturation, and outline colour/width. Native outline width is
`outlineWidthPower*.325` (0x4DB4DA6); outline alpha encodes Blend/Multiply per0x519B7F0. No shared material
assets are modified. Other property-block writers are merged, not erased.

Dress IDs are resolved from dress rows, not `characterId*100` or body-type arithmetic. If several native
dresses share one viewer costume, a dress-only filter is explicitly unresolved instead of choosing one.

Remaining: blink-sync `LightProbeColor` publication/prop propagation, original native dress identity in
ambiguous viewer selections, full character model/colour pipeline and measured final bloom/diffusion
parity. The `scale` field is preserved as data, not applied as a guessed character resize.

## Catalog-wide test infrastructure

`tools/fidelity/live_catalog_regression.py` reuses `live_inventory.py`, reads local bundles offline, builds
an explicit row per song/raw worksheet and provides an opt-in guarded sequential runner.

Fresh census/projection:

- 52 official lives, 63 expanded song settings, 66 settings TextAssets.
- 197/197 timeline bundles parsed, 0 parse/object errors.
- 73 raw worksheets, 11 nonzero-variation worksheets, 457,607 unique keys.
- 74 song/worksheet cases: the 1180/3180 shared worksheet is intentionally a case under each song.
- All 11 multicamera mask values 0..10 remain represented; 125 camera groups and 114 UV groups across cases.

Initial plan status was74unrun, not74passes. The final reconciled roster-aware plan rehashes all197native
bundle sources and retains all73worksheets/74cases: **46unrun,28blocked** (25lack an authored
recommendation;3variants are not selected by available authored roster rules:1155/son3155,
1157/base and1157/Type_07). It preserves recommendations and uses only authored
`SheetVariationByPositionChara` selectors. Missing assets, unsupported active channels, lost frames,
incomplete terminal state or failed cleanup cannot pass validation. This is scoped behavioral checking,
not every-channel or pixel parity. `catalog-plan-final` is a retained partial42-bundle attempt;
`catalog-plan-reconciled/plan.json` is the complete rehashed projection.

The observer records per-rendered-frame clocks, source identities/culling/fades, RT validity, poses,
UV publication and console output. Important transition snapshots use `LiveCaptureUtility` outside render
callbacks. Current audio mode is explicitly paused during fixed-step traversal; audible synchronization
is not certified. Other active channels are reported as not behaviorally asserted.

The default command is offline planning. Actual `run` requires a reviewed external JP local-only guard;
its exact arm/enter/leave contract retains clean scenes, original Config object/path/bytes, native database
fingerprints and the2GiBphysical+commit floor. Interrupted runs retain checkpoint/attempt evidence.

## Verification and retained failures

| Run | Result |
|---|---|
| Initial reproduction regressions |7failed before repair; All fixture initially failed on activation rather than target assertion, corrected afterward |
| Camera/UV focused |69passed |
| Colour/camera/UV focused |68passed |
| GPU/UV/colour final |26passed |
| Full first repaired suite |1422passed/0failed/1skip of1423 |
| Full final suite |1430passed/0failed/1skip of1431 |
| Python tests directory |122tests,0fail,1optional compiler skip at that revision |
| Fidelity utility tests |73passed |
| Final catalog-specific tests |20passed, including fake-engine memory cancellation/cleanup and cached-source rejection |

First new binding import failed compilation because Unity had not imported the new file; explicit import
resolved it. A MaterialPropertyBlock field initializer raised Unity's constructor-thread restriction;
it was replaced with lazy main-thread allocation. Full-suite RPC disconnects were recovered by job ID.
Initial catalog plan rejected changed Config modification time after tests despite identical SHA/bytes;
a fresh catalog was generated, not a weakened source check.

Playback attempt1 aborted during load at904,564,736physical bytes:0frames. Warm attempt2 stopped during
startup at2,029,453,312physical bytes:0frames. Both guards confirmed exact restore/nativeUnchanged.
Catalog smoke1 reached the MCP50,000-character limit before observer execution; request delivery now
uses a file path. Smoke2 reached the memory floor during startup:1memory-blocked,73unrun. None of these
is a completed after-playback result. Final all-case dispatch (`catalog-all-final`) records1blocked,
1memory-blocked and72unrun; it stops during1004startup before the observer. Original/native guard
cleanup confirms, with847source/settings/scene/Config hashes unchanged. No process was killed or floor reduced.

Final suite restored process-only inputs and preserved842source/settings/Config hashes exactly.
No staging, commit, push, original scene save/recovery/discard, download or account action occurred.
The pending gacha solid-background implementation and final BGM terminal/Back/replacement integration
remain separate work, not silently included in this live acceptance.
