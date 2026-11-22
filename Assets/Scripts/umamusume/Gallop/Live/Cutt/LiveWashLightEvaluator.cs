using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    [Serializable] public sealed class LiveTimelineKeyWashLightData : LiveTimelineKeyWithInterpolate
    {
        public float RaycastDistance, CameraProjectionSide, CameraProjectionColorPower;
        public bool IsEnabledRaycast => ((int)attribute & 65536) != 0;
    }
    [Serializable] public sealed class LiveTimelineKeyWashLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyWashLightData> { }
    [Serializable] public sealed class LiveTimelineWashLightData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyWashLightDataList keys;
        [SerializeField] private bool _isAllSettings;
        public bool IsAllSettings { get => _isAllSettings; set => _isAllSettings = value; }
    }
    public struct WashLightUpdateInfo
    {
        public int NameHash;
        public bool IsEnabledRaycast;
        public float RaycastDistance;
        public bool IsAllSettings;
        public float CameraProjectionSide, CameraProjectionColorPower;
    }
    public static class LiveWashLightEvaluator
    {
        // October AlterUpdate_WashLight0x4DE4890; flags hold current, numeric fields interpolate.
        public static WashLightUpdateInfo Evaluate(LiveTimelineWashLightData group,
            LiveTimelineKeyWashLightData current, LiveTimelineKeyWashLightData next, int frame)
        {
            if (group == null || current == null) throw new ArgumentNullException();
            float t = next != null && next.interpolateType != LiveCameraInterpolateType.None
                ? LiveTimelineControl.CalculateInterpolationValue(current, next, frame) : 0f;
            return new WashLightUpdateInfo
            {
                NameHash = LiveBgColor2Evaluator.NameHash(group.name), IsAllSettings = group.IsAllSettings,
                IsEnabledRaycast = current.IsEnabledRaycast,
                RaycastDistance = next != null ? Mathf.LerpUnclamped(current.RaycastDistance, next.RaycastDistance, t) : current.RaycastDistance,
                CameraProjectionSide = next != null ? Mathf.LerpUnclamped(current.CameraProjectionSide, next.CameraProjectionSide, t) : current.CameraProjectionSide,
                CameraProjectionColorPower = next != null ? Mathf.LerpUnclamped(current.CameraProjectionColorPower, next.CameraProjectionColorPower, t) : current.CameraProjectionColorPower
            };
        }
    }
}
