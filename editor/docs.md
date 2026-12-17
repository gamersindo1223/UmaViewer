# Custom Game Data

Use **Settings > Custom Game Data** in the right sidebar. This is separate from `MainPath`, which is only for Uma Musume. All readers use local files. They do not download, unlock or modify game installations.

## Set paths in the viewer

1. In `Assets/Scenes/Version2.unity`, enter Play mode. Open **Custom Game Data** at the top of Settings.
2. Pick a game. Browse for **Game data folder** and **Assets folder** using the table below. Choose folders, not executables or an individual FBX.
3. Select **Save & load models**. The left **Custom Models** browser lists available characters. Click a character to load it in the viewport. With **Full Live > Custom Models (N)** open, a click assigns the selected role instead.
4. For a decoded Silver Palace, Star Rail or Wuthering Waves character loaded in the viewport, **Export FBX + GLB** is optional. Neither browsing nor assigning requires an FBX export. The Editor writes to a fresh `ModelExports` folder beside this project; desktop builds use `Application.persistentDataPath/ModelExports`.

| Tag | Game | Game data folder | Assets folder |
| --- | --- | --- | --- |
| `zzz` | Zenless Zone Zero | Optional source folder | Registered rigs such as Ellen Joe; no direct installation reader |
| `pjsk` | Project SEKAI COLORFUL STAGE! feat. Hatsune Miku | `ProSek/cache/desktop/data` with `prosek/songs.json` and `prosek/manifest_index.json` | `ProSek/cache/decoded_cache/unityfs` with the matching decoded bundles |
| `cgss` | THE IDOLM@STER Cinderella Girls: Starlight Stage | `Aidoru/viewer/Data` with `master/tables/chara_data.json` and `bundles.bin` | `Aidoru/cache` or the unpacked `Aidoru/work/assets/every` folder |
| `silver-palace` | Silver Palace | `SilverPalace` viewer project | `SilverPalace/cache/re_samples` |
| `honkai` | Honkai: Star Rail | `StarRail` viewer project | `StarRail/cache/re_samples` |
| `wuwa` | Wuthering Waves | `WutheringWaves` viewer project | `WutheringWaves/cache/re_samples` |
| `custom` | Loose models | Optional source folder | Registered rigs, not arbitrary raw FBX/VRM |

The three `re_samples` readers accept a viewer project root, its `cache` folder or the actual `re_samples` folder. The assets path takes priority; if empty, the reader looks under the data path. Each decoded character directory needs `model.json`, `skeleton.json`, `materials.json`, mesh binaries and textures. Raw game install folders alone are not these packages. The native import uses neutral diffuse materials, not the standalone viewers' complete rendering pipelines.

## Edit Config.json directly

Exit Play or close the desktop viewer first. The feature file is `G:/R/_work/phase1/UmaViewer/Config.json`, beside `Assets/`. In a desktop build it is beside the executable. Edit only these two objects. Keep the rest of the file intact and private. Use `/` or escaped `\\` in Windows paths.

```json
{
    "external_game_datapath": {
        "zzz": "G:/R/ZZZ_Models/Ellen_Joe",
        "pjsk": "G:/R/ProSek/cache/desktop/data",
        "cgss": "G:/R/Aidoru/viewer/Data",
        "silver-palace": "G:/R/SilverPalace",
        "honkai": "G:/R/StarRail",
        "wuwa": "G:/R/WutheringWaves",
        "custom": ""
    },
    "external_game_assetpath": {
        "zzz": "",
        "pjsk": "G:/R/ProSek/cache/decoded_cache/unityfs",
        "cgss": "G:/R/Aidoru/cache",
        "silver-palace": "G:/R/SilverPalace/cache/re_samples",
        "honkai": "G:/R/StarRail/cache/re_samples",
        "wuwa": "G:/R/WutheringWaves/cache/re_samples",
        "custom": ""
    }
}
```

Restart the viewer after editing. Tags are case-insensitive. Clear both fields to stop indexing that game's assets. This does not remove manually registered models. Saving a different source invalidates temporary Live selections that used the old source.

## Manual rigs and labels

Use **Custom Models > + Add Path** to group already registered rigs or add your own game tag. Select **Source only** or **Link rig**, set the ID and name and click **Save**. This form does not install new code or import arbitrary files. Labels and favorites use local PlayerPrefs; optional Editor defaults are `Assets/ExternalModels/Sources/<model-id>.json` (`gameName`, `gamePath`, `tag`, `characterId`, `characterName`). See [private asset preparation](../docs/OFFLINE_LIVE_MODELS.md#prepare-a-private-asset) for rig registration.

Code: [config keys](../Assets/Scripts/Config.cs), [right sidebar and indexing](../Assets/Scripts/UI/CustomGameData.cs), [character browser](../Assets/Scripts/UI/CustomModelsPanel.cs), [local readers](../Assets/Scripts/ExternalModels/).
