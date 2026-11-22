using System;
using System.Collections.Generic;
using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public static class LiveNativePostExtensionEvaluator
    {
        private static float Blend(LiveTimelineKeyWithInterpolate current, LiveTimelineKeyWithInterpolate next, int frame)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            return next != null && next.interpolateType != LiveCameraInterpolateType.None
                ? LiveTimelineControl.CalculateInterpolationValue(current, next, frame) : 0;
        }
        private static bool Interpolates(LiveTimelineKeyWithInterpolate next) => next != null && next.interpolateType != LiveCameraInterpolateType.None;
        private static float L(float a, float b, float t) => a + (b - a) * t;
        private static Vector2 L(Vector2 a, Vector2 b, float t) => new Vector2(L(a.x,b.x,t),L(a.y,b.y,t));
        private static Vector4 L(Vector4 a, Vector4 b, float t) => new Vector4(L(a.x,b.x,t),L(a.y,b.y,t),L(a.z,b.z,t),L(a.w,b.w,t));
        private static Color L(Color a, Color b, float t) => new Color(L(a.r,b.r,t),L(a.g,b.g,t),L(a.b,b.b,t),L(a.a,b.a,t));

        public static LiveNativePostExtensionChromatic Chromatic(LiveTimelineKeyChromaticAberrationData c,
            LiveTimelineKeyChromaticAberrationData n, int frame, LiveNativePostExtensionChromatic retained = default)
        {
            float t = Blend(c,n,frame); if (!Interpolates(n)) n = c;
            // AlterUpdate_ChromaticAberration0x4DC8B50: current enable/type, per-lane unclamped offsets.
            retained.Enabled = c.isEnable; retained.Type = c.effectType;
            retained.Red = L(c.redOffset,n.redOffset,t); retained.Green = L(c.greenOffset,n.greenOffset,t); retained.Blue = L(c.blueOffset,n.blueOffset,t);
            retained.Power = L(c.power,n.power,t); retained.Clip = L(c.clip,n.clip,t); return retained;
        }
        public static LiveNativePostExtensionFluctuation Fluctuation(LiveTimelineKeyFluctuationData c,
            LiveTimelineKeyFluctuationData n, int frame, LiveNativePostExtensionFluctuation retained = default)
        {
            float t = Blend(c,n,frame); if (!Interpolates(n)) n = c;
            retained.Enabled = c.IsEnable; retained.DisableGraphicSettings = c.DisableGraphicSettings;
            //0x4DCD44E calls Vector2.Lerp (clamped); the other scalar lanes are native a+(b-a)*t.
            retained.MoveDirection = Vector2.Lerp(c.MoveDirection,n.MoveDirection,t);
            retained.MovePower = L(c.MovePower,n.MovePower,t); retained.Power = L(c.Power,n.Power,t); retained.DepthClip = L(c.DepthClip,n.DepthClip,t);
            return retained; // MovePosition and Noise are runtime-owned; never reset at a key boundary.
        }
        public static LiveNativePostExtensionHatching Hatching(LiveTimelineKeyHatchingData c,
            LiveTimelineKeyHatchingData n, int frame, LiveNativePostExtensionHatching retained = default)
        {
            bool interpolate = Interpolates(n); float t = Blend(c,n,frame); if (!interpolate) n = c;
            retained.BlendMode = c.BlendMode; retained.Noise = c.NoiseTexture;
            retained.BlendAlpha = L(c.BlendAlpha,n.BlendAlpha,t); retained.StrokeTiling = L(c.StrokeTiling,n.StrokeTiling,t);
            retained.StrokeHeight = L(c.StrokeHeight,n.StrokeHeight,t); retained.StrokeAngle = L(c.StrokeAngle,n.StrokeAngle,t);
            retained.StrokeLength = L(c.StrokeLength,n.StrokeLength,t); retained.CircleOffset = L(c.CircleMaskOffset,n.CircleMaskOffset,t);
            retained.CircleSize = L(c.CircleMaskSize,n.CircleMaskSize,t); retained.CircleStretch = L(c.CircleMaskStretchRatio,n.CircleMaskStretchRatio,t);
            // SetupHatchingUpdateInfo0x4DF2D95 reads current+0x58, not+0x64. Preserve the native
            // cross-field behavior when interpolating instead of silently "fixing" authored output.
            retained.CircleAngle = interpolate ? L(c.CircleMaskSize,n.CircleMaskAngle,t) : c.CircleMaskAngle;
            retained.CircleInnerRatio = L(c.CircleMaskInnerRatio,n.CircleMaskInnerRatio,t); retained.CircleInnerEffect = L(c.CircleMaskInnerEffect,n.CircleMaskInnerEffect,t);
            return retained;
        }
        public static LiveNativePostExtensionLensDistortion LensDistortion(LiveTimelineKeyLensDistortionData c,
            LiveTimelineKeyLensDistortionData n, int frame, LiveNativePostExtensionLensDistortion retained = default)
        {
            float t = Blend(c,n,frame); if (!Interpolates(n)) n = c;
            retained.Intensity=L(c.Intensity,n.Intensity,t); retained.IntensityX=L(c.IntensityX,n.IntensityX,t); retained.IntensityY=L(c.IntensityY,n.IntensityY,t);
            retained.CenterX=L(c.CenterX,n.CenterX,t); retained.CenterY=L(c.CenterY,n.CenterY,t); retained.Scale=L(c.Scale,n.Scale,t); return retained;
        }
        public static LiveNativePostExtensionLightShafts LightShafts(LiveTimelineKeyLightShaftsData c,
            LiveTimelineKeyLightShaftsData n, int frame, float timelineTimescale, LiveNativePostExtensionLightShafts retained = default)
        {
            float t = Blend(c,n,frame); if (!Interpolates(n)) n = c;
            retained.Enabled=c.enabled; retained.Speed=L(c.speed,n.speed,t)*timelineTimescale;
            retained.Offset=L(c.offset,n.offset,t); retained.Angle=L(c.angle,n.angle,t); retained.Alpha=L(c.alpha,n.alpha,t);
            retained.Alpha2=L(c.alpha2,n.alpha2,t); retained.MaskAlpha=L(c.maskAlpha,n.maskAlpha,t); retained.Scale=L(c.NativeScale,n.NativeScale,t);
            //0x4DD2B58 overwrites alpha.z with native triangular mask animation AFTER interpolation.
            retained.Alpha.z = FlareAlpha(frame,c.frame,c.maskAnimeTime,c.maskAlphaRange);
            return retained;
        }
        public static float FlareAlpha(float frame, float keyFrame, float animationSeconds, Vector2 range)
        {
            // GetFlareAlpha0x4DEC070: ceil(seconds*60), fmod, rise/fall; zero duration returns MIN.
            float frames = Mathf.Ceil(animationSeconds*60f);
            if (frames <= 0) return range.x;
            float elapsed=(frame-keyFrame)%frames, half=frames*.5f, span=range.y-range.x;
            return elapsed < half ? elapsed*span/half+range.x : span-(elapsed-half)*span/half+range.x;
        }
        public static LiveNativePostExtensionToneCurve ToneCurve(LiveTimelineKeyToneCurveData c,
            LiveTimelineKeyToneCurveData n, int frame, LiveNativePostExtensionToneCurve retained = default)
        {
            float t = Blend(c,n,frame); if (!Interpolates(n)) n = c;
            //0x4DE1F46/57 keep both CURRENT curve references while interpolating color levels/depth.
            retained.Enabled=c.IsEnable; retained.Curve=c.ToneAnimationCurve; retained.MaskCurve=c.MaskToneCurve;
            retained.Min=L(c.MinCorrectionLevel,n.MinCorrectionLevel,t); retained.Max=L(c.MaxCorrectionLevel,n.MaxCorrectionLevel,t);
            retained.MaskMin=L(c.MaskMinCorrectionLevel,n.MaskMinCorrectionLevel,t); retained.MaskMax=L(c.MaskMaxCorrectionLevel,n.MaskMaxCorrectionLevel,t);
            retained.DepthMask=L(c.DepthMask,n.DepthMask,t); return retained;
        }
        public static LiveNativePostExtensionExposure Exposure(LiveTimelineKeyExposureData c,
            LiveTimelineKeyExposureData n, int frame, LiveNativePostExtensionExposure retained = default)
        {
            float t=Blend(c,n,frame); if (!Interpolates(n)) n=c;
            retained.Enabled=c.IsEnable; retained.DepthMask=L(c.DepthMask,n.DepthMask,t);
            retained.Parameter=new Vector4(L(c.Gain,n.Gain,t),L(c.Lift,n.Lift,t),L(c.MaskGain,n.MaskGain,t),L(c.MaskLift,n.MaskLift,t)); return retained;
        }
        public static LiveNativePostExtensionVortex Vortex(LiveTimelineKeyVortexData c,
            LiveTimelineKeyVortexData n, int frame, LiveNativePostExtensionVortex retained = default)
        {
            float t=Blend(c,n,frame); if (!Interpolates(n)) n=c;
            retained.Enabled=c.IsEnable; retained.Area=L(c.Area,n.Area,t); retained.Rotation=L(c.RotVolume,n.RotVolume,t); retained.DepthClip=L(c.DepthClip,n.DepthClip,t); return retained;
        }
        public static LiveNativePostExtensionTransmittedLight TransmittedLight(LiveTimelineKeyTransmittedLightData c,
            LiveTimelineKeyTransmittedLightData n, int frame, LiveNativePostExtensionTransmittedLight retained = default)
        {
            float t=Blend(c,n,frame); if (!Interpolates(n)) n=c;
            retained.Enabled=c.IsEnabled; retained.Iterations=c.Iterations; retained.BlendMode=c.BlendMode;
            retained.Intensity=L(c.Intensity,n.Intensity,t); retained.Threshold=L(c.Threshold,n.Threshold,t); retained.BlurSpread=L(c.BlurSpread,n.BlurSpread,t); return retained;
        }
        public static LiveNativePostExtensionEdge Edge(LiveTimelineKeyEdgeStyleData c,
            LiveTimelineKeyEdgeStyleData n, int frame, LiveNativePostExtensionEdge retained = default)
        {
            float t=Blend(c,n,frame); if (!Interpolates(n)) n=c;
            retained.Enabled=c.IsEnable; retained.CharacterListMode=c.IsCharacterListMode; retained.DownscaleFactor=c.DownscaleFactor;
            // SetupEdgeStyleUpdateInfo0x4DF1650 retains current discrete renderer/texture state.
            retained.VisibleIndices=c.VisibleIndexList == null ? Array.Empty<int>() : c.VisibleIndexList.ToArray();
            retained.MistNoise=c.MistNoiseTexture; retained.SplashNoise=c.SplashNoiseTexture;
            retained.SplashOuter=c.IsSplashOuter; retained.SplashInner=c.IsSplashInner;
            retained.OffsetDirectionBase=L(c.OffsetDirectionBase,n.OffsetDirectionBase,t); retained.OffsetScaleBase=L(c.OffsetScaleBase,n.OffsetScaleBase,t);
            retained.OffsetDirectionExpand=L(c.OffsetDirectionExpand,n.OffsetDirectionExpand,t); retained.OffsetScaleExpand=L(c.OffsetScaleExpand,n.OffsetScaleExpand,t);
            retained.MinDepth=L(c.MinDepthValue,n.MinDepthValue,t); retained.MaxDepth=L(c.MaxDepthValue,n.MaxDepthValue,t);
            retained.MistColor=L(c.MistColor,n.MistColor,t); retained.MistDensity=L(c.MistDensity,n.MistDensity,t);
            retained.MistIntensity=L(c.MistIntensity,n.MistIntensity,t); retained.MistPower=L(c.MistPower,n.MistPower,t);
            retained.MistScroll=L(c.MistScrollSpeed,n.MistScrollSpeed,t); retained.MistBlur=L(c.MistBlurSize,n.MistBlurSize,t);
            retained.SplashScroll=L(c.SplashScrollSpeed,n.SplashScrollSpeed,t); retained.SplashColor=L(c.SplashColor,n.SplashColor,t);
            retained.SplashThreshold=L(c.SplashThreshold,n.SplashThreshold,t); retained.SplashBaseRatio=L(c.SplashBaseRatio,n.SplashBaseRatio,t);
            retained.SplashDensity=L(c.SplashDensity,n.SplashDensity,t); retained.SplashIntensity=L(c.SplashIntensity,n.SplashIntensity,t);
            retained.SplashPower=L(c.SplashPower,n.SplashPower,t); return retained;
        }
    }
}
