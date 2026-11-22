using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // October dump.cs TypeDefIndex28351/28756. These offsets are camera-local height
    // corrections, not layer culling flags (AlterUpdate_CameraLayer0x4DC4EB0).
    [Serializable]
    public class LiveTimelineKeyCameraLayerData : LiveTimelineKeyWithInterpolate
    {
        public Vector3 offsetMaxPosition;
        public Vector3 offsetMinPosition;
    }

    [Serializable]
    public class LiveTimelineKeyCameraLayerDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyCameraLayerData> { }

    public sealed class LiveCameraLayerState
    {
        public Vector3 Minimum { get; private set; }
        public Vector3 Difference { get; private set; }

        public bool Evaluate(LiveTimelineKeyCameraLayerDataList keys, int frame, TimelinePlayerMode mode)
        {
            if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(mode)) return false;
            LiveTimelineControl.FindTimelineKey(out var current, out var following, keys, frame);
            if (!(current is LiveTimelineKeyCameraLayerData key)) return false;
            Vector3 minimum = key.offsetMinPosition, maximum = key.offsetMaxPosition;
            if (following is LiveTimelineKeyCameraLayerData next && next.interpolateType != LiveCameraInterpolateType.None)
            {
                float ratio = LiveTimelineControl.CalculateInterpolationValue(key, next, frame);
                minimum = Vector3.LerpUnclamped(minimum, next.offsetMinPosition, ratio);
                maximum = Vector3.LerpUnclamped(maximum, next.offsetMaxPosition, ratio);
            }
            Minimum = minimum; Difference = maximum - minimum;
            return true;
        }

        public Vector3 Offset(float height)
        {
            // Matching binary0x4DEB097/0x4DEB0A4 uses130/60, not metadata127/55.
            return height > 0 ? Minimum + Difference * ((height - 130f) / 60f) : Vector3.zero;
        }

        public static void Apply(Transform camera, ref Vector3 lookAt, Vector3 positionOffset, Vector3 lookAtOffset)
        {
            // Native0x4DC0883..0x4DC09D8: rotate both offsets using initial unrolled aim;
            // move camera, offset target, re-aim, THEN CameraRoll runs. Never accumulate here.
            Quaternion aim = camera.rotation;
            camera.position += aim * positionOffset;
            lookAt += aim * lookAtOffset;
            camera.LookAt(lookAt, Vector3.up);
        }

        public void Reset() { Minimum = Difference = Vector3.zero; }
    }
}
