using System;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    // October GraphicSettings +0x2C, TypeDefIndex25626. This is NOT BlurResolutionMode.
    public enum LiveGraphics3DQuality { None = 0, Light = 1, Normal = 2, Resolution4k = 3 }
    public enum LivePostCameraRole { Main, Inset, Monitor, FinalOutput, Mirror, Other, Transparent }
    public enum LivePostDrawType { None, DofBloom, DiffusionDofBloom, Bloom, DiffusionBloom, Dof, OldDof, OldDofFastBloom, OverlayOnly }
    public enum LiveDofFocalType { Transform, Position, Point }
    public enum LiveDofBlurType { Horizon, Mixed, Disc, BallBlur }
    public enum LiveDofQuality { OnlyBackground = 1, BackgroundAndForeground = 5 }

    // Explicit snapshot of native quality gates; no HDR/display-size/visibility inference.
    // GraphicSettings static offsets0,2,4,5,6,7,8,12; dump.cs981668..981680.
    public readonly struct LivePostQuality
    {
        public readonly LiveGraphics3DQuality Graphics3DQuality;
        public readonly bool IsVertical, Bloom, Dof, Diffusion, Film, Fog, Radial, Tilt, ColorCorrection;
        public LivePostQuality(LiveGraphics3DQuality graphics3DQuality, bool isVertical,
            bool bloom, bool dof, bool diffusion, bool film, bool fog, bool radial, bool tilt, bool colorCorrection)
        {
            Graphics3DQuality = graphics3DQuality; IsVertical = isVertical;
            Bloom = bloom; Dof = dof; Diffusion = diffusion; Film = film; Fog = fog;
            Radial = radial; Tilt = tilt; ColorCorrection = colorCorrection;
        }
        public Vector2Int DofSize(int width, int height) => Graphics3DQuality == LiveGraphics3DQuality.Resolution4k
            ? (IsVertical ? new Vector2Int(360, 640) : new Vector2Int(640, 360))
            : new Vector2Int(Math.Max(1, width / 2), Math.Max(1, height / 2));
        // CreateBloomTexture0x5107B70: ordinary quality source/4; 4k uses supplied
        // downsample/2 if positive, otherwise source/8 (integer truncation before division).
        public Vector2Int BloomSize(int width, int height, Vector2Int suppliedDownsample = default)
        {
            if (Graphics3DQuality == LiveGraphics3DQuality.Resolution4k)
                return suppliedDownsample.x > 0 && suppliedDownsample.y > 0
                    ? new Vector2Int(Math.Max(1, suppliedDownsample.x / 2), Math.Max(1, suppliedDownsample.y / 2))
                    : new Vector2Int(Math.Max(1, width / 8), Math.Max(1, height / 8));
            return new Vector2Int(Math.Max(1, width / 4), Math.Max(1, height / 4));
        }
    }

    [Serializable]
    public struct LivePostDof
    {
        public bool Enabled, TemporaryDisable, AutoDisable, OldDof, SimpleTweak;
        public float OldForegroundExtrude, OldFocalDistance, OldStartCurve, OldEndCurve;
        public LiveDofQuality Quality;
        public LiveDofFocalType FocalType;
        public Transform FocalTransform;
        public Vector3 FocalPosition;
        public float FocalPoint, Smoothness, FocalSize, MaxFocalSize, BlurSpread, ForegroundSize;
        public LiveDofBlurType BlurType;
        public float BallPower, BallThreshold, BallIntensity, BallSpread;
        public bool PointBall;
        // DofDiffusionBloomOverlayPass.Parameter.Default0x511CE60, including zero auto-disable.
        public static LivePostDof NativeDefault() => new LivePostDof
        {
            SimpleTweak = true, OldForegroundExtrude = 1.15f, OldStartCurve = 1, OldEndCurve = 1,
            Quality = LiveDofQuality.OnlyBackground, FocalType = LiveDofFocalType.Position,
            FocalPoint = 1, Smoothness = .5f, BlurSpread = 1.75f,
            BallThreshold = 1, BallIntensity = -1, BallSpread = 1
        };
        public float Focal01(Camera camera)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            // PrepareDofParam0x510D4D0 and FocalDistance010x5109B80. Point subtracts near;
            // a Position or Transform does NOT. Signed focal size and >1 focus are authored.
            Vector3 p;
            if (FocalType == LiveDofFocalType.Position) p = FocalPosition;
            else if (FocalType == LiveDofFocalType.Transform && FocalTransform != null) p = FocalTransform.position;
            else if (FocalType == LiveDofFocalType.Point || FocalType == LiveDofFocalType.Transform)
                p = camera.transform.position + camera.transform.forward * (FocalPoint - camera.nearClipPlane);
            else return .1f;
            return Mathf.Max(0, camera.WorldToViewportPoint(p).z / (camera.farClipPlane - camera.nearClipPlane));
        }
        public Vector4 Curve(Camera camera)
        {
            float focal = Focal01(camera);
            float scale = 1f / (focal * Mathf.Max(.1f, Smoothness));
            return new Vector4(scale, scale, focal + .5f * FocalSize / (camera.farClipPlane - camera.nearClipPlane), 0);
        }
    }

    [Serializable]
    public struct LivePostFilm
    {
        public PostFilmUpdateInfo Value;
        public LiveTimelineKeyPostFilmData.ColorBlend ColorBlend;
        public float ColorBlendFactor, MovieTime;
        public int MovieResourceId, MovieFrameOffset;
        public bool MovieReverse, WithoutDepth, MovieNoScale;
        public Texture MovieTexture, MovieMask;
        public Vector2 MovieScale, MovieOffset, MaskScale, MaskOffset;
        // ScreenOverlayRender.Parameter.IsValidity0x51313D0 jump table, not power>0 for all modes.
        public bool IsValid
        {
            get
            {
                int mode = (int)Value.filmMode;
                if (mode == 0) return false;
                if (mode == 3 || mode == 4 || mode == 6) return true;
                if (mode == 7) return Value.color0.a > 0;
                return Value.filmPower > 0;
            }
        }
        public static LivePostFilm NativeDefault() => new LivePostFilm
        {
            Value = new PostFilmUpdateInfo { FilmScale = Vector2.one },
            MovieScale = Vector2.one, MaskScale = Vector2.one
        };
    }

    [Serializable]
    public struct LivePostRadial
    {
        public MoveBlurType Type;
        public Vector2 Offset, EllipseDirection;
        public int Downsample, Iteration;
        public float StartArea, EndArea, Power, Roll;
        public bool Depth, CancelRectangle, ExpandCancelRectangle;
        public float FrontDepth, BackDepth, CancelBlendLength;
        public Vector4 DepthCancelRectangle;
        public bool IsValid => Type != MoveBlurType.None;
    }
    [Serializable]
    public struct LivePostTilt
    {
        public bool UnlinkTimeline;
        public TiltShiftMode Mode;
        public TiltShiftQuality Quality;
        public float BlurArea, MaxBlurSize, Roll;
        public int Downsample;
        public Vector2 Offset;
        public bool IsValid => Mode != TiltShiftMode.None;
    }
    [Serializable]
    public struct LivePostFog
    {
        public bool Distance, Height, RadialDistance;
        public float FogHeight, HeightDensity, StartDistance;
        public Color Color;
        public FogMode Mode;
        public float Density, Start, End, CameraFovFactor;
        public bool IsValid => Distance || Height;
    }
    [Serializable]
    public struct LivePostColorCorrection
    {
        public bool Enabled, Selective, InverseMask;
        public AnimationCurve Red, Green, Blue, BlendRed, BlendGreen, BlendBlue;
        public AnimationCurve DepthRed, DepthGreen, DepthBlue, ZCurve;
        public float BlendRate, Saturation, MaskPower, MaskRoll;
        public int Mode, MaskType;
        public Color FromColor, ToColor;
        public Vector2 MaskOffset, MaskScale;
        public Vector4 MaskCornerPower, MaskVignetteOption;
        public uint ExcludeCharacters, ExcludeShadows;
        public Texture ExclusionMask;
    }

    // One object per source Camera, NOT per renderer or frame. Never clear it when a panel hides.
    public sealed class LiveCameraPostState
    {
        public const int FilmCount = 3;
        public LivePostQuality Quality;
        public PostEffectUpdateInfo_BloomDiffusion Bloom;
        public LivePostDof Dof;
        public LivePostRadial Radial;
        public LivePostTilt Tilt;
        public LivePostFog Fog;
        public LivePostColorCorrection ColorCorrection, PreColorCorrection;
        public int ColorCorrectionEvent = 550; // Parameter.Default0x51123E0; main callback sets604.
        public Color Dimmer = Color.white;
        public Vector4 ScreenUvScroll;
        public readonly LivePostFilm[] Films = new LivePostFilm[FilmCount];
        public readonly LivePostCameraRole Role;
        public readonly int SourceOrdinal;
        public uint Generation { get; private set; }
        public bool Released { get; private set; }
        public bool IsEffectCamera => !Released && (Role == LivePostCameraRole.Main || Role == LivePostCameraRole.Inset || Role == LivePostCameraRole.Mirror);
        public event Action Releasing;
        public LiveCameraPostState(LivePostCameraRole role, int sourceOrdinal, LivePostQuality quality)
        {
            Role = role; SourceOrdinal = sourceOrdinal; Quality = quality;
            Bloom = LiveMultiCameraBloomEvaluator.NativeDefault(); Dof = LivePostDof.NativeDefault();
            ColorCorrection = LiveNativeColorCurves.NativeDefault(); PreColorCorrection = LiveNativeColorCurves.NativeDefault();
            Radial = new LivePostRadial { EndArea = 1, Power = 1, Iteration = 1, EllipseDirection = Vector2.one }; // pass Default0x511DBF0 downsample=0; key default is3.
            Tilt = new LivePostTilt { Quality = TiltShiftQuality.Normal, BlurArea = 1, MaxBlurSize = 5 }; // Default0x511D990
            Fog = new LivePostFog { Color = Color.black, CameraFovFactor = 1, FogHeight = 1, HeightDensity = 2,
                Mode = FogMode.ExponentialSquared, Density = .01f, End = 300 }; // Default0x511DA30
            for (int i = 0; i < FilmCount; i++) Films[i] = LivePostFilm.NativeDefault();
        }
        public LivePostDrawType DrawType
        {
            get
            {
                if (!IsEffectCamera) return LivePostDrawType.None;
                // Parameter.DecideDrawType0x511CA90. Diffusion+DOF is selected WITHOUT bloom.
                bool bloom = Bloom.IsEnableBloom && Quality.Bloom;
                bool diffusion = Bloom.isEnabledDiffusion && Quality.Diffusion;
                // CameraData.OnBeforeRendering0x50C6010 only auto-culls by focal size.
                // Native TiltShift is a later pass, NOT a reason to discard this camera's DOF.
                bool dof = Dof.Enabled && !Dof.TemporaryDisable && Quality.Dof
                    && (!Dof.AutoDisable || Dof.FocalSize < Dof.MaxFocalSize);
                if (dof)
                {
                    if (Dof.OldDof) return bloom ? LivePostDrawType.OldDofFastBloom : LivePostDrawType.OldDof;
                    if (diffusion) return LivePostDrawType.DiffusionDofBloom;
                    return bloom ? LivePostDrawType.DofBloom : LivePostDrawType.Dof;
                }
                if (bloom) return diffusion ? LivePostDrawType.DiffusionBloom : LivePostDrawType.Bloom;
                if (Quality.Film) for (int i = 0; i < FilmCount; i++) if (Films[i].IsValid) return LivePostDrawType.OverlayOnly;
                return LivePostDrawType.None;
            }
        }
        public bool HasWork => IsEffectCamera && (DrawType != LivePostDrawType.None
            || (Role == LivePostCameraRole.Main && Quality.Fog && Fog.IsValid)
            || (Quality.Radial && Radial.IsValid) || (Quality.Tilt && Tilt.IsValid)
            || (Quality.ColorCorrection && (ColorCorrection.Enabled || PreColorCorrection.Enabled)));
        public void InvalidateHistory() { Generation++; }
        internal void Release()
        {
            if (Released) return;
            Released = true; Generation++;
            Releasing?.Invoke(); Releasing = null;
            Array.Clear(Films, 0, Films.Length);
            Dof.FocalTransform = null; ColorCorrection = PreColorCorrection = default;
        }
    }
}
