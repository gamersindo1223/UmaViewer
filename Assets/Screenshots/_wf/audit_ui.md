There's no dedicated SongTitle/Credit/TitleLogo controller in the decoded tree (only matched in the giant types.json). The "Tracen Ondo" title card and credits are part of the live UI/overlay layer (UIManager/HUD), not the live 3D timeline. I have enough to deliver. Let me confirm the `Title=75` enum meaning isn't a lyric channel — it's already clear from context (camera/effect enum). Final deliverable.

## Deliverable: Live-stage UI/HUD — what the game shows, the data path, and UmaViewer's coverage

### 1. What live UI the game renders

The game's in-3D-live UI is essentially **time-synced lyric subtitles**, driven by `Gallop.Live.LyricsController` (`decoded_windows\Live\LyricsController.cs`). It:
- Caches per-line `TextCommon` labels + `RubyText` (furigana) components (`Initialize`).
- Loads lyric lines from a **CSV TextAsset** into `Dictionary<int, LyricsData[]>` (`LoadLyrics(id, filePath)` → `LoadCSV` → `ParseDatabook`).
- On each `UpdateTime(timer)` finds the line whose time window contains the clock and swaps the visible text (`SetText` + ruby `Refresh`). `Show`/`Hide`/`SetActiveLyrics` toggle visibility; `IsVisibleLyric` filters region-locked lines by build region id.

`LyricsData` (`decoded_windows\Common\LyricsData.cs`) = `{ float Time; string Lyrics; AdditionalSetting AdditionalSettingType; int AdditionalSettingValue }` — CSV columns: col0→time (ms), col1→text, col2/3→optional region flags.

The **song-title card ("Tracen Ondo") and credits are NOT in the decoded live-3D tree** — there is no `SongTitle`/`TitleLogo`/`CreditText`/`StaffRoll` controller (those strings only appear inside the giant `_db\types.json` dump, not as live classes). They belong to the outer 2D live-flow UI/HUD layer (the live result/overlay screens), not the timeline the stage-fidelity work targets. The `Title = 75` value in `LiveTimelineKeyDataType.cs` is an unrelated timeline channel enum entry, not a title-card.

### 2. The lyrics data path / "is there a lyrics timeline channel?"

**No — lyrics are NOT a timeline channel.** This is the key architectural point:
- `LiveTimelineWorkSheet.cs` (`decoded_windows\LiveTimeline\`) has only a `public bool Lyrics;` flag at offset `0x2C` (a per-sheet "this sheet has lyrics" boolean, set true in the worksheet ctor path), plus the **`ripSyncKeys` / `ripSync2Keys` / `LipSyncPattern*` channels (0xF8–0x110)** — those are **mouth/lip-sync animation**, not lyric text.
- The actual lyric **lines + timing live in a separate CSV asset**, loaded by `LyricsController.LoadLyrics`, driven by `LyricsController.UpdateTime` from the music clock (the worksheet bool just gates whether the controller is shown). `Director.IsLyrics()` (RVA 0x49431A0) is the gate.

### 3. Does UmaViewer render lyrics? — YES, already implemented

UmaViewer **already has a working lyrics-subtitle system** (it is NOT missing):
- Data type: `UmaLyricsData { float time; string text }` — `Assets\Scripts\UmaDatabase\UmaDataTypes.cs:20`.
- Loader: `UmaViewerBuilder.LoadLiveLyrics(songid)` — `Assets\Scripts\UmaViewerBuilder.cs:1051`. Loads bundle `live/musicscores/m{songid}/m{songid}_lyrics`, parses the CSV (col0 = time in ms ÷1000, col1 = text). Called at `UmaViewerBuilder.cs:824` and `:934`.
- Selector: `UmaUtility.GetCurrentLyrics(time, list)` — `Assets\Scripts\Utility\UmaUtility.cs:58` (picks the last line whose `time < now`; handles `[COMMA]` and `\n` escapes).
- HUD render: `LiveViewerUI` — `Assets\Scripts\LiveToolBox\LiveViewerUI.cs` — has `Text LyricsText` + `CurrentLyrics`; `UpdateLyrics(time)` sets the on-screen text.
- Driver: `Director.FixedUpdate` calls `LiveViewerUI.Instance.UpdateLyrics(_liveCurrentTime)` every frame — `Assets\Scripts\umamusume\Gallop\Live\Director.cs:813`. (A second consumer exists in `Settings\UISettingsSound.cs:26` for the model-viewer audio panel.)

This is a faithful (simplified) port of the game's `LyricsController` CSV path — same source asset (`m{id}_lyrics`), same time/text columns. It lacks only the game's **furigana/ruby** rendering and region-flag filtering, which are cosmetic.

### What UmaViewer IS missing (vs the official frames)

- **Song-title intro card ("Tracen Ondo")** — no title-card UI exists anywhere in UmaViewer (confirmed: `Title`/`Credit` matches in `Assets\Scripts` are unrelated — `LiveTimelineDefine`, exporters, settings labels). This is part of the game's outer 2D live-flow HUD, not the 3D timeline, so it has no decoded reference body to port from.
- **Credits/staff roll** — same: not present in UmaViewer and not in the decoded live-3D tree.

### Recommendation (minimal path)

The **lyrics-subtitle path is already complete** — no work needed there beyond optionally verifying the `LyricsText` UI element is wired/visible in the live scene (it depends on `LiveViewerUI.Instance` existing during the live; it's a `MonoBehaviour` with a serialized `LyricsText`). If subtitles aren't showing in-engine, the gap is a missing/inactive `LiveViewerUI` canvas in the live scene or a missing `m{songid}_lyrics` bundle, not missing logic.

For the **title card**, the minimal addition (if wanted) is a small intro overlay: reuse `LiveViewerUI` (add a `Text`/`Image` for the song name, shown for the first ~N seconds of `_liveCurrentTime`, populated from the already-loaded song metadata `live.MusicId`/name). It is a pure 2D-HUD add with no decoded body to mirror — implement directly rather than porting.

Key files: decoded `decoded_windows\Live\LyricsController.cs`, `decoded_windows\Common\LyricsData.cs`, `decoded_windows\LiveTimeline\LiveTimelineWorkSheet.cs` (Lyrics flag 0x2C; ripSync = lip-sync only). UmaViewer `Assets\Scripts\LiveToolBox\LiveViewerUI.cs`, `Assets\Scripts\UmaViewerBuilder.cs:1051` (`LoadLiveLyrics`), `Assets\Scripts\Utility\UmaUtility.cs:58`, `Assets\Scripts\umamusume\Gallop\Live\Director.cs:813`.
