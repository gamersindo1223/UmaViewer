using System;
using System.Collections.Generic;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // October dump.cs TDI28377/28408/28416/28421/28426/28503/28505/28515.
    // Field names/case and serialized reference types are the native worksheet schema.
    // No song identifiers, active-key census, renderer state or quality gate belongs here.
    public enum LiveNativePostExtensionHatchingBlend { None, Alpha, Multiply, Screen, Additive, Overlay }
    public enum LiveNativePostExtensionBloomBlend { Screen, Add, Multiply }

    [Serializable]
    public class LiveTimelineKeyChromaticAberrationData : LiveTimelineKeyWithInterpolate
    {
        public enum ChromaticAberrationType { Normal, Circle, CircleClipDirect, UVClamp }
        public bool isEnable = true;
        public Vector2 redOffset, greenOffset, blueOffset;
        public float power = 1, clip;
        public ChromaticAberrationType effectType;
        public LiveTimelineKeyChromaticAberrationData() { dataType = LiveTimelineKeyDataType.ChromaticAberration; }
        // .ctor0x4E06E60: enable=true,power=1,remaining fields zero.
    }
    [Serializable] public class LiveTimelineKeyChromaticAberrationDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyChromaticAberrationData> { }
    [Serializable]
    public class LiveTimelineChromaticAberrationData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyChromaticAberrationDataList keys;
        public LiveTimelineChromaticAberrationData() { name = "Chromatic Aberration"; }
        public ILiveTimelineKeyDataList GetKeyList() => keys;
    }

    [Serializable]
    public class LiveTimelineKeyFluctuationData : LiveTimelineKeyWithInterpolate
    {
        public const int ATTR_DISABLE_GRAPHICSETTINGS = 65536;
        public bool IsEnable;
        public Vector2 MoveDirection = Vector2.up;
        public float MovePower = .05f, Power = .01f, DepthClip = .3f;
        public bool DisableGraphicSettings
        {
            get => ((int)attribute & ATTR_DISABLE_GRAPHICSETTINGS) != 0;
            set => attribute = (LiveTimelineKeyAttribute)(value ? (int)attribute | ATTR_DISABLE_GRAPHICSETTINGS : (int)attribute & ~ATTR_DISABLE_GRAPHICSETTINGS);
        }
        public LiveTimelineKeyFluctuationData() { dataType = LiveTimelineKeyDataType.Fluctuation; }
        // .ctor0x4E1BA50 reads Vector2.up and stores0.05,0.01,0.3.
    }
    [Serializable] public class LiveTimelineKeyFluctuationDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyFluctuationData> { }

    [Serializable]
    public class LiveTimelineKeyHatchingData : LiveTimelineKeyWithInterpolate
    {
        public LiveNativePostExtensionHatchingBlend BlendMode;
        public float BlendAlpha = .5f;
        public Texture2D NoiseTexture;
        public float StrokeTiling = 4, StrokeHeight = .1f, StrokeAngle = 60, StrokeLength = .1f;
        public Vector2 CircleMaskOffset;
        public float CircleMaskSize;
        public Vector2 CircleMaskStretchRatio = Vector2.one;
        public float CircleMaskAngle, CircleMaskInnerRatio = .5f, CircleMaskInnerEffect;
        public LiveTimelineKeyHatchingData() { dataType = LiveTimelineKeyDataType.Hatching; }
        // .ctor0x4E1C570. CircleMaskSize/Angle/InnerEffect are zero, NOT pass defaults.
    }
    [Serializable] public class LiveTimelineKeyHatchingDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyHatchingData> { }

    [Serializable]
    public class LiveTimelineKeyLensDistortionData : LiveTimelineKeyWithInterpolate
    {
        public float Intensity, IntensityX = 1, IntensityY = 1, CenterX, CenterY, Scale = 1;
        public LiveTimelineKeyLensDistortionData() { dataType = LiveTimelineKeyDataType.LensDistortion; }
        // .ctor0x4E1C720: axis intensity/scale1, center0.
    }
    [Serializable] public class LiveTimelineKeyLensDistortionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyLensDistortionData> { }

    [Serializable]
    public class LiveTimelineKeyLightShaftsData : LiveTimelineKeyWithInterpolate
    {
        public bool enabled;
        public Vector4 speed = new Vector4(-60, -30, -120, -30);
        public Vector4 angle = new Vector4(0, 0, 30, 0);
        public Vector4 offset, alpha = Vector4.one, alpha2 = Vector4.one, maskAlpha = Vector4.one;
        public float maskAnimeTime;
        public Vector2 maskAlphaRange = new Vector2(0, 1);
        public float scale = 1;
        [SerializeField] private bool _isAdjustScale = false;
        public LiveTimelineKeyLightShaftsData() { dataType = LiveTimelineKeyDataType.LightShafts; }
        // Native OnLoad0x4E1CA60 applies the16:9 normalization once. Keep input immutable:
        // the deserialized latch tells the evaluator whether native already applied it.
        public float NativeScale => _isAdjustScale ? scale : scale * 1.7777777910232544f;
    }
    [Serializable] public class LiveTimelineKeyLightShaftsDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyLightShaftsData> { }
    [Serializable]
    public class LiveTimelineLightShaftsData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyLightShaftsDataList keys;
        public LiveTimelineLightShaftsData() { name = "LightShafts"; }
        public ILiveTimelineKeyDataList GetKeyList() => keys;
    }

    [Serializable]
    public class LiveTimelineKeyToneCurveData : LiveTimelineKeyWithInterpolate
    {
        public bool IsEnable;
        public float DepthMask;
        public AnimationCurve ToneAnimationCurve = AnimationCurve.Linear(0, 0, 1, 1);
        public Color MinCorrectionLevel = Color.black, MaxCorrectionLevel = Color.white;
        public AnimationCurve MaskToneCurve = AnimationCurve.Linear(0, 0, 1, 1);
        public Color MaskMinCorrectionLevel = Color.black, MaskMaxCorrectionLevel = Color.white;
        public LiveTimelineKeyToneCurveData() { dataType = LiveTimelineKeyDataType.ToneCurve; }
        // .ctor0x4E1E9F0: two independent linear curves; black/white include alpha1.
    }
    [Serializable] public class LiveTimelineKeyToneCurveDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyToneCurveData> { }

    [Serializable]
    public class LiveTimelineKeyExposureData : LiveTimelineKeyWithInterpolate
    {
        public bool IsEnable;
        public float DepthMask, Gain, Lift, MaskGain, MaskLift;
        public LiveTimelineKeyExposureData() { dataType = LiveTimelineKeyDataType.Exposure; }
        // Native .ctor is empty0x4923F0: gains zero; render setup adds1 to gain lanes.
    }
    [Serializable] public class LiveTimelineKeyExposureDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyExposureData> { }

    [Serializable]
    public class LiveTimelineKeyVortexData : LiveTimelineKeyWithInterpolate
    {
        public bool IsEnable;
        public Vector4 Area = new Vector4(.5f, .5f, .5f, .5f);
        public float RotVolume, DepthClip = 1;
        public LiveTimelineKeyVortexData() { dataType = LiveTimelineKeyDataType.Vortex; }
    }
    [Serializable] public class LiveTimelineKeyVortexDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyVortexData> { }

    [Serializable]
    public class LiveTimelineKeyTransmittedLightData : LiveTimelineKeyWithInterpolate
    {
        public int Iterations = 1;
        public float Intensity = 1, Threshold, BlurSpread;
        public LiveNativePostExtensionBloomBlend BlendMode = LiveNativePostExtensionBloomBlend.Add;
        public bool IsEnabled => ((int)attribute & 65536) != 0;
        public LiveTimelineKeyTransmittedLightData() { dataType = LiveTimelineKeyDataType.TransmittedLight; }
        // .ctor0x4E1DB00; IsEnabled is native key.attribute bit16, not a field.
    }
    [Serializable] public class LiveTimelineKeyTransmittedLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyTransmittedLightData> { }
    [Serializable]
    public class LiveTimelineKeyMultiCameraTransmittedLightData : LiveTimelineKeyTransmittedLightData
    {
        public LiveTimelineKeyMultiCameraTransmittedLightData() { dataType = LiveTimelineKeyDataType.MultiCameraTransmittedLight; }
    }
    [Serializable] public class LiveTimelineKeyMultiCameraTransmittedLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraTransmittedLightData> { }
    [Serializable]
    public class LiveTimelineMultiCameraTransmittedLightData : LiveTimelineMultiCameraPostEffect
    {
        public LiveTimelineKeyMultiCameraTransmittedLightDataList keys;
        public ILiveTimelineKeyDataList GetKeyList() => keys;
    }

    [Serializable]
    public class LiveTimelineKeyEdgeStyleData : LiveTimelineKeyWithInterpolate, ISerializationCallbackReceiver
    {
        public bool IsEnable;
        public Vector2 OffsetDirectionBase;
        public float OffsetScaleBase;
        public Vector2 OffsetDirectionExpand;
        public float OffsetScaleExpand;
        public bool IsCharacterListMode;
        public List<int> VisibleIndexList = new List<int>();
        private HashSet<int> _visibleIndexHashSet;
        public int DownscaleFactor;
        public float MinDepthValue, MaxDepthValue;
        public Texture2D MistNoiseTexture;
        public Color MistColor;
        public float MistDensity, MistIntensity, MistPower;
        public Vector2 MistScrollSpeed;
        public float MistBlurSize;
        public Texture2D SplashNoiseTexture;
        public Vector2 SplashScrollSpeed;
        public Color SplashColor;
        public float SplashThreshold, SplashBaseRatio, SplashDensity, SplashIntensity, SplashPower;
        public bool IsSplashOuter, IsSplashInner;
        public HashSet<int> VisibleIndexHashSet => _visibleIndexHashSet ?? (_visibleIndexHashSet = new HashSet<int>(VisibleIndexList ?? new List<int>()));
        public void OnBeforeSerialize() { }
        public void OnAfterDeserialize() { _visibleIndexHashSet = null; }
        public LiveTimelineKeyEdgeStyleData()
        {
            dataType = LiveTimelineKeyDataType.EdgeStyle;
            LiveNativePostExtensionEdgeDefaults.Initialize(this);
        }
    }
    [Serializable] public class LiveTimelineKeyEdgeStyleDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyEdgeStyleData> { }
}
