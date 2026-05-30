using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-keyframe prop render block. Field names/order mirror the game
    // (dump.cs:777313 LiveTimelineKeyPropsData) so Unity deserializes the .cutt
    // bundle by name. Consumed by PropsManager.ApplyPropsUpdateInfo.
    [Serializable]
    public class LiveTimelineKeyPropsData : LiveTimelineKeyWithInterpolate
    {
        public int settingFlags;                        // which chara positions (20-bit mask)
        public int propsID;                             // index into the per-chara prop list; -1 == all
        public bool rendererEnable;
        public bool IsVisibleAttachedCharaLinked;
        public bool AutoSwitchLayerOnMirrorRendering;
        public Color color;
        public Color rootColor;
        public Color tipColor;
        public float colorPower;
        public bool IsApplyAnimation;
        public bool IsApplyReserveWarming;
        public AnimationClip AnimationClip;
        public float StartAnimationTime;
        public int AnimationHeadFrame;
        public Color ToonDarkColor;
        public Color ToonBrightColor;
        public bool IsCastShadow;
        public bool IsCastShadowForced;
        [SerializeField] public Vector3 _directionalLightAngle;
        public bool IsUpdateOutline;
        public float OutlineWidth;
        public Color OutlineColor;
        public bool IsEmissive;
        public Color EmissiveColor;
        public float EmissiveScrollTimeScale;
        public float EmissiveScrollEnergyScale;
        public Quaternion DirectionalLightRotation;
        public string AnimationClipName;
    }

    [Serializable]
    public class LiveTimelineKeyPropsDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyPropsData>
    {
    }

    // Group wrapper (one per "PropsFlags"/center/other bucket). dump.cs:785138.
    [Serializable]
    public class LiveTimelinePropsData : ILiveTimelineGroupDataWithName
    {
        private const string default_name = "Props";
        public LiveTimelineKeyPropsDataList keys;
    }
}
