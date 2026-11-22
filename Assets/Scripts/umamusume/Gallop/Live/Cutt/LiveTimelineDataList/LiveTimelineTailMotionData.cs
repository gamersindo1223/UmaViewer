using System;
using System.Collections.Generic;

namespace Gallop.Live.Cutt
{
    // Named artifacts/dump.cs: TypeDefIndex 28495, 28764. Constructor 0x4E1E920
    // initializes PlaySpeed=1. This is a discrete channel, not an interpolated force.
    [Serializable]
    public sealed class LiveTimelineKeyTailMotionData : LiveTimelineKey
    {
        public const int TAIL_MOTION_STARTINDEX = 0;
        public const int TAIL_MOTION_ENDINDEX = 10;
        public bool UseTailRandomMotion;
        public int MotionIndex;
        public float PlaySpeed = 1f;
        public bool IsTimescaleDisabled;

        public LiveTimelineKeyTailMotionData()
        {
            dataType = LiveTimelineDefine.LiveTimelineKeyDataType.TailMotion;
        }
    }

    [Serializable]
    public sealed class LiveTimelineKeyTailMotionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyTailMotionData>
    {
        public int TailMotionPrevFrame;
        public float TailMotionPrevFrameAnimationTime;

        // 0x4E2C790: preserve authored indices, including unsupported ones for diagnostics.
        // Neither the editor's ENDINDEX nor the song ID is a runtime list bound.
        public HashSet<int> GetRandomTailMotionIndex()
        {
            var indices = new HashSet<int>();
            if (thisList != null)
                foreach (var key in thisList)
                    if (key != null && key.UseTailRandomMotion) indices.Add(key.MotionIndex);
            return indices;
        }
    }

    [Serializable]
    public sealed class LiveTimelineFacialTailData
    {
        public LiveTimelineKeyTailMotionDataList tailMotionKeys;
    }

    /// <summary>
    /// Narrow deserialization companion for an existing worksheet. Keep these objects alive;
    /// pass their lists directly to the adapters rather than constructing keys each update.
    /// Main integration can instead add the same native fields to its worksheet/facial schemas.
    /// </summary>
    [Serializable]
    public sealed class LiveTimelineSpringTracks
    {
        public LiveTimelineKeyTailMotionDataList tailMotionDataList;
        public LiveTimelineFacialTailData facial1Set;
        public LiveTimelineFacialTailData[] other4FacialArray;
        public LiveTimelineCharaWindData charaWind;

        // GetFacialData 0x4DEBD20: caller supplies the RESOLVED facial index, after the
        // worksheet's character-to-facial mapping. 0 is facial1Set; n>0 is other[n-1].
        // AlterUpdate_FacialData 0x4DCC172 consumes facial.tailMotionKeys, NOT the global
        // tailMotionDataList. Never use that legacy carrier as a blanket fallback.
        public LiveTimelineKeyTailMotionDataList GetFacialTailTrack(int facialIndex)
        {
            if (facialIndex == 0) return facial1Set?.tailMotionKeys;
            int index = facialIndex - 1;
            return index >= 0 && other4FacialArray != null && index < other4FacialArray.Length
                ? other4FacialArray[index]?.tailMotionKeys : null;
        }
    }
}
