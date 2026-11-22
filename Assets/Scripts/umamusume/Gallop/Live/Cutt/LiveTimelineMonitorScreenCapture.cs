using System;

namespace Gallop.Live.Cutt
{
    // Exact ScreenCaptureDataList element schema, October TDI28488/28839. Distinct from
    // monitor RT feedback and multicamera Single: this channel captures named still images.
    [Serializable]
    public sealed class LiveTimelineKeyScreenCaptureData : LiveTimelineKey
    {
        public int CaptureId;
        public float CaptureScale = .5f; // ctor0x4E1E632, float bits0x3F000000.
    }
    [Serializable]
    public sealed class LiveTimelineKeyScreenCaptureDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyScreenCaptureData> { }

    public sealed class LiveMonitorScreenCaptureEvaluator
    {
        private int lastFrame = -1;
        public void Reset() => lastFrame = -1;
        public bool Evaluate(LiveTimelineKeyScreenCaptureDataList keys, int frame, Action<int, float> capture)
        {
            if (keys == null || capture == null) return false;
            // AlterUpdate_ScreenCapture0x4DDF7E0 has no Disable/play-mode test. Selected key.frame
            // suppresses repeats; selecting another key and returning is allowed to request again.
            LiveTimelineControl.FindTimelineKey(out var current, out _, keys, frame);
            if (!(current is LiveTimelineKeyScreenCaptureData key) || lastFrame == key.frame) return false;
            capture(key.CaptureId, key.CaptureScale); lastFrame = key.frame; return true;
        }
    }
}
