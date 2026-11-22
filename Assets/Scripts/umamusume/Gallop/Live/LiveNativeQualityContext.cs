using System;
using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live
{
    // October dump.cs TypeDefIndex25621/25625/25628. These are different enums;
    // in particular GameQuality.Rich is NOT Graphics3DQuality.Resolution4k.
    public enum LiveNativeGameQuality { None = 0, Light = 1, Normal = 2, Rich = 3 }
    public enum LiveNativeGraphicsQuality { Toon1280 = 0, Toon1280x2 = 1, Toon1280x4 = 2, ToonFull = 3, Max = 4 }
    public enum LiveNativeVirtualResolutionStandard { Horizontal = 0, Vertical = 1 }

    public readonly struct LiveNativeLiveFlags
    {
        // StaticVariableDefine.Live.LiveQualitySettings, TDI7258, static offsets0..8.
        // IsMonitorCamera selects monitor RT resolution, NOT whether a camera exists.
        public readonly bool IsMonitor, IsRealShadow, IsProjector, IsReflection, IsMonitorCamera;
        public readonly bool IsLensflare, IsMirrorScan, IsCameraShake, IsMob2D;

        public LiveNativeLiveFlags(bool isMonitor, bool isRealShadow, bool isProjector, bool isReflection,
            bool isMonitorCamera, bool isLensflare, bool isMirrorScan, bool isCameraShake, bool isMob2D)
        {
            IsMonitor = isMonitor; IsRealShadow = isRealShadow; IsProjector = isProjector;
            IsReflection = isReflection; IsMonitorCamera = isMonitorCamera; IsLensflare = isLensflare;
            IsMirrorScan = isMirrorScan; IsCameraShake = isCameraShake; IsMob2D = isMob2D;
        }

        internal static LiveNativeLiveFlags ForSettledLive(bool normal)
        {
            // SetGameQualityLiveSetting0x49F06C0 writes all nine bytes from isNormal.
            // The true initial values are also explicit stores in .cctor0x5783930;
            // this is the decoded quality matrix, not an all-enabled fallback.
            return new LiveNativeLiveFlags(normal, normal, normal, normal, normal, normal, normal, normal, normal);
        }
    }

    public readonly struct LiveNativePostGates
    {
        // The supported post consumers project these GraphicSettings static fields:
        // Bloom+4, DOF+5, Diffution+7, ScreenOverlay+6, GlobalFog+0,
        // RadialBlur+8, TiltShift+2, ColorCorrection+12 (TDI25637).
        public readonly bool Bloom, Dof, Diffusion, Film, Fog, Radial, Tilt, ColorCorrection;

        public LiveNativePostGates(bool bloom, bool dof, bool diffusion, bool film,
            bool fog, bool radial, bool tilt, bool colorCorrection)
        {
            Bloom = bloom; Dof = dof; Diffusion = diffusion; Film = film;
            Fog = fog; Radial = radial; Tilt = tilt; ColorCorrection = colorCorrection;
        }

        internal static LiveNativePostGates ForSettledLive(bool normal)
        {
            // SetGameQualityImageEffect0x49F0560 always enables Film/Radial, sets
            // Bloom/DOF/Diffution/Fog/Tilt from isNormal, and does NOT write CC.
            // CC .cctor0x49F19A0 explicitly initializes true. Light_Live coroutine
            // 0x4A01F90 first yields SetLightGameQuality, then re-enables ONLY
            // Bloom/DOF/Diffution. Do not use the intermediate general-light state.
            return new LiveNativePostGates(true, true, true, true, normal, true, normal, true);
        }

        internal LivePostQuality ToPostQuality(LiveGraphics3DQuality graphics3DQuality, bool isVertical)
            => new LivePostQuality(graphics3DQuality, isVertical,
                Bloom, Dof, Diffusion, Film, Fog, Radial, Tilt, ColorCorrection);
    }

    /// <summary>
    /// Ordinary viewer playback deliberately uses native constructor defaults, not another
    /// application's personal save. This policy never opens SaveData.db and is not an IO fallback.
    /// Explicit reference playback still uses its supplied context or the strict installed reader.
    /// </summary>
    public sealed class LiveNativeViewerQuality
    {
        public LiveNativeQualityContext Context { get; }
        public LiveNativeFrameBufferPresentation.DisplayMode DisplayMode { get; }

        private LiveNativeViewerQuality(LiveNativeQualityContext context,
            LiveNativeFrameBufferPresentation.DisplayMode displayMode)
        { Context = context; DisplayMode = displayMode; }

        public static LiveNativeViewerQuality Create(Vector2Int outputSize, bool isFullPortrait)
        {
            // origin/master5dd1391 PlayLive/LoadLive did not adopt the game's save preferences.
            // Keep that independence while using the decoded native rendering quality matrix.
            // The viewer is a resizable window, not the game's landscape-UI host override.
            var context = LiveNativeQualityContext.NativeDefault(outputSize,
                outputSize.y >= outputSize.x, false, isFullPortrait);
            // LiveView.GetChangeViewOrientation0x37EF9F0: authored full portrait wins.
            var mode = isFullPortrait || !LiveNativeQualityContext.NativeDefaultLiveStartOrientationLandscape
                ? LiveNativeFrameBufferPresentation.DisplayMode.Portrait
                : LiveNativeFrameBufferPresentation.DisplayMode.Landscape;
            return new LiveNativeViewerQuality(context, mode);
        }
    }

    /// <summary>
    /// One immutable, explicit native quality/resolution snapshot shared by live stage,
    /// monitors, flares and camera post. Owns no engine objects or process-wide settings.
    /// Neither HDR, camera visibility, AA nor render-target dimensions select quality.
    /// </summary>
    public sealed class LiveNativeQualityContext
    {
        /// <summary>
        /// Optional fields from an already initialized native setting snapshot. Null fields
        /// use the decoded settled-live algorithm, not guessed device/content defaults.
        /// The context copies these values; mutating this carrier afterwards has no effect.
        /// </summary>
        public sealed class InitializedSettings
        {
            public LiveNativeLiveFlags? LiveFlags;
            public LiveNativePostGates? PostGates;
            public LiveNativeGraphicsQuality? GraphicsQuality;
            public float? ResolutionScale, ResolutionScale2D, FlexibleResolutionScale;
            public bool? IsMsaa;
            // Gallop.Screen.Width/Height, distinct from the actual requested backbuffer.
            public Vector2Int? LogicalScreenSize;
        }

        public LiveNativeGameQuality GameQuality { get; }
        public LiveGraphics3DQuality Graphics3DQuality { get; }
        public LiveNativeGraphicsQuality GraphicsQuality { get; }
        public LiveNativeLiveFlags LiveFlags { get; }
        public LiveNativePostGates PostGates { get; }
        public LivePostQuality PostQuality { get; }
        public Vector2Int RequestedOutputSize { get; }
        public Vector2Int LogicalScreenSize { get; }
        public Vector2Int? InitializedLogicalScreenSize { get; }
        public bool IsVertical { get; }
        public bool IsLandscapeMode { get; }
        public bool IsFullPortrait { get; }
        public bool IsMsaa { get; }
        public float ResolutionScale { get; }
        public float ResolutionScale2D { get; }
        public float FlexibleResolutionScale { get; }
        public Vector2Int VirtualResolution3D { get; }

        // Explicit constructor defaults; these are NOT a claim about existing saved preferences.
        // SaveData .ctor0x51D87E0 +0x118 is ObscuredInt(2). Data settings .cctor
        // 0x5772420 +0xAC is ObscuredBool(false). GraphicSettings+0x2C is nonserialized
        // and remains its zero initialization in .ctor0x49F1EA0/OnInitialize/Setup;
        // Director.Start0x4D376F0 promotes it to3 only for IS_ENABLE_LIVE_4K.
        public static LiveNativeGameQuality NativeDefaultGameQuality => LiveNativeGameQuality.Normal;
        public static bool NativeDefaultEnableLive4K => false;
        public static LiveGraphics3DQuality NativeDefaultGraphics3DQuality => LiveGraphics3DQuality.None;
        // StaticVariableDefine.cctor0x57726B3..6D4; separate from screen aspect and quality.
        public static bool NativeDefaultLiveStartOrientationLandscape => true;

        private LiveNativeQualityContext(LiveNativeGameQuality gameQuality, LiveGraphics3DQuality graphics3DQuality,
            Vector2Int requestedOutputSize, bool isVertical, bool isLandscapeMode, bool isFullPortrait,
            InitializedSettings initialized)
        {
            ValidateGameQuality(gameQuality);
            if ((uint)graphics3DQuality > (uint)LiveGraphics3DQuality.Resolution4k)
                throw new ArgumentOutOfRangeException(nameof(graphics3DQuality));
            ValidateSize(requestedOutputSize, nameof(requestedOutputSize));
            GameQuality = gameQuality; Graphics3DQuality = graphics3DQuality;
            RequestedOutputSize = requestedOutputSize; IsVertical = isVertical;
            IsLandscapeMode = isLandscapeMode; IsFullPortrait = isFullPortrait;
            // SetGameQualityOnScene.MoveNext0x4A01A60: saved2 -> normal, saved3 -> rich;
            // remaining values (including None0) enter scene-specific light settings.
            bool normal = gameQuality == LiveNativeGameQuality.Normal || gameQuality == LiveNativeGameQuality.Rich;
            LiveFlags = initialized?.LiveFlags ?? LiveNativeLiveFlags.ForSettledLive(normal);
            PostGates = initialized?.PostGates ?? LiveNativePostGates.ForSettledLive(normal);
            PostQuality = PostGates.ToPostQuality(graphics3DQuality, isVertical);
            // LiveViewController.LiveGraphicsQuality = Toon1280x2, dump.cs473400.
            GraphicsQuality = initialized?.GraphicsQuality ?? LiveNativeGraphicsQuality.Toon1280x2;
            if ((uint)GraphicsQuality > (uint)LiveNativeGraphicsQuality.Max)
                throw new ArgumentOutOfRangeException(nameof(initialized), "Invalid native GraphicsQuality.");
            // SetLight/Normal/RichGameQuality.MoveNext0x4A01EB0/0x4A02110/0x4A021F0.
            // The live-specific light coroutine retains both0.8 scales and disabled MSAA.
            ResolutionScale = initialized?.ResolutionScale ?? (normal ? 1f : .8f);
            ResolutionScale2D = initialized?.ResolutionScale2D ?? (normal ? 1f : .8f);
            IsMsaa = initialized?.IsMsaa ?? normal;
            ValidateScale(ResolutionScale, nameof(InitializedSettings.ResolutionScale));
            ValidateScale(ResolutionScale2D, nameof(InitializedSettings.ResolutionScale2D));
            // InitializeFlexibleResolution0x49EE340 sets1 for every scene; setter
            // 0x49F0270 clamps to [.7,1]. Explicit current-state values are copied exactly.
            FlexibleResolutionScale = initialized?.FlexibleResolutionScale ?? 1f;
            if (!Finite(FlexibleResolutionScale) || FlexibleResolutionScale < .7f || FlexibleResolutionScale > 1f)
                throw new ArgumentOutOfRangeException(nameof(initialized), "Native flexible resolution must be in [0.7,1].");
            InitializedLogicalScreenSize = initialized?.LogicalScreenSize;
            LogicalScreenSize = InitializedLogicalScreenSize
                ?? GetNativeLogicalScreenSize(requestedOutputSize, isVertical, isLandscapeMode);
            ValidateSize(LogicalScreenSize, nameof(InitializedSettings.LogicalScreenSize));
            VirtualResolution3D = GetVirtualResolution3D();
        }

        public static LiveNativeQualityContext Create(LiveNativeGameQuality gameQuality,
            LiveGraphics3DQuality graphics3DQuality, Vector2Int requestedOutputSize,
            bool isVertical, bool isLandscapeMode, bool isFullPortrait, InitializedSettings initialized = null)
            => new LiveNativeQualityContext(gameQuality, graphics3DQuality, requestedOutputSize,
                isVertical, isLandscapeMode, isFullPortrait, initialized);

        /// <summary>Deliberately select the game's constructor defaults, not installed user preferences.</summary>
        public static LiveNativeQualityContext NativeDefault(Vector2Int requestedOutputSize,
            bool isVertical, bool isLandscapeMode, bool isFullPortrait, InitializedSettings initialized = null)
            => Create(NativeDefaultGameQuality, NativeDefaultGraphics3DQuality, requestedOutputSize,
                isVertical, isLandscapeMode, isFullPortrait, initialized);

        /// <summary>
        /// Read supported installed preferences without modifying them. Missing, busy or
        /// unsupported sources throw; the caller must supply a context or explicitly choose
        /// NativeDefault. This method never silently substitutes that policy.
        /// </summary>
        public static LiveNativeQualityContext ReadInstalled(string persistentPath, Vector2Int requestedOutputSize,
            bool isVertical, bool isLandscapeMode, bool isFullPortrait, InitializedSettings initialized = null)
        {
            var saved = LiveNativeQualitySettingsReader.ReadInstalled(persistentPath);
            return FromSavedSettings(saved, requestedOutputSize, isVertical, isLandscapeMode, isFullPortrait, initialized);
        }

        public static LiveNativeQualityContext FromSavedSettings(LiveNativeSavedQuality saved,
            Vector2Int requestedOutputSize, bool isVertical, bool isLandscapeMode, bool isFullPortrait,
            InitializedSettings initialized = null)
        {
            if (saved == null) throw new ArgumentNullException(nameof(saved));
            return Create(saved.GameQuality, saved.EnableLive4K ? LiveGraphics3DQuality.Resolution4k : NativeDefaultGraphics3DQuality,
                requestedOutputSize, isVertical, isLandscapeMode, isFullPortrait, initialized);
        }

        /// <summary>Resize the same host policy, retaining explicit initialized screen state.</summary>
        public LiveNativeQualityContext WithOutput(Vector2Int requestedOutputSize)
            // Screen.IsVertical0x4A514D0 uses the explicit orientation only in landscape
            // UI mode; other windows follow their actual output orientation.
            => WithOutput(requestedOutputSize, IsLandscapeMode ? IsVertical : requestedOutputSize.y >= requestedOutputSize.x,
                IsLandscapeMode, IsFullPortrait, InitializedLogicalScreenSize);

        /// <summary>Rebuild on a real output/orientation change; does not reread preferences or infer quality.</summary>
        public LiveNativeQualityContext WithOutput(Vector2Int requestedOutputSize,
            bool isVertical, bool isLandscapeMode, bool isFullPortrait, Vector2Int? initializedLogicalScreenSize = null)
            => Create(GameQuality, Graphics3DQuality, requestedOutputSize, isVertical, isLandscapeMode, isFullPortrait,
                new InitializedSettings
                {
                    LiveFlags = LiveFlags, PostGates = PostGates, GraphicsQuality = GraphicsQuality,
                    ResolutionScale = ResolutionScale, ResolutionScale2D = ResolutionScale2D,
                    FlexibleResolutionScale = FlexibleResolutionScale, IsMsaa = IsMsaa,
                    LogicalScreenSize = initializedLogicalScreenSize
                });

        /// <summary>
        /// Windows Gallop.Screen, not UnityEngine.Screen: explicit UI landscape mode
        /// can host a vertical1920-high viewport1440 wide. Non-landscape mode tests
        /// the ACTUAL requested output orientation, independently of IsVertical.
        /// </summary>
        public static Vector2Int GetNativeLogicalScreenSize(Vector2Int requestedOutputSize,
            bool isVertical, bool isLandscapeMode)
        {
            ValidateSize(requestedOutputSize, nameof(requestedOutputSize));
            // Screen.get_Width0x4A51800/get_Height0x4A51330, direct integer stores;
            // equal width/height takes the portrait branch. No pixel-count quality guess.
            if (isLandscapeMode) return isVertical ? new Vector2Int(1440, 1920) : new Vector2Int(1920, 1080);
            return requestedOutputSize.x > requestedOutputSize.y ? new Vector2Int(1920, 1080) : new Vector2Int(1080, 1920);
        }

        // Exact no-argument path: LiveUtil.GetVirtualResolution3D0x3809D40 calls
        // GraphicSettings0x49EDC70 with false, which supplies Gallop.Screen.Width/Height.
        public Vector2Int GetVirtualResolution3D(bool isForcedWideAspect = false)
            => GetVirtualResolution3D(LogicalScreenSize, isForcedWideAspect);

        /// <summary>GraphicSettings.GetVirtualResolution3D(Vector2Int,bool), RVA0x49ED7D0.</summary>
        public Vector2Int GetVirtualResolution3D(Vector2Int resolution, bool isForcedWideAspect = false)
        {
            ValidateSize(resolution, nameof(resolution));
            bool portrait = resolution.x < resolution.y;
            // IsForceWideVision(live scene4) = !Director.IsScreenModeFullPortrait.
            bool wide = isForcedWideAspect || !IsFullPortrait;
            float scaleX = (float)LogicalScreenSize.x / resolution.x;
            float scaleY = (float)LogicalScreenSize.y / resolution.y;
            bool widerThanBase = (portrait ? (float)resolution.x / resolution.y : (float)resolution.y / resolution.x) > .5625f;
            float scale = portrait ? (!widerThanBase || wide ? scaleX : scaleY) : (widerThanBase ? scaleX : scaleY);
            int width = resolution.x, height = resolution.y;
            if (Graphics3DQuality == LiveGraphics3DQuality.Resolution4k)
            {
                // Native uses float intermediates in this order, then RoundToInt;
                // it normalizes the SHORT side to2160, not a fixed3840x2160 canvas.
                float scaledWidth = resolution.x * scale, scaledHeight = resolution.y * scale;
                float shortSide = scaledWidth > scaledHeight ? resolution.y : resolution.x;
                float normalize = 2160f / (shortSide * scale);
                width = RoundedDimension(normalize * scaledWidth);
                height = RoundedDimension(normalize * scaledHeight);
            }
            else if (Graphics3DQuality == LiveGraphics3DQuality.Light || Graphics3DQuality == LiveGraphics3DQuality.Normal
                || GraphicsQuality <= LiveNativeGraphicsQuality.Toon1280x4)
            {
                width = RoundedDimension((resolution.x * scale) * FlexibleResolutionScale);
                height = RoundedDimension((resolution.y * scale) * FlexibleResolutionScale);
            }
            width = RoundedDimension(width * ResolutionScale);
            height = RoundedDimension(height * ResolutionScale);
            if (isForcedWideAspect || (portrait && wide))
            {
                // RVA0x49EDBC6, nearest-even(width*1/16), not floor/ceil, preserving16:9.
                int unit = RoundedDimension(width * .0625f);
                width = checked(unit * 16); height = checked(unit * 9);
            }
            return new Vector2Int(width, height);
        }

        public static LiveNativeVirtualResolutionStandard GetVirtualResolutionStandard(Vector2Int originalScreenSize, bool isVertical)
        {
            ValidateSize(originalScreenSize, nameof(originalScreenSize));
            Vector2 basis = DefaultUiResolution(isVertical, false);
            //0x49EDCF0 compares RoundToInt(defaultWidth*originalHeight/originalWidth)
            // <= defaultHeight. The enum label is not the device's portrait/landscape flag.
            int scaledHeight = RoundedDimension(basis.x * ((float)originalScreenSize.y / originalScreenSize.x));
            return scaledHeight <= basis.y ? LiveNativeVirtualResolutionStandard.Vertical : LiveNativeVirtualResolutionStandard.Horizontal;
        }

        /// <summary>Separate2D virtual resolution path, GraphicSettings0x49EDDF0; not a3D post size.</summary>
        public Vector2Int GetVirtualResolution(Vector2Int originalScreenSize)
        {
            ValidateSize(originalScreenSize, nameof(originalScreenSize));
            Vector2 basis = DefaultUiResolution(IsVertical, false);
            if (basis.x > originalScreenSize.x || basis.y > originalScreenSize.y)
                basis = DefaultUiResolution(IsVertical, true);
            float scaleX = Math.Min(1f, basis.x / originalScreenSize.x);
            float scaleY = Math.Min(1f, basis.y / originalScreenSize.y);
            float scale = GetVirtualResolutionStandard(originalScreenSize, IsVertical) == LiveNativeVirtualResolutionStandard.Horizontal ? scaleX : scaleY;
            int width = originalScreenSize.x, height = originalScreenSize.y;
            if (GraphicsQuality <= LiveNativeGraphicsQuality.Toon1280x4)
            {
                //0x49EE12B/0x49EE17F call floor on float products, THEN round the2D scale.
                width = checked((int)Math.Floor((originalScreenSize.x * scale) * FlexibleResolutionScale));
                height = checked((int)Math.Floor((originalScreenSize.y * scale) * FlexibleResolutionScale));
            }
            return new Vector2Int(RoundedDimension(width * ResolutionScale2D), RoundedDimension(height * ResolutionScale2D));
        }

        public int GetVirtualResolutionWidth3D()
        {
            //0x49EDDC0: distinct native helper; never substitute this for source RT width.
            if (Graphics3DQuality == LiveGraphics3DQuality.Resolution4k) return 2160;
            return Graphics3DQuality == LiveGraphics3DQuality.Normal ? 810 : 720;
        }

        public static float VirtualResolution3DScaleFor3DTex => 1.5f; //0x49ED7C0.
        public static float VirtualResolution3DScaleForFullSize => 1f; //0x7C6B90.

        static Vector2 DefaultUiResolution(bool vertical, bool old)
        {
            // UIManager.get_DefaultResolution0x4B266E0/get_DefaultResolutionOld0x4B26660.
            if (old) return vertical ? new Vector2(720, 1280) : new Vector2(1280, 720);
            return vertical ? new Vector2(1080, 1920) : new Vector2(1920, 1080);
        }
        internal static void ValidateGameQuality(LiveNativeGameQuality quality)
        {
            if ((uint)quality > (uint)LiveNativeGameQuality.Rich) throw new ArgumentOutOfRangeException(nameof(quality));
        }
        static void ValidateSize(Vector2Int size, string name)
        {
            if (size.x <= 0 || size.y <= 0) throw new ArgumentOutOfRangeException(name, "Resolution must have two positive dimensions.");
        }
        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        static void ValidateScale(float scale, string name)
        {
            if (!Finite(scale) || scale <= 0) throw new ArgumentOutOfRangeException(name, "Resolution scale must be finite and positive.");
        }
        static int RoundedDimension(float value)
        {
            // Shared native helper0x6D9C60 implements ties-to-even, matching Mathf.RoundToInt.
            // Reject unusable/overflowing RT sizes instead of hiding invalid input with max(1,...).
            if (!Finite(value) || value < 0 || value >= 2147483648f) throw new ArgumentOutOfRangeException(nameof(value));
            int result = (int)Math.Round((double)value, MidpointRounding.ToEven);
            if (result <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Native resolution rounded to zero.");
            return result;
        }
    }
}
