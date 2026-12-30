# not_working.md — UmaViewer live and gacha: still-broken / incomplete

## Windows Live and Gacha - 2026-12-31

- [x] Live 1176: frozen D3D11 probes confirm iris contributions through transparent lenses at 19s
      and on both affected faces at 30s. No main or monitor winding leak in the sampled frames.
- [ ] Check continuous playback against a matched reference. Two `TransformParentConstraintData`
      warnings remain. Missing English lyrics for m1176 fall back to Japanese.
- [ ] Confirm full Gacha playback and network recovery on a partial JP install. Three offline starts
      do not establish end-to-end recovery. Gacha and Reduced Live still need local audio.

## Windows Live visuals - 2026-12-30

- [x] Loaded Live 1176's controller in an offline D3D11 probe: 53 `BgBeamLight` components, 5,189
      tangent vertices, 0 missing-script warnings, generated mesh cleanup verified. r4 includes this fix.
- [ ] Compare beam appearance at matched camera poses during playback. The isolated controller probe
      does not cover the separate `TransformParentConstraintData` warnings.

## Windows Live visuals - 2026-12-29

- [x] Compiled and passed guarded EditMode suite (`97/97` across `FlareResourceLifecycleTests`,
      `UnityLensFlareControllerTests`, `UmaAssetPreloadTests`, `GachaModelResolverTests`,
      `GenshinModelTests.PortraitsUseSharedGameFolder`, `LiveNativeMotionTests`, `LiveSettingsIntegrationTests`)
      and verified Live 1155 (`live20007`) startup on D3D11 (`0` exceptions; stage visuals unverified).
- [ ] Replay the tester's failing timeline with the zero-slot UVMovie fix. Verify monitor fades and
      playback beyond the previous exception, not just preload. The full tester log identifies Live 1176.
- [ ] Replay Live 1176 (`live10148`) and Gacha 102501 on the partial JP installation with downloads enabled.
      Check `m1176_cyalume`, `pfb_bdy9001_00_bust_cloth00` and the loose 9001/8019 textures, starting with
      `tex_bdy9001_00_ctrl_wet`. Cache sizes alone do not establish playback.
- [ ] Rerun the monitor and Gacha EditMode regressions with adequate RAM and commit headroom.
- [ ] For 1025, compare identical camera poses with and without eye draws and stage renderers.
      The isolated mesh test did not establish whether live culling or projection is responsible.
- [ ] Recheck the eyes and stage on D3D11 before and after frame 734 (12.23 s) in 3180 and
      compare with an ordinary Full Live. Stage renderer and lighting updates precede the motion
      exception; fixing the exception alone does not prove the missing stage is fixed. The 2.1.35
      player includes compiled ToonEye/T and Stage/Default forward passes.
- [ ] Race-controller motion itself is unsupported. Only that actor's body interval is skipped.
      Check the fallback covers in both lists, especially 1180's artwork, which may be generic.

## Editor verification - 2026-12-25

- [x] Isolated D3D11 EditMode suite (`../audit-1222/full-02/tests.xml`) compiled 1222/1222 C# sources and passed `LivePropsRuntimeTests` (12/12), `LiveNativeRosterUiTests` (27/27), `UmaAssetPreloadTests` (7/7), `NativeDatabaseReadOnlyTests` (20/20), and `GenshinModelTests` (13/13 with staged `.local` in `genshin-real.xml`). Full assembly run still has 475 unrelated batchmode/native-shader-bundle failures (mostly `LiveModelSourceShaderGpuTests`).
- [ ] Build and smoke-test a fresh Windows Development Player ZIP containing these changes (`OfflineGenshin` shader pass check + Live 1083/1195 smoke).

## Genshin verification - 2026-12-25

- [x] Direct installation extraction (`Avatar_Girl_Sword_Furina` and 11 other 1.0–7.3 rigs), `UmaViewer/Offline/Genshin` material/portrait D3D11 render, split `Face`/`Face_Eye`/`Brow` blendshape drive, Gen-1/Gen-2 `DynamicBone` springs, and FBX + GLB export verified in EditMode (`GenshinModelTests` 13/13).
- [ ] Full 166-character Genshin catalog extraction/portrait sweep and live-stage visual check beside native Uma performers in Play mode.
- [ ] PMX 2.1, non-PNG diffuse maps, group/material morphs, toon and sphere maps, IK and the full joint solver are not supported by the loose PMX adapter.

## Windows player retest - 2026-12-21

- [ ] On the affected PC retry Full Live 1195 and Beyond (1193). The offline 1193 smoke test
      checked 107 scene entries including one movie but lacked the exact backing and vocal banks.
      The English lyrics 404 falls back to Japanese; it did not cause the reported scene failure.
- [ ] Retest Gacha 100101 and 108901. A card's indexed dependencies can be fetched on click,
      but a missing game-index row cannot. Runtime-only intro, audio, stage and extra actors
      still need local assets. Check the first `[Gacha]` reason in the reviewed `.report.txt`.
- [ ] Mini tail texture warnings and Home/Scenery missing script warnings are separate from Live.
- [ ] Check the Global region and slow remote downloads. The regression tests cover a local file
      request, failure and retry, not the public content server. Non-preload synchronous callers and
      individual local bundle opens can still block a frame.

## Custom Models open checks

Reported 2026-12-19. See the [per-character criteria](../AGENTS.md#custom-models-acceptance-criteria).

- [ ] All-character icon coverage. Idle generation processes the open list, not closed games or
      unexpanded variants. ZZZ: 66 distinct icons plus two direct previews, 68/71. The bounded
      batch found no renderable prefab for Clara or Seed Sr and no matching Animator for Severian.
      Do not substitute another variant's portrait. Other game catalogs have not been fully verified.
- [ ] Full material parity. The Herta, Linnai and Argos now use stage shading. SDF, effects and
      cast shadows are not source-equivalent. The cached Acheron body and face reference a
      textureless `DefaultMaterial`; a shader cannot reconstruct those missing maps.
- [x] `--local-readers --portraits`: five vowels and neutral reset on The Herta, Linnai, Argos
      and Aria Idol in Unity. HSR uses rest distances and native movement, not original poses.
      `OfflineLiveFace.StarRailOpening` and `StarRailWidth` are viewer gains. Billy lacks mouth shapes.
- [x] The Herta: the Live clone hides the isolated gear skin even after renaming it. A mixed
      skin sharing that branch keeps both visible. Low, isolated noncombat accessories can also
      match; weapons attached elsewhere may not. Independent companion animation remains unsupported.
- [ ] Full physics coverage. The same Unity check measured motion on hair and clothing for all
      four rigs. Rules use local skeleton conventions and viewer tuning, not game physics data.
      Alice's nonuniform sibling tail and unrecognized chain layouts remain unsupported.

## ZZZ lighting and handheld props

`OfflineZzz.shader` adapts the cached material tint, light texture, shadow color, soft width,
queue and culling to Live's per-actor light and color. The tangent-normal and face-map response
are viewer approximations, not the original Nap renderer. Multi-region specular, MatCaps and
particle effects are not reproduced. Registered FBX imports keep their original materials.
Only single-bone skinned props attached to a mapped wrist get the visual grip translation.
This preserves the authored rotation, not perfect finger contact. Aria was tested on the opening
of 1083, not a full show. Cached preview generation does not guarantee all models are playable.

## CGSS face sync limits

The default-on, switchable mapping approximates blinks, winks, eye expressions, smiles and vowel shapes. It requires
matching head clips in the configured CGSS cache. A single flat face image without animation data
is not segmented. Numbered full-face presets and arbitrary texture-only models are not supported.
The protected Unity picker test verifies independent eye and mouth movement and neutral reset
on both Mio rigs. Full-song playback, expression parity and other heads are not verified by it.

## CGSS outfit and label limits

CGSS switches complete local outfits, not separate garment parts, colors or decals. Shared choices
require exact body and texture parameters and an unrestricted standard dress. The picker test covers
two outfits on separate slots, not every dress on stage. Star Rail, Silver Palace and WuWa supply
asset names, not localized character lists. Their `#` numbers refer to the selected catalog version.

## 2026-12-18 - Live 1156 and catalog limits

The MiniChara model/animation layer remains missing. A missing target now emits one warning and
leaves the full-size actors running. The 1156 worksheet calls for the mini at frames 1721-2705.
The 49-second Emu test covers this interval, not the end of the 167-second timeline. Manual AISAC
graphs use only explicitly authored defaults; live controller changes and exact CRI spatial mixing
are not reproduced. Unity stereo uses the horizontal projection of the default angle. The cache
helper populated the recommended banks; the automatic network path was not tested in guarded Play.

Windows readers require local dependencies, compatible installed games and matching catalogs.
The tests verify three new selections and their cache hits, not every catalog variant or full
performances for those characters. Do not distribute generated assets or private reader files.

## 2026-12-17 - Custom Models verification boundary

Preview depth was corrected on D3D11. The earlier nonblank check missed reversed surfaces;
the new overlap check covers the supplied Akane 3606 outfit. Other graphics APIs remain untested.
Standalone viewing loads a passive 3D clone, not the native animation, facial or outfit editor.
Custom Game Data reads local character packages for Silver Palace, Star Rail and Wuthering Waves
on Windows and can prepare individual indexed characters on demand. Their FBX/GLB exports preserve available source
data; the viewport uses diffuse maps, not full standalone game shaders. CGSS and SEKAI read local
caches directly. A catalog match does not guarantee a complete usable rig; missing assets and
unsupported layouts still fail validation. SEKAI currently selects one cached body per actor.
ZZZ also supports primary avatar entries from staged, installation-specific Animator and CAB maps.
Not every candidate has been tested; alternate costumes, separate combat props and effect passes
are not part of this first ZZZ selection. Existing registered characters remain available. Custom
still requires registered rigs. Raw FBX/VRM import is not part of folder selection.
Only non-root GMDL leaf bones allow scale magnitudes 0.5-2; other bones retain 0.8-1.2. These
are viewer validation limits, not authored game constants. Yi Xuan's bird is retained, but its
separate motion is not driven by the Uma rig. Her picker check does not verify a full concert.
Package variants group by source name, not verified localized identity. Shared package portraits
still need a visual check across viewers. Old app-local thumbnails are not migrated. Cache misses require
local game files and reader support. Visible entries show initials while the reader prepares them
one at a time. Unavailable models may retain initials; no full catalog import is triggered.
The guarded 146 s capture passed before the cascading UI redesign. `--browser-only` tests the new
flow in Play through the 1083 cast picker without starting the stage. Real-time FPS and visual parity
still need separate review. Do not recompile during Play: domain reload clears viewer singletons. The v1 CGSS importer does not animate luminous scanlines.
Cheek overlays stay hidden as supplied; visible cheeks need an alpha mask.
Existing loose prefabs without a profile or assignment are not indexed by filename alone.

## 2026-12-17 - unified Sekai face boundary

The v2.1 Miku export carries 59 shapes; the installed upgrade uses a subset for vowel, blink,
wink, brow and expression mapping. This is not a one-to-one translation of all facial tracks.
The Sekai shader uses the supplied maps and head-relative SDF, not the full source renderer.
The shadow toggle affects imported material shading only; native stage projections remain. Ellen
still uses the existing TSER material, not a ZZZ face shader. The earlier split Miku numbers and
limitations below are historical.

## 2026-12-16 - custom tint boundary

The Models tint adjusts imported character and toon light multipliers. It cannot reconstruct
missing per-game toon textures, face normals, transparent hair layers or outline passes. Post-film,
bloom and rim channels remain active, including at 0% tint. Preserving the peak channel is not
an exposure adjustment or a guarantee of equal luminance. No original-checkout handoff yet.

## 2026-12-15 - tail limits

The imported FBX has bone transforms and weights but no corresponding game simulation settings.
The viewer uses a 65-degree total swing budget and 80 ms response time for its linked tail. These
are adjustable reconstruction parameters, not measured ZZZ constants. The 7-joint chain preserves
fin offsets but does not provide world, skirt or performer collision detection.

## 2026-12-14 — automatic motion: remaining validation

Full-quality fixed export samples every 1/30 s. It does not guarantee interactive 30 fps. The repeat
full-quality Editor benchmark measured about 20 fps. The blown-out 13.4 s inset was isolated to
Miku's missing TSER specular mask and corrected on the replacement renderer (see CLAUDE.md).
Matching white coverage is not a full pixel comparison. A blink weight alone does not verify
that the intended face is visible.

Imported Ellen has `Fac_*` shapes. The other two exports have no equivalent shape set. Cloned hair
and tail use compatibility DynamicBone parameters, not original foreign spring data or collision rigs.
No imported skirt physics or gaze translation yet. The last targeted EditMode run passed 76/77;
`NativeSpringLifecycleTests.ChildEnvironmentFlagDeserializesFromCurrentNativeCarrier` failed at line 242.
Do not transfer the feature to the original project until remaining gates pass.

## 2026-12-14 — 1083 trio: visual parity not accepted

The feature Editor ran the actual 18-actor Director, stage and four vocal tracks with Ellen Joe,
Miku and Mio Honda (0234). The Models controls, replacement ownership and changing wrist positions
were observed in Play. This does not establish exact camera coverage, URP pass equivalence, stage
effects, foot contact, prop alignment, hair physics, facial motion or lip sync. The private installer changes
CGSS `ForwardBase` to `UniversalForward` and binds the native TSER shader on Ellen/Miku.
The FBX exports have no matching Uma toon atlas: diffuse is reused for `_ToonMap`. Only
coverage is translated to TSER mask blue. This does not reconstruct material-specific shading,
face lighting or outline extrusion. Check full Live GPU passes, per-camera visibility, model
selection and cleanup in the feature Editor before claiming visual parity. The 15-second CPU
preview does not test any of these shader paths.

## 2026-12-13 — offline Live models: real playback and target assets pending

The isolated Play checks used generated geometry and stand-in native collaborators. The fixed-camera
check measures the two generated surfaces and the original-renderer marker in slot 4. It does not
establish how a real performer looks under stage cameras, lighting or post-processing. No real
character, music sync, camera coverage, mixed roster, foot contact, hair, face, or material
fidelity has been verified. The generated four-slot test covers renderer state for a disabled skin,
a removed mesh and a lost joint. Skin weights are checked when binding. In-place weight changes
or reassignment of the renderer's bones during playback are outside the passive-rig contract.
Assembly was verified with generated Unity prefabs. Imported FBX files, matching scale between
parts, visible neck seams, hair and real face materials still need inspection. The command aligns
Head transforms and keeps both skins. It cannot infer missing geometry or repair a mismatched rig.
The standalone exports did not supply a complete 0101/0001 pilot. A mesh
name or a matching skeleton does not establish visible face, hair, materials or valid weights.
The inventory checks declarations only: binary FBX, external glTF buffers, actual vertex weights,
identity and material assignments still require separate inspection.

The filtered camera check uses synthetic layer values and a built-in camera, not the full
Live URP renderer or a native reflection pass. The runtime can assign the head layer separately
only to renderers under the detected joined head branch. One combined head/body renderer cannot
be split across GameObject layers. Real shader-pass selection and reflection appearance are open.

The old external Play automation is deferred by request. Keep reusable scripts in version control,
not in temporary folders. Do not rearm old attempts. Establish a native control before judging an
authorized offline model in a real performance. See `docs/OFFLINE_LIVE_MODELS.md`.

## 2026-12-06 — 2D Spine & Single-Mode Story Stills, Standalone Multi-Actor Scenario/Set Cut-Ins, Character Gacha Gate SFX & Completion, and Native PC Outline Globals (Play-Mode Verified)

**1. 2D Spine & Single-Mode Story Stills Rendered End-to-End (`SpineUnityStubs.cs`, `SpineAtlasAsset.cs`, `SkeletonDataAsset.cs`, `StoryStillStubs.cs`, `StoryStillSkeletonModifierAsset.cs`, `StoryStillSpine.shader`, `StoryStillRenderer.cs`, `GalleryAssetLoader.cs`, `GalleryCatalog.cs`, `GalleryPanel.cs`, `StoryPanel.cs`).**
- **Native AssetBundle deserialization:** Added minimal `Spine.Unity` (`Plugins.asmdef`) and `Gallop.StoryStill` (`umamusume.asmdef`) serialization stubs with matching `ScriptableObject` filenames so Unity deserializes `SpineAtlasAsset`, `SkeletonDataAsset` (`.skel` binary `TextAsset`), `SkeletonAnimation`, `StoryStillSkeletonModifierAsset`, and `StoryStillPlayer` from `story/still/*` bundles with zero missing-script or script-asset warnings.
- **Spine 3.7/3.8 binary `.skel` + `.atlas` decoder & offscreen GPU compositor (`StoryStillRenderer.cs`, `StoryStillSpine.shader`):** Decodes Spine 3.7/3.8 `.atlas` regions (including `rotate: true` 90° regions) and binary `.skel` skeletons (`GALLOP_OLD_VERSION = "3.6"` `audioPath` header/event layout, `RegionAttachment` `0x1EAA930`, weighted & unweighted `MeshAttachment` + `LinkedMesh` `0x1EA9580`, initial skin + `default` fallback, frame-0 `_animationName` slot attachment/color/bone/draw-order keys for `base`, `chara`, `eye_idle`, `mouth_close`, and `StoryStillSkeletonModifierAsset.ApplyMaterials` `0x48CF560`/`0x48D7240` stripping `"mask*"` authoring slots). Premultiplies straight-alpha `Gallop/2D/StoryStill/*` texels in fragment shader across `Normal`, `Additive`, `Multiply`, and `Screen` blend modes (`glow1..3`) with `renderIntoTexture: false` Y-up orthographic projection.
- **Single-mode `40xxxxxxx` stills & UI integration:** Added `story/still/40/{group:0000}/singlemode_still_{id:D9}_{suffix:00}` catalog/path support (`GalleryCatalog.StillAssetName`, `BuildSingleModeStills`), multi-variation `Prev/Next` paging in `Gallery -> Stills`, and `AspectRatioFitter` (`FitInParent`) on `StoryPanel.stillImage`.

**2. Standalone Multi-Actor Outgame & Scenario Set Cut-In Player (`GalleryCatalog.cs`, `GalleryPanel.cs`, `CutInPlayback.cs`, `CutInStage.cs`, `GachaPreviewRequest.cs`, `GachaPreviewSequence.cs`, `GachaPreviewConditions.cs`, `GachaReplaySession.cs`).**
- Indexed all 325 local `CutInTimelineController` bundles under `cutt/cutin/outgame/*` and `cutt/cutin/set/*` (excluding the 8 non-timeline `variant/pfb_var_*` and `ast_set_swap_motion_data` assets) into `Gallery -> Cut-ins`, including Scenario 14 prologue cut-ins (`prologue014_c013_c029`) and gameplay set cut-ins (`set_014_01_ramen_makingscene01..05`).
- Extended `GachaReplaySession` + `CutInStage.PlayStandalone` to resolve per-group multi-actor casts directly from `TimelineCharacterGroupData` (preserving distinct character instances when two groups share `(charaId, dressId)`), map `SkillCutSettings.get_SceneId` (`0x484FF30`: `1->3, 2->4, 3->6` with `type00` motion fallback), translate standalone background/prop/effect shaders via `Gallop.Live.StageController.ResolveNativeShader`, and clean up instanced materials on `Release()`.

**3. Character Gacha Gate SFX & Completion Gate-Open (`GachaStageController.cs`, `GachaReplaySession.cs`).**
- Wired `GateDoor.PlayEffect` (`0x3207530`) CRI cues `snd_sfx_gacha_015` (normal), `snd_sfx_gacha_016` (gold SR), and `snd_sfx_gacha_017` (rainbow SSR) on `sound/s/snd_sfx_gacha_000` into `GachaStageController.BuildGateEffectSoundTracks` + `GachaReplaySession`, and implemented `GachaCutCharaResult.Play` (`0x320D590`) -> `GachaBGController.SetGateOpen()` (`0x31FC300`) on `GachaPreviewPhase.Completion` (`gac_chr_result_001`) so all 10 gates appear open with final result rarities.

**4. Native PC DX11 Character Outline Globals (`UmaViewerGlobalShader.cs`, `UISettingsModel.cs`, `GachaPresentation.cs`, `GachaReplaySession.cs`).**
- Fixed blown-out character outlines (`_GlobalCameraFov = 8204.534` during multi-cut Gacha playback): `UmaViewerGlobalShader.FixedUpdate` previously wrote a legacy Android `40 * Vector3.Distance(cam, upBone) * tan(fov/2)` value into `_GlobalCameraFov` while `GachaReplaySession` left `CurrentUMAContainer` pointing at a deactivated cut-0 actor hundreds of meters away. Disassembly of `GraphicSettings.SetGlobalCameraFov` (`0x4579CC0`), `SetDefaultCharacterEnv` (`0x45782B0`), and `CameraData.OnBeforeCameraRendering` (`0x4B74E10`) proved PC DX11 `Gallop/3D/Chara/Toon*` shaders already scale outlines in clip space and expect `_GlobalCameraFov = Mathf.Min(fov / 30f, 1f)`, `_GlobalOutlineWidth = 1f`, and `_GlobalOutlineOffset = 0f`. Published exact native globals in `GachaPresentation.BeginCameraRendering` + `UmaViewerGlobalShader.LateUpdate`, normalized legacy `0.1` slider/scene defaults to `1.0f`, and kept `Builder.CurrentUMAContainer` synced to the active cut's visible actor.

**5. Play-Mode, EditMode, and Offline Test Verification (Unity 2022.3.62f3).**
- **Unity Compilation & Console:** `0` compile errors, `0` warnings.
- **Unity EditMode Tests (`run_tests`):** `80/80` + updated `66/66` (`StoryStillRendererTests`, `GachaStageControllerTests`, `GachaTimelineMathTests`, `GalleryTests`, `SupportGachaTests`, `StoryScenarioTests`, `StoryStillTests`) passing with `0` failures.
- **Offline Test Harness (`build_and_test.py`):** `92/92` (`68` Mono + `24` x64 .NET CLR) passing with `0` failures.
- **Live Play-Mode Visual & Runtime Verification (`0` console errors/warnings):**
  - **Support Gacha:** Verified Daytime (`_001`/`_002`), Nighttime (`_011`/`_012`), Step-up (`More` fake-out), `SupportCardFlashBanner`, `SupportResultsOverlay`, and `Skip`.
  - **Character Gacha:** Verified 10-pull (`8x R1 + 1x R2 + 1x R3`) crisp outlines (`_GlobalCameraFov = 0.8997`, `_GlobalOutlineWidth = 1.0`, `_GlobalOutlineOffset = 0.0`) at `17.57s` and all 10 gates open with final rarities `[1..1, 2, 3]` at `Completion` (`gac_chr_result_001`).
  - **Scenario & Set Cut-Ins (`Gallery -> Cut-ins`):** Verified 325 standalone timelines indexed; played `prologue014_c013_c029` (5 Uma actors in Ramen uniform + boiling noodle-strainer cauldron + steam/motion particles + DoF) with `0` errors.
  - **2D Story Stills (`Gallery -> Stills` & `Story`):** Verified Spine still `20001011` (`1560x960` grid thumbs, full preview, and `Variation 1/4` -> `2/4` paging), Scenario 14 single-mode still `400014024` (`1024x2048`), `Story -> Main` inline Spine still rendering, and `Story -> Scenario` `80000014` (*らっしゃい！トレセン軒！*) 20-line prologue transcript.

## 2026-12-06 (Earlier) — Support Gacha 3D room/book/page/photo animation, JP Daytime/Nighttime + Step-up toggles, Ramen animations, and Cut-in easing

**1. Support Gacha blank screen, 3D book/page/card animations, nameplate flash, step-up fake-out, skip, and results overlay (`SupportGachaSequence.cs`, `SupportGachaStage.cs`, `SupportGachaPanel.cs`, `SupportGachaPreviewRequest.cs`).**
- **Camera orientation & FOV (`SupportGachaStage.ApplyCamera`):** Native Maya cut-in cameras look down `-Z` (`CreateCameraObject` RVA `0x4F9BB00` rotates the render camera child by `Quaternion.Euler(0f, 180f, 0f)`). `SupportGachaStage` previously copied `CameraRig.rotation` directly, pointing `Camera.main` 180° backwards out the open back of the room into Unity's procedural skybox sun, and read raw `localScale.x` instead of `GachaTimelineMath.CameraFov`. Added the 180° render child yaw, `CameraFov`, `_cameraParamKeys` clip planes, and `SolidColor` background evaluation.
- **URP shader translation (`SupportGachaStage.TranslateMaterials`):** Support Gacha room/curtain/album/page/bookmark/photo/effect bundles carry raw native `Gallop/3D/Live/Stage/*` and `Cygames/Effect/*` shaders; each instantiated renderer now translates its materials through `Gallop.Live.StageController.ResolveNativeShader`.
- **Native per-card cut sequence & `albumRoot` local-space rig (`SupportGachaSequence.Build`, `SupportGachaStage`):** Replaced the static 5-card grouped cuts with `GachaMainViewController.CreateCutInInfoListForSupport` (`0x32147E0`) + `GachaBGController` (`0x31FAAB0`, `InitAlbum` `0x31F8690`, `InitSupport` `0x31FA2B0`, `AlbumPage.Update` `0x31F3780`, `AlterLateUpdateSupport1/2` `0x31F6B80`/`0x31F6C80`): `support1`/`support2` set `ApplyTransform = false` (`CutInBgModel.IsSetTransform = false` at `0xF9`) and evaluate strictly in `albumRoot` local space (`supportCameraTargetPos = page01.localPosition`), `Start` opens the album cover, `Page1` slides the stack (`AlbumStartSlide`) and reveals card 0, `Page2` flips each prior page across `animation_locator` and reveals the next card (`PhotoStartViewCamera` -> `SupportCardFlashIn` + `pfb_eff_gacha_cd_*` sparkles/auras -> showcase hold / click-to-advance -> `PhotoStartReturenPage`), `Close` shuts all pages (`AlbumStartClose` + `snd_sfx_gacha_032`), and `Result` rests the closed album.
- **Card Nameplate Flash (`SupportCardFlashIn`/`Out`), `Support2ZoomOutPos`, `ResultStart` Summary Grid, `Step-up` (`More`), and `Skip`:** Added `SupportCardFlashBanner` (`NameTextureAsset` + rarity badge + card subtitle on translucent white `GachaViewerTheme.Panel` with dark `PanelText`) + `Support2ZoomOutPos = (-0.1281875, 0.63590437, -0.038)` (`0x31FDF80`/`0x31FD010`), `SupportResultsOverlay` summary grid at `ResultStart`, `Skip` (`SkipToResult()`), and `Step-up: Off/On` (`gac_spt_page{1|2}_more_001/011` with `AlbumPageUpdateEffect` `pfb_eff_gacha_cd_014..017` and `AlbumPageUpdateRarity`).

**2. Toggleable JP Daytime / Nighttime Support Gacha book background (`SupportGachaSequence.cs`, `SupportGachaPanel.cs`).**
- Fixed `SupportGachaSequence` treating `_011` as 11-pull; per `ResourcePath` (June dump lines 152926–152940), `_001`/`_002` + `3d/env/gacha/gacha_support_card00/*` + `snd_sfx_gacha_030` is **Daytime** (`SupportGachaSky.Normal`), while `_011`/`_012` + `3d/env/gacha/gacha_support_card02/*` + `snd_sfx_gacha_046` + night shooting-star effects (`19`/`20`) is **Nighttime** (`SupportGachaSky.Night` / `NightAlt`).
- Updated `SupportGachaPanel`'s toggle button to `BG: Daytime` / `BG: Nighttime` with live switching when a presentation is active.

**3. Scenario 14 (*らっしゃい！トレセン軒！*) Ramen animation, outfit, camera sync, and prologue catalog (`StoryCatalog.cs`, `UmaViewerUI.cs`, `UmaContainerCharacter.cs`).**
- Located the Meisho Doto ramen noodle-straining scene (`「す、すみません～……！　え、ええっとぉ…… 今、麺入れましたぁ～……！！」`) in Scenario 14's opening prologue `story/data/08/0000/storytimeline_080000014` (`single_mode_scenario.prologue_id = 80000014`) and its embedded 3D cut-in `cutt/cutin/outgame/prologue014_c013_c029/prologue014_c013_c029` (cuts `c17`–`c20`), alongside Scenario 14's gameplay ramen-making cut-ins (`cutt/cutin/set/set_014_01_ramen_makingscene01..05/*`). Note: the Ramen Shop Uniform is `dress_id = 56` (`トレセン軒編共通衣装`, `body_type = 19`, common costume `0019_00_00`), whereas `dress_id = 901058` (`bdy1058_90`) is Meisho Doto's casual clothes (`私服`).
- Added `single_mode_scenario.prologue_id` rows to `StoryCatalog.ReadScenario` so Scenario Prologues appear under `Story` -> `Scenario`.
- Updated `UmaViewerUI.ListAnimations` so character prologue/outgame body clips (`anm_prg_014_c02..c20_chr1058`), character cut-ins (`chara/body/chr1058_001`), and generic `/set/` & `/outgame/` body clips appear in the `Animations` tab, and updated `UmaContainerCharacter` to fall back to shared cut cameras (`anm_prg_014_c18_cam` when `_chr1058` is stripped).

**4. Native Cut-in Easing wired into Gacha (`GachaTimelineMath.cs`, `GachaMirrorTrack.cs`).**
- Replaced the `NotSupportedException` stubs on `_interpolateType == 3` in `GachaTimelineMath.Ratio` and `GachaMirrorTrack` with `Gallop.Live.Cutt.LiveTimelineEasing.GetValue` across all 41 native easing functions.

**Verified in Unity Editor (Edit mode) & offline.** Unity 2022.3.62f3 compiled all changes cleanly (`0` console errors/warnings; in-process `SupportGachaTests` + `GachaTimelineMathTests` passing), and offline test suites pass 89/89 (`SupportGachaTests` 9/9, `GachaTimelineMathTests` 13/13, `StoryScenarioTests` 2/2, `GalleryTests` 20/20, `HomeTests` 7/7, `MovieTests` 11/11, `PhotoTests` 11/11, `SceneTests` 5/5, `StoryPagingTests` 2/2, `StoryStillTests` 4/4, `StoryVoiceCatalogTests` 4/4, `LiveNativeEffectShaderTests` 1/1). Ready for visual verification in Play mode.

## 2026-12-05 — Live particle shader linkage, loading popups, black-on-white UI fonts, and Home 3D click-to-talk

**1. Live stage particle/effect shader resolution (`LiveNativeEffectShaderLibrary.cs`, `StageController.cs`).**
`StageController.ResolveNativeShader` previously checked only `LiveStageMonitorShaderMap` and
`LiveStageSourceShaderLibrary.Require` (the 65 `Gallop/3D/Live/Stage/*` and `Prop/*` families),
throwing `InvalidOperationException: Unlinked native stage/prop shader family 'Gallop/3D/Live/Particle/Flicker'`
during `ParticleController.Initialize` -> `TranslateNativeMaterial`. `Gallop/3D/Live/Particle/Flicker`
(the game's sole `Gallop/3D/Live/Particle/*` shader) and the 85 `Cygames/Effect/*` families were
already ported in `LiveNativeEffectShaderCatalog`; `StageController.ResolveNativeShader` now
resolves them via `LiveNativeEffectShaderLibrary.TryResolveByName` before falling through to
`LiveStageSourceShaderLibrary.Require`, keeping the 65-family stage/prop census untouched.

**2. Black UI text restricted to white/light surfaces (`UmaViewerPanelStyle.cs`, `GachaViewerTheme.cs`, `GachaReplayPanel.cs`, `StoryPanel.cs`, `GalleryPanel.cs`, `ScenePanel.cs`).**
Set UI labels to `Color.black` (`UmaViewerPanelStyle.TextPrimary` / `GachaViewerTheme.PanelText` /
`ButtonText`) across white button, tab, row, modal, card, and transcript surfaces, added a matching
white `InfoStrip` behind `ScenePanel` title/status labels, and preserved light text on dark overlays
(`LoadingProgressPanel`) and unbacked 3D-viewport status text (`HomePanel.stageStatus`).

**3. Loading popup across panels (`UmaViewerPanelStyle.cs`, `GalleryPanel.cs`, `MoviePanel.cs`, `StoryPanel.cs`, `SupportGachaPanel.cs`, `PhotoPanel.cs`, `JukeboxPanel.cs`, `HomeStage.cs`, `HomePanel.cs`).**
Wired `UmaViewerPanelStyle.ShowLoading` / `HideLoading` (`UmaSceneController.LoadingProgressChange`
with `try/finally` and `OnDisable` cleanup) into catalog loading, asset/voice downloads, movie
preparation/extraction, character/photo loading, and Home stage/character initialization.

**4. Home 3D Uma click-to-talk dialog & voice lip-sync (`HomePanel.cs`, `HomeStage.cs`, `HomeTalkCatalog.cs`, `StoryVoicePlayer.cs`).**
`HomePanel` now auto-selects an installed Home talk on load so Umas appear in the 3D scene
immediately; raycast-clicking a 3D Uma (`HomeStage.TryRaycastCharacter`) opens a bottom-center
in-game dialog card (`DialogOverlay`), plays the voiced lines (`StoryVoicePlayer`), drives
`FaceDrivenKeyTarget` mouth morphs from real-time voice RMS amplitude (`GetVoiceOpenAmount`, with a
syllable-cadence fallback when voice banks are uninstalled), advances lines on click, and cycles to
the clicked Uma's next installed talk on subsequent clicks while reusing matching spawned casts.

**Verified offline (Unity MCP disconnected).** `umamusume.dll` and
`UmaViewer.Fidelity.Editor.Tests.dll` compile with 0 errors via Unity 2022.3.62f3 Roslyn; offline
suites pass 74/74 (`HomeTests` 7/7, `MovieTests` 11/11, `PhotoTests` 11/11, `SceneTests` 5/5,
`SupportGachaTests` 8/8, `StoryPagingTests` 2/2, `StoryStillTests` 4/4, `StoryVoiceCatalogTests`
4/4, `LiveNativeEffectShaderTests.CompletePinnedFamilyPassAndVariantCountsRemainVisible` 1/1,
`GalleryTests` 20/20, `StoryScenarioTests` 1/1). Play-mode verification in Unity Editor remains
pending until Unity is running.

## 2026-12-05 — Unified UI across all tabs + real in-game USM movie playback

**1. Live search bar removed (`GachaReplayPanel.cs`).** `GachaReplayPanel.BuildSidebar` previously
parented `Card search`, `Card status`, and `Refresh` to `Shows` (`list.parent`) without toggling
them with `Gacha List`, causing the character-gacha search bar and status row to stay visible on top
of `Shows/Live List` (and `Refresh` anchored to the full 1920px canvas top-right). All sidebar
chrome now toggles cleanly with `Gacha List` and keeps `Refresh` inside the 400px status strip.

**2. Shared authored UI components (`UI/UmaViewerPanelStyle.cs`, `UI/ShowsStripStyle.cs`).**
Rebuilt all runtime tabs to match the scene-authored `Characters` / `Facial` / `Animations` /
`Props` / `Scenes` tabs: flush-left 400–420px translucent list surface (`UIColor1`) directly under
the 60px `TopBar`, `utx_frm_listlabel_target_02_sl` (PPU 2) for mode/category tabs,
`utx_btn_menu_01` (PPU 2) for action buttons, cloned `MobCharactersPageCtrl.SearchText` search
fields, `UmaContainerPrefab` rows, dark readable `PanelText` on light surfaces, and right panes
that dynamically clear the 300px `Settings` sidebar (`MeasureSettingsSidebar`). Fixed overlaps in:
- `SupportGachaPanel` (top offset `-24` collided with `TopBar`; 2-column 204px grid overflowed 412px; fixed-Y detail controls collided -> now 1-column `UmaContainerPrefab` rows + scrollable `VerticalLayoutGroup` detail).
- `PhotoPanel` (white-on-light text, overlapping Output controls, un-tracked row duplication -> now layout-driven scrollable sections + tracked `UmaContainerPrefab` rows).
- `HomePanel` (right detail pane at `offsetMax.x = -18` sat directly on top of the 300px Settings sidebar -> now docks left of Settings with `HorizontalLayoutGroup` transport/download bars).
- `JukeboxPanel`, `GalleryPanel`, `StoryPanel`, `MoviePanel` (removed pitch-black full-panel backdrop, unified buttons/tabs/rows/text contrast, eliminated manual coordinate collisions).

**3. Real in-game USM movie playback (`UsmReader.cs`, `UsmVideoTranscoder.cs`, `MoviePanel.cs`, `ClHcaSharp/Header.cs`).**
Earlier 2026-11-28 notes assumed `.usm` video codecs were unplayable; actual byte inspection showed
all 3 shipped codecs (MPEG-2, H.264, VP9) are standard bitstreams encrypted after chunk offset `0x40`
with CRI Sofdec2's rolling 32-byte XOR mask derived from `umaMusumeKey = 75923756697503UL`, and
multi-track USM HCA audio failed only because `ClHcaSharp.Header.DecodeHeader` allocated
`channelTypes[channelsPerTrack]` instead of `[ChannelCount]`.
- `UsmReader.UsmCipher` decrypts `@SFV`/`@ALP` chunks and `UsmReader.ExtractAudio` extracts `@SFA`.
- `UsmVideoTranscoder` converts `.usm` in a background thread (decrypted video + HCA via
  `HcaWaveStream` or ADX via `ffmpeg`) into dense-keyframe (`-g 15`, `+faststart`) cached MP4s under
  `persistentDataPath/movies/cache/`.
- `MoviePanel` plays the cached MP4 directly in-game via Unity `VideoPlayer` (`RenderTexture` +
  `RawImage` + `AspectRatioFitter` + `AudioSource`) with Play/Pause, Stop, interactive seek slider,
  `<< -5s`, `< -1f`, `+1f >`, `+5s >>`, Loop, Speed (`0.5x`–`2.0x`), and Volume controls.

**Verified offline (Unity MCP disconnected).** `umamusume.dll` and
`UmaViewer.Fidelity.Editor.Tests.dll` compile with 0 errors via Unity 2022.3.62f3 Roslyn.
`MovieTests` 11/11 and `PhotoTests` 11/11 pass via Mono. End-to-end `UsmVideoTranscoder` + `ffprobe`
verified real installed game payloads across all 3 video codecs + both audio codecs:
- CRI H.264 + ADX -> 720×1600 H.264 + AAC (3.00s)
- MPEG-2 + HCA -> 1600×720 H.264 + 48kHz stereo AAC (23.03s)
- VP9 -> 1920×1080 H.264 (6.90s)
- `StreamingAssets/.../title_movie_02.usm` -> 720×1600 H.264 (33.38s)
Play-mode visual verification of the updated panels and `VideoPlayer` remains pending until Unity Editor is open.

## 2026-12-05 — Crowd playback works across game updates without dumping or `global-metadata.dat`

Steam JP packs `GameAssembly.dll` in-process and ships no `global-metadata.dat` on disk. Pinning
`LiveNativeCrowdSourceRegistration` to the launcher DLL's SHA-256 broke Live playback on every
Steam update (`InvalidDataException: The registered game installation changed...`).

**Fix.**
- `LiveNativeCrowdProfile.PortedNative` ports the compiled C# class initializers
  `StaticVariableDefine.Live.ChoreographyCyalumeStatic.cctor` (Oct `0x57775B0` / Nov 3 `0x58F4600`,
  TDI 7351) and `CyalumeDefineStatic.cctor` (Oct `0x577B320` / Nov 3 `0x58F6850`, TDI 7350) plus
  `ChoreographyCyalume` / `CyalumeDefine` / `CyalumeControllerCommon` constants — verified
  byte-identical across October and Nov 3 builds, matching how `WashLightController.cs` ports its
  own `StaticVariableDefine.Live` arrays. Per-song cyalume CSVs and textures still load from the
  game's asset bundles (`AbList`).
- `LiveNativeCrowdProfile.ReadForPlayback` keeps explicit `UMAVIEWER_NATIVE_*` overrides, uses any
  intact registered snapshot across Steam updates (`ReadRegisteredOverride` still verifies the
  snapshot pair's own SHA-256s), tries plaintext installed files if present, and otherwise uses
  `PortedNative` so no memory dump or `global-metadata.dat` is ever required.

**Verified offline (Unity MCP disconnected).** Both `umamusume.dll` and
`UmaViewer.Fidelity.Editor.Tests.dll` compile with 0 errors via Unity 2022.3.62f3 Roslyn; Mono ran
8/8 `LiveNativeCrowdTests` registration/playback cases, verified `PortedNative` matches
`ReadNativeFiles` (20/20 colors, 50/50 division entries), and confirmed the updated Steam install
succeeds. Play-mode verification in Unity Editor remains pending until Unity is open.

## 2026-12-03 — Native-port status, Gallery still assets, and regression follow-up

This entry supersedes the 2026-12-01 native-port and unported-type status below. Unity is back in
Edit mode with compilation healthy. One immediate Play probe logged two shader-bundle errors at
`UmaViewerMain.Start:232` (duplicate load, then missing `shader` cache key) before startup
completed. A repeat waited for `InitializationComplete` and produced no Console errors; the
startup-order race was not reproduced after initialization. No external runtime or third-party
source was added.

**Native Live work.** `FakeLightSource` now clips its locator segment using the actor mask passed
by `LiveStageLightingSession`, writes the two stable shader slots, and resets them on teardown.
`CharacterBoardPolygonShadowController` and `CutInTimelineCharacterBoardPolygon` are wired from
`GachaReplaySession`'s `AudienceModelList`; their tests use synthetic assets, so real prefab/shadow
parity is still unverified. `CutInTimelineFlatOutController` has a source implementation but no
production track factory or caller binds/drives it. Cyalume and UvMovie settings are routed;
OkeSwap selection already routes. MiniChara uses the native five-field parser and selector only:
there is no mini-character renderer, and the separate parent-constraint MiniChara target still has
no callback and throws when dispatched. Do not count these model-only/controller-source ports as
fully wired runtime features.

**Verification.** The focused Live regression set (`LiveMovieTests`, `LiveNativeCrowdTests`,
`LiveSettingsIntegrationTests`, `NativePortTests`) passes 80/80; `NativePortTests` alone is 23/23.
The two previously failing Live regression tests are 2/2, and Live camera background/post-adapter
fixtures are 30/30 after updating their stale private-field and URP debug-shader setup.
`GalleryTests` passes 20/20 after correcting still-page grouping. A separate unfiltered EditMode
run before the last fixture fixes reported 3,992 total / 3,457 passed / 520
failed / 15 skipped; it included missing `UMA_NATIVE_PERSISTENT` data, stale test fixtures, and
other failures not individually triaged. That broad run has not been repeated, so it is not a
current all-green result.

**Gallery Play probe.** The top-bar Gallery button activates the panel. Cards: 276 indexed cards,
276 indexed thumbs, and the selected card's stand art loaded. Stills: 133 sets, 140 distinct
`page_id`s, 175 ordered `order_id` prefab layers; 174 layer names are present in the asset index,
with the known missing layer retained under still 20203133. Catalog pages now group by `page_id`
and preserve ordered layers. Gallery page navigation and local preflight were probed: all 174 indexed layer files are on disk;
one layer under still 20203133 is absent from the asset index, so its Download button is disabled
(no asset entry exists to fetch). No download was triggered.

**Remaining still-rendering gap.** Installed `story/still/...` entries are GameObject prefabs, not
Texture2D images. Their skeleton meshes are empty until a compatible story/Spine renderer binds
the atlas/material data; this project has no Spine runtime. Gallery and Story can now report the
prefab/layer availability honestly, but neither can rasterize the composed still. The Gallery shows
`3D still` or `missing layer`, and the detail status states that its 2D renderer is unavailable.
Do not describe Phase 2/5 still artwork as visually complete until a compatible renderer exists.

## Historical — 2026-12-01 native port snapshot (superseded above): FakeLightSource, board polygon shadow, FlatOut, Live3dData overrides

Four named gaps from the live-scene audit were ported (original code, dump_nov3.cs shapes only):

- **`Gallop/Live/FakeLightSource.cs`** — FakeLightParam/FakeLightUpdateInfo structs (TDI28728/9)
  and the FakeLightSource component (TDI28730, RVAs 0x4EB2F40..0x4EB4830): locator search
  ("start"/"end", case-insensitive), renderer-bounds auto radius with the wash-light fallback,
  timeline override scales, and global publication into `_FakeLight*0/1` slots with
  `_FakeLightRate`/`_IsFakeLightOutline` (ShaderManager ids 548..568). UmaViewer loads the game's
  own character shaders, so the same global names reach the same shader code. The occlusion
  raycast (UpdateLightParamRaycast 0x4EB4000) shortens the segment per actor hit natively; here
  it re-composes without shortening — a recorded fidelity refinement, since the shader shades by
  radius falloff. **Compiled into `umamusume.dll` (verified via reflection).**
- **`CutIn/Cutt/CharacterBoardPolygonShadowController.cs`** (TDI31276) — authored shadow node
  discovery, material tint by `_Color`/`_ShadowColor`/`_Alpha`, visibility, render queue, keyed
  by the real `TimelineKeyCharacterBoardPolygonData` (`_shadowColor/_shadowOffset/_shadowScale/
  _shadowAngles/_renderQueue`). **Compiled into the DLL (verified).**
- **`CutIn/Cutt/CutInTimelineCharacterBoardPolygon.cs`** (TDI31289) — board instantiation from
  the authored prefab, key-sampled transform/visibility, yaw billboard toward the cut-in camera,
  shadow ownership, cleanup/dispose. Source validates 0 errors.
- **`CutIn/Cutt/CutInTimelineFlatOutController.cs`** (TDI31386 + base TDI31417) — the abstract
  prefab-controller surface and the flat-out flash controller: Play/Stop/SetTime/IsPlayEnd/
  SetLayer over the viewer's existing `AnManualPlayer` (AnRoot + AnMotionClock), with the 22
  native empty stubs (0x49F9B0) kept as documented no-ops and `PlayedThrough` derived from the
  label's `_timeRange`. Source validates 0 errors.
- **`Gallop/Live/LiveOverrideEvaluator.cs`** + parser wiring — typed CyalumeOverride (TDI28787),
  UvMovie (TDI28786/58, Load Never/Always/CharaDress × Play NoLight/Light) and MiniChara models
  over the existing `LiveSettingRow`s, with pure resolvers (constraint match with 0 = any,
  dress inheritance for motion -1) surfaced on `LiveSettingsData`. Source validates 0 errors.
- **`Assets/Tests/Editor/NativePortTests.cs`** — 12 offline tests covering locator matching,
  key sampling, stub honesty, playback end without a player, and all three override resolvers.
  Source validates 0 errors.

**Blocker (editor state, not code).** Every new file passes `validate_script` with 0 errors and
the console shows no CS diagnostics, but the editor holds `scriptCompilationFailed = true` from
an earlier failed refresh and refuses to rebuild `umamusume.dll` (stuck at 21:34:57, which
contains only `FakeLightSource` and the shadow controller). `refresh_unity(force, scripts,
request)` recovered from a domain reload but did not clear the flag; compile requests are
no-ops while it stands. The remaining three ports compile as sources but are not yet reflected
in the DLL — a Unity restart (user-owned action) or the next natural import cycle will rebuild
and pick them up. Nothing here was verified in Play mode yet.

## Historical — 2026-12-01 Support Gacha readability and Live-scene port audit (superseded above)

**Support Gacha UI.** The panel used the shared theme's translucent white surfaces but kept
white text, so card names were unreadable. `SupportGachaPanel.Label` now defaults to
`GachaViewerTheme.PanelText` (dark), grid cells use the theme panel sprite, the cell meta line
is dark at 0.7 alpha, and the MISSING badge is deep red `0.75/0.22/0.12`. Verified in Play:
60 cells, `Name=RGBA(0.20,0.20,0.20)`, `Meta=(0.20…,0.70)`, `Missing=(0.75,0.22,0.12)`.
Layout was already correct (catalog 18–462, detail column ends 12 px left of the Settings
inspector, transport row intact); only the contrast was broken.

**Live-scene port audit (docs + code re-check, 2026-12-01).** The Live port is broad but not
100%. Measured state, from `UMAVIEWER_UNPORTED.md` §1/§4, `CLAUDE.md` gates and a code scan:

- Ported and wired: 141 `Gallop/Live` sources + 66 timeline (`Cutt`) + 123 `LiveNative*`
  implementations + 68 render-pipeline files — timeline tracks, character models/motions
  (incl. nonlegacy playable body), camera, stage lighting incl. `WashLightController`, crowd,
  effects, props, BGM/voice audio, lyrics (with English subtitles), formation/roster,
  seek/pause, frame recording (`LiveFrameRecorder`, `LiveMonitorScreenCapture`).
- Declared open by the port itself (`UMAVIEWER_UNPORTED.md` §1): gacha 2D background
  composition, facial/ear/tail DrivenKey rig still on a legacy-flipped clone
  (`LiveNativeSystemTextResources.SamplingClip`), washi-light beam-motion parity unmeasured,
  full-duration system-text playback through an authored live unrun, 36 compiler warnings.
- Build-specific gates (`CLAUDE.md`): live1037 `BgLiveWave`/`BgLiveWaveDistortion` only ~40%
  decoded; live1082 authored negative-scale collider warning visible; the 62-live sweep and
  per-shader compile receipt for the 86-shader varyings repair are outstanding.
- Unported types with no viewer counterpart (largest): `CutInTimelineFlatOutController` (35
  methods), `CharacterBoardPolygonShadowController` (19), `CutInTimelineCharacterBoardPolygon`
  (16), `FakeLightSource` (14), `LiveScreenCaptureController`/`CySpringOwnerImpl` (8 each),
  plus `Live3dData` Cyalume/MiniChara/UvMovie/OkeSwap/MusicResource overrides (8–11 each).
  `UMAVIEWER_UNPORTED.md` §4 counts ≤ 2,553 in-scope methods as the absolute unported upper
  bound, against 4,945 + 1,021 confirmed ported/cited; §3 shows most "missing" names were
  ported under other names.

So: **not 100%** — the core stage pipeline and playback are ported and Play-verified, with the
remaining work concentrated in those named subsystems and the unmeasured fidelity gates above.

## 2026-12-01 — Panel chrome: top-bar clicks restored, Photo/Jukebox/Gallery/Story/Movies/Home cleaned

**Problem.** The main bar stopped responding on several tabs. Each added panel is a full-canvas
object under `UI/Panels`, and seven of them drew their own 54 px `Header` at y 1026–1080 — right
on top of `UI/TopBar` (y 1020–1080) — with raycast-blocking labels. Jukebox, Gallery, Story and
Movies additionally had a full-canvas root `Image` with `raycastTarget = true`, so the whole
screen swallowed clicks even where nothing was drawn.

**Fix.** Every header is gone from the bar area; each panel's status text now lives inside its own
left column (Photo at the column foot, others above the pager). Jukebox, Gallery, Story and Movies
now use a clear, non-blocking full-canvas root plus a `Backdrop` child that dims only the panel
area (`offsetMax = (-300, -60)`), so the bar and the settings inspector keep their clicks. The
right-hand columns of Jukebox, Gallery, Story and Movies stop at x = 1602 instead of running
under the settings sidebar at x = 1620.

**Photo subject.** Photo's Subject section duplicated the whole Characters catalog (175 rows plus a
search box) that the Characters tab already owns. It now shows the character that is actually
loaded — name and outfit — with a `Change character` button that switches to the Characters tab.
The outfit list stays, since picking an outfit is a Photo-specific action.

**Shows strip.** The authored `Live | Gacha | Unload` strip was three flat white rectangles with
24 px labels, white-on-white for Live and Gacha. `UI/ShowsStripStyle` re-applies the shared
`GachaViewerTheme` button sprite, sets 14 px `ButtonText` labels, and lays the three buttons on a
padded 18 px row in their authored order. The buttons, their order and their persistent click
handlers are unchanged.

**Verified in Play (Unity 2022.3.62f3).** With every panel activated in turn, a raycast-blocking
scan over y > 1020 found **no** blocking graphic in Photo, Jukebox, Gallery, Story, Movies, Home
or Scenes (previously Gallery/Story/Movies each reported a full-width 0..1920 blocker). Jukebox's
player column ends at x = 1602, the settings sidebar starts at x = 1620. The Shows strip reports
`Live x18..134`, `Gacha x142..258`, `Unload x266..382`, all at font size 14. Photo reports
`Status`, `SubjectStatus` ("No character in the scene") and `Outfits` live. Console: 0 errors.

**Not verified.** The panels were exercised by activation and geometry/raycast probes, not by a
human clicking every tab; the visible result is the same raycast surface those probes measured.

## 2026-11-28 — Support Gacha layout fix and English live subtitles

**Layout.** The Support Gacha detail column ran under the always-visible Settings inspector,
which covers the right 300 px of the canvas. `SupportGachaPanel.BuildDetail` now reads that
inspector's width at runtime (300 px fallback) and ends the detail column 12 px left of it
(right edge 1608 against the inspector's 1620), so the lineup, the 1/10/11 buttons and the
transport row stay visible without hiding Settings.

**Subtitle option.** Settings → Other gains a **Live subtitles** row (English / Japanese,
default English). It is cloned from the authored Language row at runtime, so the scene and its
prefabs are untouched; the section's `VerticalLayoutGroup` places it directly under Language.
The choice is stored as `Config.LiveSubtitleLanguage` and written to `Config.json` on change.

**Source.** English lines come from the hachimi-tl-en community translation,
`localized_data/assets/lyrics/m{id}_lyrics.json`: a JSON object of millisecond timestamp →
line, keyed by the same timestamps the game's lyric asset uses, so lines are aligned by time
instead of by index. 37 songs are translated. `LiveLyricsTranslation` downloads a song once
(4 s timeout, the same blocking request pattern as `UmaViewerDownload`), caches it in
`live_lyrics_en/m{id}_lyrics.json` next to `Config.json`, and parses it with `JObject`.
`UmaViewerBuilder.LoadLiveLyrics` swaps each Japanese line whose timestamp has a translation.

**Honest fallback.** A 404 means the song is not translated and is not cached; any other
network failure latches for the session so later songs do not each stall for four seconds.
When a song has no translation, or none of its timestamps match, the Japanese lines stay and a
warning is logged. Nothing is machine-translated.

**Coverage.** m1001 ships 44 English lines (16470–126900 ms) against 52 parsed Japanese rows;
every English key exists in the Japanese CSV (16470, 21101, 23480, 26670 …). Rows without a
translation keep their Japanese text — in particular the 0 ms header row, which has no English
counterpart, so the first subtitle before 16.47 s is still Japanese.

**Not verified this pass.** No full live performance was run with English subtitles on screen;
the line swap rests on the timestamp-key check above.

## 2026-11-28 — Support Gacha Phase 9: support draw presentation; verified in Play mode

**Panel.** The new **Support Gacha** tab after **Shows** is a transparent backdrop with a left
catalog (568 `support_card_data` rows, 2-column grid, 40/page, search over the whole catalog)
and a right detail/lineup/transport column. The lineup is explicit — Add/Remove last/Clear up to
11 cards, then Play 1 / Play 10 / Play 11. Nothing is drawn at random and no currency, account
or pity state is read. Missing art keeps the card in the grid with a `MISSING` badge and a
Download action, and Play refuses a lineup that contains an unavailable card. A sky toggle
switches the authored SFX only.

**Sequence.** `SupportGachaSequence` builds the cut order from the authored names
`gac_spt_start_001{0}`, `gac_spt_page{0}_{1}_001{2}`, `gac_spt_result_{0:000}{1}`, where the
last digit is `0` for one/ten and `1` for eleven and `_001`/`_011` selects
`gacha_support_card00`/`card02`. Page rarity is the highest card on that page and the page
prefab stays the authored `page_r`; `SupportGachaSfx` holds the native cue names
(start 030/046, R 033, SR 034, SSR 035/036, flash 038/039/040/041, close 032).

**Stage.** `SupportGachaStage` instantiates the base, album, curtain, ten page locators and the
`photo` prefab through `GachaPrefabTrack`, parents the pages onto the album's
`Root/page01`–`page10`, binds each card texture onto its page mesh, samples the external camera
clips, plays the authored SFX through `GachaAudioTrack`, and keeps only the active cut root
visible. It snapshots the camera through `PhotoSession`, disables `CameraOrbit`, hides the
loaded character, and restores all of it on Stop or tab exit.

**Validation (read-only, installed data).** 568 support cards (147 R / 102 SR / 319 SSR) with
full art, thumb and small art all installed (568/568 each). 22 support cut-ins — `start` 2,
`page1`/`page2` 16, `result` 4 — all installed with complete dependency closures (0 missing).
24 environment prefabs (12 under `gacha_support_card00`, 12 under `card02`), all installed.
6 support camera clips, 15 prop clips, 4 flash assets, 4 flash actions and 4 UI effects indexed;
`sound/s/snd_sfx_gacha_000.acb` installed (4,514,848 bytes). `gacha_data` holds 678 support-type
rows (types 2/3/5/10/12/13/14/15) with 120,453 `gacha_available` entries.

**Tests.** Both assemblies compile with exit code 0 offline. `SupportGachaTests` is 8/8 (authored cut
names for 1/10/11, page rarity, SFX by rarity and sky, missing-art rejection). `GalleryTests`
20/20, `PhotoTests` 11/11, `HomeTests` 6/6, `StoryPagingTests` 2/2, `StoryScenarioTests` 1/1,
`StoryStillTests` 4/4 and `StoryVoiceCatalogTests` 4/4 remain green. Unity's own import also
compiled `umamusume.dll` and `UmaViewer.Fidelity.Editor.Tests.dll` after the final edit; both
contain the new `SupportGachaStage`/`SupportGachaPanel`/`SupportGachaTests` types. The offline
harness under `Temp/compilecheck` was removed when the editor cleared `Temp`, so the pure suite
was last executed just before the final two-line cleanup.

**Limits.** Page and album textures are ASTC/format 10 and the offline UnityPy decoder returns
no image for them, so card-art orientation, the authored page stack offsets and the camera
framing are inferred from the prefab transforms rather than seen. The exact native easing
curves are not reproduced: cuts play at authored length with linear transport. The support
nameplate textures exist only for a handful of cards, so the stage does not draw a nameplate.
The normal-sky start cue `snd_sfx_gacha_030` is a compound cue whose parts use different PCM
formats; the dry mixer refuses to resample (`GachaAcbCueSheet.Mix` fails closed), so that cue
is silent and reported as a warning. The night start cue `snd_sfx_gacha_046` plays. The other
three warnings are the shared ACB notes: release envelopes, ACF bus sends/DSP and ACF category
mixing are not emulated.

**Play mode (2026-11-28, Unity 2022.3.62f3).** Clicking the **Support Gacha** tab in the
top bar activates the panel (stage object on, 60 page sprites / 1 selection sprite loaded), and
Play 1/10/11 run to completion: 3 cuts / 4.98 s, 4 cuts / 5.75 s and 5 cuts / 7.35 s
(Start, Page1, Page2, More, Result). An eleven-card draw binds all 11 results and textures both
renderers of `pfb_env_gacha_support_card02_photo` in the Result cut, so the 11th card reaches
the photo locator. Replay restarts from the beginning; Pause holds `t=0.000` across 2 s of real
time and Resume continues (2.793/7.35); Loop wraps into a second cycle (3.63/7.35). Toggling
the sky changes only the SFX: the camera position, FOV and warning set are identical before and
after, and a night play reports three warnings. Stop restores the camera to
`(0, 1, 3)` / FOV 40, re-enables `CameraOrbit`, drops the request and labels the transport
`Stopped.`. With Special Week (1001, outfit `00`) loaded, starting a presentation hides its
container (`uma=False`), disables `CameraOrbit` and moves the camera to the first authored cut
(`(0, 1.35, -1.59)` / FOV 77.3), and Stop restores it. Clicking another top-bar tab
(**Characters**) fires `OnDisable`, which stops the stage, restores the character, camera
`(0, 1, 3)` / FOV 40 and `CameraOrbit`, and clears the gallery loader (60 page sprites / 1
selection sprite / 60-entry cache → 0/0/0).

## 2026-11-28 — Home Phase 8: home talk browser; lipsync playback and Play-mode unverified

**Stage.** `HomeStage` builds the authored base home from the four `home10001` environment
prefabs, the camera layout (`home/camera/home_camera_layout10001`) and the character layout
(`home/character/home_character_layout10001`). It disables every prefab camera and the orbit
controller, snapshots the viewer camera through `PhotoSession`, and places up to three talk
characters on the stand locators named by `HomeTalkCatalog.StandName`. The camera is the
locator's `cm` child at the vcam's authored FOV 50; the named locator is the aim target. Leaving
the tab restores the camera/settings, unloads the characters and releases the environment
bundles.

**Panel.** The new **Home** tab after **Scenes** is a transparent backdrop with a left index and
a right detail pane. The index pages all 1,459 `home_story_trigger` rows at 100/page and searches
the whole catalog; the detail pane reads the `home/data` timeline through the new generic
`StoryTimelineReader.ReadAsset`, shows its text clips, plays each voiced cue from
`sound/c/snd_voi_story_{event}_{num}_{storyId}.awb`, and cycles every authored camera locator.
`StoryVoiceCatalog` now accepts the compound home sheet. Missing timeline, lipsync and voice
assets stay in the index with a badge and an explicit Download action.

**Validation (read-only, installed data).** 1,459 triggers, 613 distinct story ids, 12 `pos_id`
values and event types 0–2 / nums 1–3. All 1,459 root timelines are installed (3,541
`home/data` assets total), all 1,459 ACB and 1,459 AWB voice banks are indexed, and 1,458 of
1,459 lipsync assets are installed — `home/00000/01/home_00000_01_2008001` is absent from the
install and therefore shows the download badge. The camera layout has 33 named objects, the
character layout 54; every trigger camera and every stand for its up-to-three characters exists
(0 missing). The `cm` child sits about 15.8 m behind its locator, and the vcam lens is FOV 50.

**Tests.** Both assemblies compile with exit code 0. `HomeTests` is 6/6 (authored path formats,
camera/stand names, trigger mapping and availability, invalid/absent columns, paging/search,
compound voice sheet). `GalleryTests` 20/20, `PhotoTests` 11/11, `StoryVoiceCatalogTests` 4/4,
`StoryStillTests` 4/4, `StoryPagingTests` 2/2 and `StoryScenarioTests` 1/1 remain green.

**Limits.** The home lipsync `LSP ` container (four `LSD ` sections) is not decoded; it is an
availability badge only, so mouths do not move with the voice. The IDA MCP session on
`GameAssembly_dump.dll` timed out on decompile/bytes calls, so the exact track/morph mapping is
still unknown. The stage also does not play the timeline's character-motion or authored
camera-move tracks: characters stand on their locators and the camera comes from `pos_id` or
manual cycling. Unity MCP is disconnected (`ERA_NEGOTIATION_FAILED`), so the stage composition,
camera framing, character placement, voice playback and camera restoration have not been
observed in Play mode. No commit was made.

## 2026-11-28 — Gallery Phase 7: card cut-in browser; Play-mode unverified

**Stage.** `GachaPreviewRequest.SingleCutIn` / `GachaPreviewSequence` now describe one card
reveal only: SSR uses `crd{cardId:D6}_001`, R/SR use the shared reveal, and the entry frame is
the native 6 for R/SR or 0 for SSR. There is no introduction, gate cut, common reveal or result
cut. `GachaReplaySession` keeps its existing timeline, camera, character, audio and presentation
runtime; `CutInOnly` skips the gate layout and stage variants, tolerates missing nameplate/
comment overlays and omits the gacha-scene BGM. `CutInStage` hosts that session, hides only the
viewer chrome via `GachaUiVisibilityLease`, and leaves a small transport (Pause, Replay, Loop,
Stop) on the canvas. Loop restarts only after the cut and every retained audio tail finish.
`CutInPlayback` isolates eligibility and loop/state rules as pure functions.

**Gallery.** `GalleryCatalog.BuildCutIns` maps card names, titles, icons and reveal timelines into
the existing **Gallery → Cut-ins** sub-tab. Cards with no resolvable reveal or missing required
assets stay in the grid with an explicit Playback/Missing reason; Play is disabled for them.
The detail pane replaces art download/page controls with Play cut-in and Loop, and stopping the
stage restores the prior camera, character and viewer UI.

**Validation (read-only, installed data).** 276 `card_data` rows: 252 SSR, 13 SR, 9 R and 2
rarity 0 with no native reveal rule. All 274 reveal timelines are present locally, all 274
timeline dependency closures are local, all 274 character icons are local, and a direct
body/head/cloth model check resolves all 274 per-card outfits. The gacha course background
required by the cut-in stage is local. The 2 rarity-0 rows remain as unavailable catalog items.

**Tests and limits.** Both assemblies compile with exit code 0. `GalleryTests` is 20/20 with new
cut-in mapping, availability and loop cases; `PhotoTests` 11/11 and Story tests 11/11 remain
green. The two new `GachaPreviewSequenceTests` cases pass; one pre-existing effect-condition
test still fails offline because the .NET Framework TestRunner cannot load Unity's `netstandard
2.1` facade for that game type, and no extra search path fixes it (the 2.1 ref assembly is
reference-only and the .NET 6 runtime facade breaks NUnit's constraints). Unity MCP is
disconnected, so the actual cut camera, voice/timeline presentation, loop timing, UI hiding and
camera/character restoration have not been observed at runtime. No commit was made.

## 2026-11-28 — Photo Phase 6: composed PNG capture; editor UI unverified

**Panel.** The new **Photo** top-level tab (after **Pose**) has Subject, Pose, Face, Camera and
Output sections. Subject searches the 175 viewer characters and lists each character's exact
`bdy{id}_{ss}/pfb_bdy{id}_{ss}` outfit bodies (458 across the install), using the dress name
when `CostumeEntry.CharaId`/`BodyTypeSub` match. Pose lists only that character's loop body
motions (`IsPoseMotion`: `3d/motion/.../chr{id}_..._loop`, excluding mirror/e/s/pose/sl/cam/
facial/mini/prop variants); all 175 characters have their own poses, so the list is their 9–20
motions rather than all 4,728. Face lists the loaded character's `FaceEmotionKey` presets
except `Base` and adds a Neutral reset. Camera has six presets (Full body, Portrait, Close-up,
Profile, From above, From below); Profile uses yaw 90° for a side view. Output has the three
standard sizes, a custom size clamped to 64..7680 per dimension, a transparent toggle, Scene /
solid-color / transparent backgrounds, four swatches and Save PNG.

**Session.** `PhotoSession` snapshots the orbit camera transform, FOV, clear flags, background,
culling mask and target texture, plus the `UISettingsCamera` mode/FOV/distance/height/target/
rotation and animation-camera toggle. Entering the tab disables the animation camera and
leaving restores everything. Presets write both the camera transform and the orbit sliders so
the orbit controller does not snap the camera back on its next frame. The Photo root is a
transparent, non-raycast `Image`: the live viewport stays visible and orbitable, and only the
left panel and header intercept clicks.

**Capture.** Save reuses `Screenshot.GrabFrame` (which excludes the UI layer and restores the
camera's culling/clear state) and writes `uma_yyyyMMdd_HHmmss_{w}x{h}.png` under
`persistentDataPath/photos`, with `_2`, `_3`… on same-second collisions. A solid-color
background is always saved opaque; Scene and Transparent backgrounds carry alpha only when the
transparent toggle is on. The first pass had a real bug here: the toggle alone decided alpha,
so a solid-color selection produced a transparent PNG. `PhotoCatalog.CaptureAlpha` now owns
that rule and is tested.

**Validation and tests (offline).** Read-only checks against the installed meta found 175
characters with body prefabs, 458 exact outfit bodies, 4,728 loop body motions with
character-specific poses for all 175, and 124 `face_type_data` labels. `PhotoTests` is 11/11
(sizes, clamping/parsing, file names, exact costume parsing, pose filter/asset preference/
labels, capture alpha, camera preset bounds and Profile yaw); `GalleryTests` 17/17,
`StoryPagingTests` 2/2, `StoryScenarioTests` 1/1, `StoryStillTests` 4/4 and
`StoryVoiceCatalogTests` 4/4 still pass. Both assemblies compile with exit code 0.

**Open.** Unity MCP is disconnected, so the tab placement, transparent viewport, subject/outfit
reload, per-character pose list, face presets, camera presets, capture alpha, saved file and
camera/settings restoration have not been seen at runtime. There is no pose search or paging;
the list is short only because it is scoped to the subject. Face presets rely on the character's
loaded emotion keys, and a custom size outside the slider/UI expectations is clamped, not
rejected. The pose reset chooses the first catalog idle motion rather than the subject's own
idle. No commit was made.

## Historical — 2026-11-28 Story Phase 5 implementation notes (still rendering superseded above)

**Stills.** `StoryTimelineReader` now follows `StillTrack.ClipList` and appends `StoryStill`
clips with absolute frames (block offsets), a hide flag, and the packed set/page
(`StoryStillGroupId = stillId*10 + pageId`; a clip with `StoryStillId = -1` names the set through
the group). Disabled tracks and `IsEnableClip = 0` clips are skipped. `StoryTimeline.StillAt`
returns the last event at or before a frame and null after an `IsVisible = 0` hide. `StoryPanel`
selects the active still in a right-hand pane and updates it when a transcript line is selected;
its shared `Texture2D` loader now reports that the GameObject still prefab has no 2D preview
renderer. The page's order-0 asset is selected; later orders are layers of the same page and are
not composited. No bundle is downloaded implicitly.

**Voice.** `StoryVoicePlayer` resolves `sound/c/snd_voi_story_{sheet:09}.awb` from the clip's
`VoiceSheetId` (falling back to the story id), opens the external AWB directly, and selects the
wave whose `WaveId` equals `CueId`. Story ACBs are ~9 KB cue sheets with no usable embedded
waveform, so the AWB is the playable file. The panel gives each voiced line a ▶ button, a
**Play all** coroutine that waits out each clip, and a **Download voice** button when the bank is
indexed but not installed. File existence is checked through `entry.Path`, never `FilePath`, so a
missing bank is a badge and an explicit download, not an implicit one.

**Validation (read-only, installed data).** 300 timelines loaded: 179 still clips (109 visible,
70 hidden) over 53 distinct sets; all 179 derived page-0 asset names exist in the meta, every
`(still_id, page_id)` has a `story_still` row, and no referenced page is absent from the master.
150 timelines: 122 voice banks referenced, 9,724 voiced lines in the wider 300-timeline pass
over 272 banks, every bank present in the meta. Only 8 of the 122 sampled banks are actually
installed; all 8 contain every referenced cue as a wave id (0 mismatches, highest cue 156).

**Tests.** `StoryStillTests` 4/4 and `StoryVoiceCatalogTests` 4/4 run offline, and the earlier
`StoryPagingTests` 2/2 and `StoryScenarioTests` 1/1 still pass; `GalleryTests` is 17/17 after
`StillAssetName` was extracted from `BuildStills`. Both assemblies compile with no errors or
warnings.

**Open.** Unity MCP is disconnected, so the still pane, voice buttons and Play all have not been
seen or heard at runtime; the IDA session list is empty, so `GetVisibleStoryStillId` semantics
remain inferred from real clips rather than decompiled. Play all has no lipsync or camera
switching, and the transcript scroll follows only the line highlight, not the audio clock.

## 2026-11-28 — Story Phase 4: 13,659 scenario rows and 100-row paging

**Scenario** is `single_mode_story_data WHERE gallery_flag = 1`: 13,659 rows, 13,654 distinct
story ids, 323 `gallery_list_id` lists (1..90013) and 790 `gallery_gruop_id` groups. The title
joins `text_data` category 181 by `story_id`; all 13,659 rows join. Category 6 is the character
name and category 4 the card name; the subtitle is "Scenario · List {list_id}" plus those names
when present. Rows sort by `gallery_list_id, gallery_sort, id`. All 13,654 distinct scenario
timelines exist in the meta (`story/data/{id/1e7:02}/{(id/1000)%10000:04}/storytimeline_{id:09}`),
including the single `40/0000` row 400000046. `gallery_main_scenario` is 0 on every flagged row,
so it is not a filter; `event_category` is 2 (6,033 rows) or 3 (7,626).

**Paging** replaces the 400-row cap: `StoryPaging` computes 100-row pages, the panel shows
Prev/Next and `Page n/m`, and search filters the whole category before paging and resets to page
1. 13,659 rows are 137 pages; the last has 59. The pure tests pass: `StoryPagingTests` 2/2 and
`StoryScenarioTests` 1/1. The panel-level test in `StoryTests` cannot run in the offline runner
because that class references editor-only Unity UI types (the runner reports "type not found");
it remains an editor/Play-mode check. The Scenario mode button and pager have not been seen at
runtime (Unity MCP disconnected).

## 2026-11-28 — Gallery Phase 3: 169 comic strips and 718 gacha banners

**Comics** enumerate `outgame/comic/tex_comic_*` from the asset list: 228 full pages, 227
`tex_comic_thumb_*` thumbs and the `tex_comic_0000_00` placeholder (dropped). That leaves 169
strips / 227 pages, grouped by `tex_comic_{id}` and ordered by page suffix; strip 1030 has
pages 1, 2 and 51. Every page has a thumb. The grid loads the thumb, the detail pages load the
full page.

**Banners** read `gacha_data` (718 rows) and join `gachaselect/{id}/img_bnr_gacha_{id}` /
`img_logo_gacha_{id}`. 682 rows have both assets; 36 rows (50074..50244, mostly type-14 event
gachas) have neither and are kept with the raw asset paths in the detail pane, so the grid
marks them missing and the Download button can try the path. The dates are read as 64-bit; 38
end dates exceed `int.MaxValue` (max 2524629600), so a 32-bit read would have thrown.

Both assemblies compile with 0 errors/0 warnings; `GalleryTests` is 17/17, adding comic
grouping/page suffixes, banner join/logo fallback/unmatched paths and the in-memory
`gacha_data` query with the 64-bit end date. Editor/Play-mode verification is still deferred
(Unity MCP disconnected): the Comics and Banners sub-tabs have not been seen at runtime.

## Historical — 2026-11-28 Gallery Phase 2 snapshot (page/layer semantics superseded above)

**Cards** now populate from `card_data` via `ReadGachaReplayRows` (text categories 4/5): 276
cards, 274 `gacha_thumb_*` thumbs, 162 `chara_stand_*` full arts and a `chr_icon_*` fallback for
the 114 cards without stand art. The two special cards 9100101/9101101 have neither thumb nor
stand; both fall back to their character icon (verified for chara 1001/1011). The detail pane
orders the available art first, so a missing stand never hides an available thumb.

**Stills** have 175 ordered `order_id` prefab-layer rows across 133 sets and 140 distinct
`page_id`s. Gallery now groups by set and page, retaining the ordered layer names
`story/still/{id/1e7:00}/{(id/1000)%10000:0000}/{id:09}/still_{id:09}_{page*10+order:00}`.
The 174 indexed layer files are local; set `20203133` has one layer absent from the asset index and
remains visible with fallback title "Still 20203133". 132 of the 133 still IDs join a story title
through `StoryCatalog`; the orphan does not.

Both assemblies compile with 0 errors/0 warnings; `GalleryTests` is 13/13, including the new card
mapping/fallback, still grouping/paths and the in-memory `story_still` query. Editor/Play-mode
verification is still deferred (Unity MCP disconnected): the Cards and Stills sub-tabs, the
card-stand/full-image loading and the still paging have not been seen at runtime.

## 2026-11-28 — Gallery Phase 1: shell and 568 support cards; editor UI unverified

The new **Gallery** top-level tab (after **Shows**) has six sub-tabs: Cards, Support, Stills,
Comics, Banners, Cut-ins. Phase 1 populates **Support** only: `GalleryDatabase` reads
`support_card_data` and joins `text_data` categories 76/77/78/88, `GalleryCatalog` maps each row
to an item with the full/thumb/small asset names, and `GalleryPanel` adds search, a 60-per-page
grid, a detail pane with the full art and metadata, missing-asset badges, and Download /
Download page actions. The installed meta has 568/568 `tex_support_card_*`, 568/568
`support_card_s_*` and 568/568 `support_thumb_*` for the 568 card rows (a 569th thumb belongs to
id 0). Both assemblies compile with 0 errors/0 warnings; the 9 `GalleryTests` pass offline
(the database tests use an in-memory master). The tests run on the 64-bit .NET Framework CLR:
Unity's bundled `mono.exe` is x86 and cannot load the project's x64 `sqlite3.dll`, which was the
only reason the two DB tests initially failed.

The other five sub-tabs are placeholders until Phases 2, 3 and 7. The panel has not been seen
in the editor — Unity MCP is disconnected — so the tab placement, layout, thumb/full loading
and download actions are unverified at runtime. The support card art is loaded from local
bundles only; a missing bundle is a badge, and Download is the explicit fetch.

## 2026-11-28 — Movies: 485 USM movies read and extracted; playback is impossible in-engine

**Movies** now has a tab and a library. All 485 `movie/m/**.usm` entries in the installed meta
were force-downloaded; every payload is on disk under `Persistent/dat/<hash[0:2]>/<hash>`
(6.49 GB). `MovieCatalog` groups them by the third path segment — race 210, story event 116,
live 52, gacha 50, single mode 30, main story 13, announce 6, wipe 4, heroes 2, tutorial 2 —
and `MoviePanel` adds a search box, category filters, a details pane (codec, size, fps, frames,
duration, audio) and **Extract video / Extract alpha / Open folder** buttons. Extraction writes
only to `persistentDataPath/movies`.

`UsmReader` parses the container itself: the CRID block, `@UTF` tables (tolerant of the 0x00/0x30
columns `CriWareFormats.UtfTable` rejects), the 24-byte chunk sub-header and the 32-byte body
padding. It was validated against every installed movie: all 485 parse with track counts, codecs,
dimensions, frame counts, frame rates, alpha flags and audio fields identical to an independent
Python table dump (0 mismatches). Extraction was checked on real files: `@SFV`/`@ALP` body totals
equal the written sizes exactly (2,488,512 / 2,257,696 bytes for `mov_heroes_op_01_01`), the VP9
IVF carries the same 489 frame records as the container (the file's own DKIF header declares
490), and the streams start with a valid AUD NAL / MPEG-2 sequence header. The two title movies
under `StreamingAssets` also parse (CRI H.264 720x1600@24 and 1920x1088@24, no audio); the old
"encrypted payload" note was wrong — ffmpeg rejects them because of the codec, not encryption.

**Playback is not implemented and cannot be**: the shipped streams are MPEG-2 (208 movies),
CRI's private H.264 profile (215) and VP9-in-IVF (62), and Unity's `VideoPlayer` decodes none of
them; there is no MP4/WebM muxer or software decoder in-process, and the H.264 carries no IDR
frame. So the tab is an inspector plus an extractor, not a player. Extracted files still need an
external decoder, and even then: CRI H.264 is rejected by standard decoders, VP9 yields only the
first keyframe interval (later frames are truncated), and MPEG-2 needs a raw-video demuxer
(`ffmpeg -f mpegvideo`). Audio (ADX 313 tracks, HCA 152) is neither decoded nor played. 248
movies carry a second alpha-plane video track, extractable via "Extract alpha". The panel has not
been seen in the editor — Unity MCP is disconnected — and the 9 `MovieTests` run green outside
it; the UI layout and the `Movie` tab wiring are unverified at runtime.

## 2026-11-27 — Jukebox, Story and Scenes added; live per-frame waste removed

Three new tabs exist in source. **Jukebox** reads the authored jukebox tables through
`JukeboxCatalog` and streams a cue from the viewer's own AWB/ACB banks with `JukeboxPlayer`
(`UmaWaveStream` decodes on demand, so a song is never materialised as a float array); the panel
is injected after Shows. The catalog query was run against the installed master: 197 songs, 197
distinct `music_id`, 1 hidden, 0 missing titles and 0 duplicate `text_data` rows. Every authored
cue sheet was then resolved against the installed meta bank list: 195 of 197 have their
full-length bank, and 2 (`CS1049`, `CS1055`) ship only the short bank, which `Play` now uses with
a status note instead of failing. **Story** builds an episode catalog (`StoryCatalog`), reads each
episode's timeline with the internal `NativeFlareBundleReader` (`StoryTimelineReader`) and shows a
transcript reader. The reader was verified against four real installed bundles — main `020001011`
48 lines, character `041001001` 59, event `090001001` 55, extra `100000001` 11 — through a
standalone Mono probe. Main-story scope is `story_type_N == 1` only; movie/race/other parts have
no timeline and are excluded. Story voice playback is not implemented. **Scenes** is the authored
tab rather than a new one: its list loaded through `Builder.LoadProp`, which unloads every bundle
and therefore breaks the character being viewed, and its Unload button called `UnloadProp`, which
destroys the GameObject but leaks the bundle. Scenes now load through `LoadSceneProp` (never calls
`UnloadAllBundle`) and the authored button is rewired to `UnloadSceneProp`, which releases the
prop's bundle. `SceneCatalog` was checked against the real installed meta keys: 8,197
`3d/env%`/`cutt/%` entries yield 3,001 scenes with 0 duplicates, 0 non-scene entries and 0
unsorted rows.

**Movies** was completed on 2026-11-28; see that entry. The note that stood here was wrong on two
counts: 485 `.usm` movies do ship in this install (as extensionless hashed payloads under
`Persistent/dat`, not as Unity bundles), and they are plain CRI streams — ffmpeg rejects them
because of the codec, not encryption.

Live per-frame cost was attacked where the waste is provable from the code, not from a profile.
`LiveNativeColorCurves.Update` now compares the authored curves (reference, then key content,
allocation-free) and skips the 768 `AnimationCurve.Evaluate` calls plus three texture uploads per
camera per frame while the current key holds — the evaluator republishes the same curve objects
and does not interpolate them, so this is the common case. `UnityLensFlareController` caches its
two `HasProperty` lookups per material instance instead of re-resolving them for every flare every
frame. `LiveViewerUI.FixedUpdate` snaps the playback bar once and stops writing
`anchoredPosition` (the lerp never reached its target, so the canvas was dirtied every physics
frame forever). `UISettingsSound.UpdateTrack` — main scene, not LiveScene — now early-outs when
the panel is inactive and only rewrites TMP/`Text`/`Slider` on change. `DebugOverlay` gained
smoothed frame ms, a 1 s peak and `ProfilerRecorder` "GC Allocated In Frame" so the next round
can be measured instead of guessed. Unity is disconnected, so none of this has been measured in
Play mode and no FPS claim is made; `umamusume.dll` and the EditMode test assembly both compile
with 0 errors, and the new suites (Jukebox, Story, Scene) have not been executed.

## 2026-11-27 — gacha selector reworked to the live-tab layout; theme applied

`GachaReplayPanel` no longer draws a full-page hand-built form. It now matches the Live tab:
card rows fill the scene's own `Gacha List` sidebar scroll (one row per character group, with a
docked search and status line), and clicking a row opens `Gacha select`, a stripped copy of the
live-select modal with title bar, close button, selection info, ten character slots, a
Draws 1/10 toggle, an Intro toggle, a status line and Play. All gacha surfaces (selector, modal,
replay HUD, results overlay) share `GachaViewerTheme`, which loads the live playback UI's own
sprites from `Resources/UI/Common` and falls back to the selector surface if one is missing.
All panel destroys are edit-mode safe. `Initialize` no longer requires the Canvas/UI root
(the visibility lease still checks it at bind time). Focused suites: GachaReplayUiTests +
CharacterSelectorSearchTests 63/63; full EditMode assembly has 0 failures in any class touching
the changed files (remaining failures are the pre-existing UMA_NATIVE_SHADER_BUNDLE /
UMA_NATIVE_PERSISTENT environment gates). A real single/ten replay of the new selector and modal
in Play mode is still not run — no runtime acceptance is claimed.

## 2026-11-24 — normal gacha result UI implemented in source; execution/replay verification open

Implemented `GachaResultOverlay` and integrated it into `GachaReplayHud`: the native
`gac_chr_result_001` completion cut and terminal completion now present every explicit preview result
before returning to the selector. Single draws use one card; ten draws use a responsive ordered grid with
card thumbnail, character, card title, authored rarity and card ID. Missing thumbnails retain the existing
costume-icon fallback. Continue hides the results and performs the normal HUD return. No account, RNG,
purchase, retry, stamp-sheet or support-card result flow was added.

Focused `GachaReplayUiTests` cover ten-result ordering/content, single-result terminal gating, Continue,
the no-result legacy return, and responsive columns. Unity recompiled `umamusume.dll` and
`UmaViewer.Fidelity.Editor.Tests.dll` after these changes with no remaining compiler errors in Editor.log.
The focused tests are compiled but **not executed**; no actual single/ten replay, thumbnail readback,
native-layout comparison or runtime acceptance is claimed. Those runs remain open.

## 2026-11-22 — current handoff: shader receipt, live1037 port and all-live sweep remain open

Consolidated findings, model attribution and the full pushed-change inventory are in
`docs/SESSION_FINDINGS_20261122.md`. Earlier findings are attributed to Claude Opus 5.5 and GPT-6-Astra;
newer documentation uses the corrected session label `kimi-k3.1-pro` (`k3.1-pro`), not `qwen-4-max`.
Commit `1710afb` is pushed to `origin/broken`; this does not promote any unverified runtime result.

1. **Live1025 / X4571:** the per-shader varyings fix is applied to 86 effect shaders plus the common include
   (maximum seven interpolators vs the D3D11 limit16), but Unity's own per-shader compile result is not yet
   confirmed. The first guarded check lost its MCP session while awaiting the result and must be reconciled
   before any repeat. The editor was last observed in Play; the check requires idle EditMode and must not
   interrupt a user preview. Use a read-only query of imported shaders, not another blanket ForceUpdate;
   `failed=0` must come from `ShaderUtil.ShaderHasError`/`GetShaderMessages`, not merely a quiet Editor.log.
2. **Live1037 / `Gallop.BgLiveWave`:** approximately40% decoded, no production port yet. The running game
   confirmed property68=`_AppTime`,105=`_IsWorldWave`,106=`_WaveDir`,107=`_WaveFreq`,108=`_WaveSpeed`,
   109=`_WaveSize`. October `Initialize`/`OnDestroy` decode shows renderer/material ownership and the
   GameObject-name hash used against timeline `TimelineNameHash`. Authored channel `WaveObject=96` carries
   `IsWorldDir`/`WaveDir`/`WaveFreq`/`WaveSpeed`/`WaveSize` and routes through
   `StageController.AlterUpdate_WaveObject`→`UpdateParam`. `UpdateParam`, Distortion `AlterUpdate`,
   `TextureScroll.Update` and caller details still need decoding, followed by implementation, tests and an
   actual live1037 run. The post-push `native_body_disasm.py` helper is only a decode aid.
3. **Live1082 / BoxCollider negative scale:** the scale belongs to authored
   `pfb_env_live10128_blinklight_drone/drone_00N_base` data. Do not alter/clamp it or suppress the warning to
   obtain a green run. Native admission/physics compatibility remains to be established; the sweep currently
   treats the runtime diagnostic as a failed contract.
4. **Pilot/full catalog:** sweep tooling and17offline tests exist, but the pilot is incomplete and all62
   locally runnable lives have not been run. Existing observations are1004transport fault,1025X4571,
   1037missing wave script and1082negative-scale warning. Rerun the pilot, then the full sequential guarded
   sweep with startup-through-teardown diagnostics; retain every unrun/blocked case and compare later runs by
   predicate, not impressions.
5. **Other gates:** measure a real installed facial/ear/tail DrivenKey clip before replacing its legacy-flipped
   sampling route; run natural full-duration system-text playback; run ten-gacha with the verified underlay
   fix; implement/measure `BackGround2DList` orthographic and split/wide composition; resolve36compiler
   warnings without suppression; keep README/status documentation synchronized with actual receipts.

## 2026-11-20 — gacha dark-blue underlay fixed; 2D background composition still open

Fixed and verified (details in `CLAUDE.md`): the gacha no longer shows Unity's sky/ground horizon. The owned
camera clears to the engine-default #314D79 (measured exactly in the rendered underlay across a full actual
replay, 0 warnings/errors) and consumes per-cut `CameraBackGroundKeys`, including Sakura Laurel 107602's
black override. All 604 gacha tests pass with 0 skips when native data is supplied.

Still open: `BackGround2DList` / orthographic-size background composition (crd108101_001) and native
split/wide-view composition. Ten-gacha replay not yet run with this fix.

## 2026-11-19 — nonlegacy body motion and borrowed material reads cleared; remaining gates

Cleared with measured evidence (details and provenance in `CLAUDE.md`):
- **Nonlegacy EVENT/system-text body clips** previously sampled 0 of 27 bones through legacy conversion. Production
  `SampleSystem` now evaluates original clips through Playables per the October contract and matches Unity's direct
  sampler exactly on the installed clip (error 0, 25 bones). Focused suite 45/45 root Passed. Ordinary live
  regression passes with 0 warnings/errors.
- **Borrowed material property reads** no longer touch imported sources; installed `borrowedUnchanged=true`, 74/74.

Still open:
- Facial/ear/tail DrivenKey rig still samples through a legacy-flipped clone
  (`LiveNativeSystemTextResources.SamplingClip`). Measure a real installed DrivenKey clip before changing it.
- The playable body adapter evaluates at the accepted sample boundary with Manual scheduling; native uses GameTime.
  Equal for deterministic sampling; natural full-duration system-text playback through an authored
  system-text live is not yet run.
- Washlight: ported and wired (see `CLAUDE.md` reconciliation). Native motion parity of the beams is **unmeasured**.
  That is a fidelity gap, not a missing port as `UMAVIEWER_UNPORTED.md` claims.
- Unchanged from below: full-duration/catalog/pixel, custom/recommended casts, gacha 12 warnings and ten-gacha,
  36 compiler warnings.

## 2026-11-17 — measured PMX state-restoration failure cleared

Actual installed preview export run03 now passes natural play/pause/resume/clip-switch, real PMX readback
and post-export playback with0warnings/errors. Physics, eye tracking, FaceOverride, poses/active flags,
Animator clocks, facial weights and original mesh IDs/counts are preserved. Output remains
5,735,445bytes/13,968vertices/437bones/8parts/79,944indices/240morphs. Post-export14of28independently bound
transforms move.22focused Unity tests passed/rootPassed/no skips, including failure-path restoration.
Receipt: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/preview-export-actual-20261117-03/`.
Earlier statements that export necessarily leaves physics disabled describe the retained failing revision.

Broader export visual fidelity, model reload/variant coverage, full catalog and gacha issues remain open.
Nonlegacy native override-motion/source-material reads and36compiler warnings are still pending. No
full-project completion or pixel-equivalence claim follows from this one successful installed export.

## 2026-11-17 — repeated crowd source FileNotFoundException fixed for normal Play

Earlier run08 needed temporary crowd environment paths and therefore did not fix the user's next ordinary
Play. Persistent viewer-owned registration now binds this installation to the already verified native
source pair, independently of Config and temporary environment setup. Actual no-override run10 passed
18actor ordinary startup/playback,0warnings/errors through teardown,99Game frames with one listener,
6Chest-pose samples over0..2.549333s with actual motion, and protected input/scene restoration. No claim
of full-duration/all-scene/native-pixel equivalence. A game binary update invalidates registration;
use `Uma/Register Native Crowd Sources` with its matching decoded pair. Missing/unsupported data is never
replaced by a fabricated palette.

Current source registration tests30/30pass/rootPassed/no skips; full compiler917sources/0errors/36warnings
with intact input hashes/mtimes/membership. Receipts:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/live-registered-crowd-20261117-10/`,
`crowd-registration-actual-20261117-01/`, `crowd-registration-engine-20261117-01/`;
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-crowd-registration-2026-11-17-02/result.json`.
The earlier transport-failed09and compile harness sharing failure remain retained.

Remaining work below still applies: PMX physics/state/temporary resources, nonlegacy override-motion
sampling, source material property reads, custom/recommended/full catalog/playback, local gacha UI/audio/
fog diagnostics, and36compiler warnings. The repeated crowd FileNotFoundException is no longer an active
blocker for the registered installation.

## 2026-11-17 — ordinary live startup passes; remaining workflow/fidelity gates

Actual guarded ordinary live1004 run08 passed18random-default slots through stage/props/audio startup and
natural playback, with measured Chest rotation changes over7render samples/song0..2.2s.129Game frames
retained exactly one AudioListener; the complete owned diagnostic interval has0warnings/errors including
teardown. Config/native/source/settings fingerprints and process source environment restored, clean
Version2retained. This clears the reported renderer/atlas/listener/pause-startup blockers and subsequent
embedded-stage/crowd/pose/duplicate-prop-bundle failures for this measured run. It does not establish full
song, all-catalog or native pixel parity. Receipt:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/live-startup-actual-20261117-08/`.

This installation lacks plaintext global-metadata.dat. Playback used the existing verified October
GameAssembly/metadata pair through explicit `UMAVIEWER_NATIVE_GAMEASSEMBLY_PATH` and
`UMAVIEWER_NATIVE_METADATA_PATH` process inputs; no hardcoded production path/palette or persistent Config
change. Readable installed sources or an explicit supported pair remain required for crowd scenes.

Still open:
- Full-duration/random/custom/recommended/catalog and native GPU/frame comparison; pause/seek/resize and
  live-to-live transitions beyond the current bounded startup.
- Nonlegacy EVENT/system-text body clips: legacy conversion samples0bones vs27original; ordinary legacy
  live-body diagnostic09 samples39via both paths, so do not conflate these contracts.
- Borrowed material property reads trigger Unity serialized-state additions; move reads to owned clones
  and remeasure. Native file bytes were unchanged but in-memory source equality remains false.
- PMX export writes valid model+23PNG textures but leaves physics disabled; state/temporary-resource
  restoration and reload verification required.
- Local single gacha reaches opener but retains12session warnings (sorting layers, dry audio envelope/
  DSP/category/cue-limit/priority, fog variant). Ten-gacha unrun. No warning suppression permitted.
- Fresh full offline compile after latest crowd/pose/prop edits; latest prior915source compile has36warnings.

Current focused82/82crowd/character and1/1prop-route tests pass; embedded10/10and actual21stage-object
construction also pass. Failed compiler/test/transport/run receipts remain retained. Run07 reached18actors/
44.895977s but lost its complete diagnostic interval; main verified exact guarded recovery separately and
keeps07failed. Run08is the first accepted bounded ordinary startup receipt.

## 2026-11-16 — actual live embedded source blocker repaired in source; engine acceptance open

Ordinary live1004 attempt03 rendered252 Game frames with exactly one listener, no cold-renderer/atlas/
listener failures, and preserved source/native/Config. It still failed startup: the native controller's
`_stageObjects` contains embedded PPtrs without standalone containers. The sole-container witness is
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-real-model-20261115-em4ot9c4/evidence/stage-container-20261116-01/diagnostic-result.json`.
The bounded repair carries catalog/CAB/pathID and resolves the exact imported source via serialized
field/array/component/child/renderer-slot identity; it does not manufacture an AssetPath or pick a name.
Five focused existing-fixture regressions are written; main must run them and the actual stage-source
construction/ordinary startup probes. No installed startup success, complete catalog or native-pixel
parity is claimed. A lost embedded reference with no exact imported structural path remains an error.

Latest measured acceptance, superseding stale pending statements below:
- Lifecycle144/144, followup15/15 and container-path5/5 protected tests passed, root Passed, zero failures/
  skips. Actual live02/03 retained one listener throughout214/252frames and no atlas/listener warnings;
  the outstanding live blocker is embedded-reference resolution, not the earlier listener/atlas failures.
- Actual preview browser run02 passed natural/pause/resume/clip-switch checks:28/0/28/14changed bound
  transforms out of28, normalized deltas0.4122822287/0/0.300318303/0.4212012549, zero warnings/errors,
  Config/native/scene restored. Reload and broader workflows are not certified by this one run.
- Actual PMX export parsed5,735,445bytes/13,968vertices/437bones/8parts/79,944indices/240morphs, with stable
  source mesh/FaceOverride identity, but changed EnablePhysics. Export acceptance FAILED; state restoration
  and temporary-resource ownership are pending. Parsed output alone is insufficient.
- Native sampler integration remains open despite the working manual override-controller27bone result.
  Original direct sampler27 versus legacy/disabled-playable0 are retained failures. Borrowed material
  diagnostic07 shows even HasProperty/GetFloat on the original native material mutates its serialized
  saved-property/keyword arrays; move reads to owned clones and independently remeasure.

Checkpoint and retained failures: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/actual-workflows-20261116-checkpoint.md`.
This source repair's snapshot is `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-stage-embedded-20261116-diq0y725/`;
its single offline compile is targeted at `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-stage-embedded-2026-11-16-01/`.
Protected engine/source checks, actual live/custom/recommended selections, local single/ten gacha,
full current suite/catalog/rendering comparison, remaining36compiler warnings and PMX preservation stay open.

## 2026-11-16 — renderer constructor failure cleared; lifecycle/workflow acceptance remains open

Cold Unity creation independently reproduced `TagToID` in reflection AND character renderer static
initializers. Deferred shader-ID construction fixes both; after domain reload their create/recreate/
dispose/destroy diagnostic has0warnings/errors and unchanged scene/source state. Before/after receipts:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/feature-cold-{before,after}-20261116-01/`.
This is lifecycle verification, not full rendering/startup acceptance. Still required for the reported
log: continuous single AudioListener during scene handoff; actual Common_Atlas request binding; prevent
UI pause dispatch into an uninitialized stage after a startup failure, retaining strict Stage ownership.

The lifecycle repair is now source-frozen and protected focused Unity coverage passes **144/144**, 0
failures/skips, root Passed. The suite covers cold renderer creation plus activation-gated listener handoff
and cancellation, exact EventSystem/listener restoration, pre-unload native preparation, failed Play
admission/teardown, strict stage pause ownership, and Resources atlas known/foreign/duplicate/recursive
request ownership. Source/native/Config hashes and mtimes are unchanged and the original scene is restored.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/lifecycle-focused-engine-20261116-01/`.
The runner's post-job console receipt has0entries; it is not a whole-workflow clean-console result because
Play transitions can clear the captured buffer.

The exact frozen offline compiler covered **915 sources** in five assemblies, 0 errors and 36 warnings
(29 runtime, 7 tests), all12 declared changed C# files, and verified final input integrity:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-live-startup-lifecycle-2026-11-16-01/result.json`.
The guarded live1004 workflow is still pending. The installed motion diagnostic remains separate: legacy
clone/direct sampling observed0 changed bones while the original clip direct sampler changed27; no motion
fix is claimed here. Borrowed material attribution also remains open. A complete workflow clean-console,
frame/pixel parity, and all-live catalog acceptance remain open.

Installed diagnostic03 clears Eye_base_info_R and completes actual actor1001/dress2 initialization
(25renderers,6skinned,10821vertices,18materials,313skeleton transforms, valid disabled Animator,4manga per
eye,4tear owners,4springs,0init issues/logged diagnostics). Whole probe acceptance remains FALSE:
inactive-root manual sampling moved0bones and borrowed source materials changed. Active-root/manual-vs-
direct sampling and precise material attribution remain needed.65native file fingerprints and original
Config/singletons/scene were preserved, and owned objects/bundles/streams cleaned up. These preservation
facts do not establish borrowed materials unchanged. Receipts:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-real-model-20261115-em4ot9c4/evidence/diagnostic-03/`.
Facial full offline compile passed914sources/5assemblies,0errors/**36warnings**;57fixture cases still
await current engine execution. Actual browser playback/export/random/custom/recommended live/gacha,
full current suite/catalog/shader/pixel gates remain open. Fresh Unity readback now shows clean Version2;
the historical dirty-scene blocker is not asserted for this current editor state.

## 2026-11-15 — real installed facial helper failure repaired in source; installed rerun pending

The installed actor1001/dress2 probe actually reached native initialization and failed binding
`Eye_base_info_R`. Complete inactive model transforms are now inventoried before merge and retained by
identity/name/exact authored path, replacing the Position-only facial cache. Duplicate aliases remain
ambiguous; no first-name/scene lookup or late prop/effect adoption was added. Seven existing-fixture
regressions are written (57total), including helper/path/parent identity, foreign/ambiguous rejection,
rollback and borrowed object JSON. They require main-owned Unity execution and an actual installed
load/sample rerun; earlier50case success does not cover this new defect or revision.

A SEPARATE borrowed-source issue is still open: detailed diagnostic02 records changes to six source
materials' saved floats/colors and four invalid-keyword arrays BEFORE Container initialization. No source
Transform/AssetHolder/facial target changes were recorded. This cannot be attributed to this cache fix,
ignored, or claimed as unchanged source. Material/loader/effect code was not edited under this scope.
Diagnostic01 failed external compilation; diagnostic02 then failed on Newtonsoft's Vector3.normalized
self-reference before hierarchy recording/production initialization. Both receipts and the original
actual startup failure remain at
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-real-model-20261115-em4ot9c4/evidence/`.
Main owns the corrected scalar-DTO diagnostic and staged material attribution after source freeze.

Native contract: InitCacheTransform0x52EFA30, includeInactive=true at0x52EFAB9; preserved disassembly in
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-facial-binding-20261115-dnd_k_gk/evidence/native-01/`.
Full compiler receipt is pending. No engine run by this implementation agent. Actual installed model
browser/natural animation, PMX/texture output/readback, all live startup/playback selections, local
single/ten gacha, full suite/catalog/reference rendering and existing36compiler warnings remain open.

## 2026-11-15 — focused direct Unity methods pass; full workflows still unverified

Current repaired native-init/layout111/111and preview-animation20/20cases passed when main directly
invoked their synchronous fixture methods/SetUp/TearDown in an owned additive EditMode scene. Every
case retained its assertions; per-case warning/error capture found none; no skips. Installed layout
witness ran against real resources with unchanged hashes+mtimes. Exact original dirtyVersion2scene
handle/root IDs/dirty flag and source/Config fingerprints were preserved; no scene save/unload/Play.
Receipts: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/`
`native-init-layout-additive-01/` and `preview-animation-cases-additive-01/`.

This supersedes source-only rerun-pending statements for those fixture methods, but is NOT a fresh NUnit
TestRunner rootPassed job or actual installed-browser/live/gacha/export acceptance. Prior96/111failure,
undispatched dirty-scene rerun03 and exact cleanup/one-ULP diagnostic remain retained. Model-local preview
admission demonstrably works with stale UI.LiveTime while external/native owners remain unmodified.

Still required: installed real model/browser/natural animation, actual PMX/texture output/readback and
state preservation, random/custom/recommended live scene startup and playback, local single/ten gacha,
remaining effects/runtime bridges, full suite/catalog/shader/reference comparison. Latest full compiler:
914sources,0errors/**36warnings**. DirtyVersion2still blocks scene-replacing protected Play/general runner;
additive synthetic checks do not waive unsaved-work protection or replace full-workflow measurements.

## 2026-11-15 — measured preview stale-live gate repaired in source; actual playback still pending

Main additive diagnostic02 proves public LoadAnimation silently rejects a preview when UI.LiveTime is
stale true, while the same valid viewer controller/private clip binding moves an actual synthetic bone
0->.25 over.25seconds at speed1 (speed0 holds0). LoadedAnimation still resets progress/speeds after that
rejection. Original dirtyVersion2handle/root IDs/dirty flag and Config/source fingerprints were preserved;
errors[]/console0. Receipt:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/preview-animation-method-diagnostic-02/diagnostic-result.json`.
This diagnoses the stale gate, not every possible fresh-preview animation symptom.

Source now checks target IsLive/NativeLiveParts/ExternalAnimationClock, retains the void API via a bool
TryLoadAnimation, and both browser callbacks publish LoadedAnimation only on accepted binding. No native/
gacha Animator enabling, global LiveTime reset, shared LoadUma or transport rewrite. Missing resources/
controllers/dependencies remain errors, and mini unsupported tracks are rejected without success UI.
20new actual-controller/curve fixture cases compile but await main's additive run; existing native-init/
layout/DB/roster/gacha work stays intact. Full compiler:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-preview-animation-2026-11-15-01/result.json`
passes914sources/five assemblies,0errors/36warnings, all3changed C# files covered and exact input integrity.
Repair evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-preview-animation-repair-20261115-y6il9diz/`.

Still required: actual installed model load/reload and browser loop/nonloop/face/ear/tail/camera motion,
separate-frame bone/locator measurement, pause/speed and export/live/random/custom/recommended/local-gacha
workflows. Dirty Version2 prevents normal protected Play/general TestRunner; do not save/discard it to
force acceptance. Native-init/layout rerun03 did not dispatch: last actual111run remains96pass/15fail;
its cleanup/fixture repairs are compiled, not rerun-green. No whole-animation or workflow pass claimed.

## 2026-11-15 — actual111case run exposed cleanup and fixture failures; repaired source awaits rerun

Protected job4c1a927c252947329f1178f7f5409b1d completed111total/96pass/15fail/0skip/rootFailed(Child),
including all32new manga cases passing. The10other initialization failures split into6resource cleanup,
3missing synthetic mob M_Cheek roles and1fixture reaching the material-owner guard before head validation.
Five layout failures were the independently measured1ULP landscape-pass0 Y size difference; corner,
projection and native installed-reader checks passed. Full failed receipt and protected diagnostic:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/native-init-layout-engine-20261115-02/test-result.json`
and adjacent `native-init-layout-diagnostic-01/diagnostic-result.json`. Earlier attempt01 dispatched no
tests; both attempts/diagnostic restored clean editor state and protected inputs with changed=[].

Source now explicitly releases native initialization resources from the model owner before leases/root,
with idempotent root-destruction handling and ExecuteAlways limited to the callback-only lifetime shim.
Never-active models require explicit owner disposal; no gameplay activation workaround. The synthetic mob
head now contains its required cheek renderer/material; required-head rejection tests clear the binding
without breaking leases. Only the measured landscape-pass0 Y comparison permits1ULP(2^-14UI units);
all111cases and prior geometry/ownership assertions remain, with stronger resource-release assertions.
Production manga semantics, Animator acquisition, strict head/malformed-value checks and layout math stay.

Frozen full compiler `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-native-init-layout-repair-2026-11-15-01/result.json`
passes913sources/five assemblies,0errors/36warnings, all5changed C# files covered and exact input
integrity. Main-owned111case rerun is pending. Direct deletion callback behavior, explicit inactive-model
teardown and corrected fixtures need that actual rerun; no passing-after claim.
Actual installed model/live/export/random/custom/recommended/gacha workflows and post-load model animation
remain unverified; animation is next after initialization acceptance. Repair receipts/snapshots:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-manga-20261115-s4ku0n9v/evidence/engine-failure-repair-01/`.

## 2026-11-15 — optional manga invert repaired in source; actual initialization acceptance pending

The reported native initialization `invert` failure is sourced to valid installed prefab001, whose
AssetHolder has only `render_offset=2`. Fresh independent raw-byte/typetree decoding verifies all four
indexed prefabs:000no holder,001no invert,002/003invert1; current source SHA256+mtimes match retained
records38974..38977. Missing invert is intentional optional data, not dropped/desynchronized serialization.
Matching October ShowMangame0x50A4790 guards holder/key; GetValue0x4921760 returns0 for a missing key.
It rounds AwayFromZero via0x1FFD0C0, tests signed int>=1 and assigns right scale(-1,1,1) from cctor0x5784080.
Null tables/records/keys/duplicate keys remain failures; required NativeValue remains unchanged/strict.

The narrow Container repair plus existing-file raw-payload-backed regressions are written.50fixture
cases (18preserved,32new) still require main-owned Unity execution, followed by actual installed model/
live startup, both outfits and disposal/rollback. Positive fractional/zero/negative values, exact.5
boundary, signed-int overflow, absent holder/key and borrowed prefab/material survival are covered in
source, not yet a runtime pass. Continuation review recovered the completed full compiler:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-native-manga-init-2026-11-15-01/result.json`.
All913sources/five assemblies pass0errors/36warnings, both changed C# files covered and exact full input
integrity. Current1,654compiler input hashes/mtimes and membership still match; no repeat compile or code
rewrite was needed. Receipt: `evidence/continuation-reconciliation-01/receipt.json` in the manga root;
`evidence/code-freeze-before-compile.json` retains all16method names/50cases. Main owns those50actual
Unity cases plus2loader lifecycle regressions, pending presentation fixtures and installed startup checks.
No new fixture/meta GUID, Builder/Director/quality/presentation/roster/effect source, original Config or
native-data write occurred. Evidence root:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-manga-20261115-s4ku0n9v/`.

Main stopped the broken viewer Play under the user's authorization before source writes; this agent made
no Unity/MCP/import/Play/test or game-control calls. Full manga animation/render-queue/mask scheduling,
actual model/live/export/gacha workflows, broader native gameplay/render parity and existing36warnings
remain separate. Compilation and raw prefab witnesses do not establish those acceptance results.

## 2026-11-15 — native startup Animator source fix compiled; actual engine rerun remains pending

The next user-reported failure is `MissingComponentException` at native merged-root Animator.enabled on
`NativeLive_1040_2_0`, not a missing character asset or a CLR NullReferenceException. Loader creates the root
without an Animator; the old root GetComponent/CLR `??` bypassed Unity native-liveness semantics. That one
site now checks Unity `== null` and adds only on the merged container, preserving disabled/controller-null/
owned Avatar and all skeleton, materials, physics and rollback ownership. No loader or other subsystem edit.

18existing-fixture cases now compile (9new): absent/existing/destroyed root, ordinary and independent mob
hair/tail, exact retained bone/AssetHolder/material identity, owned Avatar/material release, borrowed assets,
direct OnDestroy, finalizer rollback and required-head rejection. These real-initialization regressions have
NOT run in Unity. The destroyed-handle CLR-vs-Unity-null assertions likewise remain runtime-unexecuted; the
current direct failure evidence is the user's stack plus source lifecycle review, not an invented probe.

Complete compiler receipt
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-native-animator-startup-2026-11-15-01/result.json`
passes913sources/five assemblies,0errors/**36warnings**, both changed C# files covered and exact full input
integrity. Task receipts are under `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-animator-20261115-_59tom5g/evidence/`.
The reviewed external continuation-only memory waiver retained131real observations (min physical
1,100,013,568/commit1,933,533,184bytes); no permanent guard/settings change or warning suppression.

Main alone owns Unity verification after a fresh safe-state check; last successful state was user Play and
the later probe timed out. No forced stop/reload, scene action or test execution by this implementation
agent. Still required: all18LiveNativeCharacterInitTests plus2LiveModelLoaderLifecycleTests, actual startup
and deferred-destruction/playback checks. Quality/help's106pass and presentation's compiled/installed-read
results remain separate; presentation engine, broader runtime/effects/GPU/catalog/native-pixel acceptance
and36warnings remain open. No Config/native data/meta GUID, Director/Control/UI/quality/presentation change.

## 2026-11-15 — presentation source slice passes installed read; actual startup remains unverified

The valid native scale(2,2,1)PauseButton records that caused the pre-loader rejection are now admitted
through their real instantiated transform chains, not skipped or forced to identity. Matching native
InitializeView+SetOrientation proves these are local-size measurement controls, NOT RawImage framebuffer
quads: View+0x58/+0xB8 -> controller+0x98/+0xA8 (0x37F30F1..318A); portraitRoot+0x70 -> PortraitUIBase
viewport+0x20 ->+0xA0 (0x37F3221..32AD). Class224 field order and all96retained selected native records
were rechecked against installed bytes. CopySurface is full-target Blit, so no AABB/rotated-image or
scale2UV workaround was introduced. Authored root TRS/localZ, reciprocal hierarchy and typed source
ownership now survive a separate camera-coordinate transport; cleanup preserves foreign lifetimes.

Completed offline, not engine acceptance: the previous compiled production reader reproduced the
identical NotSupportedException; the repaired full compiled reader returns all8native rects and2equivalent
UI cameras, preserving both scale2controls.24/24selected pure parser/graph/installed-role cases pass
against actual compiled sources/NUnit. Native assets/reference hashes+mtimes remain unchanged. Complete
`compile-presentation-startup-2026-11-15-01` passes913sources/five assemblies,0errors/**36warnings**, exact
source/reference integrity and all3declared source files covered. Existing external same-continuation
memory waiver retains real samples/all other checks; no persistent guards/settings changed.
Evidence root: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-presentation-startup-20261115-iihfejb1/`;
compiler: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-presentation-startup-2026-11-15-01/result.json`.

Still required: main-owned Unity execution of all49new `LiveNativePresentationLayoutTests` cases
(including explicit installed read with process-only `UMAVIEWER_NATIVE_PERSISTENT_PATH`), preserved
presentation/safe-area regressions, then a fresh guarded actual ordinary1004/18blank UI Play. Corner/
projection/rollback/foreign lifetime tests compile but have NOT run in-engine. The helper transports
measurement points into the explicit camera; it does not instantiate native UI scripts or assert full
CanvasScaler/split-native-UI parity. No current successful preload/LiveScene/playback/pixel claim follows
from the installed read. Existing UI LiveNativeViewerQuality, DB/roster/facial work and all unrelated
source/metas/gacha remain unchanged. Transparent shared-color/independent-depth24/black-alpha1-clear200
integration, effects, broader runtime/catalog/GPU/reference acceptance and36warnings remain separate
sequential work; no further feature was silently marked finished.

## 2026-11-15 — ordinary SQLite5 boundary cleared; startup now blocked by presentation layout

Main reproduced1004with18untouched slots and the original game open. The actual failure is
`LiveNativeQualitySettingsReader.ValidateTable` / `PRAGMA table_info('AppSetting')` on
`Persistent/d/SaveData.db`, AFTER master roster/model reads succeed and BEFORE preload/LiveScene.
The earlier42case pass did not establish ordinary startup. Exact failure receipt:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/actual-ordinary-play-result-20261115-01.json`.
Native save-loader calls OpenWritable with MEMORY/1/EXCLUSIVE defaults (October0x10F06D7 ->0x1BD60B0);
read-only and backup cannot bypass an already-exclusive owner. The active game's exact handle ownership
was not inspected. Prior guard01 verifies source/Config/meta/master preservation, NOT SaveData bytes.

Ordinary UI now deliberately supplies viewer-owned decoded native-constructor quality AND display mode,
independently of game-save accessibility, matching parent ordinary startup's independence from personal
preferences. Authored full-portrait overrides default landscape. No opportunistic light-quality gate,
BUSY-to-missing conversion, stale cache, copied save, native write or wait/retry is added. The requested
help paragraph alone is gone. Explicit programmatic references/direct installed reads stay strict:
locked/missing/corrupt/unknown-encoding sources still require a real supplied context, and explicit
quality/4K/orientation values are not replaced. Ordinary viewer policy does NOT certify matching the
player's personal saved graphics settings. Native renderer/assets/roster/outfits/voices stay unchanged.

Full offline compile-quality-lock-2026-11-15-01 passes913sources/5assemblies with0errors/36warnings and
exact integrity; five C# files changed, no Builder/master/Director/facial/effect edits. Main's protected
actual Unity suite passes106/106,0failed/0skipped/rootPassed (quality62/roster26/database18), including
strict SQLite5/no-fallback, refresh, immutable policy and full/reduced/reference routing. Only the
expected stale-reference negative-test warning appears. Source/settings/Config preservation and scene
restore pass; external standalone repeat remains prepared-only, not run.

Actual main-owned guard02ordinary1004/18blank Play, game open/Load Stage on/data-only false, now passes
saved-quality admission with no SQLite error and the requested help absent. It still does NOT reach
preload or LiveScene: `Rotated/scaled live presentation layout requires its explicit instantiated UI transform.`
Loader=false, Director=null, Version2still loaded. That real presentation integration error is the next
sequential repair; no guard was removed or transform/default invented here. Full playback/effects/
transparent integration,36warnings and reference/GPU/catalog acceptance remain unresolved.

Main evidence root:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/`:
`quality-policy-engine-20261115-01/` (106tests), `quality-fixed-ordinary-play-20261115-01.json`,
`quality-fixed-ordinary-result-20261115-01.json`, `quality-fixed-preservation-20261115-01.json`.
Guard02confirms meta/master/SaveData.dband all sidecars unchanged,4462source/Config/settings/package
fingerprints+mtimes unchanged, clean Version2/originalConfig/options restored and no remaining guard.
Prior successful/failed receipts stay under
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-random-db-repair-nov14-glaivprh/`; no full-startup claim.

## 2026-11-14 — roster/database42/42engine pass; real live startup still unmeasured

Protected job `52d3e4205013449688a4a97a5bc847c0` passed42/42,0failed/0skipped,rootPassed. All18database and
24roster cases ran, including18blank prefab slots, partial/explicit/fixed cast preservation, read-only
WAL/rollback/ambient/disposal behavior and compiled native startup routing. Receipts:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/random-db-engine-01/`.
Config/source/settings/package hashes+mtimes unchanged, clean Version2 exactly restored without saving,
Config OS read-locked and unparsed. One explicitly expected stale-reference warning appears in the console
from its negative test; no normal-run clean-console claim is made by removing that diagnostic.

Still pending: actual ordinary preload/LiveScene/Play and natural playback measurement, 36offline compiler
warnings, effect/transparent-camera/runtime-bridge completion and broader catalog/GPU/reference coverage.
The earlier42case engine handoff below is now fulfilled; its source/standalone evidence remains retained.
Automatic hot-reload preview NREs are a separate observed lifecycle issue, not silently treated as fixed.

## 2026-11-14 — ordinary Play/SQLite repair is offline-verified; engine handoff pending

The explicit-only position1 rejection for18untouched prefab slots is repaired in source: ordinary Play
uses one retained upstream random-fill policy for genuinely empty slots, then the same strict native
preload/LiveScene/Play route with Load Stage honored. No recommended/custom choice is required. Explicit
members/outfits/voices/fixed append and reference failures stay strict, and temporary staging prevents
partial visible cast mutation. Missing selector components and malformed explicit choices are errors,
not reasons to invent a cast. Origin/master5dd1391c's first-half loaded pool/uniform default is unchanged.

Proven actual-provider fixes: Mono.Data.Sqlite2.0/file1.0.61 Open's implicit journal_mode=Delete mutation
is disabled via its supported Default string; Synchronous=Full skips its setter, Enlist=false avoids
ambient BEGIN IMMEDIATE. Read-only/fail-if-missing/no-pool stay on; schema/face readers now dispose.
Removed the unrelated encrypted-meta5s delay. WAL committed reads and real master query coexist with a
writer; original BUSY under genuine rollback EXCLUSIVE is still a failure, not swallowed/retried. The
pinned-schema-reader and journal-rewrite mechanisms were synthetically reproduced, but the process
responsible for the historical user DB lock is NOT established. No need to guess that the game owns it.

Completed: final full offline913-source compiler03passes0errors/36retained warnings; exact changed-code
coverage/source/reference integrity. Actual compiled DB fixtures18/18pass/0skip; compiled native-route
metadata11/11pass. Single installed-master read preserves bytes+mtimes, confirms uniform live-enabled
dress2and actual174browser characters/52official lives/1..20members(1004=18). This does not prove native
model/bundle/audio preflight or rendered playback. All prior failed fixture/runner receipts remain under
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-random-db-repair-nov14-glaivprh/`; final compiler is
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-random-db-2026-11-14-03/result.json`.

Still required: actual Unity NativeDatabaseReadOnlyTests + LiveNativeRosterUiTests, safe ordinary full
LiveScene transition with empty/partial cast, natural playback and Load Stage behavior. User-owned
Version2 Play is active, so implementation agent did not run imports/tests/scene/Play or stop it. Main's
auto-reload preview NRE evidence remains separate, not fixed by adding null swallowing. External .NET4
cannot execute the IL fixture's modern-runtime member signatures; metadata11checks are a separate scope.
Full SHM bytes match in the controlled quiescent open/close tests; active-WAL-writer SHM byte locks prevent
filesystem observation during that interval, explicitly NOT a full-byte preservation claim there.
The36warnings, broader native catalog/GPU/reference acceptance and earlier unrelated gaps remain open.
No new original Config/native/scene/package/guard/GUID/Git changes or facial/effects edits.

## 2026-11-14 — focused facial suite passes; broader acceptance remains open

Latest protected rerun `707cd5437f71408b81cb033ef510145d` passed28/28,0failed/0skipped,rootPassed.
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/facial-engine-02/`
retains test, console, source/Config/settings/package byte+mtime and clean Version2 restoration receipts.
The original26/28failed run below is historical evidence, not deleted or relabelled. Original four
facial initialization compiler errors no longer appear in the current editor; no console warnings/errors
were returned after the focused run. Source repair includes real typed/reset/body-boundary routing,
all-outfit/lifetime handling and narrow facial-family gates, not compatibility stubs.

Still open: **36 warnings** in the complete offline913-source compiler; the other requested sequential
agents; actual native playback/GPU/catalog/reference acceptance; full world-target eyes/highlights,
body playType3 additive idle, system-text voice/lip packs and ordinary random-tail model playback.
The earlier5s timeout touched encrypted metadata, while roster queries use Mono.Data.Sqlite masterDb;
it did not prove the user's lock report fixed. Automatically choosing recommendation is also not the
requested upstream random-default behavior. Both require actual-path repair/verification. No new full
project/all-scene or1:1claim follows from this focused pass.

## 2026-11-14 — 26/28 focused engine result; two fixture repairs await rerun

Protected Unity job `a5c72db316c3472ab4a7ca46ab6d01eb` actually ran28tests:26passed,2failed,0skipped,
rootFailed(Child). Both failures are retained in
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/facial-engine-01/test-result.json`.
The failing normal-factory/reserved-model fixtures supplied empty renderer arrays to the real material
constructor, which correctly requires `M_Body`. Their fixture-only repair now creates a concrete body
renderer/source slot, plan-derived textures and the established reference-test shader provider; leases
and source restoration are real, not faked IsAlive/internal uninitialized objects. Fixture cleanup covers
partial initialization and preserves all28methods and prior assertions. Production validation/runtime
source remain frozen. Full offline compiler
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-facial-fixtures-2026-11-14-01/result.json`
passes913sources/five assemblies,0errors/36retained warnings, unchanged source/reference integrity.
Main's protected engine rerun remains pending; no current28/28pass, playback or reference-fidelity claim
follows from compilation.

## 2026-11-14 — facial central linkage repaired; engine acceptance still open

The four reported Director/Control compiler call-site defects are corrected in source using the actual
resource/settings APIs and original actor-slot closure, not fabricated overloads/properties. Typed/reset
forwarding, all-reserved-outfit validation, lazy shared resources/settings, failure-resilient reverse
cleanup, post-body/pre-facial sampling and narrow family arbitration are implemented. The accepted tween
clock dispatches real Unity Normal/Late/Fixed/Manual inputs via the installed settings, not song time;
late tween publication does not overwrite ordinary lip/effect processing. Existing 17 system-text tests
are preserved with additional central, cleanup, clock and family-gate regressions.

Final offline compiler receipt for this exact code freeze is
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-facial-2026-11-14-03/result.json`:
five assemblies (5/611/21/72/204 sources), 0 errors, 36 warnings (29 runtime/7 test), complete changed-code
coverage and before/after source/reference integrity. The 28 focused methods compiled but have not run.
Run01 was stopped before csc at memory admission; run02 passed before the final test fixture/cleanup
correction. The user's one-continuation headroom waiver was externally recorded without persistent
changes or false memory samples. No agent-run Unity import/test/playback/capture was performed; main owns
protected engine verification after source freeze.
Current scene/read-only MCP observations are not rendered verification. Full world-target eye projection/
highlights, body system-text playType3 additive idle layering, voice/lip-pack loading, and ordinary
random-tail model playback remain separate explicit gaps. The ordinary tail payload has no production
model consumer yet, so this repair does not claim its `OwnsTail` arbitration is active or invent a tail
playback implementation. Native tween timing and seek/repeat behavior still need real playback checks.
No original Config/native/scene files, existing GUIDs, packages or persistent safety guards were changed.

## 2026-11-13 — NUnit marker errors fixed; full test execution still unverified

The three owned fixtures' unavailable `[NonParallelizable]` markers are replaced by explanatory
comments matching the existing project convention. Actual Custom NUnit1.0.6 (assembly3.5.0.0) lacks
that attribute; Test Framework1.1.33 `CompositeWorkItem.RunChildren` runs children sequentially,
including each test's setup/teardown. No tests/assertions/cleanup or shader-global isolation were removed.
No dummy attribute, disabled fixture, package upgrade or diagnostic suppression was introduced.

Targeted offline Roslyn compilation against the actual retained Bee references reproduced six original
CS0246 diagnostics, then compiled the three corrected test sources plus the unchanged framebuffer
support helper with exit0/no diagnostics. This did **not** rebuild production sources or run tests;
full current Unity compilation, the49preserved tests' execution, global restoration/runtime behavior and
native stage pause/playback verification remain open. Production PauseNativeLive source, all metas,
packages, Config, scene and persistent guard files were not changed by this correction.

## 2026-11-13 — PauseNativeLive linkage corrected in source; verification still open

`StageController.PauseNativeLive(bool)` now exists with a real startup-bound owner, not a stub or
removed Director call. Original admitted stage-root/null-slot capture is distinct from appended
mirror-scan roots; exact stage particle groups initialize/setup before use. It invokes native
`BeforeEffects → nullable Director-owned EFFECT.Pause → live global timescale → AfterEffects`
(`0x4DADD50`) and releases/deactivates groups before stage material/source teardown. Foreign/stale
ownership and partial initialization failures are explicit errors; effect-free stages are supported.

This fixes the **source cause** of the reported CS1061. No current compiler, Unity test, asset import,
playback, pause/resume visual measurement or GPU verification ran for this correction. Six focused
integration regressions are written but unrun. The general native stage-particle emission/flicker
channel dispatch and accepted timer tick remain separate unfinished integration/acceptance work;
this focused compile-linkage/lifecycle correction does not silently declare those systems complete.
No `_EnableScrollAppTime` default, scene sweep, particle-status guess, warning suppression or duplicate
EFFECT pause was added. Dirty scenes, Config/native inputs and persistent guard files remain untouched.

## 2026-11-13 — current resumed wave is not yet compiler/engine accepted

Local physical/commit gates are waived only for the current user-authorized continuation; original
Config/native/scene/Git protections are unchanged. Nine paused owners resumed; formation IK's older
failed handle was recovered without restarting completed reviewers. New source covers camera unbinding,
focused reflection target transactions, exact mirror flags, reflection/ankle/conditional model policy,
ordinary EFFECT session clocks, authored global lifetime, commentary schedules and crowd startup hooks.
These edits postdate the latest full compiler receipt and have not had current Unity/GPU tests.

Still open: coherent source freeze/full warning cleanup, transparent shared-color/depth camera completion,
formation/system-text final wiring and tests, stage-pause engine verification (source binding above),
real per-character soft-shadow camera/receiver, 3D audience/mask production, remaining audio command33/
ACF DSP/full mixing, and native worksheet/full catalog/reference-pixel acceptance. Crowd requires actual
matching PE/metadata for its palette; the
installed metadata absence is not bypassed with fabricated colors or a disabled crowd. ImageCommon's
side-effectful parent-color behavior is not replaced by a warning-only plain setter. No warning filtering,
all-tests-pass or1:1claim. Existing unsaved Version2 remains untouched.

## 2026-11-12 — owner reconciliation exposes remaining production work

Source-frozen milestones are not full feature acceptance. Reflection currently has seven new source
shader families and two independent helpers, but no complete reflected-camera/water session. Character
fake shadows are actor-owned effect-indexed R/L arrays, not PropsManager shadows; main's provisional
post-exclusion shadow provider must be replaced by that actual owner. Crowd has only pre-Awake legacy
routing guards in this interval; no native mesh/palette consumer yet. Formation HoldHandsMix/collisions,
Mic interpolation, race/noise/Mini and system-text face/ear/tail remain unfinished. Explicit owners retain
their evidence and are paused for compiler verification; none counts as completed because a task stopped.

Post extension session/feature binding, native authored Timescale and elapsed-calculation flag, shadow
RTHandle lifetime and immutable ordinary audio preflight/runtime/cleanup are centrally integrated in
source. Environment→Mirror dispatch, effect session/transparent/excluded-camera integration, exact
_EnableScrollAppTime publisher and per-camera opaque admission still need work. Native _GlobalTimeScale
initialization1 is proven (GraphicSettings0x49EE210/49EEDE0/49EED10); it is not a substitute for the unknown
clock-selector publisher. Commentary scheduling and DSP/mixing remain explicit audio failures, never
native CueId0 autoplay or hidden voice omission. General catalog cases remain in scope.

The widened offline compiler gate rebuilds Plugins/main/RuntimeGizmo/Editor/Tests, validates actual
asmdef/asmref boundaries and removes retained0169/0649 suppression. First stable run
`.../umaviewer-live-completion-hk7gemas/compile-complete-2026-11-12-01` had2errors/120warnings in572runtime
sources after Plugins passed. Both errors are corrected (mirror enum namespace; HCA uint narrowing),
repeat pending. Warnings83CS0649/37CS0169 are now explicitly visible, not an all-green result. Existing
567/185zero-diagnostic logs predate changes and covered fewer assemblies/options. No current engine
suite, GPU pass matrix, all-worksheet reimport or full playback/pixel parity has passed. Version2 is still
dirty and untouched; no save/discard/recovery, native/Config mutation or Git write.

## 2026-11-12 — current source extends beyond the last clean compiler checkpoint

Cross-owner monitor/compositor/framebuffer resize is now transactionally integrated, with deferred old
texture retirement and nine written failure/rollback tests. Per-outfit tear alpha/engine-scale providers,
indexed blink preflight, native sun-shafts fields and stage-absent prop admission are wired. None of these
new tests has executed; the497runtime/155test clean compile below describes the preceding checkpoint,
not the changing tree. Dirty Version2 is still not saved/discarded/reloaded, and no new engine job ran.

Native blink/eye owner+dispatch, effect natural-vs-deterministic clocks and full FX shader variants,
original shadow settings/passes, post extensions/exclusion, reflected cameras/crowd ambient, motion/IK
and selector/AISAC audio remain active implementation gates. The all-EFFECT catalog enumerated306
prefab roots dynamically; raw prefab decoding is not accepted while a compatible retained asset base-key
input is unresolved. Provider interruptions and memory-floor holds are blockers, not successful tests.
Complete current Unity/GPU tests, all-worksheet reimport, full catalog lifecycle and matched game pixels
remain mandatory. No byte-identical/1:1 claim, no warning suppression, no Git writes.

## 2026-11-12 — engine acceptance blocked by dirty Version2

Current497runtime+155test C# sources compile0errors/0warnings (logs empty, inputs unchanged), but
fresh Unity scene query reports Version2 `isDirty=true`. Protected tests were **not started**; no scene
save/discard/reload/recovery. Python190run/1skip/0fail is not all-green acceptance. Source scope remains
incomplete: native motion overrides/IK/Mini, tears/reflections, stage extensions/ambient, remaining post,
exact ordinary UI/audio and full presentation/resize/capture still need completion and engine testing.

## 2026-11-12 — source checkpoint still needs compiler/engine acceptance

Native Stage/Prop source, role-based head lighting/mob cutoff, ordinary motion/constraints and
framebuffer/CopySurface checkpoints now exist. Actual auto-import parse errors exposed exponent
notation in ShaderLab Range values; exact decimal syntax repair is underway, no shader pass claimed.
Remaining native gaps include inactive motion-swap admission, active override/IK/Mini paths, full
tear/mask/reflection behavior, stage ambient/generated extensions/Spotlight3d, complete presentation
orientation, remaining post channels and full catalog verification. No scope narrowed to witnesses.
Current protected comparison: Config/scenes/settings/manifest match baseline; packages-lock MCP git
revision differs with unproven writer. Preserved, not reset; whole-interval no-write claim is unavailable.

## 2026-11-12 — native ordinary integration remains unverified

Native render-session installation, mask1 draw ownership, callback order1000/600/604, accepted-frame
publication and consumer-before-provider teardown are source changes only. They have no current
compiler/Unity/GPU acceptance. Stage/facial initialization owners are not yet all source-frozen.
Missing shared Stage shader families (Default/LightBlink variants/LightBlend/StageLightBlinkCutoff/
Fadeout and exact native Neon identity) require production source, not compiled-original/nonnative
fallbacks. Main native framebuffer/CopySurface, complete all-outfit motion/material/props dispatch,
remaining authored channels, cross-owner transactional resize and full live/variant playback remain
open. New body/rim/color/foot-light fanout and active-model prop-state provider preserve reserved
dress identities, but full head/hair/eye publication remains separate work. Scale/environment/warm-up
hooks and output resize are written; zero-delta tear/effect sampling does NOT reconstruct clocks on a
backward seek. Native549 post-target rebind is available but complete framebuffer/AA graph integration
and current shader compilation remain pending. The1867-case baseline and14helper tests below do not
validate these changes. No1:1claim.

## 2026-11-11 — tooling added; live runtime acceptance remains open

README now references zuoy865-stack/UmaViewer. Local `live-analyzer`/`code-helper` skills and
`tools/code_helper.py` are independently authored; no upstream code was vendored because no reuse
license was found. The fork has no separately named code-helper package. Helper14/14offline tests
pass; this does not change engine, full-live or pixel verification status.

Native shader source, flare/props/model ownership, camera-prefab reader and per-camera post modules
have source handoffs, but the ordinary shared render session and remaining timeline/actor wiring are
still in progress. The fresh1867-case engine baseline below predates this source wave. No current
compile/GPU/playback completion claim follows from static audits or written tests.

## 2026-11-11 — fresh engine baseline is not green; complete generic systems in progress

Unity MCP is now responsive (original project/clean Version2/no existing user playback); the historical
connection-refused block no longer describes this continuation. Protected current job1723897a6dfe489fa8c183e4ae09259b:
1867total/1864pass/3fail/0skip, rootFailed(Child). Wind worksheet nested-list retention fails1vs0;
two BaseColor renderer fixtures log implicit renderer.material EditMode leaks. Full original scene/
process restore and921source/native/Config/settings hashes+mtimes pass. Failures retained, not counted
as green. Shared explicit material lease repair and stable native facial-node bridge are written with
new tests but not yet rerun. Full native physics/schema/provider/shader integration is still underway.

Five implementation owners cover monitors/UVMovie/final composition, all camera post/shaders, native
flare/projected lighting, full roster/model adapters and native per-node cloth/collisions. General-scene
native contracts and all catalog cases remain mandatory; one song or shader property fixture cannot
close a feature. Current production code is changing: no current compile/GPU/full-live certificate.
No warning suppression, test deletion, native/original Config edits, scene saves or Git writes.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-general-live-nov11-jfdx8g03/`.

## 2026-11-11 — timestamp exception bounds whole-session preservation

All35checked scene/package/settings/Config content hashes match prior protected-suite results, but
4settings mtimes differ: EditorSettings,GraphicsSettings,QualitySettings,TimeManager. Change predates
foot/bloom test dispatch (that attempt never reached Unity); writer unknown. Do not claim untouched
settings across the entire interval or restore timestamps to conceal it. Saved scenes, packages,
original Config/native databases retain exact fingerprints. Current build/tests and open runtime
work are consolidated in docs/LIVE_INTEGRATION_VERIFICATION.md; no all-live completion certificate.

## 2026-11-11 — zero compile diagnostics is not all-live completion

Current403runtime+104test-source standalone compilation passes0errors/0warnings using the installed
Unity compiler/references/generators. Python176/176andcapture-verifier73/73pass,0skips.
Native/Config/database fingerprints unchanged; all197timeline
bundle bytes rehashed equal.26newasset metadata files added without replacing existing GUIDs. These
facts do NOT imply the new NUnit/GPU tests ran. Unity bridge remains connection-refused; no auto-open
or scene recovery. Latest full1723/1723enginepass is prior revision,91focused song-part pass is later.

Remaining acceptance: fresh complete current Unity suite/new GPU tests; actual engine reimport after
new schema; full138s1031and all other74case durations, seek/repeat/lifecycle checks; native monitor
movie/render-source bootstrap and shared material owner integration; per-inset film/DOF/quality paths;
actual SRP flare renderer/authored dispatch; environment collision/per-node spring parity; secondary,
mob/area/personal/tail roster adapters and unproven entry variants; matched game pixels. Last all-sheet
4701missing-group number predates newer carriers, so do not subtract source fields without reimport.
Separate gacha underlay/final BGM completion remains open. No warning filters/test deletions/git writes.

## 2026-11-11 — wind routing written, current engine verification blocked

Native20slot wind schema/current-payload routing now has an actual lazy DynamicBone input owner.
No-wind characters do not resolve source paths or write force; authored parts use source identities
captured at LoadPhysics. End/release restores only unchanged owned input. It is NOT native per-node
CySpring simulation: slow/fast rates, movement-generated baseline, additive wind and warmup/seek parity
remain absent. Existing2GiBphysical/commit floor retained. New5ownership tests and19wind binding/input
cases must execute in Unity; bridge remains unavailable. All post-1723full-suite changes need a fresh
full engine/GPU run; decoded-schema counts cannot be updated from source declarations alone.

## 2026-11-09 — monitor/lens support still needs complete runtime owners

Monitor schema/evaluator/material/camera/capture support and explicit DI setup installed. Ordinary
Director has no automatic monitor session: actual UVMovie atlas loader, native final-composite
intermediate and owned renderer clone/quality-context bootstrap are still absent. No end-to-end monitor
claim; source/shape/ownership tests remain engine-unrun. Native zero-camera baseRT usage extension
is labelled; monitor CLR inheritance differs to preserve existing legacy camera serialization.

Lens controller's real color/brightness/enabled consumer and17tests installed instead of unused state
and invented billboard rotation. Actual CustomLensFlare SRP renderer and authored lensFlareList stage
routing remain missing; no visible flare completion. New support compiles externally in isolated
subagent checks; final full-current offline compile and all engine tests still pending.

## 2026-11-09 — BaseColor primary adapter written; catalog gates not promoted

Exact body_setting2 selected-color texture binding is now integrated through roster/expansion/runtime
materials, with new renderer-level tests. It removes the loader's color00 substitution for explicit
resolved plans and ignores conflicting global UI palette state. Not yet compiler/engine validated;
all9color-adapter catalog gates remain until actual playback verification.1032still requires positive
secondary two-model switching; mob,area-map,personal/special-tail and1082count mismatch stay explicit.
No cast padding/substitution or fabricated1157variant0/7reachability. Native source/test provenance
retained in external primary-basecolor-draft/manifest.json and current basecolor-application.json.

Current offline build checks390runtime+98test sources with0compiler errors, but no engine tests.
Only remaining compile warning was native lensbrightness consumer; its repair is still pending.
BaseColor follow-up preserves original shader setup and rejects unported multiple-material ordering
before material allocation; revised fixture needs rerun. Compiles are not live-rendering acceptance.

## 2026-11-09 — expression implementation awaits engine and native binding checks

Authored body/head expression binding plus exact TRS processors and gather→expression→spring-writeback
phase is now source-integrated; regression fixtures supplied. Unity is closed, so compilation/runtime
and native asset binding are NOT verified.107decoded assets/255records do not prove rendered effects.
DynamicBone remains an alternate solver; normal Animator viewer path is not claimed. Gallop native
CySpringCollisionComponent and Body/Tail stage/environment admission still missing; no placeholder was
added to hide that warning.4unused private nonserialized fields removed only from orphan legacy global
DereScript CySpring; no physics behavior is claimed from that cleanup. Current full suite still pending.

## 2026-11-09 — Unity closed before foot/bloom test dispatch

Foot/bloom integration compiles0errors; test fixture's conflicting global Easing symbol fixed using
FootEasing alias. Focused CPU/GPU suite NOT RUN: local8080connection refused before isolation/dispatch,
Unity Editor process absent, lock-screen active. No source/scene recovery or auto-reopen attempted.
895source/native/Config hashes+mtimes remained unchanged during that failed attempt. Remaining compiler
warnings are lensbrightness and4legacy spring fields; no runtime warnings were suppressed. Latest full
1723/1723pass predates these newer repairs. Continue offline integration; engine/native pixel acceptance
must resume only with a ready editor and the established protection.

## 2026-11-09 — camera-owned bloom written; inset post stack still incomplete

Native multicamera bloom/diffusion schema/evaluator/Director ownership/render-feature integration is
written with CPU and GPU regressions pending. This removes main-camera global grade leakage and uses
independent disabled-default parameters; it does not implement inset film1/2/3,DOF,radial/tilt or native
quality/global-permission branches. Explicit camera ownership survives hidden/RT-detached panels;
duplicate IDs remain ordered. No per-camera native-pixel equivalence or clean current full-suite claim
yet. Foot-light and bloom batch now awaits compile and protected engine tests.

## 2026-11-09 — foot-light implementation written, not yet verified

Native scalar foot-light delivery and _HightLightParam/_HightLightColor material publication replace
the disabled point-light approximation.14tests cover routing/reset/integer interpolation/body origin/
indexed-block merging. Tests and native-body rendered comparison are pending; replacement shaders
without those native uniforms remain unsupported, not simulated with point lights. Two unused catch
bindings and uncalled nonnative camera event removed; no diagnostic suppression. LensFlare and4legacy
spring compiler warnings remain until their owners are resolved. Latest91focused pass is song-part,
not this newer foot-light batch; full current suite needs rerun after all integrations.

## 2026-11-09 — song-part verification passes; broader channel work remains

Focused91/91Unity tests pass after song-part integration,0fail/0skip. Actual native worksheet imports
verify434lip keys/65target overrides/1302mask results; both exact part-table byte payloads and207numeric
values/table match independently decoded source. TextAsset.textBOM stripping is explicitly checked;
initial mismatched raw/text oracle remains retained.0warnings/errors,889hashes+mtimes unchanged.
Full current suite still needs rerun after new integrations; separate LipSyncPattern remains missing.
1031's2503framepartial run had no active inset or UV observations, so it cannot validate the reported
multicamera/strip-chase symptom. Other native channel implementations and full-catalog rendering remain
unfinished. No official-pixel claim; game bridge remains unscanned.

## 2026-11-09 — song-part source changes awaiting tests; playback remains partial

Explicit native SongPartVariationId now selects both the indexed audio part table and ordinary ripSync/
ripSync2target masks; authored nested target list retained. Native default0, first matching nonzero id
replaces mask; no music-id-specific override. New source/tests are not yet compiler/engine accepted;
latest1723/1723suite is before this change. Separate LipSyncPattern/complete story entry UI remain open.

Protected1031now records2503frames through41.7162s of138s with no frame assertions,0warnings/0errors
across the complete attempt; system-memory cancellation prevents full-duration acceptance. Exact guard
cleanup/native fingerprints and881source hashes pass. Deterministic traversal pauses audio; no audio/
final-pixel equivalence follows. Other active channels, roster adapters and compiler warnings remain.
Subagent native findings/drafts are retained; several provider quota interruptions stopped further
agent work, not silently counted as completed implementation.

## 2026-11-09 — regression green; runtime/console completeness still open

Current isolated Unity job77a12feef3004a38bbc0e3f59870e950 passes1723/1723,0failures,0skips,
including all3corrected scene-transition fixtures and repeated activation. RootPassed/empty failed
children, exact889hash+mtime preservation and scene/process restore are verified. Prior cancellation
and failing assertions remain historical, not merged into this green run. Python176/176andcapture
73/73pass. No all-live rendered/official-pixel certificate follows.

Nine actual compiler warnings remain:2unused catch variables,1unreachable Director block,1unused
camera event,1unused lens brightness field,4unused DereScript spring fields. Missing consumers must
not be removed or pragma-suppressed to manufacture clean output. Native runtime monitor/effect/wind/
roster/expression/collision implementations are still in progress. Official bridge still has no class
scan(il2cpp_ready=false), so exact matched native frame collection remains unavailable without changing
its current preview. Evidence: current completion `evidence/full-after-active-scene-fix/`.

## 2026-11-09 — remaining gaps after current73-worksheet reimport

Current engine reimport is complete for73native worksheets/all74case identities:4701authored nonempty
key-list groups still absent (277recovered relative to4978historical),0retained-count mismatches,
0new gaps. This is deserialization accountability, not4701proven visual defects. Last69imports finish
with0warnings/0errors and889source/native/Config hashes+mtimes unchanged; first4hash-preserved imports
stopped at the unchanged physical-memory floor. Exact rows in
`.../umaviewer-live-completion-hk7gemas/evidence/reimport-current-reconciled.json`.

Python176/176andcapture-verifier73/73pass. Unity scene-transition fixture fixes still need clean
acceptance: retry579c800c... cancelled at2,123,468,800physical bytes. MCP's succeeded status and
1pass/0fail summary were misleading because resultState=Failed(Child) retained cancelled children.
External launcher now rejects that outcome; original cancelled results remain unchanged. Native test
framework cleanup threw NewScene-during-Play after cancellation, then finished after exact-owner idle
recovery.889hashes+mtimes and original scene/process setup restored; next retry pending. No console
suppression or lowered memory floor. Non-cancelled retry7fad3d7a... reaches3fixtures:2pass/1fail from
real false-error rollback: SetActiveScene(already-active) returnsfalse in Unity2022.3. Added identity
guards at all3activation sites and repeated incoming-activation coverage; passing-after remains pending.
Missing monitor/post/render/roster consumers and matched official
pixels remain in scope; source-only external repair drafts are not verified integrations.

## 2026-11-08 — all-live completion pass: current blockers and reproduced failures

Fresh baseline remains 1,452 pass/0 fail/1 skip of 1,453, not all-pass. Protected 1031 playback now
reproduces a destroyed SceneController progress-event listener (MissingReferenceException), then
cancels under the physical/commit memory floor with zero rendered frames. Cleanup confirms exact
original state/native fingerprints and 853 unchanged source/scene/settings/Config hashes. No GPU
headroom estimate is used as a gate; the user's GPU waiver does not lower the system-memory floor.

Native audits identify actionable actor/facial routing, per-camera layer, billboard, water and additive
input/audio ownership gaps. Work is in progress, not yet playback-verified. All 74 song/worksheet cases
remain accountable; the 197 byte-exact sources/73 imported sheets are not rendered fidelity. Fixed-member
and free-choice roster handling, monitors/projected lights/per-camera effects, native spring/wind/tail
consumers and matched official frames remain open. The catalog diagnostic collector now spans arm
through cleanup and actual warnings/errors fail validation; engine compilation/runtime verification
of that collector is pending; its 23 Python tests pass. Focused engine reproduction retains 11 failures
among 51 cases (5 billboard,4 facial,2 layer schema/dispatch). Facial routing and multicamera layer,
height-rate and fade-boundary main-copy source integrations now await after-tests. Native catalog has
zero updateMainCamera=true keys; that branch is general-contract coverage, not an observed catalog shot
repair. Missing-look-height native branch skips both offsets but still applies roll/scale after its
backward jump; the first integration interpretation was corrected before testing. No diagnostic suppression or test deletion
is an acceptable fix. Native facial-noise/noncenter eye fallback, Billboard stage dispatch and camera
palette source integrations are written, not yet engine-accepted. A verified test-harness flaw left the
original viewer scene loaded during EnterPlayMode tests, permitting Awake's byte-identical Config write.
Historical hash-only restoration receipts do not prove zero writes. Next Play-containing suite must
isolate only clean loaded scenes without saving/discarding and keep an OS-level original Config read-lock.
First truly isolated integrated suite:141passed/8failed/0skipped of149. The original11defect assertions
and previously skipped installed native-comment test pass, but4palette invalid-string expectations,
1exact floating-point noise oracle and3reload-lost scene-fixture snapshots still fail. Scene handoff
behavior is not yet verified because those3fixtures fail before their transition assertions. Original
scene setup/process inputs restored;878tracked source/native/Config hashes and mtimes unchanged with
Config OS-read-locked across reloads. Full-suite/all-scene rendered acceptance remains incomplete.
Those8failures have source-backed fixture corrections pending rerun: failed native HTML colour parsing
returnswhite (0xFFFFFFFFstore inUnityPlayer0x59605D), not clear; noise exact native f32 rounding differs
from the previous combined oracle; scene pre-Play expectations now survive reload via SessionState.
Native roster helper/planner integration distinguishes fixed append/story/free-choice contexts and
retains-1no-second sentinel. Unsupported mob/colour/vocal adapters and complete legal diagnostic
selections remain explicit; no cast is silently substituted to manufacture variant coverage.
Native water components/render pass compile and replay feature ownership is connected, but water GPU
cases and native-prefab output remain unrun/unverified. Shared companion removal needs its pending
owned-lifetime fix. Next isolated batch did NOT run: physical1,155,850,240/commit6,639,243,264bytes,
below the physical floor before isolation. XR/TAA/dynamic-resolution water and ambiguous far-sea
character-layer mapping remain explicit limitations; no empty components were used to silence warnings.
Builder now uses native CharacterExpansion and explicit initial variation instead of modulo-repeating
actors to motion-group count; canonical cast checks and water scalar/session integration are written.
Shared-companion owner fix landed, not engine-verified yet. Full isolation suite/playback still pending.
Native spring/wind/tail, projected lights/monitors/per-camera effects and remaining roster adapters
stay within scope. Schema activity audit also confirms CharaParts'583keys carry empty payload arrays;
that omission is not583visible defects. The active1193lip-sync variation flags still require a consumer.
Full isolated1723-case suite now has1720pass/3fail/0skip; ONLY three new scene-transition fixtures fail
with NullReference after EnterPlay reload, so scene handoff checks remain incomplete. Water GPU,
water timeline, camera/noise, expansion and native-comment tests all ran successfully in this suite.
Original scene setup restored,889source/native/Config hashes+mtimes unchanged under OS Config lock.
Python176/176passes,0skips. No all-live rendered coverage or official-pixel certificate follows.
Evidence: `.../umaviewer-live-completion-hk7gemas/`.

## 2026-11-08 — exhaustive parity target remains unachieved

User requires all live scenes/variants and exact native behavior, ideally byte-identical rendered output.
The existing74-case census/scoped tests are not that certificate. Official bridge currently unscanned
(il2cpp_ready=false); matched official runtime/capture input is not available yet. Guarded scan-only
startup can now omit unrelated browser thumbnails/menu rows, not actual live assets/quality; new path
requires first engine verification. Roster/variation false-blockers and per-frame expected-channel,
clock/capture/terminal coverage still need strengthening. No lowered memory guard or scene-specific
brightness/visibility patch is permitted. Evidence: `.../umaviewer-all-live-native-rkx34_t8/`.

Startup safety9tests pass; protected data-only1004reaches loader/observer but0frames before memory
cancellation. A subsequent arm exposed stale LoadCoroutine while no manager/live exists; owner-only
teardown fix is written, not yet engine-tested. Lexical74case audit finds69of112authored fields unread
outside declarations; monitors/camera layers/per-camera post are broad gaps, not rare scene quirks.
No visual1:1claim is warranted. Static field occurrence must still be classified by actual key activity.

All3byte-decoder regressions reproduce corruption from ignored destination offset/short read; corrected
loop written, passing-after/native bundle digest checks still pending.11startup/owner tests pass after
inactive-test SendMessage was replaced by direct lifecycle invocation; failed diagnostic receipts kept.

Native engine audit now covers197byte-exact decoded bundles and73worksheets, but4,978authored nonempty
key-list groups vanish at deserialization (0retained-count mismatches); thus rendered1:1is explicitly
not achieved. Pixel/runtime and active-key impact still need classification.14decoder/startup/lifetime
regressions now pass. Memory blocks even the fresh single-actor full-scene retry; no unsafe bypass used.

Main CameraLayer source repair is written after actual native-data omission/failingUnitytest.62focused
camera/layer/decoder regressions pass; full1452pass/0fail/1skip of1453also passes, while rendered current
full playback remains unverified. Monitor/multi layers remain unbound. Keep native binary130/60arithmetic
despite metadata127/55conflict. All72affected native worksheet bundles now reimport with exact
camera-layer key counts and byte hashes; this confirms schema recovery, not final rendered parity.

## 2026-11-08 — final live repair regression green; real playback still blocked

Native-backed camera/UV/character-colour repairs pass final1430/1431Unity cases (0fail,1native-comment
index skip). Seven real compositor GPU cases cover full-frame fade and genuine split; shared blink/UV
ownership test passes. This does NOT certify the reported live visually. Preserved18-actor1004retry
produced0frames before physical headroom fell to904564736bytes; warm startup also0frames and stopped
at2029453312. Guard snapshots restored original Config/object/path/scenes/options/native DB each time.
Do not lower the2GiBfloor or kill user processes to finish.5–7s chase,8–10s transition and14.499s brightness
still require after-source playback/repeated-seek verification. Bloom/diffusion residuals remain measured
but not retuned. Native character blink-sync LightProbeColor/prop propagation and ambiguous shared-dress
filter identities remain separate unsupported cases; scale stays carried, not an invented model resize.

Catalog re-enumeration/197bundle projection complete:52official/63expanded,73raw worksheets/74song-sheet
cases/all11mask modes/457607unique keys. Reconciled final74case plan=46unrun/28blocked;25songs lack
recommendation rows and3variants are not selected by authored roster rules. New checkpointed runner
and20pure-Python tests exist, but no
full-duration runtime case passed: first smoke MCP50krequest failed (fixed by loading request from file),
second memory-blocked during startup. Final all-case dispatch records1blocked/1memory-blocked/72unrun,
with847source/scene/settings/Config hashes and native guard cleanup confirmed. Full-catalog runtime acceptance remains
open, not filtered to a few "representative" passes. Details/evidence in LIVE_CATALOG_COVERAGE.md and
`.../umaviewer-live1004-repair-brabtfe_/`. Separate gacha underlay/final BGM integration remain pending.

## 2026-11-08 — live1004 fixes are not yet playback-accepted

Camera All-mask/full-frame and exact five-group UV binding repairs are written; source was imported,
but passing-after regressions/playback remain pending. First rerun blocked below2GiBphysical headroom,
so no tests ran. Initial seven failing tests are retained; the All-mask fixture needed an earlier
activation dispatch before its intended assertion. Added material-slot/lifetime/rewind and compositor
owner/history regressions. Character brightness still needs native group/power, endpoint/target/outline
publication; no exposure/bloom dimming workaround is allowed. All-live checkpointed catalog and
sequential engine coverage are in progress, not complete. Current Unity preview was intentionally
stopped only after preservation/reproduction; native game preview was not replaced. Evidence:
`.../umaviewer-live1004-repair-brabtfe_/`. Gacha underlay and final BGM integration remain separate.

## 2026-11-08 — underlay fix must respect confirmed per-card overrides

Installed307/307card/gacha worksheets now scanned offline with0missing/failures. SakuraLaurel107602
`[Nouvelle pousse]` explicitly changes toRGBAblack/alpha0atlocalframe299(9.966667s); WinningTicket103503
`[Glorious Coat]` explicitly writesdefault#314D79/alpha0atframe0. Remaining305colour tracks empty.
A forcedblue constant would break107602. crd108101_001also has authored2D background entries whose
composition remains unsupported/unverified. Production clear/colour-key adapter still pending; scan
is source evidence, not runtime acceptance. Details in GACHA_BACKGROUND_CLEAR_VERIFICATION.md and
`.../uma-gacha-colour-census-9v7vk9sb/evidence/report.json`.

## 2026-11-08 — solid-background cause proven; camera repair awaits safe verification

User's Unity horizon report is confirmed, not merely a portrait-width limitation: viewer output inherits
Skybox from AnimationCamera. Native gacha uses solid background camera(depth5) and depth-only main
camera(depth6), not Unity sky/ground. Native engine reset proves underlayRGBA(.192156866,.301960796,
.474509805,0), RGB#314D79 before post; generic main-camera black and UI-manager black are different
owners. Current normal108901/swimsuit108902/commonSSR have0authoredCameraBackGroundKeys/2D entries.
Research includes actual native clear pass and current decoded bundles; see
`docs/GACHA_BACKGROUND_CLEAR_VERIFICATION.md`. Do not choose white from list `_baseColor` or black
from initial generic camera creation. Production camera clear still needs the scoped repair; native2D
background/ortho and wide/split composition remain unimplemented. User is running an unguarded live;
no source import, preview interruption or scene replacement is authorized by this research step.

BGM source no longer fails on256post-loop HCA tail.49focused pass/full1398pass/0fail/1skip of1399;
real native PCM loop/delay, output signal, pause/resume, backwardseek,Reset and500mslinear fade verified
(maxfade residual2.98e-8). This is engine AudioSource signal, not a claim of listening to OS/speaker output.
Final full-scene capture failed on diagnostic reentrant Play/tab dispatch (0record receipt), so current
terminal/Back/replacement integration still pending. First pause diagnostic confused decoder prefetch
with audible transport; corrected diagnostic passes with production unchanged. Guard0641b8... restores
nativeDB/sidecars/originalConfig/scene/options and836source hashes. Prior metadata failure preserved.
Nose shading, other post/audio routing and full official-pixel parity remain open. Evidence:
`.../umaviewer-native-audio-final-07tt6dig/` and `.../umaviewer-gacha-clear-research-9o52775y/`.

## 2026-11-08 — measured background/star repair; BGM validation failure

Actual native playback now places lateimaginary01+alpha layers in front of camera at19.20/19.92s,
using independent position locators (cameraY18.10/modelY17.72), without moving authored backgrounds.
Exact14.43s seaside `_AppTime`2.06333447 changes1,056,894pixels vs zero; native repeat7one-byte pixels.
Firstplay14.453267was already next authoredshot/frame63: don't confuse it with14.43/frame62. Three
real-play samples confirm advancing clock; longer jitter/focus acceptance remains separate. Giant star
is reproduced in authored2.934entrance;3settled160x168quads at1.68458. Disclaimer gone; both outfits shown.

BGM source integration did NOT play on first native run: ACB5114514frames vs HCA5114770 causes strict
rejection (matching loop[697968,5114514),256unused tail). Narrow metadata-proved allowance added;
fresh tests/audio/loop/pause/fade/rollback checks still required. Existing generic Mix rejection stays.
Full prior1397suite is1396pass/0fail/1skip, not native audio acceptance. Guardde2624... confirms original
editor/config restoration, native DB/sidecars and836source hashes unchanged. Nose shading, wide/split
composition and other post/audio gaps remain unresolved; historical metadata failure remains retained.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-deep-kgl9laen/`.

## 2026-11-08 — native RE follow-up: current work

Normal108901background14.43s reportedly static; inspect19.20s and screenshot19.92s missing imaginary
background. Raw data switches seaside to imaginary01+threealpha layers, not shared stadium. Owner-level
GachaBGM path is missing from worksheet-only audio; exact native cue/resource/lifecycle mapping underway.
Remaining nose shading/star scale will be compared to binary/bundle contracts without requiring the user
to supply official examples. Removed requested selector disclaimer and compacted layout; runtime check
pending. No claimed face/star/background/audio completion from this source-only phase.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-deep-kgl9laen/`.

## 2026-11-08 — current normal Cheval acceptance and remaining shading

Verified repairs: `grand`/`[1089]` discovery exposes both normal108901 and swimsuit108902; separate outfit
filter owns visibility/Play selection. Normal character menu now has bracketed ID labels and working
raw/bracketed/full-name search. CommonSSR11.17s effects use native motion-camera anchor and render in
front (+24.81/+9.22/+7.35depth); no forced stage retention. Late mouth stale shape contribution fixed
using active metadata; only40/48/54 contribute, no guessed expression normalization. Head00/head80
transitions preserve authored selection. Basis binds after deferred duplicateHead destruction and uploads
exact center/matrix with zero residual in runtime checks. Normal completion23.033333s/audio drain returns
UI; swimsuit intro-off common/reveal and Back tested. Full Unity1373pass/0fail/1skip of1374.

Still open (do not mark complete-face or full replay parity):
- Restored F/U basis exposes a strong nose toon-mask patch in normal late pose. Isolation and native
  DXBC/CPU checks prove it is the native nose branch, not shadowalpha/matrix, missing nosevisibility or
  inverted light. Exact official input/pixel comparison is unresolved; no zeroed basis,hidden nose or
  arbitrary threshold/color adjustment applied. Face expression is corrected; shading remains qualified.
- Supplied oversized star is not reproduced at exact1.68458s presenter sample (3normal-size stars);
  transient entrance/other clock state not fully attributed. Native split viewport is still not reconstructed;
  portrait-authored SSR background does not fill all wide-view side areas. Other post/audio/live gaps remain.
- Valid authored CharacterScaleFactor/head-center-adjust commands now warn rather than silently infer
  scale; replaying those tracks remains unsupported. Old raw/supervise facial-track completeness not claimed.

Read-only native DB access is now enforced for installed reads; synthetic writes fail/no missing files
created, standalone/export writers unchanged. Both new guarded runs pass native fingerprints and restore
all828source/settings/Config hashes and editor state. Old meta-preservation failure remains retained;
these runs do not retroactively identify its writer or turn it into a success. Console4errors in final
probe come from diagnostic GetFloat on vector/color properties, not replay/compile; kept as evidence.
Details: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-normal-final-oi3704_d/` and
`.../umaviewer-normal-repair-xp3u8u7x/`.

## 2026-11-08 — new normal Cheval report, investigation history

Search `grand` currently matches the normal outfit title and hides swimsuit108902; row's2card count is
unfiltered. Separate character/outfit search and bracketed IDs are being implemented; both assets exist.
11.17s commonSSR has emptybgList intentionally. Its native background/effect002/003/004 was behind
render camera due wrong category1000 target. Corrected motion-host diagnostic restores rainbow pixels
and positive depths without reactivating course. Source fix/tests pending, not a general sky workaround.
Normal late mouth overlays5stale unlisted shapes on active40/48/54; controlled isolation improves the
reported distortion and October sign/list/reset path is verified. Face/eye basis zeros,identityshadow
matrix and eyeCylinder.25 still need exact native publication plus runtime checks; alpha0 late means
shadowmatrix alone cannot explain the mouth. Do not reuse swimsuit-red diagnosis as this report's cause.
Nameplate sample at1.68458s shows3normal-size stars; large-star screenshot may be transient or require
additional timing/composition evidence. New read-only native DB flags/tests pending. Prior meta audit
failure remains preserved. No new final visual/full-suite claim for these sources yet.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-normal-repair-xp3u8u7x/`.

## 2026-11-08 — remaining boundaries after repaired Gacha verification

Current full Unity result1,332passed/0failed/1index-dependent skip out of1,333; skipped native-comment
assertion passes separately in initialized Play. Final-source first-play gates, normal/swimsuit discovery,
FineMotion ownership, audio-tail return, focused input restore/error retention and mirror pixel control
are verified; do not repeat their earlier broken status as current. No commit/stage/push performed.

Still incomplete:
- Cheval17.90s red intensity versus official frame. The owning face_alp/faceline_add layers and5/1/1
  bursts are authored; fixed-clock repair now yields1.0999993..1.0999997s at frame166. No arbitrary
  saturation/color/count reduction. Native split-screen/complete post/lighting/audio parity remains open.
- Mirror full native variants: easing, MSAA quality policy, independent normal-mirror lighting/shadows,
  XR/dynamic resolution/TAA and history-dependent destination-only seeks into invalid scalar gaps.
  Actual native receiver/SimpleMirrorCaster/blur pixels, resize and owned cleanup pass; a synthetic
  diagnostic marker plus real prefab is not a full authored cut or live-playback certificate.
- Stage1157/1177/1195files and dependencies now decode/load; native main geometry50/30/26renderers
  renders with0missing materials/unsupported shaders. Missing MirrorBallProjector, WashLightController,
  LightProjection and CustomProjector remain; dark geometry-only captures without timeline lighting
  are not full live acceptance. Newly present18files have not been incorporated into the old source union.
- Portrait HUD is now reachable/readable but overlays the lowest name-banner area while expanded.
  Landscape selector sidebar overlap is fixed. Native split composition and OS-level mouse hit-test
  parity remain unverified (verified Unity button events instead). Rejected-candidate preflight preserves
  prior replay; post-suspension failure is covered only by existing synthetic ownership tests, not this run.
- Mixed-ten retry observes every0..9reveal and final115.466667s with UI/HUD cleanup; first timeout and
  retry diagnostic's missed terminal callback remain failed/incomplete recorder evidence, not fabricated
  completed captures. No consecutive-SSR freeze reproduced in retry; avoid speculative lifecycle fixes.
- FINAL NATIVE PRESERVATION AUDIT DID NOT PASS: original Config,scene,options,timing and821source hashes
  restored; master unchanged, but native meta bytes/meta-journal timestamp changed over the long run.
  Guard is unarmed/unlocked, failure audit dispatcher retained; do not overwrite native data or silently
  clear the audit to claim success. Original Config restores its pre-existing English/download-enabled
  settings only AFTER leaving Play. No new playback while this audit remains unresolved. Source audit
  finds no meta-write statement in tested loading, but Sqlite3MC.Open defaults READWRITE|CREATE;
  downloads-off alone is not a read-only DB guarantee. Four target identities remain unchanged against
  older Nov6 data;3stage s-flags changed0→1 at an unknown time. Writer/cause remain unproven. Read-only
  follow-up audit leaves native hashes/mtimes unchanged; do not attribute the prior change to the game.

Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-final-6nc417lc/`; see
`full-current/details.json`, `mirror-pixel-metrics.json`, `final-cheval-first-pass.json`,
`stage-main-geometry-results.json`, `native-fingerprint-diff.json`, `final-preservation.json`.

## 2026-11-07 — Gacha repair: current acceptance boundaries

The958-frame recording contains broken stadium/sky/gates around6.26–7.15s; its valid capture/eye
results are NOT stage/UI visual acceptance. New guarded FIRST playback after valid-only background
clip repair shows coherent stadium/gates at6.27561/7.164817s (10gates,36renderers,effectiveClip=null).
Cheval normal108901/body00/head80 and FineMotion102201/body1022_00 now load through the selector
without ownership exceptions; swimsuit108902/artwork is discoverable. No guard was removed.

All18old missing paths are now present/indexed/size-matched; content/loading verification and renewed
census reconciliation remain separate. Native mirror-positive prefab live10122_mega_tree001 exists;
Cheval/FineMotion contain no typed mirrors, so their zero warnings do not verify reflection rendering.
Sparse mirror-key endpoints and native ratio clocks need engine regression and actual reflection pixels.

Red17.90s is now attributed to the authored face_alp_01 + faceline_add_01 layers by10controlled
captures; M_Cheek is not the primary owner. Native5/1/1particles, static face mesh, red gradients and
Additive saturate(2*RGBA) are genuine. Both native/viewer are Gamma. Measured missing short-fixed
frame clock advances1.114126s instead of1.1s; fix under verification, NOT an explanation/acceptance
of the entire red-intensity difference. Official matched pixels remain unavailable; no arbitrary de-red.

Banner57draws/origin(.5,.21875) verified at4resolutions including portrait540x960, with exact size-list
restoration. Portrait-expanded UI is not native split composition; tiny portrait HUD and settings-panel
overlap require layout follow-up. Back/external Stop and final-wait audio-drain auto-return restore
search/UI and release sessions, but input caret, failure diagnostics, replacement failure and terminal
seek/audio Resume need added regression. Current full suite must run after these source follow-ups.

Smoke guard cleanup confirmed: original Config/object/path/options/scene restored; native DB/sidecars
and820source/settings/Config hashes unchanged during playback. All diagnostic render flags restored.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-smoke-48r93mbp/` and
`.../umaviewer-gacha-repair-07sify78/`.

## 2026-11-07 — source union and eye-playback audit complete; parity remains open

Offline union is now complete over69accepted probes and205,247objects, not runtime behavior.
Official52/expanded63cohorts contain5,671/5,792observed signatures; minimum key/structural/full
source covers are8/21/51 and9/22/60lives. Both key sets include1157's stage, missing at census time
but now present/indexed/size-matched. Content/runtime verification and re-probing remain separate.
The recorded18historically missing files,281skipped AnimationClips,2partial Mesh summaries and
6unresolved engine-built-in PPtrs bound that census; no current18-file absence claim follows.

Actual958-frame Cheval audit finds837active eye samples with zero scalar mismatches: step.4×447,
step0×390, feather.1×837; finite highlight arrays2/3/2coexist throughout. Inactive2,037samples
are excluded. Gate-exit actor/group index is unrecorded; all11candidate groups agree only on
these scalar defaults. This verifies the eye adapter in local playback, not full face/lighting/
post/audio/highlight parity.16known replay warnings and broader live/focus regressions remain.

No matching official replay was launched. Current Note route has account-update/download-related
methods whose transitive behavior is not proved safe under the existing boundaries; Home/Menu
screenshots do not close official parity. No draw/account modification or download was performed.
Reports: `C:/Users/Lenovo/AppData/Local/Temp/Uma-live-feature-union-resume-9rmtqsht/report.json`,
`.../Uma-live-feature-cohorts-2inbc993/report.json`,
`.../umaviewer-cheval-evidence-audit-m9uy8ni6/output/audit.json`.

## 2026-11-07 — Cheval capture/eye verification, not stage visual acceptance

Fresh post-eye-adapter single capture completes958consecutive frames through6native cuts with
PNG/clock/audio/cleanup validation and0capture errors. Actual upright comment, beach/ring and
native title/name/3stars pixels inspected.16render/audio warnings remain: post channels0/4/9/16,
DOF/fog variants, EmissiveScrollEnergyScale, UI layer mapping and native audio mixing/release/arbitration.
This is local playback, not official paired parity; the completed eye-key audit is recorded above.

Two pre-acquisition and one loading cancellation remain0-frame failed/incomplete evidence, caused
by the unchanged2GiB memory safeguard. Warm-cache attempt completed without cancellation. Guard
cleanup/native DB preservation and809unchanged source/settings/Config files verified; editor returned
to clean unpaused Edit mode. Official screenshot shows Home/Menu, not a matching gacha replay.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-cheval-playback-_fb03ppl/`.

## 2026-11-07 — native eye GPU rerun in progress

Unity MCP is responsive and memory recovered enough to dispatch6native eye GPU tests:0pass/6fail.
All returned untouched magenta, not eye pixels. Direct diagnostic proves fixture back-face culling:
reversing only triangle winding produces exact expected(.68,.34,.17,.65) with native shader unchanged.
Fixture winding is now corrected; native GPU rerun passes6/6 (0fail/0skip), including actual
presentation-to-pixel delivery and matrix/keyword/target restoration. Earlier memory-only blocks
below are historical. Fresh full suite passes1,149/1,150 (0fail/1installed-comment/index skip),
25.3123831s. Native Cheval playback, full live consumer/focus coverage and official parity remain open.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-mcp-recheck-wi_kbp5n/`.

## 2026-11-07 — current acceptance boundary after live-binding regressions

Fresh full Unity run:1,132 cases,1,131 passed/0 failed/1 installed-comment/index-dependent skip.
The earlier same-source run had4environment skips; process-only native-path provisioning exercised3
of them in the new full run and was restored afterward. All807source/settings/Config hashes are unchanged.
Focused live suite38/38 includes both exact Blink-material borrowing/re-registration regressions.
Corrected inactive native1008 readback now retains5/5leases over256samples/1,280checks;1009retains36/36
across512of1,419candidates/18,432checks.0identity/value mismatches; sources, material restoration and
owned cleanup pass. This is NOT native-stage pixels, full-live/blink/laser behavior or animation acceptance.
1027/1083 probes remain unrun after commit headroom fell below2GiB; guard fully restored/native DB unchanged.
Eye step/feather defect reproduced12/12in new engine tests: missing uniforms/defaults and retained
old values. Minimal eye-only `_ToonStep`/`_ToonFeather` adapter is now source-fixed from October
0x506A100/0x506A050/0x51A9F00; post-fix eye/presentation tests55/55pass. Native pixels and Cheval
readback remain pending; the earlier1,132-case full run predates this adapter. Native GPU dispatch
was blocked for the entire180s safety preflight by0.484..0.973GBcommit headroom (<2GiB), not a
shader/test failure or pass. Reviewed fixture compiles, but its6GPU cases and final full rerun
remain unexecuted. A second60s attempt also dispatched no tests (1.479..1.985GBcommit); current
idle Edit readback confirms both process test variables unset, no guard and clean original scene.
No user process was stopped and no safety floor was lowered.
Eye silhouette/saturation remain stateful unimplemented paths.
Separate Python109 discovered/108passed/1optional-compile skip and73/73fidelity utility tests pass.

Dependency reconciliation-v2 finishes278pending local records; no pending locally-present work remains
in that closure. Of2,899candidates,2,896were attempted (2,881parsed/15missing),3are unprobed and missing:
18missing-local records total. Bounds remain281object-budget skips/2raw-retained partial summaries,
6unresolved PPtrs and no current feature-union/runtime certificate.73worksheets/457,607keys and
205,247objects are offline census numbers, not implemented or rendered systems. Historical receipts
and source IDs remain separate; checkpoint receipt loss is recorded rather than invented.

Native loading must wait when physical-memory headroom is below the existing2GiB floor. Desktop
Unity accessibility observation currently fails, so real focus roundtrip is still unverified;
do not treat the earlier lock-screen observation as proof of today's lock state. No blind input,
user-process termination, download, account action or lowered safety gate is authorized.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-verify-e10jepp3/` and
`.../Uma-live-census-nov07-as_8_1gr/reconciliation-v2/report.json`.

## 2026-11-07 — local single/ten complete; focus and live fidelity still open

Native1008 sample binds5targets but Blink.Setup then clones4materials, breaking the property-holder
identity. Source now borrows exact current owned instances and repopulates FNV aliases on reused blink
controllers; two regressions/native readback remain pending. Initial1008 samples only confirmed1surviving
target across148authored frames, not full color binding. No render-parity claim.

BgColor2 wash/foot/laser binding and timeline dispatch are implemented but not yet engine/pixel accepted.
Owned materials use exact first-slot source names/shader/properties; matched authored objects are no longer
hidden by the generic light-token rule. Blink sync reads the previous published current color, not palette
or rendered gain. Neon, missing required shaders/properties, ambiguous material ownership and positive laser
random indices without the native Director table remain unsupported and reported. Binding/schema8/8pass,
not native scene/pixel acceptance.

Stage animation binding source now reads serialized _animationObjects and exact prefab→clone identity,
then legacy AnimeObjA–Z precedence/exact-name fan-out; former timing guesses removed. Nine binding and12time
regressions pass21/21; runtime-stage verification is pending, missing1195resource remains a blocker.

Native AnimationTime/UseAnimationTime producer-consumer logic is implemented from current October code;
12focused tests pass in Unity.1195's stage bundle is missing; exact-name/multitarget animation binding is still
unfaithful until the native serialized _animationObjects/legacy labels are integrated and measured.

BgColor2 carrier type mismatch is corrected to native two-color list; two serialization tests pass.
Runtime dispatch and exact wash/foot/laser/neon binding remain incomplete; helpers alone are not acceptance.

DrivenKey's missing native Curve=4 enum member is added, retaining the existing default-linear branch.
Seven focused tests pass in Unity; no active mode4 content was found in126,928typed census keys.
AnimationTime override is the next bounded live patch;1195's stage resource remains unavailable and
StageController animation binding is still heuristic, not exact native one-to-many routing.

Fresh single980frames and mixed-ten3,025frames validate all result/banner indices, waits, audio drain and
cleanup. Name/title/stars/upright comment pixels inspected; still not official parity. Product-camera
banner composition,18known ten-run audio/render warnings and additional native visual paths remain.
Native-comment assertions pass separately in initialized Play; full suite remains1,093pass/0fail/1skip.

Current natural spring traces record zero late/render overwrites (1,116pairs and1,761pairs), but the
only focus loss happened during a held wait, with no regain. Windows lock screen is active: real focus
roundtrip, uninterrupted/pan/stationary comparisons and live non-skirt writer verification remain blocked
or untested. Do not call the Alt+Tab defect fully repaired. Original editor/Config/timing/feature cleanup
is verified, native DB hashes unchanged. Live catalog extraction/import/feature-union work continues.

## 2026-11-07 — current full regression green except native-index skip

Latest full engine rerun:1,094 cases,1,093 passed/0 failed/1 skipped. Earlier post-disposal Animator
failure was zero actual player ticks in the fixture, repaired by frame-count waits without changing
production ownership. The installed-comment test still needs initialized viewer state. Layout parser/
integration13/13 passes and native anchor positions are read back; final banner pixels, fresh ten-pull,
focus-loss/regain, complete catalog consumers and official parity remain required. Guarded native playback
and its exact cleanup are not yet complete.

## 2026-11-07 — renderer lifetime repair awaits engine/pixel acceptance

Missing SSR comments are now attributed: single5 snapshots contain31/28 queued draws at `in_end`/`out`,
but the live renderer has a different feature list and the saved comment pass/owner was disposed.
Film/correction features are absent too. URP14 pipeline initialization/rebuild destroys the old runtime
renderer. Source now reinstalls fresh target-camera features from surviving presentation owners; this
must pass lifecycle tests and a new actual-pixel capture before being considered repaired.

First lifetime-corrected single6 completes1,002 frames with all3 features installed and actual comment
pixels, plus native title/name/3stars at frame870. It exposes a second visual defect: comments upside down.
Source now passes raw projection into SetViewProjectionMatrices (URP14 performs GPU conversion itself),
including camera-matrix restoration; new asymmetric GPU test and corrected capture are still pending.
Single6 validator/audio/cleanup pass with17 warnings; layout and official parity remain unverified.

Native nameplate parent/canvas integration is being added from installed serialized values; it is not yet
compiled or engine-verified. The adapter separates explicit viewer orientation from capture-target aspect,
rejects unsupported Flash base/reference overrides, and does not claim native UICamera composition parity.

Latest full original-editor suite is NOT all green:1,081 cases,1,079 passed/1 failed/1 native-index skip.
The PlayerLoop Animator test fails only after restoring automatic ownership (distance52.1200523 versus
<1e-4), reproduced alone; manually-owned phases pass. Diagnose restoration/culling/fixture before changing
production behavior or tolerances. Renderer lifecycle11/11 and projection/stencil4/4 pass independently.

The added diagnostic proves frame11/11/11 across the final yields (zero player ticks), with active,
initialized, AlwaysAnimate state retained. The fixture now waits for actual player-frame advances at
all crossings, bounded by wall timeout; no runtime compensation or tolerance relaxation. Corrected
ownership fixture passes15/15; a fresh full suite remains required.

Single7 confirms upright comment pixels and1,005 valid consecutive frames with restored feature ownership,
audio drain/cleanup and unchanged native DB/source hashes. Projection/stencil GPU4/4 passes. Name/title/
3stars render, but the nameplate still drops its native bottom-anchored FlashRootArray[1] parent and sits
across the face. Apply source-backed parent/canvas layout, then verify again; no guessed offset.

Current catalog audit after resolver correction is64 blockers (36 new,28 existing),35 schema-ready roots,
19 accepted existing and6 exclusions; no carrier emitted. Remaining ownership/field/enum and three raw/native
contract conflicts remain explicit; earlier110/67 blocker counts below are historical.

Single5 is a valid860-frame local capture with terminal/audio-drain/cleanup and unchanged native DB/source
hashes, not visual acceptance or same-time official parity. Banner name/title pixels exist in single4
frame851; the short recorder tap hold is insufficient for full entrance/stars/layout review. Fresh ten,
actual pan/focus loss-regain controls, live feature-union/runtime imports and broader fidelity remain open.
Original Unity MCP is now responsive in clean Edit mode; no service/editor repair was needed.

## 2026-11-06 — current acceptance state after full engine rerun

The current1,066-case D3D11 Unity suite has1,065 passed,0 failed,1 skipped. Both previous failures are
resolved: linked-skirt preparation membership now gates solving; Animator failure was invalid fixture
setup before ownership, corrected without runtime compensation. The native comment bundle test still
skips without initialized viewer data. GPU and real PlayerLoop coroutine cases executed.

Still required: SSR comment rendering (fresh single4 public state says visible but inspected frames
contain no comment pixels), banner/nameplate visual completion, fresh ten-pull acceptance, full pan/
focus loss-and-regain controls, exact audio/render parity. Single4 completes889 frames with verified
clock/capture/audio-drain/cleanup, but is NOT a visual certificate. Ten1 stops during loading at the
1GiB memory safeguard,0frames/no recorder terminal; no user process was touched. Actual catalog
schema audit reports110 blocked roots (71 new,39 existing),0 ready, with no emitted source; fix exact
source/type contracts before imports.

## 2026-11-06 — fresh engine run:1,061 passed,2 failed,1 skipped

Current isolated engine baseline contains1,064 tests. Camera/eye-wait/entry and actual PlayerLoop
ownership cases pass, but this is not a fully passing build or native playback/Alt+Tab certificate.
- The linked spring scheduling correction passes the new regression in a47-case targeted engine
  run (45 pass,2 fixture failures,0 skips). The remaining failure is test setup, not demonstrated
  production parameter loss: clip-event edits leave Animator initializedFalse and Blend0 BEFORE
  ownership. Without those edits every ownership setter preserves parameters. Fixture repair and
  a full-suite rerun remain required; no speculative runtime parameter snapshot is being added.
- Installed native-comment bundle test skipped because the isolated test scene has no initialized
  viewer asset index. It still requires a real local-content initialization/playback run.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/UmaViewer-Verify-20261106T150102Z-c8cbd6ec/artifacts/engine3/`.
No whole-game parity, completed gacha visual acceptance or focus-regain recovery is claimed.

## 2026-11-06 — resumed continuation: current acceptance gaps

- The final native multicamera report contradicted the interrupted independent-look-at-ID import.
  Source now pairs position/look-at tracks by ordinal, evaluates look-at in `cache[i]`, and applies
  to `cache[position[i].MultiCameraNo]`. Corrected tests have not yet run in Unity.
- Eye-only held-wait refresh is now connected to actual session playback and normal eye evaluation
  applies timeline values before model advance. New sampler/session regressions need an engine run;
  WaitTap/WaitVoiceEnd, visibility, explicit Pause and material publication are not yet certified.
  Complete stateful eye rewind and procedural blink scheduling remain separate work.
- Tail/wind and BgColor2 helpers still lack live playback/solver/material binding; the BgColor2 carrier
  remains wrongly typed. Texture animation has no bound targets; stage-prefab/unit renderer visibility
  has partial integration only. Generated declarations are not implemented live systems.
- A new693-source snapshot now compiles all10 assemblies without errors or source drift. It is
  still not engine acceptance. The reviewed wait-entry eye partition bug is now corrected and
  direct entry regressions added; body/spring timing is separate. Arbitrary cross-cut/jump update
  semantics and full stateful eye rewind remain incomplete. A test-only linked spring enabled
  between preparation/solve case still needs execution before its production scheduling repair.
- Current source is newer than the recorded546/546 Unity baseline and both historical compilation
  snapshots. No current full-engine result or final cleanup readback exists yet. Fresh Python runs
  pass73/73 fidelity and53/54 capture/catalog (one optional compiler check skipped).
- Schema import gates have new25-case synthetic regression coverage, but generated carriers are
  not installed and runtime channels remain unimplemented. Streaming spring analysis rechecks only
  historical traces; terminal omissions and no focus-regain are explicit. Full Python tooling run
  now has100 discovered/99 passed/1 optional compiler check skipped, separate from73 fidelity tests.
- Reconciled completed dependency batches leave281 unprobed records (278 catalog-local) and397
  unresolved PPtrs; full feature-union/runtime coverage and individual payload integrity checks remain.
- Unity is running, but bridge discovery currently lists no instance and desktop state/image observation
  times out. No original editor restart or configuration change was made; isolated verification is
  pending. Natural camera-pan and focus loss/regain remain required, not replaced by fixed-step tests.

## 2026-11-06 — tail/ear pose-writer defect; broader integration in progress

- Natural gacha traces isolate automatic Animator writes after manual spring solving: baseline
  maximum late bone displacement59.1896 world units, IK-off alone58.2365, manual-only Animator
  ownership0 across831 paired samples and0 across816 in a repeat. Runtime isolation only, not
  final-build/official parity. Focus loss observed once; full Alt+Tab recovery still unverified.
  See `docs/TAIL_EAR_STABILITY_VERIFICATION.md`.
- Native SSR comment/companion completion wait, session-scoped audio and Teary/Twinkle clip clocks
  are integrated but need fresh engine verification. Old546/546 results predate these changes.
  Separate Python runs:73/73 fidelity passes; capture30 discovered,29 passed,1 optional compile
  check skipped. No aggregate or engine-success claim follows from those offline runs.
- Default debug live startup1083 changed to0; it was launching Tracen Ondo on Play. Explicit test
  selection remains. No paid draws, commits or pushes; prior dirty work preserved.
- Approved final live work covers settings/all worksheets/components/materials and consumers
  across the catalog, including features unused by1083. Historical61/62 was load smoke; its
  frames field was seconds and track counts were groups. Current queried game master has52
  has_live rows; re-query/hash the actual input snapshot rather than baking that denominator.
- Unity MCP may stop answering when the main window is unfocused (user-confirmed). Treat this
  as editor focus/pump readiness, not permission to restart or reconfigure the bridge.
- Still open: combined engine tests/captures/cleanup, shared live spring ordering/native dynamics,
  complete focus recovery, catalog census/import validation and prior documented fidelity gaps.

## 2026-11-05 — gacha functional sequence complete; fidelity gaps remain

- Full single/ten local sequences, native rarity banners, woodenTazuna/alternate introductions,
  distinct iron gates, explicit lineups and props now work structurally in-engine. Full suite546/546
  and Python73/73 pass. Two final906-frame single runs repeat exactly;2743-frame mixed-ten reaches
  completion with all result/banner indices. These are local verification, not official visual parity.
- Remaining: SSR comment overlay, NEW/piece/result-summary widgets; animated eye-highlight clips;
  sun shafts, move/radial blur, combined distance+height/radial fog; full cut-in DOF quality/focal-domain
  and bloom composition; EyeToonStep/LUT adapters; additional film/masked/exclusion redraw variants.
- Audio now decodes native gacha voice, ACB note schedules and fades, but ACF bus/category DSP/ducking,
  cue/voice arbitration, release envelopes, AISAC and cross-cut persistent ownership are incomplete.
- First Cheval face clips/locators/morphs and merged pupil arrays are active. Complete rendered face/
  expression parity and deterministic stateful rewind still require same-time official comparison.
- Invalid recursive beginCameraRendering captures were marked invalid; failed/incomplete EOF repeats
  remain failed evidence. Accepted recordings use normal camera target readbacks, no nested Render.
- UI callback/normal-preview/live-regression checks pass; visual layout/cross-layer review remains
  unverified through current image tools. No full official sequence comparison was acquired.
- Previous editor bridge/lock blocker was recovered. Recheck final cleanup after new work; current
  verification returns Edit mode, captureDelta0,timeScale1,no active replay. No commits or pushes.
- Detailed scope/provenance/results: `docs/GACHA_CONTINUATION_VERIFICATION.md`.

## 2026-11-04 — reported56.347-second teleport repaired; bounded scope

- The first slow-motion key no longer drops the motion clock's elapsed1× prefix. Native timing
  **0x4A47290 /0x49FAC40** and current official authored keys confirm the repair. Four alternating
  original/corrected91-frame replays verify the original multi-unit Position jumps disappear, with
  exact pose repeats and unchanged formation containers/camera/visibility. Evaluated rewinds agree
  exactly with sequential poses. Full Unity suite324/324 and Python73/73 pass.
- This does not establish complete native motion or rendering parity. Existing continuous interval
  arithmetic differs from native per-frame float accumulation/cache/fraction handling;
  `_isTimescaleDisabled` is not wired for other content (all affected keys arefalse). No verified new
  official same-cast pose/image at56.347 was captured; the game remained paused at142.557236 while
  its authored keys were read. Pixel repeat noise remains despite exact body/camera pose repeat.
- Skirt controllers remain initialized with finite transforms, but residual clipping/force/topology
  differences remain. Brightness, particle histories and other rendering gaps were not changed.
  Details and evidence: `docs/CHARACTER_TELEPORT_VERIFICATION.md`.

## 2026-11-04 — skirt layer added, face-shadow cause repaired

- **SkirtController is no longer missing.** Authored assets, native knee/ankle equations, linked plane
  constraints, direct unlinked rotations and explicit update ordering are implemented. All18 selected
  actors/180 skirt chains are bound.39 native instruction fixtures and180 live working-state comparisons
  pass their stated tolerances. Geometry crossings at116.98333 s drop1,807→67, or1,434→5 with the stricter
  filter, reproducibly. Residual intersections on dress32 remain; unrelated radius tweaks, inner-collider
  skipping, spring force/angle-limit/topology differences and full native cloth simulation are still open.
  See `docs/CLOTHING_COLLISION_VERIFICATION.md`.
- **Reported broad face shadows are repaired:** the missing FacialToon channel now supplies per-face
  lighting instead of the blanket GlobalLight body direction. Matching official inputs agree within
 2.98e-8; stable face-only A/B and60-frame playback show clear faces while hair/clothing shading stays.
  This does not claim all native eye/hair/facial-effect paths or complete rendering equality.
  See `docs/FACE_SHADOW_VERIFICATION.md`.
- Latest combined engine run307/307 passes, no skips; Python73/73 passes. The earlier297-test run had
  two test-only component failures; those fixtures were replaced with real-collider geometry and rerun.
- Remaining scene brightness/color/particle/camera differences are not solved by these changes. The
  exhaustive every-code/every-frame objective remains paused and unachieved.
- Current diagnostic cleanup is complete: download flag restored, task-only live-id override removed,
  editor verified in Edit mode. Older MCP/cleanup blockers below are historical.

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


### VRM 1.0 Live Guests — Remaining Scope Notes (2026-12-30)
- **Verified:** Win64 D3D11 URP Release playback and full 146 s 1080p30 capture of Live 1083 with Mai Sakurajima (`00_SchoolUniform.vrm`) in Center slot 0 (`0/4,347` thigh-capsule skirt intersections, all 5 vowels + blinks + springs + handheld mic verified).
- **Not yet verified / out of scope:** VRM 0.x import (intentionally rejected; VRM 1.0 only), multi-VRM simultaneous cast soaking across non-1083 lives, VRM desktop folder/file picker UX on Android builds (desktop-only `StandaloneFileBrowser`), and non-paired/non-hip-mounted skirt rigs (fall back to authored UniVRM spring solver).
