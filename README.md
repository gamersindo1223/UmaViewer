# Uma Viewer (2)

Unity application that makes it easy to view assets from Uma Musume: Pretty Derby.

[Windows releases](https://github.com/gamersindo1223/UmaViewer/releases) · [Illustrated setup guide](docs/SETUP.md) · [Custom Models](editor/docs.md)

Preview local characters in **Custom Models**, or assign them to individual **Full Live** slots. Native singers, choreography and stage effects stay in place.

| Version   | Supported |
|-----------|-----------|
| JP (DMM)  | ✅        |
| JP (Steam)| ✅        |
| KR        | ✅        |
| Global    | ✅        |

------------

## ⚠️ 🌍 EN/Global users ⚠️

In UmaViewer, set **WorkMode** to **Default** and **Region** to **Global** in the **'Other'** Settings tab.

Currently only the default work mode is supported - you need to download assets using the Download All button in the game's settings for the viewer to work.

------------

### Windows setup

1. Use **Download All** in Umamusume. Extract the full Windows ZIP from [this repository’s releases](https://github.com/gamersindo1223/UmaViewer/releases) into a new writable folder. Start **UmaViewer.exe**.
2. In **Settings → Other → Change DataPath**, select the folder containing **meta**, **dat** and **master/master.mdb**.
3. For external models, open **Settings → Custom Game Data**. See the [illustrated folder and casting guide](docs/SETUP.md) for per-game paths and optional reader requirements. Models and private reader installations are not included.

![Choose the native data folder containing meta, dat and master](docs/images/native-folder.png)

------------

- For Developers/Contributors
1. [Unity Hub](https://unity3d.com/get-unity/download) with [Unity Engine Version 2022.3.62f3](https://unity.com/releases/editor/archive) is recommended. It should be possible to run it on newer 2022.3.X versions.
1. Clone or download and extract this repository.
1. Import and Open the project in Unity Hub, missing files should be automatically repaired.
1. Open the Assets/Scenes/Version2 scene.
   - note: If there are errors in the console, [JSON .NET For Unity](https://assetstore.unity.com/packages/tools/input-management/json-net-for-unity-11347) may be required

### Development tooling

Keep reusable scripts and test fixtures in the repository, never in `%TEMP%` or a previous
run directory. See [working agreements](AGENTS.md#3-working-agreements). The historical
external ordinary-Play automation is deferred; it is not a prerequisite for using the viewer.

For private rig import, per-song slot assignments and native fallback, see
[Offline models in Live](docs/OFFLINE_LIVE_MODELS.md). No external model is bundled.

Project-local agent skills are available in [.agents/skills](.agents/skills):
- [live-analyzer](.agents/skills/live-analyzer/SKILL.md): inspect authored live data and catalog coverage with the existing fidelity tools.
- [code-helper](.agents/skills/code-helper/SKILL.md): read-only source lookup, Git status and pinned live-catalog inspection.

```bash
python -I -B tools/code_helper.py status
python -I -B tools/code_helper.py find "ApplyFormation" --scope runtime
python -I -B tools/code_helper.py live --catalog "D:/captures/current-catalog"
python -I -B -m unittest discover -s tests -p test_code_helper.py -v
```

These commands require Python 3.10+; the helper uses only the standard library and does not start Unity,
install packages or change Git state. Catalog inspection validates existing evidence, not current game
state or rendering parity. See [CLAUDE.md](CLAUDE.md) and [fidelity tooling](tools/fidelity/README.md)
for usage and verification boundaries. The related fork below supplies its own `live-analyzer` and
`live_reader.py`; our skills/helper are independently authored, not vendored from that unlicensed source.

### Features

||||
| ------------ | ------------ | ------------ |
| ✓ - Working | / - Incomplete  | x - Unsupported  |

|||
| ------------ | ------------ |
| Viewing main character models/animations | ✓  |
| Swapping costumes/animations between characters | ✓  |
| Viewing chibi models/animations | ✓  |
| Viewing mob (NPC) models | ✓ |
| Playing facial animations, custom sliders | ✓  |
| Cloth/Hair physics | ✓  |
| Playing Live Audio with Lyrics | ✓  |
| Exporting animations to MMD | ✓  |
| Recording animations (.gif), screenshots | ✓  |
| Viewing Props, Scenery, Live scenes | /  |
| Exporting models | /  |


All characters and animations are supported

<img src="https://user-images.githubusercontent.com/59540382/222418271-a6e4ce82-b3a5-47ba-9fc9-4d85120218ec.png" height="350" />

Mobs / background characters as well

<img src="https://user-images.githubusercontent.com/32562737/219174232-7d0a0eec-8b1c-4571-9c08-8474e06dd3a8.png" height="350" />

Mixing outfits and animations

<img src="https://user-images.githubusercontent.com/59540382/222420757-609e1f77-d762-4b39-a7d0-d1fb2d3b79a3.png" height="350" />

Screenshot and .gif recording

<img src="https://user-images.githubusercontent.com/59540382/222421579-582be5db-5839-4f7c-bf1b-80efc812c4e0.gif" height="350" />

and more

<img src="https://user-images.githubusercontent.com/59540382/222422871-12e80e0b-778b-4f42-b581-5e4af5cd6df9.png" height="350" />

### Also check out:
[UmaViewer by zuoy865-stack](https://github.com/zuoy865-stack/UmaViewer) - related UmaViewer fork.

[UmaChat by kagari](https://github.com/kagari-bi/UmaChat) - model viewer fork that lets you chat with Umas using AI + TTS

### Special Thank to:
MarshmallowAndroid: [UmaMusumeExplorer](https://github.com/MarshmallowAndroid/UmaMusumeExplorer) for acb/awb decoder.
