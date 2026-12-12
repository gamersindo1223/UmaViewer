# Offline models in Live

This optional Unity integration is disabled by default. It uses an existing, valid native live role as the motion, song, timing, stage and camera owner, and substitutes a **local visual** only. It does not turn another game's character ID into a native roster entry. No models, game data, credentials or online services are included.

## Prepare a private asset

1. Use a complete, authorized, already-exported FBX or Unity prefab with its textures under `Assets/ExternalModels/<model-id>/`. Keep a trusted original outside the checkout. External files and the local Resources catalog are ignored by Git. Resources are included in Unity builds: **do not distribute a build containing these assets.**
2. Preserve bone transforms, names and the bind pose. For a Humanoid FBX, confirm the avatar maps correctly and do not enable Optimize Game Objects if it hides target bones. Generic rigs with accessible transforms also work. Do not bake a second world-motion track.
3. Resolve materials in Unity **before** registration. Use a locally supported Lit/toon shader for base colour, a cutout shader for opaque hair cards, and appropriate transparent materials for lashes. Check normals and UVs. Treat base colour as sRGB, normals as normal maps and masks as linear. Map shade ramps and emission only if the chosen shader supports them. No automatic cross-title texture conversion is attempted.
4. Use a data-only prefab with Transform, MeshFilter, MeshRenderer, SkinnedMeshRenderer and optional Animator. Remove scripts, camera, audio, lights, physics and legacy Animation components. Verify all references are inside the rig, all texture assignments are complete and at least one active skinned renderer has valid skin bindings. The adapter disables the imported Animator; native animation remains the only clock.
5. Select the FBX or prefab in Project view and choose **Tools → Live → Offline models → Register selected rig (local only)**. This makes a private prefab under `Assets/Resources/UmaViewerExternal/Models`. Its ID is the selected filename without the extension (ASCII letters, digits, dash, underscore). Existing models are never overwritten. A missing catalog starts empty.

## Assign one or several slots

Edit `Assets/Resources/UmaViewerExternal/catalog.json`, not the sample file. Example placeholder only:

```json
{
  "slots": [
    {
      "slot": 1,
      "musicId": 0,
      "model": "MyLocalRig",
      "scale": 1,
      "hipScale": 1,
      "offset": {
        "x": 0,
        "y": 0,
        "z": 0
      },
      "rotation": {
        "x": 0,
        "y": 0,
        "z": 0
      },
      "bones": []
    }
  ]
}
```

The sample values are neutral placeholders, **not** a measured character calibration. Use the model ID actually registered. Slot numbers start at **1**. Music ID 0 is the default; a row for the selected song overrides that row. Duplicate defaults or duplicate song entries for one role fail closed. Unassigned slots remain native. Choose **Tools → Live → Offline models → Validate local catalog**. It checks syntax, IDs and passive prefab content, not binding to a particular native character.

Reload the Live scene after editing; assignments are read at actor initialization. Remove an entry or set `"slots": []` and reload to restore native rendering. No file watcher, downloads or runtime asset-bundle operations are involved.

### Rig contract

Required uniquely named source joints: Hip, Waist, Chest, Head, plus Arm, Elbow, Wrist, Thigh, Knee and Ankle with both `_L` and `_R` suffixes. Neck, shoulders and toes are optional. Names are case-sensitive. Target names default to those same names. Where target names differ or are duplicated, use an explicit mapping such as `"bones": [{"source":"Hip","target":"Armature/Pelvis"}]`. Paths are relative to the prefab root; do not include the root itself. Explicit mappings are required once provided and can add individual finger joints. A missing source chain cannot be fixed merely by declaring a target.

`scale` is the positive visual root multiplier. `rotation` is a local Euler adjustment in degrees and `offset` a local placement adjustment. `hipScale` multiplies only translation away from the source hip's reference position. Measure these per rig. Avoid applying the same unit conversion twice. Compare foot contact and prop positions against a native control before claiming success.

The pose adapter captures relative rest rotations separately for each native outfit, then updates parent-first from the sampled transforms in late execution order. The native renderer override uses the outfit owner's existing visibility gate rather than disabling GameObjects or clocks. A broken binding should release the override; the alternative rig does not take over native lighting, lip sync, secondary physics, reflections, material effects or facial expressions.

## Verification

- The standalone synthetic checks cover catalog selection, rejection and hierarchy math. They do not prove that any particular source or target rig meets this contract.
- Establish a fresh, reviewed, local-only native Live control before testing replacement visuals. Use ordinary Play, not an old receipt or a frozen capture. Verify continuous slot identity/visibility, advancing song time, changing transforms and one listener; separately check A/V alignment, camera coverage, material rendering, props, pause/seek, swaps and second load. A passing render predicate alone cannot prove synchronization.
- Test one replacement, then a mixed roster. Confirm recovery by reloading with an empty catalog. Keep foreign assets and any rendered captures private.
- To inventory existing exports without opening game bundles, run `python -I -B tools/offline_model_inventory.py EXPORT_DIRECTORY NEW_OUTPUT.json` from the project root. Write outside the input tree. A filename or a glTF mesh count does not establish a complete character.
