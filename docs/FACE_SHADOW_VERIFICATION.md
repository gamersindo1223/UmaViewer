# Face-shadow correction — 2026-11-04

## Reproduction and owner

The reported broad, hard face shadows were reproduced on the viewer's current uniform-cast scene at
139.295212 s. Faces already had `receiveShadows=false`, shadow casting off and `_faceShadowAlpha=0`.

Controlled paused A/B, with all settings restored:
- Face `_RECEIVE_SHADOWS_OFF`: **0 changed pixels**.
- Light shadow maps disabled: **0 changed pixels**.
- Only face `_UseOriginalDirectionalLight=0`: 33,300 changed pixels; the broad dark regions disappear.
- Four full repeats are byte-identical.

The last toggle is diagnosis, **not the fix**: the official game has face override mode1 enabled.
Native face pixel variants with/without main-light shadows are byte-identical and have no shadow-map
sampler. The owner is face toon lighting, not shadow reception.

## Root cause and repair

`Director.OnUpdateGlobalLight` previously wrote the same body direction to every material, including
faces. The game instead maintains independent global and facial lighting, with an authored
`facialToonSet` channel. The viewer did not deserialize or dispatch that channel.

Implemented:
- `LiveTimelineFacialToonData` and key/update types, with all20 serialized motion-group slots.
- `LiveTimelineWorkSheet.facialToonSet` and integer-frame dispatcher.
- Group-to-character masks from `characterSettings.motionSequenceIndices`, including repeated group
  assignments; a group ordinal is not a character slot.
- Scalar/angle interpolation preserving the current light mode.
- `LiveFaceLighting`: per-character face-material state and native direction modes.
- GlobalLight skips overwriting face materials; its direction remains the native fallback when face
  mode is Off. Body, hair, clothing and stage lighting are not globally disabled or boosted.
- Authored cheek/nose thresholds, nose-visibility threshold, cylinder blend and hair-normal blend are
  applied to face materials instead of retaining the loader's cylinder0.25 shortcut.

### Native direction modes

- Off: use the global body override if present, otherwise disable original-direction override.
- Original: `Quaternion.Euler(authoredAngles) * Vector3.forward`.
- FaceTrace: `headToonBaseRotation * (Quaternion.Euler(authoredAngles) * Vector3.forward)`.
- Material enable is0/1, not mode2.

The live struct overload does **not** add180 degrees. That adjustment exists only in the generic/
cut-in scalar overload; applying it here would reverse the direction.

## Provenance

Matched old Windows native bodies:
- `AlterUpdate_FacialToon` **0x49DB700**.
- `GetCharacterFlagFromMotionSequenceIndex` **0x4A3BEE0**.
- `LiveTimelineFacialToonData.GetKeyListArray` **0x4A4E440**.
- `Director.OnUpdateFacialToon` **0x4945900**.
- `LiveModelController.SetFacialToonUpdateInfo(FacialToonDataUpdateInfo)` **0x5119DF0**.
- `ModelController.SetFaceDirectionalLightAngle` **0x4CA3250**.
- `ModelController.UpdateFaceLight()` **0x4CA98F0** and material scalar uploads **0x4CAB940**.
- `Gallop.Math` initializer **0x1F67F40** establishes the forward vector used by the face calculation.

Runtime property names were verified through `ShaderManager.GetPropertyName`:138 original-light
flag,139 direction,143/144 cheek/nose threshold,145 nose visibility,146 cylinder,147 hair normal.
`UpdateFaceLight` machine instructions confirm `_NoseVisibility = noseThreshold > 1e-6 ? 1 : 0`.

## Verification

**307/307 Unity EditMode tests pass, zero failures/skips** (including repaired skirt tests and ten
face-light cases). Tests cover group mapping, current-mode hold, angle interpolation, forward-axis
convention, head-relative mode, global fallback, protection from later global overwrites and preserving
material parameters when no face track exists. Python capture suite73/73 passes.

A clean selected official-cast run recorded **60/60 unique1920×1080 frames**,142–142.983337 s, with no
manifest/cadence/clock issues. Faces are clear in the close-up while hair, neck and clothing retain their
shading. Then a separate evaluated seek matched the official paused clock **142.557236 s**:
Director/timeline142.557236; audio6842747/48000=142.55722917. The official capture's before/after clocks
match, but its swapchain timestamp is still non-atomic.

For the four characters with authored face direction enabled, viewer material direction matches the
current official model's `_faceDirectionalLightDirection` with maximum component-vector error
**2.98023224e-8**. No guessed per-character angles were added; the loaded keys supply them.

Controlled matching-cast A/B reconstructed the former body-direction/cylinder0.25 face inputs and
restored the corrected inputs without advancing the scene:
-85,983 changed pixels, full RGB MAE0.741632.
-Mean luma over changed pixels108.9616→129.4062.
-All three corrected repeats byte-identical.
-The dark half-face patterns return under legacy inputs and disappear under the native inputs.
This is a face-only before/after measurement, not an official full-frame equality score.

## Evidence

Under `D:/il2cppdumper/_dump_oct/perframe/face_shadow_nov04_fym152h9/`:
- `viewer-before.png`, `viewer-face-state.json`, `isolation/`.
- `native-face-light-bodies.txt`, `native-face-light-apply.txt`, `native-facial-toon-dispatch.txt`,
  `facial-toon-mapping.txt`.
- `official142/official.{raw,png}`, `official142/reference.json`, `official-face-inputs142.json`.
- `authored-face-keys.json`, `matched-native-directions.json`, `matched-ab/`, `engine-tests-307.json`.

Sequential recording: `perframe/main_ab_nov02_9zfh3v_z/port/` and `validated-recording.json`.

## Limits

- The uploaded screenshots used different characters/costumes; measurements above use the checked
  official selected roster instead of comparing those mismatched images directly.
- Full scene brightness, particle history, camera/height fidelity and all-character/all-song equality
  remain separate work. FaceTrace and fallback are unit-tested; the observed late-song keys use
  Original mode. Independent eye/hair material updates and unimplemented facial effects are not
  claimed as a complete native head-rendering port.
- No global shadow toggle is retained; all diagnostic light/material changes were restored.
- No saved scene/render settings changes, commit or push by the assistant.
- Final diagnostic cleanup restored the runtime download flag, removed the task-owned live-id0 file,
  and returned the editor to verified Edit mode. No forced editor restart was used.
