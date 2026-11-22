using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // October TDI28437/28792/28925; exact per-mirror worksheet identity.
    [Serializable]
    public sealed class LiveTimelineKeyMirrorReflectionData : LiveTimelineKeyWithInterpolate
    {
        public bool EnableKey;
        public bool EnableMirror;
        public bool EnableBgLayer;
        public bool Enable3dLayer;
        public bool IsToonMirror;
        public float MirrorReflectionRate = 1f; // Native .ctor0x4E1D160; remaining fields stay zero.
        public LiveCharaPositionFlag TargetChara;
        public bool EnableCharaHead;
        public LiveCharaPositionFlag TargetCharaHead;

        public LiveTimelineKeyMirrorReflectionData() { dataType = LiveTimelineKeyDataType.MirrorReflection; }
    }

    [Serializable]
    public sealed class LiveTimelineKeyMirrorReflectionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMirrorReflectionData> { }

    [Serializable]
    public sealed class LiveTimelineMirrorReflectionData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyMirrorReflectionDataList keys = new LiveTimelineKeyMirrorReflectionDataList();
        [SerializeField] private LiveTimelineDefine.MirrorReflectionBaseCameraType _baseCameraType;
        [SerializeField] private int _baseCameraIndex;
        public LiveTimelineDefine.MirrorReflectionBaseCameraType BaseCameraType
        {
            get => _baseCameraType;
            set => _baseCameraType = value; // Native setter0x637320.
        }
        public int BaseCameraIndex
        {
            get => _baseCameraIndex;
            set => _baseCameraIndex = value; // Native setter0x82C4E0.
        }
        public LiveTimelineMirrorReflectionData() { name = "MirrorReflection"; } //0x4E2D230.
        public ILiveTimelineKeyDataList GetKeyList() => keys;
    }

    public static class LiveMirrorReflectionEvaluator
    {
        // AlterUpdate_MirrorReflection0x4DD4D80: integer current-key lookup, seconds-based
        // rate interpolation; all source-camera, layer and character flags hold the current key.
        public static bool TryEvaluate(LiveTimelineMirrorReflectionData group, int frame, float time,
            TimelinePlayerMode mode, out LiveTimelineControl.MirrorReflectionUpdateInfo info)
        {
            info = default;
            var keys = group?.keys;
            if (keys?.thisList == null || keys.Count == 0 || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                || !keys.EnablePlayModeTimeline(mode)) return false;
            LiveTimelineControl.FindTimelineKey(out var current, out var next, keys, frame);
            if (!(current is LiveTimelineKeyMirrorReflectionData key) || !key.EnableKey) return false;
            float rate = key.MirrorReflectionRate;
            if (next is LiveTimelineKeyMirrorReflectionData following && following.EnableKey
                && (following.attribute & LiveTimelineKeyAttribute.Disable) == 0)
            {
                float ratio = LiveTimelineControl.CalculateInterpolationValue(key, following, time * LiveTimelineControl.kTargetFpsF);
                rate = (following.MirrorReflectionRate - rate) * ratio + rate;
            }
            info = new LiveTimelineControl.MirrorReflectionUpdateInfo
            {
                TimelineNameHash = LiveBgColor2Evaluator.NameHash(group.name),
                BaseCameraType = group.BaseCameraType,
                BaseCameraIndex = group.BaseCameraIndex,
                EnableMirror = key.EnableMirror,
                EnableBgLayer = key.EnableBgLayer,
                Enable3dLayer = key.Enable3dLayer,
                IsToonMirror = key.IsToonMirror,
                MirrorReflectionRate = rate,
                TargetChara = key.TargetChara,
                EnableCharaHead = key.EnableCharaHead,
                TargetCharaHead = key.TargetCharaHead
            };
            return true;
        }
    }
}
