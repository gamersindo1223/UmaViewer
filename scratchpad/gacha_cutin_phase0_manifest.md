# Gacha CutIn — Phase 0 decode manifest (no-guess foundation)

Decoded from Unity AbList (353,663 entries), `dump_windows.cs` (52MB il2cpp dump), `decoded_windows\CutIn\`,
and IDA (`GameAssembly_rebased_fresh.dll.i64`, VA = 0x180000000 + RVA). All facts below are verified, not guessed.

## Architecture verdict
- The **gacha summon "live" animation IS the CutIn / `CutInTimelineController` subsystem** (`Gallop.CutIn.Cutt`),
  a self-contained sibling of the Live `Director`/`LiveTimelineControl` system already ported in UmaViewer.
- The per-character cut-in **timeline is a PREFAB** under `cutt/cutin/...` carrying a `CutInTimelineController`
  (+ `CutInTimelineWorkSheet`) component — exactly like the Live `.cutt` prefab.
- **There is NO `cutt/cutin/gacha` timeline.** The gacha reveal REUSES the character's existing cut-in timelines:
  the gacha cut-in classes (`GachaCutInR3SkillCutIn`) drive the per-character **skill cut-in** (`cutt/cutin/skill/chr{id}_001`).
  Gacha-specific bits = the gate door + flash reveal + camera pan/zoom layered on top.

## Confirmed asset paths (character id = chrXXXX, e.g. 1003 = Tokai Teio)
- Cut-in timeline prefab (reused by gacha): `cutt/cutin/skill/chr{id}_001/chr{id}_001`  (type `_3d_cutt`, a `.prefab` with the CutInTimelineController + worksheet). Common: `cutt/cutin/skill/cmn_001/cmn_001`.
  - Other cut-in sets exist too: `cutt/cutin/raceresult/res_chr{id}_001`, `cutt/cutin/outgame/*`, `cutt/cutin/set/*`, `cutt/cutin/campaign/*`, `cutt/cutin/training/*`.
- Body motion:   `3d/motion/cutin/chara/body/chr{id}_001/anm_cti_chr{id}_001`
- Camera motion: `3d/motion/cutin/chara/camera/chr{id}_001/anm_cti_chr{id}_001_cam`  (baked cut-in camera clip)
- Facial:        `3d/motion/cutin/chara/facial/chr{id}_001/anm_cti_chr{id}_001_{face,face_driven,ear,ear_driven}`
- Env scene (background only — sky/clouds): `3d/env/cutin/cutin{id}_{variant}/pfb_env_cutin{id}_{variant}_00` (238 scene folders; variants 00/02/10/13/16/20/23/26/30/40/43/46/50)
- Gacha effects: `3d/effect/gacha/pfb_eff_gacha_NNN` (gate/flash/sparkle; ~200 prefabs)
- Per-char motion SWAP: `3d/animator/ast_cutin_swap_motion`, `cutt/cutin/set/ast_set_swap_motion_data`, `3d/extensions/setcutincharamotionresourcepath` (resolved via `CutInCharaTypeMotionPathResolver`, native builders sub_1852BF680/7D0/920)
- Char name / banner UI: `gacha/charaname/rarity_{n}/gacha_chrname_{id}_01` (614), `gachaselect/{bannerId}/img_*` (1893)

## Binding mechanism (how a bundle's serialized MonoBehaviours bind to ported classes)
UmaViewer ports game classes under their ORIGINAL `Gallop.*` namespaces (e.g. `Assets/Scripts/umamusume/Gallop/Live/Cutt/`).
Unity binds a bundle prefab's serialized MonoBehaviour fields to the ported type **by field name** (Unity serialization).
The Live `LiveTimelineControl.Awake` self-registers: `Director.instance._liveTimelineControl = this` (LiveTimelineControl.cs:268).
=> For CutIn: port classes under namespace `Gallop.CutIn.Cutt` in `Assets/Scripts/umamusume/Gallop/CutIn/Cutt/`, mirror
field names VERBATIM from dump.cs, and have `CutInTimelineController.Awake/OnEnable` register with a new `GachaCutInScene` host.
Load via `Builder.LoadAssetPath("cutt/cutin/skill/chr{id}_001/chr{id}_001", parent)` (same as Live `Builder.LoadAssetPath`, UmaViewerBuilder.cs:1081).

## Data model = structural sibling of the Live timeline (port template)
dump.cs (`Gallop.CutIn.Cutt`):
- `CutInTimelineData` @489488 (ScriptableObject)  — top container (holds worksheets/keysArray)
- `CutInTimelineWorkSheet` @ decoded_windows\CutIn\CutInTimelineWorkSheet.cs — 42 channel list fields (offsets 0x40..0x188), field names authoritative (e.g. `_cameraPosKeys`, `_cameraLookAtKeys`, `_characterList`, `_soundList`, `_effectList`, … `AudienceModelList`, `_keysArray`)
- `CutInTimelineKey` @490263 (fields `_frame`@0x10, `_attribute`@0x14) ↔ Live `LiveTimelineKey`
- `CutInTimelineKeyWithInterpolateBase` @490457 (`InterpolateParameter[] _params`) ; `TimelineKeyWithInterpolate` @490520 ↔ Live `LiveTimelineKeyWithInterpolate`
- `TimelineKeyDataListTemplate<T>` @497193 ↔ Live `LiveTimelineKeyDataListTemplate<T>` (LiveTimelineWorkSheet.cs:130 — FindKeyCached/BinSearch/etc.)
- `TimelineKeyXxxData : TimelineKeyWithInterpolate` (e.g. `TimelineKeyCameraPositionData` @490534 fields setType/posDirect/posTransform/posTransformName/offset/bezierPoints/isPrev/isNextCPLink/IsValid/IsDisableLookAt)
- `TimelineKeyXxxDataList : TimelineKeyDataListTemplate<TimelineKeyXxxData>` @497237+ (trivial; just ctor)
- Channels enum `CutInTimelineKeyDataType` @490277 (79 members, 0..Max=79) — matches decoded_windows\CutIn\CutInTimelineKeyDataType.cs
- 79-channel breadth: camera(pos/lookat/fov/roll/param/motion/targetchara/layer/backGround/fovOffset), character(model/motion/color/shadow/parts/IK/collision/spring/eyeTarget/node/aura/motionBlend/alpha/dirt/hologram/screenMapping/scaleFactor/footSmoke/sweat), supervise(eye/eyebrow/mouth/eyeTarget), mini-character(model/motion/color/shadow/parts/wind/collision/spring), audience(data/charModel/charMotion/charColor), lights(light/additionalLight/multiLightShadow/blinkLight/mirrorScanLight/lightProjection/spotLight/lightShafts/uvScrollLight), env(fog/wind/reflection/backGround/backGround2D/cameraBackGround/cyalumeControl/choreographyCyalume/mobControl), fx(prefab/effect via prefab+event, postEffect/a2u*/maskCamera/stencilMask/word/charaProp/supportCard/monitorCameraEnable/multiCameraEnable/conditionCameraParam/timeScale)

## Gacha orchestration classes (dump.cs RVAs; VA=0x180000000+RVA) — Phase 4
- `GachaScene`@177974 (SceneBase), `GachaSceneController`@177981
- `GachaCutContext` (31 methods) — state; `ReservedCutIn` struct (sub_183A07F50 ctor); built via `qword_187055578` for the common cut
- `GachaCutBase` -> `GachaCutInBase`@176731 (Info@0x28, _startFrame@0x30, _subKey@0x34; Play 0x3201260, Update 0x32014C0, InitializeView 0x3201130)
  - `GachaCutInCmn`@176756 (.ctor(ctx,cutInPath) 0x32024D0), `GachaCutInSingleCmn`@176773, `GachaCutInFiveCmn`@176788
  - `GachaCutInCharaBase`@176807 (Play 0x3201880, SetUpCharaDefaultPos 0x3201F10) -> `GachaCutInGateStartBase`@176819, `GachaCutInR1`@176843 / `R2`@176858 / `R3_1`@176873 / `GachaCutInR3SkillCutIn`
  - Support: `GachaCutInSupportCmn`@176795, `GachaCutInSupport1/2 R/SR/SSR`
- `CutInOwnerGacha`@475771 (Owner; 13 methods/21 fields) — owns the gacha cut-in lifecycle
- gate/flash event params (decoded_windows\CutIn): `CuttEventParam_OnGachaGateAction` (ctor 0x4865400), `…CameraPanSettings` (0x4865410), `…CameraZoomOffset` (0x4865530); flash `GachaFlashHolder`/`GachaFlashSetter`/`GachaFlashCharaNamePlate`/`GachaFlashCharaComment`

## Controller (Phase 2) — decoded_windows\CutIn\CutInTimelineController.cs
`Initialize(groupId, tempParent, cameraRoot, isLoadForced)` (RVA 0x4834AC0) builds CameraRoot/CameraAnime/Camera nodes,
then InitializeSoundTimeline/InitializeCamera/InitializeFog/InitializeBackGround2D/InitializeTimelineSupportCard; per-frame
AlterUpdate dispatches channels (mirror Live `AlterUpdate_*`). `GetActiveWorkSheet` (sub_184840F60), `CalcRate` (sub_184827C80).

## UI (Phase 5) — already-wired Gacha tab is empty
`UmaViewerUI`: no `LoadGachaPanels` exists; "Gacha List" ScrollView (`Version2.unity:72380`) never populated. Mirror
`LoadLivePanels` (UmaViewerUI.cs:481) + `ShowLiveSelectPanel` (:631). Gacha button already toggles list visibility.
Model source = currently-loaded `Builder.CurrentUMAContainer` (user decision).

## Open decode items (do when porting the relevant phase)
- Exact `cutInPath` the gacha R1/R2/R3 pass (ReservedCutIn contents) — decode `GachaCutInR1.ctor` 0x3202D00 + `CutInOwnerGacha`.
- `CutInTimelineController` AlterUpdate per-channel dispatch order (decode 0x4834AC0 region) — Phase 2.
- Verify a loaded `cutt/cutin/skill/chr1003_001` prefab binds to the ported worksheet (channel key counts) — Phase 1 gate.

## PHASE 1 — DONE + VERIFIED (data model compiles + deserializes)
In-engine gate passed (play mode): loaded `cutt/cutin/skill/chr1003_001` prefab → `CutInTimelineController` bound →
`_data` (CutInTimelineData) bound → worksheetList=1, version 0.9. Per-channel key counts (chr1003 skill cut-in):
cameraMotionKeys=1, eventKeys=1, characterList=1, effectList=2, postEffectList=1; cameraPos/LookAt/Fov/Roll=0
(camera is driven by the baked `anm_cti_chr1003_001_cam` motion clip, not per-key camera channels — confirms Phase-0).
umamusume.dll: Tundra build SUCCESS, 0 CS errors.

Files (Assets/Scripts/umamusume/Gallop/CutIn/Cutt/):
- Foundation: CutInTimelineFoundation.cs (key bases, InterpolateParameter, TimelineKeyDataListTemplate<T>, enums),
  CutInTimelineController.cs (stub: _data + GetActiveWorkSheet — Phase 2 fleshes), CutInTimelineData.cs, CutInTimelineWorkSheet.cs (42 channels).
- CutInGapFill.cs: KeyDataValidValuePair<T> family (KeyBool/String/Float/FloatSlider/Vector2/3/Color/Int) + RotationType + runtime placeholders.
- CutInClusterStubs.cs: KeyVector4 + ~90 MINIMAL STUBS for heavy peripheral channels (full character sub-channel family,
  audience, prop, cyalume, mini-character, monitor, multicam, backgroundData, postEffect, maskCamera, backGround2D) +
  runtime placeholders (MonitorInfo/IKTargetInfo/MultiCamera/MonitorCamera/ModelController/CySpringCollisionComponent/etc.).
- Channels/*: field-faithful ports — camera pos/lookat/fov/roll/param/layer/backGround/motion/targetChara, event, sound,
  timeScale, fovOffset, blink/spot/lightShafts/lightProjection/mirrorScan, environment(light/fog/reflection).
- Shared/*: agent-ported group clusters (character/audience/prop/cyalume/mob/mini/multicam/monitor/support/stencil/uvscroll/...).

### PHASE-3 TODO (peripheral-channel fidelity — currently minimal stubs in CutInClusterStubs.cs)
The heavy peripheral channels bind their TOP-LEVEL key lists (counts correct) but their Data elements are EMPTY stubs
(: TimelineKeyWithInterpolate {}). Flesh out field-faithfully from dump_windows.cs when those channels matter:
- Character sub-channel family: TimelineKeyCharacter{Motion,Color,Alpha,Shadow,Parts,IK,Collision,SpringCollision,
  Dirt,Node,Aura,Hologram,MotionBlend,ScreenMapping,ScaleFactor,Eye,Sweat,FootSmoke}Data (+ Supervise{Eye,Eyebrow,Mouth}).
  NOTE: TimelineKeyCharacterMotionData is needed FAITHFULLY for Phase 2 single-summon (holds the body motion clip ref).
- Audience / prop / cyalume / mini-character / monitor / multicam / backgroundData / postEffect / maskCamera / backGround2D.
- 2 typo'd stub names mirror agent-generated refs (fix the refs + rename): `TimelineaKeyAudienceModelColorData`
  (→ TimelineKeyAudienceModelColorData) in Shared/TimelineAudienceCharacterGroupData.cs; `SuppotCardUpdateInfo`.
- enum value TODOs (verify via IDA): TimelineKeyAttribute, CutInInterpolateType, RotationType, FootSmokeType, PlayRequireType, MaterialType, GroundType, Direction.

### Phase-1 process learnings (for resuming)
- CutIn code is in the **umamusume.dll** asmdef (Assets/Scripts/umamusume/), not Assembly-CSharp. Compile errors show as
  "## Script Compilation Error for: ... umamusume.dll" in Editor.log; success = "Tundra build success" + "CopyFiles umamusume.dll".
- `refresh_unity` was flaky (MCP disconnect/recover w/o importing). RELIABLE recompile: execute_code →
  `AssetDatabase.Refresh(ForceUpdate); CompilationPipeline.RequestScriptCompilation();` then read Editor.log latest "## Output:" block.
- AbList / UmaAssetManager need PLAY MODE (UmaViewerMain.Instance is null in edit mode). Editor spams pre-existing harmless
  NullRefs (UmaViewerUI.Update:153, CameraOrbit, PoseManager) when no model loaded — ignore.
- The parallel data-model workflow (wf_c4413680-966) kept tripping the Anthropic session/weekly limit (~8 channels/window);
  finished by hand in the main loop. ~37 agent files + ~7 hand-authored files.

## PHASE 2 + UI — DONE + VISUALLY VERIFIED ✅ (gacha cut-in plays on the loaded character)
VERIFIED end-to-end in-engine: loaded chr1003 (Tokai Teio, base costume "00"), clicked-equivalent
GachaCutInController.PlayGachaCutIn(SingleSummon) → character plays the cut-in body+facial motion, the cut-in
CAMERA frames it (AnimationCamera enabled, pos ~(-1.1,1.07,1.91)), the cut-in ENV scene renders behind.
Capture: Assets/Screenshots/gacha_cutin_chr1003_start.png (Tokai Teio dynamic summon pose, cut-in framing, sky/cloud env).

CRITICAL FIX (UmaViewer core bug, unblocked cut-in playback): UmaAssetManager.LoadAB NRE'd on hash-deduped
bundles — the cut-in body/face/camera clips share ONE physical file, but LoadAB tracks by entry NAME, so loading
the 2nd name returned null ("same files already loaded") and then deref'd bundle.name. FIX (UmaAssetManager.cs):
added a `LoadedByPath` (filePath→bundle) reuse map + a `return false` guard on null bundle. Generally beneficial.

Character-load note for scripted tests: the per-character cut-in needs the BASE costume id "00" (non-generic,
resolves bdy{id}_00/pfb_bdy{id}_00); the generic costume ids in Main.Costumes (e.g. "100301_0_00") need
height/shape/bust body variants not present locally → "No body, can't load!". The real Characters-tab UI handles this.

(prior heading kept for history:) PHASE 2 + UI — CORE BUILT + COMPILES
Goal reached: the **Gacha tab now plays a character's summon CUT-IN on the currently-loaded character**, built on
UmaViewer's PROVEN animation path (no risky full-controller port needed for the core).

Key insight: UmaViewer's `UmaContainerCharacter.LoadAnimation(clip)` already faithfully plays cut-in clips — its
non-loop "if Cut-in, play immediately" branch auto-derives + loads the `_face`/`_ear`/`_cam` clips from the body
clip path (`/body`→`/facial`,`/camera`), which is EXACTLY the `3d/motion/cutin/chara/{body,facial,camera}/chr{id}_001/...`
layout. So motion+facial+cut-in-camera = one `LoadAnimation(cutinBody)` call. Verified the clips load (body/cam/face, 1.17s).

Files added/edited (Assembly-CSharp):
- NEW `Assets/Scripts/GachaCutInController.cs` — `GachaCutInController.PlayGachaCutIn(GachaCutInSequence)`:
  resolves charaId from `Builder.CurrentUMAContainer.CharaEntry.Id`; loads+instantiates the cut-in env scene
  (`3d/env/cutin/cutin{id}_*/pfb_env_cutin{id}_*_00`, verified spawns `_GachaCutInEnv`); calls `chara.LoadAnimation(cutinBody)`
  (`3d/motion/cutin/chara/body/chr{id}_001/anm_cti_chr{id}_001`) → body+facial+ear+cut-in camera. enum GachaCutInSequence{SingleSummon,R1,R2,R3Skill}.
- EDIT `UmaViewerUI.cs` — added `public ScrollRect GachaList` + `LoadGachaPanels()` (mirrors LoadLivePanels): finds the
  (previously-empty) "Gacha List" ScrollRect at runtime, adds 4 entries wired to `GachaCutInController.PlayGachaCutIn`.
  VERIFIED: at init the tab populates with 4 entries (content.childCount=4).
- EDIT `UmaViewerMain.cs` — calls `UI.LoadGachaPanels()` right after `UI.LoadLivePanels()` (init).

VERIFIED in-engine: types compile (umamusume.dll + Assembly-CSharp clean), Gacha tab populates (4 entries), env spawns,
cut-in clips load. NOT captured on-screen: full playback — blocked because no character MODEL would build in this automated
session. Root cause is environment, not the feature: (a) scripted `Builder.LoadUma(...)` produced an empty container
(children=0) even with body/head bundles preloaded — the costume→body resolution wants the real UI flow; (b) after repeated
recompiles the play session degraded (UmaAssetManager destroyed, UmaViewerUI.Update NullRef spam). chr1003 model IS present
(bdy1003 bundles exist) — loading via the normal Characters-tab UI then clicking a Gacha entry will play the cut-in.

HOW TO TEST (user): Play → Characters tab → load any character (e.g. Tokai Teio) → Shows panel → Gacha tab → click an entry.

## PHASE 3 (effect channel) — DONE + VERIFIED ✅ ; dedup fix HARDENED
- UmaAssetManager dedup fix HARDENED (recheck of "the duped hash"): UnloadAssetBundle is now refcount-aware
  (only Unload()s a hash-deduped bundle when no other name/NeverUnload references it) + clears LoadedByPath; UnloadAllBundle
  rebuilds LoadedByPath to the surviving NeverUnload set. Compiles clean.
- The cut-in timeline EFFECT channel is now DRIVEN. New files: CutInEffectChannel.cs (faithful TimelineKeyEffectData :
  TimelineKeyTransformData + TimelineKeyEffectDataList with the direct `_prefab` GameObject ref + TimelineKeyTransformData/
  CutInTimelineAttachData base chain + enums; replaces the 2 empty stubs in CutInClusterStubs.cs) and GachaCutInDriver.cs
  (MonoBehaviour: time->frame@30fps, per effect group find current key, edge-trigger play/stop; mirrors LiveEffectController.Drive).
  GachaCutInController.StartEffectChannel reads the cut-in worksheet off the prefab ASSET (no full-scene instantiate) and
  spawns ONLY the effect prefabs.
- VERIFIED in-engine (chr1003 skill cut-in): effectList=2 groups, both `_keys._prefab` deserialized
  (pfb_eff_cutin_01_001 / _002), driver spawned both (_GachaFx_*), pfb_eff_cutin_01_002 ACTIVE + EMITTING particles.
  Capture: Assets/Screenshots/gacha_cutin_chr1003_fx.png. (These skill-cutin "seasons" effects are subtle/base-positioned;
  the flashy GACHA sparkle/gate is the separate 3d/effect/gacha/* set = Phase 4.)
- Decode workflow wf_4f879aa7-42e produced the full Phase-3/4 spec (effect data classes, CutInTimelineEffectController,
  LiveEffectController template, CutInTimelineController per-frame dispatch, gacha gate/flash set). Output saved by the run.

## PHASE 4 (gacha gate / rarity / name-plate / audio) — BUILT + VERIFIED ✅ ("do everything")
The full gacha SUMMON reveal now plays from the Gacha tab on the loaded character. GachaCutInController rewritten:
- GATE DOOR per rarity (R1/SingleSummon=normal, R2=sr, R3=ssr): instantiates `3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_gate00_{rarity}`
  + plays gate-open `3d/motion/gacha/bg/type00/anm_gac_type00_chr_gate_001_bg_gate_open01` (legacy Animation, best-effort).
  VERIFIED visually distinct: normal=silver door (gacha_reveal_normal.png), ssr=ornate rainbow door (gacha_reveal_ssr.png).
- CHARACTER REVEAL: the cut-in (body+facial+baked cut-in camera via LoadAnimation) + the Phase-3 effect channel (GachaCutInDriver).
- NAME-PLATE: a runtime ScreenSpaceOverlay Canvas (gold=ssr / purple=sr / blue=normal) showing "{CharaName} [RARITY]" —
  approximates the Cygames FlashPlayer name-plate (GachaFlashCharaNamePlate), which is a proprietary 2D vector-anim runtime
  UmaViewer does NOT have. VERIFIED rendering: gacha_full_ssr.png shows "Tokai Teio [SSR]" gold plate.
- AUDIO: best-effort UmaViewerAudio.ApplySound/Play of sound/s/snd_sfx_gacha_{id}01 (CRI; guarded).
- CleanupAll tears down gate+env+nameplate+driver on replay/switch.

NOT built (genuinely out of viewer scope / blocked): the Cygames FlashPlayer 2D cards (name-plate vector anim + R3 voiced
comment card) — proprietary 2D runtime, approximated by the Unity overlay above; the exact door-burst effect-ID constants
(GACHA_EFFECT_GATE_DOOR_*_ID) — IDA database was locked this session (couldn't reopen GameAssembly_rebased_fresh.dll.i64),
and the gate ENV scene already carries the door visual so the separate burst effect is a minor flourish (TODO: IDA .cctor read
of the GachaCutIn settings class @ dump line ~176310 when IDA is available).

### Decoded reference (Phase 4) — largely 2D-FlashPlayer + gacha-data (kept for future fidelity)
Decode (workflow wf_4f879aa7-42e agent gacha-fx): the gacha "summon" = a CutIn (2D FlashPlayer cards + 3D chara + .cutt).
The 3D part (chara + camera + facial + env + effect channel) is what UmaViewer can show — ALREADY DONE (Phases 2-3).
The gacha-SPECIFIC layer is mostly NOT 3D and needs gacha RESULT data a viewer doesn't have:
- R1 vs R2 vs R3 differ ONLY by: FLASH_NAME (a 2D FlashPlayer card — GachaFlashCharaNamePlate for R1/R2, GachaFlashCharaComment
  voiced card for R3), audio cue (CUE_NAME_R1/R2/R3), TAP_IGNORE_TIME, and (R3) tap-to-skip + voice-end wait. Same code path R1/R2.
  => requires the Cygames FlashPlayer 2D-overlay subsystem (NOT in UmaViewer) + the drawn-card data.
- GATE (door before the chara): rarity-driven env prefab `3d/Env/Gacha/gacha_chara{NN}/pfb_env_gacha_chara{NN}_gate{NN}_{rarity}`
  + gate-open motion `3d/Motion/Gacha/BG/Type00/anm_gac_type00_chr_gate_001_bg_gate_open01/02` + per-rarity door-burst effect
  prefabs indexed by metadata const IDs GACHA_EFFECT_GATE_DOOR_NORMAL/GOLD/RAINBOW_ID, GACHA_EFFECT_GATE_NAME_GOLD/RAINBOW_ID
  (the actual int values are static-cctor metadata constants — need an IDA decompile of the GachaCut* .cctor to read them).
  GachaRarityType_Door {Random,Normal,Gold,Rainbow}; GachaRarityType_Gate {Random,ALongShotStar,TheFavoriteStar(/_Gold/_Rainbow),
  EclipseFirstTheRestNowhere(/_Gold/_Rainbow)}.
- Orchestration: GachaCutContext (card list + 4 rarity enums + holders), GachaCutInHelper (RaceSkillCutInHelper: WaitTap/
  WaitVoiceEnd/gate camera-pan+zoom+action callbacks). Asset templates: effect `3d/Effect/Gacha/pfb_eff_gacha_{0:000}`,
  gate env above, flash `pf_fl_gacha_chara_comment00` / `pf_fl_gacha_icon_new00`, chara motion `3d/Motion/Gacha/{Body|Camera|...}/Type{NN}/{name}`.
ASSESSMENT: a faithful Phase 4 = port the 2D FlashPlayer + fabricate gacha-result data + per-character gate env scenes +
IDA-read the effect-ID constants. Large, UI-coupled, and only marginally viewable in a model viewer. The 3D gacha cut-in
(the centerpiece) is delivered. A tractable viewer increment IF wanted: IDA-decode the GACHA_EFFECT_GATE_*_ID values, then
spawn the door-burst sparkle (3d/Effect/Gacha/pfb_eff_gacha_{id}) + the gate env per rarity to differentiate the 4 UI entries.

### REMAINING for full fidelity (Phases 3-cont/4/6) — not yet built
- Phase 3: gate door + flash reveal + `3d/effect/gacha/pfb_eff_gacha_*` sparkle, driven by the cut-in timeline's
  effectList/event channels (these DESERIALIZE already — effectList=2 for chr1003 — but TimelineKeyEffectData/TimelineEffectData
  are minimal stubs; flesh out their fields from dump.cs, then a lean per-frame effect-spawn driver like LiveEffectController).
- Phase 4: GachaCutIn* orchestration + rarity variants (R1/R2/R3 differ by gate flags + flash UI) — the 4 UI entries
  currently all play the same core cut-in; wire per-rarity gate/flash. Decode GachaCutInR1/R2/R3.Play + GachaCutInHelper via IDA.
- Phase 6: peripheral-channel field fidelity (CutInClusterStubs.cs), feature toggles, full A/B vs in-game gacha, CLAUDE.md doc.
