using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    // Separate explicit extension gates, because existing LivePostQuality predates these channels.
    // GraphicSettings static offsets1,3,9,10,11,14,15,16,17; SetGameQualityImageEffect0x49F0560.
    public readonly struct LiveNativePostExtensionQuality
    {
        public readonly bool SunShafts, IndirectLightShafts, Fluctuation, LensDistortion, ChromaticAberration;
        public readonly bool ToneCurve, Exposure, TransmittedLight, RainSplash;
        public LiveNativePostExtensionQuality(bool sunShafts, bool indirectLightShafts, bool fluctuation,
            bool lensDistortion, bool chromaticAberration, bool toneCurve, bool exposure, bool transmittedLight, bool rainSplash)
        {
            SunShafts = sunShafts; IndirectLightShafts = indirectLightShafts; Fluctuation = fluctuation;
            LensDistortion = lensDistortion; ChromaticAberration = chromaticAberration;
            ToneCurve = toneCurve; Exposure = exposure; TransmittedLight = transmittedLight; RainSplash = rainSplash;
        }
        public static LiveNativePostExtensionQuality FromSettledLive(LiveNativeQualityContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            bool normal = context.GameQuality == LiveNativeGameQuality.Normal || context.GameQuality == LiveNativeGameQuality.Rich;
            // RainSplash isn't written by SetGameQualityImageEffect; its explicit .cctor default is true.
            return new LiveNativePostExtensionQuality(normal, normal, normal, normal, normal, normal, normal, normal, true);
        }
    }

    [Serializable]
    public struct LiveNativePostExtensionChromatic
    {
        public bool Enabled;
        public Vector2 Red, Green, Blue;
        public float Power, Clip;
        public LiveTimelineKeyChromaticAberrationData.ChromaticAberrationType Type;
        public int RenderEvent;
    }
    [Serializable]
    public struct LiveNativePostExtensionFluctuation
    {
        public bool Enabled, DisableGraphicSettings;
        public Vector2 MoveDirection, MovePosition;
        public float MovePower, Power, DepthClip;
        public Texture Noise;
        public int RenderEvent;
    }
    [Serializable]
    public struct LiveNativePostExtensionHatching
    {
        public LiveNativePostExtensionHatchingBlend BlendMode;
        public float BlendAlpha;
        public Texture Noise;
        public float StrokeTiling, StrokeHeight, StrokeAngle, StrokeLength;
        public Vector2 CircleOffset, CircleStretch;
        public float CircleSize, CircleAngle, CircleInnerRatio, CircleInnerEffect;
        public int RenderEvent;
        public bool IsValid => BlendMode != LiveNativePostExtensionHatchingBlend.None; //0x511E7E0, no alpha gate.
    }
    [Serializable]
    public struct LiveNativePostExtensionLensDistortion
    {
        public float Intensity, IntensityX, IntensityY, CenterX, CenterY, Scale;
        public int RenderEvent;
        // LensDistortionPass.Parameter.IsValidity0x511E840 ->Math.IsFloatEqualLight0x1FFC4F0.
        public bool IsValid => !(Intensity >= -.000001f && Intensity <= .000001f) && (IntensityX > 0 || IntensityY > 0);
    }
    [Serializable]
    public struct LiveNativePostExtensionLightShafts
    {
        public bool Enabled;
        public Vector4 Speed, Offset, Angle, Alpha, Alpha2, MaskAlpha;
        public float Scale;
        public int Type, RenderEvent;
        public Texture[] Textures;
        public Texture Mask;
    }
    [Serializable]
    public struct LiveNativePostExtensionToneCurve
    {
        public bool Enabled;
        public AnimationCurve Curve, MaskCurve;
        public Color Min, Max, MaskMin, MaskMax;
        public float DepthMask;
        public int RenderEvent;
    }
    [Serializable]
    public struct LiveNativePostExtensionExposure
    {
        public bool Enabled;
        public Vector4 Parameter;
        public float DepthMask;
        public int RenderEvent;
    }
    [Serializable]
    public struct LiveNativePostExtensionVortex
    {
        public bool Enabled;
        public Vector4 Area;
        public float Rotation, DepthClip;
        public int RenderEvent;
    }
    [Serializable]
    public struct LiveNativePostExtensionTransmittedLight
    {
        public bool Enabled;
        public int Iterations;
        public float Intensity, Threshold, BlurSpread;
        public LiveNativePostExtensionBloomBlend BlendMode;
        // Render-owned target: supplied only by an explicit camera's native LightMode mask pass.
        public LivePostTarget? Mask;
    }
    [Serializable]
    public struct LiveNativePostExtensionEdge
    {
        public bool Enabled, CharacterListMode, SplashOuter, SplashInner;
        public int DownscaleFactor, RenderEvent;
        public int[] VisibleIndices;
        public Vector2 OffsetDirectionBase, OffsetDirectionExpand, MistScroll, SplashScroll;
        public float OffsetScaleBase, OffsetScaleExpand, MinDepth, MaxDepth;
        public Texture MistNoise, SplashNoise;
        public Color MistColor, SplashColor;
        public float MistDensity, MistIntensity, MistPower, MistBlur;
        public float SplashThreshold, SplashBaseRatio, SplashDensity, SplashIntensity, SplashPower, AppTime;
    }
    [Serializable]
    public struct LiveNativePostExtensionSunShafts
    {
        public bool Enabled, ClearBorder, BlurAlpha;
        public Vector3 SunPosition;
        public Transform SunTransform;
        public Color Color;
        public int Resolution, BlendMode, Iterations, RenderEvent;
        public float Power, CenterBrightness, CenterMultiplex, Intensity, FadeStart, FadeMix, BlackLevel, Komorebi, BlurRadius;
        public float ColorLerpRate, ScreenColorPower, EffectColorPower;
    }

    // Bound to a registry state explicitly; no singleton, global volume or renderer-wide mutable sample.
    public sealed class LiveNativePostExtensionState : IDisposable
    {
        public readonly LiveCameraPostState CameraState;
        public LiveNativePostExtensionQuality Quality;
        public LiveNativePostExtensionChromatic Chromatic;
        public LiveNativePostExtensionFluctuation Fluctuation;
        public LiveNativePostExtensionHatching Hatching;
        public LiveNativePostExtensionLensDistortion LensDistortion;
        public LiveNativePostExtensionLightShafts LightShafts;
        public LiveNativePostExtensionToneCurve ToneCurve;
        public LiveNativePostExtensionExposure Exposure;
        public LiveNativePostExtensionVortex Vortex;
        public LiveNativePostExtensionTransmittedLight TransmittedLight;
        public LiveNativePostExtensionEdge Edge;
        public LiveNativePostExtensionSunShafts SunShafts;
        public ILivePostExclusionActors Actors;
        public IReadOnlyList<Renderer> StageRenderers;
        // Metadata lookup may return the original native material; rendering uses renderer.sharedMaterials.
        public Func<Renderer,int,Material> NativeSourceMaterial;
        public Vector2Int LogicalScreenSize;
        public bool Released { get; private set; }
        public event Action Releasing;
        public bool HasWork => !Released && CameraState.IsEffectCamera && (
            (Quality.ChromaticAberration && Chromatic.Enabled) || ((Quality.Fluctuation || Fluctuation.DisableGraphicSettings) && Fluctuation.Enabled)
            || Hatching.IsValid || (Quality.LensDistortion && LensDistortion.IsValid)
            || (Quality.IndirectLightShafts && LightShafts.Enabled) || (Quality.ToneCurve && ToneCurve.Enabled)
            || (Quality.Exposure && Exposure.Enabled) || Vortex.Enabled || (Quality.TransmittedLight && TransmittedLight.Enabled)
            || (Quality.RainSplash && Edge.Enabled) || (Quality.SunShafts && SunShafts.Enabled));
        public LiveNativePostExtensionState(LiveCameraPostState cameraState, LiveNativePostExtensionQuality quality)
        {
            CameraState = cameraState ?? throw new ArgumentNullException(nameof(cameraState));
            if (cameraState.Released) throw new ObjectDisposedException(nameof(cameraState));
            Quality = quality; cameraState.Releasing += Dispose;
            // All defaults below are pass Parameter.Default routines, NOT key defaults.
            Chromatic.RenderEvent = 550; //0x51127A0
            Fluctuation = new LiveNativePostExtensionFluctuation { MoveDirection = Vector2.up, MovePower = .05f, Power = .01f, DepthClip = .3f, RenderEvent = 550 }; //0x511D3C0
            Hatching = new LiveNativePostExtensionHatching { BlendAlpha = .5f, StrokeTiling = 4, StrokeHeight = .1f, StrokeAngle = 60, StrokeLength = .1f, CircleStretch = Vector2.one, CircleInnerRatio = .8f, RenderEvent = 550 }; //0x511CD60
            LensDistortion = new LiveNativePostExtensionLensDistortion { IntensityX = 1, IntensityY = 1, Scale = 1, RenderEvent = 550 }; //0x511DBC0
            LightShafts = new LiveNativePostExtensionLightShafts { Speed = new Vector4(-60,-30,-120,-30), Angle = new Vector4(0,0,.5f,.75f), Scale = 1, Alpha = Vector4.one, Alpha2 = Vector4.one, MaskAlpha = Vector4.one, RenderEvent = 550 }; //0x511DAA0
            ToneCurve = new LiveNativePostExtensionToneCurve { Curve = AnimationCurve.Linear(0,0,1,1), MaskCurve = AnimationCurve.Linear(0,0,1,1), Min = Color.black, Max = Color.white, MaskMin = Color.black, MaskMax = Color.white, RenderEvent = 550 }; //0x511D700
            Exposure = new LiveNativePostExtensionExposure { Parameter = Vector4.zero, RenderEvent = 550 }; //0x511D340
            Vortex = new LiveNativePostExtensionVortex { Area = new Vector4(.5f,.5f,.5f,.5f), DepthClip = 1, RenderEvent = 550 }; //0x511D960
            TransmittedLight = new LiveNativePostExtensionTransmittedLight { Iterations = 1, Intensity = 1, BlendMode = LiveNativePostExtensionBloomBlend.Add }; //0x50CFA40
            Edge = LiveNativePostExtensionEdgeDefaults.Pass();
            SunShafts = LiveNativePostExtensionNativeDefaults.SunShafts();
        }
        public void Dispose()
        {
            if (Released) return;
            Released = true; CameraState.Releasing -= Dispose; Releasing?.Invoke(); Releasing = null;
            LightShafts.Textures = null; LightShafts.Mask = null; Fluctuation.Noise = null;
            Hatching.Noise = null; ToneCurve.Curve = ToneCurve.MaskCurve = null;
            TransmittedLight.Mask = null; Edge.MistNoise = Edge.SplashNoise = null; Edge.VisibleIndices = null;
            Actors = null; StageRenderers = null; NativeSourceMaterial = null;
        }
    }
}

namespace Gallop.Live.Cutt
{
    internal static class LiveNativePostExtensionEdgeDefaults
    {
        internal static void Initialize(LiveTimelineKeyEdgeStyleData key)
        {
            // .ctor0x4E07420: zero directions, scale1, downscale4, maxdepth.05;
            // mist white/density1/intensity1/power1; splash white,.1,.5,2,1,.25.
            key.OffsetScaleBase = key.OffsetScaleExpand = 1; key.DownscaleFactor = 4; key.MaxDepthValue = .05f;
            key.MistColor = key.SplashColor = Color.white; key.MistDensity = key.MistIntensity = key.MistPower = 1;
            key.SplashThreshold = .1f; key.SplashBaseRatio = .5f; key.SplashDensity = 2; key.SplashIntensity = 1; key.SplashPower = .25f;
        }
        internal static Gallop.RenderPipeline.LiveNativePostExtensionEdge Pass()
        {
            // RainSplashPass.Default0x511D490 differs from the KEY constructor above.
            return new Gallop.RenderPipeline.LiveNativePostExtensionEdge {
                OffsetScaleBase = 1, OffsetScaleExpand = 1, DownscaleFactor = 4,
                MaxDepth = .9999f, MistColor = Color.white, SplashColor = Color.white,
                MistDensity = 1, MistIntensity = 1, MistPower = 1, MistBlur = 1,
                SplashThreshold = .005f, SplashBaseRatio = .001f, SplashDensity = 300,
                SplashIntensity = 1, SplashPower = .25f, RenderEvent = 550
            };
        }
    }
}
