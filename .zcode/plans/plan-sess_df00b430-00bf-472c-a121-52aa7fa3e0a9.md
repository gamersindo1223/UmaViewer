## Context
The current Gacha implementation is still a reveal-phase prototype. The requested next work is to restore the missing presentation and full sequence—not merely polish that prototype:
1. Animated character-name/outfit-title/star banner.
2. Character → outfit selection styled like the existing selectors.
3. Missing props, expressions and scene details, starting with Cheval Grand's beach outfit and its first cut.
4. Selectable **1-pull / 10-pull animation preview**.
5. The **wooden entrance-gate introduction with Tazuna**, separately from the iron starting gates.

This remains local animation playback: no purchases, real draws, currency spending or account-result modification.

### Confirmed findings
- Native nameplates have three rarity-specific action/Flash/effect assets. The SSR comment panel is a different component.
- The banner uses the character-name texture keyed by character/default rarity and the outfit title from **text_data category5**. The catalog currently only reads category4 full card names.
- Nameplate entrance may start on the same frame as WaitTap; its presentation clock must continue while the cut waits.
- Cheval beach is **card108902 / character1089 / dress108930 / outfit30**. All110 indexed dependencies are local.
- Its inflatable-ring `CharaPropList` tracks are entirely ignored. The first ring is visible at frame0; later it changes hands and transitions into independently animated prop tracks.
- Effects can attach to props/search IDs or use position-only attachment. Current code only searches character bones and inherits unwanted rotation/scale.
- Facial additive animation currently runs before `ProcessLocator`, which can overwrite it. This affects Cheval's cuts02/03. The first cut has valid face/ear clips and matching targets, so its facial failure still needs in-engine tracing rather than an assumed cause.
- `gac_chr_start_001` explicitly selects **Tazuna9001 / dress900101** and animates the corridor's wooden door leaves. `start_002` is the separate director variant. The iron gates use different prefabs, positions and timelines.
- The shared live-roster validator rejects the opener's native absent-tail metadata. A gacha-capable NPC path is required.
- Single and ten-pull gate sequences have different durations, actor counts, entry frames and count-indexed camera pans. Appending the same reveal ten times cannot reproduce them.

## Recommended implementation

### 1. Replace the flat catalog with character → outfit selection
- Reuse the actual `UmaUIContainer` and costume-selection prefabs, fonts, sliced backgrounds, icons and selection markers—not newly constructed plain rows.
- First select a character; then show only that character's available summon outfits/presentations. Preserve card ID internally, since different presentations must not be merged just because model/dress IDs match.
- Keep browsing separate from playback. Selecting an outfit must not call ordinary `ListCostumes` callbacks that unload/load normal models.
- Add a clear **1 / 10** preview selector. For ten-pull, provide an editable ten-slot result lineup using the same character/outfit picker. Slots are explicit local preview selections, not invented random draw results. Offer an explicit fill-with-selected shortcut, not automatic fabricated contents.
- Keep Play/Pause, Restart, Continue and progress controls; move detailed unsupported-channel diagnostics behind an expandable details area so the selector stays readable.

**Files:** `GachaReplayPanel.cs`, `GachaReplayCatalog.cs`, `UmaViewerUI.cs`; narrowly scoped prefab/layout changes only if required.

### 2. Implement the real animated name/star banner
- Extend the master query and catalog with category5 outfit-title text, character display name and default rarity.
- Load the indexed native rarity-specific assets:
  - `fa_gacha_chara_name00_00`
  - `fa_gacha_chara_name01_00`
  - `fa_gacha_chara_name02_00`
  plus their Flash and UI-effect dependencies.
- Bind the authored name texture `gacha_chrname_<character>_<rarity>` and title text at the native binding points. Preserve the native star artwork/count/layout; do not replace it with plain text stars and an invented tween.
- Decode the required Flash/AnimateToUnity action/render subset from these actual assets before implementing it. Keep the presenter separate from the 3D player and from the SSR comment overlay.
- Dispatch `CharaNameFlashIn/Out` from authored events. Add a session-owned presentation clock so banner entrance/completion effects and permitted audio can finish during a cut's WaitTap. Explicit user Pause still freezes the session appropriately.
- Bind each banner to the **currently revealed lineup slot**, not the outfit currently browsed in the UI. Include it in captures and clean it on skip/restart/cancel.

**Files:** `UmaDatabaseController.cs`, `GachaReplayCatalog.cs`, `GachaReplaySession.cs`; new focused `GachaNameplatePresenter` and required native UI-animation data/player components.

### 3. Restore Cheval beach props and attachment behavior
- Reproduce card108902 in the engine, recording all six authored cuts: frames0,45,72,189,231,265. Treat frame0–44 as an explicit acceptance case.
- Implement `CharaPropList` resource creation, visibility, motion and attachment dispatch. For the inflatable ring, preserve the authored left-hand/right-hand switch and later prop clips; no hand-position offsets or substitute meshes.
- Add a typed attachment-target resolver covering character groups, backgrounds, cameras, props and authored search IDs. Decode the native target-index namespaces instead of interpreting every integer as an actor index.
- Respect independent position/rotation/scale inheritance, attach/detach, local rotation, per-axis options and parent-preservation rules.
- Sample effect-prefab animation clips as well as particles. Apply the first-cut position-only head attachment correctly.
- Implement the beach's missing `Seaside` material-time behavior from its prefab/native code. Check other active authored scene components and report or implement them explicitly.
- Reset/reconstruct parents, transforms, visibility and event state on rewind, not just particle time.

**Files:** `GachaReplaySession.cs`, `GachaPrefabTrack.cs`, cut-in data/evaluators; new focused prop/attachment support. Reuse existing model, asset-dependency and explicit-time animation mechanisms.

### 4. Correct facial evaluation and stylized presentation
- Trace first-cut facial animation through **clip sample → driven-key locator → morph evaluation → final transforms/materials**, recording the authored blink, mouth, cheek and gaze values at known keyframes.
- Fix the demonstrated break, rather than assume missing files, the wrong body slot or absent additive animation. Those explanations were ruled out for Cheval's first cut.
- Apply driven-key facial evaluation before additive facial bone changes, preserving the native reset/reference-pose order. Verify Cheval cuts02/03, where101 affected non-root transforms overlap the reset path.
- Implement active eye-pupil/highlight processing and any demonstrated missing face-material parameters. Do not confuse an available face-parts-scale subsystem with a timeline toggle that is not enabled.
- Complete the missing color/lighting/post-effect channels actually used by these replays where they cause the flat/different look. Respect per-parameter validity and interpolation rather than applying a single interpolation ratio to every property.
- No global brightness/saturation boost or generic “more stylized” filter. Use the game's authored materials, grading, effects and layers.

**Files:** `GachaCharacterSampler.cs`, `DrivenKeyAnimation.cs`, relevant facial helpers, `GachaPresentation.cs` and required render adapters. Preserve the independently verified live face-light convention.

### 5. Replace reveal-only loading with a full 1/10-pull sequence context
- Introduce a draw-preview request/context: ordered selected results, draw count, current result index, opener, gate/rarity state, and unique cut-instance identity.
- Build the native sequence from decoded cut-list logic and indexed assets: **wooden-corridor introduction → appropriate single/ten starting-gate sequence → per-result gate/reveal and rarity transitions → completion**.
- Implement native entry-frame offsets, tap-ignore/skip targets, WaitTap/WaitVoiceEnd and camera zoom/pan events. Preserve count-indexed arrays; `IndexGachaCount` is count−1, not the current result number.
- Give repeated cuts unique IDs so waits, sounds and banners fire for every result. Do not key consumed events only by asset name/frame.
- Add Tazuna through the actual NPC model/dress path, including correct absent-tail handling. Do not weaken the live roster validator or substitute a playable character. Keep the alternate opener data distinct.
- Instantiate the corridor and choose its authored normal/special wooden-door variant before animation; both variants must not render simultaneously.
- Separately initialize iron gates and their ten authored positions. Bind result actors and native mob/background slots correctly instead of skipping target groups or filling them with copies of the selected performer.
- Implement native ordered rarity-condition evaluation for effects and gate transitions. Preserve state across cuts, while making stop/cancel/return-to-preview transactional.

**Files:** `GachaReplaySession.cs`, catalog/request models, `UmaViewerBuilder.cs`, relevant database/model resolution; new focused sequence/context and gate controllers. Reuse shared model resolution where valid, without pretending NPCs/mobs are a live recommendation roster.

## Verification and acceptance
- **Selector:** one character entry followed by outfit choices, matching neighboring selectors; refreshing/browsing cannot change an active reveal. Ten slots retain their explicit card identities.
- **Banner:** verify1/2/3-star variants, correct character name and category5 outfit title, entrance/out timing, completion during WaitTap, skip and cleanup.
- **Cheval beach:** first cut shows the ring and authored facial changes; later hand switch, prop motion, additive face, prop-attached effects and shoreline animation work. Compare at every cut boundary and representative interior frames. Repeat with another prop-heavy outfit to avoid a Cheval-specific patch.
- **Introductions:** verify Tazuna and animated wooden doors separately from iron gates, for both1 and10. Check ten unique result indices, repeated characters/outfits, mixed rarities, camera-pan offsets, waits and repeated banners.
- Record consecutive playback and independent repeats with cut-instance/result/frame, camera, actor/prop transforms, morph values and audio/UI clocks. Frozen screenshots alone do not validate animation.
- Use official free replay references where accessible. The official window was previously not capturable; if that remains blocked, report it and retain native/source checks without claiming visual parity. Never navigate blind or perform a paid pull.
- Extend catalog, timeline, attachment, facial-order, banner-clock and lifecycle tests; run the full Unity/Python suites and verify ordinary character preview/live playback still works after stopping gacha.
- Update `CLAUDE.md`, `not_working.md`, `GACHA_FIDELITY_AUDIT.md` and a verification report with measured results and remaining limitations.

## Boundaries
This expands the previous prototype to cover the requested **full character-draw animation**, including the wooden introduction and both pull counts. It does not silently leave those items outside scope again. Support-card album/night animations remain separate unless needed by an explicitly selected character sequence.

No guessed authored values, card-specific hacks, account/network draws, unrelated scene/config changes, commits or pushes. Preserve all existing dirty work and restore temporary diagnostics after verification.