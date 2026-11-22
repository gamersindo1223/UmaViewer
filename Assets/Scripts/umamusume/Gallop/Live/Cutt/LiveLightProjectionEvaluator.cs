using System;
using Gallop.RenderPipeline;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    [Serializable]
    public sealed class LiveTimelineKeyLightProjectionData : LiveTimelineKeyWithInterpolate
    {
        [Serializable] public sealed class AnimationData
        {
            public int TextureId, DivisionNumberX, DivisionNumberY, MaxCut;
            public float AnimationTime;
            public Vector2 ScaleUV, OffsetUV;
        }
        public bool IsEnable, OverrideIgnoreLayer;
        public LayerMask OverrideLayerMask;
        public bool BacksideOff;
        public float MirrorBallBacksideFeather;
        public bool ProjectionToCharacterModelOnly;
        public int TextureId;
        public Color Color;
        public Vector3 Position, Angle, Scale;
        public bool Orthographic;
        public float OrthographicSize, NearClipPlane, FarClipPlane, FieldOfView, ColorPower;
        public LightBlendMode LightBlendMode;
        public bool CharacterAttach;
        public int CharacterAttachPosition;
        public string BlinkLightName;
        public int BlinkLightNameHash, BlinkLightContainerIndex;
        public float BlinkLightBrightnessPower;
        public bool IsAdjustedBlinkLightColor;
        public Vector3 MirrorBallRotateAxis;
        public float MirrorBallRotateValue, MirrorBallProjectionRadius, MirrorBallFallOffPower;
        public bool MirrorBallIsLoopRotation;
        public float MirrorBallLoopRotationSpeed;
        public Vector2 MirrorBallUVOffset, MirrorBallUVScale;
        public bool MirrorBallUseCubeMap;
        public AnimationData AnimationParam;
        public Quaternion Rotation;
        public bool UseMonitorMovie() => ((int)attribute & 65536) != 0;
        public bool UseAnimation() => ((int)attribute & 131072) != 0;
        public bool IsSyncBlinkLight => ((int)attribute & 262144) != 0;
    }
    [Serializable] public sealed class LiveTimelineKeyLightProjectionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyLightProjectionData> { }
    [Serializable] public sealed class LiveTimelineLightProjectionData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyLightProjectionDataList keys;
        public ProjectedContentType ContentType;
    }
    public struct LightProjectionUpdateInfo
    {
        public bool isEnable;
        public int TextureId;
        public bool OverrideIgnoreLayer;
        public LayerMask OverrideLayerMask;
        public bool BacksideOff, ProjectionToCharacterModelOnly;
        public ProjectedContentType ProjectionContentType;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public Color color;
        public float colorPower;
        public bool orthographic;
        public float orthographicSize, nearClipPlane, farClipPlane, fieldOfView;
        public LightBlendMode LightBlendMode;
        public float MirrorBallProjectionRadius, MirrorBallFallOffPower;
        public Vector3 MirrorBallRotateAxis;
        public float MirrorBallRotateValue;
        public bool MirrorBallIsLoopRotation;
        public float MirrorBallLoopRotationSpeed;
        public Vector2 MirrorBallUVOffset, MirrorBallUVScale;
        public bool MirrorBallUseCubeMap;
        public float MirrorBallBacksideFeather;
        public int nodeHash, CharacterAttachPosition;
        public bool IsCharacterAttach, UseMonitorMovie;
        public int AnimationTextureId, AnimationDivX, AnimationDivY, AnimationMaxCut;
        public float AnimationTime;
        public Vector2 AnimationScaleUV, AnimationOffsetUV;
        public float ProgressTime;
    }

    public static class LiveLightProjectionEvaluator
    {
        // October AlterLateUpdate_LightProjection0x4DBF140, key OnLoad0x4E1C7C0.
        public static LightProjectionUpdateInfo Evaluate(LiveTimelineLightProjectionData group,
            LiveTimelineKeyLightProjectionData current, LiveTimelineKeyLightProjectionData next, int frame,
            bool projectionEnabled, LiveBgColor2Evaluator.BlinkColorLookup blink = null,
            Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolation = null)
        {
            if (group == null || current == null) throw new ArgumentNullException();
            Color color = current.Color;
            if (current.IsSyncBlinkLight)
            {
                if (blink == null) throw new InvalidOperationException("LightProjection blink sync requires the live container color provider.");
                int hash = string.IsNullOrEmpty(current.BlinkLightName) ? current.BlinkLightNameHash : LiveBgColor2Evaluator.NameHash(current.BlinkLightName);
                if (blink(hash, current.BlinkLightContainerIndex, out var value))
                {
                    var rgb = LiveBgColor2Evaluator.AdjustBlinkColor(value, current.BlinkLightBrightnessPower, current.IsAdjustedBlinkLightColor);
                    color.r = rgb.r; color.g = rgb.g; color.b = rgb.b;
                }
            }
            var result = new LightProjectionUpdateInfo
            {
                nodeHash = LiveBgColor2Evaluator.NameHash(group.name), isEnable = current.IsEnable && projectionEnabled,
                TextureId = current.TextureId, OverrideIgnoreLayer = current.OverrideIgnoreLayer, OverrideLayerMask = current.OverrideLayerMask,
                BacksideOff = current.BacksideOff, ProjectionToCharacterModelOnly = current.ProjectionToCharacterModelOnly,
                ProjectionContentType = group.ContentType, position = current.Position, rotation = Quaternion.Euler(current.Angle), scale = current.Scale,
                color = color, colorPower = current.ColorPower, orthographic = current.Orthographic, orthographicSize = current.OrthographicSize,
                nearClipPlane = current.NearClipPlane, farClipPlane = current.FarClipPlane, fieldOfView = current.FieldOfView,
                LightBlendMode = current.LightBlendMode, MirrorBallProjectionRadius = current.MirrorBallProjectionRadius,
                MirrorBallFallOffPower = current.MirrorBallFallOffPower, MirrorBallRotateAxis = current.MirrorBallRotateAxis,
                MirrorBallRotateValue = current.MirrorBallRotateValue, MirrorBallIsLoopRotation = current.MirrorBallIsLoopRotation,
                MirrorBallLoopRotationSpeed = current.MirrorBallLoopRotationSpeed, MirrorBallUVOffset = current.MirrorBallUVOffset,
                MirrorBallUVScale = current.MirrorBallUVScale, MirrorBallUseCubeMap = current.MirrorBallUseCubeMap,
                MirrorBallBacksideFeather = current.MirrorBallBacksideFeather, CharacterAttachPosition = current.CharacterAttachPosition,
                IsCharacterAttach = current.CharacterAttach, UseMonitorMovie = current.UseMonitorMovie(),
                AnimationTextureId = -1, AnimationScaleUV = Vector2.one, ProgressTime = (frame - current.frame) / 60f
            };
            bool animation = (current.UseMonitorMovie() || current.UseAnimation()) && current.AnimationParam != null;
            if (animation)
            {
                var a = current.AnimationParam;
                result.AnimationTextureId = a.TextureId; result.AnimationDivX = a.DivisionNumberX; result.AnimationDivY = a.DivisionNumberY;
                result.AnimationMaxCut = a.MaxCut; result.AnimationTime = a.AnimationTime; result.AnimationScaleUV = a.ScaleUV; result.AnimationOffsetUV = a.OffsetUV;
            }
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
            {
                float t = interpolation != null ? interpolation(current, next, frame) : LiveTimelineControl.CalculateInterpolationValue(current, next, frame);
                if (!next.IsSyncBlinkLight) result.color = Color.LerpUnclamped(color, next.Color, t);
                result.position = Vector3.LerpUnclamped(current.Position, next.Position, t);
                result.rotation = Quaternion.Slerp(Quaternion.Euler(current.Angle), Quaternion.Euler(next.Angle), t);
                result.scale = Vector3.LerpUnclamped(current.Scale, next.Scale, t);
                result.colorPower = Mathf.LerpUnclamped(current.ColorPower, next.ColorPower, t);
                result.orthographicSize = Mathf.LerpUnclamped(current.OrthographicSize, next.OrthographicSize, t);
                result.nearClipPlane = Mathf.LerpUnclamped(current.NearClipPlane, next.NearClipPlane, t);
                result.farClipPlane = Mathf.LerpUnclamped(current.FarClipPlane, next.FarClipPlane, t);
                result.fieldOfView = Mathf.LerpUnclamped(current.FieldOfView, next.FieldOfView, t);
                result.MirrorBallProjectionRadius = Mathf.LerpUnclamped(current.MirrorBallProjectionRadius, next.MirrorBallProjectionRadius, t);
                result.MirrorBallFallOffPower = Mathf.LerpUnclamped(current.MirrorBallFallOffPower, next.MirrorBallFallOffPower, t);
                result.MirrorBallRotateValue = Mathf.LerpUnclamped(current.MirrorBallRotateValue, next.MirrorBallRotateValue, t);
                result.MirrorBallLoopRotationSpeed = Mathf.LerpUnclamped(current.MirrorBallLoopRotationSpeed, next.MirrorBallLoopRotationSpeed, t);
                result.MirrorBallUVOffset = Vector2.LerpUnclamped(current.MirrorBallUVOffset, next.MirrorBallUVOffset, t);
                result.MirrorBallUVScale = Vector2.LerpUnclamped(current.MirrorBallUVScale, next.MirrorBallUVScale, t);
                result.MirrorBallBacksideFeather = Mathf.LerpUnclamped(current.MirrorBallBacksideFeather, next.MirrorBallBacksideFeather, t);
                if (animation && next.AnimationParam != null)
                {
                    result.AnimationScaleUV = Vector2.LerpUnclamped(current.AnimationParam.ScaleUV, next.AnimationParam.ScaleUV, t);
                    result.AnimationOffsetUV = Vector2.LerpUnclamped(current.AnimationParam.OffsetUV, next.AnimationParam.OffsetUV, t);
                }
            }
            return result;
        }
    }
}
