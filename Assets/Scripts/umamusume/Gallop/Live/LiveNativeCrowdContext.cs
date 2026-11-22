using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    /// <summary>Native crowd score-load flags and first-match texture overrides from authored settings.</summary>
    public sealed class LiveNativeCrowdContext
    {
        public IReadOnlyList<int> ScorePhases { get; }
        public IReadOnlyDictionary<int, int> TextureOverrides { get; }
        LiveNativeCrowdContext(IEnumerable<int> phases, IDictionary<int, int> overrides)
        {
            ScorePhases = Array.AsReadOnly(phases.ToArray());
            TextureOverrides = new ReadOnlyDictionary<int, int>(new Dictionary<int, int>(overrides));
        }
        public static LiveNativeCrowdContext FromSettings(LiveSettingsData settings,
            LiveTimelineSheetSelection selection, IReadOnlyList<LivePerformer> performers)
        {
            if (settings == null || selection == null || performers == null)
                throw new ArgumentNullException("Native crowd requires authored settings, selected sheets and position-ordered performers.");
            if (selection.Get(LiveTimelineDefine.SheetIndex.MainLive) == null)
                throw new InvalidOperationException("Native crowd startup has no selected main-live worksheet.");
            // October CyalumeController3D.Initialize0x4E2468B..476D loads main first,
            // then IsOP&&IsCyalumeOP and IsED&&IsCyalumeED. SkipSkit is NOT a load gate.
            // Native Live3dData.ctor Windows0x49A0FE0 cases6/7 set IsOP/ED by row
            // presence; cases8/9 pass all THREE strings to OptionSkit0x49A0890.
            // Its exact lowercase tokens resolve at PE slots0x70F7478='cyalume',
            //0x7000CC0='lyrics'. They are independent tokens, not positional bools.
            var phases = new List<int> { 1 };
            if (settings.OfKind(LiveSettingKind.OP).Any() && CyalumeOption(settings, LiveSettingKind.OptionOP)) phases.Add(0);
            if (settings.OfKind(LiveSettingKind.ED).Any() && CyalumeOption(settings, LiveSettingKind.OptionED)) phases.Add(2);
            var result = new Dictionary<int, int>();
            foreach (var row in settings.OfKind(LiveSettingKind.CyalumeOverride))
            {
                // DataType16: target, replacement, position, character, dress. Native
                // SetData Windows0x4962EE0 + helper0x4964B80; October schema TDI28190
                // retains offsets10/14/18/1C/20. FIRST matching target wins.
                int target = row.Integer(0), replacement = row.Integer(1), position = row.Integer(2);
                int character = row.Integer(3), dress = row.Integer(4);
                if (target < 0 || replacement < 0 || target == replacement || position < 0
                    || position > performers.Count || result.ContainsKey(target)) continue;
                bool Matches(int slot)
                {
                    var actor = performers[slot];
                    if (actor == null) throw new InvalidOperationException("Native crowd performer slot is absent.");
                    if (actor.CharacterId != character) return false;
                    if (dress <= 0) return true;
                    if (actor.DressIds == null) throw new InvalidOperationException("Native crowd dress-conditioned override requires reserved outfit identities.");
                    // CharacterData.DressIdArray has two reserved outfits, not merely
                    // whichever outfit is currently visible. Ignore no matching slot.
                    for (int i = 0; i < Math.Min(2, actor.DressIds.Count); i++) if (actor.DressIds[i] == dress) return true;
                    return false;
                }
                bool match = position > 0 ? Matches(position - 1) : Enumerable.Range(0, performers.Count).Any(Matches);
                if (match) result.Add(target, replacement);
            }
            // AudienceAnimation kind10 belongs to the separate authored 3D AudienceController
            // animation/mask owner. Its presence is NOT a cyalume visibility or palette gate.
            return new LiveNativeCrowdContext(phases, result);
        }
        static bool CyalumeOption(LiveSettingsData settings, LiveSettingKind kind)
        {
            foreach (var row in settings.OfKind(kind))
                for (int i = 0; i < row.NativeReadParameterCount; i++)
                    if (string.Equals(row.String(i), "cyalume", StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
    }
}
