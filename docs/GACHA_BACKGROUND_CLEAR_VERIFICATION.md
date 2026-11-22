# Gacha solid-background research — 2026-11-08

## Installed gacha colour-key census — 2026-11-08

A subsequent read-only scan parsed all307locally indexed card/gacha timeline bundles matching
`cutt/cutin/skill/crd[0-9]*/*` and `cutt/cutin/skill/gac_*/*`:274card and33common-gacha bundles,
307worksheets,0missing/failed parses. Two worksheets have explicit background-colour keys:

| Card | Character / title from local master | Local frame | Authored RGBA | Meaning |
|---|---|---:|---|---|
|107602|Sakura Laurel / `[Nouvelle pousse]`|299 (9.966667s into this cut)|`(0,0,0,0)`|Changes the underlay RGB to black; no interpolation|
|103503|Winning Ticket / `[Glorious Coat]`|0|`(.192156866,.301960796,.474509805,0)`|Explicitly writes the same default #314D79; no interpolation|

Thus **#314D79 is a default, not a universal forced colour**. Sakura Laurel107602is a concrete
counterexample. The timestamp is local to its card-specific cut, not the whole gacha sequence.
Both keys have IsOrthoSize=false. The remaining305worksheets have no camera-background-colour keys.
`crd108101_001` separately has a nonempty BackGround2DList; this census did not interpret its pixels.
Authored scenery/effects/grades can alter the visible background independently of clear-colour keys.
These are installed-data results, not claims about future game versions or unrelated scene owners.

Evidence: `C:/Users/Lenovo/AppData/Local/Temp/uma-gacha-colour-census-9v7vk9sb/evidence/report.json`.
Source hashes:107602=`397dfd5f55ce611e26eea95272832e18fe84a70dde5dfa2f654382d76395120e`;
103503=`43d1c5dd0e91d90d502f5cc66fa56f25ca8a038df65e2a89c3416337f8e35e69`.
No runtime/source change or official playback was performed for this census.

## Conclusion

The unwanted Unity sky/ground horizon is a real camera-clear mismatch, separate from missing background
geometry. Native gacha renders a **solid-colour background camera first**, then the character/motion
camera without clearing that colour. The current viewer instead copies `CameraClearFlags.Skybox` from
its general-purpose `AnimationCamera`.

For the inspected normal Cheval108901, swimsuit108902 and commonSSR worksheets, there are **no authored
camera-background colour keys** and no `BackGround2DList` entries. Their lower camera therefore retains
the native Camera default RGBA `(0.192156866, 0.301960796, 0.474509805, 0)`: RGB **#314D79** before the
cut's effects, colour grading and final composition. This is not a guessed colour or a claim that every
visible background pixel should be that RGB. Actual seaside, imaginary, cloud, rainbow and particle
layers must remain drawn over it.

**Implementation status:** research complete; production camera setup is not changed by this research.
The editor was subsequently observed running an unguarded user live in `Assets/Scenes/LiveScene.unity`.
It was left untouched: no forced Stop, scene recovery/save/discard, imports, tests or hot source reload.

## Native ownership and ordering

All game-logic RVAs below refer to `D:/il2cppdumper/_dump_oct/GameAssembly_dump.dll`, with symbols from
its matching `artifacts/dump.cs`, not older WindowsApp bodies.

| Owner | Evidence | Meaning |
|---|---|---|
| `GachaCutInHelper.OnPlayCutIn` |0x4B89CA0 calls `RaceSkillCutInHelper.OnPlayCutIn`0x4B993A0|Gacha uses the shared cut-in camera setup, then its own multi/layout setup|
| `RaceSkillCutInHelper.InitializeAfterCreatedTimelineControler` |0x4B97960;0x4B97AD6 depth6,0x4B97AE6 clearFlags3|The main motion/character camera preserves previously rendered colour|
| `CutInHelper.IsUseBgCamera` |0x5EE2C0 returns true; no Gacha/Race override|The background camera is created for this path|
| `CutInHelper.CreateBackgroundOrthoCamera` |0x4B767E0;0x4B769E1 clearFlags2|Creates a new Camera, sets solid clear and orthographic projection; does not assign another background colour|
| `RaceSkillCutInHelper.CreateBackgroundOrthoCamera` |0x4B96150;0x4B961A2 depth5|The solid underlay precedes the main camera at depth6|
| `CutInTimelineController.BackGroundCamera` |field0x8E0|Separate from `MotionCamera`0xF8 and its rendered child|
| `AlterUpdate_CameraBackGround` |0x4F87E30;0x4F88243 colour upload|Current `CameraBackGroundKeys` updates the lower camera, not a global skybox|
| `SetBeforeRenderingPass.Setup` |0x5122F00;0x5122FCE–0x5122FD9|Native custom renderer clears colour for solid-clear cameras; preserves it on depth-only cameras|
| `SetBeforeRenderingPass.Configure/Execute` |0x5122460/0x51225A0;0x5122568/0x5122585 and0x51227FF/0x5122825|Reads that camera's backgroundColor and passes it to the actual render-target clear|

`CutInTimelineController.CreateCameraObject`0x4F9BB00 initializes its main camera to solid **black**
(0x4F9BEB5/0x4F9BED3, constant0x6161E00). That is **not the final gacha underlay colour**: the later
Race/Gacha setup makes the main camera depth-only and introduces the separate background camera.
Blindly copying the generic black initialization would miss that later owner.

The installed `UIManager/BGCamera` is also black, and the UI camera uses depth-only clearing, but neither
is the newly created cut-in background camera. A75-camera offline census confirms those distinctions.
`BufferClearCamera.OnInitialize`0x4942030 uses white for another system-level camera; this is likewise
not the gacha underlay. No white/black colour was chosen just because a named camera contains one.

## Where the default colour comes from

Read-only disassembly of the **installed** `UnityPlayer.dll` established the native camera default:

- `get_backgroundColor_Injected` binding0x69230 reads Camera+0x41C; setter0x69390 calls0x3DA130.
- Camera constructor0x3CBB70 installs the vtable at0x1980EB8 and uses embedded camera settings+0x40.
- Reset vtable slots0x28/0x30 point to0x3CBDF0 (`add rcx,0x40; jmp0x3CB9C0`).
- Settings reset writes colour at+0x3DC/+0x3E0/+0x3E4 with bit patterns
  `3E44C4C5 / 3E9A9A9B / 3EF2F2F3 / 00000000`, at0x3CBA99/0x3CBAA3/0x3CBAAD.
- These decode to the RGB values above and alpha0. Multiple untouched native serialized cameras contain
  the same values, corroborating the engine-default interpretation; unrelated camera colours are not
  used as the authority for gacha.

Installed UnityPlayer SHA256:
`4a17770dea05bc9dfcfe4f94f2e11c3855617dafff441741be022d707a75cd96`.
The default is engine state, not a character palette. The implementation should obtain the initial
colour from a newly created compatible Camera before copying viewer settings, rather than embedding
this RGB literal or copying the viewer template's customized chroma-key green.

## Authored colour-track semantics

Native `TimelineKeyCameraBackGroundData` contains `BackGroundColor`, `IsOrthoSize`, and `OrthoSize`.
`AlterUpdate_CameraBackGround`:

1. Returns without an upload when the track is skipped/empty, the background camera is absent, or no
   current key exists.
2. Selects current and following keys; destination interpolation controls the span.
3. Calls `CalculateInterpolationValue`0x4F98EA0 with integer currentFrame, channel0, **curTime0**, scale1.
4. Uses a **clamped** RGBA lerp. Without interpolation, copies the current colour.
5. Interpolated orthographic-size enable is `current.IsOrthoSize && next.IsOrthoSize`; otherwise it uses
   the current key. This affects a real orthographic2D background camera, not perspective character FOV.

The list's `_baseColor` is shared key-editor metadata. In the inspected assets it is white even while
`thisList` is empty; it is **not** an authored camera-clear command.

Current encrypted bundle sources were resolved via `SQLITE_OPEN_READONLY` plus query-only metadata,
decoded in memory with the existing256-byte-header/repeating-key protocol, and parsed using Python-I
and byte-only UnityPy loading. No dependency was downloaded or native file modified.

| Worksheet | Raw bundle SHA256 | Colour keys | 2D backgrounds |
|---|---|---:|---:|
|`crd108901_001`|`811fee689d7b2fe9cbe678eef6b8f3bf0ac575129c9887944ed320f392f24429`|0|0|
|`crd108902_001`|`fb9d11152a197ae67254ffc7393ef1db03f2bf78773d344a3335b9c76753ea78`|0|0|
|`gac_chr_get_ssr1_001`|`1e1b9d31832673a2bea4b58137522920a75452884ce60c6f0b34396895a0930d`|0|0|

This is a bounded three-current-worksheet check, corroborated by15retained worksheets, not a
catalog-wide assertion that no gacha card ever authors colour or2D-background keys.

## Viewer cause and scoped repair

`GachaReplaySession.LoadCore` creates its output Camera and immediately calls `CopyFrom(template)`.
The observed template has `clearFlags=Skybox`, background RGBA `(0,1,0.08161616,0)`, and the scene uses
`Default-Skybox`. The copied clear mode displays Unity's sky/ground gradient wherever the native models
and effects do not cover the wide viewport.

For the currently supported3D-only gacha path, the smallest faithful repair is to apply the native solid
underlay colour at the owned output camera's initial clear, before drawing the existing scene/effects.
That collapses the two native cameras' empty-underlay result without adding a fake quad or changing
scene-wide `RenderSettings.skybox`. Preserve a fresh Camera's default colour before `CopyFrom`, never
use the viewer template's colour. Per-cut colour keys should be consumed through their own native
reducer; do not force an arbitrary constant on all cards. Actual `BackGround2DList` composition and
orthographic-size tracks remain separate work and must not be silently reported implemented.

Pending verification after the active user live returns to Edit:
- Same-clock A/B at11.17,14.43,19.20,19.92 and the late banner.
- Empty viewport regions have no Unity horizon; authored models/effects remain and retain their size.
- Tests for template isolation, fresh/default/explicit colours, current/destination interpolation,
  rewind/cut reset, and preservation of global skybox/other cameras.
- A current guarded replay with exact config/source/native restoration. No full-screen official-pixel
  or native split-viewport parity follows from a correct underlay alone.

## Evidence and unsuccessful attempts

Root: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-clear-research-9o52775y/`.

Primary records: `evidence/solid-background-contract.json`, `current-card-camera-background.json`,
`installed-cameras-offline.json`, `native-research-source-manifest.json`, the named disassemblies, and
`editor-research-resume-state.json`.

The in-editor installed-camera read was refused by its idle-editor guard when the user had entered
Play; it did not load or mutate anything. The75-camera census was completed offline instead. An initial
UnityPy parse of encrypted raw bytes failed; applying the indexed decode protocol fixed the read.
An initial tentative engine function-table alignment was wrong and is retained as a candidate artifact;
only the subsequently signature-validated aligned bindings and Camera vtable/reset form the proof.
The exploratory subagent returned no text/tools; no independent review finding is claimed.
