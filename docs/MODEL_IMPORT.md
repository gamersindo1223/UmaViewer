# UmaViewer local character readers

The Windows readers in `StarRail` (Star Rail, ZZZ and Genshin Impact), `SilverPalace` and `WuWa` are built from the selected-model source in this checkout. They do not start a standalone viewer, run an external project's extractor or download libraries. Unity handles rendering, rig selection and optional FBX/GLB export. See [game folder setup](CUSTOM_MODELS.md).

## Installed layout

- Game data: a local installation matching the supplied catalog revision. Assets: a separate local directory containing `catalog.json`. The current machine uses `../UmaViewerModelData/<reader>/cache` relative to the feature checkout.
- Executables come only from `tools/model_import/.local/` relative to the project root (or beside a desktop build). Never select an executable from a game folder or an untrusted model package.
- `.local/dotnet` contains a private Windows x64 .NET 10 host and runtime. `.local/readers/<reader>` contains the corresponding `UmaViewer.Import.<reader>.dll`, runtime metadata and dependencies. `.local/settings` is private per-machine configuration, not part of the repository. Do not ship the private installation.
- `AnimeStudio.dll` from the previous private staging is deliberately not used: `build.py` builds `tools/model_import/AnimeStudio/AnimeStudio.csproj` as `UmaViewer.AnimeStudio.dll` for the StarRail reader and refuses to copy a prebuilt `AnimeStudio.dll` into the reader output.
- Star Rail uses the vendored AnimeStudio reader core compiled from `tools/model_import/AnimeStudio` (MIT, upstream `Escartem/AnimeStudio`, `AnimeStudio.Ooz.dll` shipped as the only prebuilt piece) plus Newtonsoft.Json. Silver Palace and WuWa use CUE4Parse and its conversion library. Use compatible versions of these libraries and their managed and native dependencies. Their licenses apply separately. Only the local reader source and build scripts go in Git.

## Build and check

Run from the feature checkout. The machine is already staged. `stage.py` is an optional **one-time migration** from the supplied workspace: it copies the local runtime, dependency libraries, private reader settings, catalogs and sample package data into fresh directories. It does not copy the previous apps or their extractor assemblies. Use it only with trusted inputs. It refuses to overwrite an existing installation. Once staged, rebuilding and running do not require any previous viewer project.

```text
python -I -B -X utf8 tools/model_import/stage.py WORKSPACE_ROOT DOTNET_10_SDK_FOLDER
python -I -B -X utf8 tools/model_import/build.py --dotnet PATH_TO_DOTNET_10_SDK_HOST
python -I -B -X utf8 tools/model_import/check.py honkai FRESH_PRIVATE_OUTPUT
python -I -B -X utf8 tools/fidelity/rehearse_live.py ORIGINAL_CHECKOUT FRESH_PRIVATE_OUTPUT --local-readers
```

The build uses local references and an empty NuGet feed. `check.py` accepts `zzz`, `genshin`, `honkai`, `silver-palace` or `wuwa`. Use a fresh output under `_work` for each command. The Unity check requires the clean feature Editor in Edit mode. It reads the actual configured paths, selects Yi Xuan, Acheron, Argos and Chun and checks model identity, visible skins, preview, mapping, export control and slot assignment. `--local-readers --games zzz` also checks the original nonuniform clavicle and sleeve scales. Repeat in a new output folder for the cache-hit path.

## Genshin Impact

The Genshin branch shares the Star Rail worker's Unity-format dependencies and GMDL writer (vendored AnimeStudio `GameType.GI` / `Blb3File`). It indexes installed `GenshinImpact_Data` or `YuanShen_Data` Blb3 `.blk` files directly — no external AnimeStudio CLI export or manual PMX/GMDL conversion is required. When **Custom Game Data > Genshin Impact > Game data folder** points at a Genshin installation without a matching catalog, UmaViewer runs the embedded indexer automatically in the background and saves `genshin.json` and `genshin.bin` under `LiveCache/models/Genshin/catalog/` (Editor) or `persistentDataPath/models/Genshin/catalog/` (standalone).

You can also run the direct indexer, smoke-test extraction, or prebuild portraits from the CLI:

```text
tools/model_import/.local/dotnet/dotnet.exe tools/model_import/.local/readers/StarRail/UmaViewer.Import.StarRail.dll --build-catalog --game genshin --game-dir GENSHIN_GAME_DIRECTORY --out tools/model_import/.local/Genshin
python -I -B -X utf8 tools/model_import/check.py genshin FRESH_PRIVATE_OUTPUT
python -I -B -u -X utf8 tools/model_import/portraits.py --game genshin --batch
```

`genshin_catalog.py` remains available for staging from pre-existing `genshin.xml` / `genshin.bin` maps. The Genshin reader preserves all valid prefab candidates per character and selects the canonical upright playable `Avatar_*` prefab (excluding cutscene `(Clone)` / `Flycloak` / combat `SkillObj_*` / inactive `EyeStar` / `EffectMesh` proxies), prunes unskinned `AO_Bip001*` and `HitObject*` helper nodes, classifies explicit `SrcAlpha`/`OneMinusSrcAlpha` materials as `Transparent`, and honors `_MainTexAlphaUse` so emission and blush alpha channels on opaque materials are never clipped.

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

The self-check uses cached Alice and Aria Idol. Batch mode runs one viewer reader at a time, skips installed rigs and existing icons, and removes its private scratch packages. It writes only 128x128 bottom-up RGBA images under `%LOCALAPPDATA%\gamersindo1223\LiveCache\models\ZZZ\portraits` (`Genshin\portraits-v2` for `--game genshin`) and never selects a character. `--start N` resumes at a one-based catalog position; `--limit N` limits new attempts. It pauses between launches under memory pressure. An unsupported or skipped avatar can still show initials. Generated images are local previews, not original game UI sprites.

If a patch invalidates the local catalog, point the right sidebar to a matching one. The reader will not replace an unavailable mesh with the first available model. Previously cached packages and new catalog entries with the same ID are deduplicated; keep caches separate across incompatible game builds.
