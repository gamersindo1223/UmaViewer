using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    [System.Serializable]
    public class FacialPartsData
    {
        public int FacialPartsId;
        public int WeightPer;
    }

    [System.Serializable]
    public class LiveTimelineKeyLipSyncData : LiveTimelineKey
    {
        // October metadata TDI28427/28428: key list at +0x40, Int32 id/mask entries.
        [System.Serializable]
        public class SongPartVariationLipSyncTarget
        {
            public int SongPartVariationId;
            public LiveCharaPositionFlag PositionFlag;
        }

        public LiveCharaPositionFlag character;
        public List<SongPartVariationLipSyncTarget> SongPartVariationTargetFlagList =
            new List<SongPartVariationLipSyncTarget>(); // Native constructor 0x4E1CE40.
        public int facialId;
        public int weight;
        public int speed;
        public int time;
        public FacialPartsData[] facialPartsDataArray; // 0x30
        public DrivenKeyComponent.InterpolateType interpolateType; // 0x38

        public bool HasSongPartVariationTargetFlag => SongPartVariationTargetFlagList.Count > 0;

        // October GetCharacterFlag 0x4E1CD80: zero bypasses; first exact nonzero match replaces.
        // Null lists/visited entries retain the native malformed-data failure, not silent fallback.
        public LiveCharaPositionFlag GetCharacterFlag(int songPartVariationId)
        {
            if (songPartVariationId != 0 && HasSongPartVariationTargetFlag)
            {
                foreach (var target in SongPartVariationTargetFlagList)
                    if (target.SongPartVariationId == songPartVariationId)
                        return target.PositionFlag;
            }
            return character;
        }
    }

    [System.Serializable]
    public class LiveTimelineKeyLipSyncDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyLipSyncData>
    {

    }
}
