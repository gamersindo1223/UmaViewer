using System;

/// <summary>
/// One row of jukebox_music_data. The cue sheet names identify the sound bank; the game-size
/// variant is the full song, the short variant is the in-game preview length.
/// </summary>
public sealed class JukeboxMusic
{
    public int MusicId;
    public string Title;
    public int Sort;
    public int ShortLengthMilliseconds;
    public string CueNameShort;
    public string CueSheetShort;
    public string CueNameGameSize;
    public string CueSheetGameSize;
    public bool IsHidden;
    public int SongType;

    public string DisplayTitle =>
        string.IsNullOrEmpty(Title) ? "Music " + MusicId : Title;

    public string CueSheet(bool gameSize)
    {
        string value = gameSize ? CueSheetGameSize : CueSheetShort;
        if (!string.IsNullOrEmpty(value)) return value;
        return gameSize ? CueSheetShort : CueSheetGameSize;
    }

    public string CueName(bool gameSize)
    {
        string value = gameSize ? CueNameGameSize : CueNameShort;
        if (!string.IsNullOrEmpty(value)) return value;
        return gameSize ? CueNameShort : CueNameGameSize;
    }

    public override string ToString() => MusicId + " " + DisplayTitle;
}
