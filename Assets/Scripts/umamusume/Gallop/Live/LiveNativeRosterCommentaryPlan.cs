using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace Gallop.Live
{
    public sealed class LiveNativeRosterCommentaryPlan
    {
        public IReadOnlyList<LiveNativeRosterCommentaryTrack> Tracks { get; }
        public IReadOnlyDictionary<int, LiveNativeRosterSoundBank> Cues { get; }
        public IReadOnlyList<string> Issues { get; }
        public bool IsReady => Issues.Count == 0;
        public bool HasVoiceBank { get; }
        public IReadOnlyList<UmaDatabaseEntry> PreloadEntries { get; }
        public LiveNativeRosterCommentaryPlan(LiveNativeRosterSoundBank metadataBank,
            IReadOnlyList<LiveNativeRosterCommentaryTrack> tracks)
        {
            if (tracks == null) throw new ArgumentNullException(nameof(tracks));
            var issues = new List<string>(); var cues = new Dictionary<int, LiveNativeRosterSoundBank>();
            HasVoiceBank = metadataBank != null;
            if (tracks.Any(track => track == null)) issues.Add("Commentary schedule contains a null worksheet track.");
            if (tracks.Count == 0) issues.Add("Commentary schedule has not been supplied from a loaded worksheet.");
            // Director.TryPlayVoice0x4D38EC0 returns false for an empty VoiceCueSheetPath.
            // Missing REQUIRED resources remain the enclosing vocal plan's PreloadIssues;
            // an unauthored voice mode must not turn retained keys into a fabricated bank.
            if (metadataBank != null)
                foreach (int cueId in tracks.Where(track => track != null).SelectMany(track => track.CueIds).Distinct())
                {
                    try
                    {
                        var cue = metadataBank.SelectCue(cueId);
                        cues.Add(cueId, cue);
                        foreach (string issue in cue.Program.Issues) issues.Add("Voice cue " + cueId + ": " + issue);
                    }
                    catch (Exception error) when (LiveNativeRosterSoundBank.IsDataError(error))
                    { issues.Add("Voice cue " + cueId + ": " + error.Message); }
                }
            Tracks = Array.AsReadOnly(tracks.ToArray());
            Cues = new ReadOnlyDictionary<int, LiveNativeRosterSoundBank>(cues); Issues = issues.AsReadOnly();
            PreloadEntries = Array.AsReadOnly(cues.Values.SelectMany(cue => cue.PreloadEntries)
                .GroupBy(entry => entry.Name, StringComparer.Ordinal).Select(group => group.First()).ToArray());
        }
        public void RequireReady()
        {
            if (!IsReady) throw new InvalidOperationException("Native commentary schedule is unresolved: " + string.Join("; ", Issues));
        }
    }
}
