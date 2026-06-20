using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Screen-fade key (LiveTimelineKeyDataType.Fade = 40). A full-screen colour overlay composited on top of
    // everything (intro black-in / outro fade / transition flashes). Ported from the decoded
    // LiveTimelineKeyFadeData — the only field is the overlay colour (alpha = opacity). 1083: 3 keys.
    [Serializable]
    public class LiveTimelineKeyFadeData : LiveTimelineKeyWithInterpolate
    {
        public Color fadeColor; // 0x30
    }

    [Serializable]
    public class LiveTimelineKeyFadeDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyFadeData>
    {
    }

    public struct FadeUpdateInfo
    {
        public Color fadeColor;
    }

    public delegate void FadeUpdateInfoDelegate(ref FadeUpdateInfo info);
}
