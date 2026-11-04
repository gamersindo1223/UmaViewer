## Context
Fix the **missing native skirt controller and leg-through-clothing clipping**. The capsule endpoint repair is already verified, but the game also runs an initialized knee/ankle-aware `SkirtController` on all 18 inspected actors; the viewer has no equivalent.

This change targets clothing physics—not brightness or particle rendering—and preserves all existing uncommitted work.

## Implementation

### 1. Load the actual skirt data
- Add the matching `Gallop.SkirtParamDataAsset`, element and collision-override types with the game’s serialized field names.
- Finish tracing `GetSkirtParamDataPath` (`0x52C6150`) and native initialization (`0x4C9CD10`, `0x44DC500`) before implementing selection/fallback rules.
- Resolve assets through `UmaViewerMain.AbList` and existing dependency loading. Read bone names, knee/ankle radii, influence angles, character overrides and scale flags from those assets—no per-costume tables or guessed radii.
- Preserve the resolved body identity from `UmaContainerCharacter.LoadBody`; carry additional dress identity only if the native lookup requires it. Report missing required data explicitly rather than silently substituting another costume.

### 2. Implement the native correction
- Add a character-owned `SkirtController` and a testable calculation helper using the readable native managed fallback (`0x4516520`, `0x4516AF0`).
- Reproduce coordinate transforms, knee/ankle checks, influence-angle weighting, rotation axis and offset-angle application. Resolve remaining native helper calls before translating them.
- Preserve the distinction between spring-linked skirt bones and independently corrected bones; do not apply a generic outward push or add accumulating rotations.

### 3. Integrate without breaking existing physics
- Bind skirt bones in `UmaContainerCharacter.Initialize`, **after merge and height scaling**, using the final skeleton rather than the emptied `Body` object.
- Reuse existing `SetHeight`, `SetDynamicBoneEnable`, `ResetDynamicBone` and destruction hooks for scale changes, pose mode, reset and cleanup.
- Add explicit preparation/solve/finalization hooks where needed in `DynamicBone` and the character update path. Ensure animation sampling and live formation precede skirt evaluation, and that simulation cannot overwrite the correction or run it twice.
- Keep existing particle objects and collider lists intact: facial physics retains references to them. Do not rebuild all springs or change unrelated hair/tail tuning.

### Main files
- New native skirt data/controller/helper files under `Assets/Scripts/umamusume/Gallop/`.
- `Assets/Scripts/UmaContainerCharacter.cs`.
- `Assets/Scripts/DynamicBone/Scripts/DynamicBone.cs`.
- `CySpringDataContainer.cs`, `UmaViewerBuilder.cs` and `Live/Director.cs` only where binding or explicit update ordering requires it.
- New skirt regression tests under `Assets/Tests/Editor/`.

## Verification
1. Reproduce leg/skirt penetration in natural playback with the actual selected cast and dresses 31/32/52; preserve before captures and bone/clearance measurements.
2. Compare translated calculations against native working-state samples—not just a second copy of the same formula. Cover left/right knees, ankles, scaling/overrides, influence boundaries, reversed/root transforms and degenerate cases.
3. Test asset selection, post-merge binding, enable/disable, repeated updates, reset/reload, and preservation of existing particle references.
4. Run the full Unity EditMode suite, retaining the current 229-test baseline plus new tests.
5. Record before/after/repeat playback with identical timing and cast. Inspect close-up skirt/leg regions and measure correction angles and clearance; RGB difference alone is not evidence that clipping is fixed. Check for new jitter or regressions in hair, tails and facial physics.
6. If the editor bridge remains unavailable, do not force-close it or label static tests as visual verification. Record the blocker and retain the implementation for engine validation.

## Documentation and limits
Update `CLAUDE.md`, `not_working.md` and `docs/CLOTHING_COLLISION_VERIFICATION.md` with native provenance, measured results and any remaining solver differences. Restore task-owned diagnostic settings. **No clothing enlargement, collider-radius boosts, commits or pushes.**