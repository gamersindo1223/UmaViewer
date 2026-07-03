// Gallop.CutIn.Cutt FOV-offset channel (dump_windows.cs @495103-495131). Fields verbatim from dump.cs.
using System;

namespace Gallop.CutIn.Cutt
{
    [Serializable]
    public class TimelineKeyFovOffsetData : TimelineKeyWithInterpolate
    {
        public bool IsFixedOrthoSizeByFovOffset;

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.FovOffset;
    }

    [Serializable]
    public class TimelineKeyFovOffsetDataList : TimelineKeyDataListTemplate<TimelineKeyFovOffsetData> { }

    [Serializable]
    public class TimelineFovOffset
    {
        public TimelineKeyFovOffsetDataList DataList;
    }
}
