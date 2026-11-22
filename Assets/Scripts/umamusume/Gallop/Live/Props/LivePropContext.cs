using System;
using System.Collections.Generic;
using System.Globalization;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    // Pure October CharacterData.GetCharacterPropsList0x4D72740 policy. The inspector
    // count fields are not loop bounds in this method: the serialized arrays are.
    public static class LivePropContext
    {
        public static bool Matches(LiveTimelinePropsSettings.PropsDataGroup group, int actorIndex, int charaId, int dressId)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            var groups = group.propsConditionGroup;
            if (groups == null || groups.Length == 0) return true;
            foreach (var conditionGroup in groups)
            {
                if (conditionGroup == null || conditionGroup.propsConditionData == null)
                    throw new InvalidOperationException("A native props condition group is null.");
                var conditions = conditionGroup.propsConditionData;
                int count = 0;
                foreach (var condition in conditions)
                {
                    if (condition == null) throw new InvalidOperationException("A native props condition is null.");
                    // Native's singleton Default sentinel breaks BEFORE counting. With All it
                    // therefore fails; with Any it also fails. Do not silently turn it into true.
                    if (conditions.Length == 1 && condition.Type == LiveTimelinePropsSettings.PropsConditionType.Default) break;
                    bool match;
                    switch (condition.Type)
                    {
                        case LiveTimelinePropsSettings.PropsConditionType.CharaPosition: match = actorIndex == condition.Value; break;
                        case LiveTimelinePropsSettings.PropsConditionType.CharaId: match = charaId == condition.Value; break;
                        case LiveTimelinePropsSettings.PropsConditionType.DressId: match = dressId == condition.Value; break;
                        default: match = true; break;
                    }
                    if (match) count++;
                }
                bool satisfied = conditionGroup.satisfiesAllConditions ? count >= conditions.Length : count > 0;
                // First SATISFIED group decides, including exclusion. Invalid is not a skip.
                if (satisfied) return !conditionGroup.IsInvalid;
            }
            return false;
        }

        public static void SelectIds(LiveTimelinePropsSettings.PropsDataGroup group, int gender, out int major, out int minor)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            major = group.charaPropsMajorId; minor = group.charaPropsMinorId;
            // ApplyLoadPropsId0x4E233F0. Pure per-context equivalent avoids mutable shared
            // gender state when two actors resolve the same worksheet data.
            if (!group.isCharaProps || !group.isUseGenderDiffPropsId) return;
            if (gender == 1 && group.MaleCharaPropsMajorId > 0)
            { major = group.MaleCharaPropsMajorId; minor = group.MaleCharaPropsMinorId; }
            else if (gender == 2 && group.FemaleCharaPropsMajorId > 0)
            { major = group.FemaleCharaPropsMajorId; minor = group.FemaleCharaPropsMinorId; }
        }

        public static string AssetKey(LiveTimelinePropsSettings.PropsDataGroup group, int gender)
        {
            SelectIds(group, gender, out int major, out int minor);
            // October ResourcePath0x339AF60/0x339A080/0x3381710/0x3380E70;
            // stringliterals327? actual literal indices3287,3290,3309,3407.
            if (!group.isCharaProps)
                return string.Format(CultureInfo.InvariantCulture, "3d/env/live/common/prop/pfb_env_live_cmn_prop{0}", group.propsName);
            string token = major.ToString("D4", CultureInfo.InvariantCulture) + "_" + minor.ToString("D2", CultureInfo.InvariantCulture);
            if (!group.IsToonProp) return "3d/chara/prop/prop" + token + "/pfb_chr_prop" + token;
            if (!group.IsRichProp) return "3d/chara/toonprop/toon_prop" + token + "/pfb_toon_prop" + token;
            return "3d/chara/richprop/rich_prop" + token + "/pfb_rich_prop" + token;
        }

        public static string ClothAssetKey(LiveTimelinePropsSettings.PropsDataGroup group, int gender)
        {
            SelectIds(group, gender, out int major, out int minor);
            string token = major.ToString("D4", CultureInfo.InvariantCulture) + "_" + minor.ToString("D2", CultureInfo.InvariantCulture);
            // Props.InitCySpring0x4D9FC50 selects TOON vs normal only; category0.
            return group.IsToonProp ? "3d/chara/toonprop/toon_prop" + token + "/clothes/pfb_toon_prop" + token + "_cloth00"
                : "3d/chara/prop/prop" + token + "/clothes/pfb_chr_prop" + token + "_cloth00";
        }

        public static string ResolveInstalledKey(IReadOnlyDictionary<string, UmaDatabaseEntry> assets, string nativeKey)
        {
            if (assets == null || nativeKey == null) return null;
            if (assets.TryGetValue(nativeKey, out var exact) && exact != null) return exact.Name;
            string found = null;
            foreach (var entry in assets)
                if (entry.Value != null && string.Equals(entry.Key, nativeKey, StringComparison.OrdinalIgnoreCase))
                {
                    if (found != null) throw new InvalidOperationException("Ambiguous case-normalized native props resource: " + nativeKey);
                    found = entry.Key;
                }
            return found;
        }
    }
}
