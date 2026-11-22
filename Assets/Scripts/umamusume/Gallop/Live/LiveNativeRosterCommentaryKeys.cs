using System;
using System.Collections.Generic;

namespace Gallop.Live.Cutt
{
    // Exact October serialized identities TDI28512/28513/28830; worksheet field
    // VoiceKeys at+0x3A8. Runtime data stays on its owned module, not a replaced worksheet.
    [Serializable]
    public sealed class LiveTimelineKeyVoiceData : LiveTimelineKey
    {
        [Serializable]
        public sealed class OverrideCueIdData
        {
            public enum OverrideType { None = 0, LiveVariationId = 1 }
            public OverrideType Type;
            public int TargetId;
            public int OverrideCueIdId;
        }
        public int CueId;
        public List<OverrideCueIdData> OverrideCueIdDataList = new List<OverrideCueIdData>();
    }

    [Serializable]
    public sealed class LiveTimelineKeyVoiceDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyVoiceData> { }
}
