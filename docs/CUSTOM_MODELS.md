# Custom Game Data

Use **Settings > Custom Game Data** in the right sidebar. This is separate from `MainPath`, which is only for Uma Musume. All readers use local files. They do not download, unlock or modify game installations.

## Set paths in the viewer

1. In `Assets/Scenes/Version2.unity`, enter Play mode. Open **Custom Game Data** at the top of Settings.
2. Pick a game. Browse for **Game data folder** and **Assets folder** using the table below. Choose folders, not executables or an individual FBX.
3. Select **Save & load models**. The left **Custom Models** browser lists available characters. Click a character to load it in the viewport. In **Full Live**, choose **Use recommended** or edit the native roster. **Use custom cast** opens the assignment grid. **Use native cast** switches playback back to native models without deleting your assignments. Switch back to restore them.
4. For a decoded ZZZ, Silver Palace, Star Rail or Wuthering Waves character loaded in the viewport, **Export FBX + GLB** is optional. Neither browsing nor assigning requires an FBX export. The Editor writes to a fresh `ModelExports` folder beside this project; desktop builds use `Application.persistentDataPath/ModelExports`.

| Tag | Game | Game data folder | Assets folder |
| --- | --- | --- | --- |
| `zzz` | Zenless Zone Zero | Installation containing `ZenlessZoneZero_Data/StreamingAssets/Blocks` | Optional local packages; the primary-avatar index is staged privately with [the reader](MODEL_IMPORT.md#zenless-zone-zero) |
| `pjsk` | Project SEKAI COLORFUL STAGE! feat. Hatsune Miku | `ProSek/cache/desktop/data` with `prosek/songs.json` and `prosek/manifest_index.json` | `ProSek/cache/decoded_cache/unityfs` with the matching decoded bundles |
| `cgss` | THE IDOLM@STER Cinderella Girls: Starlight Stage | `Aidoru/viewer/Data` with `master/tables/chara_data.json` and `bundles.bin` | `Aidoru/cache` or the unpacked `Aidoru/work/assets/every` folder |
| `silver-palace` | Silver Palace | Installation containing `SilverPalace/Content/Paks` | `UmaViewerModelData/SilverPalace/cache` |
| `honkai` | Honkai: Star Rail | Installation containing `StarRail_Data` | `UmaViewerModelData/StarRail/cache` |
| `wuwa` | Wuthering Waves | Installation containing `Client/Content/Paks` | `UmaViewerModelData/WuWa/cache` |
| `genshin` | Genshin Impact | Installation containing `GenshinImpact_Data` or `YuanShen_Data` (direct Blb3 indexing & import) | Optional local PMX 2.0 files or prepared Genshin GMDL v1 packages |
| `custom` | Loose models | Optional source folder | Registered rigs, not arbitrary raw FBX/VRM |

**Genshin Impact:** Point **Game data folder** at the Genshin Impact installation (`GenshinImpact_Data` or `YuanShen_Data`) and click **Save & load models**. UmaViewer directly scans the installation's Blb3 `.blk` files via the embedded AnimeStudio reader (no external model export or pre-generated catalog required), caches the catalog under `LiveCache/models/Genshin/catalog/` (Editor) or `persistentDataPath/models/Genshin/catalog/` (standalone), and lists all playable characters for direct on-demand import. Imported GMDL packages are cached under `LiveCache/models/Genshin/` (Editor) or `persistentDataPath/models/Genshin/` (standalone) and rendered with `OfflineGenshin` toon shading, split Face/Face_Eye/Brow facial sync, `+PelvisTwist` / `Bone_` secondary hair/cloth springs, and `Face` + `Face_Eye` portrait framing. You can also point **Assets folder** at local `.pmx` files or prepared GMDL v1 packages (with Japanese MMD joints or spaced `Bip001`). Preview and **Export FBX + GLB** work on both directly imported and local models.

**CGSS outfits:** Select an idol's **Outfits** button, then search by dress ID or title. **Back** returns to the idol list. In Full Live, **Outfit** on an assigned slot targets that slot directly. Each slot can wear a different outfit, even for the same idol. The native singer and native costume are unchanged. `dress_data.json`, `dress_target_2.json` and `card_data.json` in `master/tables` supply shared dress eligibility and outfit titles. Only exact available body and texture combinations are offered.

**CGSS face sync:** Enabled by default each session. To disable it before Play, open **Full Live > Use custom cast > CGSS** and click **CGSS face sync: On** below the character search box. The switch applies to all CGSS slots with matching cached heads and is hidden in the standalone viewer. Each native singer's final facial weights drive separate eye and mouth poses. Missing head clips leave the imported rig unchanged.

**Labels and previews:** Character rows show `[ID] Name`, not bundle names or cache hashes. CGSS and Project SEKAI use source IDs. For package catalogs `#` marks the one-based source catalog row, not a game character ID. It stays the same on import but can change with a new catalog. Names come from the supplied character, hero or role metadata, not a localized name dictionary. **Variants** opens same-name entries without losing their individual IDs. Search also matches IDs inside a group. Registered models take priority, then cached models. The picker loads available CGSS icons or draws a preview from a local rig. Visible rows get priority. Leave the list open and idle to fill remaining entries, including rows below the viewport. Search limits this to matching rows. Windows installs and the Editor share 128 × 128 package portraits under `%LOCALAPPDATA%\gamersindo1223\LiveCache\models\<Game>\`: `portraits` for `ZZZ`, `portraits-v2` for `Genshin`, `StarRail`, `WuWa` and `SilverPalace`. The viewer renders missing icons on demand. Model packages and catalogs stay separate. A manual selection takes priority. Unprepared entries show initials while waiting for memory or if their reader fails. No preview selects a model.

For Star Rail, WuWa and Silver Palace use an assets folder with a matching `catalog.json`. Clicking an uncached entry starts UmaViewer's own local reader in the background. Keep the same game and slot selected while it runs. **Unload** cancels. Validated packages are kept in `../LiveCache/models/<reader>/` in the Editor and reused at the next launch. An import failure does not assign a substitute. Counts include catalog candidates, not just previously loaded characters. Silver Palace lists body entries rather than individual faces, hats and hair.

Already prepared `re_samples` and `models` folders also work. The browser deduplicates by package ID. ZZZ retains its own Live shader. Star Rail, WuWa and Silver Palace share Live lighting with separate material bindings. These adapt the available materials rather than reproduce each original renderer. [Prebuild ZZZ icons](MODEL_IMPORT.md#prebuild-the-zzz-portrait-cache) to populate rows before opening the picker. See [reader setup](MODEL_IMPORT.md) for rebuilding. No other viewer app needs to be running or installed after migration.

**Selecting Emu:** choose **PJSK** and search `Emu` or `14`. With Live Character Select closed, the viewer shows the model. With it open, select a role first: clicking a row assigns that role and advances the target. A load failure leaves the current selection intact and shows the error.

**Full Live motion:** The original singer drives matching vowel shapes on WuWa, Silver Palace and ZZZ, or weighted mouth joints on compatible Star Rail faces. Hair and clothing use the viewer's spring solver on recognized chains. Full Live hides separate skins weighted only to unshared, unmapped hip branches anchored below both knees. Mixed body skins stay visible. The standalone viewer and exports retain the original parts. This does not animate separate companions.

## Edit Config.json directly

Exit Play or close the desktop viewer first. The feature file is `G:/R/_work/phase1/UmaViewer/Config.json`, beside `Assets/`. In a desktop build it is beside the executable. Edit only these two objects. Keep the rest of the file intact and private. Use `/` or escaped `\\` in Windows paths.

```json
{
    "external_game_datapath": {
        "zzz": "G:/R/zzz/ZenlessZoneZero Game",
        "pjsk": "G:/R/ProSek/cache/desktop/data",
        "cgss": "G:/R/Aidoru/viewer/Data",
        "silver-palace": "G:/R/zzz/SilverPalaceGamesGlobal/Silver Palace",
        "honkai": "G:/R/zzz/Star Rail Games",
        "genshin": "",
        "wuwa": "G:/R/zzz/Wuthering Waves Game",
        "custom": ""
    },
    "external_game_assetpath": {
        "zzz": "G:/R/ZZZ_Models/Ellen_Joe",
        "pjsk": "G:/R/ProSek/cache/decoded_cache/unityfs",
        "cgss": "G:/R/Aidoru/cache",
        "silver-palace": "G:/R/_work/phase1/UmaViewerModelData/SilverPalace/cache",
        "honkai": "G:/R/_work/phase1/UmaViewerModelData/StarRail/cache",
        "genshin": "G:/MyModels/Genshin",
        "wuwa": "G:/R/_work/phase1/UmaViewerModelData/WuWa/cache",
        "custom": ""
    }
}
```

Restart the viewer after editing. Tags are case-insensitive. Clear both fields to stop indexing that game's assets. This does not remove manually registered models. Saving a different source invalidates temporary Live selections that used the old source.

## Manual rigs and labels

Use **Custom Models > + Add Path** to group already registered rigs or add your own game tag. Select **Source only** or **Link rig**, set the ID and name and click **Save**. This form does not install new code or import arbitrary files. Labels and favorites use local PlayerPrefs; optional Editor defaults are `Assets/ExternalModels/Sources/<model-id>.json` (`gameName`, `gamePath`, `tag`, `characterId`, `characterName`). See [private asset preparation](OFFLINE_LIVE_MODELS.md#prepare-a-private-asset) for rig registration.

Code: [config keys](../Assets/Scripts/Config.cs), [right sidebar and indexing](../Assets/Scripts/UI/CustomGameData.cs), [character browser](../Assets/Scripts/UI/CustomModelsPanel.cs), [local readers](../Assets/Scripts/ExternalModels/).

---

*AI-assisted.*
