using System;

/// <summary>
/// Pure playback decisions for the Gallery card cut-in browser. The Unity stage and the
/// existing gacha session only supply live state; eligibility and loop timing are testable
/// without an editor.
/// </summary>
public static class CutInPlayback
{
    public static bool CanPlay(GachaReplayEntry entry)
        => entry != null && entry.RevealTimeline != null && entry.IsAvailable;

    public static bool CanPlayStandalone(string assetKey, bool available)
        => !string.IsNullOrWhiteSpace(assetKey) && available;

    /// <summary>Restart only after the authored cut and every retained audio tail have finished.</summary>
    public static bool ShouldRestart(bool loop, bool complete, bool hasPendingAudio)
        => loop && complete && !hasPendingAudio;

    public static string Status(bool loading, string error, bool complete, bool hasPendingAudio,
        bool paused, bool waitingForVoice, bool waiting)
    {
        if (!string.IsNullOrEmpty(error)) return "Cut-in failed: " + error;
        if (loading) return "Loading cut-in...";
        if (waitingForVoice) return "Waiting for voice";
        if (waiting) return "Waiting";
        if (paused) return "Paused";
        if (complete) return hasPendingAudio ? "Finishing audio" : "Finished";
        return "Playing";
    }

    /// <summary>The detail action is offered for every card; availability explains why it cannot play.</summary>
    public static string Availability(GachaReplayEntry entry)
    {
        if (entry == null) return "No card selected.";
        if (entry.RevealTimeline == null) return "This card has no resolvable reveal timeline.";
        if (entry.AvailabilityErrors.Count == 0) return "Ready";
        return string.Join(Environment.NewLine, entry.AvailabilityErrors);
    }
}
