using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-key MonitorControl data (decoded LiveTimelineKeyMonitorControlData, RVA 0x4A44FF0). The game drives a
    // floor "monitor" surface as a MATERIAL (StageController.UpdateMonitor RVA 0x49C94F0 sets _MonitorEnable /
    // _MonitorScale / _MonitorColor / _MonitorOffset + _SrcBlend/_DstBlend + a LightImageNo logo texture) — it is
    // MATERIAL-driven, NOT a Unity Projector (CustomProjector is the separate light-projection path).
    //
    // Song 1083: 1 group "MonitorA", 2 keys, intro-only (f0 dispID=1 -> f499 dispID=0), LightImageNo=0, BaseColor
    // black -> the channel is effectively INERT for 1083 (ported for fidelity + reuse on songs that DO use it).
    // UmaViewer routes OnUpdateMonitorControl -> StageController.UpdateMonitorControl -> the FloorMonitorController,
    // which renders the reference-calibrated floor light-pool (the visible deliverable; Part C).
    //
    // Field names mirror the decoded class so the .cutt deserializes by name (deserialization fidelity, like the
    // other ported channels). The ChangeUVSettingArray + ExtraContent tail fields are omitted (unused for 1083 and
    // not needed by the consumer) — the named core fields still deserialize.
    [Serializable]
    public class LiveTimelineKeyMonitorControlData : LiveTimelineKeyWithInterpolate
    {
        public Vector2 position;                 // monitor UV offset (-> _MonitorOffset)
        public Vector2 size = Vector2.one;       // monitor UV scale (-> _MonitorScale, x FilterTexScale)
        public int dispID;                       // active display id (>0 = on); 1083: 1 then 0
        public float speed = 1f;                 // animation playback speed
        public float blendFactor = 1f;           // composite opacity
        public Color colorFade = Color.white;    // fade colour multiplier
        public Color BaseColor = Color.black;    // base colour overlay (-> _MonitorColor)
        public int SrcBlendMode = 1;             // UnityEngine.Rendering.BlendMode (One)
        public int DstBlendMode = 0;             // (Zero)
        public int RenderQueueNo = 2000;
        public bool IsRenderQueue;
        public int DispID2;
        public float CrossFadeRate = 1f;
        public int LightImageNo = 1;             // logo/light texture id (0 for 1083 = none)
        public int LightImageNo2;
        public float FilterTexScale = 1f;

        public const int ATTR_MULTI = 0x10000;
        public const int ATTR_PLAY_REVERSE = 0x20000;
        public const int ATTR_USE_MONITOR_CAMERA = 0x40000;
        public const int ATTR_FORCED_USE_MONITOR_CAMERA = 0x80000;
        public const int ATTR_ENABLE_BLEND_MODE = 0x100000;

        public bool IsUseMonitorCamera => ((int)attribute & ATTR_USE_MONITOR_CAMERA) != 0;
        public bool IsEnabledBlendMode => ((int)attribute & ATTR_ENABLE_BLEND_MODE) != 0;
    }

    [Serializable]
    public class LiveTimelineKeyMonitorControlDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMonitorControlData>
    {
    }

    // Named timeline-group container (decoded; group label "MonitorA" for 1083). Mirrors LiveTimelineUVScrollLightData.
    [Serializable]
    public class LiveTimelineMonitorControlData : ILiveTimelineGroupDataWithName
    {
        private const string DEFAULT_NAME = "MonitorA";
        public LiveTimelineKeyMonitorControlDataList keys;
    }

    // Per-frame state pushed from AlterUpdate_MonitorControl into StageController.UpdateMonitorControl
    // (mirrors the decoded MonitorControlUpdateInfo). Co-located to avoid a separate file.
    public struct MonitorControlUpdateInfo
    {
        public Vector2 position;
        public Vector2 size;
        public int dispID;
        public Color colorFade;
        public Color baseColor;
        public float blendFactor;
        public int srcBlendMode;
        public int dstBlendMode;
        public bool isEnabledBlendMode;
        public float filterTexScale;
        public float progressTime;

        public bool IsEnabled => dispID > 0;
    }

    public delegate void MonitorControlUpdateInfoDelegate(ref MonitorControlUpdateInfo info, int nameHash);
}
