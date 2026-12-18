# Offline models in Live

This optional Unity integration is disabled by default. It uses an existing, valid native live role as the motion, song, timing, stage and camera owner, and substitutes a **local visual** only. It does not turn another game's character ID into a native roster entry. No models, game data, credentials or online services are included.

**Rollout:** The Models tab and shader integration will be brought into the original UmaViewer checkout only after testing is complete and passes in the feature worktree. This includes full Live 1083 playback, model swaps, native fallback and visual parity. Compilation and isolated previews alone do not qualify.

## Custom Models

1. Open **Custom Models** beside **Characters**. Search by game name or tag. Select a game to open its character strip on the right. The star marks a favorite game; **Favorites** filters to those games. **All Games** clears the filter.
2. Search by name or ID. With no Live modal open, a character click loads a passive 3D model into the orbit viewport and updates the active model label. **Unload** or leaving the tab restores the previous native model. The close button on the second strip only collapses that strip.
3. **+ Add Path** registers a local source by name, short tag and existing folder. Choose **Source only** to add an empty game or **Link rig** to group an installed rig with that game and supply a display ID and name. A folder is not a runtime importer. Register passive rigs first as described below. A single tag groups related costumes and characters; do not use the same tag for unrelated games.

**Settings > Custom Game Data** in the right sidebar lists the built-in sources. Choose the data and assets folders, then **Save & load models**. `external_game_datapath` and `external_game_assetpath` are independent, case-insensitive maps in `Config.json`. The native `MainPath` is unchanged. See [the setup guide](../editor/docs.md) for the complete JSON and path pairs.

Project SEKAI and CGSS load available cached body and face assets directly. ZZZ, Honkai: Star Rail, Silver Palace and Wuthering Waves use [UmaViewer's local readers](../tools/model_import/README.md). The picker groups decoded packages and eligible catalog entries by name. **Variants** exposes each original entry; `#` identifies a catalog row when the game data has no character ID. The first click prepares the selected model in a private cache. Select a package in standalone mode to enable optional **Export FBX + GLB**. Files go to a new private directory, never back into the game cache. The original Ellen rig stays registered. **+ Add Path** is still available for manual rig labels and links.

Favorites, source labels and rig links stay in local PlayerPrefs. Optional Editor defaults in `Assets/ExternalModels/Sources/<model>.json` use string fields `gameName`, `gamePath`, `tag`, `characterId`, `characterName`. The configured game folder overrides the old folder hint when nonempty. Model IDs remain the stable resource keys; character IDs are display metadata. Unlabeled rigs default to the CGSS or Custom group.

The library combines private `Profiles/<id>.json` registrations with legacy `catalog.json` assignments. Standalone profiles never select a performer by themselves. A song-specific profile takes precedence for that song. `Unified/<id>` supersedes `Models/<id>` without a second entry. Strip portraits come from the installed bind meshes; their render textures are released when the panel closes. A local model is validated before it can be assigned from the browser and again before replacing a native visual.

## Swap models in Full Live

1. Open `Assets/Scenes/Version2.unity` in the feature checkout. In Play mode, choose the Live song and **Full Live Mode(WIP)**. Disable head lock. Keep the stage enabled.
2. Select **Use recommended** or prepare a valid native cast. This is the motion and vocal roster, not the display models.
3. Select **Use custom cast** beside Play or open the top **Custom Models** tab. Click a numbered slot to target it. Choose a game and a character. The slot shows its tag and name, the count updates and the next slot is targeted. After the last slot the target wraps to 01. The close button on a slot restores that slot's native visual.
4. For **CGSS**, use **Outfits** beside the idol to choose a costume before assignment, or **Outfit** on a populated slot to change just that slot. The outfit list is searchable by name or ID. Clicking the idol directly still selects the registered or default model. The same outfit picker works for standalone previews.
5. **Use native cast** returns to native editing and disables all custom visuals for playback, without deleting the custom assignments. **Use custom cast** restores them. **Clear all** explicitly clears the assignments; **Reset** restores catalog defaults. The default custom cast for 1083 maps 1 Ellen, 2 Miku, 3 Mio Honda. Roles 4-18 stay native unless explicitly reassigned. Choices are per song for this session, never change native singers or native costumes and never apply in Simple Mode.

**Custom Models > Shadows** switches imported character shading before loading Live. Miku uses the paired ProSek 2.1 FBX/GLB export, including the face SDF, secondary UVs, value masks and shadow atlases. Eyes and eye highlights bypass face shading. Off selects the diffuse path for the imports, not for the stage or native cast. This does not remove the original performers' projected stage shadows.

**Custom Models > Tint** controls how much of the character light and toon shadow color reaches imported models. The default is 50%. Use 100% for the original tint, 75% for a milder adjustment, or 0% to neutralize these color multipliers. This is shared across songs for the current session, independent of role assignment. It does not disable stage colors, rim lighting or camera grading. Blackouts, silhouettes and the native cast retain their original inputs.

With the target Editor closed, install a previously validated private lineup using `python -I -B -X utf8 tools/fidelity/install_1083.py NEW_LINEUP/Project`. The installer runs against its own checkout. It refuses existing private folders, preserves Unity GUIDs, checks ignored paths, and publishes the catalog last. Only install your own trusted lineup. Do not copy the preview project's scripts, `Library`, settings or generated scenes into the viewer.

`alignLimbs` opts into measured arm, forearm, thigh and lower-leg bind-direction alignment. For the three imported rigs it also finds the fingers beneath each wrist, binds the intermediate spine where present, and sets up secondary motion on the private copy. The hard-coded naming conventions match these supplied FBX/CGSS exports; explicit mappings still win. The joined CGSS rig has no extra spine. This is not foot IK. Timed blink and mouth weights are applied to compatible `Fac_*` and `BS_eye.*` / `BS_mouth.*` shapes on the active model only. Vowels follow the native singer's presented facial weights. Non-singing parts can be silent.

### Live audio and 1156

Full Live uses the exact backing and vocal banks for the selected native cast. The preview is a different stream. When **Download missing resources** is enabled, ordinary Play first requests missing ACBs from the configured game CDN, then the stream banks named by those ACBs. The selected cast, eligibility timestamp and native shuffle are held across retries. Installed sounds take priority; missing Live banks use `../LiveCache/sound` in the Editor or `Application.persistentDataPath/LiveCache/sound` in desktop builds. The guarded rehearsal never downloads resources. It requires the exact audio to be installed or cached already.

For 1156, select **Use recommended**, then **Use custom cast**, slot 1, **PJSK**, `Emu`. Check the slot label before Play. MiniChara overlays are not implemented; unavailable mini targets log once and do not interrupt the regular actors. To test the native selection, cached audio and actual motion with a clean feature Editor:

```text
python -I -B -u -X utf8 tools/fidelity/rehearse_live.py ORIGINAL_CHECKOUT FRESH_PRIVATE_OUTPUT --emu-1156 --seconds 48
```

### Upgrade a split Miku

Rebuild `NEW_LINEUP` using `prepare_1083.py` with a matching v2.1 export pair. For a previously installed split Miku, use `python -I -B -X utf8 tools/fidelity/install_1083.py NEW_LINEUP/Project --unified-miku` while the feature viewer is not playing. This checks skeleton paths and shader GUID, then writes the new private rig under `Assets/Resources/UmaViewerExternal/Unified/` and its dependencies under `Assets/ExternalModels/Sekai21/`. Originals and the slot catalog are not overwritten. The upgraded prefab takes priority by model ID. If absent, the original `Models/` prefab loads. A fresh installation of an updated lineup needs no upgrade step. Run **Tools > Live > Offline models > Validate local catalog** to check the active version.

`rehearse_live.py --auto` checks the five vowel channels and deforms the mouth on a disposable copy. `sekai.csv` records slot 2 vowel weights, blink, and mouth projection; `review/miku-mouth.png` samples actual Game-view frames. Add `--shadows-off` for an unshaded comparison.

## Prepare a private asset

1. Use a complete, authorized, already-exported FBX or Unity prefab with its textures under `Assets/ExternalModels/<model-id>/`. Keep a trusted original outside the checkout. External files and the local Resources catalog are ignored by Git. Resources are included in Unity builds: **do not distribute a build containing these assets.**
2. Preserve bone transforms, names and the bind pose. For a Humanoid FBX, confirm the avatar maps correctly and do not enable Optimize Game Objects if it hides target bones. Generic rigs with accessible transforms also work. Do not bake a second world-motion track.
3. Resolve materials in Unity **before** registration. Use a locally supported Lit/toon shader for base colour, a cutout shader for opaque hair cards, and appropriate transparent materials for lashes. Check normals and UVs. Treat base colour as sRGB, normals as normal maps and masks as linear. Map shade ramps and emission only if the chosen shader supports them. No automatic cross-title texture conversion is attempted.
4. Use a data-only prefab with Transform, MeshFilter, MeshRenderer, SkinnedMeshRenderer and optional Animator. Remove scripts, camera, audio, lights, physics and legacy Animation components. Verify all references are inside the rig, all texture assignments are complete and at least one active skinned renderer has valid skin bindings. The adapter disables the imported Animator; native animation remains the only clock.
5. Select the FBX or prefab in Project view and choose **Tools → Live → Offline models → Register selected rig (local only)**. This makes a private prefab under `Assets/Resources/UmaViewerExternal/Models`. Its ID is the selected filename without the extension (ASCII letters, digits, dash, underscore). Existing models are never overwritten. A missing catalog starts empty.

6. Registration also creates a private `Profiles/<id>.json` automatically. An optional adjacent `<id>.profile.json` next to the input may supply custom calibration and bone paths before validation. It must use the same ID. Use **Validate local catalog** to check standalone profiles and defaults in Edit mode. Re-enter Play after registering assets.

For an assembled CGSS v1 export with adjacent `<stem>.cgss.json` and PNGs, use **Register selected CGSS rig (local only)**. The installed CGSS shaders must be available. To copy only the required files into a private feature worktree, import and register through the connected Editor in a single command, run from the checkout with a fresh ID:

```text
python -I -B -X utf8 tools/fidelity/register_cgss.py SOURCE.fbx MODEL_ID
```

`--inspect` stages a private copy and prints the imported material names and measured joints without publishing a profile. A nonzero exit after registration can indicate the scene became dirty. Check the saved profile and scene before retrying; never overwrite the old ID. This tool does not import facial presets or animate luminous textures.

## Optional persistent defaults

Only for automatic assignments on startup, edit `Assets/Resources/UmaViewerExternal/catalog.json`, not the sample file. Example placeholder only:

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

The pose adapter captures relative rest rotations separately for each native outfit, then updates parent-first from the sampled transforms in late execution order. Before suppressing native renderers and on each subsequent LateUpdate, the follower requires an enabled skinned renderer with triangle geometry and a skin bound to the recorded mesh. At initial binding it also checks positive, finite, in-range bone weights. If all replacement skins become disabled or lose their mesh/triangles, the follower releases its override so the original performer is visible again. The alternative rig does not take over native lighting, lip sync, secondary physics, reflections, material effects or facial expressions.

### CGSS split rig

For a **complete, already assembled** model with the following joint arrangement, select the FBX or prefab and use **Tools → Live → Offline models → Register selected CGSS rig (local only)**. Both registration paths validate the target skeleton. Registration never assigns a slot. Use the top-level **Custom Models** tab or, for a persistent default only, copy the private profile into `slots` with your intended role and song:

```json
{"slots":[{"slot":1,"musicId":0,"model":"MyLocalRig","rig":"cgss","scale":1,"hipScale":1}]}
```

- `Hip` and `Waist` must share one parent. The profile applies the hip displacement to that parent so the upper and lower body move together. It validates both arm and leg chains. It does not infer a model's units, forward axis or identity.
- The body chain uses `Chest/Neck/Head`. If there is a second `Position/Neck/Head` assembly under the body neck, the adapter drives **both** heads from the same source rotation, preserving each bind orientation. Multiple attached head chains are ambiguous and rejected. The profile does not create a missing head mesh, textures or skin weights.
- For renamed joints, set `rig` to `cgss` and add exact `bones` paths in `<id>.profile.json` beside the input before registration. Run **Validate local catalog** before opening Live. Validation checks target paths, not the native actor that will be chosen later. Omit `rig` for the original direct mapping; duplicate target names still require exact paths.

### Assemble a CGSS body and head from separate files

1. Put both skinned FBX files or prefabs and their dependencies under `Assets/ExternalModels/`. Resolve materials and check that the parts use compatible units. Each part needs its own visible weighted mesh. The body must have the split rig described above and exactly one `Neck/Head` chain. The separate head must have one `Position/Neck/Head` chain and no `Hip`. Use positive uniform scales along the two chains.
2. In Edit Mode, select both **main assets** in the Project window. Choose **Tools → Live → Offline models → Assemble and register selected body and head (local only)**. Selection order does not matter. The importer finds the body by its `Hip`, works on copies in a preview scene, parents the head assembly to the body's neck, and aligns the two `Head` joints by rotation and position. Each mesh keeps its own skin and material references. Retain both inputs and their dependencies.
3. The output ID uses the filenames in body-first order, for example `Body__FaceAssembly`. The combined ID must fit the 96-character model ID limit. Existing outputs are protected from overwrite. To keep a second variant, give the input pair distinct filenames.
4. Select the joined model from **Custom Models**. Registration preserves existing assignments and creates an empty catalog only when needed. Run **Validate local catalog**. Inspect the resulting prefab for face, hair, scale, and visible seams before performance testing. Joint alignment alone cannot confirm that the surfaces meet.

### Tail motion

The Ellen import has seven sibling `Skn_Tail_*` joints. On the runtime copy only, the adapter links them in order, keeps both terminal fins rigidly attached, and uses a damped chain for the swing. Each segment gets a share of the total bend limit proportional to bind length. Rotation changes preserve the bind offsets; scrubs and formation teleports reset the simulation. `OfflineLiveSprings.TailBendDegrees` and `TailResponseSeconds` are viewer tuning, not extracted game parameters. Hair uses its own simulation. The automatic check exercises a sharp turn, pause, segment lengths, fin attachment and teleport reset before entering Play. `review.json` includes `tailMidJoint` measurements from the half-second Live samples, not a per-frame bound.

## Full Live rehearsal (Editor only)

From a feature worktree with the trusted private trio already installed:

```text
python -I -B -u -X utf8 tools/fidelity/rehearse_live.py --auto
```

This finds the original checkout via Git, checks the connected 1920x1080 Game view, selects the recommended 1083 cast, checks the Models controls, renders the real 18-role scene at fixed 30 Hz, verifies the capture after restoration and writes `review/Tracen-Ondo-Full-Live.mp4` in a fresh `_work/live1083/automatic-*` directory. The connected Editor starts without a 4 GiB wait. Automatic export requires 1 GiB of free disk, installed FFmpeg/FFprobe and OpenCV. Unity streams raw frames to the installed encoder, writing one bounded `picture.mp4` instead of thousands of JPEGs. Review decodes that track, checks orientation against Game-view PNGs, and normally copies it when adding sound. If the readback is upside down, review instead corrects the pixels and re-encodes the video. It reserves the size of the picture track plus 256 MiB before muxing. Rehearsal stops if free disk falls below 256 MiB (1 GiB for explicit frame-directory runs) or remaining Windows commit falls below 512 MiB. The separate batch and fixture launchers retain their own limits. It uses Unity's offline audio mixer and checks every recorded timestamp plus local motion on selected spine, finger, hair and tail bones. It never installs into the original project. Fixed-rate export may take longer than playback. Use `--benchmark` with explicit paths to measure interactive playback without recording. The two modes must not be compared as if they were the same FPS measurement.

Use one connected feature Editor, a clean `Version2.unity` scene, Game view visible, normal domain reload, installed local JP data, full mode, stage on and no head lock, VMD recording or debug auto-load. The feature config must already exist. Run from the feature checkout with new directories outside Git. This is a separate one-song rehearsal, **not** the deferred external sweep. Do not interact with Unity until cleanup finishes.

```text
python -I -B -u -X utf8 tools/fidelity/rehearse_live.py ORIGINAL_CHECKOUT NEW_RUN --seconds 145
python -I -B -u -X utf8 tools/fidelity/review_rehearsal.py NEW_RUN NEW_REVIEW
```

The runner holds both config files read-only, uses JP names/lyrics and disables missing-resource downloads in memory. It records source, scene and database fingerprints, checks memory, exercises the Models controls, selects the recommended roster and invokes ordinary Play. Only this rehearsal attaches the Editor capture component to the listener. `frames.csv` stores timeline, source and DSP times; `mix.f32` is the listener mix. The review needs NumPy, Pillow, FFmpeg and FFprobe. It checks native renderer gates, replacement movement, restoration and stream lengths. The 30 Hz MP4 holds each captured frame for its measured duration; this is not a 30 fps performance benchmark. Review `console.json`, `cleanup.json`, `review.json` and the pictures separately. No automatic acceptance of visual parity.

For an A/B comparison, run the explicit-path command twice with fresh output paths and `--fixed --seconds 15 --frames 90 120 170 220 402 --tint 100`, then `--tint 50`. This exercises the UI and the actual Live clock, saving only the selected 30 Hz frame indices and independent PNG checks. Match the two runs by time in `frames.csv`, not by Unity frame ID. Sparse comparisons are not full video exports. The `--auto` command also accepts `--tint`.

For a short diagnostic, append `--fixed --seconds 17 --probe 13.4 0.178 0.57` to the explicit-path rehearsal command instead of `--seconds 145`. The arguments are seconds and normalized bottom-left viewport coordinates. `surface.json` reports camera projection candidates and the first diagnostic frame. The next nine frames temporarily isolate each role across all cameras: hide roles 1/2/3, disable specular on roles 1/2/3, then isolate character color on roles 1/2/3. This mode is excluded from `--auto`. Do not use its frames in a finished video.

## Private 1083 trio

Run from this checkout with a **new** output under the workspace's `_work/` folder. The static importer needs the supplied Ellen Joe FBX and material maps, the `dancer_0001` Miku FBX/GLB pair, and the local CGSS master, plain Mio Honda 0234 head/body bundles, texture exports and viewer shaders. The two launchers build independent projects; neither needs a previous preview or opens the viewer.

```text
python -I -B -X utf8 tools/fidelity/prepare_1083.py WORKSPACE NEW_LINEUP --wait 180
python -I -B -X utf8 tools/fidelity/render_1083.py WORKSPACE NEW_RENDER --song SONG_PROBE_DIR --reference REF_1083_MP4 --measurement MEASUREMENT_1083_JSON --wait 300
```

The second command additionally needs UnityPy, NumPy, Pillow, FFmpeg and FFprobe. Supply a local 1083 dependency probe including its `source.bundle` files, the 60 Hz reference with 44.1 kHz audio and its timing measurement. For an excerpt add `--start 3393 --frames 150 --height 720`: start is a worksheet frame at 60 Hz, length is **output frames at 30 Hz**. No `--frames` means through the authored `timeLength`.

`motion.csv` records clip time, wrist position and upper-arm error per slot. The launcher checks the MP4 against the measured audio window and compares three samples with one model hidden at a time. Use `video.json` for video results, not the Unity process receipt alone. The preview uses the production pose adapter and motion clock with isolated data carriers, the default stage atlas, a close trio formation and a custom camera. It is not a Director playback test. Never copy the fixture scripts or publish the generated project.

## Verification

On Windows, run from the checkout with a new persistent output path outside the repository:

```text
python -I -B -X utf8 tools/fidelity/check_offline_pose.py G:/R/_work/phase3/rig-03
python -I -B -X utf8 tools/fidelity/check_offline_pose.py --play G:/R/_work/phase3/rig-play-02
```

The optional `--play` command repeats the EditMode checks and starts Play in the **new fixture project only**. Slot 1 stays unassigned. Slots 2 and 3 use the original fixture with distinct face and body rest rotations. Slot 4 uses two separately skinned parts joined by the Editor menu. The test reimports that prefab, checks its mesh and material references, then measures the two head joints’ separation while the model moves. The fixture also verifies source and catalog preservation, rejection of ambiguous selections, and preview scene cleanup.

Over 55 frames, the fixture hides and shows all three replacements, switches outfits twice in slot 2, then disables the last skin in slot 2, detaches the mesh in slot 3 and removes a mapped wrist in slot 4. The affected native renderer must return on the same frame while the other slots continue independently.

`split-frames.csv` contains one observation per replacement per frame. `results.json` records pose errors, restoration counts, expected warnings and cleanup. Use `--render` for the additional pixel check. Neither mode exercises song synchronization.

### Review the generated surfaces

With Pillow installed in the Python environment, the following commands capture and review the joined rig. Use new output directory names on repeat.

```text
python -I -B -X utf8 tools/fidelity/check_offline_pose.py --render G:/R/_work/phase3/surface-02
python -I -B -X utf8 tools/fidelity/review_offline_render.py G:/R/_work/phase3/surface-02 G:/R/_work/phase3/surface-review-02
```

`--render` includes the Play checks and saves 55 fixed-camera PNGs in `surfaces/`. The green body and cyan head are independently skinned triangles in slot 4. The blue control stays visible throughout. During frames 12–15 the control should be the only visible marker. On frame 45 the red marker for the original renderer should replace both triangles. The checker derives the expected positions from the source motion and fixture coordinates. It rejects a wrong color set, a centroid error above 1.25 pixels or an area difference above 10%. These tolerances apply only to the small generated shapes at 256 × 256.

The second set of 55 images in `filtered/` tests layer changes. The camera excludes the head on frames 18–21, the body on 26–29, and both on 30–37. On 26–33 it uses the real per-camera layer scope and restores the ordinary layers before the normal draw. Other frames must match the normal view. Imported renderers start without the test camera's rendering-layer bit; the fixture separately checks that runtime copies include this bit without losing their original bits. The camera uses generated layer assignments, not the full native URP graph.

The review command rechecks both PNG sets, `pixels.csv`, `filtered-pixels.csv`, pose data and cleanup without launching Unity. It produces `summary.png`, `layers.png`, a side-by-side `motion.gif` replay at 100 ms per frame and `review.json` with the source PNG hashes. The normal view is on the left. The reviewer compares each decoded frame with its source captures and also supports older single-view runs.

The runner and fixture sources live in `tools/fidelity/`, not a temporary folder. It builds a separate minimal Unity project and requires Unity matching `ProjectSettings/ProjectVersion.txt` (`--editor` can point at `Unity.exe`), at least 3 GiB available physical and commit memory at launch, and 6 GiB free disk. During execution it stops at a 2 GiB memory floor. `results.json` distinguishes a failed run from a completed one. No installed game, private catalog, active editor session or legacy playback harness is needed.

- The standalone synthetic checks cover catalog selection, rejection and hierarchy math. They do not prove that any particular source or target rig meets this contract.
- Establish a fresh, reviewed, local-only native Live control before testing replacement visuals. Use ordinary Play, not an old receipt or a frozen capture. Verify continuous slot identity/visibility, advancing song time, changing transforms and one listener; separately check A/V alignment, camera coverage, material rendering, props, pause/seek, swaps and second load. A passing render predicate alone cannot prove synchronization.
- Test one replacement, then a mixed roster. Confirm recovery by reloading with an empty catalog. Keep foreign assets and any rendered captures private.
### Screen standalone exports before import

Run `python -I -B tools/offline_model_inventory.py EXPORT_DIRECTORY NEW_OUTPUT.json` from the project root. Choose a new output file outside the input tree. The inventory skips caches and links. It never fetches texture or buffer URIs. Read the `errors` list as well as each model's `inspection` field:

- `issues_found`: inspect `issues`. Counted ASCII FBX vertex arrays can be empty or missing a skin declaration. glTF primitives with joint attributes do not count as a usable skin unless a reachable mesh node references a skin and matching nonempty position, joint and weight accessor counts.
- `review`: the limited metadata checks found no issue. Verify the actual mesh parts, skin weights, textures, materials and character identity separately. A body-only export can pass these checks.
- `not_inspected`: no conclusion about geometry. This includes binary or uncounted FBX, oversized files and formats without a supported metadata reader. The parser limit is 8 MiB; this is not a Unity import limit.

Run the metadata tests with `python -I -B -m unittest discover -s tests -p test_offline_model_inventory.py -v`.
