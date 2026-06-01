# Live-show Props — Steps Done (Stage 1083, トレセン音頭 / Tracen Ondo)

Goal: make missing live-show props (mic, fans, drumsticks, taiko) load, attach, and
behave on stage 1083 — without disturbing the working character animation.

Authoritative references used:
- Reconstructed game code: `D:\coding-essentials\project\Il2cppDumperUmamusume\decoded\` (Props/, MaybeUseful/).
- Verified game data (UnityPy from the real bundles): `son1083_stage_objects.md`, `EXTRACTION_RESULT_1083.md`, `dump_props_settings.py`.

---

## 1. Investigation
- Found UmaViewer renders characters fine but **never creates live props** — `UmaContainerProp.LoadProp` only ran from the manual UI, never during a live.
- Resolved the long-standing blocker: a prop's asset comes from `LiveTimelineData.propsSettings.propsDataGroup[]` (already deserialized by UmaViewer, never read at runtime). Path format:
  - chara prop → `3d/chara/prop/prop{major:d04}_{minor:d02}/pfb_chr_prop{major:d04}_{minor:d02}`
  - common prop → `3d/env/live/common/prop/pfb_env_live_cmn_prop{propsName}`
- Timeline `propsID` is an **index** into the per-character prop list, not an asset id.

## 2. Phase 1 — Timeline data plumbing
- Added `LiveTimelineKeyPropsData` + `LiveTimelineKeyPropsAttachData` (+ list/group types) with exact game field names.
- Added `propsList` / `propsAttachList` to `LiveTimelineWorkSheet` so the `.cutt` bundle deserializes them.
- Added a `[Props]` diagnostic (gated by `UmaViewerBuilder.VerboseStageLog`) dumping each `propsDataGroup` + conditions + AbList resolution.

## 3. Phase 2 — Prop component + manager + creation
- `LiveProp` (MonoBehaviour): caches renderers/materials, attaches to bones, visibility, material driving.
- `PropsManager`: per-character prop list, condition-evaluated creation (`CharaPosition`/`CharaId`), `TargetPropsAction` fan-out.
- `Director`: owns `PropsManager`, creates props after the timeline/locators are set up, drives `AlterLateUpdate`.
- `UmaContainerCharacter.FindBoneByName` added for attach-bone lookup.

## 4. Phase 3 — Per-frame driving
- `LiveTimelineControl.AlterUpdate_Props` + `AlterUpdate_PropsAttach` (mirroring `AlterUpdate_ObjectControl`), firing `OnUpdateProps` / `OnUpdatePropsAttach` → `PropsManager`.
- Drives visibility + interpolated color/toon/outline/emissive; keeps bundle shaders (drives uniforms via `Shader.PropertyToID`).

## 5. Test harness
- `UmaViewerMain.DebugAutoLoadMusicId = 1083` auto-loads on Play.
- `UmaViewerUI.DebugAutoLoadLive` builds a **cached** roster (cycles charaIds 1017/1038/1041/1054) to avoid the synchronous voice-download freeze. Set the id to 0 to disable.

## 6. Verified live (Unity MCP)
- 6 props spawn from the song data, attach to the correct hands; **character animation preserved** (Animator/Animation intact).
- Confirmed deserialization against the real bundle (`dump_props_settings.py`): the `propsName='1024'` seen on chara groups is genuine game data (chara props resolve by major/minor), not a bug.

## 7. Correctness fixes (from user feedback + `son1083_stage_objects.md`)
- **Drumsticks** were both collapsing onto one hand: the `propsAttachList` key uses `_propsId = -1` (all props) → I now skip the broad `-1` re-attach so each stick keeps its creation hand (group4→Hand_R, group5→Hand_L). Verified: one stick per hand.
- **`prop003` = the taiko drum on a stand** (hierarchy `…/pfb_env_live_cmn_prop003/taiko_stand/adjust/taiko_node/taiko`; the "microphone" label was wrong). Common props (`isCharaProps=false`) are not bone-attached — they're placed in the scene.
- **Taiko not showing**: it was frozen near world origin (position captured before the formation settled). Fixed to **track the drummer's root position each frame** (+Y offset compensates the prefab's internal drop so the drum sits at ground), so it stays at the drummer's spot and is in view. Offset/rotation are tunable (`_commonPropOffset` = (0,5.7,0), `_commonPropEuler` = (0,-45,0)).

## 8. Taiko / common-prop placement (user-verified)
- Discovered `prop003` (`pfb_env_live_cmn_prop003`) is a **taiko-on-a-stand** (child mesh `taiko`), the drummer's portable drum — distinct from the big static **`yagura_001`** tower baked into the stage prefab (`yagura_001` loads & renders on its own; no code needed).
- Common props (`isCharaProps=false`) are placed in the scene, not bone-attached. Iterated the placement:
  - Anchor to the drummer's **`Position`** skeleton bone (the container root stays at origin; the formation drives `Position`).
  - **Position only** + a **pure world-Y yaw** (`_commonPropYaw=90`) so the drum stays upright and faces the audience. Overriding full rotation tipped it over ("flipped"); the prefab is authored upright-but-sideways.
  - Frozen once placed (inanimate) so it doesn't roam/bob with the dancer.

## 9. Taiko placement — faithful to the decompiled `Director.CreateProps` chain
Reworked against the **corrected** ground truth (`decoded/Props/PropsCreation.cs` +
`son1083_stage_objects.md` §6c/§6d, which **supersede** an earlier wrong "prop003 not used in
1083" claim). Verified facts:
- **prop003 IS used in 1083** — `propsDataGroup` propsID 0: `propsName="003"`, `isCharaProps=0`
  (common), `attachJointNames=["Mic_Attach_00"]`, condition center/position 2. It is the
  **drummer's taiko**, distinct from the static baked `yagura_001` tower (§6b).
- **Attachment is decided by `attachJointNames`, NOT by `isCharaProps`** (§6d correction). A
  common prop still mounts to a character node. So prop003 attaches to **`Mic_Attach_00`**.
- The timeline `propsAttachList` then offsets it: `Mic_Attach_00`, propsId 0, **offsetPos
  y=+5.7, rot y=-45°**.

Implementation:
- `PropsManager.CreateProps` now parents **every** prop under the character and calls
  `StartAttach(attachJointNames)` whenever `attachJointNames` is non-empty (dropped the old
  `isCommon`→scene-root branch and the world-Y-yaw placement hack entirely).
- UmaViewer's character model **lacks `Mic_Attach_00`** (the game's model has it; `Hand_Attach_R/L`
  do exist). `LiveProp.ResolveAttachTarget` **synthesizes** a missing `Mic_Attach_*` node as a child
  of the character **root** at identity (origin) — where the game has it. The container root stays
  at world origin (the formation drives the elevated `Position` bone, so the drummer/yagura sits
  ~5.5–6 m up), so attaching at root + the `y=+5.7` offset lifts the taiko to the drummer's platform.
- `LiveProp.SetScale()` (port of `Props.SetScale` RVA 0x7F7803C) drives the **`adjust`** node
  via `AdjustmentData` = `TargetOffset + Vector3.Scale(OffsetRange, TransformRate)` (÷ body scale
  if `_isInfluenceOfCharaHeight`, false here). The serialized `Gallop.Live.Props` on the bundle
  prefab is a missing script in UmaViewer, so `BuildAdjustmentData()` rebuilds `_adjustmentDataArray`
  from rig-node names via `KnownAdjustmentNodes` (`adjust` → OffsetRange (0,0.715,0),
  TransformRate (1,1,1), TargetOffset (0,-0.098,0), TaikoPlacement.md §3).
- **Verified live (play 1083):** hierarchy
  `Chara_1041_0002_00_00 / Mic_Attach_00 / pfb_env_live_cmn_prop003_2 / taiko_stand / adjust / taiko_node`;
  prop root `localPosition=(0,5.7,0)` `localRot=(0,-45°,0)` (exactly the propsAttachList base key);
  `adjust.localPosition=(0,0.617,0)` (exactly SetScale). 18 characters animating; no code errors.

### 9a. Corrected placement — `AdjustmentData` drives the `adjust` node (supersedes the surface-lift workaround)
Authoritative source: `decoded/MaybeUseful/TaikoPlacement.md` (the user's deep decompile pass).
**Root-cause correction:** `Props.SetScale`'s `AdjustmentData` targets the **`adjust`** node
(Transform PathID 40160834584164423), **not** `taiko_node`. `SetScale` **SETS**
`adjust.localPosition = TargetOffset + OffsetRange·rate = (0,0.617,0)`, overriding the prefab's
authored `(0,-0.75,0)`. That raises the whole `adjust → taiko_node(+0.72) → taiko` subtree so the
**drum rides on top of the stand** (~+1.337 within the prop), while the sibling **`base` mount
stays at the prop origin (the deck)**. So the correct geometry is *native* — no lift, no reorder.
- The earlier "drum too low / a support is on top of the drum" was **entirely** the wrong-target
  bug (driving `taiko_node` left the drum at ~−0.13, below `base`). The `ComputeSurfaceLift` /
  `ApplySurfaceLift` / `MoveSupportBelowDrum` workarounds were band-aids for that and have been
  **removed** (they compute to no-ops once `adjust` is driven correctly).
- **Verified live (play 1083, screenshot):** `adjust.localPosition=(0,0.617,0)`; stacking bottom→top
  = `base` world `[5.70,6.25]` (mount on deck ≈5.73) → `adjust`/post `[6.01,6.81]` → drum `≈[6.64,7.43]`
  (top). Prop root back at the faithful `(0,5.7,0)` (no lift). Drum on top, support below, beside the
  drummer — matches the in-game reference and the user's #8. 0 compile errors.
- **Animated attach offset** (`TaikoPlacement.md` §3): the taiko's `propsAttachList` entry has **28
  keyframes** (base `(0,5.7,0)`/rot `(0,-45°,0)`, x drifting −2.94…+0.66, z swinging to −6.17/−6.94).
  `LiveTimelineControl.AlterUpdate_PropsAttach` now **interpolates** the offset between the active key
  and the next (`Vector3.Lerp` pos/scale, `Quaternion.Slerp` rot, gated on `next.interpolateType != 0`),
  mirroring the render dispatcher and the game's `AlterUpdate_PropsAttachControl`. The first animated
  key is at frame ~2073 (~34 s in); before that the offset holds the base `(0,5.7,0)`.
- **`settingFlags` is a per-character bitmask** `1<<charaIndex` and `propsId` the per-chara prop index;
  the three lists correlate **by `propsId`, not array index** (`TaikoPlacement.md` §0). Taiko =
  `settingFlags 4` (center, idx 2) + `propsId 0`. Already handled by `TargetPropsAction`; hardened
  `PropsManager.CreateProps` so a passed-condition group that **fails to load still reserves its index
  slot** (`Add(null)`), keeping `list[propsId]` aligned (else the taiko's propsId-0 keyframes could
  drive the wrong prop).
- **`SetAttachData` localScale** (`Props.cs:450-455`): on attach, when `!_isInfluenceOfCharaHeight`,
  `LiveProp` now sets `localScale = 1/parent.lossyScale` (× the timeline offsetScale) so a prop keeps
  its authored world size regardless of the attach bone's scale. No-op for the taiko (Mic_Attach at the
  chara root, lossyScale 1); matters only for bone-attached props.
- **Not implemented (benign):** `copyPositionJointName` (no 1083 prop uses it — the taiko's is empty);
  the `propsId == −1` broad re-attach is still skipped (UmaViewer drumstick fix, §7).
- **Collider strip:** the taiko bundle prefab ships `MeshCollider`s on its drum/stand/legs, which
  showed as green collider gizmos in the Scene view. Props are purely visual in UmaViewer, so
  `LiveProp.Initialize` now `Destroy`s every `Collider` in the prop subtree on load (applies to all
  props). Verified: the prop's meshes have no `MeshCollider` after load → no wireframe gizmos. (The
  separate green dots in the Scene view are the **AI Navigation/NavMesh** gizmo overlay — a Scene-view
  display toggle, unrelated to the prop and not shown in-game.)

## 10. Notes / remaining
- The 34 festival **set pieces** (uchiwa, kantō poles, balloons, speakers, LEDs, transitions) live in the worksheet `objectList` and are driven by the **existing** `AlterUpdate_ObjectControl` (if present in `StageObjectMap`) — separate from the prop system.
- Phase 4 (not done): prop AnimationClip scrubbing, CySpring (jiggle), shadow-caster clones, prop directional-light.

## 11. HANDOFF — current status & guidance for the next agent

**Status: the Stage-1083 taiko prop is COMPLETE and faithful** (verified live + a 5-dimension
adversarial review, 0 blockers). The drum-on-stand rests on the yagura deck beside the center
drummer with the timeline-animated attach offset; character animation is untouched (props are
purely additive). Authoritative reference for the taiko is
`decoded/MaybeUseful/TaikoPlacement.md` (read it first).

### Files (prop system)
- `Props/Props.cs` — thin, behaviour-free `Gallop.Live.Props` data shim. Exists ONLY so Unity binds
  the prop bundle's serialized `Gallop.Live.Props` component (class-identity binding) and exposes its
  real `_adjustmentDataArray` / `_isInfluenceOfCharaHeight`. No lifecycle methods — never add any.
- `Props/LiveProp.cs` — the prop MonoBehaviour: `Initialize` (cache renderers/materials, strip
  Colliders, `BuildAdjustmentData`, `SetScale`), `StartAttach`/`ChangeAttach` (parent under the
  joint + offset + `AttachBaseScale` 1/lossyScale), `BuildAdjustmentData` (reads the bound
  `Gallop.Live.Props._adjustmentDataArray`; falls back to `KnownAdjustmentNodes` only if unbound),
  `SetScale` (drives the `adjust` node), `ChangeRenderState` + material driving (`_AmbientColor` for
  Common, shadows from key).
- `Props/PropsManager.cs` — per-chara ordered prop lists, condition eval (`CharaSatisfiesGroup`),
  `CreateProps` (instantiate + Initialize + StartAttach; **every** skip path reserves the index
  slot so `list[propsId]` stays aligned), `TargetPropsAction` (`settingFlags` = `1<<charaIndex`
  bitmask, `propsId` indexes the per-chara list), `ApplyPropsUpdateInfo`/`ApplyAttach` fan-out.
- `Cutt/LiveTimelineControl.cs` — `AlterUpdate_Props` (render/colour) + `AlterUpdate_PropsAttach`
  (attach offset, **interpolated** between keyframes: Lerp pos/scale, Slerp rot); fires
  `OnUpdateProps`/`OnUpdatePropsAttach`. Called from `AlterLateUpdate` (~line 348).
- `Cutt/LiveTimelineDataList/LiveTimelinePropsData.cs` + `LiveTimelinePropsAttachData.cs` — key
  classes; field names mirror the game (dump.cs) so the `.cutt`/worksheet bundle deserializes them.
- `Gallop/Live/Director.cs` — owns `PropsManager`, calls `CreateAllProps(data)` after load, drives
  `PropsManager.AlterLateUpdate`.
- Data comes from `LiveTimelineData.propsSettings.propsDataGroup` (which props) + worksheet
  `propsList` (render) + `propsAttachList` (attach). **The three lists correlate by `propsId`,
  NOT array index** (TaikoPlacement.md §0).

### Data flow
`Director.CreateAllProps` → `PropsManager.CreateProps(charaIdx, groups)` [condition → instantiate →
`LiveProp.Initialize` → `SetScale`; `StartAttach(attachJointNames)`] · then per-frame:
`LiveTimelineControl.AlterLateUpdate` → `AlterUpdate_Props`/`AlterUpdate_PropsAttach` → events →
`PropsManager.ApplyPropsUpdateInfo`/`ApplyAttach` → `TargetPropsAction` → `LiveProp.ChangeRenderState`/`ChangeAttach`.

### De-hardcoded — AdjustmentData now read from the bundle (no runtime hardcode)
The prop prefab carries a serialized `Gallop.Live.Props` MonoBehaviour. It previously loaded as a
**missing script** ONLY because UmaViewer named its port `LiveProp` and never declared a
`Gallop.Live.Props`. **Bundle MonoBehaviours bind by CLASS IDENTITY** — assembly `umamusume`
(`umamusume.asmdef`) + namespace + class name — **NOT by `.meta` GUID** (verified: the existing
`Gallop.Live.Cutt.LiveTimelineControl` / `Gallop.AssetHolder` ports bind the same way despite
arbitrary local GUIDs; their serialized bundle data deserializes by matching field names against
the bundle's embedded typetree). So `Props.cs` now declares a thin, **behaviour-free**
`Gallop.Live.Props : MonoBehaviour` data shim with the game's serialized layout (`[SerializeField]
AdjustmentData[] _adjustmentDataArray` + `_isInfluenceOfCharaHeight` + two unused arrays; nested
`[Serializable] class AdjustmentData { Transform; Vector3 OffsetRange; Vector3 TransformRate; int
TargetNode; Vector3 TargetOffset }`). Unity binds the bundle component and
`LiveProp.BuildAdjustmentData` reads the **real** `_adjustmentDataArray` off it —
`AdjustmentData.Transform` auto-resolves to the actual `adjust` node and the offsets are the
authentic bundle values. **No AdjustmentData values are hardcoded in the runtime path.**
- **Verified live (play 1083):** the prop carries a *bound* `Gallop.Live.Props` (not a missing
  script) with `_adjustmentDataArray[0]` = { Transform→`adjust`, OffsetRange (0,0.715,0),
  TargetOffset (0,-0.098,0), rate 1, IsInfluenceOfCharaHeight false }; `adjust.localPosition`
  driven to (0,0.617,0). 0 compile errors.
- **Fallback (safety net only):** `LiveProp.KnownAdjustmentNodes` keeps the same values keyed by
  node name; used ONLY if the `Props` component fails to bind (typetree drift / a prop with no
  Props component). A `[Props] … not bound — used hardcoded KnownAdjustmentNodes fallback` warning
  fires if it ever triggers. **Keep it** — it is the robustness net, not the primary source.
- The only remaining literal *identifier* is the `"Mic_Attach"` node-name prefix (the synthesized
  attach node, since UmaViewer's chara model lacks it) — a game node name, not a placement value.
  All placement numbers are data-driven (timeline `propsAttachList` keyframes; `localScale` from
  `parent.lossyScale`; the lone `0.0001f` is a divide-by-zero guard). Earlier arbitrary
  surface-lift/yaw constants were removed (see §9a).
- **Key insight for the next agent:** any other game MonoBehaviour that currently shows as a
  missing script on a bundle asset can be bound the same way — declare a matching
  `namespace`+class in the `umamusume` assembly with `[SerializeField]` fields named per `dump.cs`;
  Unity deserializes it. GUIDs are irrelevant for AssetBundle binding.

### Verify
`UmaViewerMain.DebugAutoLoadMusicId = 1083` auto-loads on Play (set 0 to disable — it is a TEST
harness, currently ON). Wait for `LiveScene` to settle, then PAUSE (scene animates → snapshots are
inconsistent otherwise). Find `pfb_env_live_cmn_prop003_2`; expect `adjust.localPosition≈(0,0.617,0)`,
`base` mesh bottom ≈ deck (~5.7), drum on top (~6.6–7.4), prop root at the base offset `(0,5.7,0)`.
Confirm all 18 `Chara_*` still animate. The animated offset moves the drum after frame ~2073 (~34 s).

### Remaining (Phase 4, not done)
Prop `AnimationClip` scrubbing (`LiveProp.UpdateAnimation`/`StopAnimation` are stubs), CySpring
(jiggle), shadow-caster clones, prop directional-light (`AlterUpdate_Props` forces
`UseDirectionalLight=false`), and the emissive-scroll consumer. Also: `propsId == −1` broad re-attach
is deliberately skipped (drumstick double-attach fix, §7); full `−1` fan-out would need each prop's
creation-time hand honored instead of dropping the key. `copyPositionJointName` is unimplemented (no
1083 prop uses it). The color slot is chosen by Toon-vs-Normal (shader-name heuristic) rather than the
spec's Common-vs-Chara (`isCharaProps`) — coincides for 1083; revisit if a non-toon chara prop tints wrong.

### MCP / environment gotchas
The UnityMCP bridge **throttles/idles when the Editor window is unfocused** — `refresh_unity`
recovers it; if it stalls, ask the user to click into the Unity Editor. Instance IDs change every
play session (re-find by name). `find_gameobjects` is **exact-name** match. `execute_code` is broken
on this instance — use the structured MCP tools only. Screenshots via `manage_camera`
(`capture_source:"scene_view"` for collider gizmos; `game_view` + `view_position`/`view_target` for
positioned shots).
