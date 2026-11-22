using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Exact October field order: position extends CameraPositionData; look-at adds no fields.
    [Serializable]
    public sealed class LiveTimelineKeyEyeCameraPositionData : LiveTimelineKeyCameraPositionData
    {
        public bool IsEnabled;
        public float Power = .5f; // ctor0x4E07CA5.
        public float Roll;
        public float Fov = 30f; // ctor0x4E07CAF.
        public LiveCameraCullingLayer CullingMask;
        public Texture2D MaskTexture;
    }
    [Serializable]
    public sealed class LiveTimelineKeyEyeCameraLookAtData : LiveTimelineKeyCameraLookAtData { }
    [Serializable]
    public sealed class LiveTimelineKeyEyeCameraPositionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyEyeCameraPositionData> { }
    [Serializable]
    public sealed class LiveTimelineKeyEyeCameraLookAtDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyEyeCameraLookAtData> { }
    [Serializable]
    public sealed class LiveTimelineEyeCameraPositionData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyEyeCameraPositionDataList keys;
        [SerializeField] private int _characterIndex;
        public int CharacterIndex { get => _characterIndex; set => _characterIndex = value; }
    }
    [Serializable]
    public sealed class LiveTimelineEyeCameraLookAtData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyEyeCameraLookAtDataList keys;
    }

    public readonly struct LiveNativeEyeCameraLookAt
    {
        public readonly Vector3 Target;
        public readonly Quaternion Rotation;
        public readonly float Scale;
        public LiveNativeEyeCameraLookAt(Vector3 target, Quaternion rotation, float scale)
        { Target = target; Rotation = rotation; Scale = scale; }
    }

    public static class LiveNativeEyeCameraEvaluator
    {
        public static bool Admitted(ILiveTimelineKeyDataList list, TimelinePlayerMode mode)
            => list != null && list.Count > 0 && !list.HasAttribute(LiveTimelineKeyDataListAttr.Disable) && list.EnablePlayModeTimeline(mode);

        // Call once for each admitted position group, then its SAME ORDINAL look-at group.
        // Character target is positionGroup.CharacterIndex, never look-at name/ordinal.
        // Native pose interpolation uses currentTime*60 while Fov/Roll/Power use integer frame.
        public static LiveNativeEyeReflectionState Position(LiveTimelineKeyEyeCameraPositionData key,
            LiveTimelineKeyEyeCameraPositionData next, int frame, float time, int oldFrame, float deltaTimeRatio,
            Vector3 previousPosition, Quaternion previousRotation, Func<LiveTimelineKeyCameraPositionData, Vector3> value,
            Func<LiveCameraCullingLayer, int> culling, float previousLocalScale = 1f)
        {
            if (key == null || value == null || culling == null) throw new ArgumentNullException("Native eye camera inputs are required.");
            bool interpolate = next != null && next.interpolateType != LiveCameraInterpolateType.None;
            float poseT = interpolate ? LiveTimelineControl.CalculateInterpolationValue(key, next, time * 60f) : 0f;
            float parameterT = interpolate ? LiveTimelineControl.CalculateInterpolationValue(key, next, frame) : 0f;
            Vector3 position = value(key);
            if (interpolate) position = Interpolate(position, value(next), next.bezierPoints, poseT, next.necessaryToUseNewBezierCalcMethod);
            if (Delay(key, frame, oldFrame)) position = Vector3.Slerp(previousPosition, position, key.traceSpeed * deltaTimeRatio);
            return new LiveNativeEyeReflectionState
            {
                Enabled = key.IsEnabled, WorldPosition = position, WorldRotation = previousRotation, LocalScale = previousLocalScale,
                FieldOfView = interpolate ? Mathf.LerpUnclamped(key.Fov, next.Fov, parameterT) : key.Fov,
                Roll = interpolate ? Mathf.LerpUnclamped(key.Roll, next.Roll, parameterT) : key.Roll,
                Power = interpolate ? Mathf.LerpUnclamped(key.Power, next.Power, parameterT) : key.Power,
                NearClipPlane = key.nearClip, FarClipPlane = key.farClip,
                CullingMask = culling(key.CullingMask), MaskTexture = key.MaskTexture
            };
        }
        public static LiveNativeEyeCameraLookAt LookAt(LiveTimelineKeyEyeCameraLookAtData key,
            LiveTimelineKeyEyeCameraLookAtData next, int frame, float time, int oldFrame, float deltaTimeRatio,
            Vector3 cameraPosition, Quaternion previousRotation, float roll,
            Func<LiveTimelineKeyCameraLookAtData, Vector3, Vector3> value, Func<LiveTimelineKeyCameraLookAtData, float> scale)
        {
            if (key == null || value == null || scale == null) throw new ArgumentNullException("Native eye look-at inputs are required.");
            bool interpolate = next != null && next.interpolateType != LiveCameraInterpolateType.None;
            float t = interpolate ? LiveTimelineControl.CalculateInterpolationValue(key, next, time * 60f) : 0f;
            Vector3 target = value(key, cameraPosition);
            if (interpolate) target = Interpolate(target, value(next, next.HasBezier() ? Vector3.zero : cameraPosition),
                next.bezierPoints, t, next.necessaryToUseNewBezierCalcMethod);
            if (Delay(key, frame, oldFrame))
            {
                Vector3 direction = target - cameraPosition; float distance = direction.magnitude;
                if (distance >= float.Epsilon) target = cameraPosition + Vector3.Slerp(previousRotation * Vector3.forward,
                    direction / distance, key.traceSpeed * deltaTimeRatio) * distance;
            }
            Vector3 look = target - cameraPosition;
            Quaternion rotation = look.sqrMagnitude > 0f ? Quaternion.LookRotation(look, Vector3.up) : previousRotation;
            rotation *= Quaternion.Euler(0f, 0f, roll); // native LookAt then local Rotate(0,0,context.Roll).
            float resultScale = scale(key);
            if (interpolate) resultScale = Mathf.LerpUnclamped(resultScale, scale(next), t);
            return new LiveNativeEyeCameraLookAt(target, rotation, resultScale);
        }
        static bool Delay(LiveTimelineKey key, int frame, int oldFrame)
            => ((int)key.attribute & 2) != 0 && (oldFrame >= key.frame || frame < key.frame || ((int)key.attribute & 4) != 0);
        static Vector3 Interpolate(Vector3 from, Vector3 to, Vector3[] relative, float t, bool general)
        {
            if (relative == null || relative.Length == 0) return Vector3.LerpUnclamped(from, to, t);
            if (!general && relative.Length <= 3)
            {
                Vector3 a = to + relative[0], b = relative.Length > 1 ? to + relative[1] : Vector3.zero;
                Vector3 c = relative.Length > 2 ? to + relative[2] : Vector3.zero, result;
                if (relative.Length == 1) BezierUtil.Calc(ref from, ref to, ref a, t, out result);
                else if (relative.Length == 2) BezierUtil.Calc(ref from, ref to, ref a, ref b, t, out result);
                else BezierUtil.Calc(ref from, ref to, ref a, ref b, ref c, t, out result);
                return result;
            }
            var points = new Vector3[relative.Length + 2]; points[0] = from; points[points.Length - 1] = to;
            for (int i = 0; i < relative.Length; i++) points[i + 1] = to + relative[i];
            for (int n = points.Length - 1; n > 0; n--)
                for (int i = 0; i < n; i++) points[i] = Vector3.LerpUnclamped(points[i], points[i + 1], t);
            return points[0];
        }
    }
}
