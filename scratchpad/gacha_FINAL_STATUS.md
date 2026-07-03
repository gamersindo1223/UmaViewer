# Gacha summon feature — FINAL STATUS (2026-06-27)

The "gacha live animation" for the Shows > Gacha tab. Built no-guess from decoded game data (decoded_windows +
dump_windows.cs) + IDA + Unity MCP. Source-of-truth decode notes: gacha_cutin_phase0_manifest.md,
an2u_compact.md / an2u_decode_results.md (29 An2U classes), an2u_port_guide.md.

## SHIPPED + VERIFIED (in-engine, chr1003 Tokai Teio)
- **CutIn timeline data model** (Gallop.CutIn.Cutt, umamusume asmdef) — deserializes, drives the skill cut-in.
- **Gacha reveal** (`GachaCutInController.PlayGachaCutIn`): per-character skill cut-in (motion + auto cut-in camera +
  facial via `UmaContainerCharacter.LoadAnimation`) + the cut-in **effect channel** (`GachaCutInDriver`).
- **Rarity-tiered gate doors** (`3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_gate00_{normal|sr|ssr}`, Animator
  gate-open via Playables.PlayClip): R1=silver, R2=gold, R3=rainbow — VERIFIED visually
  (gacha_B_r1_normalgate.png / gacha_B_r2_srgate.png / gacha_B_r3_skillcutin.png).
- **Name-plate overlay** (Unity UI, rarity-tinted) — the An2U flash-card stand-in.
- **Gacha audio** (best-effort `sound/s/snd_sfx_gacha_{id}01`).
- **UI**: 4 Gacha-tab entries (Single / R1 / R2 / R3) wired in `UmaViewerUI.LoadGachaPanels`.
- **Feature toggles** (user request): `GachaCutInController.EnableGate/EnableSceneBackdrop/EnableEffects/
  EnableNamePlate/EnableAudio` — VERIFIED (gate off => 0 gates spawn).
- **Lifecycle**: `CleanupAll()` on each re-trigger — VERIFIED no leak (gates 2-pending => 0 after frame).
- **UmaAssetManager hash-dedup fix** (shared body/face/cam cut-in bundle): refcount-aware unload + LoadedByPath.

## DECODED + DELIBERATELY NOT SHIPPED (with reasons — no guessing)
- **Authentic gacha gate-OUT reveal motion** (`3d/motion/gacha/body/type{NN}/anm_gac_type{NN}_chr_gate_out*` + its
  camera): the camera clip is authored in gacha-SCENE world coords for a char placed at the gate + the body clip has
  step-out ROOT MOTION; UmaViewer puts the char at the origin, so that camera looks AWAY (dot=-0.91) and the char
  walks off-frame. The self-contained skill cut-in frames correctly here, so it is used instead.
- **Personality-typed motion** (type00..07): needs `CharaData.DefaultPersonalityType`, not in the viewer's loaded
  chara DB; type00 is the decoded fallback (`ReplaceGachaMotionPath(...,0)`).
- **Door-burst effect id** (`GACHA_EFFECT_GATE_DOOR_*_ID` -> `pfb_eff_gacha_NNN`): a gacha-master data value, not a
  literal const, + the binary's strings are encrypted -> not guessed. The gate door-open + cut-in effects carry it.
- **Real An2U flash cards (FlashPlayer)** — `pf_fl_gacha_chara_name0N_00` / `_comment00` / `icon_new00`:
  - **DATA LAYER PORTED + VERIFIED** (`Assets/Plugins/IK/AnimateToUnity/{AnEnums,AnParameters,AnRoot}.cs`).
    A flash bundle deserializes into the ported classes: AnRoot._parameter -> 15 motions -> 8 timeline labels +
    plane params (texture "base301B") + 3 position keyframes. **Key insight:** An2U classes bind in assembly
    **`Plugins`** (read from the bundle's MonoScript m_AssemblyName), NOT `umamusume` — they live under the
    existing `Assets/Plugins/IK/Plugins.asmdef`.
  - **RUNTIME ENGINE NOT PORTED** (the remainder): AnRoot._CreateHierarchy -> AnPlane mesh build -> the 27-mode
    AnShaderTypes material/shader system -> AnMotion keyframe interpolation. Large, with an An2U-shader dependency,
    and marginal in a model viewer (renders a 2D UI card). Full recipe (RVAs) in an2u_port_guide.md. The name-plate
    overlay remains the stand-in.
- **FlashPlayer gate/name/comment 2D overlays + gacha result data** — the gacha-app UI layer (rarity flash, tap-skip),
  out of scope for a 3D model viewer.

## Files
- `Assets/Scripts/GachaCutInController.cs`, `GachaCutInDriver.cs` (Assembly-CSharp)
- `Assets/Scripts/umamusume/Gallop/CutIn/Cutt/**` (CutIn data model, umamusume asmdef)
- `Assets/Plugins/IK/AnimateToUnity/{AnEnums,AnParameters,AnRoot}.cs` (An2U data layer, Plugins asmdef)
- `Assets/Scripts/UmaViewerUI.cs` (LoadGachaPanels), `UmaViewerMain.cs` (call), `UmaAssetManager.cs` (dedup)
