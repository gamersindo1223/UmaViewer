# UmaViewer for Windows · setup

[Download the Windows build](https://github.com/gamersindo1223/UmaViewer/releases) · [Back to the README](../README.md)

## 1. Start with Umamusume

1. Finish **Download All** in the game. Extract the entire Windows ZIP into a new writable folder, outside the game installation. Keep `UmaViewer.exe`, `UmaViewer_Data` and the other files together.
2. Run `UmaViewer.exe`. If the native character list is empty or automatic detection fails, open **Settings → Other → Change DataPath**.
3. Choose the **one folder containing all three items** shown below. For a recent Steam installation, look under the game's `*_Data/Persistent` folder. Older installations may use `%USERPROFILE%\AppData\LocalLow\Cygames\umamusume` instead. Check the contents rather than relying on the folder name.
4. Set **Region** to match your installation and **WorkMode** to **Default**. Restart the viewer if prompted. Check that a native character loads before adding another game.

![Select Persistent, which contains the meta file, dat folder and master folder with master.mdb. Do not select master itself.](images/native-folder.png)

## 2. Add an external game

Open **Settings → Custom Game Data** on the right. Select a game, use **Browse** for each applicable path, then click **Save & load models**. This setting is separate from **Change DataPath**. Select folders, not executables, archives or individual model files.

![Project SEKAI example: select the game, set Game data folder to the desktop data directory and Assets folder to the decoded unityfs directory, then save.](images/custom-folders.png)

The illustrations use example paths. Replace them with your own. The viewer does not supply game data, character packages, private indexes or external reader installations.

| Game | Game data folder | Assets folder |
| --- | --- | --- |
| Project SEKAI | `cache/desktop/data` containing `prosek/songs.json` and `prosek/manifest_index.json` | Matching `cache/decoded_cache/unityfs` |
| Cinderella Girls Starlight Stage (CGSS) | `viewer/Data` containing `master/tables` and `bundles.bin` | Matching `cache` or `work/assets/every` |
| Zenless Zone Zero | Installation containing `ZenlessZoneZero_Data/StreamingAssets/Blocks` | Optional prepared models. Direct installation reads also need the matching local ZZZ index. |
| Honkai: Star Rail | Installation containing `StarRail_Data` | Matching cache containing `catalog.json` |
| Wuthering Waves | Installation containing `Client/Content/Paks` | Matching cache containing `catalog.json` |
| Genshin Impact | Installation containing `GenshinImpact_Data/StreamingAssets/AssetBundles` | Optional [local PMX 2.0 or prepared Genshin GMDL models](CUSTOM_MODELS.md#set-paths-in-the-viewer). Direct installation reads also need the matching local Genshin index. |
| Silver Palace | Installation containing `SilverPalace/Content/Paks` | Matching cache containing `catalog.json` |

**What works without optional readers?** Project SEKAI and CGSS use the listed local caches directly. For Genshin, ZZZ, Star Rail, WuWa and Silver Palace, you can point **Assets folder** at local PMX 2.0 files (Genshin) or already prepared GMDL packages (`model.json`, `skeleton.json`, `materials.json`, meshes and textures) and leave **Game data folder** empty. Importing an uncached entry directly from a game installation requires the [local reader setup](MODEL_IMPORT.md) beside `UmaViewer.exe`. A catalog alone does not contain the model.

## 3. Preview or assign a model

- **Preview:** close Live Character Select, open **Custom Models**, choose a game and search by name or ID. Click a character to preview it. **Unload** restores the previous character.
- **Full Live:** open **Shows**, select a song and choose **Full Live**. Click **Use recommended** or choose the native cast manually. Click **Use custom cast**, select a numbered slot, then click a character. The next slot is selected automatically. The native cast still supplies vocals and choreography.
- **Switch back:** **Use native cast** keeps the custom assignments. **Clear all** removes them. **Reset** restores song defaults.
- **CGSS:** choose **Outfits** to select a dress. Face sync starts **On** each session. Click its button below the search field to disable it.

![Full Live example: keep the native roster, choose a numbered slot, then select an imported character.](images/live-slots.png)

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Native list empty | Confirm `meta` and `master/master.mdb` exist alongside `dat`. Do not point Change DataPath at `dat` or the game executable. |
| No external entries | Check both paths for the selected game. Project SEKAI and CGSS need matching caches, not just an installed game. |
| Character listed but unavailable | Confirm the reader is installed and the catalog matches the local game version. Try a prepared package to distinguish missing reader data from a rendering problem. |
| Initials instead of a portrait | Leave the list open and stop scrolling. Missing data or low memory can prevent generation. Selecting a character takes priority. |
| A song lacks audio | Verify the native game data and the chosen singers. Swapping a visual does not supply a missing voice bank. |

For manual rig registration and the two configuration maps, see [Custom Game Data](CUSTOM_MODELS.md). Keep your generated `Config.json` private.

---

*AI-assisted.*
