# CLAUDE.md — UmaViewer live and gacha fidelity work

> **Working rules live in `AGENTS.md`** — most importantly: the game's own files are the
> SOURCE OF TRUTH, and nothing that is authored data may be hardcoded. Read it before editing.

## 2026-12-31 - Live camera winding, rain and partial JP installs (2.1.37)

- Live 1176 (`live10148`): the first deferred mirror end recorded zero bytes because the CPU still
  saw the pre-mirror shader global. Monitor and main inherited inverted winding. Always pair the
  rasterizer commands and restore shader globals when unchanged or still owned by the mirror.
  The Windows D3D11 probe saw no leaks in 46 ordinary draws with 12 mirror draws. At 19s and 30s,
  disabling irises changed 5,702 and 4,580 opaque pixels respectively (repeat noise 11 and 21;
  max RGB difference >15/255). Director and audio readbacks matched 14.5, 14.8, 19 and 30s.
- RainSplash `0x4BAB450` uses full-size actor coverage, then composites scene `_MainTex` with blurred
  `_ColorBuffer`. Alpha meshes use `0x4CA0A80` transparent ordering. Global light `0x49DE560` samples
  BlinkLight once for synced rims, preserving alpha and holding synced destination keys.
- The chromatic vertex program now extends the native quad corner signs (blob 4, DXBC 9-13)
  to the fullscreen triangle instead of flipping an integer sign bit. Hatching and splash flags
  use scalar integer uniforms matching `SetInteger`. The GPU fixture supplies the reference camera's
  global depth parameters and binds the original splash properties as floats. All 191 targeted
  EditMode checks passed on D3D11, including all ten extension families at the existing tolerances.
- Gacha checks the selected body's skirt and indexed Dynamic01 title font before local playback.
  Catalog and replay honor the same JP download opt-out. Reduced Live retries missing visual bundles
  through the viewer cache. Offline Windows starts: 111701, 100101 and 102501 (3, 4 and 3 actors).

## 2026-12-30 - Stage beam mesh binding

Both the tester and pre-fix local Live 1176 (`live10148`) logs contain 106 `BgBeamLight` missing-script
warnings, not necessarily 106 distinct fixtures. Windows `dump_windows.cs` TypeDef 38 declares a global
MonoBehaviour; October TypeDef 41 confirms `[SerializeField] cameraDistance` and private runtime `_mesh`.
The Windows constructor (0x249B1A0) initializes the distance to 15 (`0x41700000`). Prefab values win.
`Start` (0x249B0D0) uses the same object's `MeshFilter.sharedMesh`. `ConvertBeamLightMesh` (0x249AE50)
leaves unreadable sources alone. For readable meshes it copies positions, triangles, UV0/1/2 and normals,
then writes `(-x, cameraDistance, -z, 1)` tangents for `NativeBeamLight.hlsl` camera-facing calculations.
`OnDestroy` (0x249B040) releases only the generated mesh. No shader, color, blink timing or asset edits.
`ProjectedLightingNativeTests.BeamUsesPrefabDistanceWithoutEditingTheSharedMesh` covers both readability
branches, serialized distance overrides, channel copies and generated mesh ownership. The isolated cases
compiled, not run in EditMode. An offline D3D11 player probe loaded the real 1176 stage controller, found
53 serialized beam components (all distance 15), and checked those meshes in isolated component instances.
All 53 converted, 5,189 vertex tangents and copied channels matched, sources survived teardown and generated
meshes were released. Also checked a synthetic 7.5 override and unreadable source. No missing-script warning
or exception in that probe, exit 0, minimum free 3,094 MiB; protected inputs unchanged. Not a full replay.

## 2026-12-30 - Monitor keys without movie slots

The 2.1.35 tester log repeatedly threw `Monitor UVMovie owner unavailable` in `Director.Update`.
`LiveMovieLibrary.Bind` publishes an empty array when settings contain no UVMovie rows. Windows
`UVMovieManager.Initialize` (0x4A1AB30) creates no controller array in that case; `UpdateMonitorInMovie`
(0x49C8560) skips the texture write and `UpdateMonitor` (0x49C94F0) still applies fade and alpha.
Skip only the empty array in `LiveMonitorControlConsumer`; a null binding still reports an error.
The local JP 1176 main sheet has three positive movie keys (first MonitorA frame 0, IDs 1/0) and no
UVMovie rows. An offline D3D11 probe applied those keys and 6,000 synthetic updates, checked texture
retention, alpha, fade, queue and the unbound error. The release DLL reached 437/437 preloads with 14
performers; the memory reserve stopped the longer run. Neither check proves full playback.

Gacha 2.1.35 reached `LoadNormalUma` then failed on `tex_bdy9001_00_ctrl_wet` (11 failures in the
last 500 log lines). `GachaReplaySession` now includes `PreviewAssets` for each distinct cut-in model
before loading rigs. Prefab prerequisites omit loose body, head, tail and face-effect resources. Shared
body and mob head selection follows the loader; disabled tails and idle clips stay excluded. On D3D11,
simulating the tester's eight absent texture hashes selected all five actor 9001 and three mob 8019
files. On the full local install, 102501 entered playback with 9001, 8019 and 1025. All 63 local Live
entries had sprites. The Editor and test assemblies compiled, but the guarded EditMode run stopped
before results. The separate DLL-only patch targets the existing Windows 2.1.35 package.

## 2026-12-29 - Windows stage startup, partial-install preflight and eye diagnostics

Live 1155 stopped in `LiveFlareSession.AddControllers` on `live20007`:
`light002_blinkbeamlight_washlight_tower_r_l_003_flarelight` has a controller but no `CustomLensFlare`.
Use the controller's existing `Initialize` path (Windows `0x4A1BA60`) to disable only that component.
Do not register it or acquire a lease. A real flare with missing data still fails and rolls back.
`FlareResourceLifecycleTests.StageOrphanDisablesOnlyItselfAndDoesNotBlockSiblingRegistration` covers both
sibling registration and cleanup.

Windows 2.1.34 development log (`UmaViewer-20261229-201916-590-16984.log.txt`) hit two partial-JP-install
gaps when downloads were enabled:
- Live 1176 (`live10148`) threw `FileNotFoundException` on `live/musicscores/m1176/m1176_cyalume` inside
  `LiveNativeCrowdSession.AddRoot -> LoadScore` because `LiveBundlePreflight.Ready` did not queue
  crowd scores, crowd pattern textures, character shadow prefabs or selected timeline effects.
  `LiveBundlePreflight` now checks all four (using `LiveNativeCrowdContext` / `LiveNativeCrowdProfile.PortedNative`
  for song scores, `1001` fallback and pattern textures with overrides; keeping offline no-crowd stages
  unblocked when default `1001` is absent). Covered by `UmaAssetPreloadTests.CrowdPreflightRequiresIndexedScoreFallbackAndPatternTexturesWithOverrides`.
- Gacha replay threw `FileNotFoundException: Required cut-in model asset is not local: 3d/chara/body/bdy9001_00/clothes/pfb_bdy9001_00_bust_cloth00`
  because `CollectMissingGachaAssets` ran before cut timelines were opened and missed fixed/backdrop
  cut-in actors, personality type motions (`typeXX`/`type00`), eye highlight clips, nameplates and SSR
  comment bundles. `GachaReplaySession.LoadCore` now downloads missing bundle closures for resolved
  cut-in actors/motions/highlights and nameplate/comment assets when `CanDownloadGachaAssets()` is true,
  retaining the existing fail-closed checks when downloads are off or fail. Covered by
  `GachaModelResolverTests.MissingCutInActorClosureCollectsUninstalledSpecialBodyAndDependencies` and
  `PersonalityMotionKeyCollectionResolvesTypeAndFallsBackToType00`.

- **Verification (2026-12-29):**
  - Guarded Unity 2022.3.62f3 EditMode run: **97/97 passed** (`0` failed, `0` skipped; protected `Config.json`,
    `master/master.mdb`, `meta` unchanged) across `FlareResourceLifecycleTests`, `UnityLensFlareControllerTests`,
    `UmaAssetPreloadTests`, `GachaModelResolverTests`, `GenshinModelTests.PortraitsUseSharedGameFolder`,
    `LiveNativeMotionTests`, and `LiveSettingsIntegrationTests`.
  - Standalone Windows x64 Release Mono assembly compiled cleanly (`4,013,568` bytes, zero errors).
  - Guarded D3D11 standalone replay of Live 1155 (`live20007`, offline `DownloadMissingResources=false`):
    `56/56` preloads, **0 exceptions/errors**, `exit 0`, five 1280×720 captures; stage visuals unverified.

Live 1025 on D3D11 reached `live20001` with 681 of 760 renderers active and enabled at 5 s.
An isolated 256×256 baked-face probe at 0.5 s drew 7,231 non-background pixels, none in the
isolated eye pass. Forcing depth and stencil to Always changed zero RGB pixels. The same eye material
rendered a separate quad. These are not measurements of the timeline camera's final image.

## 2026-12-29 - Alternate show covers and Live 3180

The JP catalog has no large or medium jacket entries for three of 63 shows with settings.
`text_data` category 16, `live_data.live_member_number` and the settings background ID give
unique untagged matches: 3180/1180, 3193/1193 and 9051/1051. Use the show's own jacket first;
borrow only the sprite on a unique match. Keep its ID, roster and timeline. The card label
can shrink to fit long variant tags. The catalog check ran the C# resolver on all 63 rows.

The Windows log for 3180 recorded 79/79 preloads, then 199 exceptions for actor 0's run-mode
key at frame 734. `AlterUpdate_CharaMotionSequence` runs before facial and lip updates. The
unsupported interval now uses the existing absent-primary result and warns once per actor/key.
This does not implement the native race controller or establish that the entire stage renders.
The Windows test copy uses the release Mono compiler options and changes only the runtime assembly.
The 125 model and 64 stage shader resources contain 892 passes with vertex and fragment programs.
This rules out absent programs in those resources, not visibility, material or camera errors.

## 2026-12-22 - Model import and preload audit

Custom Game Data now routes Genshin PMX 2.0 through the in-tree LibMMD reader, not its active Unity importer. The adapter builds a passive skin with bounded PNG reads, PMX diffuse colors, vertex morphs and clone-only secondary motion identified by the source rigid-body flags. Genshin GMDL v1 shares the stage shader, template lifetime, portrait and export paths. No installation archive extraction or character assets are included.

Live preflight now shares the prop slot, variation, exact-key and cloth decisions with `PropsManager`, including reserved outfits, shadow and flare dependencies. The picker commits tracking and visibility changes in the successful preload callback. Character preview uses the selected body and resolved head instead of every indexed costume. Plain SQLite manifests use column `l` for file length when present; the audio verifier still rejects unknown lengths.

Verification: 199 repository and 90 fidelity Python tests passed. A fresh D3D11 Editor project compiled all 1221 C# sources across 10 assemblies. The initial memory gate blocked one attempt; the next stopped at the 512 MiB emergency reserve after asset refresh, before any Editor results. Config, native database and source fingerprints matched. No new Windows player was built.

## 2026-12-21 - Partial installations and Windows diagnostics

The second Windows report showed an absent `m1195_part` before preload and a missing
`gal_uvmovie_1150_001_tex_00` after 342/342. Beyond (1193) explicitly references that shared
movie. `LiveBundlePreflight` checks the selected part, cutt, stage, indexed props, admitted
movie metadata, atlases, masks and their prerequisites before changing scenes. Ordinary JP Full
Live uses the existing opt-in download/retry loop; never substitute a show, voice or outfit.
The local-only production provider still cannot download. The Full Live picker now passes raw
dress IDs instead of guessing from shared body keys. Gacha offers a download for otherwise valid
JP cards and reports blockers on click. The Windows settings panel checks the game root and can
open Config.json in Notepad when no file association exists.

`Run with logs.exe` writes a filtered `.report.txt` next to the full log. Review it before sharing;
no remote control or automatic report upload. 169 focused Unity checks passed. The standalone
1195 test reached 21.611 s with 15 performers and six vocals. See `not_working.md` for 1193.

## 2026-12-20 - Windows asset loading and Live shader stripping

The reported player reached Ready and exited with code 0. The clip showed `Loading...(396/397)`.
`UmaAssetPreloadTests` reproduced 396/397 and 0/1 before the fix. `UmaAssetManager` now reports
completed files through the final frame and releases the loading guard on failure. Missing files use
frame-yielding requests with a timeout; the viewer writes its own `AssetCache`, not the game's `dat`.
The existing bottom panel separates checking, timed downloads, local loading and finishing.

A separate packaged Live 1083 test reached 492/492, then failed in `LiveMultiCameraCompositeSession`.
The 2.1.34 release contained a named `MultiCameraComposite` with zero passes. Selecting URP only at
runtime was too late for Unity's build stripping. Graphics Settings now references the same URP asset
as Version2, plus the dynamically resolved monitor, composite and blink shaders. The existing Global
runtime override remains. `tools/diagnostics/package.py` checks serialized shader passes with UnityPy;
checking for shader names alone misses this regression. The Windows retest also exposed a teardown
exception when closing mid-show. `Director` releases props before the stage: `StageController` must
release the bindings without rebuilding the renderer index against already destroyed materials.
Development logs now include `[LiveTime]` at playback start and teardown. Local Windows retest:
19 required shaders had passes, 1083 loaded 492/492 files, started with 18 performers and four
vocals and closed at 45.205 s with no logged exception. Not a full-song or visual parity check.

## Custom Models scope

Per the 2026-12-19 user request, the [acceptance criteria](../AGENTS.md#custom-models-acceptance-criteria)
apply to every imported character, not just the initial Live 1083 cast. Keep game-specific work
separate. See [open checks](not_working.md#custom-models-open-checks) for reported regressions.

## Package character presentation

`CustomModelPortraits.cs` owns the idle queue. `CharacterImport.PortraitDir` and the optional
prebuilder use ProSek's `%LOCALAPPDATA%\gamersindo1223\LiveCache\models\<Game>` layout
for 128 × 128 RGBA thumbnails only. Packages, scratch imports and catalogs stay local to the viewer.
Packed albedo alpha on Linnai and
The Herta is not opacity. GMDL previews use the material pass and `portraits-v2`; ZZZ retains
its separate shader and existing icon cache. `OfflineGmdl.shader` consumes Live inputs through
`GmdlStageMaterial` and separate Star Rail, WuWa and Silver Palace bindings. CGSS, SEKAI and
ZZZ retain their respective lighting paths.

`OfflineLiveFace*.cs` maps native presented vowels to WuWa and Silver Palace morphs and
Star Rail's weighted `joint_face` children. The latter is a reconstruction using native motion
and `skeleton.json` rest distances, not an authored Star Rail animation. `OfflineLiveSprings*.cs`
contains per-game anchor and chain rules; the spring clock remains native. `OfflineLiveAttachments.cs`
checks mapped hips, knees and actual skin weights, not game, model or part names. The Herta's
5,157-vertex weapon is a test case. Only the Live clone changes, not the viewer, export or native props.

## ZZZ Live presentation

`OfflineZzz.shader` reads `_MainTex` via `_BaseMap`, `_LightTex`, `_ShadowColor`, `_SoftLightWidth`
and render-state data from `materials.json`. It consumes Live character color, directional light,
shadows, silhouette and saturation instead of the previous unconditional unlit path. Face lighting
uses the pose-relative Bip001 Head orientation. This is a viewer adaptation, not shader parity.
`OfflineLiveVisual` compensates for imported wrist position on single-bone handheld meshes, never
the native prop root. On 1083 actor 0, `pfb_chr_prop1024_00` under `Wrist_R/Hand_Attach_R` used
one `Root` bone. Aria Idol's measured median grip-to-finger gap fell from 213.28 to 18.80 mm.
Use `tools/fidelity/rehearse_live.py ORIGINAL FRESH_OUTPUT --aria --seconds 43` with the local rig.
`tools/model_import/portraits.py` can prebuild private ZZZ icons. Already cached thumbnails load
independently of the slow character reader while scrolling.

## ZZZ selection and model previews

`zzz_catalog.py` indexes primary `_Model` Animators from the supplied ZZZ maps. The Star Rail
worker also reads ZZZ through `Zzz.cs`, resolves the selected Animator's separate meshes from the
installed index and companion LOD controllers, then shares the GMDL writer. No other viewer runs.
The registered Ellen rig takes precedence over its package variant. The installed index has 71
primary names. Alice rendered in the standalone Unity check with 52 mapped joints and 37 shapes.

Yi Xuan's cached `skeleton.json` uses nonuniform leaf scales on `Skn_L_Clavicle_A`,
`Skn_R_Clavicle_A` and `Ctr_R_SleeveB_Z_04`. The loader preserves them without relaxing
parent-bone checks. Her detached bird moved the old whole-rig portrait crop above the face;
baked previews now use the separate `_Face` bounds when available. `--local-readers --games zzz`
checks the scales, portrait pixels and actual slot 18 picker assignment without starting a show.

Package rows group variants by display name. CGSS icons use `chara_icon_{id:D3}_m` from the local
bundle index. Visible rows without packages can use the local reader one at a time, retaining only
128px thumbnail data. `--local-readers --portraits` checks Aria Idol, Linnai's `HuluProp01` scale
(0.75 in skeleton.json) and an unselected Corin portrait. No full-catalog preload.

## SEKAI eye highlights

`OfflineSekai.shader` clips only the highlight layer on red against `_Threshold`, following
ProSek's `ProSekCharacterToon.shader`. Emu's highlight texture has fully opaque alpha, so an
alpha cutout drew the dark background over both irises. The picker uses the same highlight pass.

## CGSS face sync (optional)

Full Live > Use custom cast > CGSS > CGSS face sync defaults to On per session. The registered
or selected outfit's head controller provides `face00_eyeL_*`, `face00_eyeR_*` and `face00_mouth_*`.
As in CGSSViewer `FaceSet`, these are independent transform layers, not face texture swaps.
`CgssLiveFace` samples only a temporary transform hierarchy at bind time, then mixes the active
Uma's presented eye and mouth weights on the private clone. The temporary Animator has no
controller: without it Unity 2022 returned zero positions for the non-legacy eye clips. The guarded
`--browser-only` test passed isolated wink, simultaneous vowel, neutral reset and toggle checks
with the registered Mio and imported dress 3001. This feature is installed; do not reapply the old diff.

## CGSS outfits and external labels

The browser groups CGSS variants by `chara_data.chara_id`. Personal dress titles come from
`card_data.open_dress_id`; shared options require `dress_data` and `dress_target_2` plus exact
bundle parameters. The `--browser-only` check loaded different Mio outfits in slots 3 and 17,
verified all 18 native actor plans stayed unchanged and reset the song. It did not start a concert.
SEKAI strips use the source ID. For packages, `#` means a local catalog position: the same entry
supplies both the initial and cached label. Asset IDs and cache keys remain internal.

## 2026-12-18 - on-demand readers and Live 1156

`tools/model_import` contains three selected-character readers built from the supplied sources.
The UI invokes only UmaViewer's own local .NET readers, not executables from configured data
folders. Private inputs, libraries, machine settings and caches are excluded. The guarded
`--local-readers` checks exercised uncached and cached Acheron, Argos and Chun. See `docs/CUSTOM_MODELS.md`.
`ViewerMain` releases runtime templates after the Live scene, not when its outgoing canvas closes.

Native attachment preloads use the IsExistAsset guard (0x57613F6, 0x32CE9D6); a missing exact
attachment no longer invalidates the recommended actor. Ordinary Play can cache the exact missing
Live ACB and stream dependencies privately before the existing preflight. Manual AISACs with
explicit default values now consume volume and pan graphs, distinct from time-driven gain.
The guarded `--emu-1156 --seconds 48` run passed the actual Emu browser selection and native
10-person, four-vocal playback through the first 49 seconds. It is not a complete song receipt.

## 2026-12-17 - native Custom Game Data readers

`Settings > Custom Game Data` uses the existing settings column and separate data/asset maps.
See `docs/CUSTOM_MODELS.md` for local inputs. Silver Palace, Honkai: Star Rail and Wuthering Waves share
the native ModelViewer decoded format and exporter (source hashes in `ExternalGmdl.cs`). The
CGSS adapter uses the supplied viewer's bundle index, platform reader and texture handling.
SEKAI resolves cached UnityFS dependencies, removes foreign script references from the in-memory
model copies, then reconstructs passive skins. No third-party program or game script is launched.
`--game-data WORKSPACE --games pjsk cgss` runs guarded UI and reader checks without a concert.

The twelve Unknown Behaviour messages were Unity VFX Graph 14.0.12 template imports, not Live
prefabs. The HDRP suboutput GUID `081ffb0090424ba4cb05370a42ead6b9` was absent in URP. No project
VFX graphs or package dependents were present. Removing the unused VFX Graph dependency stopped
the warnings without disabling Unity logging. Native URP and Shader Graph remain installed.

## 2026-12-17 - external game path configuration

`Config.external_game_datapath` persists external folders independently of `MainPath`.
`JsonUtility` omits dictionaries, so Config uses the installed Newtonsoft JSON library for this
map while keeping Unity field serialization for the existing settings. The Custom Models path
form reads and updates the configured tag. `ConfigPathsChecks.cs.txt` tests a synthetic legacy
config and custom tag across save and reload without writing the user's file.

## 2026-12-17 - cascading Custom Models picker

Full Live's `Use recommended` fills the native roster. `Use custom cast` and `Use native cast`
switch visuals without erasing per-song choices. `OfflineCatalog.Select` bypasses defaults and
custom assignments in native mode. The main tab and cast grid share `CustomModelsPanel`. The strips reuse
`UmaUIContainer`, the Characters scrollbar and the PageManager input. Games group by local tag;
`+ Add Path` links registered rigs to a local source. Never derive actor selections from a path.
With the modal closed, a passive world clone uses the existing orbit viewport. Unload restores
native renderer visibility. With the modal open, the slot grid changes only `OfflineCatalog.Choose`;
native selectors stay active for vocal, costume and roster ownership. The old Advanced screen and
standalone song picker are superseded. Use `rehearse_live.py ORIGINAL FRESH_OUTPUT --browser-only`
for the guarded Play check without stage loading. Do not refresh scripts during Play.

## 2026-12-17 - preview depth order

The reported Akane 3606 screenshot matched the old preview (0.977 correlation). On D3D11,
preconverting the projection with `GL.GetGPUProjectionMatrix` before `GL.LoadProjectionMatrix`
reversed depth order. Passing the orthographic matrix directly restored front surfaces. The
768 px chest crop in `LibraryChecks.cs.txt` went from 964 to 5911 light dress pixels with
identical silhouette coverage. Changing face culling alone did not correct the image.

## 2026-12-17 - preview pixels and Advanced cast controls

The camera-based picker produced transparent textures. `CustomModelsPanel.DrawPreview` now uses
`Graphics.DrawMeshNow` on the registered bind meshes, per-submesh diffuse maps and cutoffs,
following the render-target isolation pattern in `StoryStillRenderer`. No scene camera or clone is
needed. Four 768-square images matched byte for byte between Edit and Play during the check.
The earlier Advanced version used a per-role dropdown grid and separate source and shading tabs.
Its initial selection tests ran on an isolated canvas. `check_live_layout.py` compares dirty UI components without resetting them.

## 2026-12-17 - independent Custom Models browser

`CustomModelsPanel` uses the existing top bar, tab switcher, search fields and Full Live mode
selector. `OfflineCatalog.Models` merges song defaults with local `Profiles/*.json` by model ID.
A profile alone does not replace a performer. The importer validates paths and target joints before
publication. CGSS v1 metadata supplies the part visibility, FBX material order, texture bindings,
colors and shader switches. Keep exported data, generated materials and private profiles out of Git.

In an isolated Unity canvas, `tools/fidelity/offline_rig/BrowserChecks.cs.txt` verified the tab,
search, four entries and assignment of an unassigned CGSS model to role 4 on a fixture song,
then native reset. The subsequent guarded `rehearse_live.py --auto` run passed the real role-18
handoff and reset, 18-actor native Live 1083, 4,380 captured pictures and clean restoration.
The unified Miku had 2,216 active mouth frames; all five vowels and blink reached 100.

## 2026-12-17 - unified Sekai face and imported shadows

`prepare_1083.py` pairs the supplied ProSekRuntimeExporter/2.1 FBX and GLB using material order,
`sekaiMaps`, skin colors, UV1 and morph names. `OfflineLiveFace` drives the unified facial mesh
from presented native weights. `OfflineSekai.shader` uses head-relative face shading adapted from
`ProSek/tools/fbx_viewer/index.html`; the imported shadow switch leaves native actors alone.
In Unity, mouth A moved 316 vertices over 1 mm; all five vowels reached 100 in Full Live 1083.
The first recording stopped at 87.5 s on drive loss, not a completed playback receipt.

## 2026-12-16 - adjustable custom model tint

The screenshot matched 1083 at 5.667 s (output frame 170). The authored `CharaColor` and toon
shadow multipliers stack with the stage grade on diffuse-only imports. `Director` now hands the
replacement a copy of `BgColor1UpdateInfo`, leaving native renderers and retained material state
alone. `OfflineLiveVisual.Tint` blends RGB toward the brightest channel, preserving alpha, HDR
peak and black. The Models dropdown defaults to 50%, with 100% retaining the old behavior. It is
a viewer preference, not an inferred game setting. Matched Game-view checks at 3, 4, 5.667,
7.333 and 13.4 seconds preserved stage and role count. At 5.667 s the red-blue gap in the center
crop fell from 89.76 to 75.02; the right-side control region was unchanged. The 13.4 s inset
stayed below 0.53% near white. `CustomTintPreservesPeakAlphaAndBlackouts` passed in the Editor.

## 2026-12-15 - imported tail constraints

`Skn_Tail_03` reached 91.24 degrees from rest at 54.0 s and 103.70 degrees at 114.5 s in the
first complete automated 1083 capture. The generic hair spring solver was publishing unconstrained
world positions on the entire tail, including its two terminal fins. `OfflineLiveSprings` now uses
deferred simulation for that chain only, filters relative swing on the Live clock and distributes
one adjustable bend limit over bind lengths. Rotation-only publication fixes the local offsets;
fin controls follow the last segment. Hard formation moves and seeks reset the simulation.
`AppearanceChecks.cs.txt` checks fast turns, rigid fin attachment, pause and reset in a disposable
scene. `review_rehearsal.py` reports measured `Skn_Tail_03` motion independently of the control test.
In the repeat 1083 render the same samples measured 0.00 and 0.92 degrees, with a 10.76-degree
peak over 286 visible samples. The earlier 103.70-degree fold did not recur.

On the workspace exFAT drive the allocation unit is 1 MiB. A 1080p capture of 4,380 JPEGs
therefore needs much more disk space than the compressed file sizes suggest. `--auto` streams
RGBA frames to the installed FFmpeg process and uses a stream copy when adding the listener mix.
Explicit-path diagnostic runs retain JPEGs. Neither route deletes previous captures.

## 2026-12-15 - Live 1083 inset highlight correction

The supplied crop matches 13.400 s. The main camera did not contain the affected face; the
`MultiCameraComposite` camera did. In a short isolated probe, hiding Miku reduced near-white
coverage to 0.59%; keeping Miku and suppressing only specular reduced it to 0.67%. TSER's
`_TripleMaskMap` defaults to white. `Gallop__3D__Chara__Toon__TSER.hlsl` DXBC 106-110 adds
its green channel times specular to diffuse. `OfflineLiveVisual` now overrides `_SpecularColor`
only for the diffuse-as-toon fallback with no mask or a generated coverage mask. No global
lighting, native actor material or source prefab edits. At the same timestamp RGB >248 in all
three channels dropped from 19.426% to 0.522% (reference frame 832: 0.512%).

`rehearse_live.py` no longer waits for 4 GiB on the already-running Editor. It retains the config
locks, source checks and an emergency Windows commit reserve. A short `--probe` changes only
diagnostic frames and is forbidden for `--auto`. Never call `HandleUtility.IntersectRayMesh`
on the stage's runtime meshes: that diagnostic crashed Unity. Use camera bounds and controlled
renderer comparisons instead.

## 2026-12-14 — automatic secondary rig and fixed export

`FaceDrivenKeyTarget.ProcessMorphCore` records the applied value before blink input is restored.
`OfflineLiveFace` binds matching `Fac_*` shapes on the runtime renderer. The full-quality `quality-03`
run recorded 4,380 consecutive 1080p30 frames plus a terminal sample, not duplicated video frames.
A separate `--benchmark` run measures real Editor speed; fixed recording is not a realtime result.
The checked `alignLimbs` profiles now resolve 52/52/51 target joints from wrist descendants and
spine topology. `OfflineLiveSprings` uses the existing external-clock DynamicBone path on runtime
copies. Ellen's tail was authored as sibling transforms; joining them preserves bind-world matrices.
`tools/fidelity/rehearse_live.py --auto` uses an already installed feature worktree, not save data or a
previous capture. See the model guide for setup and `not_working.md` for the acceptance boundary.

## 2026-12-14 — native rehearsal and audio clock

The connected feature Editor ran the 18-role recommended 1083 roster in `LiveScene`. A first
instrumented run measured backing audio up to 3.803 seconds ahead of the timeline. `Director.PlaybackTime`
now uses samples/frequency for normal-speed, single-track native playback, with the original delta
fallback and the existing manual/seek/record branches. The next run reached 145.94 seconds with the
music still playing. A separate Editor-only capture observes the final listener and Game view without
writing the original configuration or changing the playback rate. Run `tools/fidelity/rehearse_live.py`
and `review_rehearsal.py` as described in the model guide. Historical fixture-only limits below predate
this result. The legacy sweep remains deferred; native-looking materials still require visual review.

## 2026-12-14 — Full Live model controls

The Full Live selection panel now builds a Models tab from the local catalog. A CanvasGroup
keeps the native roster in place for Play and draft saving. `OfflineCatalog.Choose` stores
per-song display overrides only. `UmaViewerBuilder` publishes the mode before binding actors;
`OfflineAvatarPose` optionally aligns limb directions without mutating other outfits' rest pose.
`Director` delivers slot-filtered directional light, rim and character color to the replacement
renderers. `install_1083.py` maps the private FBX materials to the project's Toon/TSER shader
(coverage from `_TripleMaskMap.b`) and adapts the copied CGSS opaque pass to `UniversalForward`.
Compiled and tested catalog selection independently; no native playback or pixel-parity claim.

## 2026-12-14 — private Live 1083 trio

`tools/fidelity/prepare_1083.py` builds a scoped catalog from the supplied Ellen FBX, Sekai
`Dancer_21_0` and CGSS master row 234 plus its matching parts. The static isolated build
validated 21 joints per model and rendered all three. `render_1083.py` uses the bind transforms
from `Chara_Avatar.asset` (`m_AvatarSkeletonPose`, not `m_DefaultPose`), `characterSettings`
motion indices, worksheet keys and `LiveNativeMotionClock`. The custom camera and formation
are for a three-person cut only. See `docs/OFFLINE_LIVE_MODELS.md`; no game assets in Git.

## 2026-12-13 — offline renderer layer ownership

`OfflineLiveVisual` adds the camera bit used by `LiveRenderSession` to the clone's existing
rendering-layer mask. `OfflineAvatarPose` identifies the joined head branch under the body neck.
Its renderers follow `LiveNativeModelRenderState.ResolveLayer(true)`; body and single-mesh
renderers use the body layer. `LiveNativeReflectionSession.EnterActorLayers` also passes selected
clones through the existing `LiveNativeReflectionLayerScope` for per-camera changes.

In `layers-02`, `check_offline_pose.py --render` and `review_offline_render.py` checked 110 PNGs
and 268 color measurements. Only the 16 intended filtered frames differed. All 55 ordinary
frames matched `surface-01` pixel for pixel. The isolated test supplies the layer choices,
uses the production scope for restoration, and checks the mask separately from camera culling.
It does not run the native URP render graph or a real concert.

## 2026-12-13 — generated head and body camera verification

`tools/fidelity/check_offline_pose.py --render` projects the generated source motion independently
of the recorded bone transforms. In `surface-01` the fixed Direct3D 11 camera captured 55 frames.
The green body and cyan head tracked within 0.332 pixels of their predicted centers on all 40
visible frames. The blue control stayed visible. Only the control was visible on frames 12–15,
and the red original-renderer marker returned on frame 45. `tools/fidelity/review_offline_render.py`
rechecked all 146 color measurements and decoded the replay against the saved PNGs.

## 2026-12-13 — assemble two private skinned parts in Edit Mode

`OfflineLiveImporter.RegisterPair` identifies the body by its Hip and uses a preview scene to
align the two Head transforms under the body Neck. The alignment follows `CharacterBuilder.cs`
lines 311–325 in the CGSS viewer. The importer keeps separate skin bindings and existing slot
assignments. See `docs/OFFLINE_LIVE_MODELS.md` for the input and scale requirements.

`tools/fidelity/check_offline_pose.py --play` passed 19 pose checks, 10 registration groups and
165 slot observations in `assembly-01`. The generated two-part prefab survived reimport and
tracked for 40 visible frames with maximum Head separation of 1.67e-8 Unity units. The test
checked source prefab bytes, catalog preservation, active scene state and preview cleanup.
Real model geometry, materials and concert playback still need verification.

## 2026-12-13 — restore native rendering when a replacement fails

`OfflineLiveVisual` validates triangle geometry, bind poses and positive finite weights with
in-range bone indices at bind time. The follower retains the validated mesh and bone references
and rechecks visibility, geometry, and materials before suppressing the active native outfit.

`tools/fidelity/check_offline_pose.py --play` passed 19 pose checks, six registration groups
and 165 observations across 55 frames in `renderer-04`. A disabled skin, removed mesh and
removed wrist restored the affected native renderer on frames 30, 35 and 45 respectively.
Slot 1 stayed unassigned. The generated face and body use distinct joints and bind rotations.
These results cover renderer state and transforms. Camera output and audio remain unverified.

## 2026-12-13 — standalone model inventory

`tools/offline_model_inventory.py` reports common ASCII FBX and glTF metadata issues before
import. Its checks distinguish mesh declarations from scene-reachable weighted mesh references.
The nine cases in `tests/test_offline_model_inventory.py` cover invalid indices, mismatched
attribute counts, unattached meshes, rigid accessories, empty FBX geometry and uninspected files.
No external buffers or game bundles are opened. `review` never implies a complete character.

## 2026-12-13 — CGSS split-rig profile, isolated EditMode and Play verification

The previously exported `0020.gltf` hierarchy (nodes 7/8/50 and 54–61) has sibling Hip/Waist
branches and a second head under the body neck. This is structural evidence, not a complete pilot.
`OfflineAvatarPose` now moves the shared parent and drives both heads with their own bind offsets
when `rig` is `cgss`. `OfflineLiveImporter` checks the target before CGSS registration and during
catalog validation. Generic imports remain opt-in with no automatic assignments.

`tools/fidelity/check_offline_pose.py` passed 19 pose/catalog checks and six registration checks
on a generated skinned prefab. With `--play`, the same runner also exercised the production
follower and renderer gates for 55 frames: 40 visible, 4 hidden and 11 restored after a lost
joint. Both assigned and unassigned slots behaved as expected. This checks generated transforms,
not camera output or audio. See `docs/OFFLINE_LIVE_MODELS.md`.

## 2026-12-13 — optional offline Live models, synthetic verification only

`OfflineLiveImporter` registers private prefabs; `OfflineAvatarPose` maps rest-relative joint
motion and hip translation. `OfflineLiveVisual` follows the original performer, while
`LiveActiveOutfitOwner` controls visibility and restores the native outfit if a binding breaks.
See `docs/OFFLINE_LIVE_MODELS.md` for the catalog, rig contract and validation procedure.

The saved Unity 2022.3.62f3 fixtures passed 10 pose/catalog and 8 renderer checks. Re-scoring
`G:/R/_work/phase3/play-canary/run-01` verified 140 synthetic frames over two Play cycles and
10 saved GPU readbacks. The four production source hashes match that run's `command.json`.
This does not verify an actual character, music sync or ordinary native Live playback.

## 2026-11-22 — session handoff, model attribution and current verification queue

The consolidated handoff is `docs/SESSION_FINDINGS_20261122.md`. Earlier findings are attributed to
**Claude Opus 5.5** and **GPT-6-Astra**; the newer handoff/documentation is attributed to the
session-reported label **`kimi-k3.1-pro` (`k3.1-pro`)**. These are session attribution labels, not
independent underlying-model verification. The intermediate `qwen-4-max` attribution was explicitly
corrected by the user and is not used for the newer docs.

Commit `1710afb878cc38a7875579b30d58c0ce9df6cdf1` was pushed as `origin/broken`. Its exact inventory is
2,588 paths (2,474 added/114 modified): 631 C# files including 194 editor tests, 355 ShaderLab + 318 HLSL
sources, 1,218 `.meta` files, tools, tests and reports. The handoff contains the complete area/type
inventory and functional summary. This push is not an all-live or visual-acceptance claim.

Current gates: the 86-shader varyings repair still lacks Unity's per-shader compile receipt; live1037's
`BgLiveWave`/`BgLiveWaveDistortion` port is only partially decoded; live1082's authored negative-scale
collider warning remains visible; the pilot/full62-live sweep has not completed; facial/ear/tail DrivenKey
measurement, ten-gacha underlay replay and 36 compiler warnings remain open. The post-push, uncommitted
`tools/fidelity/native_body_disasm.py` adds offline October PE/capstone disassembly but is not a completed
wave port. See `not_working.md` for the acceptance boundaries and required next measurements.

## Project tooling — added 2026-11-11

Read these project-local skills when the task matches; they supplement, never replace, `AGENTS.md`:

- `.agents/skills/live-analyzer/SKILL.md`: native live-data investigation using the existing offline
  inventory/roster tools and preserved catalogs. It does not certify Unity import, playback or pixels.
- `.agents/skills/code-helper/SKILL.md`: bounded literal source lookup and read-only status/catalog access.
- `tools/code_helper.py`: local standard-library CLI, Python3.10+, always invoked with `-I -B`.
  `status` runs only Git read commands with optional locks disabled; `find` excludes configuration,
  caches and symlink escapes; `live` checks the existing inventory manifest/hashes without silently
  refreshing native data or claiming runtime verification. Read full target files before editing.

```bash
python -I -B tools/code_helper.py status
python -I -B tools/code_helper.py find "ApplyFormation" --scope runtime
python -I -B tools/code_helper.py find "PreScreenMakeup" --scope all --limit 50
python -I -B tools/code_helper.py live --catalog "D:/captures/current-catalog"
python -I -B -m unittest discover -s tests -p test_code_helper.py -v
```

`live --music-id` uses an ID actually present in that catalog; `--keyword` filters titles/IDs. Retain all
unselected/blocked variants in catalog-wide accountability. Output is JSON on stdout; no auto-execution,
network, downloads, package installs, native DLL calls or engine operations occur in this helper.
Fresh native probing remains in `tools/fidelity/live_inventory.py` and `live_roster_evidence.py`;
applicable probes require existing UnityPy/sqlite3mc dependencies and the normal preservation guards.
Agents that do not discover `.agents/skills` automatically must read the matching `SKILL.md` directly.
No Claude plugin settings, automatic hooks, global skills, or permissions were changed.

Related fork: https://github.com/zuoy865-stack/UmaViewer, reviewed at
`e2549ba4de9d88a696cb1bef82a85f1bb464ed0a`. It supplies `.agents/skills/live-analyzer/SKILL.md`
and `scripts/live_reader.py`, not a separately named code-helper package. No reuse license was found;
these local skills/helper are independently authored around existing project code, and upstream files,
bytecode, scratch scripts, workflows and DLLs were not vendored. Its helper is not an independent fidelity
oracle: master connections are write-capable, stage parsing is heuristic and CUTT output lists node names.
Keep those limitations distinct from the source-of-truth rules here.

Verification: local helper14/14tests pass, including malformed/tampered catalog rejection, missing-ID
handling, byte/mtime preservation, bounded searches and read-only Git arguments. This is **not** the
current Unity/GPU suite. Native code/shader integrations below still require coherent source freeze,
protected engine tests, actual worksheet imports and full catalog playback.

## 2026-11-20 — gacha dark-blue underlay implemented (was: Unity sky/ground horizon)

The Nov 8 research (`docs/GACHA_BACKGROUND_CLEAR_VERIFICATION.md`) was complete but production was never
changed: `GachaReplaySession` still did `_camera.CopyFrom(builder.AnimationCamera)`, inheriting
`CameraClearFlags.Skybox` and the template's chroma green, so the empty underlay drew Unity's horizon.
Native draws a solid-clear background camera at depth5 (`CreateBackgroundOrthoCamera 0x4B96150`/`0x4B767E0`,
clearFlags2) under a depth-only motion camera at depth6 (`0x4B97960`, clearFlags3).

Fix: capture the freshly created owned camera's `backgroundColor` **before** `CopyFrom` (the engine Camera
reset, RGB #314D79 alpha0 — read from the engine, not embedded), then force `SolidColor` with it. One owned
camera clearing first reproduces the native empty-underlay result without a fake quad or a global skybox
change. New `GachaCameraBackground.TryEvaluate` consumes per-cut `CameraBackGroundKeys` per
`AlterUpdate_CameraBackGround 0x4F87E30`: no upload when empty/before first key, destination interpolation,
clamped RGBA lerp. The colour resets to the default on cut change/seek (each cut-in owns a fresh camera).
`_baseColor` (white list-editor metadata) is never treated as a command. This respects the two installed
overrides: Sakura Laurel 107602 → black at local frame 299, Winning Ticket 103503 → #314D79 at frame 0.

Verified:
- `GachaCameraBackgroundTests` (6) reproduce the defect (`CopyFrom` copies Skybox) and pin the engine
  default, empty-track no-op, both installed overrides and clamped destination interpolation incl. alpha.
- **All 35 gacha suites: 604/604, 0 fail, 0 skip** (`gacha-underlay-engine-20261119-04`). Attempt `-03`
  reported 594/1 fail/9 skip because native-data env vars were not supplied (`--native`/`--shader-bundle`
  omitted) — not a code failure; `-04` supplies them and runs those cases.
- Actual guarded single replay `gacha-underlay-actual-20261119-01`: all 28 samples across the whole replay
  read `SolidColor` + exactly (0.192157, 0.301961, 0.47451, 0); terminal reached; **0 warnings/0 errors**
  (the earlier 12 session warnings did not recur); native preserved.
- Isolated render `gacha-underlay-isolated-20261120-03` (culling mask 0, i.e. clear + post only): raw underlay
  **exactly #314D79** throughout; after the cut's grading it reads dark blue (#294B82, #3C5E91, ...). The one
  white sample (t=12.33, SSR reveal) is the authored full-screen flash, not the clear — its frame is non-uniform.

Not claimed: native `BackGround2DList` / orthographic-size composition (crd108101_001 has 2D entries) and
native split/wide composition remain unimplemented; corner pixels in normal frames are authored scenery,
correctly covering the underlay. No official-pixel parity.

## 2026-11-19 — native system-text body motion uses original-clip Playables; material reads owned

**Nonlegacy body motion (was: legacy conversion sampled0of27bones).** `LiveNativeMotionClipLibrary.SamplingClip`
flipped shipped compressed nonlegacy clips to `legacy=true` and sampled them through legacy `Animation`,
discarding their curves. Matching-October decode (`D:/il2cppdumper/_dump_oct/GameAssembly_dump.dll`) shows:
route is authored, `UseOverrideAnimation0x4E062E0 = ((key+0x6C ? +0x74 : +0x68) > 0) || +0xB0` (system-text ID or
run mode), never `clip.legacy`; `SimplePlayableAnimator.SetClipInternal0x32B1570` retains the original clip in an
`AnimationClipPlayable`; `PlayMotion0x32B13BF` sets raw float time; `SetInputWeight0x32B1730` writes current `w`,
previous `1−w` (blend only if previous exists, `w<1`, clips differ); `Evaluate0x32A8220` is Pause→`Evaluate(0)`→Play
on the model Animator (`ModelController.Init0x519D04A`), enabled by activation `0x5651FE0`. No root-motion/IK/
loop override in that chain. `LiveNativeMotionTarget.SampleSystem` now evaluates original clips through an owned
manual graph with zero delta (native graph is GameTime; Manual prevents a competing PlayerLoop pose writer).
The ordinary legacy live path is unchanged and still rejects nonlegacy clips rather than converting them.

Measured Unity facts that shaped the fix: `Animator.hasBoundPlayables` stays `true` after `PlayableGraph.Destroy`,
`Update` and `Rebind` (`playable-binding-probe-20261119-01`), so it cannot detect a live competing owner — replaced
by an explicit process registry released by `Dispose`. Editor-authored clips populate their binding cache on the
first sample of any kind (`SampleAnimation` included); installed bundle clips stayed unchanged.

Verification: protected `nonlegacy-motion-engine-20261119-03` **45/45**, 0 fail/skip, root Passed (motion, system
motion, system-text frame and system-text suites). Installed witness `diagnostic-13-production-system-motion`:
actual nonlegacy `anm_eve_chr1001_00_idle01_01_loop` through production `SampleSystem` matches Unity's direct
original-clip sampler **exactly** (max position/rotation/scale error 0 at t=0,.37,1.893,.12), 25 bones move, rebind
after dispose exact, Animator state restored, borrowed source unchanged, 65 native fingerprints unchanged,
0 warnings/errors. Ordinary live regression `live-nonlegacy-regression-20261119-11`: 18 actors, no environment
overrides, song 0→3.299s, 11 Chest samples moving, 130 Game frames with exactly one listener, 0 warnings/errors
through teardown, sources/native restored. Attempt `-01` (20/22) and `-02` (44/45) retained: `-02`'s failure was
a test constructing two owners on one root, which destroys their shared `Animation`; production builds one target
per root and disposes before rebuilding, and the corrected test keeps the rejection assertion.

**Borrowed material reads (was: in-memory source equality false).** Installed diagnostic07 showed even
`HasProperty`/`GetFloat` on an imported source material adds saved properties/keywords. `LiveNativeMaterialBinding`
preflight now reads owned scratch copies, deduplicated per source and released by `using` even on failure.
Protected `material-preservation-engine-20261117-02` **74/74** root Passed (attempt `-01` never dispatched; retained).
Installed diagnostic11: `borrowedUnchanged=true` across materials, transforms, renderers, AssetHolders, facial assets
and clips; 39 bones move via both samplers; 0 warnings. Diagnostic10's only remaining change was caused by the
*diagnostic's own* `AnimationUtility.GetCurveBindings` expanding editor curve caches — removed in diagnostic11.

Not changed, still open: the facial/ear/tail `LiveNativeSystemTextSamplingRig` still samples DrivenKey clips via
`LiveNativeSystemTextResources.SamplingClip` (legacy-flipped clone). It has its own Repeat/clamp time contract and
needs a real installed DrivenKey clip measured before changing it. Receipts:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/` and
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-real-model-20261115-em4ot9c4/evidence/`.

**`UMAVIEWER_UNPORTED.md` reconciliation.** That untracked inventory (Nov 17 11:42) predates the fixes above and
mis-states several items. Its "single highest-value port" claim that *"the port has NO `WashLightController`"* is
false: `Assets/Scripts/umamusume/Gallop/Live/Lighting/WashLightController.cs` implements floor-plane and camera-
frustum projection, raycast shortening, fade bands and per-camera meshes from October RVAs, and is published per
camera at `LiveStageLightingSession.cs:106`. Its cited reconstruction is from a different build
(`GameAssembly_rebased_fresh.dll`, TDI 26480, "10 of the 69 methods" decompiled) — not authoritative under §1. The
`gapfinal.py` PORTED verdict is name/namespace based and misses `Gallop.Live` types. Whether beams match native
motion is unmeasured, which is distinct from "not ported". Its Part 1 lines for PMX physics, borrowed material
reads, nonlegacy motion and the crowd palette are superseded by the measured entries in this file.

## 2026-11-17 — actual PMX export preserves loaded model and ongoing playback

The real installed-model export failure (EnablePhysics left false) is repaired with a synchronous export
scope. It captures/restores transform poses, physics/eye-tracking flags, original mesh references and
blendshape weights; generated facial shapes are added only to owned mesh copies, preserving authored
blendshapes. Animator.WriteDefaultValues replaces Rebind, retaining the current controller/state clocks.
Facial export samples only the requested transform morph in a restoring scope, without publishing tear,
manga, material or spring consumers. Billboard objects/meshes are tracked by exact created identity;
existing same-name objects are untouched. Bake/readable/sphere/PNG temporary resources are released,
MeshFilter.sharedMesh avoids implicit clones, and output writers use deterministic disposal.

Protected `export-state-engine-20261117-01` passed22/22cases (export failure restoration/facial sampling
plus20preview regressions),0failures/skips/rootPassed. Actual `preview-export-actual-20261117-03` then passed
browser model loading, natural play, pause, resume, clip switch, real PMX export/readback and post-export
playback. Output:5,735,445bytes,13,968vertices,437bones,8parts,79,944indices,240morphs. Original mesh IDs/counts,
physics, eye tracking, FaceOverride, all captured local poses/active flags, Animator state clocks and
facial weights were unchanged; post-export28bound transforms included14moving ones.0warnings/errors
through the complete guard interval, source/native/Config preserved and clean scene restored. This verifies
that installed preview workflow and PMX structure/state preservation, not general visual PMX equivalence.
Receipts: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/`.
Prior failing export receipt remains. Full model reload/multi-variant coverage and unrelated native/gacha
fidelity gaps stay tracked separately.

## 2026-11-17 — normal Play crowd-source registration verified without environment overrides

The user's repeated FileNotFoundException exposed a real admission gap: earlier accepted run08 supplied
crowd source paths only in its temporary verification environment. Ordinary Play returned to the missing
installed plaintext metadata path after cleanup. `LiveNativeCrowdSourceRegistration` now saves validated
source pointers in the viewer-owned `Application.persistentDataPath/NativeSources` directory, keyed by
normalized installation path. It validates the source pair with the existing decoder, records source
hashes and the installed GameAssembly hash, writes atomically, and revalidates on use. A changed game
installation, changed source revision, malformed/oversized receipt or partial environment override fails
explicitly. No guessed palette, machine-specific production path, game-file copy or original Config edit.
`Uma/Register Native Crowd Sources` remains an optional explicit override. Because Steam JP packs
`GameAssembly.dll` in-process and ships no `global-metadata.dat`, `ReadForPlayback` now keeps
intact registered snapshot pairs working across launcher updates and falls back to
`LiveNativeCrowdProfile.PortedNative` (`StaticVariableDefine.Live.ChoreographyCyalumeStatic` Oct
`0x57775B0` / Nov 3 `0x58F4600` + `CyalumeDefineStatic` Oct `0x577B320` / Nov 3 `0x58F6850`,
verified byte-identical across builds), so game updates never require re-dumping.

Actual `crowd-registration-actual-20261117-01` wrote the previously absent viewer-owned receipt and read
back20native palette entries with both environment overrides absent. `live-registered-crowd-20261117-10`
then passed ordinary UI startup/native18actor playback with the same absence assertion,0warnings/errors
through teardown,99Game frames with exactly one listener and6bone samples over song0..2.549333s showing
Chest rotation changes. Config/native/source/settings/scene state restored; no per-run crowd-path injection.
Run09 reached playback but lost MCP transport; its failed receipt remains. Only read-only observation
reconnects were added; arm/Play/leave are not blindly repeated.

Protected `crowd-registration-engine-20261117-01` passed30/30,0fail0skip/rootPassed, covering missing,
malformed, foreign-installation/changed-binary and failed-registration preservation paths plus existing
crowd/GPU texture contracts. Full offline `compile-crowd-registration-2026-11-17-02` passed917sources in
five assemblies,0errors/**36warnings**, exact source/reference hashes/mtimes/membership unchanged. Prior
compile-crowd-pose-prop01 stopped with a Windows result-file replacement sharing error after Plugins;
that harness failure is retained and not counted as a source compile pass.

Receipts are under `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/`;
compiler: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-crowd-registration-2026-11-17-02/result.json`.
This fixes the reported crowd data source exception for ordinary playback. Full-duration/catalog/pixel,
PMX state restoration, nonlegacy override motion, gacha diagnostics and compiler warning cleanup remain
separate work; do not extend this bounded playback result to those gates.

## 2026-11-17 — actual ordinary live startup and bounded playback pass

Guarded ordinary UI run `live-startup-actual-20261117-08` passed startup with18untouched selector slots
filled by the upstream random policy, native stage and actors, natural song-clock progression and actual
Chest bone rotation changes. The render-frame observer retained7samples from song0to2.2seconds and
129Game-render observations with0missing/multiple AudioListeners. The complete owned warning/error
interval was empty through teardown. Original Config/source/settings/native files and explicit native
source-pair fingerprints were preserved; clean Version2 and process environment restored. This is a
bounded startup/playback result, not full-duration/catalog/GPU-reference parity. Receipt:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/live-startup-actual-20261117-08/`.

The preceding run07 did reach18actors and44.895977seconds, but transport failed and prematurely released
the diagnostic observer. Main reconciled the exact owner, recorded runtime state, requested guarded leave
once and verified cleanup; its original failed receipt remains. External runner now retries only read-only
observations on reconnect and retains diagnostics until restoration is confirmed. No repeated Play.

Further shared startup repairs measured in these runs:
- `LiveNativeCrowdProfile.ReadForPlayback` accepts an explicit indivisible process environment pair
  `UMAVIEWER_NATIVE_GAMEASSEMBLY_PATH` + `UMAVIEWER_NATIVE_METADATA_PATH`, retaining revision/hash checks.
  This installation has no plaintext installed metadata; guarded runs supplied the existing matching
  October extracted files. No machine-specific path is in production, no palette fallback, and neither
  original Config nor persistent environment is changed. Ordinary runs without readable installed data
  still require those source inputs. Actual decoder returned20palette entries. False E8bytes inside
  pinned constructor instructions now use wide signed rel32 comparison instead of overflowing uint.
- Crowd source textures are non-readable. Copying identical GPU format/color space/mips using
  `Graphics.CopyTexture` replaces unsupported Texture2D Instantiate; only owned sampler wrap becomes
  Repeat. Asymmetric GPU readback compares every mip byte, and source state remains unchanged.
- Pose binding consumes the pre-effect native transform inventory. Eight manga prefab `top` nodes are
  effect helpers, not skeleton ambiguity; native bone/AssetHolder identities remain authoritative.
- Props now use the live render session's bundle reader. Their shadow dependency was already privately
  loaded by stage resources; a second AssetManager load caused duplicate-CAB errors. Props teardown still
  precedes provider release. Routing assertion is distinct from the passing real startup above.

Protected current crowd/character regression run passed82/82,0fail0skip/rootPassed; prop routing1/1.
Embedded-source10/10passed and actual stage-source construction resolved21objects/5UV materials across
31bundles with0diagnostics and43unchanged native fingerprints. Source compiler after the embedded repair
passed915sources/0errors36warnings; later crowd/pose/prop changes have Unity compilation/engine evidence
and still require a fresh complete offline compiler receipt.

Recovered installed LIVE-body diagnostic09: legacy `anm_liv_son1001_1st` moves39bones via production and
original direct sampling, active and inactive, with no diagnostics. Nonlegacy EVENT-body clips still fail
legacy conversion (0vs27); keep the native override-motion gap separate. Real preview browser playback/
pause/resume/clip-switch remains verified. PMX export restoration is pending. Local single gacha reached
`gac_chr_start_001` but returned12session diagnostics for UI sorting/dry audio/fog; ten replay not executed.
No full-workflow or warning-free gacha claim.

## 2026-11-16 — exact embedded stage source identity (engine rerun pending)

The guarded ordinary live1004 attempt03 passed the cold-renderer, atlas, listener and full container-root
mapping checkpoints, then failed because `_stageObjects` referenced an embedded GameObject with no
standalone AssetBundle container. The read-only controller probe found one root container only:
`stage-container-20261116-01/diagnostic-result.json` under
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-real-model-20261115-em4ot9c4/evidence/`.
`NativeFlareBundleReader`/`LiveResourceLocation` now retain exact catalog/CAB/pathID and the source-container
traversal anchor for such objects, without inventing an AssetPath. `LiveMovieAssetProvider` pairs raw and
imported serialized fields/array ordinals, exact script type occurrences, child ordinals and renderer
shared-material slots. Names only validate an already selected occurrence, never choose an object.
Conflicting references/aliases fail; missing managed fields can be recovered from the exact hierarchy.
Stage selections retain the native TDI28260/28267 carrier; material and held-prefab PPtrs use the same
mapping. Flare/crowd raw readers roundtrip the embedded Source, and reflection cache/equality includes its
raw identity. Provider teardown clears mappings before releasing only privately owned bundles. No
borrowed Material property queries, native/config/scene/package writes or content constants were added.

Five new cases in the existing `FlareNativeResourceTests` cover duplicate names, embedded stage/material/
selection/holder references, missing-field hierarchy recovery, unrelated/type/ordinal rejection, alias
errors, cross-reader roundtrip and cleanup; all prior fixture cases remain. They are source-only until
main's protected engine run. The sole approved offline compiler run and source-freeze receipts belong to
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-stage-embedded-20261116-diq0y725/evidence/` and
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-stage-embedded-2026-11-16-01/`.
Compilation is not an installed-startup, playback, pixel or all-live pass.

Latest measured checkpoint (supersedes older pending-workflow statements below):
- Protected lifecycle144/144, followup15/15 and container-path5/5 tests passed, zero failures/skips,
  root Passed, preserved protected inputs. Live attempts02/03 rendered214/252 Game frames with exactly
  one listener throughout and no atlas/listener warnings, but ordinary startup still failed at source
  mapping. Evidence is under `umaviewer-sequential-repair-20261114-ppa317ed/evidence/`.
- Actual installed preview `preview-actual-20261116-02` used the browser's character1001/idle01_01_loop.
  Natural/pause/resume/different-clip normalized deltas were0.4122822287/0/0.300318303/0.4212012549;
  changed bound transforms28/0/28/14 of28, no warnings/errors, Config/native/scene restored.
- Actual PMX export parsed5,735,445bytes,13,968vertices,437bones,8parts,79,944triangle indices and240morphs;
  mesh counts/IDs and FaceOverride stayed unchanged, but EnablePhysics changed: export acceptance FAILED.
- Native manual motion remains separate: original clip direct27bones; legacy/disabled-Animator playable
  routes0; synchronous enabled playable27 and actual viewer override Animator.Play/Update(0)27. No native
  sampler fix is claimed. Borrowed-material diagnostic07 attributes saved-property/keyword mutation to
  reads on the original material; clone-side reads are the queued repair, not done here.

## 2026-11-16 — lifecycle handoff, atlas ownership, and failed-startup admission

The bounded startup repair is source-frozen at
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-startup-lifecycle-20261116-sulcqqlg/evidence/source-freeze-lifecycle-01.json`.
`UmaSceneTransition` keeps the outgoing listener as the audio owner while `LoadSceneAsync` is held at
Unity's activation boundary, suspends the recorded outgoing listener immediately before activation, and
reopens a cancelled activation gate before rollback. Input/EventSystem selection ownership remains exact.
`UmaViewerBuilder.LoadLive` now performs the throwable Director/UI/timeline/music preparation in the incoming
callback before outgoing unload and carries the captured Director/mode into the committed playback callback.
`Director`/`SliderControl` admit pointer pause only for the exact live owner after successful Play; failed
startup and teardown invalidate that admission without fabricating a Stage resume. Direct
`StageController.PauseNativeLive` ownership failures remain strict.

`UmaResourceAtlasRequests` subscribes at `BeforeSceneLoad`, inventories the actual Resources sprite atlases,
and binds the authored `Common_Atlas` tag from `Assets/Resources/UI/Common/Common_Atlas.spriteatlas`. Unknown
foreign tags remain available to other subscribers; duplicate or recursively requested owned tags fail
explicitly. Subsystem reset and disposal remove only this owner's handler. Focused editor coverage includes
activation cancellation, exact listener/selection restoration, pre-ready/disposed slider admission, known/
foreign/duplicate/recursive atlas requests, and the pre-unload preparation route.

Protected Unity job `fac3b7ef62214663ac8820e547fe07f4` passed **144/144** focused lifecycle/renderer cases,
0 failures/skips, with root Passed and unchanged source/native/Config hashes and mtimes; the original scene
was restored. Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/lifecycle-focused-engine-20261116-01`.
The runner's post-job console receipt has0entries, but that is not a whole-workflow clean-console claim because
Play transitions can clear the captured buffer.

The exact frozen offline Editor-target compile covered **915 sources** in five assemblies, 0 errors and
36 warnings (29 runtime, 7 tests), with all12 declared changed C# files covered and final input integrity
verified. Receipt: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-live-startup-lifecycle-2026-11-16-01/result.json`.
The guarded live1004 startup/playback observation remains pending. The independent installed motion result
(legacy clone/direct sampler0 versus original clip direct27 bones) and borrowed-material attribution remain
open and are not claimed by this lifecycle repair.

## 2026-11-16 — cold renderer startup repaired; installed facial initialization measured

A fresh-domain Unity `ScriptableObject.CreateInstance(Type)` reproduction confirmed the reported
`TagToID` constructor exception in BOTH `LiveNativeReflectionRenderFeature` and
`LiveNativeCharacterRenderFeature`. Their static `ShaderTagId` lists ran while Unity was constructing the
ScriptableObject, poisoning Create, Dispose and OnDestroy for the entire domain. Both now defer
shader tag/property IDs to a nested type with an explicit static constructor, first accessed by rendering
methods. Managed light-mode constants and native draw ordering remain intact. Two fixture cases enter
through CreateInstance; the independent before/after diagnostic ran before static helper warmup.
After a Unity domain reload both feature create/recreate/dispose/destroy checks recorded zero exceptions,
zero warnings/errors, released objects and unchanged original scene handles/roots/dirty flags.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/`
`feature-cold-before-20261116-01/` and `feature-cold-after-20261116-01/`. This verifies lifecycle startup,
not GPU output or complete live startup. Listener/atlas/failed-startup pause repairs remain pending.

The completed facial-cache offline compile passes914sources/five assemblies,0errors/**36warnings**,
with exact unchanged compiler-input hashes/mtimes/membership:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-native-facial-cache-2026-11-15-01/result.json`.
Main's scalar-DTO installed diagnostic03 now completes actor1001/dress2 initialization:25renderers,
6skinned renderers,10821vertices,18owned materials,313Position transforms, valid disabled Animator,
4manga instances per eye,4tear owners,4spring containers, no initialization issues or logged diagnostics.
The exact prior Eye_base_info_R failure is cleared by the complete inactive helper cache.

Acceptance is still FALSE: the outer diagnostic root stayed inactive and the manual sampler observed
zero changed bones at0.37s. A separate active-root/manual-vs-direct clip diagnostic is required before
attributing this to production animation. Borrowed materials also changed: six body/head/tail materials
first differ between asset-read completion and loader finalizer entry, then four manga materials acquire
invalid keywords during initialization. No difference was recorded immediately after asset reads.
Native file hashes/mtimes (65inputs), original Config reference, singletons, scene state, owned objects,
bundles and streams were restored; these facts do not erase the in-memory borrowed-material differences.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-real-model-20261115-em4ot9c4/evidence/diagnostic-03/`
and `diagnostic-03-run-01/`. Actual browser/natural animation/export/live/gacha and pixel gates remain open.

## 2026-11-15 — installed facial helper cache repair (engine rerun pending)

Actual installed actor1001/dress2 initialization failed at `BuildNativeFacialBones` with
`Eye_base_info_R`, after the real indexed local closure reached `InitializeNativeLiveParts`.
The native `ModelControllerBehaviour.InitCacheTransform0x52EFA30` enumerates all transforms with
includeInactive=true (`0x52EFAB9`); its cache has no Position/skinning restriction. The viewer captured
only merged skeleton roots and then filtered them to Position, excluding valid non-skinned helper roots.

`UmaContainerCharacter` now captures every owned body/head/hair/tail/attachment descendant, including
inactive helpers, before merge. Original relative paths and merged/Position/Head-relative paths map
through exact retained replacement identities before duplicate retirement. Separate name/path maps retain
ambiguity instead of choosing the first same-name node; missing, ambiguous, moved or foreign targets fail.
Facial initialization consumes this complete stable model inventory. Late manga/tear/locator/collider/prop
instances cannot replace authored nodes; existing material/face/ear/manga/tear owners remain unchanged.
Cleanup clears both caches. No asset-holder table, source prefab, Builder/Director/loader, DB/UI/effect,
Animator clock or metadata edit was made.

Seven new cases in existing `LiveNativeCharacterInitTests` cover inactive head/body/independent-hair
helpers, exact nested and merged paths/parents, duplicate names/paths, outside-actor and late-only effect
rejection with rollback, late props/sibling moves and exact borrowed Transform/holder/target/material JSON
preservation. All50previous cases remain. Snapshot JSON uses EditorJsonUtility's serialized fields,
not Newtonsoft reflection over Unity Vector3/Quaternion properties. These57cases await main-owned Unity
execution; neither this source repair nor compilation establishes installed startup/playback acceptance.

Retained evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-real-model-20261115-em4ot9c4/` has the
original `evidence/installed-model-result.json` production failure and both detailed diagnostic attempts.
Attempt01 failed to compile the external probe (global FaceGroupInfo incorrectly qualified as Gallop);
attempt02 failed to serialize Vector3 before Container initialization. Its borrowed diff independently
records six SOURCE materials (body/face/eye/hair/mayu/tail) changing saved float/color arrays, with four also
changing invalid keywords. No Transform/AssetHolder/facial-target changes were reported. This distinct
pre-initialization material issue remains open, outside this cache repair; borrowedUnchanged=false must
not be hidden or relabeled as preservation. Main owns the scalar-DTO installed rerun and further attribution.
Native cache disassembly is retained at
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-facial-binding-20261115-dnd_k_gk/evidence/native-01/`.
Full compiler and exact source freeze receipts will be recorded below after completion; no Unity operation
was performed by this implementation agent. Actual browser, export, live/random/custom/recommended and
single/ten gacha workflows and native pixels remain separate acceptance work.

## 2026-11-15 — actual additive Unity verification:111initialization/layout +20preview cases pass

Main directly invoked the current synchronous NUnit fixture methods with each SetUp/TearDown in a new
owned additive EditMode scene, without unloading/saving dirty Version2 or entering Play. Results:
**111/111native-init/layout cases** and **20/20preview-animation cases**,0failures/skips, no unexpected
warning/error occurrences. The111includes all50native initialization,2loader lifecycle,49layout (including
explicit installed-read witness),7presentation and3safe-area cases. The20exercise actual Resources
controllers, Avatars, curve-driven bones, stale/fresh UI flags, ownership rejection, accepted browser
transport, pause/speed/switch/loop and dependent face/ear/camera/position/tail slots. These are actual Unity
method executions, **not a new NUnit TestRunner root-Passed job or installed browser/playback certificate**.

Receipts under `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/`:
`native-init-layout-additive-01/diagnostic-result.json` and `preview-animation-cases-additive-01/diagnostic-result.json`.
Both preserve original scene handle/root IDs/dirty flag and source/Config fingerprints (`changed=[]`);
only the exact owned transient scene was closed. Original Config remained OS read-locked/unparsed.
Native resources/globalgamemanagers hashes+mtimes and process environment matched in the installed-read
case. Prior96/111failed TestRunner result, no-dispatch dirty-scene rerun03 and diagnostic failures remain
retained. The cleanup and one-ULP fixture repairs now have passing-after direct engine evidence.

Latest complete compiler is914sources/five assemblies,0errors/**36warnings** at
`compile-preview-animation-2026-11-15-01`. User's full workflow request remains active: actual installed
model loading/reload, browser animation over separate frames, real PMX export/readback, random/custom/
recommended live startup/playback and local single/ten gacha remain separate unrun acceptance gates.
Do not infer all-feature or native pixel parity from these131focused method executions.

## 2026-11-15 — preview animation admission follows model ownership (runtime rerun pending)

Main reproduced the stale global gate in protected additive diagnostic02 using actual current methods:
UI.LiveTime=true makes public LoadAnimation return before any resource read; false reaches the entry
boundary. The same owned preview's valid Resources controller/private clip binding moves its real curve
boneX0->.25 over.25seconds at speed1, and0->0 at speed0. LoadedAnimation after a skipped request still
changed body/camera speed to.75 and progress to0 while the clip stayed unchanged. Diagnostic01 stopped
before body execution on redundant SetActiveScene; retained separately. Diagnostic02 restored the exact
dirty Version2 handle/root IDs/dirty flag and original Config/source fingerprints, with errors[]/console0.
Receipt: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/preview-animation-method-diagnostic-02/diagnostic-result.json`.

Existing void LoadAnimation remains compatible and delegates to TryLoadAnimation. Admission now checks
the target's IsLive/NativeLiveParts/ExternalAnimationClock before resource/controller mutation; stale UI
LiveTime no longer vetoes preview. It does not enable an Animator, reset global live state or change shared
LoadUma/gacha ownership. Both browser callbacks use TryLoadPreviewAnimation and publish LoadedAnimation
only after successful binding. Null/missing/controller/dependency errors propagate; mini unsupported-track
no-ops returnfalse. An optional per-request clip reader is only the exact asset boundary (default remains
entry.Get<AnimationClip>); recursive facial/ear/camera/position clips retain it, with no static test provider.

New PreviewAnimationTests contains20cases using actual Resources body/face/camera controllers, valid
runtime Avatars and synthetic Transform curves; it covers stale/fresh gate, live/external/native rejection,
accepted/rejected/error transport, mini no-ops, pause/speed/switch/loop and dependent clip slots. Native
rejection uses the existing real native initialization fixture. This is written coverage, not a current
runtime pass. New editor-generated meta GUID9490d75b52cdc3a4bb40c58fe921970a is unique; existing metas
and native-init/layout/DB/roster/gacha changes are preserved.

Frozen exact full compiler passes914sources/five assemblies(5/611/21/72/205),0errors/36warnings and all3
changed C# files with exact input integrity:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-preview-animation-2026-11-15-01/result.json`.
Repair snapshots/freeze and main-owned additive fixture invocation:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-preview-animation-repair-20261115-y6il9diz/`.
Actual20case rerun and installed browser/model reload/loop/nonloop/facial/ear/tail/camera playback remain
pending. Dirty Version2 blocks ordinary protected Play/general TestRunner; native-init/layout rerun03
was undispatched, so its last executed111case result remains96pass/15fail. Compilation does not replace
that rerun or actual model/export/live/random/custom/recommended/gacha acceptance.

## 2026-11-15 — measured native initialization cleanup and fixture corrections (rerun pending)

Protected Unity job `4c1a927c252947329f1178f7f5409b1d` ran111cases:96passed/15failed/0skipped,
rootFailed(Child). All32new manga cases passed; native initialization was40/50, layout44/49 and the
other10passed. Receipt: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/native-init-layout-engine-20261115-02/test-result.json`.
The preceding transport-interrupted attempt dispatched no tests and is retained separately.

Main's protected `native-init-layout-diagnostic-01/diagnostic-result.json` in that evidence root
confirmed the runtime cleanup defect: explicit Dispose removed roots/materials but leaked3owned
Avatar/face/override objects and4tear owners; direct EditMode root destruction also retained13owned
materials and left parts undisposed. Both active and never-active synthetic roots exhibited it.
`LiveLoadedModelParts.Dispose` now calls idempotent explicit character resource teardown before
material/root release. Root-destruction callbacks use a separate path that avoids recursively destroying
the root; only the callback-only `LiveNativeModelLifetime` receives ExecuteAlways. Character gameplay
callbacks remain PlayMode-only. Never-active models retain explicit owner disposal, not forced activation.
Terminal cleanup also releases owned native spring runtimes; borrowed assets/sibling outfits stay owned
by their existing lifetimes. Tests retain all prior checks and add direct resource/spring assertions plus
never-active explicit disposal within the existing case.

Three mob failures were incomplete synthetic heads: the resolver supplies Cheek0/Cheek1 textures but the
fixture omitted M_Cheek. It now provides that renderer with the existing native MultiplyCheek shader and
checks material/texture/morph bindings. The missing-head fixture destroyed leased renderers, correctly
tripping the earlier material-owner ArgumentException. It now clears only Container.Head and verifies
leases remain valid before demanding the unchanged required-head InvalidOperationException.

Five landscape failures were exact Vector2 comparisons: the independent anchor formula produced
Y597.76519775390625(0x441570F9), Unity SetSizeWithCurrentAnchors produced597.76513671875(0x441570F8),
exactly1ULP/2^-14UI units. All5profiles share it on pass0; X and pass1 are exact. Maximum measured
corner/projection distance7.32779445e-5/6.103604e-5 and top-Y delta2.3841858e-7 remain inside existing
geometry bounds. Only that landscape-pass0 Y comparison permits1ULP; X, other modes/passes and every
corner/TRS/projection/identity assertion remain. Production layout math is unchanged.

All111cases remain; no manga/helper/Animator acquisition/native-data/Config/meta changes. Frozen full
compiler `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-native-init-layout-repair-2026-11-15-01/result.json`
passes913sources/five assemblies(5/611/21/72/204),0errors/36warnings(29runtime/7tests), all5changed C#
files covered with in-run references and exact final input integrity. Main-owned111case rerun is pending.
Source snapshots/diffs:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-manga-20261115-s4ku0n9v/evidence/engine-failure-repair-01/`.
The diagnostic restored clean editor state and source/Config/native/settings fingerprints unchanged;
no actual installed model/live/export/gacha or post-load animation acceptance is inferred.

## 2026-11-15 — native manga optional invert and right-scale contract repaired (engine pending)

The next actual initialization failure (`Missing/invalid native AssetHolder value: invert`,
`LoadNativeLiveFaceMorph/CreateManga` -> `InitializeNativeLiveParts` -> `LiveNativeModelLoader`)
was an invalid requiredness assumption, not missing installed content. Four existing indexed records
38974..38977 were re-decoded and their current encrypted bundle SHA256/mtimes match prior evidence:
000 has no root AssetHolder; 001 has one numeric record, `render_offset=2`, intentionally no `invert`;
002/003 each author `invert=1`. The three complete raw holder payloads (64/56/56 bytes) independently
decode exactly to UnityPy1.25 typetrees, including local Gallop.AssetHolder MonoScript/owner PPtrs and EOF.

Matching October `ShowMangame0x50A4790` checks the prefab holder and `IsExistValue("invert")` before
`GetValue0x4921760`. The getter's `Dictionary.TryGetValue0x17B1E30` returns0 for a missing KEY, not for a
null table/list. `TableBase.Convert0x113EFC0` uses Dictionary.Add, rejecting null entries/keys/duplicates.
The caller then uses `Gallop.Math.Round0x1FFD0C0` = double Round(0,AwayFromZero), signed int>=1, not >0;
CVTTSD2SI makes NaN/overflow non-inverting. Right localScale is assigned `RIGHT_OBJ_SCALE=(-1,1,1)`
(cctor0x5784080; assignment0x50A4B49..4BA4), not the previous negation of prefab X. Left scale stays authored.

Only a manga-specific reader/use changed in `UmaContainerCharacter.cs`; required `NativeValue`, root
Animator Unity-null repair, loader/material/skeleton ownership, all quality/layout/roster/facial work and
metadata GUIDs are unchanged. Existing initialization fixtures now build four distinct manga roots from
seven embedded hash-checked installed root/holder payloads instead of an always-invert uniform fake.
All18prior cases remain;32new cases cover real loader->init, both outfits/borrowed material lifetime,
001effect selection, missing holder/key, empty table, positive/zero/negative/half-boundary/overflow values,
malformed table rollback and strict missing/duplicate/nonfinite required head-center rejection.

Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-manga-20261115-s4ku0n9v/`, especially
`evidence/installed-decoder-01/receipt.json` and `evidence/native-01/`, `native-02/`, `native-03/`.
No original Config contents, native writes, Unity/MCP/import/Play/tests or game controls were used by the
implementation agent; only permitted generated local-only ABKeyText was privately read. Bounded native
reads retain real memory observations under the user's continuation-only external waiver.
Continuation review recovered the already-completed frozen full compiler receipt:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-native-manga-init-2026-11-15-01/result.json`.
It passes913sources/five assemblies(5/611/21/72/204),0errors/36warnings(29runtime/7tests), both changed
C# files covered, with in-run references and exact input membership/bytes/mtime integrity.125real memory
observations retain minima2,070,552,576physical/9,301,344,256commit bytes under the continuation-only
external waiver; the compiler harness on disk is unchanged and no warning suppression was added.
The continuation rehashed all1,654current compiler inputs plus the four retained installed-object receipts:
`evidence/continuation-reconciliation-01/receipt.json` under the manga evidence root records no drift.
Production/tests still match `evidence/code-freeze-before-compile.json` exactly; review found no further
code correction necessary, so neither the completed patch nor its compiler run was repeated.
All50initialization fixture cases (16methods;18preserved+32new) remain engine-unrun by this implementation
agent; the freeze manifest contains exact method names/counts. Main owns the protected run of these50
plus2`LiveModelLoaderLifecycleTests`, pending presentation fixtures and actual installed model/live checks.
This repair does not certify manga animation/render-queue/mask scheduling, full live startup, playback or
native pixels. Other earlier compile/engine receipts remain historical and are not promoted to this change.

## 2026-11-15 — native merged-root Animator null semantics repaired; engine verification pending

User-provided startup evidence is a `MissingComponentException` on `NativeLive_1040_2_0`, at
`MergeNativeLiveModel`'s enabled assignment after `GetComponent<Animator>() ?? AddComponent<Animator>()`.
The loader creates a fresh container root and initially lends the BODY Animator; merge must acquire its
own root component. CLR `??` does not call UnityEngine.Object's native-liveness equality and can retain
Unity's missing-component handle. Only this acquisition site now uses explicit Unity `== null` before
adding an Animator. The disabled root, cleared controller, owned generic Avatar, single accepted clock,
retained Position/skeleton and renderer/AssetHolder remapping are unchanged; no character-ID branch.
Complete caller/lifecycle review found duplicate bones alone are retired before this site, not the root;
loader rollback and LiveNativeModelLifetime/character OnDestroy remain intact. No loader edit was needed.

Existing `LiveNativeCharacterInitTests` now contains18cases (9preserved +9new): real loader → initialization
→ native merge for absent/existing/destroyed-root Animators, ordinary head plus resolver-created separate
mob hair/tail, exact single valid disabled root/owned Avatar, retained bone/PPtr/material identity,
borrowed-asset survival, direct root destruction, post-initialization rollback and required-head rejection.
The destroyed-component fixture explicitly distinguishes Unity null from CLR ReferenceEquals/??; no fake
uninitialized production object, empty M_Body slots, skip or weakened assertion was introduced.

Full frozen offline compiler `compile-native-animator-startup-2026-11-15-01` passes913sources/five assemblies
(5/611/21/72/204),0errors/36retained warnings, both changed C# files covered, exact source/reference and
membership+mtime integrity.131real memory samples record minima1,100,013,568physical/1,933,533,184commit
bytes under the reviewed external continuation-only waiver; no persistent guard changed. Receipt:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-native-animator-startup-2026-11-15-01/result.json`.
Scoped freeze/delta receipts: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-animator-20261115-_59tom5g/evidence/`.

This is source/compiler verification, NOT a fresh runtime reproduction or test pass. Main's last successful
readback still had user-owned Play active and its later probe timed out; this agent made no Unity/MCP,
refresh/Play/test/scene operations. Main must run the18cases and existing loader lifecycle regressions only
after fresh safe ownership admission, then retry startup. Deferred-destruction/playback and native pixel
acceptance remain unmeasured. Previous quality106pass and presentation installed-reader/compiler evidence
are unchanged, not promoted to full startup acceptance. Existing metadata GUIDs/unrelated dirty work remain.

## 2026-11-15 — native presentation startup rejection repaired; engine handoff pending

The actual ordinary Play failure below is reproduced independently by the previous full compiled
`LiveNativeFrameBufferSettings.ReadInstalled`, using the unchanged installed assets (not a parser
simulation). Both native LiveView pause targets author scale(2,2,1); the old NativeRect constructor
rejected valid data before Builder could reach preload. Exact class224 release fields are owner@0,
rotation@12, localPosition@28, scale@40, children-count@52, father@56+12N, then ten rect floats;
length108+12N. All96retained selected-object records match current installed bytes. This is not an
inherited-field/PPtr misalignment: ViewBase serializes only animation-list/bottom-right, not its
protected contents fields. Native InitializeView0x37F30F1/3105/3111 maps LiveView._landscapePauseButton
+0x58 to controller display rect+0x98;0x37F3167/317E/318A maps fullPortraitPauseButton+0xB8 to+0xA8.
PortraitRoot+0x70 resolves PortraitUIBase._3DViewportRect+0x20 to+0xA0 at0x37F3221..32AD. Separate
RawImage fade fields are NOT the measured targets. SetOrientation0x37EAAA3/AB4C/B263 reads local
rect.size; LowResolutionCameraUtil0x4A1D462/4B5 projects ordered contents corner1, not a world AABB.
CopySurface0x5104606 uses full-target Blit (portrait8/9at0x51046DF/4724, then transfer0x5104759), so
scaled/mirrored controls must not scale/rotate/flip the framebuffer image.

Only the two existing settings/presentation production files and existing presentation test file
changed. NativeRect retains complete authored TRS, localZ and parent/child identity; typed ButtonCommon
and GameObject ownership plus reciprocal included hierarchy links are validated. The instantiated
LiveView is now distinct from the viewer-only logical coordinate root. Safe-rectangle layout retains
anchors/pivot/TRS, and explicit camera ViewportToWorldPoint transport cancels the lifetime-parent matrix
without lossy TRS decomposition. Actual top-left projection reaches the unchanged native fit; local
measurement size remains local. Ordinary portrait initialization retains the decoded size rule and
full portrait skips it. Cleanup tracks every allocation, handles partial construction/reparenting and
preserves borrowed camera/parent/foreign children. No renderer/shader/image-mapping, quality policy,
UI/Builder/Director, facial, DB/roster, effects, native assets or metadata GUID changes.

Frozen full compiler
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-presentation-startup-2026-11-15-01/result.json`
passes913sources/five assemblies(5/611/21/72/204),0errors/36retained warnings, all3changed C# files covered,
exact source/reference membership+bytes+mtime integrity. The existing external continuation-only waiver
keeps real memory readings and all diagnostic/integrity checks; persistent guards are unchanged.
Compiled installed read now returns all8rects/2equivalent UI cameras with both scale2controls intact;
24/24explicitly selected pure parser/graph/installed-identity fixture cases pass standalone. Both native
asset fingerprints and all runner input hashes+mtimes are unchanged. Before-failure and after-success
receipts are separately retained under
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-presentation-startup-20261115-iihfejb1/`:
`tests/installed-rejection-before-01/`, `tests/installed-and-pure-after-01/`, `evidence/native-read-before.json`,
`evidence/source-publication-01.json`. Prior transparent/shared-depth evidence remains separate.

The49new layout fixture cases (including one explicit installed read) and preserved presentation/safe-area
fixtures still need main-owned actual Unity execution: parsed synthetic corner/projection comparison,
unit/nonunit/nonuniform/mirrored/rotated ancestors, landscape/portrait/fullportrait, nonorigin viewports,
repeat/resize and rollback/foreign lifetime. Main must then retry real ordinary1004/18blank UI Play under
a fresh admission and report any next blocker. No engine/MCP/import/Play/GPU operation was run by this
implementation agent; compilation and installed-reader success are NOT full live startup/pixel acceptance.

## 2026-11-15 — actual SQLite5 owner found; ordinary quality admission separated from game save

Main reproduced ordinary1004/18untouched slots with the original game open. Fixed-member/model/roster
validation completed; the failure is `LiveNativeQualitySettingsReader.ValidateTable` at its
`PRAGMA table_info('AppSetting')`, reading `Persistent/d/SaveData.db`, through
ReadInstalled -> Builder.LoadLive -> StartNativeLive -> PlayLive. It is NOT this run's master.mdb query
failure, and the prior42passing regressions did not prove ordinary startup. Full stack:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/actual-ordinary-play-result-20261115-01.json`.
Guard01 restored clean Version2/Config/options and preserved4462source/settings/package fingerprints
plus meta/master/sidecars; SaveData was not in that earlier fingerprint set. Do not retrospectively
claim its byte/mtime preservation. Game-bridge availability is not proof of which process owns the lock.

Native provenance: October SaveDataManager.InitializeSaveLoader0x5207F80 ->
ApplicationSettingSaveLoader.ctor0x51B1450 -> SQLiteSaveLoadHelper.ctor0x10F2010/Initialize0x10F0550 ->
Connection.OpenWritable0x1BD60B0 (call0x10F06D7). Its declared defaults are MEMORY/1/EXCLUSIVE, and its
body applies journal/synchronous/locking PRAGMAs. A read-only connection or transactional backup cannot
read through a pre-existing exclusive lock. No copy, immutable/nolock, recovery, checkpoint or retry is
introduced. Local origin/master5dd1391and1074988 ordinary UI/Builder/Director do not adopt SaveData
preferences at all; they use the viewer's rendering setup.

`LiveNativeViewerQuality` now names that deliberate ordinary-viewer policy: the existing decoded native
constructor quality (Normal; 4K false/Graphics3DQuality.None), native default landscape and authored
full-portrait override, using the actual viewer output/window policy. Both ordinary full and reduced
UI Play pass BOTH nativeQuality and nativeDisplayMode before Builder admission, including when the
user explicitly chose a recommended cast. This is not the game's saved personal quality and not a
fallback after a failed read. Immutable contexts own no database/global state. Programmatic
PlayLiveReference, direct Builder callers and strict installed/captured-context APIs retain their
existing explicit values or fail-closed saved-preference behavior. Only the redundant empty-slot help
paragraph was removed; song/member information, recommendation button and genuine errors remain.
Builder/master/Director/facial/effect/resource/audio/preload implementations are unchanged.

Full frozen offline compiler
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-quality-lock-2026-11-15-01/result.json`
passes913sources/five assemblies,0errors/36retained warnings, all5changed C# files covered and exact
source/reference membership+bytes+mtime integrity. The recorded continuation-only headroom waiver uses
real readings and all other checks; no guard/config change. Main's protected actual Unity run passed
**106/106,0failed/0skipped,rootPassed** (5.2244093s):62quality,26roster,18unchanged database cases,
including9new policy/lock/refresh/immutability cases and2compiled-routing/help checks. The installed
Mono.Data.Sqlite/native SQLite fixture preserves the original SQLite5 at ValidateTable under an
exclusive save lock; ordinary policy never accesses that file. The sole warning is the expected
stale-reference negative test. Source/Config/settings/package bytes+mtimes and clean Version2 restore
pass. Receipt: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/quality-policy-engine-20261115-01/`.
The prepared external standalone runner was deliberately NOT run after this actual engine pass.

Main then repeated real ordinary1004/18blank Play with the original game open, no data-only startup
and Load Stage on. It passes the old SQLite5 boundary; panel text is exactly
`Never Looking Back\nMembers Count: 18`. However, **overall live startup still fails** before the loader
at the distinct error `Rotated/scaled live presentation layout requires its explicit instantiated UI transform.`
Loader remains false, Director null and Version2 loaded. No presentation guard/default was altered;
that is the next sequential integration task. Receipts: main evidence
`quality-fixed-ordinary-play-20261115-01.json`, `quality-fixed-ordinary-result-20261115-01.json` and
`quality-fixed-preservation-20261115-01.json`. Guard02 confirms meta/master/SaveData.db+all sidecars equal,
4462source/Config/settings/package fingerprints+mtimes unchanged, clean Version2 and original Config
path/options restored, no guard left. No full playback or pixel pass is claimed. Implementation receipts
remain in new quality-lock subpaths under
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-random-db-repair-nov14-glaivprh/`; prior histories stay intact.

## 2026-11-14 — roster/database repair passes42 actual Unity cases

After a fresh MCP read confirmed user Play had ended and Version2 was clean, main ran protected job
`52d3e4205013449688a4a97a5bc847c0`: **42/42passed,0failed/0skipped,rootPassed**. This executes the18database
cases and24ordinary/reference roster cases, including the exact18blank-prefab example and native
startup IL-routing check. Receipt:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/random-db-engine-01/`.
Source/Config/settings/package bytes+mtimes and source membership are unchanged; clean Version2 restored
without saving. Original Config stayed OS read-locked/unparsed. The sole console warning is intentionally
asserted by `StaleExplicitUiReferenceDoesNotLoadOrRandomizeAndKeepsStageChoice`; it proves invalid explicit
casts are not silently replaced, not a warning from successful blank-slot handling. No log was cleared.

The actual PlayLive empty/partial-cast bridge and installed SQLite read/disposal fixes now have engine
regression coverage. The11compiled route assertions and bounded installed master read remain separate
from an actual live loading/rendering test: **natural preload→LiveScene→Play is not yet measured**.
Complete offline compiler still has0errors/**36warnings**. Effects/transparent camera/remaining runtime
bridges and broader native catalog/GPU verification remain queued sequentially.

## 2026-11-14 — ordinary random cast restored; SQLite read-lock mechanisms repaired

The reported1004/18blank-slot screenshot is a pre-loader UI rejection, not evidence of a hung
LiveScene transition. Full ordinary Play now recognizes CharaSelect.prefab's non-null blank CharaEntry
(Id0/empty strings), validates the authored selector count, explicit/immutable actors and fixed append
before RNG, stages only truly empty slots, then enters the existing strict native roster/resource/audio
preflight and unchanged preload→LiveScene→Play path. Explicit selected identities, two outfits/heads/
colors/voices and recommended/custom/story sources stay strict; stale/malformed explicit choices never
silently randomize. Visible drafts are not partially mutated on failure. UI wording describes empty-slot
random fill; drafts preserve the actual blank sentinel. Load Stage and NativeRenderingRequested=true
are retained. One shared Builder helper keeps origin/master5dd1391c451593c4f32987bc495366bb5f806f62's
ordinary policy: replacement draws from the first half of the loaded character list, school-uniform
costume0002_00_00. This is an upstream viewer default, not an authored/reference-cast claim; no new
song/character whitelist, different outfit, broader candidate pool or reduced renderer was introduced.

Installed-provider evidence: Assets/Plugins/Sqlite/Mono.Data.Sqlite.dll is assembly2.0.0.0/file1.0.61.0,
MVID9f5448ea-dfd4-4f20-9b61-14fac38399a7; native sqlite3.dll reports3.20.1. Its Open IL_046b..04b8 emits
PRAGMA journal_mode=Delete even for ReadOnly=true. The supported string `Journal Mode=Default` skips
that mutation attempt (the older typed enum lacks Default). CreateReadConnection now preserves that
mode, skips the unnecessary synchronous setter with Synchronous=Full, and uses Enlist=false so an ambient
TransactionScope cannot introduce BEGIN IMMEDIATE. ReadOnly/FailIfMissing/no pooling remain; no timeout
extension/retry/dirty-read/immutable/copy/checkpoint workaround. ReadAllCharaDressColor/ReadMeta schema
readers and ReadFaceTypeData rows dispose deterministically, including exceptions. The unrelated5s
Sqlite3MC encrypted-meta delay/import was removed. Live UI failures retain original SQLite type/result/
message/stack once, without dumping exception Data or connection/key material.

Synthetic actual-provider reproduction verifies17managed probes: current WAL Open attempts DELETE and
fails with IOERR10 on this native build; preserving journal reads committed data alongside a writer.
Undisposed HasRows schema reader pins a SHARED lock, blocks writer COMMIT and fresh readers; disposal
removes that mechanism. Genuine external rollback EXCLUSIVE still gives the original BUSY5. These are
proven viewer-side mechanisms, NOT identification of which process caused the historical user lock.
Final18/18compiled database fixtures pass standalone against full production/actual NUnit/provider/DLL,
including no-write/missing-file, ambient scope, actual master query, journal/sidecars and exceptional
reader release. PERSIST is connection-local (owner remains PERSIST, new reader DELETE). Full SHM bytes
are compared in controlled quiescent read-open/close; the Windows-locked SHM interval during an active
WAL writer is explicitly unobservable by filesystem reads, not bypassed or claimed unchanged.

Final full offline compiler
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-random-db-2026-11-14-03/result.json`
passes913sources/five assemblies(5/611/21/72/204),0errors/36warnings(29runtime/7test), all8declared changed
C# files covered, exact before/after source/reference integrity. Runs01/02and all failed fixture/runner
receipts are retained. User's continuation-only memory waiver keeps real samples and all integrity/
diagnostic gates, no persistent edits. Compiled metadata separately passes11native-startup routing
assertions; it is not execution of the Unity/scene test. External .NET4 IL-fixture execution is limited by
modern runtime signatures; installed mono.exe is x86, not usable with the x64 native DLL. The fixture
remains in the actual Unity suite.

One bounded compiled-provider installed-master read (no Config parsing) passes with exact DB/sidecar
fingerprints+mtimes preserved: uniform raw dress2 is uniquely live-enabled for body2/sub0/shape0;
alternate13is use_live0/shape1. Browser table yields174characters (upstream bound87),52official lives,
authored member range1..20and1004count18. Counts/IDs are evidence only, not new source literals. No native
bundle/model/preload playback certificate follows from this query. Evidence root:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-random-db-repair-nov14-glaivprh/` — tests/compiled-standalone-db-only-05,
tests/compiled-route-metadata-03, tests/installed-master-read-01, tests/sqlite-reproduction-04, evidence/provider-il.txt.

Main alone owns safe engine verification of NativeDatabaseReadOnlyTests and LiveNativeRosterUiTests
(including18/3blank, partial, missing slots, malformed/stale/fixed/reference and native routing cases).
No Unity/MCP/refresh/Play/scene operations were performed by the implementation agent. User's Version2
preview remains active; automatic editor reload during sequential saves exposed a transient undeclared
reader and unrelated preview NREs, retained by main rather than swallowed/patched. Current full compiler
is coherent. No live transition/playback/pixel pass or broader warning cleanup is claimed. Existing GUIDs,
original Config/native inputs, facial/effects/unrelated dirty work and Git staging/commit/push stay untouched.

## 2026-11-14 — facial repair verified in the focused Unity suite

Protected EditMode rerun `707cd5437f71408b81cb033ef510145d` passed **28/28 tests, zero failures/skips,
root Passed**, after repairing the two genuine material-fixture initialization defects. Retain the
previous26/28Failed(Child) result separately. Receipt root:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/facial-engine-02/`.
`acceptance.json`, `test-result.json`, `preservation.json`, `restored.json`, and `console-after.json`
record the result, unchanged source/Config/settings/package fingerprints+mtimes, exact clean Version2
scene restoration without saving, and zero console error/warning entries. No native assets were needed
by these synthetic fixtures. Original Config was OS read-locked and never parsed by the external runner;
its seven local protection/acceptance tests also passed. No Play/domain reload was requested.

The original four Director/Control compiler errors are cleared in the current editor. Complete offline
compilation remains **913 sources,0errors,36warnings**, not zero-diagnostic acceptance; the retained
compiler strips inherited warning suppressions. The source repair and28tests do not establish natural
live playback or native pixel parity. Full eye projection, additive body system-text, voice/lip packs,
ordinary random-tail playback, the other sequential owners and broader catalog/GPU verification remain
open. The earlier encrypted-meta busy-timeout and recommended-cast edits were not validated fixes for
the reported master DB lock or the requested upstream random-default cast; that actual-path review is
next. No staging, commit or push.

## 2026-11-14 — focused engine fixture material correction

Main's protected EditMode job `a5c72db316c3472ab4a7ca46ab6d01eb` ran all28system-text tests:
26passed/2failed/0skipped, rootFailed(Child). Both failures were fixture construction, not weakened
production checks: the normal `LiveNativeMaterialBinding` renderer constructor correctly rejects an
empty renderer array (`LiveNativeMaterialSlots.ResolveBody`: no native `M_Body`). Original failed receipt
is retained at `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-sequential-repair-20261114-ppa317ed/evidence/facial-engine-01/test-result.json`.

Only `LiveNativeSystemTextTests.cs` now builds a real synthetic body/`M_Body` slot using the plan's material
name and exact texture keys, the existing `LiveModelMaterialBindingTests.ReferenceShaders` fixture
library, and actual `RendererMaterialLease` acquisition. Both affected tests use this helper; no fake
IsAlive or uninitialized material binding is installed. Fixture owners release before borrowed Unity
objects on startup/assertion failure, with explicit source-slot restoration/clone-destruction assertions.
All28methods and previous assertions remain. Runtime source/metas are unchanged. The full offline
compiler receipt `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-facial-fixtures-2026-11-14-01/result.json`
passes all913sources/five assemblies with0errors/36retained warnings and unchanged source/reference
integrity. Main's corrected-fixture engine rerun remains pending; the earlier26/28run is not retroactively
a pass. No Unity operations were run by the implementation agent.

## 2026-11-14 — sequential system-text facial initialization repair

Repaired the four invalid central call sites without compatibility stubs: Control forwards the original
actor-slot closure and complete producer frame; Director shares the existing live-owned read-only motion
master with `FromInstalled(index, connection, admittedBindings)` and loads DOTween settings once, lazily,
from the configured persistent path (`Config.Instance.MainPath`, as used by Builder's installed readers).
Every ordered reserved outfit is validated before target creation; damaged slots are not skipped.
Actor creation/rollback, reverse teardown, conditional provider/rest-state restoration and typed/reset
subscription detachment continue cleanup after individual failures.

Body sampling is in `LiveTimelineControl.AlterUpdate`, not LateUpdate. The typed event now accepts the
frame, then the all-actor body boundary samples system-text before ordinary facial/lip delivery and before
IK/spring publication. Separate per-family masks retain ordinary lips, manga eye hiding, effects, static
tears and shade; independent eye-range inputs survive ordinary eye sampling. No authored keys are edited.
No-key, ordinary-motion, worksheet-disable/change and disposal paths reset existing owners. Normal/Late/
Fixed/Manual tween admission uses actual Unity delta/smooth/realtime/fixed-step inputs through
`settings.AdvanceClock`, never song/motion seconds. Paused/scrubbed/backward/repeated ticks spend no tween
time; Late publishes only the accepted tail tween, not face/lip/body a second time.

Provenance: retained facial handoff `native-system-facial-49zr3xcs/handoff.json`; common override/order
`0x57721D0`, facial stop `0x4D8E260`, DOTween phases `0x8D6830/0x8D6020/0x8D5E90`, exact resource formats
and `face_type_data` already cited in the owners. Existing 17 system-text test methods remain; focused
central/lifecycle/clock/family regressions were added (28 methods total). Final offline compilation at
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/compile-facial-2026-11-14-03/result.json`
passes all five assemblies (5/611/21/72/204 sources), 0 errors and 36 retained warnings (29 runtime/7 test),
with unchanged source/reference hashes and all 13 changed C# files covered. Run01 stopped before csc at
memory admission; run02 passed before the final fixture/cleanup correction. The same-continuation user
waiver was applied only in an external one-shot wrapper, retaining real memory readings and all compiler/
integrity checks; no persistent guard changed. This is not test execution or playback/pixel acceptance.
Main owns the protected engine run. Original Config/native/scenes/metas and unrelated dirty work were not
edited. Full world-target
eye projection/highlights, body playType3 additive idle layering, system-text voice/lip-pack loading, and
the pre-existing ordinary random-tail model consumer remain separate gaps.

## 2026-11-13 — owned test NUnit compatibility correction

Removed only the unavailable `[NonParallelizable]` fixture markers from `LiveNativeStagePauseTests`,
`LiveShaderGlobalScopeTests` and `ShaderParamNativeTests`, replacing them with the established
`LiveMultiCameraBloomTests` sequential-runner convention and provenance comments. All49test methods,
assertions, setup/teardown, `finally` restoration and per-test stores/scopes remain unchanged.

Actual references, not a package assumption: `UmaViewer.Fidelity.Editor.Tests.asmdef` names
`nunit.framework.dll`; the retained Bee test response file resolves it to
`com.unity.ext.nunit@1.0.6/net35/unity-custom/nunit.framework.dll` (assembly3.5.0.0). Reflection-only
inspection confirms Test/SetUp/TearDown exist and NonParallelizableAttribute does not. Installed Test
Framework1.1.33 `EditModeRunner.InitRunner` selects `UnityTestAssemblyRunner`; its
`CompositeWorkItem.RunChildren` (lines175–207) exhausts each child's Execute enumerator before starting
the next. Void tests use `DefaultTestWorkItem` and `TestCommandBuilder`'s setup/teardown wrappers. Thus
removing the unsupported marker does not opt these fixtures into parallel execution or weaken cleanup.

A bounded offline check used Unity2022.3.62f3Roslyn and the actual Bee references, compiling only these
three sources plus the verbatim existing `LiveNativeFrameBufferTestData` helper into an external temp
directory. Before: the six reported CS0246 diagnostics reproduced. After: exit0, no diagnostics. No
suppression, package/reference changes, production rebuild, Unity operations or test execution occurred;
all checked input/reference hashes stayed identical. This is a targeted compatibility compile, **not**
a full-project/Unity test pass. Evidence: external `native-post-extension-c251/nunit-compatibility-fix-01/`.
The production PauseNativeLive implementation is unchanged.

## 2026-11-13 — native stage-pause central binding (source only)

The reported `Director.cs` CS1061 call now has a real `StageController.PauseNativeLive(bool)`
consumer. Native stage startup retains the original `SelectStageObjects` instance array, including
null ordinals, separately from the expanded list that also contains nested mirror-scan instances.
After mirror construction and before laser/spotlight/props/EFFECT startup, it captures the existing
`LiveNativeStagePause` collections and initializes/setup the exact stage-root `ParticleController`s.
A nested mirror animation therefore enters each native collection once, not once as a descendant
and again as an appended root. No scene-wide particle discovery or inferred particle status is used.

Pause executes the matching October `StageController.Pause` order (`0x4DADD50`): stage animation/
particle `BeforeEffects` → nullable, live-owned Director `_nativeEffects.Pause` → the same live
`LiveShaderGlobalScope.SetEffectTimeScale` → background animation `AfterEffects`. The narrow Director
bridge validates exact stage/global ownership and rejects released/foreign EFFECT sessions; an
EFFECT-free stage remains valid. Source capture provenance is `StartStageObject` calls
`0x4DB2174/0x4DB261A/0x4DB2830`, particle initialization/setup `0x4DB28EA/0x4DB295F`.

Stage teardown retires the pause entrypoint, deactivates/disposes captured particle groups before
material/source providers, and never resumes dying particles. Initialization failure unwinds its
partial owner and preserves the original exception. Six focused integration regressions were added
for the public Stage call/Director setter, actual EFFECT ordering, null-EFFECT admission, root/null-slot
capture, ownership rejection, rollback and teardown. Only source/diff/hash checks ran: this correction
was **not compiled or executed in Unity**, and does not certify the unrelated particle timeline/tick,
full live playback or reference-pixel paths. Existing dirty work, native/Config inputs and scenes remain
preserved; no compiler/import/scene operations or persistent guard changes were made.

## 2026-11-13 — resumed source integrations and scoped memory waiver

The user explicitly waived local physical/commit admission for this continuation; no permanent guard,
configuration or instruction files were changed. Original Config/native inputs, dirty Version2 and the
no-Git-writes boundary remain protected. Completed/superseded agents were reconciled; unfinished owners
were resumed with their existing contexts rather than duplicate implementations.

Current source work adds ordinary reflection-camera registration and shared framebuffer transactions,
per-camera pipeline/post unbinding, exact timeline mirror flags (TDI28668+0xC4/C5), actor ankle providers,
conditional model mirror-policy restoration, and native EFFECT Begin/Drive/Scale/End ownership. Character
shadow color now reaches the actual actor R/L arrays. Commentary uses actual VoiceKeys(+0x3A8), resolved
variation overrides and two-stage preload→schedule admission; its callback remains before transparent
camera/screen-capture work (0x4DE6067). Crowd startup now receives an explicit native profile or lazy
installed reader and excludes its owned subtree from generic stage-material binding. These are source
integrations, not an engine/playback/parity result.

Native shader globals are authored-name publishers: scalar/vector/indexed-array Start/changed-only Update,
not unconditional per-frame writes or GPU arrays. Stage timer/ambient callbacks update Param only
(0x4DA7BBC..BF8/0x4DB4261); LocalTimer starts before append(0x4DB0F2A). The live scope captures values
before producer Start and restores only owned publications. No fixed _EnableScrollAppTime value is forced.

The warning owner froze18files after52default initializers,14proven dead nonserialized removals and the
native MultiCamera.compositeMaterial getter;66assigned baseline warnings are addressed in source only.
ImageCommon parent-color semantics, remaining shared/physics warnings and incomplete consumers stay open.
The latest completed full compiler still describes the prior Nov12 wave(0errors/129warnings); no current
compiler, Unity/GPU, full worksheet import or catalog parity success is claimed. See verification report.

## 2026-11-12 — owner reconciliation and widened compiler gate (in progress)

All117prior agent metadata records were reconciled against bounded handoffs; completed/stopped labels
are not fidelity acceptance. Existing post/EFFECT/facial/actor/props/stage/framebuffer checkpoints remain
separate from their unfinished domains. Native character fake-shadow arrays, crowd mesh/palette paths,
reflection runtime, formation IK and system-text facial/ear/tail consumers have explicit exclusive owners.
Older monitor/physics handles cannot be resumed through the agent tool; their current source is preserved,
not declared finished. All source owners explicitly paused for the following compiler interval.

Central source corrections: create post mask/exclusion features only after the pipeline lease; install
exclusion before ordinary250 and mask before post550;549 rebinds both mask and post depth/color. Native
post extension dispatch is LightShafts before CC, Hatching/Edge/Chromatic after main Tilt but before inset
CC/Tilt, and late extensions after inset radial. Camera-post adapter owns extension-only admission,
exact registry binding and event ties (Exposure < CC < RainSplash), retaining main602/603 versus CC604.
Shadow maps have single RTHandle ownership and directional Orthographic culling, plus explicit feature
unbinding before shadow-session/Soft texture teardown. Engine Dispose/Create preserves session bindings.

Native clocks: Timescale resets1/key-frame0 before each eligible sheet then directly samples the current
key (GetCurrentTimescale0x4DEBA90/BC38), with native key default1 (0x3B5F710); no interpolation, clamp or
Unity Time.timeScale substitution. Fluctuation reads a separate IsCalcElapsedTime flag: constructorfalse,
Starttrue, Pausefalse, Resumetrue (0x4D91B00/918E0/919F0); seek/Finish/timeScale do not infer that flag.
New clock regression sources do not invoke capture-arm/scene-changing Play. The mirror DTO/schema and
native rate evaluator are written; Environment/Mirror dispatch and reflection runtime remain pending.

Ordinary Builder startup now preflights the exact song-part TextAsset and immutable native ACB/selector/
shuffle plan before scene transition, retains it through async loading, and never selects a random local
voice on resolution failure. Director consumes that plan and explicitly releases acquired native audio on
failed creation/teardown. Additional commentary is deliberately nonready until its cue schedule exists,
not auto-played as a guessed CueId0. This central integration has not had engine playback verification.

The previous567runtime/185test zero-diagnostic receipt is historical. The new external
`compile_complete_offline.py` validates asmdef/asmref identity, rebuilds Plugins→umamusume→RuntimeGizmo→
Editor plus Tests with in-run references, removes retained compiler warning suppression, and checks
source membership/bytes and metadata before/after. First run `compile-complete-2026-11-12-01` preserved
all inputs and found2errors/120warnings in572runtime sources (Plugins5clean); errors were corrected,
repeat is pending. Warnings are83CS0649/37CS0169, mostly existing serialized/unconsumed fields—not a
zero-warning result. No warnings were filtered or hidden to obtain acceptance. Unity remains idle with
Version2 dirty; no tests, play, scene save/discard/recovery, staging, commit or push were requested.

## 2026-11-12 — atomic resize and native provider integration (source only)

`LiveRenderResizeTransaction` now prepares monitor/compositor/framebuffer images before publication,
commits in producer order, and rolls back in reverse on failure. Old targets retire only after every
participant commits. New compositor/monitor transactions preserve borrowed RTs, capture stamps and
conditional camera ownership; pending transactions reject reentrant resize/render/teardown. Central
`LiveRenderSession.Resize` stages exact old/new source bindings, rather than destroying monitor/inset
images before framebuffer allocation can fail. Nine new coordinator/ownership test cases are written,
including a late framebuffer callback failure and foreign camera replacement; they are **not run**.

Director now binds/restores per-outfit native tear alpha from retained controller color (getter0x1F86A80,
field0x404) and engine scale from `Time.timeScale`; no morph-derived blink predicate. Native blink settings
`3d/Animator/ast_eyeblink_set` enter exact indexed model preflight (OnInitialize0x508A745). Sun shafts
`resolution`/`screenBlendMode` serialized fields0x10/0x14 are restored. Stage-less native prop creation
validates actual Blink/Flare/StageTransform work rather than silently dropping it.

These changes postdate the clean497/155-source checkpoint below. No current compiler/Unity/GPU pass
is claimed. Dirty Version2 remains protected; repeated physical-memory floor pauses are respected.
Remaining domain work includes real native blink/eye dispatch, effect clocks/shaders, shadow policy,
post/exclusion, reflection/crowd, motion/IK and cue/selector/AISAC playback. No song whitelist or warning
filter closes these gaps. Existing metadata GUIDs are preserved, and no staging/commit/push occurred.

## 2026-11-12 — current C# checkpoint clean, engine blocked by unsaved scene

Current497runtime+155test sources compile with0warnings/0errors; both logs empty, source hashes+mtimes
unchanged. Receipt `.../umaviewer-general-live-nov11-jfdx8g03/evidence/current-native-compile-03/`.
Earlier compiler failures retained and corrected (unsupported NUnit parallel attribute; renderer collection
assertion overload), no tests deleted. ShaderLab130file numeric-only repair preserves float32 native values.
Python190tests ran with1skip/0fail; not full pass. Fresh Unity scene query reports Version2 **dirty**.
No current Unity/GPU job admitted and no automatic save/discard/close/recovery performed. Continue source
work without treating clean compilation as engine parity; see current verification document.

## 2026-11-12 — current checkpoint and preservation boundary

Source handoffs now cover native all-model motion/constraints, role-based face/hair/eye uniforms and
decoded mob cutoff, all64shared Stage/Prop shader families, and explicit main/UI framebuffer resolve/
presentation. Source counts are not shader import/GPU acceptance. Current shader auto-import diagnosed
scientific notation in ShaderLab Range properties; decimal syntax repair preserves float32 bits.
Protected-file comparison still matches baseline Config/scenes/settings/manifest bytes+mtimes, but
`Packages/packages-lock.json` now references a different MCP git revision. Origin unproven; preserved
without reset. See `docs/LIVE_INTEGRATION_VERIFICATION.md`. No current full Unity/GPU/catalog pass.

## 2026-11-12 — ordinary native integration checkpoint (not engine-verified)

`LiveRenderSession` now installs isolated native post/draw/monitor/flare/composite owners. Native
DrawObjects submits two first-supported-pass groups at250/450, not an extra unconditional Outline;
CameraData ctor0x50C68C1 supplies rendering-layer mask1. Source/final/saved composition callbacks are
1000 (AfterRenderingFeature0x50C4350), while still/normal flare remain600 and mainCC604. Runtime
renderer clones disable only their own built-in opaque/transparent submissions; saved assets unchanged.
Director publishes one accepted animation/physics tick for both playback and VMD, including all-model
face/effect/tear clocks. Idle LateUpdate/camera callbacks no longer advance the shared publication.
GlobalLight/BgColor1/FacialToon/FootLight fan out reserved outfits, with each outfit's own immutable
dress filter and controller color/light state. Existing per-slot property blocks retain other channels.
Native body-light roles come from UpdateBodyLightDir0x51A9460, not a non-face shader-name guess;
props read the active controller state, including untouched quaternion values. Constructor provenance:
ModelController0x51AE200, GameDefine0x5395A47, toon bright/dark(1,1,1,0)0x57856AB/6BD.
Formation scale and stage-only collision membership forward to every reserved native spring. Explicit
warm-up reservations are serviced before the next prepare; a scrub only samples retained tear/effect
clocks and is NOT historical seek reconstruction. Output resize now retains explicit logical-screen
provenance and recomputes only the native window policy, without rereading or guessing quality.
Native549 resolve now has a queued post-target rebind hook; normal flares reacquire the current target.
Teardown disposes props/stage consumers before flare/movie providers, continues cleanup after individual
failures, and does not restore unacquired legacy ambient/global effects on the native route.

Shared stage/prop bindings, full model-motion/material fanout, native main framebuffer/CopySurface,
remaining channels and source shader admission are still being integrated. Missing shared Stage shader
families are explicit failures pending native-source ports, never the old nonnative double-sided shader.
These edits and their written tests have **not** been compiled or executed in Unity/GPU;1864/1867below
is the pre-wave baseline, not acceptance. Resource dips below2GiBphysical pause native/engine work; no
process killing, guard reduction, original Config/native edits, scene recovery or Git writes.

## 2026-11-11 — general-scene implementation resumed with fresh engine baseline

Unity MCP is responsive again and identifies the original UmaViewer2022.3.62f3project, clean Version2,
idle/unpaused/no prior live/test/guard. Fresh protected job1723897a6dfe489fa8c183e4ae09259b executes1867
cases:1864pass/3fail/0skip, rootFailed(Child), NOT accepted. Failures: wind worksheet JSON retention
(expected1/got0) and two exact BaseColor renderer tests exposing implicit renderer.material EditMode
leak diagnostics. Original scenes/process inputs restore;921Config/native/source/settings fingerprints
including mtimes unchanged under OS Config read-lock. Earlier1723pass is not substituted for this run.

Five implementation subagents now own monitor/movie/composite shaders, camera post/shaders, flare/
projectors, roster/model adapters, and native physics. Shared files/MCP remain centrally integrated.
Scope is native shared behavior across EVERY installed live/variant, not per-song exceptions or inert
carriers. New shared RendererMaterialLease uses explicit refcounted source-preserving slot clones;
ApplyBodyTextureBindings now owns/reuses/releases these instead of implicit renderer.material, with
transactional acquisition and foreign-slot preservation. Stable ISpringRestPoseNode/TrsArray facial
bridge preserves legacy particles while allowing native rest-pose updates; complete native loader/
solver integration remains in progress. Added ownership/node tests have NOT yet run. No warning
suppression, test deletion, original Config/native edits or Git writes. Evidence:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-general-live-nov11-jfdx8g03/evidence/baseline-current/`.

## 2026-11-11 — preservation interval exception recorded, not rewritten

Final35scene/package/settings/Config comparison finds identical content hashes for all35files, but
EditorSettings/GraphicsSettings/QualitySettings/TimeManager have later mtimes than the1723test receipt.
Drift already exists in foot-bloom-focused-after's pre-dispatch snapshot (Unity absent); writer unproven.
No timestamp restoration or overwrite attempted. Saved scene/package/Config and native fingerprints
remain exact. Thus individual protected job receipts pass, but no whole-interval no-write claim for
those4settings files. Current403+104source compile0errors/0warnings,Python176/176,capture73/73pass.
See docs/LIVE_INTEGRATION_VERIFICATION.md for exact verification levels, remaining blockers and receipts.

## 2026-11-11 — complete current C# build clean; engine acceptance remains open

Standalone current-source compilation using Unity2022.3.62f3's retained compiler/references/generators
succeeds for403runtime and104test source files with0errors/0warnings (both compiler logs empty).
This includes foot-light, camera-owned bloom, expressions, BaseColor follow-up, monitor explicit support,
lens consumer and lazy wind routing. It does not execute NUnit/player/GPU behavior. Source hashes+mtimes
unchanged during compilation.26missing new-script/shader metadata files added with unique GUIDs; no
existing metadata overwritten. Current capture-verifier73/73andcomplete Python176/176pass,0skips.
Exact master/meta/sidecars/original Config/dump/strings/native binary fingerprints still match
the prework catalog;197/197encoded timeline bundles rehashed unchanged. No staging/commit/push.

Unity bridge still unavailable onNov11 (connection refused); no editor launch/scene recovery attempted.
Latest full engine1723/1723pass predates newer integrations; latest song-part91/91plus actual native
payload import passes. Full current engine/GPU suite, native reimport after new fields, full-duration
all74cases and matched reference pixels remain required. See docs/ALL_LIVE_NATIVE_AUDIT.md and
`.../umaviewer-live-completion-hk7gemas/evidence/offline-final-native-integration-01/`,
`final-original-preservation-nov11.json`, `new-metadata-receipt.json`.

## 2026-11-11 — native wind input binding integrated with lazy ownership

charaWind native20slot composite now reaches per-actor event→Director→CharacterSpringOwner before
physics integration. Current key payload (not temporary interpolated workspace) selects native part
masks/axis/cycle/root-phase and pre-kernel vector math0x496A910. LoadPhysics records actual source-index
identity; no bundle-name scan. Binding is lazy on first authored Apply command, absent/end-only tracks
remain inert, captured forces restore only if still owned.5new regressions cover no-command/source
absence, first-write baseline, external force replacement, masked parts and recorded-source lazy use.
This adapts native inputs into existing DynamicBone.m_Force; per-node rates, native solver, movement
baseline/add-data and warmup/seek parity remain incomplete. Final current offline build pending;
Unity bridge still unavailable, no engine rerun or native reimport of new647wind lists yet.

## 2026-11-09 — explicit monitor support and native lens state consumer integrated

Monitor support now retains native control/camera/layer schema, integer/fractional sampling, by-ref
used-source feedback, material/UV routing, native-resource camera settings and separate pre-bloom/
saved-main/final-composite capture APIs. Explicit setup requires real quality/resolution/movie/render
providers; ordinary Director does NOT autoactivate it. Stage retains authored MovieMaterialInfo but
full material registration/provider/render-clone bootstrap remains pending. This is usable explicit
support with tests, NOT completed monitor playback. Existing camera-base serialization is untouched;
monitor position fields flatten native layout to avoid duplicate cullingMask. Native import must verify.

UnityLensFlareController now consumes native color/brightness/enabled state, parameter holds, range/
angle gates and screen-fit (0x4E0DAD0/0x4E0E7A0), removes invented rotation, borrows BlinkLight-owned
materials.17regression cases supplied; external controller/tests compile0diagnostics. Full project
compile after these changes pending. Actual SRP flare rendering and timeline/stage routing stay missing.
No warnings muted, native files untouched, original scenes not reopened. Evidence:monitor-support-
application.json andlens-application.json in current completion evidence root.

## 2026-11-09 — primary BaseColor roster/material binding integrated offline

Native body_setting2 texture index now survives strict roster→selector→immutable load snapshot→
CharacterExpansion→actual material binding. Exact diff/shad_c use selected skin/bust/color; base/ctrl
use skin0/color00 (0x32B76A0,literal3182). Native body parts still use use_gender/body_shape. Requested
color range comes from dress_data.color_num; missing/ambiguous roles fail before binding, no color00
substitution. Actual alpha/prop/billboard material roles get same selected textures, unrelated roles/
global UI palette remain untouched, wet toggling retains chosen base. Existing expression and catch
edits preserved. New renderer tests and affected fixture schemas added; engine is closed, so compile/
runtime verification pending. Planner gates intentionally unchanged until engine acceptance. Positive
secondary models, mob/area/personal/special-tail adapters and unproven variants remain open.

Engine-closed offline compilation now covers390runtime+98test source files with0errors; only genuine
lensbrightness unused-state warning remains. This is C# checking, NOT engine/GPU execution. The first
compile attempt lacked an absolute source-generator additionalfile path; the second was cancelled at
memory floor; third passed with unchanged source fingerprints. Follow-up review retained BaseColor
shader/alpha setup, guards only legacy texture/palette selection, and prevalidates shared materials
before creating clones. Multiple material slots now fail explicitly until native ordering is ported;
new regression asserts no material instances are created on rejection. Follow-up rerun pending.

## 2026-11-09 — authored transform expressions integrated offline

Added native Gallop.CharaTransformProcessData ScriptableObject and both exact transform processors:
inverse ancestor yaw and signed-angle-driven position/rotation/scale (0x55245B0,0x50D9D40,0x50C1700).
Body/head chara_expression_asset references now bind per character; existing Live/Gacha clock owners
gather/integrate springs, run AfterLateUpdate expressions, then publish spring/skirt poses. Native
ModelController0x5194EA0/0x5194E00ordering preserved; no-expression path unchanged. Deferred writeback
adapts current DynamicBone backend, not native per-node solver parity. Tests cover real TRS, shared
assets, signed rate/repeated targets, holder-to-owner binding, linked-skirt order and failure cleanup.
Engine closed, so new integration currently uncompiled/unrun. Removed only4unused private nonserialized
legacy DereScript fields (no current consumers/native counterparts); this is not spring implementation.
External authored census found107/107expression assets,255records; not runtime coverage. Native collision
component/environment per-node admission remains separately unfinished. Exact patch receipt:
`.../umaviewer-live-completion-hk7gemas/evidence/expression-application.json`.

## 2026-11-09 — foot/bloom compilation complete; editor unavailable before tests

Native foot-light and camera-owned bloom batch compiles with0errors after fixture Easing name collision
was resolved using FootEasing. Actual remaining compiler warnings: lensbrightness plus4legacy spring
fields (5total). Focused test attempt never reached editor isolation/dispatch: localhost8080refused
connection, and desktop process observation shows Unity Editor absent (Hub remains), screen locked.
No auto-reopen/scene recovery attempted.895source/native/Config hashes+mtimes unchanged across failed
pre-dispatch attempt; no runtime pass claim. Offline reviewed expression/roster work can continue.
Evidence:foot-bloom-focused-after/ in current completion evidence root.

## 2026-11-09 — per-camera bloom/diffusion integration written

Inset bloom now imports native effect groups and routes by their own MultiCameraNo; duplicate target
IDs deliver in order, missing current key exits family, disabled/mismatched groups skip. Native
SetupBloomDiffusionUpdateInfo0x4DF0DE0 integer-frame sampling interpolates weight and bloom fields,
interpolates diffusion only when both endpoint flags enable it. Director binds explicit unique camera
owners; per-camera samples survive visibility/seek and release at owner teardown. Native defaults
0x511CE60 start disabled; no global main-camera grade/film/dimmer leaks through owned inset cameras.
CPU/real-render-feature GPU tests added but not yet compiled/run. Inset film/DOF/native quality gates
remain unimplemented; turning off unrelated main post is not a replacement for those channels.

## 2026-11-09 — native foot-light shader delivery restored (verification pending)

Replaced the permanently disabled fabricated point-light path with native0x4DBEBC0 scalar20actor
delivery and0x4D76340shader parameters: _HightLightParam=(BodyTransform.worldY,max(height,1e-6),
easing,blend), _HightLightColor=authoredRGBA. Disabled/unselected actors reset to transparent clear,
height1; absent current key holds; no invented play-mode gate. Existing indexed material blocks receive
the same fields without creating new overrides or erasing other property owners.14focused tests added;
compile/engine/GPU reference verification pending. Removed two unused catch-variable bindings and the
uncalled CGSS-only OnUpdateCameraPos declaration/comment (no native October counterpart), preserving
actual camera/culling behavior and logging. LensFlare/spring warnings remain separate native work.

## 2026-11-09 — native song-part import and consumer regressions pass

Focused job3e669288aa614393bcd4cc8fecf1ce7c:91/91passed,0failures,0skips. Tests cover23new
song-part cases including both real morph callbacks, highest actor bit and mouth-lock-before-mask
ordering. Actual Unity imports then verify434lip keys/65override entries/1302mask selections and both
m1193_part/m1193_part_01byte-identical payloads,207numeric values each,3actual singer columns each.
TextAsset.text strips the source UTF8BOM: initial oracle compared raw bytes against decoded text and
failed honestly; corrected probe compares TextAsset.bytes first then asserts exactly that BOM removal.
0warnings/0errors;889source/native/Config hashes+mtimes unchanged in both completed jobs. Full suite
has not yet been rerun after this integration. Evidence:songpart-focused-after/ and
songpart-native-engine-02/ under the current completion evidence root.

## 2026-11-09 — song-part variation integration and first post-repair playback

Native October LiveLoadSettings.Initialize0x4D661AD ordinaryid0 and Setup0x4D656AA/0x4D656AE copy
an independent SongPartVariationId. Builder now accepts this explicit context, resource planning and
Director load the exact indexed GetPartPath0x33A2640 table (logical MusicId; literals11744/11745), and
both ordinary lip tracks use GetCharacterFlag0x4E1CD80 first-match replacement masks. Nested authored
SongPartVariationTargetFlagList is retained; zero bypass/no-match fallback/null malformed-data native
semantics have regressions. No automatic1193override or invented settings-CSV kind. Production and
new tests are written; compiler/engine verification pending. Separate LipSyncPattern stays incomplete.

Protected1031after scene repair reaches2503consecutive rendered observations through41.7162s/138s,
then cancels at the physical-memory floor. Complete arm-through-cleanup console receipt:0warnings,
0errors; frame assertions empty; original scene/Config/options/native fingerprints restored and881source
hashes unchanged. This is PARTIAL fixed-step behavioral playback with paused audio, not full-duration
or official-pixel acceptance. Latest full1723pass suite predates the song-part changes. Evidence:
`.../umaviewer-live-completion-hk7gemas/evidence/playback-after-transition-fix/`.

## 2026-11-09 — full isolated regression passes after active-scene rollback fix

Current Unity job77a12feef3004a38bbc0e3f59870e950: **1723/1723passed,0failed,0skipped**,
root resultPassed and no failed children. All3scene-transition fixtures now execute successfully,
including repeat incoming activation and failure-before-load restoration. Original scene setup/process
inputs restore exactly;889tracked source/scene/settings/native/Config hashes AND mtimes unchanged,
original Config OS-read-locked across domain reloads. This supersedes prior3fixture failures/cancelled
attempts, whose receipts remain retained. Python176/176andcapture-verifier73/73also pass.
Compiler still reports9genuine warnings (unused catches, unreachable Director block and unconsumed
camera/lens/spring state), under owner audit—not suppressed. Full live playback/every active channel and
matched official pixels remain unfinished. Current bridge read-only recheck stillil2cpp_ready=false.
Evidence: `.../umaviewer-live-completion-hk7gemas/evidence/full-after-active-scene-fix/`.

## 2026-11-09 — current reimport and cancellation recovery

Fresh actual-Unity reimport reconciles all73native worksheet bundles/73distinct worksheets to all74
case identities:277historical missing key-list groups recovered,4701still absent,0retained-count
mismatches and0new gaps. First4imports stopped at the physical-memory floor; the remaining69complete
with0warnings/0errors after replacing whole-sheet JSON allocation with read-only SerializedObject
array counts (cross-checked against JSON for the first resumed worksheet). This is schema evidence,
not active-channel behavior or rendered parity. Batches preserve original inputs; resumed69record
889source/settings/scene/native/Config hashes AND mtimes unchanged.

Fresh Python suites pass176/176and73/73capture-verifier cases. Scene-transition retry579c800c... was
cancelled by the unchanged2GiBphysical floor (2,123,468,800bytes), NOT a pass. TestFramework1.1.33's
cancel path skipped ExitPlayMode and its RunFinished callback called NewScene during Play, preventing
result publication. Once idle, retried that same cancelled runner's CompleteTestRun with original
results retained; exact original scenes/process inputs and889hashes+mtimes restore. External launcher
now rejects cancelled/Failed(Child)/zero-test summaries even when MCP labels the job succeeded;
memory monitor leaves only its owned isolated Play before cancellation. Further Unity rerun pending.
Non-cancelled retry7fad3d7a... reaches all3handoff fixtures:2pass/1fail, revealing a real rollback
error rather than a reload-fixture error. Unity2022.3 SetActiveScene returnsfalse for the already-active
scene (live API probe confirms unchanged clean Version2), so failed-before-load rollback logged a false
exception. Transition now checks current active identity before setting incoming/outgoing scenes;
repeated ActivateIncoming is explicitly exercised. Production fix and focused/full rerun pending.
Evidence: `.../umaviewer-live-completion-hk7gemas/evidence/reimport-current-reconciled.json` and
`scene-transitions-retry-01/`. No scene save/discard, original Config/native write or git write.

## 2026-11-08 — parallel all-live completion pass (in progress)

All lives and variants remain the acceptance scope; clean-console means fixing owners, not suppressing
warnings or weakening tests. The user waived GPU-overhead estimates, not the standing physical/commit
headroom floor. Fresh baseline job cb01489ca9b3492f98c98ee3e56b5080: 1,453 cases, 1,452 passed,
0 failed, 1 native-comment index-dependent skip; 848 source/settings/Config hashes unchanged.
Fresh catalog rechecks all 197 timeline sources and retains all 73 raw sheets/74 cases, same source ID.

Protected 1031 playback reproduced a real MissingReferenceException in
UmaSceneController.LoadingProgressChange from a destroyed static progress-event subscriber, then
crossed the system-memory floor before recording frames. Exact guard restoration/native fingerprints
and all 853 source/scene/settings/Config hashes pass; this is a failed playback, not scene acceptance.
Parallel native audits additionally identify facial motion-group routing/cross-actor payload leakage,
missing multicamera height layers, additive EventSystem/AudioListener overlap, Billboard AlwaysCamera
orientation, and absent native PoolWater behavior. Repairs and native-source tests are in progress.
The catalog validator now requires a complete arm-through-cleanup diagnostic receipt, treating actual
warnings/errors as failures; the new collector preserves normal Unity logging. Its 23 Python tests pass.
Focused failing-before Unity job3765d6b2e09b47ea981fe9b44ada0e0c: 51 cases,40 passed,11 failed,0 skipped;
five billboard failures, four facial routing/list-gate/leakage failures, two missing multicamera-layer
schema/dispatch assertions. Unavailable NUnit NonParallelizable/Assert.Multiple caused initial fixture
compile errors; compatibility edits retain every assertion. Native-backed facial delivery and
multicamera layer/height-rate/fade-boundary main-camera copy are now integrated; after-tests pending.
Native facial-noise offsets/selection clocks and physical-slot noncenter eye-track fallback are also
integrated without shifting the tail animation clock. Billboard manual-angle routing now reaches
stage-prefab/name targets; camera palette colours use raw selected-cast master rows (mob CharaId1),
current-key enable flag and exact RGBA parsing. These changes still await integrated engine verification.
Critical harness finding: Unity's EditMode launcher creates an additive empty scene; EnterPlayMode
still runs original loaded viewer Awake, so historical same-SHA Config receipts did not prove no writes.
Future Play-containing suites require a clean-scene isolation lease plus original Config read-lock;
no original scene save/discard or implicit network-enabled startup is permitted.
First isolated integrated job9e14916173104e37a7303c2f9ecf4d05:149cases,141passed,8failed,0skipped.
All11original reproductions now pass; the required installed-comment test runs and passes without a
viewer index. Remaining failures:4malformed palette parser expectations,1facial-noise float oracle,
3scene-fixture snapshots lost across EnterPlay domain reload (handoff assertions not yet reached).
No pass claims for those failures. Isolation restores original scene setup and process inputs; OS-held
Config read lock spans reloads, all878tracked source/scene/settings/native/Config hashes AND mtimes
unchanged. Physical/commit monitor retained; no GPU-memory gate or quality reduction.
The 8 after-run failures are now attributed before changing assertions: native UnityPlayer parser
0x59605D initializes failed Color32 toFFFFFFFF (white, not the guessed clear); native noise
DIVSS/SUBSS/ADDSS/MULSS yields0x3CD79440 while a combined wider C# oracle yielded0x3CD79436.
Production behavior was correct for these5cases; fixtures now use proved native white/exact f32 bits.
Scene fixtures persist their Config expectation through SessionState instead of lost instance fields.
Native roster evidence helper (43Python tests plus read-only master smoke) is integrated with explicit
case-context input, fixed-member native-order append, story packed slots, raw sentinel-1support and no
implicit cast mutation. Roster candidates are still not engine/official-cast acceptance.
Native PoolWater/PoolBgBase/BgBeachSeaCompMat and camera-scoped URP water pass are written and compile;
Gacha replay now owns their feature lifecycle. Water/timeline/material/reference validation is pending,
with shared-companion removal being repaired. Next isolated batch was blocked BEFORE dispatch at
1,155,850,240 bytes physical headroom (commit6,639,243,264); no tests/scene/env changes occurred.
The memory monitor for that undispatched attempt was stopped; no user processes were touched.
Authored CharacterExpansion is now connected in Builder: native original-slot append/primary-fallback
master dress labels, no actor replication from motion-track count (1157 base8 expands10, not11).
Explicit initial sheet variation is carried into resource planning; canonical cast is snapshotted before
async loading and exposed for observer identity/dress/head assertions. Native no-second-dress sentinel-1
is accepted without changing the raw snapshot. Gacha water channels11/12/16/13/14/15 now drive actual
PoolWater fields through the shared native sparse scalar sampler; replay owns renderer feature lifecycle.
Shared water companions retain material/state until last bound owner leaves. These newer integrations
await the next full isolated suite and native playback; no all-scene parity claimed.
Full isolated current Unity jobc08066baedbe4211b69c30a00a49aae0 now executes1723cases:
1720passed/3failed/0skipped. All camera/noise/billboard/native-comment/water GPU/water timeline/expansion
regressions pass; three new scene-transition fixtures still throw NullReference after reload before
handoff completion (test scaffolding under repair, not marked verified). Original scenes/settings/input
restoration confirmed and all889source/native/Config hashes+mtimes unchanged. Python current suite
176/176passes,0skips with explicit installed-engine compile input; separate capture-verifier suite also passes.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-completion-hk7gemas/`.

## 2026-11-08 — exhaustive all-live parity follow-up

User explicitly requires every scene/variant, no scene-specific quirks, exact native rendering where
provable; a data census or scoped unit tests are not completion. Current official bridge status reports
il2cpp_ready=false (no classes scanned), so prior game pointers/capture receipts cannot be reused.
The existing scan is stopped/restored. Avoidable original-editor startup thumbnails and menu population
are now gated by explicit process-only UMA_FIDELITY_DATA_ONLY_STARTUP=1, accepted only inside the
local-only JP guard; normal/player startup unchanged. All native model/live data and rendering stay on
the same path. New guard adapter restores the exact original process flag; startup safety tests and
first full-scene run pending. No claim of recovered headroom or measured live parity yet. Evidence:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-all-live-native-rkx34_t8/`.

Local-only startup passes9safety tests and reaches the observer, but1004still cancels before a rendered
frame under memory pressure; guard restores849source/scene/settings hashes and scan flag. Next small-live
attempt exposed stale UmaAssetManager.LoadCoroutine after the owning manager was destroyed; arm correctly
refused it. Added owner-only OnDestroy reset (duplicates cannot clear another manager); tests pending.
Full74case static audit finds112authored channel fields,69with no nondeclaration read in the current live
runtime (42644key occurrences across song-sheet cases),62heuristic/comment leads. This lexical audit is
not active-channel or native-parity proof. Exact per-case map in evidence/channel-audit/audit.json.

Decoder reproduction job6ff1d2...: all3new offset/short-read/header-boundary tests fail,11startup/owner
tests pass. UmaAssetBundleStream incorrectly XORed buffer[i] through requested count instead of
buffer[offset+i] through returned bytes; this corrupted earlier bytes/EOF tails in chunked reads.
Narrow FileStream-contract fix written; native197bundle chunked-vs-whole SHA validation pending.

The all-worksheet engine audit now completes in two preserved batches:197/197decoded bundle SHA
matches against independent offline decoding;73/73native worksheets import.4,978authored nonempty key
list groups are absent from Unity serialization,0count mismatches among retained lists. This is schema
loss, not4,978proven visible defects. Prior12-bundle receipt stopped on stale admission after Windows
file-replace denial; immutable admission files fixed the harness. Evidence/native-import-reconciled.json
retains exact74song-sheet outcomes.14decoder/startup/lifetime tests pass after the3failing decoder cases.

CameraLayer's missing-field reproduction fails inUnity (jobf3f328...); native-backed main-camera height
layer now carries authored min/max, applies matching-binary130/60offset in unrolled camera basis before
roll, and reads master HeightWithoutHeel rather than animated modelscale. Physical-height fallback160
is native0x4D72E9B.62focused camera/layer/decoder tests pass; whole-suite/in-scene checks pending;
monitor/multicamera layers separate. Full1453current cases=1452pass/0fail/1native-comment index skip,
recovered after reload; original process inputs/source hashes restored. All72affected camera-layer
worksheet bundles reimport with exact key counts in bounded9+11+52batches; decoded SHA/source/Config
preserved. Rendered full-scene/every-variant equality remains open, not implied by these tests.

## 2026-11-08 — live1004 native repairs pass final engine regressions; playback memory-blocked

Final Unity job4855e460...:1431cases,1430passed/0failed/1native-comment index skip.26focused GPU/UV/colour
cases pass, including actual full-frame blending at0/.5/1opacity through BOTH compositor passes, valid
split retained, and blink borrowing UV-owned materials. Earlier69camera/UV and68colour/camera/UV runs
pass separately. Both full-suite transport disconnects were recovered using the SAME job, not invented
reruns. Original process inputs restored after terminal; original source bytes/Config remain unchanged
across tests (final preservation receipt records842files).

Character correction now uses native FNV group masks Center1/Left2/Right4/Back0xFFFF8/Other0xFFFFE and
CharaColor's current/next masks; current-only target membership, inclusive OR character/dress filters,
per-slot master palette endpoints, RGBA×power, unbounded continuous-field interpolation, encoded outline
alpha/width×.325, vertex toon power and silhouette. Sources:0x4DC29E0/0x4DB4A50/0x4DA98C0/0x519B7F0.
Wrong UI ColorType enum corrected to native7-value live source enum; serialized ID arrays/attribute bits
retained. Dress lookup refuses ambiguous shared viewer costumes rather than inventing native IDs.
No bloom/exposure gains changed. Character blink→LightProbeColor/prop propagation remains unimplemented.

Fresh read-only catalog confirms52official/63expanded songs,66settings,197/197parsed timeline bundles,
73raw sheets/457607unique keys;74song-sheet cases (shared1180/3180sheet counted per song). New
`tools/fidelity/live_catalog_regression.py` plans all cases, checkpoints per-case guard execution and
rejects missing/unsupported/unrun evidence as passes. Observer compiles against actual Unity APIs;
20Python safety/validator tests pass. Reconciled final catalog rehashes197native sources, retains74cases:
46unrun/28blocked (25no recommendation,3unselectable variants). Runtime startup remains blocked by2GiBphysical memory floor:
preserved-cast load cancelled at904564736bytes, warm startup at2029453312; both0frames with exact guard
restore/nativeUnchanged. Catalog smoke first hit MCP50k-code limit (now path-based request), second
stopped at memory floor; both guards restore. Final all-case attempt stops during1004startup:
1blocked/1memory-blocked/72unrun, confirmed guard/native cleanup,847source/scene/settings/Config hashes
unchanged. These are not accepted5–7s/8–10s/14.499s after-playback.
Evidence `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live1004-repair-brabtfe_/`.

## 2026-11-08 — live1004 camera/chase/brightness repair in progress

Reported live1004/stage10112 was preserved and reproduced before stopping the preview for source work.
The9.633s half-screen source is an authored `All` mask, not an intended split: October compositor
0x4D95BA0 uses NO_MASK_THICKNESS=-1. Sources now use authored culling and BgColor's0x40000 gate;
final composition is restricted to its recorded output camera. UV strips' five exact material-name
FNV groups previously overwrote one another; native StageController0x4DAA700/UV ctor0x699E40 now
anchor per-slot stage-owned bindings, with borrowed-controller lifetime and restored source slots.
Seven initial reproduction tests failed (camera All test first failed on fixture activation; corrected
fixture now enters its fade before checking it). Repair compilation first needed explicit import of
new LiveUvScrollLightBinding; then0compiler errors. First camera/UV rerun was memory-blocked before
any test dispatch. Passing-after engine/playback and all-live catalog outcomes are still pending.
Brightness isolation confirms missing character colour power/group delivery; native0x4DB4A50 and
0x4DA98C0 are being applied without changing bloom/exposure by eye. Evidence:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live1004-repair-brabtfe_/`.
No git writes, original Config writes, scene saves or native data modifications; separate gacha
solid-background repair and final BGM terminal/Back/replacement check remain pending.

## 2026-11-08 — specific gacha colour overrides found in full installed timeline scan

Read-only offline307/307bundle+worksheet scan (274crd/33gac,0missing/fail) finds two explicit
CameraBackGroundKeys: SakuraLaurel107602 `[Nouvelle pousse]` setsRGBA(0,0,0,0) atlocalframe299
(9.966667s), noninterpolated; WinningTicket103503 `[Glorious Coat]` writesdefault#314D79/alpha0atframe0.
Other305tracks empty. Never force defaultblue across every card. Nonempty2D background exists separately
oncrd108101_001; pixels not interpreted. See GACHA_BACKGROUND_CLEAR_VERIFICATION.md and external
`.../uma-gacha-colour-census-9v7vk9sb/evidence/report.json`. No production/runtime changes in this scan.

## 2026-11-08 — solid gacha background: native research complete, implementation pending

Confirmed viewer leak: `GachaReplaySession` copies Skybox from AnimationCamera, while native gacha
uses a solid underlay camera atdepth5 then a depth-only character camera atdepth6. Generic camera
creation's black clear is superseded; it is not the underlay answer. CutInHelper0x4B767E0 creates
background Camera withclear2 and leaves its default colour; Race0x4B96150/0x4B97960 sets order/clear3.
Installed UnityPlayer Camera reset0x3CBDF0→0x3CB9C0 proves RGBA(.192156866,.301960796,.474509805,0),
RGB#314D79 before post. Native SetBeforeRenderingPass0x5122F00/0x5122460/0x51225A0 clears that colour,
not a skybox. Current normal108901/swimsuit108902/commonSSR bundles have0CameraBackGroundKeys and
0BackGround2DList; `_baseColor`white is list-editor metadata, not a camera command. Native authored
colour adapter0x4F87E30 uses destination interpolation, frameclock/curTime0, clampedRGBA; do not paint
all cards a guessed constant. Use fresh Camera default before CopyFrom for the3D-only underlay result;
real2D/ortho tracks and native split composition remain separate. Production clear unchanged while the
user runs an unguarded LiveScene preview; no forcedStop/import/reload/scene save. Research report:
`docs/GACHA_BACKGROUND_CLEAR_VERIFICATION.md`; evidence `.../umaviewer-gacha-clear-research-9o52775y/`.

BGM tail repair is now verified independently:49focused pass; full1399cases=1398pass/0fail/1native-index
skip, process inputs restored/836source hashes unchanged. First full dispatch blocked at1.95GBphysical,
not a failed test; retry job018f753b... completed. Real native cues10/11 have64exact wrap samples each;
cue11delay28800frames, silent early/output after600ms. AudioSource output is nonzero across loop106.55s,
pause freezes audible sample after engine buffer settles, resume retains clip/cursor, backwardseek
rebuilds, Reset stops,500mslinear fade maxresidual2.98e-8. First diagnostic wrongly asserted decoder
prefetch must stop immediately; retained failure, production unchanged. Final full-scene recorder failed
on reentrant tab/Play dispatch with0records; it is NOT a completed final playback certificate. Subsequent
readback confirmed native scene BGM bound at8.75762s. Actual final terminal/Back/replacement regression
remains pending. Guard0641b8... restored original state/native DB/sidecars/all836hashes before the user
started their own live. Evidence `.../umaviewer-native-audio-final-07tt6dig/`.

## 2026-11-08 — native background/music/star measurements; BGM tail repair

Guarded firstplay now renders imaginary01+alpha00/01/02 at19.203606/19.92818s: cameraY18.10,
actorY17.72, positive background depths. Independent hidden-group position locators own follow/model
placement (October0x4FB9AB0/0x4B77940/0x4F711B0); no guessed Y offset. At EXACT14.43s seaside is
active (local2.06333447, frame62); firstplay sample14.453267 crossed authoredframe63 into imaginary00,
so those are different shots. `_AppTime` raw-local publication affects1,056,894pixels versus zero-clock
control; native repeat differs only7pixels by1byte. Short real-play check has3advancing visible-seaside
samples; not a long jitter capture. Native base2.934entrance star reproduced atpresentation.55/.70/.88,
settles to3quads160x168by1.68458. Flash particle transforms preserved per0x35AC0DA/0x49DBE15.
Requested disclaimer is absent in actual selector, both cards remain visible.

Actual BGM preparation FAILED despite55focused passes and full1396pass/0fail/1skip of1397:
WaveformTable[1] NumSamples/LoopEnd5114514; HCA SampleCount5114770, matching loop[697968,5114514).
The256post-loop tail made strict dimension equality reject both native cues10/11. Narrow source fix
accepts extra decoded tail ONLY with matching explicit ACB/HCA loop bounds ending atNumSamples;
uses authored carrier length, never schedules tail, retains generic cut-in rejection. New regressions
and fresh audible/transport verification pending. No source game values changed or padded PCM.
Guardde2624... restores original Config/object/path/scene/options, native DB/sidecars unchanged, all836
source/settings/Config hashes unchanged. Nose-mask shading, wide/split composition and other post/audio
limits remain open; no complete-face or official-pixel parity claimed. Evidence:
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-deep-kgl9laen/`.

## 2026-11-08 — native background/music/face-star follow-up in progress

User requests direct native reverse engineering rather than another official-example dependency.
Removed selector Scope disclaimer and reclaimed its36viewer-layout pixels. Inspect both reported19.20s
and screenshot19.92s, plus moving background14.43s; normal108901unique cut starts12.366667s.
Raw worksheet confirms sixbg tracks with valid-null clips: seaside atlocal62, imaginary01+alpha00/01/02
at205/227; forcing beach visibility would be wrong. Native owner GachaCutContext.GetBGMAudioId0x35A6F50
and PlayBGM0x35A72F0 supply background music outside worksheet sound keys. Source mapping/lifecycle,
material clocks, nose inputs and FlashAction particle scaling are under investigation, not yet accepted.
Evidence root `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-native-deep-kgl9laen/`.

## 2026-11-08 — normal Cheval search/background/expression repairs verified

- Gacha now separates character discovery from explicit outfit filtering. Runtime `grand` and `[1089]`
  show BOTH108901/108902; discovery108902 selects swimsuit without hiding siblings. Outfit filter108902
  narrows to swimsuit; no-match clears selection/disables Play. Normal playable selector now has the
  same `[ID] name` label/search; raw1089,bracketedID and fullJP label resolve Cheval,invalid resolves0.
  Existing names/aliases only; no global GetName change, downloads or roster literals.
- CommonSSR11.17s native camera-attachment1000 now uses evaluated motion-camera host rather than
  final child yaw180. Effects002/003/004 depths are+24.81/+9.22/+7.35, rainbow effects render; course
  OFF remains authored. Firstplay and repeat/backwardseek confirm fix; old gates6.26/7.15 remain visible.
- Gacha facial evaluation uses current DrivenKeyAnimation.animationFaceType ARRAY LENGTH, not count,
  resets unlisted expressions and accepts signedpositive weights only (October0x49C7D80/0x49CDE00).
  Normal late mouth now only40=1,48=.3,54=.8; removes stale9/36/51/52/56 without arbitrary normalization.
  Isolated change was11,189pixels within facial box; actual final playback confirms corrected mouth.
- Pose-dependent face/eye center/up/forward and face shadow matrix now publish after spring solve;
  head offsets read from actual AssetHolder,eye cylinder/direction follow face. First native run exposed
  deferred Head destruction making constructor-time unique binding fail; lazy exact binding fixes it.
  Late head00 and alternatehead80 have centerError0; face shadow matrixError0, eyeCylinder0; repeated
  seeks retain current morph list/basis. Parameterless manual/live locator path and ear/range path unchanged.
- IMPORTANT remaining visual issue: restoring basis exposes a prominent normal-card nose toon-mask
  patch. A/B proves F/U-dependent native nose branch, not alpha/shadowmatrix. Matching October shader
  and CPU angle/threshold formulas agree; no evidence justifies zeroing F/U or hiding nose. Face-mouth
  distortion is fixed, but full face-shading/official parity is NOT accepted. Nameplate1.68458s sample
  has3normal stars; oversized supplied-star frame not fully attributed. Wide SSR effect only covers
  portrait-authored region; do not enlarge it using guessed dimensions.
- Full final Unity1374cases:1373passed/0failed/1installed-comment index skip; same job b6be2d... recovered
  after expected domain-reload transport disconnect.29UI/DB/camera +66facial targeted cases previously pass.
  DB read-only/fail-if-missing and native SQLITE_OPEN_READONLY reject synthetic writes, preserve exports.
- Both guarded runs restore Config exactbytes/object/path,scene/options/time and828source hashes;
  native meta/master/sidecars unchanged in BOTH (90ad78... and40df718... receipts). Previous long-run
  metadata failure is retained as history/SessionState marker, not falsely erased by these passes.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-normal-repair-xp3u8u7x/` and
`C:/Users/Lenovo/AppData/Local/Temp/umaviewer-normal-final-oi3704_d/`.

## 2026-11-08 — normal Cheval search/background/face repair investigation

New report reproduced beyond prior tests: live search `grand` matches normal-card title only and hides
swimsuit108902 while row says2cards. Approved UI repair separates character discovery/outfit filtering,
adds `[characterId] name` labels/search to Gacha and normal character selection; no GetName global change.
At11.17s commonSSR, effects002/003/004 have measured negative camera depths-24.81/-9.22/-7.35.
October category1000 resolves motion-camera host (0x4FBEAB0/0x5072B60), not its yaw180 render child.
Diagnostic corrected anchor yields+24.81/+9.22/+7.35 and visible native rainbow effects; authored course
OFF is intentional (R3_1ctor0x35AB3E0,BasePlay0x35A5430/BG.SetDisableObjects0x35A2C20).
Late normal21.866665/local9.5/frame285 activehead00/driven_10 lists mouth40/48/54 only (count0,array
length3). Viewer also applied9/36/51/52/56. Isolating current allowed shapes visibly corrects mouth;
October UpdateWeight0x49C7D80 confirms array membership,signedpositive weights,base/reset semantics.
Native face/eye basis and cylinder/direction have additional measured missing uploads; source repairs
await tests. No guessed smile,retained stadium,face brightness boost or constant Z flip.
Installed database reads now request read-only/fail-if-missing, preserving standalone/export writers;
new synthetic write-rejection tests pending. Old metadata mismatch evidence is retained, not erased.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-normal-repair-xp3u8u7x/`.

## 2026-11-08 — Gacha repair regression and native runtime verification

- Full current Unity suite:1,333cases,1,332passed/0failed/1installed-comment index skip. All16particle
  clock,86mirror,40UI and24audio-owner cases execute, including real UGUI activation and error return.
  The skipped native-comment method passes separately against initialized373,775-entry AbList.
  Test transport disconnected during domain reload; recovered SAME job624bb9... terminal result, not
  a rerun. Process test inputs restored;821source/settings/Config hashes unchanged across full suite.
- Final fresh Cheval108902first playback (diagnostic pauses, no seeks) captures coherent gates at
  6.271763/7.160232s;17.900662s particle ages1.0999993..1.0999997s, counts5/1/1. Fixed/short-fixed
  clock now follows LAST PLAY key (October0x4FC6A00/0x4FF1270). Authored blush colors are unchanged;
  red-intensity official parity remains open. Final two Continue events drain audio/return search108902.
- Selector shows both108901normal and108902swimsuit icons; actual Settings300px bounds no longer
  cover content. Portrait HUD is usable after local-only scaling; landscape/native banner unchanged.
  Banner4-size run retains57draws/origin(.5,.21875); temporary sizes restored. Portrait HUD still
  overlays the lowest banner area while open; this is not native split-screen composition acceptance.
- Mirror keys now use native sparse per-channel endpoints, first-valid None barrier, scalar hold/vector
  default and October mirror-specific ratio clocks (0x5008260/0x4F9D930/0x4FA6810/0x4F9C260), with
  explicit reset/no fabricated seek history. Real indexed live10122_mega_tree001 deserializes Gallop.
  MirrorReflection in umamusume; native receiver+SimpleMirrorCaster+blur render actual reflected pixels.
  512x289RT: left/hidden/right/repeat control gives3,984/0/3,981/3,984changed pixels; repeat exact,
  centroid213.114→297.852. Portrait target resizes to162x289; receiver/source/material/camera/RT cleanup
  confirmed, invert globals restored. Diagnostic marker is synthetic, not an authored live parity test.
- Stages1157/1177/1195and15materials are NOT missing: closures29/71/34(118unique) all local; three
  controllers decode and native main prefabs render50/30/26renderers with0missing materials/shaders.
  Full lighting/timeline fidelity is NOT accepted: controller expansion reports missing MirrorBallProjector,
  WashLightController, LightProjection and CustomProjector. Earlier zero-renderer controller probe was
  sampled before Awake spawned _stageObjects, corrected by explicit main-prefab geometry probe.
- Mixed-ten retry traverses all result indices0..9/20common+unique cuts without errors, reaches stored
  terminal115.466667s and restores HUD/UI with0remaining sessions. First attempt wall timeout is retained;
  retry diagnostic mistakenly waits after HUD already released, so its reason=overall-timeout is NOT a
  clean terminal-recorder receipt. No confirmed consecutive-SSR deadlock or speculative patch.
- Final guard restores original Config/path/object/options/clean scene/timing and all821source hashes,
  but native meta SHA and meta-journal timestamp changed during the long run. master.mdb unchanged.
  Cleanup receipt e2af75... remains confirmed=false; unarmed/unlocked audit dispatcher retained. Do NOT
  overwrite native files or call this a full native-preservation pass. Bounded audit finds no meta-write
  statement in the tested load path, but startup Sqlite3MC.Open defaults READWRITE|CREATE (queries are
  SELECT-only), so downloads-off is not enforced DB read-only. Four target content identities match the
  older Nov6 catalog;3stage s-flags differ0→1, but that older baseline cannot date/attribute c41→4bcd.
  Explicit read-only audit itself leaves hashes/mtimes unchanged. Writer remains unproven.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-final-6nc417lc/`.

## 2026-11-07 — Gacha repair: measured playback and remaining work

The earlier958-frame capture contains broken stadium/sky/gates at frames188/214; its capture/eye
checks were NOT stage or full-window UI acceptance. October AlterUpdate0x500A280 assigns clips
only on _isValidClip (including valid-null); head/speed retain independently. The valid-only reducer
and sampler contribution clear now render coherent stadium/gates on FIRST playback at6.27561s and
7.164817s:10gates,36active renderers, effective background clip null, unrelated viewer UI hidden.
All18formerly missing stage/material paths are now indexed/present with matching sizes; fresh
native content/loading validation is still separate from that filesystem proof and the old census.

Live-style character/outfit cards, exact numeric icon-prefix lookup, separate HUD and visibility lease
are integrated. Actual UI-launched Cheval108901 reaches its authored reveal with body00/head80;
108902uses swimsuit30. FineMotion102201 reaches its reveal with target-owned body1022_00 instead
of rejecting source-template dress101001. October special-body/head/selector precedence preserves
strict ownership checks. Back/external Stop restore searches108901/102201 and remove session/HUD;
post-seek playback through both final waits keeps HUD while audio drains, then restores108902.

Native portrait Gacha orientation (0x168EB00), installed parent anchors and separate Flash camera
produce banner origin(.5,.21875),57active draws at1920x1080,960x540,540x960,1280x800. Title/name/
3stars inspected; temporary GameView sizes restored exactly. This is portrait-expanded viewer UI,
not proof of native split-screen composition. Portrait HUD is too small and selector overlaps the
settings sidebar; responsive/layout fixes plus deferred input-focus/error/terminal-audio checks follow.

Ten controlled renderer-isolation captures at17.9141254s attribute saturated red to face_alp_01 AND
faceline_add_01, not M_Cheek alone. Native prefab authors5/1/1mesh particles; native Additive doubles
and saturates RGBA before SrcAlpha/One, Transparent uses SrcAlpha/OneMinusSrcAlpha. Both games use
Gamma; no color/count/shader reduction justified. IsUseFixedTimeForShort is omitted: native0x4FC6A00
uses frame166 minus play133 =>1.1s, versus measured1.114126s. Clock correction under verification;
this tiny delta does NOT close red-intensity/official-pixel parity. Mirror sparse endpoints/ratio and
real native-prefab reflection remain under verification; no placeholder behavior is accepted.

Guard cleanup e063a713dea24a6aa4d5ddc81b0b74a9 confirms original Config/path/object/options/scene
restored, native DB/sidecars unchanged,820source/settings/Config hashes unchanged during playback.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-gacha-smoke-48r93mbp/` and
`.../umaviewer-gacha-repair-07sify78/`. Source follow-ups are newer than those playback snapshots.

## 2026-11-07 — finalized source union and Cheval eye-playback audit

- Union recomputation verifies69accepted probe manifests/documents and205,247exact object
  projections;391.484s/56.5MiBpeak private. Official52/expanded63lives have5,671/5,792source
  signatures. Solver-proved key/structural/full covers are8/21/51official and9/22/60expanded.
  Both minimum key sets include1157's stage, missing at census time but now present/indexed;
  content/runtime verification and re-probing remain separate. The recorded bounds are18historically
  missing files,281skipped clips,2partial Mesh summaries and6built-in PPtr gaps.
  Reports: `C:/Users/Lenovo/AppData/Local/Temp/Uma-live-feature-union-resume-9rmtqsht/report.json`
  and `.../Uma-live-feature-cohorts-2inbc993/report.json`. No runtime support inferred.
- Independent958-frame Cheval audit verifies837active eye samples,0mismatches/exact0residual:
  step.4for447samples, authored0for390reveal samples; feather.1for all837. Highlight arrays2/3/2
  coexist and change on221within-cut transitions, not an independent highlight-parity certificate.
  Excluded2,037inactive samples. Gate-exit's exact group is unrecorded, but all11candidate groups
  share the same defaults; no clock/group guess was needed. Only EyeToonStep warning disappears
  (17→16, none added). Audit: `.../umaviewer-cheval-evidence-audit-m9uy8ni6/output/audit.json`.
- Official free Note replay entry still lacks matching-build proof excluding account-update/download
  paths. No official replay launched or draw performed; Home/Menu screenshots are not paired references.

## 2026-11-07 — fresh actual Cheval replay after eye adapter

Guarded original-editor capture completes958consecutive960x540frames over6native cuts, including
wooden introduction, iron gates, SSR comment, Cheval108902/outfit30 beach reveal and name banner.
Validator checks PNGs/clocks/terminal/audio/deferred cleanup:46voice-wait,30presentation-wait,
182tap-wait frames,0capture errors,16explicit remaining render/audio warnings. Upright comment,
beach/ring and title/name/3stars pixels inspected; not same-time official parity.

Two earlier requests cancelled before acquisition and one during loading at the existing2GiB
memory floor, all0frames/cleanup confirmed. Final attempt reuses loaded bundles and streams eye
readbacks in the recorder instead of a second observer. No simulation or safety gate changed.
Guard cleanup25da04acf70747008f51f5dd9b68bfbc confirms original Config/scene/options restored,
native DB/sidecars unchanged;809source/settings/Config hashes unchanged. Completed eye-key audit
is recorded above.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-cheval-playback-_fb03ppl/capture-warm/`.

## 2026-11-07 — Unity MCP recheck and native eye GPU diagnosis

MCP responds in idle Edit; memory preflight recovered to4.08GBphysical/3.15GBcommit.
The6native eye GPU cases finally executed and all failed, with red1instead of expected.56..8.
Readback isolated a TEST-FIXTURE culling error: original triangles returned untouched magenta
(1,0,1,1); reversed winding returned exactly(.68,.34,.17,.65), at both tested depths, using the
unmodified native ToonEye pass. Only fixture winding is corrected; no production shader/values
or tolerance changes. Corrected native GPU rerun passes6/6 (0fail/0skip,1.7666903s), including
presentation-to-pixel delivery and matrix/keyword/target restoration. Test environment restored.
Fresh full suite after the eye adapter/winding correction:1,150cases,1,149passed/0failed/1
installed-comment/index skip,25.3123831s. Native Cheval playback remains separate.
Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-mcp-recheck-wi_kbp5n/`.

## 2026-11-07 — current live-binding regression and completed dependency reconciliation

- Fresh full original-editor run:1,132 tests,1,131 passed/0 failed/1 skipped in20.984s.
  Native metadata path was read from Config into a process-only test variable, then restored;
  the remaining installed-comment test requires initialized local AbList. Earlier unconfigured run
  passed1,128 with4environment skips; neither run is a no-skip certificate. Focused live binding/
  schema/AnimationTime/Curve suite passes38/38, including the two Blink material-sharing regressions.
  All807snapshotted source/settings/Config files remain byte-identical after tests. Evidence:
  `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-verify-e10jepp3/`.
- Separate current Python runs:109 discovered/108 passed/1optional-compile skip (31.466s), and
  fidelity utilities73/73 (6.045s). Do not aggregate these with Unity or native playback results.
- Offline reconciliation-v2 finishes all278pending local records:2,899closure candidates,
  2,896attempted,2,881parsed/15missing-local;3unprobed records are also absent locally.
  205,247objects (204,964extracted/281budget-skipped/2raw-retained partial summaries),
  661,410resolved/6unresolved/0ambiguous PPtrs,73raw worksheets/457,607keys; elapsed841.547s.
  Source-byte bridge verifies2,603historical and278new bundles; lost checkpoint per-file receipts
  are explicitly not fabricated. This is bounded offline evidence, not full feature/runtime parity.
  Report: `C:/Users/Lenovo/AppData/Local/Temp/Uma-live-census-nov07-as_8_1gr/reconciliation-v2/report.json`.
- Native material borrowing now has direct readback evidence:1008 retains5/5leases over256native-key/
  interval-midpoint samples,1,280two-color/power checks,0identity/value mismatches, power0..3.
  1009retains36/36leases over512of1,419candidate samples,18,432checks,0mismatches. Both restore every
  material, preserve source assets and destroy owned objects. Inactive/no-Director probes exercise
  token-fallback blink registration, not full live playback, blink publication, laser randomness or pixels.
  Guard cleanup/native DB hashes/clean original scene restored;1027/1083 remain unrun after commit
  headroom fell below2GiB. Do not force additional loads past the memory guard.
- Matching October eye decode identifies EyeToonStep/Feather as eye-material `_ToonStep`/`_ToonFeather`
  (0x506A100/0x506A050), defaults.4/.1, clamps0..1/.0001..1. Native UpdateFaceLight0x51A9F00 publishes
  both after endpoint-default reduction; silhouette/saturation are separate stateful valid-only paths.
  New12case fixture reproduced missing uploads in all12cases before the fix (retained existing
  _ToonStep .71instead of authored0, no native feather/default uploads). Minimal eye-only MPB adapter
  now samples/clamps both uniforms and removes only their warnings; body/hair/highlight ownership is
  unchanged. Post-fix eye/presentation regression55/55passes; independent static review found no
  actionable adapter issues. Native GPU attempt was not dispatched:180s preflight observed only
  0.484..0.973GBcommit headroom, below the2GiB floor. Fixture compilation succeeds; corrected bundle
  failure cleanup/matrix/keyword roundtrip remain unexecuted. A second60s gated attempt also dispatched
  no tests (1.479..1.985GBcommit); final readback is idle Edit with both test variables unset and no
  guard. Cheval readback and final full rerun remain pending. No editor restart, user-process
  termination or asset unload was performed.
  Evidence: `C:/Users/Lenovo/AppData/Local/Temp/uma_eye_native_6fcu1ntj/evidence/`.

## 2026-11-07 — fresh native single/ten and natural spring traces

- Native1008 stage probe exposed real ownership loss:5two-color leases created,4replaced by
  Blink.Setup's renderer.material instancing (measured differing IDs/Instance names). Binding now
  lends only its exact current owned material to Blink.Setup; ordinary paths still instance normally.
  Repeated blink registration reuses its controller and restores native FNV aliases. Two integration
  regressions added; corrected native replay/readback pending. Guard cleanup/native DB preservation passed.
- BgColor2 wash/foot/laser runtime integration is being verified: exact serialized material arrays,
  first-slot name matching captured before other owners, source shader/properties on owned copies,
  decoded final queues3010/3030+2*slot, independent two-color/power writes and deferred cleanup.
  Current blink RGB getter reads the published power-applied array before gain/ambient; preserve
  timeline-events→Stage.Blink.Update order (0x4DE5803/0x4DE5B58/0x4D1F53B). Neon and positive laser
  random indices without a native Director table remain explicit unsupported paths, not substitutes.
  Six material/dispatch/order regressions plus two schema cases pass in Unity. First run7/8 failed
  on the legacy Blink.Setup Edit-mode material-instancing log; fixture now expects that exact log
  and owns cleanup. Native-scene/pixel checks remain pending.
- Stage animation target routing no longer guesses from key-frame proximity. Serialized
  _animationObjects order maps by exact prefab→clone identity before viewer hiding; AnimeObjA–Z
  uses decoded legacy protocol first, then FNV-1 exact-name fan-out to every matching controller.
  October0x4DB11F0/0x4DA6D30/0x4DB36A0/0x4DB3C20; literal Clone cleanup0x49E2E80.
  Nine binding/real-clip regressions and12time cases pass together21/21; runtime-stage verification pending.
- Native animation channel now holds current speed/selectors and interpolates only AnimationTime;
  UseAnimationTime selects that value instead of speed*progress+offset. October0x4DC1640/0x4D5EA60,
  exact new key/payload fields;12producer/real-clip tests pass in Unity.1195's9keys
  in3washstand groups are the sole census use, but its stage bundle is missing. Existing heuristic
  animation target routing is not accepted as native and is being replaced from serialized array evidence.
- BgColor2's carrier now matches native TypeDef28850: keys is BgColor2DataList, not BgColor1.
  Two serialization regressions added so both colors/blink sync fields survive actual JsonUtility
  worksheet deserialization. This repairs data loss only; native dispatch/binding review continues,
  and older evaluator/material helpers are not yet counted as working live consumers.
- Live schema follow-up adds native DrivenKeyComponent.InterpolateType.Curve=4 (dump25424).
  GetInterpolateRate0x49C01F0 special-cases1/2/3;4 stays the existing linear default, not an invented
  spline. Seven enum/serialization/active-transition regressions pass in Unity.
  Census observes zero mode4 among126,928typed face/lip/eye keys; do not claim native live exercise.
- Guarded original-editor captures validate980single frames/3,025mixed-ten frames; all10 result/banner
  indices,17cuts, waits/audio drain/cleanup pass. Single17warnings/ten18 remain (known renderer/audio
  gaps). Actual name/title/1–3star and upright comment frames inspected; official parity and native
  separate-UICamera composition are not certified. Previously skipped native-comment assertions pass
  once against initialized373,775-entry local index; not a second complete NUnit suite.
- Natural Cheval108902 camera playback:900-frame trace has1,116 paired spring samples, zero late/render
  position AND rotation overwrites.6,000-frame repeat has1,761 pairs, zero overwrites; focus loss occurs
  only after playback reaches its wait, no regain. Desktop observation shows Windows lock screen active;
  Alt+Tab roundtrip/pan-vs-stationary/live-mode regression remain open, not replaced by these traces.
- Final guard receipt/readback confirms Edit/unpaused, captureDelta0/timeScale1, original Config bytes/
  path/object and EnterPlay options restored, native DB/sidecar hashes unchanged, no replay/trace/runtime
  feature leftovers, clean original scene.771source/shader/assembly files unchanged during playback.
  Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-safeplan-qo0uha6k/` and
  `.../Uma-gacha-batch-harness-0k9j9_bk/interactive-single1|interactive-ten1/`.

## 2026-11-07 — current full engine regression:1,093 passed,0 failed,1 skipped

- Full original-editor D3D11 suite after layout/PlayerLoop-fixture fixes:1,094 cases,1,093 passed,
 0 failed,1 native-index-dependent comment test skipped. Includes11 renderer-lifecycle,4 projection/
  stencil and13 native-layout+integration cases. Report: `C:/Users/Lenovo/AppData/Local/Temp/Uma-gacha-batch-harness-0k9j9_bk/full-layout-tests-result-nov07.json`.
- Installed layout readback resolves ordinary GameCanvas vs split siblings by hierarchy. Landscape
  960×540 uses1920×1080 canvas with name origin(0,-120) UI units; portrait540×960 uses1080×1920,
  origin(0,-540). Values are derived from the read anchor/parent chain, never production literals.
  Source compiles/13layout tests pass; final native-pixel placement and ten playback remain pending.
- Guarded original-editor native playback uses an external Japanese/downloads-off Config copy and
  restores original path/object/settings afterward; no original Config content is intentionally changed.
  Actual cleanup is still to be verified after this run. No commits, pushes, draws or purchases.

## 2026-11-07 — missing SSR comment traced to disposed runtime renderer

- Native single5 repeats the missing-comment defect and completes860 frames with valid capture/audio
  drain/cleanup and unchanged native DB/source hashes. Reflection snapshots show31 queued comment draws
  at `in_end`,28 at `out`, a different current feature list, no installed comment/film/correction features,
  and a disposed comment pass/owner. Evidence: `C:/Users/Lenovo/AppData/Local/Temp/Uma-gacha-batch-harness-0k9j9_bk/single5/`.
- URP14 `UniversalRenderPipelineAsset.CreatePipeline` destroys pre-created renderers (748–750), and
  `ScriptableRenderer.Dispose` disposes their runtime features. Owners now rebind fresh features before
  the target camera renders; gacha also repairs before post evaluation. Flash clocks/draws/projection
  and sampled film/curve state remain owned outside the disposed renderer. No renderer asset is edited.
  This source fix is not yet engine/pixel verified; new lifecycle regressions and a fresh capture follow.
- First corrected native capture single6 completes1,002 frames with90-frame capture-only tap holds:
  all3 runtime features survive, comment pixels are present, and frame870 shows native title/name/3stars.
  It exposes a separate vertically inverted comment. URP14 ScriptableRenderer:156–163 confirms
  SetViewProjectionMatrices accepts raw projection and performs GPU adjustment; removing duplicate
  conversion (including restore) is now source-corrected with an asymmetric GPU regression pending.
  Single6 validator/audio/cleanup pass,17 warnings remain; not full visual/layout/official acceptance.
- Original Unity MCP responds in idle Edit mode with0 errors, no replay/live, captureDelta0/timeScale1,
  clean active scene. No original editor restart/configuration change was performed. The game's current
  screen is not needed for the renderer diagnosis. Later official visual comparison remains separate.
- Native nameplate parent integration is in progress: discover GachaMainView/CanvasScaler by MonoScript,
  read FlashRootArray[1] and its RectTransform ancestor chain, resolve Expand canvas from the authored
  reference and explicit viewer orientation. Preserve Flash-local scale when base/reference agree;
  no baked420 offset/path ID. Product-camera composition remains separate from native UICamera parity.
- Full original-editor regression now has1,081 cases:1,079 passed,1 failed,1 native-index skip.
  The failure reproduces alone: PlayerLoop automatic Animator overwrite after ownership Dispose
  expected distance<1e-4, observed52.1200523; all manually-owned phases pass. Cause is under
  investigation; earlier full-green results are not current acceptance. Lifecycle11/11 and
  projection/stencil4/4 pass. Python tooling109 discovered/108 passed/1optional-compile skip;
  separate fidelity73/73 passes. No aggregate or full-green claim.
  Diagnostic proves the final two null yields stayed at frame11/11/11: initialized/active/AlwaysAnimate
  body retained state0.375 but no player tick could overwrite the sentinel. Test now waits for actual
  player-frame advances at every crossing, with a bounded wall timeout; production ownership/tolerance
  unchanged. Corrected fixture rerun passes15/15 ownership cases in the original editor; full rerun pending.
- Outer-namespace schema resolution and3 exact UnityEngine enum imports are corrected without
  relaxing ownership/storage gates.33 tests pass; actual197-bundle no-emission audit has64 blockers
  (35 ready-schema-only,19 existing,36 blocked,28 existing errors,6 excluded). No C# emitted.
  Evidence: `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-schema-outer-scope-wlawk7n1/`.
- Upright native comment is pixel-verified in single7 frame401;1,005 consecutive frames validate,
  feature lists/pass ownership survive, audio/cleanup and DB/source hashes pass. Asymmetric projection
  plus stencil GPU suite4/4 passes. Native banner parent placement remains a separate evidenced gap:
  game FlashRootArray[1] routes to an authored bottom-anchored RectTransform omitted by the presenter.
- Banner frame851 from single4 contains native title/name pixels. Its capture-only6-frame tap hold
  exits before full entrance completion; use a longer explicit recorder interaction hold for review,
  not altered authored timing or an assumption that the name renderer is absent.

## 2026-11-06 — current full engine regression:1,065 passed,0 failed,1 skipped

- Corrected the test fixture, not GachaAnimationOwnership: author clip events before Animator binding;
  event-edit invalidation is now an explicit fixture regression. Final full D3D11 Unity run has1,066
  cases:1,065 passed,0 failed,1 native-index-dependent comment test skipped. All GPU and PlayerLoop
  coroutine cases executed. Source/copy hashes and XML: `.../UmaViewer-Verify-20261106T150102Z-c8cbd6ec/artifacts/engine6/`
  under `C:/Users/Lenovo/AppData/Local/Temp/`. Runner exits3 intentionally for the unresolved skip.
- The prepared-skirt fix,45 multicamera routing cases and eye wait/entry integration now pass engine
  regressions. This is not natural camera-pan/Alt+Tab, complete gacha playback or official visual parity.
  Native local single-pull capture is now running in the same isolated project using the retained recorder.
- Fresh single4 local playback completes889 consecutive960×540 frames, cut23.3666649/presentation
  29.59989s; recorder validates voice/comment-exit/tap waits, audio drain and cleanup. Native DB/source
  hashes unchanged. Actual inspected PNGs expose missing comment pixels despite visible state; this
  is NOT visual acceptance. Mixed ten1 stops during loading on1GiB RAM-headroom safeguard,0frames.
  See GACHA_CONTINUATION_VERIFICATION.md; no force-close of original editor/game.
- Native single capture startup required two recorder/harness repairs: incompatible identity-read sharing;
  implicit depth24 selectedD32, and a D24 assignment before sRGB was overwritten. Final post-initializer
  supported D24_UNorm_S8_UInt assignment produces the required target; validation was not weakened.
- Actual no-emission schema audit against197 retained bundles fails closed:71 new blocked roots,
  39 existing-schema errors,6 excluded and8 accepted existing;0 new ready. No carrier C# emitted.
  Source contracts/type identities must be reconciled before importing; report is
  `C:/Users/Lenovo/AppData/Local/Temp/umaviewer-live-schema-actual-bfv2z12p/report/schema-import.json`.

## 2026-11-06 — fresh engine baseline exposes two remaining failures

- The coherent isolated copy ran the real Unity2022.3.62f3 D3D11 suite:1,064 tests,
  1,061 passed/2 failed/1 native-index-dependent skip. All45 multicamera cases, all updated
  eye-wait/entry cases and the actual PlayerLoop Animator overwrite regression passed.
  Evidence: `C:/Users/Lenovo/AppData/Local/Temp/UmaViewer-Verify-20261106T150102Z-c8cbd6ec/artifacts/engine3/`.
- New enable-after-prepare regression reproduced an unprepared linked skirt spring solve.
  SkirtController now records eligible prepared springs and gates constraint/simulation writes
  on that snapshot; reset/release clears it. This correction awaits the next engine run.
- Follow-up targeted engine run47 cases:45 pass,2 fixture failures,0 skips. The prepared linked
  spring regression now passes. Animator diagnostics fail BEFORE ownership: event-edited fixtures
  report `initialized=False` and Blend0 before any setter. The unedited fixture preserves parameters
  through every ownership setter. Fix the test's initialization order, not production ownership.
- The other failure was Animator parameter preservation (`Blend` .375 expected,0 observed).
  Engine attribution now proves source-clip event edits invalidate the fixture before acquisition;
  production parameter restoration is not justified. The fixture repair is pending.
- Previous first-launch import was terminated ONLY for the owned test process by its1GiB system
  memory-headroom safeguard; no tests ran in that attempt. Warmed task-local import cache then
  allowed the1,064-case run. Original source/packages were unchanged, no user process was stopped.

## 2026-11-06 — interrupted continuation resumed (verification in progress)

- Corrected the unaccepted independent-ID multicamera look-at import. October binary dispatch
  0x4DD7E89–0x4DD7EB1 reads `position[i].MultiCameraNo`; calculator0x4DE91A5–0x4DE91ED
  uses `cache[i]`, then dispatch0x4DD7F22–0x4DD7F59 applies to `cache[n]`. Both key lists
  pair by ordinal. Position mapping/fade/RT ownership remain intact; new regression expectations
  no longer treat the look-at carrier's ID as a join key. Engine verification is pending.
- Gacha eye evaluation now applies held/native timeline values before model completion/advance,
  caches the evaluated facial time, and refreshes eye-only state during waits after presentation.
  Explicit Pause, once-only events and spring poses remain separate. Direct sampler/session tests
  were added; full stateful rewind/blink scheduling and engine verification remain pending.
- Fresh Python runs:73/73 fidelity tests pass (3.343s); separate capture/catalog run54 discovered,
  53 passed/1 optional compiler check skipped (6.703s). These are not a Unity or parity certificate.
- Current693-source snapshot compiled all10 assemblies with zero errors and no source drift:
  `C:/Users/Lenovo/AppData/Local/Temp/Uma-continuation-build-51bxw0ar/baseline-corrected/`.
  This is compilation only. Independent review identified an eye-clock partition bug
  when one Advance crosses into a wait: the second held timeline seek lost the first substep.
  The correction now gives wait-entry eyes the entire remaining segment budget once and skips
  duplicate overshoot eye evaluation; body/springs keep their elapsed-prefix delta. Eight direct
  entry tests were added. The `wait-entry-corrected/` snapshot also compiles all10 assemblies;
  real engine execution remains pending. A test-only enable-after-prepare spring case was added.
- Original Unity window is present, but the bridge currently lists zero instances and returns
  `no_unity_session`; desktop state/image observation also times out. No restart, blind UI input,
  or bridge/configuration repair was performed. A coherent isolated engine run is being prepared.
- Offline schema-import compatibility gates now reject enum ordinal/storage/missing-member conflicts,
  failed shared raw mappings, existing-root errors and absent required owners. Matching flattened
  inherited fields remain supported; `--allow-blocked` emits only independent validated roots.
  New25-test synthetic importer/CLI suite passes; no generated carriers were installed.
- Added streaming spring-trace analysis with21 focused tests. Historical four-run position metrics
  reproduce exactly, with terminal unpaired frames and lack of focus-regain explicitly recorded.
  Latest complete Python capture/catalog/schema/trace run:100 discovered,99 passed,1 optional compiler
  test skipped (13.998s). The separate73-test fidelity run remains separate, not a combined Unity count.
- Completed-batch catalog reconciliation includes2,618 attempted bundles and reduces pending records
  to281/PPtr gaps to397;278 records are catalog-local. Raw payload files were not individually rehashed
  and full feature-union/runtime verification remains open; see LIVE_CATALOG_COVERAGE.md.
- The recovered final session evidence supersedes its stale todo list. Native eye-wait integration,
  fresh combined engine tests/playback, focus-regain verification and broader live imports remain
  required; existing helper/carrier files do not establish runtime support.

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
- Native20-actor position/mask and current channel enums imported. World/Camera remain18/19;
  actor slots18/19 map to native Place19/20 values20/21. Consumers now use an explicit slot mapper;
  declared enum count/aliases are not a performer count. Engine verification remains pending.
- Still open: combined engine tests/captures/cleanup, shared live spring ordering/native dynamics,
  complete focus recovery, catalog census/import validation and prior documented fidelity gaps.

## 2026-11-05 — full local gacha sequence, native banners, props and post-processing

- Full single/ten-pull sequence now runs through wooden introduction, iron gates, per-result reveals
  and completion. Native cut ordering/entry frames0x3213DC0/0x3202C20/0x32049D0; repeated cut IDs,
  wait-aware presentation/audio, native conditions0x46FE450. Tazuna9001 and alternate9002 load with
  native no-tail semantics0x4C019C0; normal/special wooden doors remain separate from iron gates.
- Native22/35/49-plane rarity banners use authored atlas/label data and native font metrics, not
  text stars/tweens. Original AnRoot carriers must be in `Plugins`; MovedFrom was insufficient.
  Full banner displays/advances during WaitTap; explicit Pause freezes presentation and cut clocks.
- Props, typed attachments and effect clips are dispatched; corrected position-only offset rotation
  uses legacy native0x485F730 independently of effect orientation. Removed duplicate post-additive
  facial reset; added native merged-renderer eye vectors and per-renderer Seaside `_AppTime`.
- Native film1/2/9 plus4/5/6 and RGB LUT/saturation are camera-scoped; existing live shaders unchanged.
  Voice selection now uses master trigger8000/card filtering; ACB scheduled notes/gains and native
  fades are decoded. ACF/DSP/ducking/AISAC and remaining effect variants are explicitly incomplete.
- Transactional UI replacement retains old replay until candidate construction succeeds; snapshots
  cameras before loader changes and reference-counts banner bundles. Intro-off SSR-first mixed ten
  uses authored gate layout independently of its first displayed cut. Empty editor-only tracks skipped.
- Latest tests: **546/546 Unity,0skips**,8.2065185s; Python73/73 passes. Failures before fixes retained.
- Final normal-render captures: two full single runs **906frames each**,terminal23.3666649s, camera/
  pose/blink/RGBA repeat deltas0. Mixed ten: **2743frames**,terminal59.6s, all result/banner indices0–9,
  no runtime errors. Local repeatability is not official visual parity. Old recursive capture attempts
  were explicitly invalidated; later normal-target readbacks do not recurse into rendering.
- UI callback checks confirm135 character groups/274cards/269local, character→outfit selection,
  explicit lineup readiness and browsing independent from playback. Normal preview restored; live1083
  runs18 actors with no external clocks and advances65.16444→102.86795,zero errors.
- Evidence and remaining gaps: `docs/GACHA_CONTINUATION_VERIFICATION.md`, root
  `D:/il2cppdumper/_dump_oct/perframe/gacha_nov05_jdu0wffr/`. No complete official visual parity claim;
  SSR comment/results widgets, animated eye highlights, spatial effects/DOF and full audio remain.
- Editor recovered after reconnect; previous lock/bridge blocker is historical. Final cleanup checks
  record Edit mode, no active replay, captureDelta0/timeScale1. No commits/pushes; dirty prior work kept.

## 2026-11-04 — 56.347-second character teleport repaired

- **Owner:** `LiveTimelineMotionSequence.AlterUpdate` discarded the elapsed default-speed prefix when
  the first timescale key became active. At56.1166649 s normal body clips rewound56.1→21.6883335;
  the third performer's jump clip rewound12.4666653→9.73833275 while formation roots stayed fixed.
- **Native source:** GetAnimationTime **0x4A47290**, GetCurrentTimescale **0x49FABD0/0x49FAC40** returns1
  before the first key. Current official metadata confirms0.3@3366 /1@3393 and matching motion keys;
  `_isTimescaleDisabled` isfalse for every affected key. The fix retains the whole uncovered prefix,
  without per-song/frame checks, position offsets, camera changes or hidden actors.
- **Playback:** four alternating original/corrected91-frame55.5–57 s recordings pass validation.
  Lead Position step distances change **1.153/6.164/2.670/5.977→0.000590/0.000681/0.004450/0.000186**.
  Original and corrected pose repeats are each exact; camera/formation/visibility remain unchanged.
  Whole-scene pixels are not deterministic across reloads and are not a parity certificate.
- **Rewind/tests:** nine evaluated samples match sequential body/head/container/camera positions exactly
  at shared timestamps;56.347 readbacks include audio2704656/48000. **324/324 Unity tests pass**, no skips;
  original code fails9 of the17 new cases. Python73/73 passes. Final18 skirt controllers/180 links and370
  inspected bone positions remain valid. Evidence, initial fixture failures and limits:
  `docs/CHARACTER_TELEPORT_VERIFICATION.md`.
- **Limits:** no new official same-time image was obtained; native arithmetic and live authored keys
  establish the timing reference. Native per-frame float/cache/fraction semantics, timescale-disable
  wiring for other content, complete motion state machine and rendering/cloth differences remain open.
- **Cleanup:** corrected source restored, runtime download/timeScale restored, task-only live-id0 removed,
  and editor verified in Edit mode. No saved scene/config changes, commit or push; prior dirty work kept.

## 2026-11-04 — native skirt controller and face-light ownership

- **Skirt layer is implemented:** authored `SkirtParamDataAsset` loading, surviving-body-skeleton
  binding, override/quantized scaling, ordered knee/ankle evaluation, separate linked constraints and
  unlinked local rotations. Explicit early/late scheduling preserves existing spring particle objects.
  All18 selected actors load their own assets and180 chains link. Native plugin instruction references
  verify39 synthetic cases plus180 live working states (max angular difference0.00080°).
- **Clipping measured:** clean corrected/baseline/repeat120-frame115–116.98333 s runs have no validity
  errors. Proper leg/skirt triangle crossings at the endpoint fall **1,807→67**; stricter skinning-region
  filter **1,434→5**, repeated identically and retained in the final integrated run. All measured dress31
  crossings disappear; residual dress32 left-thigh intersections remain. This is not full cloth-solver
  parity or all-clipping elimination. Details: `docs/CLOTHING_COLLISION_VERIFICATION.md`.
- **Face shadows fixed at the reported close-up:** GlobalLight had overwritten face materials with the
  body direction; `facialToonSet` was not consumed. Added authored group/character mapping and face-light
  modes. World mode uses Euler(authoredAngle)*forward; FaceTrace applies head rotation; Off retains the
  native global fallback. No blanket shadow disabling or exposure gain. Authored face thresholds and
  cylinder/hair-normal shaping now apply to face materials.
- **Face verification:** shadow-map and receive-shadow toggles each changed0 pixels at139.295212 s.
  Matching official selected cast at142.557236 s verifies four native face directions within2.98e-8.
  Reconstructing old face inputs restores the dark half-face patterns; corrected repeated images are
  byte-identical.60-frame142–142.983337 s recording has no gaps/errors. Hair/clothing shading remains.
  Sources and limits: `docs/FACE_SHADOW_VERIFICATION.md` (native0x49DB700/0x5119DF0/0x4CA3250/0x4CA98F0).
- **Tests:** latest combined Unity run **307/307 passed, zero skips**; Python capture suite73/73 passed.
  Earlier probe/lifecycle and duplicate-Hip failures are documented, not counted as passes.
- **Cleanup:** the last diagnostic restored the runtime download flag and exited Play; editor state
  confirms Edit mode. The task-owned live-id0 override was removed. No saved scene/config change,
  assistant commit or push. Earlier editor-cleanup blockers below are historical, not current.

## 2026-11-03 — RGBA, capsule geometry, fog exponent and native DOF bypass

- **Official capture byte order is now verified RGBA**, using two known opaque overlay colors, then
  rechecked after game restart. Prior BGRA-swapped PNG hue/luma conclusions are invalid. The repository
  converter requires explicit channel order and rejects malformed/overwriting captures; external
  `game_mcp.py` still swaps channels and must not be trusted for PNG conversion. See
  `docs/CAPTURE_FORMAT_VERIFICATION.md` (73/73 Python tests).
- **Capsule conversion:** native endpoints use `offset2-offset` in bone space; DynamicBone total height
  must be endpoint distance + two radii. Corrected local orientation/height without changing radii.
  All 156 loaded capsules at 116.98333 s now have endpoint error <=4.77e-7 (before max 0.5881), including
  18 skirt-referenced capsules (before max 0.03331). Nine regressions pass. Three sequential 120-frame
  115–116.98333 s runs have no gaps; before/after MAE 0.1454 versus repeat noise 0.0999 does NOT establish
  removal of all clipping. Native initialized SkirtController is present on all 18 official actors but
  absent in the viewer; see `docs/CLOTHING_COLLISION_VERIFICATION.md` for provenance and remaining work.
- **Fog exponent:** re-extracted actual GlobalFog DXBC from `shader_dec.bundle`; DXBC `exp` is base two.
  Replaced HLSL `exp` with `exp2` after native density conversion (setup RVA 0x4B9F4A0; program 3
  SHA256 `09f60bde67e1b24f275c9af4e8930737f58b3b4627318bdce9644daaa00b1c8b`). New GPU suite reproduced
  seven old-shader failures; corrected full run passed 192/192. Stable paused live A/B at 118.555962 s
  changes mean luma 57.445→57.951 only; it does not fix the larger brightness deficit.
- **Missing DOF bypass:** official CameraData selects DiffusionBloom (4), not DOF, when focal size reaches
  `max(30, timeline.maxForcalSize)`. Native GetMaxForcalSize 0x493F500; live auto-disable init 0x3BABC20;
  CameraData.UpdateImageEffectParameter 0x4B756D0. The port loaded but ignored the limit. `ApplyDOF` now
  bypasses at/above the authored boundary, retaining bloom/diffusion. All 50 actual DOF keys checked:
  34 below-limit enabled, 16 at-limit bypassed. Full suite **208/208**, no skips. Clean sequential
  before/after 118–119 s has 61 frames per run and no gaps; at119 s RGB MAE7.4101, sharpness6.389→9.303.
  Film, lighting and particle appearance still differ; this is not complete blur/render parity.
- **Current clock evidence:** official natural playback captured paused119.052757 s with equal
  before/after Director/timeline readings; viewer short seek after sequential playback matches that
  reported time, with audio sample5714532/48000=119.05275. The UI-free diagnostic rectangle remains
  luma71.203 versus official121.237 before the film-path correction. The official image is non-atomic;
  particle histories/skin rendering differ. No global intensity gain was applied.
- **Brightness owner repaired:** all three official inverse/depth VignetteAdd layers are active. The
  legacy port kept only two vertical lerps at0.15 strength, dropping inverse/depth/radial/scale behavior.
  `LiveFilmLayer`/`LiveFilm.hlsl` now preserve three ordered color-vignette layers using native Add/Lerp/Mul,
  raw-depth mask, aspect/roll, reciprocal authored scale, inverse flag and clip mapping. Native
  ScreenOverlay.Render0x4BC3AC0; PostBlit subprograms129/134/139; film timing floors show frames like
 0x49EC840. **229/229 engine tests pass**, no skips. Clean61-frame118–119 s before/after has no gaps.
  Exact-clock119.052757 diagnostic UI-free luma **71.203→111.165**, reference121.237; RGB MAE
  **61.930→28.271**, without changing exposure/density/gain. Four full layer-isolation repeats are
  byte-identical. Remaining~10 luma, blink colors, particles and unsupported movie/non-vignette/inset
  film paths remain open. Details: `docs/FOG_DOF_FILM_VERIFICATION.md`.
- **Final repeat/cleanup:** final61-frame118–119 s recording completed with no validation gaps.
  At119 s corrected-repeat MAE0.06172 versus film-change43.97445; luma112.3784 repeats112.3774.
  Editor pings failed afterward. Task-created live-id0 override removed; runtime-only download setting
  restoration awaits editor access. No forced restart, saved scene/config edit, commit or push.

## 2026-11-03 — excessive blur and missing lantern/tower light

Three source-confirmed fixes, with detailed provenance and evidence in
`docs/BLUR_LIGHTING_VERIFICATION.md`:

- **DOF:** WeightedBlur's native PS loop expands X only. Vertical taps now repeat +/-1 step
  instead of expanding to +/-4; at spread 1.75/1080p, V reach is 6.5625px rather than 26.25px.
  Authored spread/scale remain unchanged. GPU impulse before/after verifies exact offsets and weights.
- **Lanterns:** BillboardController now uses camera-minus-object projected onto the object's up
  plane, matching old Windows `0x4979DC0`, with native rotation/distance gates. At t=12 the native
  orientation restores light-card contribution (246,681 changed pixels); baseline restores exactly.
  No body `_AddColor` boost or new double-sided workaround.
- **Tower UV light:** old `0x4A1AE50` field writes were paired with WRONG property names. Runtime
  `ShaderManager.GetPropertyName` confirms 68=`_AppTime`, 257/258=speed, 259/260=offset.
  Corrected the mapping; `_ColorPowerMultiply` remains authored instead of receiving elapsed time.
  Retracts the historical October claim that property 68 controlled brightness/fade-in.
- **Validation:** 172/172 Unity EditMode tests pass, zero skipped; 63 Python tests pass. Actual
  selected official cast (5 playable + 13 mobs) loaded with checked body/head/hair/tail paths.
  Sequential same-cast 102–103.98333s before/after records contain 120 frames each, no gaps or clock
  mismatches. Final three-fix 11–14.98333s run contains 240 unique 1080p frames, no gaps/mismatches.
  Evidence directories: `perframe/main_ab_nov02_{ityby4wb,360fnlg1,wmqal50p}`.
- **Limits:** these are viewer A/B and runtime-source checks, not full official visual parity.
  The raw header lacks DXGI metadata, but RGBA byte order was subsequently verified independently;
  use corrected references, not the historical BGRA-swapped PNGs. Combined DOF/bloom, focus/quality modes and
  complete intermittent-light coverage remain open.
- **Capture hygiene:** stopped AudioSource.time can report zero even when timeSamples is positioned.
  Seek assertions now validate timeSamples/clip.frequency plus Director/timeline/player frames;
  generated anonymous C# null properties use an explicit string cast. No weakened timing gate.
  Temporary live-id override removed. Editor command pings stopped again after completed recordings;
  no original-editor restart, commit or push.

## 2026-11-02 — native inset fade/state and capture validity

**Full visual parity remains unverified.** Native camera equations and outstanding routing work are
recorded in `docs/NATIVE_CAMERA_FINDINGS.md`; old/new build RVAs must not be mixed.

- **Per-inset switcher:** ported old Windows `AlterUpdate_MultiCameraSwitcher` (`0x49E9BB0`), called
  before pose evaluation (`0x49E7EE0`). Each key uses `floor(fadeTime*60)` and floored current/previous
  frames. Disabled panels finish their own fade without lingering while a sibling stays enabled;
  aggregate enable uses resulting active flags. Completed cameras detach but retain RTs for reuse.
  The native positive-opacity draw gate (`MultiCameraComposite.AfterRenderingCallback`, `0x49A6440`)
  is applied before either divider pass. Single-mode full-frame capture, MultiCameraNo routing,
  cull/layer/target-format differences are explicitly NOT completed by this patch.
- **Capture tools:** same-call seek/render and historical-best-time substitution removed. Port
  diagnostics pin Director/timeline/scene, move and assert audio, wait for evaluated/later player frames,
  and render separately. Official diagnostics use the authoritative static `get_Instance` and immediate
  clock samples around screenshot, rejecting missed/frozen/changed clocks. Neither is an every-frame
  certificate. `load_and_capture.py` no longer deletes roster objects or freezes loading.
- **Invalid evidence:** `ab_nov01/port_*.png` used OnTimelineUpdate then immediate render, omitting
  AlterLateUpdate where camera, formation and lighting evaluate. Those images cannot measure fidelity;
  the retained split-screen at requested 24s/56s was not proof of a playback camera bug.
- **Official runtime:** verified song getter 1083, authoritative Director and correctly converted
  LiveTimeController; pause/resume works. Paused screenshot/readbacks at 102.963486s are saved as
  `ab_nov01/game_verified_pause_nov02.{png,json}`. No matched port pair or atomic frame sequence.
  Earlier faulting heap match was not a second live, and the manually misconverted controller pointer
  did not establish a resume. `game_shot.py probe` now verifies the current singleton successfully.
  Later current-runtime build-info inspection saved `official-selected-cast.json`: five playable
  characters plus thirteen mob dancers, not recommendations; slot 3 uses dress 52. All eighteen
  observed height ratios agree with native `h/158` and `(h-127)/55` within 6e-8. The strict resolver
  currently rejects mob snapshots, so an identical selected-cast A/B is still blocked.
- **Validation:** current runtime compiles without errors; 62/62 Python tool/verifier tests pass.
  **16/16 isolated Unity EditMode regressions pass**, including actual dispatcher/camera/RT detach,
  sibling retention and target reuse. Runtime and test-source hashes match the workspace compile.
  Evidence: `perframe/multicam_nov02_kzwgi5lw/unity-editmode-r5-results.xml` (earlier isolated runs
  failed dependency/reference setup or used a worker-thread runner; logs retained, not counted as passes).
  This is not an actual live-scene A/B or a rerun of the whole project test suite.
  **Later playback validation:** isolated real-scene captures produced 180/180 consecutive 1080p
  frames for corrected, enable-only baseline, and corrected repeat runs (12.000–14.983334s; no clock
  mismatches/gaps). At 13.333s stale-panel removal changes 39.08% of pixels (MAE 41.0614); repeated
  corrected-run MAE at that time is 0.010760. Panel 0 detaches at 13.133333; both detach at 14.466666.
  Source runtime remains byte-identical in corrected runs. These are recommendation-cast **viewer A/B**,
  not official parity. Evidence: `perframe/live_nov02_ugdys_hb/{before,after,repeat,paired-before-after.json,repeat-noise.json}`.
  Main editor commands currently fail `ping not answered`; no force-close/restart,
  live-scene overwrite, commit or push was performed.

## 2026-10-31 — source audit and validation reset

**The goal of no visible difference has NOT been achieved.** The historical sections below contain
superseded interpretations; use this section and `docs/LIVE_FIDELITY_STATUS.md` for current evidence.

- **Bloom/diffusion:** corrected the native texture roles (`t1=_RgbTex` diffusion, `t2=_Bloom` bloom),
  per-tap bloom extraction, horizontal intensity gain, unthresholded diffusion blur, and final
  `DiffusionThreshold` gate. `BloomDofWeight` and `BloomBlendMode` now drive their actual uniforms.
  Native Windows RVAs `0x4B932E0`, `0x4B96290`; shader-bundle SHA and byte-matched pass provenance are
  in `LiveBloom.shader` / `LiveBloomRenderFeature.cs`. This is the non-DOF base-quarter-resolution
  path, not all quality/DOF variants. Legacy PostFilm remains unverified.
- **Timeline:** repaired backward/multi-key seek caching. The previous `(0.64,0,-0.54)` read at
  t=13.988 was a stale future key, not a teleport fix. Height correction uses **character height**,
  never `Position.y`; both offset vectors interpolate. The f778 `y=29.6` key has the correction flag
  disabled and is retained. The inset camera is independently placed above that actor.
- **Inset panels:** real failure found and fixed: URP post-processing swaps the camera color target;
  the compositor used its stale setup-time handle. It now resolves the target during Execute.
  Consecutive 1920×1080 captures show the right panel at t=12.750 and two panels at t=12.983.
  The left panel's face framing is still wrong. Wrapper ownership was also corrected after the
  editor logged disposal destroying textures still assigned to inset cameras; that later cleanup
  change is compiled offline but awaits another editor run.
- **Crowd:** the actual music-score CSV supplies timing, BPM and pattern IDs. For 1083 its six rows
  choose pattern IDs `[0,0,0,1,0,1]`, BPM 0/165/160/165/165/165. Ordinary transition phase, Stop/Pause,
  authored positive frame count and non-readable GPU meshes are handled without a synthetic palette.
  `MobControlKeys` and `CyalumeControlKeys` are **TRS tracks**, not the choreography CSV. Both now
  deserialize and dispatch separate 11-entry `_MobGroupMatrix` / `_CyalumeGroupMatrix` arrays.
  In-engine both tracks load (two groups each) and group 2 matrices agree at t=12.983.
- **Reference cast:** added validated raw master-data roster queries and a strict resolver. Dress
  31/32 maps through body type 11 (`0011_00_00` / `0011_01_00`), not `bdy0031`. Debug auto-load no
  longer silently repeats four characters or substitutes uniforms. This integration is compiled
  offline; live asset availability and exact official user-selected cast remain unverified.
- **Captures:** strict JSON-RPC/SSE handling, exception-safe camera restoration, matching HDR/LDR
  targets, inset refresh, consecutive-frame manifests and a comparison tool were added. Recorded
  120 frames t=12.000–13.983, then 60-frame 1080p before/after inset captures. No skipped Unity
  frames; time/timeline readbacks agree. These are port recordings, **not** official parity proof.
- **Tests:** 86/86 Unity EditMode tests passed before the last roster/ownership integration;
  38/38 additional roster tests passed offline, plus 35/35 Python verifier tests after review hardened
  the incomplete-run/mask/provenance gates. Full updated runtime compiles with Unity's bundled compiler.
  Latest recorder cleanup/output encoding and inset ownership changes await an editor run.
  Tests do not establish perceptual parity.

### Retractions affecting older entries

- `object_001` is a healthy authored visible mesh. The claim that it contributes zero pixels at
  every beat came from a same-call seek sweep with stale state and is discarded; its green report
  is not conclusively diagnosed. Empty CPU UV arrays on non-readable meshes are not missing GPU UVs.
- `Cull Off` is a port deviation from the game's `Cull Back`, not proof of faithful geometry.
  Disabling culling does not render every triangle twice. No halving/opacity fudge was introduced.
- The t=12.751 flat-pink captures and their +25-luma conclusions were contaminated by invalid
  framing, stale key caches, and forced HDR targets. Do not use them to select shader parameters.
- “No tonemapping because no matching shader was extracted” is not proof. Current official
  **menu** asset was re-read via `UniversalRenderPipeline.get_asset`: HDR=false, MSAA=1,
  renderScale=1, grading mode=0. Official live camera/final-grade behavior still needs validation.
- The earlier 90-second wall-clock explanation is not established by `Director.Update`; current
  source exits at song end/Escape. Record actual clock/scene state instead of assuming a timeout.

## Historical notes — superseded where contradicted above

## ✅ 2026-10-25 (later pass) — wash housings, cyalume, chara teleport, blur/bloom

### 1. Wash housings were solid green — invented `_AddColor` drive REMOVED
The port routed any non-LightBlink material declaring `_AddColor` but not `_MulColor0` (the
`Gallop/3D/Live/Stage/Default` stage shader) to `_AddColor`, then drove it with
`palette × BulbSteadyGlow(1.3)`. Measured live: `_AddColor = (0.454, 1.300, 0.229, 1.300)` — the wash
group's green palette × 1.3.

The decoded game controller (`Lighting/BlinkLightController.cs` Update pass 2, lines 407-442) writes
**only** `_MulColor0` / `_BlinkLightColor` (+ `_AppTime` for beam lights). No `_AddColor`, no steady-body
branch, no gain. `_AddColor` is authored `(0,0,0)` on every `Stage/Default` material and driven by no
channel (`SHADER_FINDINGS.md:216-222`). The game also excludes these bodies at Initialize (name must
match `lightNNN_` **and** the object must carry a `Light` component).

Removed the routing, the `ColorIndex < 0` steady write, `BulbSteadyGlow`, and `IdAddColor`.
**Verified:** all wash housings now report `_AddColor = RGBA(0,0,0,0)`; the wide shot shows warm lanterns
and violet beams with no green fixtures.

⚠️ **Retraction:** an earlier note claimed `object_001`'s mesh was corrupt (collapsed UVs, black vertex
colours). That was a **decode artifact** — reading Unity's packed half2 UV0 / UNorm8x4 colour as float32.
Bundle decode proves the mesh is healthy (UV0 u 0.251–0.999, v 0.002–0.960, 8541/9725 verts white) and
it contributes 0 pixels at every beat. It was never the green object.

### 2. Cyalume sticks cut off / "teleporting" — three decoding errors fixed
1. `frameCount` was a hardcoded **32**. The atlas `tex_live_cyalume_m1083_000` is **1024×1024 = 16
   strips of 1024×64**; the prefab's `_animationFrameCount` is **16**; the mesh UV0 v-span is exactly
   **1/16**. With `/32` the window was half a frame tall and straddled two strips → the horizontal cut.
2. The offset sign was inverted: the game writes `1 − frame/N` (decoded `UpdateAnimation`, RVA
   `0x4A6D780`); the port wrote `frame/N`.
3. The rate was wrong: the game uses `(ChoreographyTime − lastAnimTime) * 60 / 40 * speed * N` =
   **1.5 × N frames/s**; the port used `t * 30`.

Now reads `_animationFrameCount`, writes `1 − frame/N`, and uses the 60/40 rate.
**Verified:** `frameCount=16`, `y_offset=0.875` at t≈143 (= 1 − 2/16, correct direction).

**Still open:** `CyalumeControlKeys` (`StartTime`/`PlaySpeed`/`PlayBpm`) is not deserialized, so the rate
is uniform across the song rather than following the authored per-section pattern changes.

### 3. Chara "teleport" to y 29.6 — local/world mix on a reparent
The authored formation key at **frame 778 has `Position = (0, 29.6, 0)`**. The port wrote it with
`localPosition` after a `SetParent(parent)` that defaults to `worldPositionStays: true`. The game never
reparents the root — it stores the parent transform and uses it only as a matrix, then writes **world**
position (`AlterUpdate_FormationOffset`, RVA `0x49DC850` → `Transform::set_position_Injected`).

Now: `SetParent(parent, false)`, write `transform.position`, and the decoded `isEnabledOffset` height
remap is implemented (threshold 158.0, `× 0.03125` above / `/ −28.0` below, scaled by the key's
`offsetMaxPosition` / `offsetMinPosition`) — it had been declared but never read.
**Verified:** at t=13.988 the character sits at `(0.64, 0.00, −0.54)`, exactly its resolved key.

### 4. Blur/bloom too strong — config overrode the decoded single blur pass
A/B at 1920×1080 (toggling each layer at t=12.751):

| variant | mean luma | p50 | p95 | sharpness |
|---|---|---|---|---|
| full | 209.90 | 215.10 | 216.24 | 0.519 |
| bloom off | 209.90 | 215.10 | 216.24 | 0.519 |
| diffusion off | 184.59 | 187.92 | 189.42 | 0.829 |
| both off | 184.59 | 187.92 | 189.42 | 0.829 |

**Bloom contributes exactly zero** at that beat (frame peaks ~0.78 linear, below the authored 0.8 gate) —
`full` and `bloom off` are byte-identical. **Diffusion is 100%**: +25.3 mean luma, +27 at *both* p50 and
p95 (a flat veil, not a glow), −37% sharpness, cyan-white shift.

Cause: `live_bloom_config.json` set `"iterations": 2`, overriding the C# default (1) and the decoded
truth — the game runs **one** H+V gaussian pair per layer (`POST_SHADER_HANDOFF.md:33-35`). Fixed to 1;
verified `Iterations=1` after a live reload.

**Caveat:** t=12.751's camera sits inside bright stage geometry, so its absolute levels are not a valid
reference comparison — only the layer A/B is meaningful. See the open item in `not_working.md` for the
remaining diffusion-veil question at valid beats.

### 5. Multicam "2 panels missing" at t=12.751 — NOT a bug
The authored data enables only group 0 at frames 714–787 (maskType Right); group 1's first enabled key is
frame 778. One panel is correct at that instant. Real remaining gaps: `fadeTime` is ignored (`fadeValue`
hardcoded 1.0) and `multiCameraLayerKeys` is dropped — both tracked, not fixed in this pass.


## ✅ 2026-10-25 — opaque washlight fixed + pipeline config aligned to the game

### 1. The wash beams were fully opaque because `pattern == None` dropped the power factor
Decoded from `BlinkLightController.Update` (RVA `0x497C7C0`), which has two colour paths:
- `pattern != None` → `ScaleRGB/ScaleRGBA(palette, colorPower)` (port already did this)
- `pattern == None` → **`_currentColorArray[i] = ScaleRGB(_color0Array[i], colorPower);`**

The port's None branch wrote the palette RAW and `continue`d. The 1083 wash group
(`pfb_env_live10129_blinklight_wash_a_000`) is authored `pattern = None` on most of its 38 keys with
`powerArray = [0,0,0,1]` (off) or `[0.5,0.5,0.5,1]` (half). Dropping the power made all 24 additive
`*_billboard` beam cards render at the FULL palette tint (green `(0.349,1.0,0.176)`, pink, blue);
additive accumulation of 24 cards at full tint saturates R+G to 1.0 while B lags → **the solid gold
column**. The authored "semi-transparent" look IS the 0.5 power — not an alpha blend.

Also restored: the game's last per-cell statement `_currentColorArray[i].w = 0f;` (alpha cleared on
every path; the port preserved it — inert under `Blend One One` but now faithful).

**Verified in-engine:** t=24 (power 0) → beam `_BlinkLightColor = RGBA(0,0,0,0)`, matching the game's
live read (`_currentPower=[0,0,0]`, `_currentColorArray=(0,0,0,0)` at t=24.36 s); t=33.30 (power 0.5)
→ `RGBA(0.478,0.305,0,0)` = palette × 0.5. The 13 non-wash groups keep their authored powers
(lanterns 0.5/0.3, LEDs 1.0/1.5/2.0) — the multiply is a no-op where power == 1.

**Deliberately unchanged:** beams stay `Blend One One` + `Cull Off`. The game's `LightBlink` pass is
additive (`srcBlend=1, dstBlend=1`) and its soft edge is an RGB gradient in the stage atlas
(189→5 across the beam width), not alpha. `Cull Off` is the documented single-sided-camera fix.

### 2. Pipeline config now matches the game (read live via the desktop bridge)
| setting | game | port before | port now |
|---|---|---|---|
| `supportsHDR` | 0 | 1 | **0** |
| `msaaSampleCount` | 1 | 4 | **1** |
| `activeColorSpace` | Gamma | Gamma | Gamma (already correct) |
| URP `Tonemapping` | none | Neutral | **removed** |

The game has **no tonemapper**: it runs a custom `GallopRenderer` + `PostImageEffectFeature` with 27
explicit passes (`decoded_windows/RenderPipeline/PostImageEffectFeature.cs`), and there is no
ACES/Neutral/Filmic shader family anywhere in `_dump_oct/shaders/asm/`. URP's Neutral curve maps pure
white to 208 — which matched the port's measured p95 ceiling of 206 against the reference's 254.

⚠️ The per-beat brightness A/B numbers gathered while making this change are NOT trustworthy (the
live self-terminates after ~90 s wall-clock and several sweeps left statics modified). The changes
above rest on the decoded/live-read CONFIGURATION divergence. A clean per-beat re-measurement is
still owed — tracked in `not_working.md`.


## 🔄 REFRESHED 2026-10-03 — the game was re-dumped; read this first
- **The old reference paths are DEAD.** `D:\coding-essentials\project\Il2cppDumperUmamusume\` no longer exists
  (the `decoded/` Android tree and `extracted_1083/` are gone). The toolchain now lives at
  **`D:\il2cppdumper\`** (`WindowsApp\decoded_windows\` = the 2112-file reconstruction, `_dump_oct\` = the
  fresh dump + reports).
- **The previous dump was a DIFFERENT BUILD.** It reported metadata **v29**; the current Steam JP build is
  **v31**. `D:\il2cppdumper\WindowsApp\dump_windows.cs` and `GameAssembly_dump.dll` are stale — any
  type/offset conclusion from them must be re-checked against the fresh dump.
- **Fresh, complete dump (use this):**
  - `D:\il2cppdumper\_dump_oct\artifacts\dump.cs` — **55,516 types**, 2.26M lines, 0 dump errors.
  - `D:\il2cppdumper\_dump_oct\artifacts\global-metadata.dat` — 46.7 MB, v31.
  - `D:\il2cppdumper\_dump_oct\stringliterals.json` — 51,235 authentic string literals (path formats).
- **Live-stage protocol + channel enum + music_id→stage map:** `D:\il2cppdumper\LIVE_STAGE_PROTOCOL.md`.
  Key correction: the channel enum `LiveTimelineKeyDataType` now has **120** values (was 117) — adds
  `ScreenCapture (117)`, `TailMotion (118)`, `Comment (100)`.
- **All-live test sweep + YouTube A/B:** `D:\il2cppdumper\_dump_oct\LIVE_TEST_REPORT.md`
  (**61/62 live shows load**; the only failure is `3180`, whose `.cutt` bundle isn't shipped).
- **How to re-dump:** install **FunnyHoney** as `UmamusumePrettyDerby_Jpn.exe` *and* Hachimi as
  `cri_mana_vpx.dll` (both required — without FunnyHoney the game exits on launch once a DLL is swapped in),
  then the auto-dump build of `Il2CppBrowserDLL` (`D:\il2cppdumper\_autodump`) writes metadata +
  GameAssembly to `%USERPROFILE%`. Run `Il2CppDumper v6.7.46` with **`ForceVersion = 31`**.
- **Testing lives headlessly:** `UmaViewerMain.DebugLiveIdPath` (added this session) reads a music id from
  `%TEMP%\umaviewer_liveid.txt`, so Play-mode cycling can drive any live without a code edit + domain reload.
  Harness scripts: `D:\il2cppdumper\_dump_oct\tools\` (`sweep.py`, `retry.py`, `capture2.py`).
- **Measured remaining gap (1083 vs the official Live Theater capture):** UmaViewer is consistently
  **darker (−10 to −61 luma) and less saturated** in wides and the finale, while peak white matches. So it is
  still the **bloom/grade exposure** item, not a missing protocol/channel/asset. Reference:
  `D:\il2cppdumper\_dump_oct\ref\ref1083_1080p60.mp4` (1080p60, content starts frame 28), pairs in `cmp\`.

## ⛔ WORKFLOW RULES (user-set, non-negotiable)
- **NEVER `git add` / `git commit` unless the user explicitly tells you to.** Do the edits, leave them
  uncommitted, and let the user stage/commit on their own schedule. (User instruction 2026-06-21.)
- **Editing `.shader` files does NOT trigger a C# domain reload** — only a shader recompile, so the running
  live SURVIVES a shader-only `refresh`. Use this to iterate on shaders without losing the live. (C# edits DO
  reload the domain and drop the live + MCP bridge for ~2 min.)
- **Shader `Pass` blocks must put each `#pragma` on its OWN line** — the compact one-line
  `Pass { … HLSLPROGRAM #pragma … ENDHLSL }` form silently fails to compile the passes → "invalid pass index".

Context for the live-stage 1:1 fidelity pass. Authentic values + provenance (decrypted game assets +
il2cpp) live in two trees:
- **CANONICAL reconstruction (use first):** `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\`
  — Windows/Steam build matching our binary; ~1321 fully `[decompiled]` bodies across 13 folders, plus
  `_assets\SHADERS.md` / `MATERIALS.md` manifests and per-folder `NEEDS.md` backlogs. Translate its bodies
  into UmaViewer (adapting to UmaViewer's own base-class layout — they are reference, not drop-in).
  **Shader disassembly:** `_assets\shaders_disasm\*.dxasm.txt` (+ `INDEX.md`) — the 26 in-use live10129
  stage/cyalume/chara/prop/effect/post shaders decompiled to DXBC (DX11) per-instruction assembly via
  `d3dcompiler D3DDisassemble` (UmaViewer already renders with these real compiled shaders — 0 fallbacks
  in-engine, so the look comes from the lighting/post feeding them, not the shader code). cbuffer indices
  map to each shader's `.shaderlab` Properties in order. Confirmed `LightAdd1_UVAlphaMask` = offset+speed·t
  (validates the UVScroll port); confirmed confetti `TransparentEnvMapNoColor` colour = vertexColor ×
  `_MainTex` × `_Color` + small env sheen → **white confetti is a particle START-COLOUR fix in
  `LiveEffectController`, NOT an env-map problem** (corrects the stale gap-doc assumption).
- **Song-1083 visual spec + per-song numbers (Android tree):** `D:\coding-essentials\project\Il2cppDumperUmamusume\decoded\`
  — `Live1083_VisualGaps\`, `DOME_EXTRACTION_1083.md`, `LIVE_POST_AMBIENT_BODIES.md`, `LIVE_BLOOM_PORT.md`,
  `BULB_GLOW_FIX.md`. Offsets differ from Windows; cross-check against `decoded_windows`.

## What changed
### 2026-10-11 (raw chain + ring + gag regression fix) — unpushed-at-time-of-writing items
1. **Bloom/diffusion blur geometry decoded** (`18fdcfe`): the game's tap step is `0.5 × BlurSize`
   **half-res** texels = `BlurSize` full-res px = **`0.25 × BlurSize` quarter-res texels** (the port's RT);
   the old `BlurSize` qtex step × 2 ping-pong iterations was ~8x the game's extent (±96 px vs ±12 px) —
   the "soo blurry" wash. `Iterations` 2→1 (the game runs one H+V pair, HANDOFF.md:33-35). Verified: 3
   identical rechecks, neons defined like the game.
2. **Floor-ring UV time base** (this commit): the authored `uvScrollLight` keys (read live: 9 keys,
   `colorPower` 0/1 step-holds, `scrollSpeedX` −1/−0.8, `mulColor0` white) + the decoded LightContainer
   semantics pin the offset to the **KEY-RELATIVE progress time**, not absolute song time. The port's
   absolute-time base drifted with wall-clock/seek history and cycled the ring blue↔yellow between
   sessions. Now `_UVScrollOffsetX` at t=10.73 = **−2.11** (= −1 × (643.8−517)/60, authored-exact) and
   deterministic.
3. **RAW composite chain** (this commit, "no calibration, pull straight from game"): the layers enter
   program 3 RAW — `r2 = t1` / `r0 = t2` have no scale. The `_Intensity×_BloomScale` (0.9) and
   `_DiffScale` (0.04) multipliers and the `BloomHdrFloor=1.0` prefilter clamp were reconstruction fudges
   from the over-blur era; RETIRED (multiplier 1, prefilter = authored 0.85 on the HDR buffer). The
   game's magnitudes come from its HDR bright-pass and the port's emissives are HDR too (blink LEDs 4.0).
4. **Face-gag regression fixed** (this commit): moving the face-gag marks to the post overlay broke them
   — their `TransparentDistortionCD` shader is a SCREEN-DISTORTION effect that grabs the frame; after
   post it sampled stale/garbage → "no eyes, broken swirl, off colours". `IsPostFxEffect` now matches
   ONLY `emoji` (plain alpha quads, safe after post); `attack`/`piyo` are back in the normal pass where
   the distortion grabs correctly. `wash_b` blink group: its stage root does not exist in the port's env
   bundle (content gap — the wash renders as static geometry) — documented, not name-matchable.

### 2026-10-11 (latest) — bloom composite gate decoded as NOT the threshold; halos restored
"lantern looks better in-game": measured in-engine — fog toggle = zero-pixel no-op; BloomScale
0.09→0.6 = byte-identical frames. Both traced to the composite gate `max(screenForm − T, 0)` with
**T = the bloom threshold (0.8)**: a max-gate can never add light below T, yet the game halos ~0.4-luma
lanterns over dark sky. cb0[151].w is therefore NOT the bloom threshold (cb0[151].xyz comes from the DOF
param block per Hex-Rays). New `GateThreshold = 0` static feeds the composite; prefilter keeps 0.85.
Verified: bulb/neon halos present, r=25 halo 114 vs the game's 121. The old "+53 luma → T=Threshold"
2026-10-08 fix came from the invalidated session and is retracted. Remaining (open, `not_working.md`):
lantern CORE brightness (port 0.75 vs game ≥1.0 — stage-light emissive gap, not bloom), fog toggle inert
on live frames, and the user-reported +20 luma (not reproducible on the current build at the same beat:
74.4 vs the game's 72.5 — suspect stale statics in their session).

### 2026-10-11 — the REAL DOF blur decoded: Gallop/ImageEffects/WeightedBlur (game-accurate now)
The "blur too blurry vs reference" report (bg towers: ref 29.7 vs port 12.4 lapvar) was answered by
finding the shader the 1083 DOF path ACTUALLY runs: `BlurBltMixed` draws with the material at pass+0x118
= `_weightedBlurMaterial` → **`Gallop/ImageEffects/WeightedBlur`**, a family the first extraction missed
(SerializedPass stub error). Re-extracted from `shader_dec.bundle` (LZ4 blocks, carve DXBC) into
`_dump_oct/shaders/asm_dof34/` and decoded: **7 taps at 0, ±1, ±2.5, ±4 step — uniform spatial weights,
each sample premultiplied by its own CoC; avg = Σ(coc·rgb)/Σ(coc); out.rgb = lerp(center, avg, centerCoc);
H pass preserves alpha, V pass zeroes it** (steps unchanged: H=spread/aspect/512, V=spread/288 UV).
`LiveDof.shader` now implements exactly that (downsample averages the CoC; level buffers are
R16G16B16A16 — no-alpha B10G11R11 was another silent killer); `BlurRadiusScale` is back to **1.0**
(the earlier 0.5 calibration is superseded — the extent was never wrong, the kernel was). Also new: a
5-tap variant `SeparableWeightedBlurDof34` (weights 1/1.25/1.5) was extracted — it belongs to the OLD DOF
path, not 1083. Visual re-check on agent side is blocked by the seek/camera non-determinism now documented
in `not_working.md` (seeked frames land the camera inside stage meshes; verify during natural playback).

### 2026-10-11 — gag overlays (emoji + face marks) via a post-DOF overlay pass
**"fix see thru, and emojis got blurred like bg"**: both symptoms had one cause — the gag sprites
(emoji discs, the eye/ear/namida face marks) are transparent quads rendered in the normal forward pass,
so LiveDof's CoC pass sampled the depth BEHIND them (→ blurred with the bg) and queue order, not depth,
let the marks draw over the hands (→ "see thru"). The game draws its overlay work after its post chain
(ScreenOverlayRender sits inside DofDiffusionBloomOverlayPass after the composite); `ref/r_0104.png`
shows emojis crisp over a defocused bg. New `LivePostFxRenderFeature` draws the `emoji`/`attack`/`piyo`
effects explicitly at `AfterRenderingPostProcessing` (registered renderers, layer `LivePostFx`=29,
stripped from every camera mask path so nothing double-draws). Verified at t=104.149: emojis sharp,
eyes occluded by the hands, matching the reference. Pitfalls recorded in `not_working.md`: TagManager
edits on disk don't refresh the running editor (set layers via SerializedObject); `rendererFeatures`
is read-only in URP 14 (append via SerializedObject).

### 2026-10-09 (latest) — HANDOFF: DOF blur still NOT verified against the reference
**Read `not_working.md` §"HANDOFF 2026-10-09 (latest)" first.** Summary: three more DOF defects were found
and fixed after the entry below (CoC alpha channel missing in the B10G11R11 target; CoC depth space is
d/far not far/d; blur extent now taken from the decoded `BlurBltMixed` UV step instead of the undecoded
`maxCoC/2`). **The "measured t=138.04, sharpness 205.6 vs 201.9" claim in the entry below is RETRACTED:
those screenshots were of the menu scene, not the live.** The only verified facts are the CoC readbacks
at t=10.353 (95.7% of pixels were 1.0) and t=41.481 (62.8% sharp / 29.8% fully blurred after the fixes).
The final visual match has not been demonstrated; the open items and measurement traps are listed in
`not_working.md`.

### 2026-10-09 (session this turn) — DOF: the sparse-tap LATTICE, the full-frame blur, and the DebugOverlay crash
Three separate defects, all reproduced in-engine first, all fixed against decoded provenance.

**1. The bright-dot LATTICE across the whole frame (reported artifact; reproduced at MaxCoC=630).**
The blur took its taps at `step = maxCoC / (4 × iterations)` — at the authored 1.75 spread that is a
**26-texel stride** on the 640×360 working buffer. Nine taps 26 texels apart do not blur a 26-texel
neighbourhood; they subsample nine isolated points, so the kernel *passes* the signal at the stride
frequency. That is the lattice, and it is the one failure a blur kernel must not have.
Decoded the real structure: `PrepareDofParam` (RVA 0x4B98C40) writes uniform slot 181 as
`{1/width, 1/height}` — i.e. `cb0[150]` is the **source texel size**, so the game's
`mul r0.xz, cb0[150].xxxx, l(1,0,2,0)` places taps at **±1..±4 texels**. The kernel is NARROW; the radius
comes from running it on successively downsampled levels (`BlurBltDisc`, RVA 0x4B92380, opens by fetching
the `>>1` render target). Rewrote `LiveDof.shader` + `LiveDofRenderFeature` as that per-level chain:
accumulated support `= 4 · step · (2^levels − 1)`, so `step = radius / (4·(2^levels−1))`. At the authored
spread that is **1.25 texels at 6 levels** — dense taps AND the full 315 px radius (verified live:
`levels=6 step=1.25tex reach=315px (want 315px)`). The earlier `/(4·levels)` form was also wrong by a
factor `2^levels/(2^levels−1)` and applied at too few levels (`baseStep=19.69tex` at 4 levels — still a comb).

**2. Full-frame blur (every pixel 100% blurred; the CoC debug view was SOLID WHITE).**
DXBC program 3 is `inv = 1/Linear01Depth` (= `far/d`, a **reciprocal in normalised space**), then
`coc = saturate((inv − planeZ)·scale)`. The port computed this in **metres** (`LinearEyeDepth`, planeZ in
metres) — dimensionally meaningless, and since `inv` runs 1..1125 while a metre-valued `planeZ` was ~28,
`(inv − planeZ)` came out POSITIVE for every pixel, saturating coc to 1.0 **everywhere**. Now all three
terms stay in the shader's own reciprocal space:
`invF = far/focus`; `planeZ = invF + forcalSize·0.5/far` (PrepareDofParam `v30 = forcal·0.5/v11 + v12`);
`scale = 1/(invF·smoothness)` (`v25 = focalDist01·param[64]; 1/v25`). Verified: the CoC map is now a real
depth gradient (black/sharp at the near character → white at the far stage) instead of a white field.

**3. `TargetException: Non-static field requires a target` at `DebugOverlay.cs:151` (every frame).**
`OnUpdatePostEffectDOF` is an **instance** event; the code called `tcField.GetValue(null)`. Now the
overlay resolves the live `LiveTimelineControl` instance and passes it, wrapped in try/catch (it runs
every frame, so a throw here spams the console and buries real errors).

**4. `DebugOverlay` is now READ-ONLY.** It had checkboxes + an F8 handler that set
`LiveBloomRenderFeature.DiffusionEnabled` / `GlobalFogRenderFeature.Active` / `TiltShiftRenderFeature.Active`
at runtime. That is unsafe: the feature statics are re-derived from the timeline every frame, so a toggle
either did nothing or left a stale value that silently corrupted the next measurement. All toggles removed;
F8 now only shows/hides the panel. To disable a feature, change the authored data — not this overlay.

**Measured (t=138.04, port vs the official reference sweep):** sharpness **205.6 vs 201.9** (blur now
matches); A/B with `BlurRadiusScale=0` confirms the blur is doing the work (audience silhouettes visible
without it, washed into the soft gradient with it — as in the reference). **Still open:** the port reads
~35 luma bright (147.9 vs 112.1) and warm-shifted (port G 147.8 vs ref 102.0) — the bloom/diffusion grade,
NOT the DOF. `forcalSize` is authored SIGNED (1083 carries −9.62 at frames 0..304 and −5 at 8253..8328);
it is used as authored and the ramp start stays positive because `invF` (~69) dominates the shift.

---
### 2026-10-08 (session this turn) — working resolution fix + DebugOverlay UI
**Root cause found for t=12.111 "can't see scene"**: DOF's `maxCoC` was computed against display height
(1890 px), but the game works at **640×360**, so `CalculateMaxCoc = spread × 360 = 630 px`. This made
the blur 3× too large, washing the frame unreadably soft (`STAGE 1243 vs ref 210`).

Fix (commits ea0540b, 9ce5e91): added `WorkingWidth=640`, `WorkingHeight=360` statics to
`LiveDofRenderFeature`, updated `OnCameraSetup` to use those dimensions, recalculated blur step as
`maxCoC / (4 × iterations)` (no longer quarter-resolution scaling). Result: t=12.111 now reads `STAGE
1286 → 210` (matches ref); t=56.338 remains correct (`CHAR 2184 vs ref 747`).

Also added **DebugOverlay** runtime debugging UI (script + F8 toggle, commit 8ba783a + typo fix 9ce5e91):
toggle whole overlay per-feature toggles ON/OFF check active parameters persist via PlayerPrefs. Use
it to debug DOF/bloom/fog states interactively while checking what's active and what parameters are set.

---
- **Black-frame bugs FIXED (2026-10-08) — t=55.0 now renders (was mean 3–6, ref 84)**: (1)
  `LiveTimelineControl.AlterUpdate_PostEffectBloomDiffusion` passed `diffBright=0` when the diffusion layer
  was off; the composite's colour op runs on the final frame regardless, so `c*0 → luma 0 → 0.5+K*(0-0.5)=0`
  blacked every pixel. Now identity (1.0) when off; the layer is zeroed separately (`ZeroLayer`). (2)
  `PostVigMask` used `smoothstep(1.0, 1.0, x)` — the authored offsetParam can be negative (t=55:
  `(-0.010,-0.520)`), saturating `inner` to 1.0 on both axes; a degenerate smoothstep is NaN in HLSL and
  `NaN×0 = NaN` survives every downstream multiply. Replaced with a guarded division (`SafeSmoothstep`).
  (3) `LiveBloomRenderFeature` now uses THREE material instances (bloom/diffusion/composite) — `Material.SetFloat`
  is CPU-immediate and not CommandBuffer-recorded, so one shared material made every blit read the final
  uniform state (the bloom prefilter ran with the diffusion threshold). Verified: t=55 mean 4.5 → **70.6**;
  `diffBright=1.00` now flows to the composite. Also found: `Director.isExit=true` (set by `ExitLive()`) makes
  `Update()` return immediately — timeline/camera/seek silently stop applying and captures go byte-identical;
  check that private field when captures freeze. Details + provenance in `not_working.md`.
- **GROUND TRUTH from the running game (2026-10-06)**: the desktop-injection bridge into the real game
  process (`mcp__Game__*`) is confirmed working. A live `Gallop.Live.Director` with the 1083 worksheet was
  found in-game and **every authored post-effect channel was dumped straight from the game's memory** —
  DOF (50 keys), BloomDiffusion (23), PostFilm ×3 (151/92/78), RadialBlur (14), TiltShift (8), GlobalFog (74),
  Exposure (1, disabled), ToneCurve (1, disabled), ColorCorrection (3), Fade (3). Re-runnable dump:
  `C:\Users\Lenovo\AppData\Local\Temp\mcp\dump_authored_full.py` (+ `authored_1083_full.json` /
  `authored_1083_extra.json`). **Key outcome: the port's decoded values were already correct** — the in-game
  dump matches the earlier in-engine extraction exactly (DOF k[23] f=3364 spread 0.50/forcalSize 25, tilt
  shift mode=None at 3357, bloom 0.85/10/Screen). It also **refutes a proposed "align bloom to the ctor
  defaults (0.25/0.75/1.0/Add)" change**: those are pre-timeline defaults that the first authored key
  (frame 0) overwrites with 0.85/10/3/Screen. `live_bloom_config.json` stays as-is. Field offsets and the
  method are in `not_working.md` §"GROUND TRUTH DUMPED". Also confirmed: DOF keys are step-hold
  (`interpolateType=0` everywhere in this song) and `attr=0x50000` = ENABLE_DOF|USE_LOOKAT (focalPoint
  unused); Exposure/ToneCurve disabled song-wide (neutral grade correct); fog is a bright-blue HEIGHT fog
  (0.24,0.267,1.0) @ hDens 0.04–0.05 — authored, so `FogDepthDim=1.0` is right.
- **Corrected-seek capture harness (`cap_fixed.py`)**: the old `cap_all.py`/`cap_layers.py` used the bare
  `_liveCurrentTime = t` assignment that `Director.Update` overwrites from the audio clock. The new harness
  seeks via `seek.py` (audio clock + slider + sync flag) and **asserts the readback before every render**,
  refusing to write a frame whose readback is wrong. First full 147-frame re-capture re-run with it;
  spot-check at t=56 confirms the measurement is now real (see `not_working.md` for the t=56 numbers).
- **Bloom**: faithful **TWO-LAYER** reconstruction of the game's `Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich`
  (the Diffusion+Bloom path of `DofDiffusionBloomOverlay`) — `LiveBloom.shader` + `LiveBloomRenderFeature.cs`,
  registered on `UMAUniversalRenderPipelineAsset_Renderer.asset`, enabled in `Director.SetupLivePostProcessing`,
  disabled in `ExitLive`. Live-scoped. **REWRITTEN 2026-06-23** (see the dedicated bloom section below): was a
  single-layer Screen FastBloom with the wrong 9-tap kernel + an `IntensityScale 0.35` fudge; now BLOOM (tight)
  **plus** DIFFUSION (wide soft glow, the soft-skin/atmosphere the official frames have and UmaViewer lacked),
  the game's exact 9-tap kernel, and a bounded composite. Verified instruction-by-instruction from the decoded
  DXBC + 1083's `.cutt` track (`scratchpad/step0_bloom_groundtruth.md`).
- **In progress**: lantern stage-shader lighting (R2), fireworks effect subsystem (R3).

## Hardcoded values generated by Claude — verify / tune HERE
Legend: **✅ authentic** (extracted from game data) · **🔧 tuned / implementation choice by Claude** (NOT directly
from the game — first candidates to revisit) · **⚠️ pre-existing** (was in the project before this work; flagged).

### Emoji/dark-gag WASH + "too bright" — bounded composite (FIXED the wash) + the deeper stage-darken gap (2026-06-24)
**User-reported (frame-by-frame vs `D:/ppap/frames`):** the dizzy-emoji close-up (≈f6533, official frame_6557) blows
to WHITE in UmaViewer; the game isolates the lit char on a DARK stage (official mean 0.271 / 52% shadow; ours was
mean 0.911 / hi 0.79 / 0% shadow). Root-caused in-engine, two independent causes:
1. **My own additive `scene+glow` bloom (Phase A) was washing** — the wide diffusion lifted every midtone. **FIXED:**
   reverted to the DECODED **bounded** composite `max(scene, screen(scene²·gate, saturate(glow)))` (DXBC program 3),
   reconciled for HDR (gate uses `min(scene,1)`; the `max` preserves genuine HDR source pops). Verified: the gag
   wash dropped **0.911/hi0.79 → 0.704/hi0.27** (no blowout), and HDR sources still pop (hi 0.27 at a frame WITH
   sources). See the composite section below — this SUPERSEDES the additive note.
2. **The stage doesn't DARKEN during dark sections — FIXED 2026-06-25 (BgBL ambient `× power`).** The deeper gap was
   the **BgColor1 "BgBL" (ambient) group**. **IDA-CONFIRMED mechanism** (dispatcher `AlterUpdate_BgColor1` RVA
   `0x49D1690` + consumer `UpdateBgColor1` RVA `0x49C4860`): the ambient = `key.color × key.power` (the multiplier is
   `colorPower`, sourced from `key.power` @ key+0x40 — NOT `key.scale`; verified by the exact struct-build offsets).
   The earlier CLAUDE note said `× intensity` — it's **`power`**. BgBL @f0: color `(0.915,0.676,0.531)`, power **0.32**
   → ambient `(0.293,0.216,0.170)` (≈3× dimmer than the raw colour UmaViewer was applying). **FIX:** the dispatcher
   now sets `updateInfo.colorPower = key.power` (both branches, interpolated) and the ambient path passes
   `color × colorPower` to `OnUpdateBgColorAmbient` → `StageController.SetStageAmbientColor` writes the dim `_AmbientColor`
   (the game's `_BrightColor`/153 → our `_AmbientColor`) AND derives `StageAmbientScale = saturate(lum/AmbientEmissionRef)`
   from the **dim** lum, so the emissive blink LEDs dim in dark sections too. `AmbientEmissionRef` recalibrated
   **0.7 → 0.22** (the ×power festival lum; live-tunable static) so festival keeps `StageAmbientScale≈1` (LEDs pop)
   while the gag drops. **VERIFIED in-engine:** gag f6533 `hi% 0.79→0.017` (white-blowout GONE), `mean 0.911→0.514`,
   `shadow 0→11%`, `StageAmbientScale 1.0→0.43`; festival f6953 **un-regressed** (`StageAmbientScale=1.0`, LEDs/lanterns
   pop, vibrant — `bgbl_fest_after_f6953.png`). The gag is still brighter than official (0.514 vs 0.271 — the residual
   floor/emission is a linear festival↔gag trade-off; 0.22 favours festival). **OPEN follow-up:** the CHAR bgColor1
   branch (`sub_1849C50F0`) is IDA-confirmed to ALSO `× colorPower` — the dispatcher now sets `colorPower` but the char
   consumer (`OnUpdateBgColor1`) doesn't yet apply it (chars look fine → 1083 char `power` likely ~1.0/subtle).

### Bloom composite — ARCHITECTURAL HDR PIPELINE (2026-06-24, the highlight-POP fix)
**Root cause of "no bright-source pop" (the dominant remaining gap vs `D:/ppap/frames`):** the official pops LEDs/
lanterns/eye-shine to white cores everywhere (`hi`=pixels>0.85 ≈ 0.03-0.18 per frame); UmaViewer had ~0. The blink
system already drives the sources HDR (`LedEmissionGain` 4 on LED sprites → `_BlinkLightColor` 4.0; `BulbSteadyGlow`
1.3 on globe/wash `_AddColor`), but the **`LiveBloom.shader` composite was LDR-designed and CRUSHED them before the
tonemap.** Old: `c = ScreenB(scene, saturate(glow))`. For an HDR `scene>1` that is `scene + glow·(1−scene)` with
`(1−scene)<0` → it *reduces* a 4.0 source back toward ~1.0, and `saturate(glow)` clamps the halo. So HDR sources
reached the URP tonemap (Neutral) pre-crushed and nothing popped.
**FIX (`FragComposite`) — UPDATED 2026-06-24 to the DECODED BOUNDED composite (the additive version washed close-ups):**
`sceneG=min(scene,1); sg=saturate(glow); c = max(scene, sceneG²+sg−sceneG²·sg)` — i.e. `max(scene, screen(scene²·gate,
saturate(glow)))` (DXBC program 3), reconciled for our HDR scene: the gate uses the LDR-clamped scene (the game's
normalized buffer) so glow only fills BRIGHT areas, and the final `max` preserves genuine HDR sources (scene>1 pop
through unchanged). This CANNOT wash midtones (for midtone 0.5 with no nearby source, `screen(0.25,~0)≈0.25<0.5 →
max=0.5`, unchanged) — unlike the earlier additive `scene+glow`, whose wide diffusion lifted every midtone and blew
the dizzy-gag close-up to white. **Verified: gag wash 0.911/hi0.79 → 0.704/hi0.27; HDR sources still pop (hi 0.27 at
a frame with sources at 4.0).** The 1.0 bloom bright-pass floor (`BloomHdrFloor`) gates the tight bloom to >1 sources.
Tonemap = Neutral (A/B'd: ACES darkened/crushed/over-saturated — away from the official). Magnitude via `BloomScale`/
`DiffScale`. (History: the LDR `ScreenB(scene,saturate(glow))` CRUSHED HDR sources to ~1 — hi≈0; the additive fix made
them pop but washed midtones; the bounded composite pops AND can't wash — the authentic behaviour.)
- **⚠️ CALIBRATION METHODOLOGY (these pitfalls silently corrupt in-engine A/B — learned the hard way 2026-06-24):**
  (1) **Capture into an HDR float RT (`ARGBHalf`), NEVER `ARGB32`** — rendering the live cam to a non-HDR target
  changes the URP pipeline (HDR off) → false `hi=0`. (2) **Freeze with `Time.timeScale=0`, NOT `Director._syncTime=
  false`** — the Director re-enables sync every `Update`, so `_syncTime=false` drifts the frame between MCP calls →
  every "frozen" sweep row is a DIFFERENT frame (invalid). `timeScale=0` is a true hold (verified stable). (3) Project
  is **Gamma** colorspace → the raw float capture IS display-space; compare directly to the official sRGB PNGs (no
  linear→sRGB conversion). (4) `hi`/`shadow` are **resolution-dependent** (the bloom blur is in /4-RT-texel units, so
  its screen extent scales with capture size) → always measure at **1080p** (the official's res). (5) Official
  `frame_N ≈ _currentFrame N-24`, but the +24 only lines up at SLOW sections; fast-cut sections drift to a different
  camera cut (so a single mismatched-shot metric ≠ a rendering gap — confirm composition before concluding).

### Bloom — TWO-LAYER PostDiffusionBloom_Rich reconstruction (REWRITTEN 2026-06-23)
**Root cause it fixed (user symptom "character skin/toon + overall color"):** the game's live glow is `PostDiffusionBloom_Rich`
= **two** blurred layers — a tight **BLOOM** (threshold 0.79-0.85, intensity 10, blur 3-4) **plus** a wide
**DIFFUSION** soft glow (low threshold 0.10-0.20 → catches midtones/skin, blur 1-5.1). UmaViewer had only the single
bloom → characters read harder/flatter than the soft official frames. Now both layers, the game's **exact 9-tap kernel**
(`0.204164` center / `0.180174` / `0.123832` / `0.066282` / `0.027631` — from DXBC programs 1&2, NOT the old
`0.227/0.195/...`), and the HDR-additive composite (see the ARCHITECTURAL HDR PIPELINE section above — this
SUPERSEDES the earlier `max(scene, screen(scene², saturate(glow)))` description; the shipped composite is
`scene + glow`). The old additive-screen ×intensity-10 BLEW OUT the frame; the gated 1.0-floor bloom + HDR-additive
composite + Neutral tonemap pops sources without washing.
- **Driver:** `AlterUpdate_PostEffectBloomDiffusion` (`LiveTimelineControl`) now forwards the FULL key — bloom AND
  diffusion (`diffusionThreshold/BlurSize/Bright/Saturation/Contrast`, `bloomDofWeight`) — to
  `LiveBloomRenderFeature.SetParams` (it previously DROPPED the diffusion fields). The 1083 track (23 keys) is the
  authoritative source (extracted_1083/son1083_camera.full.json); `LiveTimelineKeyPostEffectBloomDiffusionData`
  already deserialized all fields.
- **Fallback:** `StreamingAssets/live_bloom_config.json` updated to 1083's frame-0 key (0.85/10/3/Screen + diff
  0.10/5.1) — pre-first-key only; the track drives from frame 0.
| value | classification | notes |
|-------|----------------|-------|
| BLOOM threshold 0.79-0.85 / intensity 10 / blur 3-4 / blend 0=Screen / dofWeight 1 | ✅ decoded | 1083 `postEffectBloomDiffusionKeys` (per-key, animated) |
| DIFFUSION threshold 0.10-0.20 / blur 1-5.1 / bright 1.0 / sat 1.0-1.1 / contrast 1.0 | ✅ decoded | same track; the colour-op is near-identity for 1083 (so NOT the skin-tone driver — the *missing layer* was) |
| 9-tap blur kernel `0.204164/0.180174/0.123832/0.066282/0.027631` | ✅ decoded | DXBC `PostDiffusionBloom_Rich` programs 1&2 (VERTICAL/HORIZONGAUSS) |
| **`LiveBloomRenderFeature.BloomScale` 0.09 / `DiffScale` 0.04** | 🔧 reconstruction scale | maps the authentic glow magnitude onto our composite (split from the old single `GlowScale 0.06`). BloomScale is the tight-source pop (gated by the 1.0 bright-pass floor so it pops LEDs/lanterns WITHOUT lifting midtones); DiffScale is the wide soft-glow veil (low so it only shadow-fills). CALIBRATED to `D:/ppap/frames` at **1080p** (see methodology pitfalls above). Authentic RELATIVE animation preserved; these are the magnitude levers — NOT the blend. |
| **`BloomHdrFloor` 1.0** | 🔧 reconstruction — ⚠️ now SUSPECT | floors the tight-bloom bright-pass threshold so the bloom catches only HDR sources (>1). That reasoning came from the (wrong) HDR-additive composite. With the composite now decoded as subtractive-gate + screen, this floor is a candidate band-aid — re-evaluate it together with `BloomScale`/`DiffScale` in the same re-tune. |
| `IntensityScale` 1.0 | 🔧 neutralized | the old 0.35 over-bloom fudge is GONE (the gated-floor + HDR-additive composite + Neutral tonemap contains intensity 10) |
| `iterations` 2 | 🔧 tuning | separable-blur ping-pong per layer; spread mostly from blurSize |
| `blinkEmissionGain` 1.0 | ✅ authentic | HDR multiply on the driven blink colour (`BlinkLightController`); 1.0 = no lift |
| dimmer = white | ✅ | `PostDiffusionBloom_Rich` final ×`_DimmerColor` |

### Bloom shader/feature internals — `LiveBloom.shader` / `LiveBloomRenderFeature.cs`
| value | classification | notes |
|-------|----------------|-------|
| quarter-res downsample `desc.width/height / 4` (`OnCameraSetup`) | 🔧 | bloom RT resolution; game DownSample factor unconfirmed |
| bright-pass `max(c - _Threshold, 0)` (SUBTRACTIVE; `FragPrefilter`) | ✅ DECODED 2026-10-05 | Straight subtraction — no division. A scan of **every** extracted program in this shader (`_dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionBloom_Rich.*.txt`, 139 programs) finds **no div/rcp in any of them**, and the only `max` gate in the composite chain (program 3) is subtractive. The previous `max(br - T, 0)/max(br, 1e-4)` "hue-preserving" normalisation was INVENTED (documented as "compiled/unreadable"); it is not in the binary. Applied per chain (tight bloom at `BloomThreshold`, wide diffusion at the much lower `DiffusionThreshold`). |
| 4-tap box weight `0.25` (`FragPrefilter`) | 🔧 | standard box downsample |
| gaussian kernel `kW[5] = {0.204164, 0.180174, 0.123832, 0.066282, 0.027631}` (`BlurDir`) | ✅ decoded | DXBC `PostDiffusionBloom_Rich` programs 1&2 (HORIZON/VERTICALGAUSS) |
| **composite = decoded program 3** (`FragComposite`) | ✅ DECODED 2026-10-05 | Transcribed line-by-line from `PostDiffusionBloom_Rich.3.txt` (ps_4_0). See §"Bloom composite — decoded" below. The previous "HDR-additive `c = scene + glow`" and the comment claiming the game "SCREENs then LERPs by a mask with no scene² gate" were both WRONG (documented as "unreadable"): the DXBC **has** a scene² term (`c2 = c*c`) and blends the diffusion with `mad/mad`, not a screen. |
| `renderPassEvent = BeforeRenderingPostProcessing` | 🔧 | runs before URP's grade |

### Bloom composite — DECODED from DXBC (2026-10-05), replacing two wrong "unreadable" guesses
**Source:** `D:/il2cppdumper/_dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionBloom_Rich.3.txt`
(DXBC `ps_4_0`). 1083 uses draw type **4 = Diffusion + Bloom** (`DofDiffusionBloomOverlayParam._useDofDiffusionBloomType`),
so program 3 is the authentic 1083 composite. `t0` = scene, `t1` = bloom layer, `t2` = diffusion layer.

Decoded instruction stream, translated 1:1 (`r0` = working colour):

```
r0 = diff                                  ; sample_b t2
r1 = 1 - r0 * cb0[139].y                   ; mad  (139.y = diffusion blend weight)
r2 = scene                                 ; sample_b t0
r3 = 1 - r2
r0 = r0 * cb0[139].y + r2                  ; mad  -> r0 = scene*D + diff*D
r1 = 1 - r1 * r3
r1 = r1 - r0
r0 = cb0[163].w * r1 + r0                  ; mad  (163.w = bloom blend weight)
r1 = r0 * r0                               ; <<< the scene² term the old comment denied
r2 = bloom                                 ; sample_b t1
r3 = r0*r0 + r2
r1 = r3 - r2 * (r0*r0)                     ; bloom SCREENed over the diffusion result
r1 = r1 - cb0[151].w                       ; <<< subtractive bright-pass gate
r1 = max(r1, 0)
r0 = max(r0, r1)
r1 = r0 * cb0[151].x                       ; brightness
r0.w = dot(r1, luma(0.2125,0.7154,0.0721))
r0 = r0 * 151.x - r0.w
r0 = 151.y * r0 + r0.w                     ; saturation about luma
r0 = r0 - 0.5
o0 = 151.z * r0 + 0.5                      ; contrast about 0.5
o0 *= cb1[1]                               ; _DimmerColor
```

Simplified to what is implemented in `LiveBloom.shader`:

```
D = _DiffBlend;  a = diff*D;  s = scene*D + a;  b = 1 - diff*D;  c = 1 - b*(1-scene)
c = s + _BloomBlend*(c - s)                      // diffusion blended over scene (mad/mad)
c2 = c*c;  d = c2 + bloom - bloom*c2             // bloom screened over that
c = max(c, d + max(c - _Threshold, 0))           // subtractive gate
c = 0.5 + _DiffContrast * ((luma + _DiffSat*((c*_DiffBright) - luma)) - 0.5)
c *= _DimmerColor
```

**Three concrete corrections this makes to the shipped shader:**
1. The diffusion is **blended** (`mad/mad`), not screened — and the composite **does** contain a `c²` term
   (the previous comment asserted the opposite and removed the gate on that basis).
2. The bright-pass is **subtractive** `max(c - T, 0)`, applied at composite — there is no division
   anywhere in the shader (so the prefilter's `/max(br,1e-4)` normalisation was invented).
3. The colour op runs **brightness → saturation → contrast** on `c*_DiffBright`, not on `c`.

**Constant mapping** (DXBC slot → name), cross-checked against `DofDiffusionBloomOverlayParam`:

| DXBC slot | name | note |
|---|---|---|
| `cb0[139].y` | `_DiffBlend` | diffusion layer weight |
| `cb0[163].w` | `_BloomBlend` | bloom composite weight |
| `cb0[151].x` | `_DiffBright` | colour-op brightness (bloom intensity folds in here) |
| `cb0[151].y` | `_DiffSat` | saturation |
| `cb0[151].z` | `_DiffContrast` | contrast about 0.5 |
| `cb0[151].w` | `_Threshold` | subtractive bright-pass floor |
| `cb1[1]` | `_DimmerColor` | final multiply (white) |

`_BloomScale`/`_DiffScale` remain **reconstruction scales** (the decoded arithmetic is intact; only the
magnitudes are scaled, because the game's bright-pass runs over a wider HDR range than this target).

**VERIFIED IN-ENGINE (2026-10-05), order-controlled A/B** — the shader was swapped between the committed
(additive) and decoded versions with a **live reload before each variant**, alternating old/new/old/new so drift
cancels. Two reloads per variant agreed to ±0.6 luma. Measured on `CameraTimeline1` @1080p, BT.709 luma, vs the
official reference (`MEASUREMENT_1083.json` targets):

| t | committed (additive) | decoded (program 3) | note |
|---|---|---|---|
| 30 s | 69.1 → **−26.6** | 69.2 → **−26.5** | unchanged |
| 73 s | 78.0 → −0.1 | 88.1 → **+10.0** | worse (over-bright) |
| 140 s | 100.9 → −53.6 | 123.5 → **−31.0** | **improved by 22.6** |

MAE 26.8 → 22.5. So the decoded arithmetic is a **net improvement driven by the finale**, at the cost of the
mid-song frame. `BloomHdrFloor` was re-tested and is **load-bearing** (setting it to 0 over-exposes the
midtones by ~+56 luma), so the earlier "suspect band-aid" note was wrong — it is not a band-aid.

**Still open:** (a) t30/t73 remain −26/+10 off, so something else dominates those frames — most likely the
stage emission / lighting, not the bloom composite; (b) the two blend weights `cb0[139].y` / `cb0[163].w` are
**not decoded** (there is no explicit `BloomBlend`/`DiffusionBlend` field in `DofDiffusionBloomOverlayParam`);
this port passes `_BloomBlend`/`_DiffBlend` = 1.0, and the decode constrains only their *product* (= 1), so a
re-tune of these two is the next lever if the mid-song over-brightness matters.

**Open follow-up:** the previous 0.09/0.04 were calibrated for the (incorrect) additive composite; they still
perform best on the decoded one (a sweep of 0.001–1.0 was strictly worse), but the two blend weights above are
the untuned parameter.

### Pre-existing grade in `Director.SetupLivePostProcessing` (NOT generated by Claude — flagged)
| value | classification | notes |
|-------|----------------|-------|
| `ColorAdjustments` postExposure `0`, saturation `0`, colorFilter `white`; `Tonemapping` Neutral; `Vignette` smoothness `0.4` | ✅ NEUTRALIZED 2026-06-04 | Was eyeballed postExposure 0.15 / saturation +6 / warm filter (non-authentic — washed the frame). The game **disables** `ExposureParam`/`ToneCurveParam`/`ColorCorrectionParam` (`IsEnable = 0`, Saturation = 1), so the base grade is now URP-neutral; the only authentic grade is bloom + the PostFilm vignette (`ApplyPostFilm`). `_baseColorFilter` + the Monochrome lerp base were neutralized to match. |

### Transition FX (box/star/horseshoes) — TINTED navy (were solid white)
The "washed white" frames were the **transition_box / _star / _horseshoes** objects. Root cause (verified by
extracting the atlas + reading mesh UVs): each transition mesh's UVs **collapse to a single pure-white texel**
of `tex_env_live10129_000` (UV ≈ (0.997, 0.067) = RGBA 255,255,255) — they are solid shapes meant to be
**tinted** via `_MulColor0` (shader `Gallop/3D/Live/Stage/DefaultNoAmbient` = `_MainTex × _MulColor0 ×
vertexColor`). The game renders them dark NAVY (the "音がでない" starfield backdrop), but they carry **no
colour track** and only a static `RendererController`, so UmaViewer left `_MulColor0 = white` → solid white
(then bloom made it worse). Fix (`StageController.InitializeStage`): tint each transition object's instanced
`_MulColor0` — `TransitionTint (0.10,0.13,0.27)` for box/horseshoes (backdrop navy), `TransitionStarTint`
for stars. Both tunable constants at the top of StageController. (NOT a texture bug — the texture is correct;
it's the missing runtime tint. Do NOT disable these objects.) **`TransitionStarTint` RETUNED 2026-06-20 (user
#15): `(0.05,0.07,0.18)` → `(0.30,0.33,0.42)`** — the old navy was nearly the background colour so the gag
stars read as dark blobs; the game shows them as a light blue-grey (verify whiteness on replay + adjust).
**STILL OPEN from #15:** the diagonal STRIPES in the gag backdrop are missing in UmaViewer — needs in-engine
investigation of the transition meshes (which mesh carries the hatch pattern, or if a stripe object is hidden).

### Effect lifecycle (emoji float vs firework burst) — EDGE-TRIGGERED show/hide + NEXT-KEY interpolation (FIXED 2026-06-20)
Two independent bugs made the gag emojis (`eff_live_son1083_emoji_*`) misbehave; both now fixed.
**(1) Show/hide — edge-triggered (authentic).** `LiveEffectController.Drive` mirrors the decoded
`Effect.Update` (0x498F0E0): an effect EMITS exactly while the CURRENT key's PLAY bit (0x80000) is set, and is
`Stop(StopEmittingAndClear)` + `SetActive(false)` the instant the current key is non-play (rising edge → `Play()`
once; falling edge → stop). NO clusters / glide-machinery / fade-tail — those were invented and caused the
"lingers too long" + bazooka-confetti 30s leak; removed.
**(2) Float motion — interpolation must gate on the NEXT key (the actual "stuck" fix).** The emoji prefab is a
**static billboard composite**: in-engine all 6 sub-particle-systems (`face`/`eye`/`eye2`/`ear`/`ear2`/`top`)
have `startSpeed=0`, `simSpace=Local`, `maxP=1` — they pin to the emitter origin and do NOT self-propel. So
the visible float can ONLY come from the root transform = the timeline key offsets. **This corrects the stale
"emoji motion comes from the prefab particle system" assumption — it does not; the prefab is static.** The
1083 emoji ENTRY play keys carry `interpolateType=None`, while their destination keys are `Curve` (e.g. group
10 window B: k6@6386 None `(-0.47,-1.49,3.40)` → k7@6601 Curve `(1.47,0.41,3.40)`). This engine interpolates
the curKey→nextKey segment by the **NEXT key's** `interpolateType` (decoded factor fn `sub_1849F7980` reads
`a2`=nextKey's `+0x18`; `CalculateInterpolationValue` does `switch(nextKey.interpolateType)`; **every other
channel** gates on `…Data2.interpolateType != 0`). `AlterUpdate_Effect` mistakenly gated on `cd.interpolateType`
(the left/None key) → factor always 0 → SNAP → the emoji was **held at the entry key for the whole window
("stuck" ~3.6s)**. Fix = `cd` → `nd` in the `effT` gate. Verified deterministically via `CalculateInterpolationValue`
on the real keys: OLD gating held `(-0.47,-1.49,3.40)` for all of frames 6386→6600; NEW ramps t 0.00→0.99 →
position floats `(-0.47,-1.49,3.40)`→`(1.46,0.40,3.40)`. Camera-owned (`owner=Camera`) parents to the live
camera, World-owned to the stage root. NOTE: particles don't simulate in a single static `Render()`; and
`Director.instance` (used by `ResolveOwner`) can be null in a paused/seek editor state — set it before any
isolated `AlterUpdate_Effect` probe, and re-`Get<>()` on a torn-down bundle can spuriously fail (harness
artifact, not a runtime bug).

### Live sky / background — dark night clear (was washing in up-shots)
The live ran with Unity's bright **Default-Skybox** (`camera.clearFlags = Skybox`) and **no bg-dome** mesh
(`pfb_env_live_cmn_sky_cloud000` isn't loaded), so tilting the camera up filled the frame with a bright
daytime sky that the bloom washed to pale. Fix (`Director.InitializeCamera`): live cameras now
`clearFlags = SolidColor`, `backgroundColor = (0.03,0.03,0.06)` (🔧 dark night blue — tuning, not a decoded
value; the BgColor timeline can still override it). This flat colour is only a *safety backdrop behind* the
real dome (below) — it shows through the dome's open floor in steep down-shots.

### Live sky dome — VERIFIED already rendering correctly (no code change; 2026-06-05)
The night-sky DOME `pfb_env_live_cmn_sky005` **does** spawn and render the authentic baked gradient — settled
by **in-engine measurement**, not docs. It is instantiated as a child of `controller000(Clone)` via the
StageController's `_stageObjects` (a cross-bundle PPtr to the separate common-sky bundle; the controller
bundle itself contains no sky object, which is why an offline single-bundle scan looked like it was missing).
The mesh is `isReadable=False`, so CPU `mesh.colors` reads **0** — but that only blocks CPU access; the **GPU
renders the baked per-vertex gradient**. Verified by a sky-layer-only probe camera (no post): zenith samples
**(0.012, 0.016, 0.067)** = pixel-exact match to the decoded navy `#030411` (`DOME_EXTRACTION_1083.md`); the
cloud layer `pfb_env_live_cmn_sky_cloud000` also renders. So the dome was **never the problem** — the old
"flat beige" was the warm post-grade washing the dark dome in up-shots, since NEUTRALIZED (§ grade above).
Do NOT add a runtime dome-spawn / vertex-colour-injection: it's unnecessary and, with a hardcoded sky id,
would spawn a wrong second dome on non-sky005 stages. (An earlier `StageController.ApplySkyBackdrop` attempt
was written, proven redundant by the probe, and reverted.)

### R2 Lanterns — FIXED via `_AddColor` route (was NOT glowing; superseded the "no code change" claim)
The paper-lantern GLOBES (`paper_lantern_a_*`, `paper_lantern_bc` bodies) use `Gallop/3D/Live/Stage/Default`,
which DECLARES `_BlinkLightColor` but its fragment IGNORES it (only `_MainTex × _AmbientColor + _AddColor`).
`BlinkLightController.ResolveColorProperty` was picking `_BlinkLightColor` for them → a silent no-op, so the
globes stayed dark (verified in-engine 2026-06-05: `_AddColor=(0,0,0,0)`) while only the LED sprites in front
lit. Fix: `ResolveColorProperty` now routes the driven blink colour to **`_AddColor`** for non-beam lights
whose shader is NOT a LightBlink variant (`shaderName.Contains("Blink")` gate) and that expose `_AddColor` —
i.e. exactly the Default-shader globes; LED sprites/panels/kantou (LightBlink) keep `_BlinkLightColor`.
Verified: the globes now receive the animated blink colour on `_AddColor` and the lantern garland glows warm
in time with the rig — wide stage shots now match `Live1083_VisualGaps/2_stagewide_game.png`. (decoded
`Live1083_VisualGaps` #3 / `BULB_GLOW_FIX` lantern note.)
**EXTENDED 2026-06-23 (user: "paper_lantern doesn't light up" + "swing_washlight not shown"):** two follow-ups.
(1) **WASH FIXTURES were dark** — `swing_/arm_/stand_washlight_*` (under blink root `…blinklight_wash_a/b_000`)
use the same `Default` shader but their group name contains "wash" → `_isBeamLight=true` → `ResolveColorProperty`
routed them to `_MulColor0`, which `Default` LACKS → silent no-op → `_AddColor=(0,0,0,0)` (dark). Fix: the
`_AddColor` route now fires for **any** material that HAS `_AddColor` and NOT `_MulColor0` (and isn't a Blink
variant), regardless of `_isBeamLight` — so the wash fixtures get driven (authentic **green** wash colour
`(0.31,0.90,0.16)`); real `LightAdd1` beams (which HAVE `_MulColor0`) keep the beam path. (2) **TOO DIM to glow**
— `BulbSteadyGlow` raised **0.5 → 0.9**: at 0.5 the globe/wash `_AddColor` peaked ~0.5, below the bloom
bright-pass (~0.85), so they tinted but never bloomed; 0.9 pushes `color0` (peaks ~1.0) past the threshold so the
lantern garland AND green wash fixtures GLOW (the contained two-layer bloom keeps it from washing). Verified
in-engine: garland glows warm orange, green washlights now prominent (`Assets/Screenshots/lantern_wash_glow09.png`).

### Spotlight3d follow-spot beams — ENABLED as diagonal aerial beams (FIXED 2026-06-20; was the "pink sheet")
**FIXED (`_spotlight3dRender = true`).** The user pointed at the purple/magenta X-crossing aerial beams and asked
to make them 1:1. Those ARE the `spotlight3dList` rigs (the only authored beam channel — laser/wash/lightShafts/
volumeLight all empty/inert, re-confirmed by the beam-light workflow). The root cause of the "giant pink sheet"
was NOT scale: the rig mesh is actually a tall thin BEAM **(1.9 × 15 × 0.9)**, but the generic `BillboardController`
ran `LookRotation(dir, camera.up)` every LateUpdate → it **zeroed the authored z-roll** (the beam's diagonal
direction) and faced the 15u card flat at the camera = a diagonal slab. Fix (`StageController`):
`InstantiateSpotlightRig` now **disables the rig's `BillboardController`**, and `UpdateSpotlight3d` drives rotation
itself = **billboard + the authored z-roll** (`rig.rotation = camera.rotation × Euler(0,0,−rotation.z)`) when the
key's billboard bit is enabled (`IsEnabledBillboard`, i.e. NOT the 0x10000 ATTR_DISABLE_BILLBOARD), else the full
authored world rotation. Verified in-engine at f1400 (spot_test4: the 3 rolls **−53.48 / +40.82 / −39.96** render
as crossing diagonals). **Authentic data:** colour **warm (1.0, 0.612, 0.467)**, colorPower **0.25–0.72**, active
only **t≈21.7–41.7s** (f1301–2500). So the faithful beams are **SUBTLE + warm** (bloom lifts them) — NOT the bright
purple of the reference clip (that's bloom + a brighter section, or a grade; the timeline colour is the source of
truth). 🔧 `Spotlight3dIntensity = 1.0` (authentic, no boost) is a taste knob to make them more prominent if
wanted. (Below = the earlier port note.)

### Spotlight3d follow-spot beams — (original port note, superseded above)
The env `pfb_env_live_cmn_spotlight3d_controller000` carries **3 follow-spot rigs** (additive `LightAdd1`
billboards, ~11–13u, `BillboardController`-faced). They were spawned INACTIVE because, undriven, they sat at
origin with `_MulColor0=white` → the stray grey blob. Now the authentic **`spotlight3dList`** channel is
ported (`LiveTimelineKeyDataType.Spotlight3d`): new `LiveTimelineKeySpotlight3dData`/`…DataList`/group +
`Spotlight3dUpdateInfo` (`Cutt/LiveTimelineDataList/`), worksheet field `spotlight3dList`, event
`OnUpdateSpotlight3d`, grouped dispatcher `AlterUpdate_Spotlight3d`, and `StageController.UpdateSpotlight3d`
(captures the 3 rigs in `InstantiateSpotlightRig`, then per group index sets localPosition+localHeight,
localEulerAngles = the **z-roll diagonal tilt**, scale, and `_MulColor0 = color × colorPower`; `SetActive`
only when `isActive && colorPower>0`). Verified in-engine: 1083 populates **3 groups** (`1st/2nd/4th :
spotlight3d000`, 9 keys / 4 active each); at t=21.7 all 3 activate with diagonal z-rotations (−40°/−53°/+41°)
and driven warm colour `(1.0, 0.61, 0.47)` × colorPower 0.25–0.72, rendering as additive diagonal beams at
stage centre (`Assets/Screenshots/spotlight3d_front.png`). No more white blob (driven = coloured+placed, or
hidden when inactive). NOTE: the brighter **green SIDE beams** in some official frames (e.g. frame_3606) are the
**BlinkLight wash fixtures**, NOT lasers / a wash-channel / a god-ray (DECODED-corrected 2026-06-24 — see the
dedicated `### Green wash = BlinkLight wash fixtures` section below). The old "likely WashLight/laser, geometry
not loaded" guess is FALSE: `WashLightList`/`laserList`=0 AND `volumeLightKeys` (SunShafts) is `enable=0`+magenta;
the green is `blinklight_wash_a` container 0 = `(0.349,1.0,0.176)`, driving the loaded `swing_washlight_*`
fixtures (all active, layer 25, on the main cam).

### Green wash = BlinkLight wash fixtures (NOT a SunShafts god-ray) — GATE FAILED on the volumeLight plan (2026-06-24)
**The prominent diagonal GREEN wash on stage-left (official frame_3606 ≈ `_currentFrame` 3582) is the BlinkLight
wash fixtures, NOT a god-ray.** A handoff doc (`PLANNING_VOLUMELIGHT_GODRAY.md`) had specced porting the
`volumeLightKeys`/SunShafts channel as a new render feature; that premise is **DECODED-FALSE** (doc now marked
SUPERSEDED). Provenance:
- **`volumeLightKeys` (SunShafts) is OFF for 1083.** `son1083_camera.full.json`: 1 group `"SunShafts"`, **one key
  @frame 0**, `enable=0`, `color1=(1.0,0.0,0.838)` (**magenta**), power 1.89, blurRadius 0.9, komorebi 0. Decoded
  consumer `StageController.UpdateVolumeLight` (RVA `0x49CBF10`) copies the key's `enable` byte → the SunShafts
  component `IsEnable` (settings+0), gating `SunShaftsParam.get_IsValidity`. enable=0 ⇒ never renders; forced on
  it'd be magenta. So SunShafts is intentionally **NOT ported** (porting it would render nothing / wrong colour).
  (The full SunShafts algorithm is decoded in `decoded_windows/ImageEffect/SunShafts*` / `RenderPipeline/SunShaftsPass.cs`
  if ever needed for a stage that DOES enable it.)
- **The green source is the wash blink channel.** `blinklight_wash_a` `color0Array`: container **0=(0.349,1.0,0.176)
  GREEN**, 1=pink, 2=blue, 3-9=white; `powerArray[0]=0.5`. Also a `blinklight_wash_b` group. By elimination this is
  the ONLY green source (`laserList`=0, `WashLightList`=0, `lightShaftsKeysLine`=0, volumeLight off).
- **In-engine (live10129, frozen festival frame): the wash fixtures render — "washlight not shown" is NOT a gating
  bug.** All ~85 `blinklight_wash_a` objects are ACTIVE, layer **25** (inside `CameraTimeline1.cullingMask`=0xFFFFFFFF),
  renderers ON. Hierarchy per fixture: `washlight_a_{l/r}_00N → stand_/arm_/swing_washlight_*` (housings, shader
  `s/Default`, driven `_AddColor` GREEN HDR `(0.43,1.23,0.22)`) + `light00N_washlight_*_billboard` sprites (shader
  `s/LightBlink`, container N → blink colour). So the fixtures ARE active + coloured on the main cam.
- **VERIFIED in a festival wide shot (frozen f4149, fresh Unity): the wash renders correctly — "not shown" is
  STALE/resolved; NO code fix warranted.** The fixture HEADS (LED-dot `light00N_washlight_a_*` sprites + the
  `swing_washlight` housing `_AddColor` glow) render GREEN/MAGENTA with bloom on the main camera, matching the
  official's glowing wash fixtures (`Assets/Screenshots/wash_truss_baseline.png` vs `D:/ppap/frames/frame_3606`).
  The blink colours **rotate over time** (container 0 = green at frame 0, magenta/blue at f4149), so the green
  moves between fixtures — the official's frame_3606 green is just the phase where the left fixture is green.
- **The 23-unit `*_billboard` BEAM cards were SINGLE-SIDED → "visible from one side only" — FIXED 2026-06-25 (double-sided).**
  Decoded LightBlink (DXBC): `out = _MainTex(uv) × normalCorrection × _ColorPower × _BlinkLightColor × vertexColor`.
  The beam shader `Gallop/3D/Live/Stage/LightBlink` has **no `Cull` (→ default `Cull Back`, single-sided) and no
  `_Cull` property**. The beam's `BillboardController` orients its forward AWAY from the live cam (`dot(fwd,toCam)=-1`),
  so the live cam sees the **culled back face** → the beam renders from one side only (user-reported, Image #1/#2).
  **This CORRECTS the earlier "negligible by design" conclusion:** the prior f4149 "pixel-identical when the beams
  are disabled / isolated render = black" finding was the SAME single-sided culling (the beams were invisible from
  that camera regardless), NOT a vtxColor-fade brightness issue. **FIX:** a faithful double-sided variant
  `RenderPipeline/LightBlinkDoubleSided.shader` (`Hidden/Gallop/LightBlinkDoubleSided`, the decoded vert+frag with the
  ONLY change `Cull Off`, `Blend One One` additive), swapped onto ONLY the wash `*_billboard` beam material instances
  in `BlinkLightController.Setup` (narrow selector: name has "washlight"+"billboard" AND shader is LightBlink — excludes
  the LED dots, the Default-shader housings, and other LightBlink groups). **VERIFIED in-engine (fresh live, f6953):**
  24/24 beam billboards swapped (0 leaked to other groups); beams-ON-vs-OFF now changes **10.85%** of pixels (maxDelta
  1.70 additive) vs the prior **0%** (pixel-identical) — i.e. the beam now renders from the live-cam side; festival
  un-regressed. 🔧 the `Blend One One` line is the one tunable (shader-only, no reload) if a different blend is ever
  needed; ✅ everything else is decoded-1:1. Build note: `Shader.Find` resolves in the editor; add the shader to
  Graphics → Always-Included for standalone builds (the integration null-guards to a safe single-sided no-op otherwise).
- **STRICT matched-frame A/B at `_currentFrame 3582` (= official frame_3606) — VERDICT: MATCH, authentic (no fix).**
  Reached f3582 by **direct seek** (set `Director._liveCurrentTime = 3582f/60f` while `timeScale=0` + `_syncTime` is
  already true → the Update final-else applies it; the audio re-sync `Director.cs:916` only fires when
  `_syncTime==false`, so the seek holds — landed EXACTLY on `_currentFrame=3582`). **Rotation phase MATCHES the
  official:** at f3582 UmaViewer drives **GREEN wash LED sprites on the LEFT (4, X to −8.8)** + right (4), pink (4),
  plus green housings `_AddColor=(0.43,1.24,0.22)` — i.e. green is on the stage-left fixtures exactly as the official
  shows. So the blink colour-rotation TIMING is correct (no rotation-phase bug). **Caveat (methodology, not a gap):**
  f3582's *authored camera* is a character FACE CLOSE-UP cut (raw render = uniform peach skin `(1.0,0.78,0.64)`), so
  a pixel-matched same-frame camera capture is impossible — the official's festival-WIDE cut is timed differently
  (the documented fast-cut drift). The green-fixture analysis answers the A/B without needing a matching shot.
- **Live-driving GOTCHA (learned the hard way):** the **`AudioSource` keeps playing in realtime even at
  `timeScale=0`** (audio is not timeScale-gated). So if you ever set `timeScale=1` to "play forward", the next Update
  snaps `_liveCurrentTime` to the audio's current position (jumped 3500→5552 in one step). **Use DIRECT SEEK only
  (set `_liveCurrentTime` + one real tick at `timeScale=0`); never resume play to navigate.** Note also `AlterUpdate(t)`
  and a manual `Director.Update()` invoke do NOT move the camera — only a real Unity tick drives `UpdateMainCamera`.
- **Lifecycle note (live driving):** the 1083 live auto-loads via `UmaViewerUI.DebugAutoLoadLive(1083)` (18
  performers; `Builder.LoadLive` → `LiveScene` transition → `Director.Play()` at frame ~0). It plays at `timeScale=1`
  during diagnostics, so the (~82s) audio runs out and the live holds at its last frame (~f4943, a showcase/char-on-
  purple-matte section where the STAGE is culled). **Freeze (`timeScale=0`) IMMEDIATELY on director-up**, then step
  forward to a festival frame. Find the timeline by type (`Resources.FindObjectsOfTypeAll(LiveTimelineControl)`),
  NOT via `director.GetField("_liveTimelineControl")` (the Director is a subclass → GetField misses the base field).

### Blink lights ALL-SYNCED — FIXED (`LightContainer` Ascend/Descend stagger used the wrong field)
User-reported: the festival lights (`kantou_*_base`, `paper_lantern_*`, LED panels) all glowed and went black
**in perfect sync** instead of twinkling independently. Root cause found by pulling the **authentic decoded
body** (`Common/LightContainer` `SetUpdateInfo` = `sub_184987110` via `_tools/get_body.py 0x4987110`): the
per-light de-phase stagger is **`info.waitTime × index`** (Ascend) / `(containerCount−index−1) × info.waitTime`
(Descend) — it reads the BlinkLightUpdateInfo `waitTime` field (a2+68), NOT `intervalTime`. UmaViewer's
`LightContainer.SetUpdateInfo` port wrongly used `_intervalTime * _index`; 1083's blink keys set
**`intervalTime = 0`** but **`waitTime = 0.20`**, so the wrong formula produced **zero stagger → every light
pulsed together**. Fix (`Lighting/LightContainer.cs`): Ascend `_waitTime = info.waitTime * _index`, Descend
`_waitTime = info.waitTime * (containerCount-1-_index)`. Verified in-engine: kantou/lantern driven powers now
spread **0.32→1.0** across objects (was clustered 0.855→1.0) — a twinkling chase
(`Assets/Screenshots/lantern_dephased.png`). All 1083 blink groups use Ascend, waitTime 0.10–0.20, so the
chase is now visible across kantou bases, paper lanterns, LED panels, wash, logo.

### Cyalume crowd — was WHITE, now COLOURFUL (`CyalumeController3D` multi-material fix)
The penlight/cyalume audience rendered uniform WHITE (the high-angle reference shows a colourful crowd).
Root cause: `CyalumeController3D.InitializeCyalume` captured only the FIRST MeshRenderer's material into a
single `CyalumeMaterial`, so only ONE cyalume depth-layer got the colour strip — the other layer
(`cyalume_r###_front`) kept `_MainTex = null` → white (verified in-engine: front `_MainTex=null`, back
`tex_live_cyalume_m1083_000`). Fix: collect EVERY cyalume material (all sub-renderers whose shader name
contains `Cyalume` + has `_MainTex`) into a `List<Material> CyalumeMaterials`; `ApplyCyalumeColor` assigns the
per-song colour strip to ALL of them and `FixedUpdate` Y-scrolls ALL of them. Verified: both layers textured
(`withTex=2`), crowd reads as a vibrant green/orange/purple penlight field (`Assets/Screenshots/overview1.png`
white → `overview2.png` colourful).

### UVScrollLight (kantō lantern towers) — PORTED + un-hidden (was INVISIBLE)
The `.cutt` `uvScrollLightList` channel (`LiveTimelineKeyDataType.UVScrollLight = 46`) was unported AND its
target objects were hidden. The tall **kantō festival lantern towers** (`pfb_env_live10129_uv_light_a_000_*`
→ `uv_neon_kantou_l/r_001-003_billboard` + `uv_neon_a_*`, material `mtl_env_live10129_uv_light000`, shader
`Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask`) sat at x≈±12/27/42, behind the audience-facing front, and were
deactivated by `StageController`'s `name.Contains("light")` hide filter (their parent is `..._uv_light_*`).
Ported (all decoded, no literals): new `LiveTimelineKeyUVScrollLightData`/`…DataList`/group +
`UVScrollLightUpdateInfo` (`Cutt/LiveTimelineDataList/`), `UVScrollLightController` (`Lighting/`, mirrors
`BlinkLightController`: caches the instanced uv materials, per-frame writes `_MulColor0/1`, `_ColorPower`,
`_UVScrollX/Y`(speed) + `_UVScrollOffsetX/Y`(offset+speed·t) + `_AppTime`), worksheet field `uvScrollLightList`,
dispatcher `AlterUpdate_UVScrollLight` (grouped, mirrors `AlterUpdate_BlinkLight`), `StageController`
lazy-Setup routing + `TickUVScrollLights`, and a `uv_light`/`uv_neon` **un-hide special-case** in the filter
(like spotlight3d_controller). Verified in-engine: channel deserializes (1 group `mtl_env_live10129_uv_light000`,
**9 keys**), 12 uv objects un-hidden (was 0 active), controller drives **11** materials. The 9 keys keep
`mulColor`=**white** (colour is entirely from the lantern-grid texture `tex_env_live10129_uv_light_001`) and
pulse `colorPower` **0↔1** + `scrollSpeedX` **0↔−1** — so the towers light + scroll during active song
sections and dim otherwise (authentic). Captures: `Assets/Screenshots/phase1_uvscroll_pillars.png` (lit warm
lantern grids + glowing top globes) vs `baseline_p0_overview.png` (towers absent). Property names verified on
the live instanced material, not guessed.

### R3 Fireworks / effects — IMPLEMENTED (timeline effect subsystem)
The `.cutt` `effectList` now deserializes (`LiveTimelineEffectData` + `LiveTimelineKeyEffectData` +
`ParticleParam`); `LiveTimelineControl.AlterUpdate_Effect` drives `LiveEffectController` (new), which loads
`3d/effect/live/pfb_<groupName>` via `AbList[path].Get<GameObject>()`, instantiates under the Director,
positions effects by the key's `owner` (LiveCharaPosition): **Camera-owned** effects (the emoji /
syuchusen, `owner=19`) parent to the live camera and use camera-relative `offset` (z = distance in front);
**World-owned** (fireworks, `owner=18`) parent to the stage root. Scales by `offsetScale`, tints particles by
`color × colorPower`, plays on each burst key (`attribute & 0x80000`). 1083: fireworks
(`eff_live_firework_gray_02`/`_kiku_02`), bazooka, **emoji** (`eff_live_son1083_emoji_*`, camera-space crying
faces), syuchusen (focus lines), etc.
**Lifecycle (anti-stuck):** a key WITHOUT the play bit is treated as a STOP/hold → `StopEffect` (stop+clear
particles, deactivate GO) so camera-owned emojis don't persist in front of the lens; and each burst forces
`ParticleSystem.main.loop = false` (one-shot) so an effect whose last key is a play key still fades instead
of looping forever. Re-triggers cleanly on the next play key.
New hardcoded values from R3:
| value | classification | notes |
|-------|----------------|-------|
| `FLAG_PLAY = 0x80000` (LiveEffectController) | 🔧 inferred | the attribute "burst/play" bit — observed in 1083 (init/hold keys = 0x100000, bursts = 0x180000); not a documented constant |
| prefab path `"3d/effect/live/pfb_" + name` | ✅ | from the manifest naming |
| particle tint via `ParticleSystem.main.startColor = color*colorPower` | 🔧 | game uses a MaterialPropertyBlock + ShaderColorProperty; startColor is the practical equivalent |

### Close-up rendering polish — over-bloom + lens-flare "oval" + foot-light wash (user-reported)
A close-up screenshot showed three compounding problems (user: "the shaders, over bloom, the weird oval
thingy"). Fixed all three, verified in-engine (`Assets/Screenshots/fix_closeup.png` / `fix_wide.png` vs the
washed/oval `diag_extreme_closeup.png`):
- **Over-bloom (washed/hazy characters):** ~~`IntensityScale 0.35`~~ **SUPERSEDED 2026-06-23** by the two-layer
  bloom rewrite (§ Bloom above). The over-bloom was the single-layer additive-screen ×intensity-10 (+ wrong
  kernel); the faithful bounded `max(scene, screen(scene², glow))` composite + the `GlowScale 0.06` magnitude map
  contain it. `IntensityScale` is back to 1.0; tune `LiveBloomRenderFeature.GlowScale` now, not IntensityScale.
- **"Weird oval":** the LED rig's `CustomLensFlare`/`UnityLensFlareController` render the legacy `flare009_02`
  as big translucent OVALS; near the camera one becomes a stray oval and (with bloom) washes the frame.
  `StageController.InitializeStage` now disables all `*flare*` MeshRenderers (38 of them). The controllers stay
  bound (hidden mesh = no-op); LiveBloom already supplies the LED glow. Reversible once an authentic scaled
  flare is ported.
- **Foot-light wash:** the Phase-2 `CharaFootLight` real-light consumer spawned 18 overlapping point lights
  that over-lit the dancers. Gated OFF via `Director.EnableCharaFootLight = false` — the timeline channel still
  deserializes + drives (faithful) but spawns no lights. Rework as a dim floor-only decal if a foot glow is
  wanted. (The game does foot-light as a body-shader gradient UmaViewer's body shader lacks.)

### Toon character lighting — VERIFIED authentic (no change) · Confetti — FIXED (rainbow)
- **Toon rim/shadow/saturation (audit):** in-engine the character body MPB already carries AUTHENTIC driven
  values from GlobalLight/BgColor1 — `_RimColor` warm orange **(1.0, 0.675, 0.40)**, `_ToonDarkColor`
  lavender **(0.79, 0.76, 0.82)**, sharper `_RimStep` 0.15, `_Saturation` 1.0. The decompiled toon shader
  (`shaders_disasm/ANNOTATIONS.md`: ramp → spec → matcap → rim `pow(1−N·V)` → shadow-select → saturation)
  consumes exactly these globals. The earlier "flat/washed" characters were the OVER-BLOOM (now tamed), not a
  missing rim — **no code change needed**, the channels are correct.
- **Confetti — was uniform WHITE → now 7-colour rainbow:** the bazooka paper (`paper_in`/`paper_out`, shader
  `TransparentEnvMapNoColor`, final = `MainTex × _Color × vertexColor`) gets its rainbow from the prefab's
  `startColor.mode = RandomColor` (7-key gradient). `LiveEffectController.PlayBurst` was overwriting
  `startColor` with the single key tint → flattened to white. Fix: **skip the startColor override for
  paper/`NoColor` particles** (the game tints those via material `_Color`, not the particle colour). Verified
  in-engine: 7 distinct per-particle start colours (red/orange/yellow/green/cyan/blue/magenta). NOT an env-map
  problem (corrects the stale gap-doc theory).

### DOF (depth of field) — PORTED (focus-on-lead, background blur)
The `postEffectDOFKeys` channel (`LiveTimelineKeyDataType.PostEffectDOF = 13`; 1083 keys it **50×**, ALL
`ENABLE_DOF`, `charactor`=Center, `blurSpread` 1.0–1.75) was unported. Ported as a channel
(`LiveTimelineKeyPostEffectDOFData` + `…DataList` + `PostEffectDOFUpdateInfo`, worksheet `postEffectDOFKeys`,
dispatcher `AlterUpdate_PostEffectDOF`) → `Director.ApplyDOF` drives a URP **DepthOfField (Bokeh)** override on
the live volume. KEY INSIGHT from the values: `dofFocalPoint`=1.0 is the DOF **weight** (not a distance) and
`charactor`=Center is the **focus target** — so `focusDistance = distance(live camera, center chara chest)`
each frame (the lead stays sharp, background dancers blur); `aperture = 1 + blurSpread·3` (~6, gentle so wide
shots stay mostly sharp). DOF runs the whole song (subtle cinematic depth), strongest in close-ups. The game's
`DofDiffusionBloomOverlay` GPU pass is compiled/unportable; URP Bokeh is the practical equivalent. Verified:
`focusDist` tracks the lead (~11), background softens (`Assets/Screenshots/C_dof_char.png`). Tunables in
`Director.ApplyDOF` (aperture mapping) + `SetupLivePostProcessing` (focalLength 50).

### RadialBlur (`radialBlurKeys`, 14 keys) — PORTED (beat-synced zoom/directional blur)
The `radialBlurKeys` channel (`LiveTimelineKeyDataType.RadialBlur = 15`) was unported. Ported as a channel
(`LiveTimelineKeyRadialBlurData` + `…DataList` + `MoveBlurType` enum in `Cutt/LiveTimelineDataList/`, worksheet
field `radialBlurKeys` — field name verified IDENTICAL to the decoded game's worksheet `+0x128`, so the .cutt
deserializes through the same mechanism as Fade/Fog/DOF) → dispatcher `AlterUpdate_RadialBlur` drives a custom
URP feature `RadialBlurRenderFeature` + `RadialBlur.shader` (registered on the renderer asset, live-scoped,
disabled in `ExitLive`). The game's `RadialBlurPass` shader is compiled (GpuProgramIDs only) so the gather math
is a faithful reconstruction; the PARAMS are 1:1 from the decoded keys. 1083's 14 keys = short beat hits, each
a `MoveBlurType` burst bracketed by a `None` off-key (mostly `interp=None` on/off steps; the Horizontal pair
7914→8083 is the one `Curve`-interpolated sweep, ~2.8s):
| frame | mode | offset | power | note |
|---|---|---|---|---|
| 3157 | Circle (zoom) | (0.35,0.49) | 3.16 | |
| 5175 | Circle | (0.50,0.48) | −5.45 | neg = inward |
| 6188 | Circle | (0.50,0.48) | 7.45 | strongest |
| 6263 | Vertical | (0.50,0.00) | −6.60 | centre column |
| 7914→8083 | Horizontal | (0,0) | 1.84 | centre band, Curve-lerped |
| 8331 | Circle | (0.50,0.59) | −5.98 | |
Modes: 1 Circle (dir = uv−offset → true zoom, centre sharp/edges streak), 2 Horizontal, 3 Vertical (Ellipse/
Roll authored elsewhere, NOT by 1083). Area mask ramps the blur across `startArea/endArea` (inverted range →
centre band). Shader does a 16-tap gather; `downsample` (3) → mild /3 working RT (kept ≤/3 so the Circle centre
stays crisp). **🔧 `RadialBlurRenderFeature.PowerScale`** maps the authored `power` (|3.16|..|7.45|) onto a
UV-space tap spread — the game's exact scale is compiled; this is the one tuning knob. **RETUNED 2026-06-20:
0.05 over-blurred massively** (a ~26%-of-screen radial smear washed the whole frame — user-reported #13);
**0.006** keeps the subject sharp with only a subtle edge zoom-streak (verified in-engine at the strongest key,
power 7.45 / f6188 — `Assets/Screenshots/rb_before_circle.png` → `rb_after_006.png`). All 14 keys verified
deserialized in-engine (and tiltShift 8 / postFilm2 92 / postFilm3 78).

### TiltShift (`tiltShiftKeys`, 8 keys) — PORTED (focus-strip / iris blur, DOF-gated)
The `tiltShiftKeys` channel (`LiveTimelineKeyDataType.TiltShift = 63`) was unported. Ported as a channel
(`LiveTimelineKeyTiltShiftData` + `…DataList` + `TiltShiftMode`/`TiltShiftQuality` enums, worksheet field
`tiltShiftKeys` — name verified vs the decoded worksheet) → dispatcher `AlterUpdate_TiltShift` drives a custom
URP feature `TiltShiftRenderFeature` + `TiltShift.shader` (registered, live-scoped, disabled in `ExitLive`).
Modes (decoded `TiltShiftMode`): None / TiltShift (horizontal sharp band, blurred above+below) / Iris (sharp
centre disc, blurred outside). Shader = a 12-tap disc gather whose per-pixel radius ramps from 0 inside the
sharp region to `maxBlurSize` outside (area-mask from `blurArea`). 1083's 8 keys = a brief TiltShift strip
blink (f517-521) + an animated Iris focus-pull (f3279-3357, two Curve segments: blurArea 0→5.8→15, maxBlur
1→25→7.4→0.01). **No-stack guard:** TiltShift runs BEFORE DOF in `AlterLateUpdate`, and `Director.ApplyDOF`
suppresses the always-on URP DOF whenever `TiltShiftRenderFeature.Active` (both blur the background). **🔧
tuning** (the game's unit mapping is compiled): `OffsetScale 0.05` (authored offset→screen), `AreaScale 0.03`
(blurArea→sharp half-extent), `BlurScale` (maxBlurSize→UV radius), `Transition 0.30`. **RETUNED 2026-06-20:
`BlurScale 0.002` → `0.0005`** (0.002 made a huge streaky bokeh — the 12 disc taps too sparse at that radius;
0.0005 gives a clean iris: sharp centre, soft edges — verified at f3337 Iris, `ts_before_iris.png` →
`ts_after_0005.png`). 8 keys verified deserialized in-engine.

### PostFilm layers 2 & 3 (`postFilm2Keys` 92 / `postFilm3Keys` 78) — PORTED (3-layer grade stack)
The game stacks THREE independent full-screen film passes; UmaViewer drove only layer 1 (`postFilmKeys`).
Added worksheet fields `postFilm2Keys`/`postFilm3Keys` (reuse `LiveTimelineKeyPostFilmDataList`) + dispatchers
`AlterUpdate_PostFilm2`/`_PostFilm3` (share a new `BuildPostFilmInfo` helper with layer 1) + events
`OnUpdatePostFilm2`/`3`. **Consumer = a COMBINE, not a custom shader** (avoids the flagged grade-regression
risk): `Director.StorePostFilmLayer` caches each layer's `PostFilmUpdateInfo`; `CombinePostFilm` composites all
three onto the existing neutral URP grade — **colour grades (Mul/Lerp/Add) MULTIPLY together** (a product of
`Lerp(white, color0, power·0.5)` per layer), Monochrome takes the strongest desaturation, Vignette the
strongest ring. 1083 layers 2 & 3 are mostly **Mul** warm tints (layer2 ≈ orange (1,0.32,0.21), layer3 ≈ cream
(1,0.87,0.61), power 0.09–0.29) → they stack into a richer warm festival grade. **No wash regression** because
multiplies can only darken/tint, never brighten (all layers at power 0 → white filter = the neutral base; and
layer-1-only is byte-identical to the old `ApplyPostFilm` at `PostFilmColorStrength 0.5`). **🔧
`PostFilmColorStrength 0.5`** is the A/B knob — lower if the 3-layer stack over-darkens close-ups. **Verify A/B
on reload** (the flagged risk): current look vs 3-layer, close-up not over-darkened.

### PostFilm VIGNETTE — DIRECTIONAL additive band (FIXED the user's "intro cooler / no bottom darkening", 2026-06-24)
**Shader-researched (IDA `def15e9c` + DXBC):** the game's PostFilm vignette is the `Overlay` screen-blit
(`Common/Overlay.cs Blit` RVA 0x4BBD6A0) → `Gallop/ImageEffects/Rich/PostBlit_Rich` pass
**`FRAG_POSTFILM2_INVERSE_VIGNETTE`**, driven by `SetColor(193)=postFilmOffsetParam` (a **DIRECTIONAL** band, NOT
a radial ring) + `SetColor(195..198)=postFilmColor0..3` + a keyword per `PostFilmMode` (VignetteLerp/Add/Mul). The
old `CombinePostFilm` collapsed the THREE stacked vignettes into ONE URP **radial** `Vignette` (which can only
DARKEN) — so 1083's warm **VignetteAdd** (yellow/magenta/orange) was lost (→ "cooler") and a radial ring ≠ the
top/bottom band (→ "no bottom darkening"). **In-engine the 1083 vignette is:** intro = **VignetteMul** toward
navy `(0.06,0.06,0.59)` power 0.57 `offsetParam=(0,0.47)`; festival/verse = **VignetteAdd** warm
`(0.99,0.93,0.31)/(0.43,0.13,0.40)/(1,0.51,0.25)` `offsetParam=(0,0.8)`. **FIX:** `CombinePostFilm` now
pre-combines the layers into one **ADD** term (`Σ color·power`) + one **MUL** term (`Π lerp(white,color,power)`)
and drives the LiveBloom composite (`LiveBloomRenderFeature.PostVigAdd/PostVigMul/PostVigParam`), which applies a
**per-axis directional band** in `LiveBloom.shader FragComposite` (`PostVigMask`: `inner = 1 − offsetParam·width`,
`mask = max(smoothstep(inner.x,1,|x|), smoothstep(inner.y,1,|y|))` → 1083 `offsetParam.x=0` ⇒ a vertical
top/bottom band). Folded into LiveBloom (not a new render feature) to avoid the renderer-asset `m_RendererFeatureMap`
surgery; the URP radial Vignette is retired (`intensity=0`). **VERIFIED in-engine:** intro navy band darkens
top/bottom (`vigC_intro_f206.png`), warm sections add the warm band, gag/festival not over-warmed
(`vigC_fest_f1132.png`). 🔧 `Director.VignetteWidthScale = 1.6` (band width — the game's vignette unit isn't ours,
calibrated to D:/ppap intro f0-200 + festival), `LiveBloomRenderFeature.PostVigStrength = 1.0` (magnitude).

### Floor spotlight-pool / logo — SPIKE result: needs the monitor/projector subsystem (DEFERRED)
The reference's bright floor pool + centre logo has NO corresponding object in the loaded stage: `ground_001`
is a 450×450 **unlit** plane (`Stage/Default`, `tex_env_live10129_000`, `_AmbientColor` white, no logo — a flat
grey top-down, lum 0.39), and there is no monitor/screen/projector object (`monitorControlList` unported, 0
Unity Projectors). So the floor pool would require porting the **monitor/projector subsystem**
(`decoded_windows/RenderPipeline/CustomProjector`/`ProjectorManager`/`ProjectorRenderPass` + `LightProjection`
+ the `monitorControlList` channel) to project the logo + light onto the floor — a large port, **deferred**
(the wide stage already reads well; uncertain it's even authored for this stage).

### Official-frame reference comparison (D:\ppap\frames, 8657 PNG @60fps) + camera-capture correction
Compared UmaViewer against the official live recording. Findings:
- **CAPTURE CORRECTION:** the live output camera is **`CameraTimeline1`** (= `Director.MainCameraTransform`,
  timeline-driven). The camera named **`Camera`** (fov 40 @ (0,1,10)) is an INACTIVE object parked by the
  lantern garland — manually `Render()`ing it gives a stale "6 glowing orbs" lantern view, NOT the live
  output. **Always capture `CameraTimeline1`** (or `MainCameraTransform`'s camera) for a real live frame.
- **Rendering MATCHES** the official's quality: festival stage (kantō towers/taiko/lanterns/crowd), warm
  bloom, DOF bokeh (the live cam shows bokeh-blurred lanterns), confetti, emoji gag — all present/correct.
- **Frame-time offset (MEASURED):** the official video has a ~0.4s black lead-in — frames 1–23 are the
  baseline 6214-byte black frame; content onsets at **frame 24** (size jumps to ~28 KB) then ramps to full by
  ~frame 200 (a "Tracen Ondo" title-card intro). So the song-start offset is **≈ +24 frames**: official
  `frame_N` ≈ UmaViewer `t = (N − 24)/60`. (e.g. official split-screen `frame_2164` ≈ UmaViewer t≈35.7s —
  confirmed: the multicam split-screen is active there.) Total official = 8657 frames / 60 = 144.3s.
- **Remaining gaps vs official — all large/data, DEFERRED:**
  1. **Costumes:** official wears festival **yukata**; UmaViewer renders the default uniform (the loaded
     roster's costume). A data/costume-selection issue, not rendering.
  2. **Green wash beams** (the green diagonals): these are the **BlinkLight wash fixtures** (`blinklight_wash_a`
     container 0 = green), which ARE loaded + active + driven — NOT missing content and NOT a god-ray (the
     SunShafts/`volumeLightKeys` theory is DECODED-FALSE: `enable=0`+magenta). See `### Green wash = BlinkLight
     wash fixtures`. Remaining work is visual-fidelity tuning of the existing fixtures, not a missing subsystem.
  3. **MultiCamera split-screen** (e.g. official frame_2164's 3-panel inset composition): `multiCameraPosKeys`
     is authored (2 keys) but the `MultiCamera_0/1` cameras are inactive and there's no screen-region
     compositing — a sizeable subsystem.

### MultiCamera split-screen — IMPLEMENTED (RT+blit mask composite + char-relative face-cams); face-in-wedge FIXED (R4, 2026-06-22)
**Supersedes the GATED-OFF / "v1 rects" / "composite not ported" notes below — they are STALE.** The faithful
decoded `MultiCameraComposite` (rolled fan-wedge mask + AA divider) IS ported and ON:
`MultiCameraComposite.shader` + `MultiCameraCompositeRenderFeature.cs` (registered), driven from
`LiveTimelineControl` (binary-exact `BuildMultiCameraTransform` + `MaskBaseAngle`, `Fan=10`/`MaskCentralAngle`
added). Insets render each MultiCamera to an HDR RT on the per-key `BgColor` (char-only isolation onto layer 28),
composited over the final graded frame. GlobalFog gated off insets (R2-A); held taiko kept (R2-A2). Captures in
`Assets/Screenshots/_wf` / `D:\UmaViewer\_mccap`.
- **R2-C sub-cams = char-relative FACE-CAMS (DONE).** The inset pos/lookat are overridden in
  `AlterUpdate_MultiCameraPosition` / `_MultiCameraLookAt` to resolve from the REAL character head (the `Face`
  part = live Head bone) — UmaViewer's char ROOT sits at the origin so the shared `GetPositionWithCharacters`
  `InitFaceHeight` path (via `liveCharaInitialPosition`) mis-framed to ~origin. Verified locked on the authored
  `Place12`/`Place13` slots, centred (subcam0→1054 @1.7°, subcam1→1017 @1.5°). **Main camera untouched** (its key
  is `Character`-pos / `Direct`-lookat and relies on the shared resolver — do NOT route the global locator fix
  through it; that regressed it once).
- **R3 camera ROLL — FIXED ("the angle").** The authored pos-key `roll` (g0 −35°, g1 +14.9°) was being discarded
  by `cacheTransform.LookAt` (which resets rotation, up=world-up). Now captured per-inset (`_multiCameraRoll[]`)
  and **re-applied after LookAt** (`Rotate(0,0,roll, Space.Self)`) → insets tilt like the official frames.
- **R4 VANTAGE — FIXED ("the wrong angle", user 2026-06-22).** The R3 framing (`dir = key.position.normalized`,
  computed dist) was the real bug: `key.position` for these keys is dominated by a huge Y (~30, it encodes the
  elevated stage), so `.normalized` pointed mostly +Y → the inset camera sat 30u overhead → **top-down / back-of-
  head** (verified in-engine: MultiCamera_1 was at y=37 looking straight down; raw RTs were a bird's-eye/profile,
  NOT a face). The decoded game formula (confirmed in IDA, `AlterUpdate_MultiCameraPosition` 0x49E7EE0 →
  `CalculateCameraPos` 0x49F6960 → `GetValue`) is camPos = `posKey.position + GetPositionWithCharacters(base,
  InitFaceHeight, charaPos)`, lookAt = `lookKey.position + GetPositionWithCharacters(lookChar, InitFaceHeight)`.
  The shared `InitFaceHeight` base **CANCELS** in (camPos − lookTarget), so the authored camera offset RELATIVE to
  the look target = **`posKey.position − lookKey.position`** — frame/stage-independent and fully decoded (no magic
  number). UmaViewer can't use the game's ABSOLUTE positions because its `InitFaceHeight` returns a fixed
  rest-height ~(0,1.4,0), not the live elevated head. Fix (`AlterUpdate_MultiCameraPosition`): find the matching
  lookAt key, `insetTarget = GetPositionWithCharacters(lookKey.lookAtCharaPos, Face, 0)` (the REAL live head),
  `camPos = insetTarget + (posKey.position − lookKey.position)`; lookAt aims at `insetTarget` + the R3 roll.
  Verified in-engine: both insets now render face-on at t≈13 (frame_0799-0807) and t≈36 (frame_2164).
- **R4 WEDGE-FILL — FIXED (live-tunable 🔧 `InsetWedgeFill = 0.5`).** With the head centred (= the wedge APEX),
  the wedge BODY still samples the RT away from the face. `AlterUpdate_MultiCameraLookAt` now nudges the aim along
  the mask bisector `(sin(z·2π),cos(z·2π))` (z = `_Transform.z`, captured per-inset in `_multiCameraWedgeZ[]`) by
  `InsetWedgeFill · frameHalfExtent` using the POST-roll view axes, landing the face in the wedge body. This is
  the game's off-centre framing (it comes from the authored `lookKey.position`, unusable directly here). `0.5`/
  sign `+1` verified vs the official frames (both wedges frame the face); `InsetWedgeFill = 0` = pure centred
  vantage. Two static tunables (`InsetWedgeFill`, `InsetWedgeFillSign`) at the top of the multicam region.
- **R5 FACE-FRAMING — FIXED (the RIGHT wedge showed the BACK of the head; user 2026-06-22).** The R4 `camOffset`
  is a WORLD-space offset (≈+Z, audience side). It frames the FACE only when the target char faces +Z; one
  inset's char (grp0/Center) is turned away at parts of the song → the camera landed on her BACK (the left
  wedge was fine — her char faces the audience). Fix (`AlterUpdate_MultiCameraPosition`): new helper
  `GetInsetCharForward(lookFlag)` (avg of the targeted formation chars' `Bones["Position"].forward`, XZ, via a
  `LiveTimelineCharaLocator` cast) gives the char's facing; when the camera would be on her back
  (`Dot(insetCamOffset.norm, charFwd) < InsetFrontDot`) the offset is **`Vector3.Reflect`-ed across her facing
  plane** → camera flips to the FACE side, preserving the 3/4 angle (magnitude kept). An already-frontal inset
  (left wedge) is untouched (Dot≥0 → no-op). Pose-robust (works at any animation frame). Verified in-engine:
  both wedges show a FACE at t≈13 (frame_0805) and t≈36 (frame_2164); the right wedge that was a back-of-head is
  now face-on. 🔧 live-tunable statics `InsetForwardSign = 1` (which way `Position.forward` points; +1 = face is
  on +Z, matching the audience-facing main cam) and `InsetFrontDot = 0` (reflect threshold; raise to also
  correct grazing side views). NOT the costume/identity gap (purple uniforms vs the official's silver yukata is
  a separate, deferred roster/data issue — this fixes the FRAMING/composition only).

### MultiCamera split-screen — GATED OFF (v1 rects can't render the rolled/masked insets)
**UPDATE:** the v1 viewport-rect split-screen is now **gated off** (`_enableMultiCameraSplit = false` in
`EnableMultiCameraPanel`). Why: the insets are NOT axis-aligned rectangles — each panel is a MASK shape from
the pos key's `maskType`/`maskOffset`/**`maskRoll`** (1083 frame 2128: `maskType=10`, camera-1 `maskRoll
=-148.8°`). The cameras are placed/aimed authentically (verified: mc1 resolved lookAt `(0.5, 5.2, -3.3)` — the
real per-key target), but a plain rectangle showing the RAW camera view can't reproduce a 148°-rolled mask
crop, so the strongly-rolled inset framed the truss above the subject (user-reported "camera placement wrong").
Faithful reproduction needs the RT+blit `MultiCameraComposite` mask pass (decoded, not ported). The
position/lookAt drivers + enable wiring stay intact — flip `_enableMultiCameraSplit` true once the mask
composite exists. Main live camera unaffected (`Assets/Screenshots/multicam_fixed.png`).

### MultiCamera split-screen — (original v1 note, superseded above)
The official live composites inset panels (e.g. `D:\ppap\frames\frame_2164`: main + 2 close-up insets). 1083
authors it: `cameraNum=2`, both `multiCameraPosKeys` groups have **24 `enableMultiCamera` keys** spanning
frames 714–5902 (t≈12–98s). The position/lookAt DRIVERS were already fully ported
(`AlterUpdate_MultiCameraPosition`/`…LookAt` position+aim each cached MultiCamera and set
`_isMultiCameraEnable`) — but **nobody enabled the cameras or gave them a viewport**, so the split never
rendered (`MultiCamera.Initialize` leaves them disabled at depth −3). Fix (CONSUMER wiring, no RT/blit port):
`LiveTimelineControl.EnableMultiCameraPanel` sets each active MultiCamera's `camera.rect` to a screen-region
panel (URP-friendly viewport stack), `depth=20+i` (over the main live cam at −2), `clearFlags=SolidColor`,
`renderPostProcessing=true` (bloom/DOF/grade parity); `DisableMultiCameraPanels` (called from
`AlterUpdate_MultiCamera` when `!_isMultiCameraEnable`) disables + restores full rect. Panel rects in
`MultiCameraPanelRect` (🔧 tunable; cameraNum=2 → bottom-left inset + larger right inset, matching the
official 2-cam composition). Verified in-engine (`Assets/Screenshots/multicam_split.png`): at t=35.7 both
panels enable (mc0 bottom-left, mc1 right, fov 6.6 close-ups) and composite over the main stage view.
DEFERRED (v1 uses hard rectangular insets): the faithful **slanted/animated mask** shapes + divide-line need
the RT+blit composite path (`MultiCameraComposite` shader/feature, decoded but not ported).

### MISSING-FEATURES AUDIT (shaders / UI / camera / channels) — DEFINITIVE, from son1083_camera.full.json
Full audit vs the official. **In-engine = HEALTHY:** 0 fallback/error shaders (all 26 stage/chara/post shaders
load + render the real compiled programs, 0 magenta); no broken visible materials (the 2 bazooka null-mats are
intentional emitter shapes); **lyrics subtitles WORK** (`LiveViewerUI.UpdateLyrics`, `m{id}_lyrics` CSV — e.g.
"んーまっ んまっ…" rendered); all 7 cameras healthy (post enabled). So "missing" = **authored-but-unported
timeline channels**, now enumerated EXACTLY from the 1083 .cutt dump
(`Android/decoded/MaybeUseful/extracted_1083/son1083_camera.full.json`; counts saved to
`Assets/Screenshots/_wf/son1083_channel_counts.txt`).

**Authored by 1083 but UNPORTED (key counts are real):**
| channel | keys | value | port cost |
|---|---|---|---|
| `postFilm2Keys` / `postFilm3Keys` | 92 / 78 | grade layers 2+3 (UmaViewer only does layer-1 `postFilmKeys`=151) | ✅ PORTED — 3-layer combine (multiply-stack), see § PostFilm layers 2 & 3 |
| `globalFogDataLists` | 1 grp / **74** | animated atmospheric night fog | ✅ PORTED (see below) |
| `radialBlurKeys` | 14 | zoom/radial blur on beats | ✅ PORTED — custom `RadialBlurRenderFeature`, see § RadialBlur |
| `tiltShiftKeys` | 8 | tilt-shift focus | ✅ PORTED — custom `TiltShiftRenderFeature` (DOF-gated), see § TiltShift |
| `handShakeCameraKeys` | 4 | camera shake (energy) | ✅ PORTED (see below) |
| `fadeKeys` | 3 | screen fade-to-colour (intro/outro) | ✅ PORTED — `LiveTimelineKeyFadeData` + `AlterUpdate_Fade` → `Director.ApplyFade` (lazy full-screen ScreenSpaceOverlay `Image`, sortingOrder 32760, cleared in ExitLive). 1083 = outro **fade-to-white** (t=143 a0 → t=145 a1). Verified: overlay drives `color=white a=1` at outro. |
| `colorCorrectionDataLists` | 1 grp / 3 | colour grade (game often `IsEnable=0` → may no-op) | medium (LUT) |
| `titleKeys` | 2 | the "Tracen Ondo" title card | small (2D HUD, no decoded body) |
| `lensFlareList` | 1 grp / 1 | lens flare (legacy flares currently DISABLED by us) | — |
| `cameraLayerKeys` | 44 | per-cut culling-layer changes | medium |
| `animationList` | 2 grp / 15 | stage-object animation clips | ✅ PORTED — `AlterUpdate_AnimationControl` → `AnimationObjectController.UpdateStatus`, see § animationList below |
| `nodeScaleList` / `sweatLocatorList` / `MobControlKeys` / `volumeLightKeys` / `*NoiseKeys` | small | minor chara/mob/noise FX | small-medium |
| multicam post-fx variants (`postFilm1MultiCameraKeys` 22, `multiCameraRadialBlurDataLists` 6, `postEffectBloomDiffusionMultiCameraKeys` 2) | — | per-panel grade/blur for the split-screen | medium |
| `monitorControlList` | 1 grp / 2 | floor monitor/logo (the projector subsystem) | LARGE (deferred) |

**Confirmed NOT authored by 1083 (so NOT missing — these were red herrings):** `laserList`=0, `WashLightList`=0,
`lightShaftsKeysLine`=0 (**so the green diagonal beams are NOT lasers/wash/god-rays** → the spotlight3d port
was the right call), `chromaticAberrationList`=0, `LensDistortionKeys`=0, `hdrBloomKeys`=0, `particleList`=0,
`monitorCameraPosKeys`=0, `projecterList`=0, `transformList`=0, `bgColor2List`=0.
**Top cheap+high-value next ports:** postFilm2/3 (completes the grade), globalFog (74-key atmosphere),
handShakeCamera, fade. UI: only the "Tracen Ondo" title card is missing (2D HUD; lyrics already work).

### GlobalFog + HandShakeCamera channels — PORTED (from the audit)
Two authored-but-unported channels from the missing-features audit, both now wired (new
`LiveTimelineKeyGlobalFogData`/`…HandShakeCameraData` in `Cutt/LiveTimelineDataList/`, worksheet fields
`globalFogDataLists`/`handShakeCameraKeys`, dispatchers in `LiveTimelineControl`):
- **GlobalFog** (`AlterUpdate_GlobalFog` grouped, `OnUpdateGlobalFog` → `Director.ApplyGlobalFog`): 1083 keys
  it **74×** with an ANIMATED colour (blue↔yellow), Exponential density ~0.01. Two parts: (1) faithful
  `RenderSettings.fog` (mode/colour/range) — but **inert on this stage** because EVERY loaded shader is
  unlit-NoFog (verified in-engine: only `UnlitVcolorNoFog` matched, a false-positive; 0 real fog-aware
  shaders), so Unity fog hazes nothing; (2) a visible approximation — tint the SolidColor-clear live cameras'
  **night backdrop** toward the dimmed animated fog colour (`FogBgDim` 0.13 × `FogBgBlend` 0.55, base
  `(0.03,0.03,0.06)`), so the 74 keys produce a shifting festival-night-sky backdrop in up-shots instead of a
  no-op (`Assets/Screenshots/fog_upshot.png`). The height/distance fog bands have no Unity equivalent
  (unmapped). Reset `RenderSettings.fog` in `ExitLive` (global state — model viewer must stay unfogged).
  **HEIGHT-FOG REWRITE 2026-06-24 (IDA-decoded — FIXED the user's "too blue" sky / image #12):** the prior
  custom `GlobalFogRenderFeature` did UNIFORM DEPTH fog (`1−exp(−density·eyeD)`), which fogged the ENTIRE far
  field incl. the high sky → the whole dome turned the (blue) fog colour = the user's saturated-blue sky. **The
  game's `Gallop/ImageEffects/GlobalFog` is Unity Standard-Assets half-space HEIGHT + distance fog** — decoded
  from the DXBC (`_assets/shaders_disasm/Gallop__ImageEffects__GlobalFog.dxasm.txt` **program 3**, via IDA
  session on `GameAssembly_rebased_fresh.dll.i64`): it reconstructs WORLD-Y from depth and fogs by the
  `min(worldY−FH,0)²` half-space integral, **bypassing the sky** (`depth≥0.999999 → factor 1 = no fog`), so it
  blankets only the LOW/horizon band and leaves the high sky as the dome gradient. 1083's 74 keys are
  **height-only** (`isHeight=1, isDistance=0, attribute=0` → no blink-sync; `height` 10–29, `heightDensity`
  −0.05..0.15, Exp, density 0.011). FIX: `GlobalFog.shader` now ports the real half-space math
  (`ComputeWorldSpacePosition` from depth + the DXBC program-3 factor), and `GlobalFogUpdateInfo`/
  `AlterUpdate_GlobalFog`/`SetParams` plumb `isHeight/height/heightDensity/isDistance/startDistance` (the key
  already deserialized them; only the UpdateInfo dropped them). `FogDepthDim` raised **0.18/0.4 → 1.0**
  (authentic colour — the dim was a band-aid for the wrong uniform model; height fog confines the colour to the
  horizon by construction), `MaxFactor 0.85/0.9 → 1.0` (no clamp = faithful). **VERIFIED in-engine** (height-fog
  port, clean reload): festival background reads WARM not blue (`hfog_real_f6953.png`, LEDs/lanterns pop); the
  up-shot dome reads **dark-navy zenith → subtle blue horizon haze** (`hfog_upshot_f6953.png`) — a natural night
  gradient, NOT a uniform blue cap, and the **"weird oval" is gone** (the dome's own gradient, no fog cap).
  Matches the official's dark night sky (frame_0629 / frame_6114). Live-scoped, disabled in `ExitLive`. 🔧
  live-tunable statics: `GlobalFogRenderFeature.Density`/`.MaxFactor`, `Director.FogDepthDim` (lower only if the
  horizon haze reads too saturated). NOTE: the legacy `RenderSettings.fog` (inert, NoFog shaders) + backdrop-tint
  approximation remain but are now redundant under the depth pass.
- **HandShakeCamera** (`AlterUpdate_HandShakeCamera`, single list, runs AFTER CameraPos/LookAt/Roll): a
  handheld wobble offsetting the active camera along its right/up by Perlin noise × `power`×`Rate`, at
  `frequency`. 1083 keys it 4× — a brief shake BURST at **t≈110.7s** (power 0→1→0, freq 10); negligible
  elsewhere. Verified: keys deserialize, shake applies to `GetCamera(targetCameraIndex)`.

### animationList channel — PORTED (the glowing daruma-ball gag toss "after the mic throw")
User-reported (D:/ppap/frames): *"the glowing after mic throw … still missing"* → clarified to a short glowing
thing right after a toss gesture. **It is NOT a mic glow** — in-engine diagnosis identified it as the gag
**daruma-ball** prop `pfb_chr_prop1401_00` (a stage object, layer 13, material `mtl_chr_prop1401_00` shader
`Gallop/3D/Prop/Toon/R` with a static **white `_EmissiveColor`**; the white ball with the blue rose that covers
the head in official frames ~6345/6400). It activates correctly via `objectList` (renderEnable f6321), but stayed
**buried in the character's torso (invisible)** because its toss/spin animation clip `anm_liv_son1083_prop` (0.83s,
animates the `Root` child up+forward out of the body) **never played** — the **`animationList` channel was
UNPORTED** (`AnimationObjectController` was bind-only). NOT a LiveProp emissive-scroll (an earlier theory, wrong),
NOT a particle/trail.
- **Ported (all decoded, RVAs noted):** new `LiveTimelineKeyAnimationData`/`…DataList`/`LiveTimelineAnimationData`
  (`Cutt/LiveTimelineDataList/`) + `AnimationUpdateInfo`/delegate (`Cutt/UpdateInfo/`), worksheet field
  `animationList`, dispatcher **`AlterUpdate_AnimationControl`** (decoded RVA `0x49D0320`: per group skip
  disabled/playmode → FindTimelineKey → build info; **`progressTime = (currentFrame − curKey.frame)/60`**, only
  `speed` interpolates toward the next key) → `OnUpdateAnimation` → **`StageController.UpdateAnimation`** →
  **`AnimationObjectController.UpdateStatus`** (decoded RVA `0x49795F0`: stop old clip on index change; re-sample
  only when changed or time moved; **`sampleTime = speed·progressTime + offsetTime`**) + `Initialize` (RVA
  `0x4979270`: builds the clip-name array from the Animation, disables the bundle's `playAutomatically`, resets).
  The clip is **sampled** at sampleTime each frame (timeline-deterministic / scrub-safe), the verified equivalent
  of the game's per-frame play. Live-scoped (subscribe/unsubscribe in StageController Awake/OnDestroy).
- **Group→controller binding (🔧 the one non-decoded bit):** the game maps the group label "AnimeObjA"/"AnimeObjB"
  → ID (`sLabelToIDAnimeObj`) → `_animationObjectControllerArray[ID]`; that per-live label→object table lives in
  the stage-settings master UmaViewer doesn't load (and UmaViewer's controller hierarchy order is REVERSED). So
  `StageController.BuildAnimeObjBinding` binds **data-drivenly by key-frame proximity** to each object's first
  `objectList` activation: prop1401 (activates f6321) → **AnimeObjB** (key at f6303, Δ18; the one-shot,
  wrapMode=1/Once); the always-on wash light → **AnimeObjA** (continuous figure-8, wrapMode=2/Loop). A group having
  `speed=1` at frame 0 while its object is hidden is a red herring — correlate by key proximity, NOT first-play.
- **Verified in-engine (unit-level):** `animationList` deserializes (2 groups); binding = `AnimeObjB→prop1401`,
  `AnimeObjA→wash`; `UpdateStatus` at f6330 samples the ball clip at **0.450s, Clamp/Once**, tossing `Root` out
  from buried `(0.40,2.07,4.44)` to `(0.66,3.94,6.56)` (the toss into camera view = the glowing ball; capture
  `Assets/Screenshots/mic_diag_play04.png` is the proven toss). 0 CS errors. **PENDING:** final full-frame A/B on a
  clean live reload (the C# rebuild's domain reload degraded the live's chara-motion state this session). The wash
  figure-8 sweep is now also driven (was static).

### (reference) authentic stage-lighting data
Authentic stage-lighting reference (from env ImageEffect `GlobalLightMapParam`/`DirectionalLightParam`):
LightmapColor ≈ (0.993, 0.998, 1.0), LightmapDensityColor (0.5, 0.5, 0.5), LightmapShadowColor (0.664, 0.685,
0.706), LightmapDensity 1.0; DirectionalLight rot (40, −250, 0). Firework prefabs:
`3d/effect/live/pfb_eff_live_firework_gray_02` + `…_kiku_02`. Hardcoded spawn/lighting values added here when wired.


### Native VRM 1.0 Live Actor Support & Standalone 1080p30 Capture (2026-12-30)
- **Package & runtime:** Ported shared `Packages/com.local.viewer-vrm` (`ViewerVrm`, UniVRM `0.131.5` pinned at `0c9d3359e661af860938ec250eec79a0ac92df46` for `com.vrmc.gltf` + `com.vrmc.vrm`) and `Assets/Scripts/Vrm/{UmaVrmSelection,UmaVrmPose,UmaVrmFace,UmaVrmActor}.cs`. Added `vrmc_materials_mtoon`, `vrmc_materials_mtoon_urp`, and `UniUnlit` to `ProjectSettings/GraphicsSettings.asset` `m_AlwaysIncludedShaders` so Release players compile all URP MToon10 variants.
- **URP / Live integration:** `LiveRenderSession` attaches `MToonOutlineRenderFeature` to main, auxiliary, and mirror renderers only when `director.HasVrmActors`, routes `ExclusionActorModels` to VRM renderers, and syncs VRM layer/shadow/visibility state in `BeforeCamera`. `LiveActiveOutfitOwner` supports `SetNativeVisualsSuppressed` alongside `externalVisual` (`OfflineLiveVisual` yields to VRM on any shared slot). `UmaVrmPose.HandOffset` + `UmaVrmActor.FollowHands` compensate handheld prop sockets (e.g., Live 1083 mic/uchiwa) for VRM arm proportions without mutating native sockets.
- **Face budget & skirt clearance:** `UmaVrmFace.Read` normalizes additive vowel + full-face mood weights within a `<= 1.0` deformation budget (preserving bilateral smiling-eye closure via `blink` within `1 - happy`) so singing while smiling does not double-open VRM jaws through the chin. `SkirtClearance` (D-008) constrains hip-mounted pleated skirt fabric against paired upper-leg capsules after spring writeback.
- **CLI & UI:** Live selection UI exposes `VRM Folder (Auto)`, `VRM File...`, and `Clear VRM (Native)` per slot (default Center slot 0); CLI supports `--vrm-center <path>`, `--vrm-slot <slot>=<path>`, `--vrm-outfit <n>`, and explicit fail-closed standalone recording (`--record-live <id> --record-out <fresh_dir> --record-ffmpeg <ffmpeg.exe>` + optional `--record-seconds <sec>`).
- **Verified (Unity 2022.3.62f3, Win64 D3D11 Release):** `UmaVrmTests` (7/7), `ProjectedLightingNativeTests` (15/15), and `LiveMonitorControlTests` (8/8) passed (`30/30`). Full 146 s 1080p30 capture of Live 1083 (*Tracen Ondo*, 18 performers) with `Mai_Sakurajima_00_SchoolUniform.vrm` in Center slot 0 exited `0` with `0` exceptions/missing scripts, `40/40` `VRM10/Universal Render Pipeline/MToon10` materials, `4,381/4,381` frames (`h264 1920x1080@30fps` + `aac 48kHz stereo`), `236` distinct mouth states across all 5 vowels (`1.0` peak each), `4,347/4,347` spring steps (`maxStretch 0.0002`), and `0/4,347` skirt intersections (`0.000 mm`).
- **Lighting, `materialColorBinds`, & 18-VRM cast fix (2026-12-30):** Fixed washed-out/white VRM blazer rendering caused by two issues: (1) UniVRM's `MaterialValueBindingMerger` inside `_avatar.Process()` reset `_Color` to `(1,1,1,1)` on materials targeted by custom expressions (e.g. `jacketOff` on all 7 blazer materials) after `ApplyStageTint` ran; moving `ApplyStageTint` after `_avatar.Process()` (preserving expression alpha, capping HDR peak `<= 1.0`, 50% stage tint blend, `0.85` exposure) fixed all bound materials; (2) `LiveScene`'s baked midday skybox `RenderSettings.ambientProbe` added ~0.75 GI in Gamma space onto `MToon10` (`Director.StartPlayback` now overrides `ambientMode=Flat`, `ambientLight=(0.05,0.05,0.06)`, `skybox=null`, and explicit `RenderSettings.ambientProbe` when `HasVrmActors`, restored on exit). Added `--vrm-fill-random <folder>` (+ optional `--vrm-seed <int>`) and pure-CPU box-downsampling + post-mipmap DXT1/DXT5 compression (`BoundedTextureDeserializer` in `VrmAvatar.cs`: `1024px` Center / `512px` others on multi-VRM casts, reducing 18×4K VRM footprint from ~30 GB to ~150 MB). Verified `UmaVrmTests` 8/8 passed and full 146 s 720p30 Live 1083 capture with 18 unique VRMs: exit `0`, `0` log errors, `4,381/4,381` frames (`h264 1280x720@30fps` + `aac 48kHz stereo`), Center slot 0 `0/4,347` skirt intersections (`0.000 mm`), `17/18` outfits `0.000 mm` across all 4,376 frames.
- **Skirt clearance shell separation, coupled thigh projection, & long-skirt shin clearance (2026-12-30):** Upgraded `Packages/com.local.viewer-vrm/Runtime/SkirtClearance.cs` and `VrmAvatar.cs` to fix four clipping/Z-fighting artifacts: (1) separated inner lining shells (`00 Lining` / `Facing`, inward-facing normals) from outer cloth shells (`00 Pleats`) by preserving `>= 4.5 mm` shell thickness plus coarse `(height, azimuth)` 3D pleat relief so lining never Z-fights through outer pleats; (2) replaced single-pass sequential `_left` then `_right` projection with coupled 2×2 simultaneous plane solving plus hard capsule-segment pushout so scissoring/crossing legs cannot drive a vertex back into the opposite thigh; (3) added articulated `LowerLeg` (knee-to-foot) shin clearance for long skirts/kimonos whose vertices reach below the knees, plus non-skirt limb surface-radius measurement so undersized authored proxy capsules still clear actual leg geometry; (4) switched `VrmAvatar.Process` to invoke `_skirt.Apply()` unconditionally so paused/zero-delta frames stay synchronized with posed legs. Verified in Unity EditMode (`UmaVrmTests` 9/9, `ProjectedLightingNativeTests` 15/15, `LiveMonitorControlTests` 8/8 = 32/32 passed; real-asset probe `0.000 mm` capsule penetration across scissor split + zero-delta frames, dual-shell separation `p10=2.11 mm` / `p50=5.37 mm`) and D3D11 Release visual verification on Live 1083 (`t=52s`).
