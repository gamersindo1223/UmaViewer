# Custom Models: game tags and folder paths

Use **Custom Models > + Add Path** to set a folder in the viewer, or edit `external_game_datapath` in the project-root `Config.json`. Leave `MainPath` alone: it points to Uma Musume's own data.

## What the tags mean

| Config key | Game or source | Example |
| --- | --- | --- |
| `zzz` | Zenless Zone Zero | Ellen Joe |
| `pjsk` | Project SEKAI COLORFUL STAGE! feat. Hatsune Miku | Hatsune Miku |
| `cgss` | THE IDOLM@STER Cinderella Girls: Starlight Stage | Mio Honda, Akane Hino |
| `mltd` | THE IDOLM@STER Million Live! Theater Days | |
| `gakumas` | Gakuen IDOLM@STER | |
| `ba` | Blue Archive | |
| `custom` | Loose models or sources without a game-specific tag | A registered personal rig |

Tags group models in the browser. A tag does **not** mean the viewer can decode that game's files. Setting a path alone does not import FBX, VRM or game assets.

## Edit in the viewer

1. In Unity, open `Assets/Scenes/Version2.unity` and enter Play mode. Open **Custom Models** beside **Characters**.
2. To change an existing folder, select its game first. To add a game, choose **All Games**. Click **+ Add Path**.
3. Click **Browse** and select an existing local game or export folder. Enter **Game name** (for example, `Blue Archive`) and **Game tag** (`ba`). Use up to 16 letters, digits, dashes or underscores, without spaces.
4. Choose **Source only** to list the game without characters, or use **Link rig** to select a registered model and set its display **ID** and **Name**. Click **Save**.
5. Select the game in the left column. Clicking a character loads it into the 3D viewport. With **Full Live > Custom Models (N)** open, it assigns the character to the targeted slot instead.

## Edit the file directly

1. Close the viewer or exit Play mode before editing. This feature checkout uses `G:/R/_work/phase1/UmaViewer/Config.json`, one directory above `Assets/`. A desktop build uses the `Config.json` beside its executable.
2. Find `external_game_datapath`. Change only the folder strings inside that object. **Do not replace the entire file** with this example. Use forward slashes, or double each backslash in JSON.

```json
{
    "external_game_datapath": {
        "zzz": "G:/R/ZZZ_Models/Ellen_Joe",
        "pjsk": "G:/R/ProSek/decoded/exports",
        "cgss": "G:/R/Aidoru/work/export_viewer",
        "mltd": "",
        "gakumas": "",
        "ba": "",
        "custom": ""
    }
}
```

3. Save and restart the viewer or enter Play mode again. Check **Custom Models > All Games**. Select the game and open **+ Add Path** to verify the folder.

Keys are case-insensitive. Use one key per game. New tags work without a code change. `""` means no configured folder override; it does not delete existing registrations or saved labels. Keep local paths and the rest of `Config.json` private.

## Where to edit what

| Change | Location |
| --- | --- |
| Game folder | `Config.json` under `external_game_datapath`, or **+ Add Path** |
| Game label, character name, display ID or linked rig | **+ Add Path**; these overrides and favorites use local Unity PlayerPrefs |
| Optional Editor defaults per model | `Assets/ExternalModels/Sources/<model-id>.json`: `gameName`, `gamePath`, `tag`, `characterId`, `characterName` |
| Register a new rig | In Edit mode, select a prepared rig under `Assets/ExternalModels/`, then **Tools > Live > Offline models > Register selected rig (local only)**. Use the CGSS variant for compatible split rigs. |
| Persistent song and slot defaults | `Assets/Resources/UmaViewerExternal/catalog.json`. Normal Live picker changes last only for the session. |
| Built-in blank tags and JSON persistence | [Config.cs](../Assets/Scripts/Config.cs) |
| Browser grouping and path form | [CustomModelsPanel.cs](../Assets/Scripts/UI/CustomModelsPanel.cs) |

**Game appears but has zero models?** Register a compatible rig, then link it to that game's tag. See [private asset preparation](../docs/OFFLINE_LIVE_MODELS.md#prepare-a-private-asset) for required bones, materials and validation.
