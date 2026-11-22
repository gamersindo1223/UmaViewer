using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live.Cutt
{
    // October dump.cs TDI28445/28851; native constructors 0x4E1D500/0x4E2D560.
    [Serializable]
    public sealed class LiveTimelineKeyMonitorControlData : LiveTimelineKeyWithInterpolate
    {
        [Serializable]
        public sealed class ChangeUVSetting
        {
            [Serializable]
            public sealed class ChangeUVSettingCondition
            {
                public bool IsCheck;
                public int CharaId;
                public int DressId;
            }
            public bool IsChangeUVSetting;
            public int DispID = -1;
            public ChangeUVSettingCondition[] ConditionArray;
        }
        public enum ExtraContent { None = 0, ChampionsMeetingLogo = 1, ChampionsMeetingGoal = 2 }

        public Vector2 position;
        public Vector2 size = Vector2.one;
        public int dispID;
        public float speed = 1f;
        public string outputTextureLabel = "";
        public int playStartOffsetFrame;
        public float blendFactor = 1f;
        public Color colorFade = Color.white;
        public Color BaseColor = Color.clear;
        public BlendMode SrcBlendMode = BlendMode.One;
        public BlendMode DstBlendMode = BlendMode.Zero;
        public int RenderQueueNo = 2000;
        public bool IsRenderQueue;
        public int DispID2;
        public float CrossFadeRate;
        public int LightImageNo;
        public int LightImageNo2;
        public float FilterTexScale = 1f;
        public ChangeUVSetting[] ChangeUVSettingArray = new ChangeUVSetting[1];
        public ExtraContent extraContent;

        public bool IsMultiFlag => ((int)attribute & 0x10000) != 0;
        public bool IsReversePlayFlag => ((int)attribute & 0x20000) != 0;
        public bool IsMonitorCameraFlag => ((int)attribute & 0x40000) != 0;
        public bool IsForcedUseMonitorCamera => ((int)attribute & 0x80000) != 0;
        public bool IsEnabledBlendMode => ((int)attribute & 0x100000) != 0;
    }

    [Serializable]
    public sealed class LiveTimelineKeyMonitorControlDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMonitorControlData> { }

    [Serializable]
    public sealed class LiveTimelineMonitorControlData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyMonitorControlDataList keys = new LiveTimelineKeyMonitorControlDataList();
        [SerializeField] private Vector2Int _aspectRatio = new Vector2Int(16, 9);
        public Vector2Int AspectRatio { get => _aspectRatio; set => _aspectRatio = value; }
    }

    // Exact TDI28547 field set. UseMonitorCameraIndex is an OUTPUT of the material consumer.
    public struct MonitorControlUpdateInfo
    {
        public float progressTime;
        public int TimelineNameHash;
        public Vector2 pos, size;
        public bool multiFlag;
        public int dispID;
        public float speed;
        public string textureLabel;
        public bool reversePlayFlag;
        public int playStartOffsetFrame;
        public float blendFactor;
        public Color colorFade, BaseColor;
        public bool IsUseMonitorCamera, IsForcedUseMonitorCamera, IsRenderQueue;
        public int RenderQueueNo, DispID2;
        public float FilterTexScale;
        public LiveTimelineKeyMonitorControlData.ChangeUVSetting[] ChangeUVSettingArray;
        public int LightImageNo, LightImageNo2;
        public float CrossFadeRate;
        public LiveTimelineKeyMonitorControlData.ExtraContent ExtraContent;
        public float AspectRatio;
        public bool IsEnabledBlendMode;
        public BlendMode SrcBlendMode, DstBlendMode;
        public int UseMonitorCameraIndex;
    }
    public delegate void MonitorControlUpdateInfoDelegate(ref MonitorControlUpdateInfo info);
}
