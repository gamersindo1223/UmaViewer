# AnimateToUnity (An2U) / FlashPlayer port guide — UmaViewer

Goal: render the real Cygames gacha flash cards (`uianimation/flash/gacha/pf_fl_gacha_chara_name0N_00`,
`pf_fl_gacha_chara_comment00`, `pf_fl_gacha_icon_new00`) instead of the Unity-overlay name-plate stand-in.
Full decode lives in `an2u_decode_results.md` (raw, 29 classes) + `an2u_compact.md` (fields + method RVAs).

## STATUS
- **DATA LAYER — DONE + VERIFIED.** Ported `Assets/Plugins/IK/AnimateToUnity/{AnEnums,AnParameters,AnRoot}.cs`.
  The entire serialized hierarchy deserializes from a flash bundle (AnRoot._parameter -> AnRootParameter ->
  _motionParameterGroup -> 15× AnMotionParameter -> AnLabelParameter[8] + AnPlaneParameter[1] with 3 pos keyframes
  + texture "base301B"). All field names/order/types verified against the bundle (incl. the `_objcectParamBaseList`
  typo). See the in-engine binding test result.
- **ASSEMBLY INSIGHT (the key blocker, solved):** the bundle's An2U MonoScripts pin assembly **`Plugins`** (read
  via `SerializedObject(monoScript).FindProperty("m_AssemblyName")` at runtime — NOT `umamusume` like the CutIn
  port). UmaViewer already had `Assets/Plugins/IK/Plugins.asmdef` (name "Plugins"); the An2U .cs files must live
  under that asmdef's folder. (A self-made second "Plugins" asmdef = "assembly already exists" error.)
- **RUNTIME ENGINE — NOT PORTED (the remainder).** AnRoot builds the whole mesh/text hierarchy at runtime from
  the (now-bound) data. Recipe below. Until then the gacha name-plate uses the Unity-overlay approximation
  (`GachaCutInController.ShowNamePlate`).

## RUNTIME ENGINE recipe (decompile these RVAs from GameAssembly_rebased_fresh.dll.i64; VA = 0x180000000 + RVA)
Lifecycle: `AnRoot.Awake (0x1ECA480) -> _Initialize (0x1ECBAB0) -> _BootManager (0x1ECA9E0) -> _CreateHierarchy
(0x1ECACC0)`; then per-frame `_UpdateRoot(updateTime) (0x1ECCE10) -> _UpdateStart/_UpdateTime/_UpdateChildren`.

C1 — STATIC FIRST FRAME (render the card at t=0, no interpolation):
1. `AnRootParameter._Initialize (0x1ECA090)` — build runtime tables (font-common etc.).
2. `AnRoot._CreateHierarchy (0x1ECACC0)` -> `AnMotionParameter._CreateHierarchy (0x1EC62B0)` -> per object
   `AnObjectParameter/_AnPlaneParameter/_AnTextParameter._CreateHierarchy (0x1EC96E0 / 0x1EC9BB0 / 0x1ECE700)`.
   Creates a GameObject per object node + the AnPlane/AnText/AnObject runtime wrappers (AnBase/AnObjectBase chain).
3. `AnPlane._CreateMeshAndMaterialList (0x1FC9BB0)` + `_CreateUVList (0x1FCA320)` + `_CreateVertexColorList (0x1FCA860)`.
   Mesh quad from `AnMeshInfoParameter._CreateMesh (0x1FC72D0)` + UVs from `_GetUVList (0x1FC7D50)` (uses
   _uvOffset/_uvSize/_rotated against the atlas). The atlas = `AnMeshParameter` (separate bundle ScriptableObject,
   also binds now) -> `_meshParameterGroupList[].{_textureSetColor,_textureSetAlpha,_meshInfoParameterList}`.
4. MATERIAL — `AnMeshInfoParameterGroup._CreateMaterial (0x1FC5C50)` / `_GetMaterial (0x1FC6C00)`, keyed by
   `AnShaderTypes` (27 blend modes) + stencilRef/compareFunc. **SHADER DEPENDENCY (likely the real blocker):** these
   create materials via the An2U shaders (Cygames flash shaders, one per blend mode). Confirm the shader names in
   `_CreateMaterial` (Shader.Find arg) and that UmaViewer's shader list / a common bundle provides them; else a
   faithful set must be ported (Normal/Add/Multiply + AlphaMask + stencil are the ones gacha cards use).
5. Apply object[0]-frame transform (position/rotate/scale/color) from each `AnObjectParameterBase` default fields
   (or the keyframe value at t=0 via `AnKeyParameter._GetValue`).

C2 — ANIMATION (play the "in" label):
- `AnMotion` (runtime) timeline: `SetMotionPlay(label) (0x1FAF480) -> _SetMotionPlayBase (0x1FB1170)`;
  `AnMotionParameter._UpdateMotionTime (0x1EC7B90)` advances time within a label + follows `_nextLabel`.
- Interpolation: `AnKeyParameter._GetValue (0x1FC4C40)` (channel eval at motion time) + `GetInterpolatedDegreeValue
  (0x1FC4B00)` (shortest-arc angle lerp for rotation). Per-frame apply in `AnObjectBase._UpdateTransform
  (0x1FB6B70)` / `AnPlane._Update* `/ `AnText._UpdateText*`.

C3 — TEXT + FlashPlayer wrapper:
- `AnText` (0x1FD53B0 ctor; _CreateTextMesh 0x1FD0CF0) drives UnityEngine.TextMesh (main+shadow+outline).
- `Gallop.FlashPlayer` / `Gallop.FlashActionPlayer` (decoded bodies in
  `decoded_windows/Common/FlashPlayer.cs` / `FlashActionPlayer.cs`) load the flash prefab, get AnRoot, call
  `AnMotion.Play(label, endCallback)`, and `SetText/SetTexture/SetColor/SetVisible`. Wire the gacha cards:
  R1/R2 name-plate = `pf_fl_gacha_chara_name0N_00` (N by rarity tier) `.Play("in")`; R3 = `pf_fl_gacha_chara_comment00`
  + voice; "NEW" badge = `pf_fl_gacha_icon_new00`. Replace `GachaCutInController.ShowNamePlate` with these.

## Notes
- All An2U classes go in the **Plugins** assembly (Assets/Plugins/IK/AnimateToUnity/). Data classes are
  [Serializable]; Hashtables + parent back-refs are [NonSerialized] (verified — binding works with them excluded).
- The flash prefab is empty until AnRoot builds it (root + MOT_root only); there is NO baked-mesh shortcut.
- Marginal in a model viewer (renders a 2D UI card), so it's deprioritized vs the 3D gacha reveal (done).
