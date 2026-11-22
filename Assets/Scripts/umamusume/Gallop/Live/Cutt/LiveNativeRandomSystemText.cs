using System;
using System.Collections.Generic;
using System.Linq;

namespace Gallop.Live.Cutt
{
    // SetupKeyRandomMotionSystemTextId0x4E26D60 is a prepared round-robin over
    // shuffled candidate rows grouped by BODY MOTION; seeking never makes a new draw.
    public sealed class LiveNativeRandomSystemText
    {
        sealed class Group
        {
            public readonly Dictionary<string, List<LiveNativeSystemText>> Bodies = new Dictionary<string, List<LiveNativeSystemText>>(StringComparer.Ordinal);
            public string[] Names;
            public int NextBody;
            public int[] NextText;
        }
        readonly Dictionary<LiveTimelineKeyCharaMotionData, int> selected = new Dictionary<LiveTimelineKeyCharaMotionData, int>();
        public LiveNativeRandomSystemText(LiveTimelineCharaMotSeqData data, int characterId,
            LiveNativeMotionMaster master, Action<IList<int>> shuffle, bool excludeUniqueMotion)
        {
            if (data == null || master == null) throw new ArgumentNullException("Native random-motion group/master required.");
            var entries = data.RandomEntrySystemTextGroupArray;
            if (entries == null || entries.Length == 0) return;
            var groups = new Group[entries.Length];
            for (int i = 0; i < groups.Length; i++)
            {
                int[] ids = entries[i]?.SystemTextIdArray;
                if (ids == null || ids.Length == 0) continue;
                var candidates = ids.ToList();
                if (shuffle == null) throw new InvalidOperationException("Native random system-text requires the live's prepared shuffle source.");
                shuffle(candidates); // exact authored candidates; never enumerate unrelated system-text rows.
                var group = groups[i] = new Group();
                foreach (int voice in candidates)
                {
                    var text = master.SystemText(characterId, voice);
                    if (text == null) continue;
                    var set = master.MotionSet(text.MotionSet);
                    if (set == null || excludeUniqueMotion && set.BodyMotionType == 2) continue;
                    if (excludeUniqueMotion && text.MotionSecondSet > 0 && master.MotionSet(text.MotionSecondSet)?.BodyMotionType == 2) continue;
                    if (!group.Bodies.TryGetValue(set.BodyMotion, out var list)) group.Bodies.Add(set.BodyMotion, list = new List<LiveNativeSystemText>());
                    list.Add(text);
                }
                group.Names = group.Bodies.Keys.ToArray(); group.NextText = new int[group.Names.Length];
            }
            string previousBody = string.Empty; int randomKeyOrdinal = 0;
            foreach (var key in data.keys.thisList)
            {
                if (key == null || !key.UseRandomMotionSystemText) continue;
                int index = key.RandomMotionGroupIndex;
                if (index >= 0 && index < groups.Length && groups[index]?.Names.Length > 0)
                {
                    var group = groups[index]; int bodyIndex = 0;
                    for (int attempt = 0; attempt < group.Names.Length; attempt++)
                    {
                        bodyIndex = group.NextBody++ % group.Names.Length;
                        if (randomKeyOrdinal == 0 || group.Names[bodyIndex] != previousBody) break;
                    }
                    string body = group.Names[bodyIndex]; var choices = group.Bodies[body];
                    selected[key] = choices[group.NextText[bodyIndex]++ % choices.Count].VoiceId;
                    previousBody = body;
                }
                randomKeyOrdinal++;
            }
        }
        public int Resolve(LiveTimelineKeyCharaMotionData key)
            => selected.TryGetValue(key, out int value) ? value : key.RandomMotionSystemTextId;
    }
}
