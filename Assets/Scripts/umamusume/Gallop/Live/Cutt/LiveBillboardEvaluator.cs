using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // October dump.cs TypeDefIndex28345/28810/28898. Names are serialized protocol,
    // not a camera-position channel: billboardList selects automatic versus manual rotation.
    [Serializable]
    public class LiveTimelineKeyBillboardData : LiveTimelineKeyWithInterpolate
    {
        public bool manualAngle;
        public Vector3 angle;
        public Quaternion manualRotation;

        public LiveTimelineKeyBillboardData() { dataType = LiveTimelineKeyDataType.Billboard; }

        // Native0x4E03500 always rebuilds the cached quaternion from authored Euler degrees.
        public void OnLoad(LiveTimelineControl timelineControl) { manualRotation = Quaternion.Euler(angle); }
    }

    [Serializable]
    public class LiveTimelineKeyBillboardDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyBillboardData> { }

    [Serializable]
    public class LiveTimelineBillboardData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyBillboardDataList keys;
        public ILiveTimelineKeyDataList GetKeyList() { return keys; }
    }

    // October dump.cs TypeDefIndex28575; nodeHash is UTF8 FNV-1, not Animator.StringToHash.
    public struct BillboardUpdateInfo
    {
        public int nodeHash;
        public bool enableManualAngle;
        public Quaternion manualRotation;
    }

    public delegate void BillboardUpdateInfoDelegate(ref BillboardUpdateInfo updateInfo);

    public static class LiveBillboardEvaluator
    {
        public static bool TryEvaluate(string nativeGroupName, LiveTimelineKeyBillboardDataList keys,
            int frame, TimelinePlayerMode playMode, out BillboardUpdateInfo result)
        {
            result = default;
            // AlterUpdate_Billboard0x4DC39C0 tests list Disable/play mode, not key.attribute.
            // No update means hold the owner's last state; do not synthesize an automatic key.
            if (nativeGroupName == null || keys == null
                || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                || !keys.EnablePlayModeTimeline(playMode)) return false;
            var found = keys.FindKeyCached(frame, true);
            if (!(found.key is LiveTimelineKeyBillboardData current)) return false;
            var next = keys.At(found.index + 1) as LiveTimelineKeyBillboardData;
            result = EvaluateKey(LiveBgColor2Evaluator.NameHash(nativeGroupName), current, next, frame);
            return true;
        }

        public static BillboardUpdateInfo EvaluateKey(int nativeNameHash, LiveTimelineKeyBillboardData current,
            LiveTimelineKeyBillboardData next, int frame)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            // The viewer does not run native OnLoad for every key. Rebuild its exact cached
            // value without mutating the imported asset or trusting a stale serialized cache.
            Quaternion rotation = Quaternion.Euler(current.angle);
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
            {
                float ratio = LiveTimelineControl.CalculateInterpolationValue(current, next, frame);
                // 0x4DC3CF6 -> 0x4DC3D21: NEXT-key interpolation, Quaternion.Lerp (clamped).
                // Euler lerp, Slerp, and LerpUnclamped are different native contracts.
                rotation = Quaternion.Lerp(rotation, Quaternion.Euler(next.angle), ratio);
            }
            return new BillboardUpdateInfo
            {
                nodeHash = nativeNameHash,
                enableManualAngle = current.manualAngle,
                manualRotation = rotation
            };
        }
    }
}
