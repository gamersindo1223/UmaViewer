using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Windows dump: key types 26574/26632, group types 27095/27096.
    // Keep the four key fields in native order (0x30, 0x3C, 0x48, 0x54).
    [Serializable]
    public class LiveTimelineKeyMobControlData : LiveTimelineKeyWithInterpolate
    {
        public Vector3 Position = Vector3.zero;
        public Vector3 Angle = Vector3.zero;
        public Vector3 Scale = Vector3.one;
        public Quaternion Rotation = Quaternion.identity;

        // 0x47ECC10 returns 93; this port's enum says 84. Bind by channel name,
        // not a cross-version ordinal. The inherited dataType field is a port convention.
        // Defaults: 0x4A44B60 reads VECTOR3_ZERO, VECTOR3_ONE, QUATERNION_IDENTITY.
        public LiveTimelineKeyMobControlData()
        {
            dataType = LiveTimelineDefine.LiveTimelineKeyDataType.MobControl;
        }

        // 0x4A44AF0 -> Internal_FromEulerRad(Angle * Deg2Rad): Unity's Z-X-Y order.
        // The repository base lacks virtual OnLoad; the timeline owner must call this.
        public void OnLoad(LiveTimelineControl timelineControl)
        {
            Rotation = Quaternion.Euler(Angle);
        }
    }

    [Serializable]
    public class LiveTimelineKeyCyalumeControlData : LiveTimelineKeyWithInterpolate
    {
        public Vector3 Position = Vector3.zero;
        public Vector3 Angle = Vector3.zero;
        public Vector3 Scale = Vector3.one;
        public Quaternion Rotation = Quaternion.identity;

        // 0x47ECCF0 returns 94; the port's named channel has ordinal 85.
        // Bind by name rather than injecting a foreign version's ordinal.
        // Defaults: 0x4A141D0; same cached math constants as the mob key constructor.
        public LiveTimelineKeyCyalumeControlData()
        {
            dataType = LiveTimelineDefine.LiveTimelineKeyDataType.CyalumeControl;
        }

        // 0x4A14160. Rotation is a load-time cache, not an extra Euler rotation.
        public void OnLoad(LiveTimelineControl timelineControl)
        {
            Rotation = Quaternion.Euler(Angle);
        }
    }

    [Serializable]
    public class LiveTimelineKeyMobControlDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMobControlData> { }

    [Serializable]
    public class LiveTimelineKeyCyalumeControlDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyCyalumeControlData> { }

    [Serializable]
    public class LiveTimelineMobControlData : ILiveTimelineGroupDataWithName
    {
        private const string default_name = "Mob Control";
        public int GroupIndex = 1;
        public LiveTimelineKeyMobControlDataList Keys = new LiveTimelineKeyMobControlDataList();

        // 0x4A53880: index 1, new list, named-group constructor (0x4A4DBF0).
        public LiveTimelineMobControlData() { name = default_name; }
        public ILiveTimelineKeyDataList GetKeyList() { return Keys; }
    }

    [Serializable]
    public class LiveTimelineCyalumeControlData : ILiveTimelineGroupDataWithName
    {
        private const string default_name = "Cyalume Control";
        public int GroupIndex = 1;
        public LiveTimelineKeyCyalumeControlDataList Keys = new LiveTimelineKeyCyalumeControlDataList();

        // 0x4A4FCE0: index 1, new list, named-group constructor.
        public LiveTimelineCyalumeControlData() { name = default_name; }
        public ILiveTimelineKeyDataList GetKeyList() { return Keys; }
    }

    // dump.cs 28576 / dump_windows.cs 26764: offsets 0, 4, 0x10, 0x20.
    public struct MobCyalumeUpdateInfo
    {
        public int GroupIndex;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Scale;
    }

    public delegate void MobControlUpdateInfoDelegate(ref MobCyalumeUpdateInfo updateInfo);
    public delegate void CyalumeControlUpdateInfoDelegate(ref MobCyalumeUpdateInfo updateInfo);

    public static class CrowdControlSampling
    {
        // The caller supplies the native CalcInterpolateValue result. Key search, track
        // enablement and easing remain with LiveTimelineControl, not this renderer helper.
        public static MobCyalumeUpdateInfo Sample(int groupIndex, LiveTimelineKeyMobControlData current,
            LiveTimelineKeyMobControlData next, float interpolation)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            var info = MakeInfo(groupIndex, current.Position, current.Rotation, current.Scale);
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
                Interpolate(ref info, next.Position, next.Rotation, next.Scale, interpolation);
            return info;
        }

        public static MobCyalumeUpdateInfo Sample(int groupIndex, LiveTimelineKeyCyalumeControlData current,
            LiveTimelineKeyCyalumeControlData next, float interpolation)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            var info = MakeInfo(groupIndex, current.Position, current.Rotation, current.Scale);
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
                Interpolate(ref info, next.Position, next.Rotation, next.Scale, interpolation);
            return info;
        }

        private static MobCyalumeUpdateInfo MakeInfo(int groupIndex, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            return new MobCyalumeUpdateInfo { GroupIndex = groupIndex, Position = position, Rotation = rotation, Scale = scale };
        }

        private static void Interpolate(ref MobCyalumeUpdateInfo info, Vector3 position, Quaternion rotation,
            Vector3 scale, float interpolation)
        {
            // AlterUpdate_MobControl 0x49E4E50 / CyalumeControl 0x49D8C30:
            // componentwise (next-current)*t+current, then Quaternion.Lerp (0x5848060).
            // Deliberately NOT Lerp-clamped vectors, Slerp, or Euler interpolation.
            info.Position = (position - info.Position) * interpolation + info.Position;
            info.Scale = (scale - info.Scale) * interpolation + info.Scale;
            info.Rotation = Quaternion.Lerp(info.Rotation, rotation, interpolation);
        }
    }
}
