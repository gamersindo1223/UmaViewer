using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Actor-level system-text owner. Frame clocks arrive from LiveNativeMotionClock;
    // this class owns no Unity callback, audio, UI, or independent elapsed-time source.
    public sealed class LiveNativeSystemMotionOwner
    {
        readonly Func<LiveNativeMotionMaster> master;
        readonly LiveNativeMotionClipLibrary library;
        readonly int characterId;
        readonly Func<LiveTimelineKeyCharaMotionData, int> randomVoice;
        readonly Dictionary<(LiveTimelineKeyCharaMotionData, int, bool), LiveNativeSystemMotionPlayer> players = new Dictionary<(LiveTimelineKeyCharaMotionData, int, bool), LiveNativeSystemMotionPlayer>();
        readonly Dictionary<int, LiveNativeSystemMotionPlayer.BodySet> bodySets = new Dictionary<int, LiveNativeSystemMotionPlayer.BodySet>();
        readonly Dictionary<LiveTimelineKeyCharaMotionData, int> randomVoices = new Dictionary<LiveTimelineKeyCharaMotionData, int>();
        bool hasSystemText;
        public event Action<LiveNativeSystemTextFrame> SubMotionFrame;
        public event Action SubMotionReset;
        // Compatibility subscriber only; production uses the complete typed frame. Never
        // invoke both subscriber shapes for one sample or restart a native model twice.
        public event Action<LiveNativeSystemText, LiveNativeMotionSet, bool, float, bool> SubMotion;
        public LiveNativeSystemMotionOwner(int characterId, Func<LiveNativeMotionMaster> master,
            LiveNativeMotionClipLibrary library, Func<LiveTimelineKeyCharaMotionData, int> randomVoice = null)
        {
            this.characterId = characterId; this.master = master ?? throw new ArgumentNullException(nameof(master));
            this.library = library ?? throw new ArgumentNullException(nameof(library)); this.randomVoice = randomVoice;
        }
        public int Voice(LiveTimelineKeyCharaMotionData key)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            if (!key.UseRandomMotionSystemText) return key.overrideMotionSysTextId;
            if (!randomVoices.TryGetValue(key, out int voice))
            {
                voice = randomVoice != null ? randomVoice(key) : key.RandomMotionSystemTextId;
                randomVoices.Add(key, voice);
            }
            return voice;
        }
        public bool UsesSystemText(LiveTimelineKeyCharaMotionData key) => Voice(key) != 0; // get_UseOverrideSysTextAnimation0x4E06310.
        // Old body-only callers need no absolute clock. A typed consumer must use the
        // overload below; fabricating DirectorTime from motionSec would corrupt lip/eye clocks.
        public LiveNativeSystemMotionSample Sample(LiveTimelineKeyCharaMotionData key, float motionSec)
        {
            if (SubMotionFrame != null) throw new InvalidOperationException("Typed system-text sampling requires the accepted Director time and motion head frame.");
            return SampleInternal(key, motionSec, null, key.motionHeadFrame);
        }
        public LiveNativeSystemMotionSample Sample(LiveTimelineKeyCharaMotionData key, float motionSec,
            float directorTime, int motionHeadFrame)
        {
            LiveNativeMotionClock.Finite(directorTime, nameof(directorTime));
            return SampleInternal(key, motionSec, directorTime, motionHeadFrame);
        }
        LiveNativeSystemMotionSample SampleInternal(LiveTimelineKeyCharaMotionData key, float motionSec,
            float? directorTime, int motionHeadFrame)
        {
            var data = master() ?? throw new InvalidOperationException("Native system-text master provider is not installed.");
            int voice = Voice(key);
            var text = data.SystemText(characterId, voice) ?? throw new InvalidOperationException("Native system-text row is missing: " + characterId + "/" + voice);
            var playerKey = (key, voice, key.UseSecondMotion);
            if (!players.TryGetValue(playerKey, out var player))
            {
                var first = Load(data, text.MotionSet);
                LiveNativeSystemMotionPlayer.BodySet second = null;
                if (key.UseSecondMotion && text.MotionSecondSet > 0 && text.MotionSecondSet != text.MotionSet)
                    second = Load(data, text.MotionSecondSet);
                // Native milliseconds conversion0x4B494D0; native ignores key.loop for body state sets.
                player = new LiveNativeSystemMotionPlayer(first, second, text.MotionSecondStart * .001f);
                players.Add(playerKey, player);
            }
            var sample = player.Sample(motionSec);
            var selected = sample.IsSecond ? player.Secondary.Data : player.Primary.Data;
            hasSystemText = true;
            if (SubMotionFrame != null)
            {
                var frame = new LiveNativeSystemTextFrame(key, text, player.Primary.Data, selected, sample.IsSecond,
                    key.useOverrideMotionFacial, motionHeadFrame, key.EyeTraceSmoothness, characterId,
                    directorTime.Value, Mathf.Max(0f, motionSec), player.SelectedSetTime(motionSec));
                SubMotionFrame(frame); // False is a real Stop command, not suppressed by empty asset names.
            }
            else if (key.useOverrideMotionFacial)
            {
                if (SubMotion == null) throw new InvalidOperationException("Native system-text facial/ear/tail owner is not installed.");
                SubMotion(text, selected, sample.IsSecond, player.SelectedSetTime(motionSec), key.EyeTraceSmoothness);
            }
            return sample;
        }
        public void Reset()
        {
            bool notify = hasSystemText;
            hasSystemText = false;
            // Clear state before invoking borrowed callbacks. A failing consumer may not
            // strand random selections or replay the same reset forever during teardown.
            players.Clear(); randomVoices.Clear();
            if (notify) SubMotionReset?.Invoke();
        }
        LiveNativeSystemMotionPlayer.BodySet Load(LiveNativeMotionMaster data, int id)
        {
            if (bodySets.TryGetValue(id, out var result)) return result;
            var set = data.MotionSet(id) ?? throw new InvalidOperationException("Native chara_motion_set row is missing: " + id);
            var paths = LiveNativeSystemMotionPaths.Body(set, characterId);
            var clips = paths.Select(library.ResolvePath).ToArray();
            result = new LiveNativeSystemMotionPlayer.BodySet(set, clips); bodySets.Add(id, result); return result;
        }
    }
}
