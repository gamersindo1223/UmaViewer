using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimateToUnity
{
    /// <summary>Pure sampling; serialized Flash key times are seconds, not frames.</summary>
    public static class AnTimeline
    {
        // AnValue..cctor 0x1FC1D10; AnKeyParameter._GetValue 0x1FC4C40.
        public const float ObjectTimeEpsilon = 0.0001f;
        public const float KeyTimeEpsilon = 0.001f;

        public static float Sample(AnKeyParameter parameter, float time, float original, bool stabilizeRotation = false)
        {
            var keys = parameter?._keyList;
            if (keys == null || keys.Count == 0) return original;
            if (time <= keys[0].x) return keys[0].y;
            if (time >= keys[keys.Count - 1].x) return keys[keys.Count - 1].y;
            int low = 0, high = keys.Count - 1;
            while (low + 1 < high)
            {
                int mid = low + (high - low) / 2;
                if (keys[mid].x <= time) low = mid; else high = mid;
            }
            float span = keys[high].x - keys[low].x;
            if (span < KeyTimeEpsilon) return keys[high].y;
            float ratio = (time - keys[low].x) / span;
            if (stabilizeRotation && Math.Abs(keys[high].y - keys[low].y) > 180f)
                return Quaternion.Slerp(Quaternion.Euler(0, 0, keys[low].y),
                    Quaternion.Euler(0, 0, keys[high].y), ratio).eulerAngles.z;
            return keys[low].y + (keys[high].y - keys[low].y) * ratio;
        }

        public static float Sample(IReadOnlyList<AnKeyParameter> channels, int axis, float time, float original,
            bool stabilizeRotation = false) => channels != null && axis < channels.Count
                ? Sample(channels[axis], time, original, stabilizeRotation) : original;

        public static Vector3 Sample(IReadOnlyList<AnKeyParameter> channels, float time, Vector3 original,
            bool stabilizeRotation = false) => new Vector3(
                Sample(channels, 0, time, original.x, stabilizeRotation),
                Sample(channels, 1, time, original.y, stabilizeRotation),
                Sample(channels, 2, time, original.z, stabilizeRotation));

        public static Color Sample(IReadOnlyList<AnKeyParameter> channels, float time, Color original) => new Color(
            Sample(channels, 0, time, original.r), Sample(channels, 1, time, original.g),
            Sample(channels, 2, time, original.b), Sample(channels, 3, time, original.a));

        public static bool Visible(Vector2 range, float objectTime) => range.x <= objectTime && objectTime < range.y;

        public static int TextureIndex(AnPlaneParameter plane, float sampleTime)
        {
            int count = plane._textureNameList?.Count ?? 0;
            if (count == 0) return -1;
            // AnPlane._UpdateMeshIndex 0x1FCCCB0: scalar interpolation, then integer truncation.
            return Mathf.Clamp((int)Sample(plane._textureKeyParam, sampleTime, 0), 0, count - 1);
        }

        public static Matrix4x4 Transform(AnObjectParameterBase parameter, float time, bool plane)
        {
            Vector3 position = Sample(parameter._positionKeyParamList, time, parameter._position);
            Vector3 offset = Sample(parameter._positionOffsetKeyParamList, time, parameter._positionOffset);
            Vector3 rotation = Sample(parameter._rotateKeyParamList, time, parameter._rotate, parameter._isStabilizeRotation);
            Vector3 scale = Sample(parameter._scaleKeyParamList, time, parameter._scale);
            Matrix4x4 shear = Matrix4x4.identity;
            if (plane)
            {
                // 0x1FB6A50/0x1ED0BB0 use separate angles for the two basis vectors, not tan(shear).
                float x = Sample(parameter._shearKeyParamList, 0, time, parameter._shear.x, parameter._isStabilizeRotation) * Mathf.Deg2Rad;
                float y = Sample(parameter._shearKeyParamList, 1, time, parameter._shear.y, parameter._isStabilizeRotation) * Mathf.Deg2Rad;
                shear.m00 = Mathf.Cos(y); shear.m01 = -Mathf.Sin(x);
                shear.m10 = Mathf.Sin(y); shear.m11 = Mathf.Cos(x);
            }
            // 0x1EC8850 creates an offset child; plane shear about -offset (0x1FCDC00) is algebraically this matrix.
            return Matrix4x4.TRS(position, Quaternion.Euler(rotation), Vector3.one) * shear
                * Matrix4x4.Scale(scale) * Matrix4x4.Translate(offset);
        }

        public static void ComposeColor(Color parent, Color parentOffset, Color local, Color localOffset,
            out Color color, out Color offset)
        {
            // AnObjectBase._UpdateColor 0x1FB56E0.
            color = parent * local;
            offset = parent * localOffset + parentOffset;
        }
    }

    public readonly struct AnMotionSample
    {
        public readonly AnLabelParameter Label;
        public readonly int LabelIndex;
        public readonly float Time, ObjectTime, KeyTime;
        public readonly double LabelStartElapsed;
        public readonly bool Held;
        internal AnMotionSample(AnLabelParameter label, int index, float time, float objectTime, float keyTime,
            double labelStart, bool held)
        { Label = label; LabelIndex = index; Time = time; ObjectTime = objectTime; KeyTime = keyTime; LabelStartElapsed = labelStart; Held = held; }
    }
}
