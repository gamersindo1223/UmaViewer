# UmaViewer local character readers

The Windows readers in `StarRail` (Star Rail and ZZZ), `SilverPalace` and `WuWa` are built from the selected-model source in this checkout. They do not start a standalone viewer, run an external project's extractor or download libraries. Unity handles rendering, rig selection and optional FBX/GLB export. See [game folder setup](../../editor/docs.md).

## Installed layout

- Game data: a local installation matching the supplied catalog revision. Assets: a separate local directory containing `catalog.json`. The current machine uses `../UmaViewerModelData/<reader>/cache` relative to the feature checkout.
- Executables come only from `tools/model_import/.local/` relative to the project root (or beside a desktop build). Never select an executable from a game folder or an untrusted model package.
- `.local/dotnet` contains a private Windows x64 .NET 10 host and runtime. `.local/readers/<reader>` contains the corresponding `UmaViewer.Import.<reader>.dll`, runtime metadata and dependencies. `.local/settings` is private per-machine configuration, not part of the repository. Do not ship the private installation.
- Star Rail uses AnimeStudio and Newtonsoft.Json. Silver Palace and WuWa use CUE4Parse and its conversion library. Use compatible versions of these libraries and their managed and native dependencies. Their licenses apply separately. Only the local reader source and build scripts go in Git.

## Build and check

Run from the feature checkout. The machine is already staged. `stage.py` is an optional **one-time migration** from the supplied workspace: it copies the local runtime, dependency libraries, private reader settings, catalogs and sample package data into fresh directories. It does not copy the previous apps or their extractor assemblies. Use it only with trusted inputs. It refuses to overwrite an existing installation. Once staged, rebuilding and running do not require any previous viewer project.

```text
python -I -B -X utf8 tools/model_import/stage.py WORKSPACE_ROOT DOTNET_10_SDK_FOLDER
python -I -B -X utf8 tools/model_import/build.py --dotnet PATH_TO_DOTNET_10_SDK_HOST
python -I -B -X utf8 tools/model_import/check.py honkai FRESH_PRIVATE_OUTPUT
python -I -B -X utf8 tools/fidelity/rehearse_live.py ORIGINAL_CHECKOUT FRESH_PRIVATE_OUTPUT --local-readers
```

The build uses local references and an empty NuGet feed. `check.py` accepts `zzz`, `honkai`, `silver-palace` or `wuwa`. Use a fresh output under `_work` for each command. The Unity check requires the clean feature Editor in Edit mode. It reads the actual configured paths, selects Yi Xuan, Acheron, Argos and Chun and checks model identity, visible skins, preview, mapping, export control and slot assignment. `--local-readers --games zzz` also checks the original nonuniform clavicle and sleeve scales. Repeat in a new output folder for the cache-hit path.

## Zenless Zone Zero

The ZZZ branch shares the Star Rail worker's Unity-format dependencies, including K4os.Hash.xxHash, and GMDL writer. Run this additional staging step once with **trusted local** `zzz.xml` (Animator map) and `zzz.bin` (CAB map) generated for this particular installation. Already staged on this machine. Only the small primary-avatar index and private dependency map are needed at runtime under `.local/ZZZ`. No old application, redirected game path or intermediate FBX is used. This does not regenerate the upstream maps after a game patch.

```text
python -I -B -X utf8 tools/model_import/zzz_catalog.py MAPS_DIRECTORY ZZZ_GAME_DIRECTORY
python -I -B -X utf8 tools/model_import/check.py zzz FRESH_PRIVATE_OUTPUT
```

The ZZZ reader requires an exact Animator name and path ID. It uses the selected model's own companion prefabs to locate separate LOD meshes; those companions are not listed as additional characters. The registered Ellen rig remains selectable independently of the indexed source.

### Prebuild the ZZZ portrait cache

The Unity browser reads already generated icons without waiting for an outstanding import. To prepare additional ZZZ icons while the viewer is idle, use the existing Windows Python environment with NumPy, Numba and Pillow:

```text
python -I -B -u -X utf8 tools/model_import/portraits.py --self-check
python -I -B -u -X utf8 tools/model_import/portraits.py --batch
```

The self-check uses cached Alice and Aria Idol. Batch mode runs one viewer reader at a time, skips installed rigs and existing icons, and removes its private scratch packages. It writes only 128x128 bottom-up RGBA images under `../LiveCache/models/ZZZ/portraits` and never selects a character. `--start N` resumes at a one-based catalog position; `--limit N` limits new attempts. It pauses between launches under memory pressure. An unsupported or skipped avatar can still show initials. Generated images are local previews, not original game UI sprites.

If a patch invalidates the local catalog, point the right sidebar to a matching one. The reader will not replace an unavailable mesh with the first available model. Previously cached packages and new catalog entries with the same ID are deduplicated; keep caches separate across incompatible game builds.
