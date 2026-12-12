using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    public readonly struct LivePostTarget
    {
        public readonly Texture Texture;
        public readonly RectInt Viewport;
        public readonly bool FlipY;
        public int Width => Viewport.width;
        public int Height => Viewport.height;
        public LivePostTarget(Texture texture, RectInt viewport, bool flipY = false)
        {
            if (texture == null) throw new ArgumentNullException(nameof(texture));
            if (viewport.width <= 0 || viewport.height <= 0 || viewport.x < 0 || viewport.y < 0
                || viewport.xMax > texture.width || viewport.yMax > texture.height)
                throw new ArgumentOutOfRangeException(nameof(viewport));
            Texture = texture; Viewport = viewport; FlipY = flipY;
        }
        public LivePostTarget(Texture texture) : this(texture, new RectInt(0, 0, texture.width, texture.height)) { }
        public Vector4 ScaleBias => new Vector4((float)Width / Texture.width,
            (FlipY ? -1f : 1f) * Height / Texture.height, (float)Viewport.x / Texture.width,
            (float)(FlipY ? Viewport.yMax : Viewport.y) / Texture.height);
        public Vector4 Texel => new Vector4(1f / Width, 1f / Height, Width, Height);
    }

    public static class LiveNativePostParameters
    {
        // CalculateMaxCoc0x5107A30, exact October instructions. The previous spread*height
        // helper was a decoded_windows placeholder, not native code.
        public static float MaxCoc(float spread, int workingHeight) => Mathf.Min(.05f, (spread / 50f * 4f + 6f) / workingHeight);
        public static Vector4 MixedOffsets(float spread, int width, int height, bool vertical)
            => vertical ? new Vector4(0, spread * (width > height ? .0034722222480922937f : .0010986328125f), 0, 0)
                : new Vector4(spread / ((float)width / height) * .001953125f, 0, 0, 0);
        public static float RadialAreaDifference(float start, float end)
        {
            float diff = end - start;
            return Mathf.Abs(diff) >= .0001f ? diff : diff < 0 ? -.0001f : .0001f;
        }
        public static Vector4 ZBuffer(Camera camera)
        {
            float r = camera.farClipPlane / camera.nearClipPlane;
            return SystemInfo.usesReversedZBuffer
                ? new Vector4(r - 1, 1, (r - 1) / camera.farClipPlane, 1 / camera.farClipPlane)
                : new Vector4(1 - r, r, (1 - r) / camera.farClipPlane, r / camera.farClipPlane);
        }
        public static RenderTextureDescriptor Target(int width, int height)
        {
            // RenderTextureHandle.GetTemporaryRT0x50D42A0 -> native DefaultFormat.LDR.
            return new RenderTextureDescriptor(Math.Max(1, width), Math.Max(1, height),
                SystemInfo.GetGraphicsFormat(DefaultFormat.LDR), 0)
            { msaaSamples = 1, mipCount = 1, useMipMap = false, autoGenerateMips = false, bindMS = false,
                memoryless = RenderTextureMemoryless.None };
        }
        private struct UniformIds
        {
            public int ValueId;
            public int StId;
            public int TexelId;
        }
        private static readonly Dictionary<string, UniformIds> CachedUniformIds = new Dictionary<string, UniformIds>(64, StringComparer.Ordinal);
        private static UniformIds GetUniformIds(string nativeName)
        {
            if (CachedUniformIds.TryGetValue(nativeName, out var ids)) return ids;
            string n = Uniform(nativeName);
            ids = new UniformIds
            {
                ValueId = Shader.PropertyToID(n),
                StId = Shader.PropertyToID(n + "_LiveST"),
                TexelId = Shader.PropertyToID(n + "_LiveTexel")
            };
            CachedUniformIds[nativeName] = ids;
            return ids;
        }
        public static string Uniform(string nativeName) => "N_" + nativeName.TrimStart('_');
        public static int UniformId(string nativeName) => GetUniformIds(nativeName).ValueId;
        public static void Vector(MaterialPropertyBlock p, string name, Vector4 value) => p.SetVector(GetUniformIds(name).ValueId, value);
        public static void Scalar(MaterialPropertyBlock p, string name, float value) => p.SetVector(GetUniformIds(name).ValueId, new Vector4(value, 0, 0, 0));
        public static void Texture(MaterialPropertyBlock p, string name, LivePostTarget value, bool clampViewport = true)
        {
            var ids = GetUniformIds(name);
            p.SetTexture(ids.ValueId, value.Texture); p.SetVector(ids.StId, value.ScaleBias);
            p.SetVector(ids.TexelId, clampViewport ? value.Texel : Vector4.zero);
        }
        public static void Film(MaterialPropertyBlock p, LivePostFilm film, int width, int height)
        {
            var v = film.Value;
            float angle = v.RollAngle * Mathf.Deg2Rad;
            Scalar(p, "_PostFilmPower", v.filmPower); Scalar(p, "_DepthPower", v.depthPower);
            Scalar(p, "_DepthClip", Mathf.Max(1.5f - v.DepthClip, 0));
            Vector(p, "_PostFilmOffsetParam", v.filmOffsetParam); Vector(p, "_PostFilmOptionParam", v.filmOptionParam);
            Vector(p, "_PostFilmColor0", v.color0); Vector(p, "_PostFilmColor1", v.color1);
            Vector(p, "_PostFilmColor2", v.color2); Vector(p, "_PostFilmColor3", v.color3);
            Vector(p, "_PostFilmRollParameter", new Vector4(Mathf.Sin(angle), Mathf.Cos(angle), (float)width / height, 0));
            Vector2 movieAspect = MovieAspect(width, height);
            Vector(p, "_PostFilmScaleParameter", new Vector4(1 / v.FilmScale.x, 1 / v.FilmScale.y, movieAspect.x, movieAspect.y));
            Scalar(p, "_PostFilmIsInverseVignette", v.inverseVignette ? 1 : 0);
            Scalar(p, "_PostFilmIsWithoutDepth", film.WithoutDepth ? 1 : 0);
            Scalar(p, "_PostFilmIsUVMovieNoScale", film.MovieNoScale ? 1 : 0);
            Scalar(p, "_PostFilmIsAlphaMasking", film.MovieMask != null ? 1 : 0);
            Scalar(p, "_colorBlendFactor", film.ColorBlendFactor);
            Vector(p, "_movieScale", film.MovieScale); Vector(p, "_movieOffset", film.MovieOffset);
            Texture(p, "_texMovie", new LivePostTarget(film.MovieTexture != null ? film.MovieTexture : Texture2D.blackTexture), false);
            Texture(p, "_texMovieMask", new LivePostTarget(film.MovieMask != null ? film.MovieMask : Texture2D.whiteTexture), false);
        }
        public static Vector2 MovieAspect(int width, int height)
        {
            // ScreenOverlayRender.Render.Apply0x5137FE1..0x513807B. Gcd then 7:3 ceil quantization.
            int a = width, b = height;
            while (b != 0) { int n = a % b; a = b; b = n; }
            float x = (float)width / a, y = (float)height / a;
            float sx = 7, sy = 3;
            if (x / y < 2.3333332538604736f) { sx *= Mathf.Ceil(x / sx); sy *= Mathf.Ceil(y / sy); }
            return new Vector2(x / sx, y / sy);
        }
    }

    // Materials are immutable keyword variants. All scalar/texture data is captured in an MPB,
    // so queued cameras/layers never see a later sample. Each camera owns its scratch lifetime.
    public sealed class LiveNativePostRenderer : IDisposable
    {
        public static readonly string[] ShaderFamilies =
        {
            "PostDofBloom_Rich", "PostDiffusionDofBloom_Rich", "PostDiffusionBloom_Rich", "PostBloom_Rich",
            "PostBlit_Rich", "FastBloom", "WeightedBlur", "DepthOfField34", "SeparableWeightedBlurDof34",
            "RadialBlur", "TiltShiftHdrLensBlur", "ColorCorrectionCurvesSimple", "ColorCorrectionCurves", "ColorCorrectionSelective"
        };
        public static Shader LoadShader(string family) => Resources.Load<Shader>("RenderPipeline/" +
            (family.StartsWith("Extension", StringComparison.Ordinal) ? "LiveNativePost" : "LiveNative") + family);
        private readonly Dictionary<string, Material> _materials = new Dictionary<string, Material>();
        private readonly Dictionary<(string, string), Material> _materialByTuple = new Dictionary<(string, string), Material>();
        private readonly Dictionary<string, RTHandle> _targets = new Dictionary<string, RTHandle>();
        private static readonly Dictionary<string, string> CachedTargetNames = new Dictionary<string, string>(32, StringComparer.Ordinal);
        private static readonly Dictionary<(string, int, string), string> CachedDrawNames = new Dictionary<(string, int, string), string>(64);
        private static readonly char[] SpaceSplit = { ' ' };
        private static int _idNowView, _idOldView, _idInverseView, _idCamProj, _idGlProj, _idCamDepth, _idCamDepthSt, _idCamDepthTexel;
        private static bool _matrixIdsInitialized;
        private static void EnsureMatrixIds()
        {
            if (_matrixIdsInitialized) return;
            _idNowView = Shader.PropertyToID("N_NowView");
            _idOldView = Shader.PropertyToID("N_OldView");
            _idInverseView = Shader.PropertyToID("N_InverseView");
            _idCamProj = Shader.PropertyToID("N_unity_CameraProjection");
            _idGlProj = Shader.PropertyToID("N_glstate_matrix_projection");
            _idCamDepth = Shader.PropertyToID("N_CameraDepthTexture");
            _idCamDepthSt = Shader.PropertyToID("N_CameraDepthTexture_LiveST");
            _idCamDepthTexel = Shader.PropertyToID("N_CameraDepthTexture_LiveTexel");
            _matrixIdsInitialized = true;
        }
        private readonly MaterialPropertyBlock _p = new MaterialPropertyBlock();
        private readonly LiveCameraPostState _state;
        private readonly Func<string, Shader> _shaderProvider;
        private readonly Func<string, int, int, FilterMode, LivePostTarget> _targetDelegate;
        private readonly Func<string, string, Material> _materialDelegate;
        private LivePostTarget _depth;
        private bool _hasExplicitDepth, _disposed;
        private Camera _camera;
        private int _width, _height;
        private uint _generation;
        private Matrix4x4 _previousView;
        private bool _hasViewHistory;
        private readonly LiveNativeColorCurves _curves = new LiveNativeColorCurves();
        public readonly List<string> LastDraws = new List<string>();
        // Main's render-session adapter copies monitor input here: after fog, before combined film/DOF.
        // Callback must record commands, not execute another camera or mutate this source's parameters.
        public Action<CommandBuffer, Camera, LivePostTarget> PreScreenMakeup;
        public LivePostExclusionState Exclusion { get; private set; }
        public LiveNativePostExtensionState Extensions { get; private set; }
        private LiveNativePostExtensionRenderer _extensions;
        public void BindExclusion(LivePostExclusionState exclusion)
        {
            if (exclusion != null && !ReferenceEquals(exclusion.Post, _state)) throw new ArgumentException("Exclusion belongs to another camera state.");
            Exclusion = exclusion;
        }
        public void BindExtensions(LiveNativePostExtensionState extensions)
        {
            if (extensions != null && !ReferenceEquals(extensions.CameraState, _state)) throw new ArgumentException("Extension belongs to another camera state.");
            if (ReferenceEquals(Extensions, extensions)) return;
            _extensions?.Dispose(); Extensions = extensions;
            _extensions = extensions == null ? null : new LiveNativePostExtensionRenderer(extensions, _targetDelegate, _materialDelegate, LastDraws);
        }
        public int AllocatedTargetCount => _targets.Count;
        public int MaterialCount => _materials.Count;
        public LiveNativePostRenderer(LiveCameraPostState state, Func<string, Shader> shaderProvider = null)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _shaderProvider = shaderProvider ?? LoadShader;
            _targetDelegate = Target;
            _materialDelegate = Material;
            _state.Releasing += Dispose;
        }
        private Material Material(string family, string keywords = "")
        {
            keywords = keywords ?? "";
            if (_materialByTuple.TryGetValue((family, keywords), out var material)) return material;
            string key = family + ":" + keywords;
            if (_materials.TryGetValue(key, out material)) { _materialByTuple[(family, keywords)] = material; return material; }
            Shader shader = _shaderProvider(family);
            if (shader == null || !shader.isSupported) throw new InvalidOperationException("Missing or unsupported native post shader: " + family);
            material = CoreUtils.CreateEngineMaterial(shader);
            if (keywords.Length > 0)
                foreach (string keyword in keywords.Split(SpaceSplit, StringSplitOptions.RemoveEmptyEntries)) material.EnableKeyword(keyword);
            _materials.Add(key, material); _materialByTuple[(family, keywords)] = material; return material;
        }
        private LivePostTarget Target(string name, int width, int height, FilterMode filter = FilterMode.Bilinear)
        {
            _targets.TryGetValue(name, out var handle);
            var desc = LiveNativePostParameters.Target(width, height);
            if (!CachedTargetNames.TryGetValue(name, out string rtName))
            {
                rtName = "_LiveNative_" + name;
                CachedTargetNames[name] = rtName;
            }
            RenderingUtils.ReAllocateIfNeeded(ref handle, desc, filter, TextureWrapMode.Clamp, name: rtName);
            _targets[name] = handle; return new LivePostTarget(handle.rt);
        }
        private void Bind(LivePostTarget source)
        {
            EnsureMatrixIds();
            _p.Clear();
            LiveNativePostParameters.Texture(_p, "_MainTex", source);
            LiveNativePostParameters.Vector(_p, "_MainTex_TexelSize", source.Texel);
            LiveNativePostParameters.Vector(_p, "_GlobalMipBias", Vector4.zero);
            LiveNativePostParameters.Vector(_p, "_ZBufferParams", LiveNativePostParameters.ZBuffer(_camera));
            LiveNativePostParameters.Vector(_p, "_GlobalScreenUVScrollParam", _state.ScreenUvScroll);
            LiveNativePostParameters.Vector(_p, "_DimmerColor", _state.Dimmer);
            var worldToCam = _camera.worldToCameraMatrix;
            var proj = _camera.projectionMatrix;
            _p.SetMatrix(_idNowView, worldToCam);
            _p.SetMatrix(_idOldView, _hasViewHistory ? _previousView : worldToCam);
            _p.SetMatrix(_idInverseView, _camera.cameraToWorldMatrix);
            _p.SetMatrix(_idCamProj, proj);
            _p.SetMatrix(_idGlProj, GL.GetGPUProjectionMatrix(proj, true));
            if (_hasExplicitDepth) LiveNativePostParameters.Texture(_p, "_CameraDepthTexture", _depth);
            else
            {
                _p.SetVector(_idCamDepthSt, new Vector4(1, 1, 0, 0));
                _p.SetVector(_idCamDepthTexel, new Vector4(1f / _width, 1f / _height, _width, _height));
            }
        }
        private void Draw(CommandBuffer cmd, LivePostTarget destination, string family, int pass, string keywords = "")
        {
            if (!(destination.Texture is RenderTexture rt)) throw new ArgumentException("Post destination must be a RenderTexture.");
            keywords = keywords ?? "";
            var material = Material(family, keywords);
            if ((uint)pass >= material.passCount) throw new InvalidOperationException("Native post pass absent: " + family + "/" + pass);
            cmd.SetRenderTarget(rt, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store); cmd.SetViewport(new Rect(destination.Viewport.x, destination.Viewport.y, destination.Width, destination.Height));
            CoreUtils.DrawFullScreen(cmd, material, _p, pass);
            if (!CachedDrawNames.TryGetValue((family, pass, keywords), out string drawName))
            {
                drawName = family + "/" + pass + (keywords.Length == 0 ? "" : ":" + keywords);
                CachedDrawNames[(family, pass, keywords)] = drawName;
            }
            LastDraws.Add(drawName);
        }
        private void Copy(CommandBuffer cmd, LivePostTarget from, LivePostTarget to)
        {
            Bind(from); LiveNativePostParameters.Vector(_p, "_DimmerColor", Color.white);
            Draw(cmd, to, "PostBlit_Rich", 0);
        }
        public void Render(CommandBuffer cmd, Camera camera, LivePostTarget source, LivePostTarget destination,
            LivePostTarget? depth = null, bool deferColorCorrection = false)
        {
            if (_disposed || _state.Released) throw new ObjectDisposedException(nameof(LiveNativePostRenderer));
            if (cmd == null || camera == null) throw new ArgumentNullException();
            _camera = camera; _width = source.Width; _height = source.Height;
            _hasExplicitDepth = depth.HasValue; _depth = depth.GetValueOrDefault();
            LastDraws.Clear();
            if (_generation != _state.Generation) { ReleaseTargets(); _hasViewHistory = false; _generation = _state.Generation; }
            EnsureMatrixIds();
            if (!_state.IsEffectCamera) { if (source.Texture != destination.Texture || !source.Viewport.Equals(destination.Viewport)) Copy(cmd, source, destination); return; }
            if (!_hasExplicitDepth) cmd.SetGlobalTexture(_idCamDepth, new RenderTargetIdentifier("_CameraDepthTexture"));
            var current = source;
            // Native preCC is source re-composition at250. A bound owner must have recorded
            // THIS frame/camera/generation; the later550 image is never re-corrected through a mask.
            if (_state.Quality.ColorCorrection && _state.PreColorCorrection.Enabled)
            {
                if (Exclusion != null)
                {
                    if (!Exclusion.IsRecorded(Time.frameCount)) throw new InvalidOperationException("Native pre-color composition250 did not record this camera/frame.");
                }
                else if (_state.PreColorCorrection.ExcludeCharacters != 0 || _state.PreColorCorrection.ExcludeShadows != 0)
                    throw new InvalidOperationException("Native pre-color exclusions require the per-camera source composition owner, not a silhouette mask.");
                else current = ColorCorrection(cmd, current, _state.PreColorCorrection, "PreColor");
            }
            if (_state.Role == LivePostCameraRole.Main && _state.Quality.Fog && _state.Fog.IsValid)
                current = Fog(cmd, current);
            current = RecordExtensions(cmd, current, 550, LiveNativePostExtensionSlot.BeforeScreenMakeup);
            PreScreenMakeup?.Invoke(cmd, camera, current);
            if (_state.DrawType != LivePostDrawType.None) current = Combined(cmd, current);
            if (_state.Quality.Tilt && _state.Tilt.IsValid) current = Tilt(cmd, current);
            current = RecordExtensions(cmd, current, 550, LiveNativePostExtensionSlot.AfterTilt);
            if (_state.Quality.Radial && _state.Radial.IsValid) current = Radial(cmd, current);
            current = RecordExtensions(cmd, current, 550, LiveNativePostExtensionSlot.AfterRadial);
            if (!deferColorCorrection && _state.Quality.ColorCorrection && _state.ColorCorrection.Enabled)
                current = ColorCorrection(cmd, current, _state.ColorCorrection, "Color");
            current = RecordExtensions(cmd, current, 550, LiveNativePostExtensionSlot.AfterColor);
            if (current.Texture != destination.Texture || !current.Viewport.Equals(destination.Viewport)) Copy(cmd, current, destination);
            _previousView = _camera.worldToCameraMatrix; _hasViewHistory = true;
        }
        public void RenderColorCorrection(CommandBuffer cmd, Camera camera, LivePostTarget source, LivePostTarget destination, LivePostTarget? depth = null)
        {
            if (_disposed || _state.Released) throw new ObjectDisposedException(nameof(LiveNativePostRenderer));
            _camera = camera; _width = source.Width; _height = source.Height;
            _hasExplicitDepth = depth.HasValue; _depth = depth.GetValueOrDefault();
            EnsureMatrixIds();
            if (!_hasExplicitDepth) cmd.SetGlobalTexture(_idCamDepth, new RenderTargetIdentifier("_CameraDepthTexture"));
            var current = _state.Quality.ColorCorrection && _state.ColorCorrection.Enabled
                ? ColorCorrection(cmd, source, _state.ColorCorrection, "Color") : source;
            if (current.Texture != destination.Texture || !current.Viewport.Equals(destination.Viewport)) Copy(cmd, current, destination);
        }
        private LivePostTarget RecordExtensions(CommandBuffer cmd, LivePostTarget source, int nativeEvent, LiveNativePostExtensionSlot slot)
            => _extensions == null ? source : _extensions.Record(cmd, _camera, source, _hasExplicitDepth ? _depth : (LivePostTarget?)null, nativeEvent, slot);
        public void RenderExtensions(CommandBuffer cmd, Camera camera, LivePostTarget source, LivePostTarget destination,
            int nativeEvent, LivePostTarget? depth = null)
            => RenderExtensions(cmd, camera, source, destination, nativeEvent, depth,
                LiveNativePostExtensionSlot.BeforeScreenMakeup, LiveNativePostExtensionSlot.AfterColor);
        // RegisterPass0x50D3584/35C8/36F1: Exposure < ColorCorrection < RainSplash at an
        // equal event. The adapter can split those slots without copying or mutating session state.
        public void RenderExtensions(CommandBuffer cmd, Camera camera, LivePostTarget source, LivePostTarget destination,
            int nativeEvent, LivePostTarget? depth, LiveNativePostExtensionSlot firstSlot, LiveNativePostExtensionSlot lastSlot)
        {
            if (_disposed || _state.Released) throw new ObjectDisposedException(nameof(LiveNativePostRenderer));
            if ((uint)firstSlot > (uint)LiveNativePostExtensionSlot.AfterColor) throw new ArgumentOutOfRangeException(nameof(firstSlot));
            if ((uint)lastSlot > (uint)LiveNativePostExtensionSlot.AfterColor || (int)lastSlot < (int)firstSlot)
                throw new ArgumentOutOfRangeException(nameof(lastSlot));
            _camera = camera; _width = source.Width; _height = source.Height;
            _hasExplicitDepth = depth.HasValue; _depth = depth.GetValueOrDefault();
            var current = source;
            for (int slot = (int)firstSlot; slot <= (int)lastSlot; slot++)
                current = RecordExtensions(cmd, current, nativeEvent, (LiveNativePostExtensionSlot)slot);
            if (current.Texture != destination.Texture || !current.Viewport.Equals(destination.Viewport)) Copy(cmd, current, destination);
        }
        public void RenderPreColorCorrection(CommandBuffer cmd, Camera camera, LivePostTarget source, LivePostTarget destination, LivePostTarget? depth = null)
        {
            if (_disposed || _state.Released) throw new ObjectDisposedException(nameof(LiveNativePostRenderer));
            _camera = camera; _width = source.Width; _height = source.Height;
            _hasExplicitDepth = depth.HasValue; _depth = depth.GetValueOrDefault();
            var value = _state.PreColorCorrection;
            // The event250 proxy is already the exclusion-filtered SOURCE. No silhouette pass.
            value.ExcludeCharacters = value.ExcludeShadows = 0; value.ExclusionMask = null;
            var current = value.Enabled && _state.Quality.ColorCorrection ? ColorCorrection(cmd, source, value, "PreColorNative") : source;
            if (current.Texture != destination.Texture || !current.Viewport.Equals(destination.Viewport)) Copy(cmd, current, destination);
        }
        private void BloomUniforms()
        {
            var b = _state.Bloom;
            LiveNativePostParameters.Scalar(_p, "_bloomDofWeight", b.bloomDofWeight);
            LiveNativePostParameters.Scalar(_p, "_BloomIsScreenBlend", b.BloomBlendMode == 0 ? 1 : 0);
            LiveNativePostParameters.Vector(_p, "_ColorParam", new Vector4(b.diffusionBright, b.diffusionSaturation, b.diffusionContrast, b.diffusionThreshold));
        }
        private void DofUniforms()
        {
            LiveNativePostParameters.Vector(_p, "_CurveParams", _state.Dof.Curve(_camera));
            LiveNativePostParameters.Vector(_p, "_InvRenderTargetSize", new Vector4(1f / _width, 1f / _height, 0, 0));
            LiveNativePostParameters.Scalar(_p, "_dofForegroundSize", _state.Dof.ForegroundSize);
            BloomUniforms();
        }
        private LivePostTarget Bloom(CommandBuffer cmd, LivePostTarget source, LivePostTarget? supplied = null)
        {
            var b = _state.Bloom;
            Vector2Int size = _state.Quality.BloomSize(source.Width, source.Height,
                supplied.HasValue ? new Vector2Int(supplied.Value.Width, supplied.Value.Height) : default);
            var a = Target("BloomA", size.x, size.y); var dest = Target("BloomB", size.x, size.y);
            if (b.BloomBlurSize <= 0)
            {
                Bind(source); LiveNativePostParameters.Vector(_p, "_Parameter", new Vector4(0, 0, b.threshold, b.intensity));
                Draw(cmd, a, "FastBloom", 1); return a;
            }
            var from = supplied.GetValueOrDefault();
            if (!supplied.HasValue)
            {
                Bind(source); LiveNativePostParameters.Vector(_p, "_Parameter", new Vector4(0, 0, 0, 1));
                Draw(cmd, a, "FastBloom", 1); from = a;
            }
            var parameter = LiveBloomRenderFeature.NativeParameters.Bloom(source.Width, source.Height, b.BloomBlurSize, b.threshold, b.intensity);
            Bind(from); LiveNativePostParameters.Vector(_p, "_Parameter", parameter); Draw(cmd, dest, "FastBloom", 2);
            Bind(dest); LiveNativePostParameters.Vector(_p, "_Parameter", parameter); Draw(cmd, a, "FastBloom", 3);
            return a;
        }
        private LivePostTarget Blur(CommandBuffer cmd, LivePostTarget source, int width, int height)
        {
            var d = _state.Dof; var a = Target("DofBlur", width, height);
            if (d.BlurType == LiveDofBlurType.Horizon || d.BlurType == LiveDofBlurType.Mixed)
            {
                Bind(source); LiveNativePostParameters.Vector(_p, "offsets", LiveNativePostParameters.MixedOffsets(d.BlurSpread, _width, _height, false));
                if (d.BlurType == LiveDofBlurType.Horizon) { Draw(cmd, a, "WeightedBlur", 0); return a; }
                var b = Target("DofMixed", width, height); Draw(cmd, b, "WeightedBlur", 0);
                Bind(b); LiveNativePostParameters.Vector(_p, "offsets", LiveNativePostParameters.MixedOffsets(d.BlurSpread, _width, _height, true));
                Draw(cmd, a, "WeightedBlur", 1); return a;
            }
            if (d.BlurType == LiveDofBlurType.Disc || (d.BlurType == LiveDofBlurType.BallBlur && d.BallIntensity < 0))
                return Disc(cmd, source, a);
            if (d.BlurType != LiveDofBlurType.BallBlur) throw new InvalidOperationException("Invalid authored DOF blur type.");
            var extract = Target("BallExtract", Math.Max(1, width >> 1), Math.Max(1, height >> 1), d.PointBall ? FilterMode.Point : FilterMode.Bilinear);
            Bind(source); LiveNativePostParameters.Vector(_p, "_Parameter", new Vector4(d.BallPower, d.BallThreshold, d.BallIntensity, 0));
            Draw(cmd, extract, "WeightedBlur", 3);
            var emissive = Target("BallEmissive", width, height);
            Bind(extract); DiscUniforms(d.BallSpread, width, height); Draw(cmd, emissive, "WeightedBlur", 4);
            var plain = Target("BallPlain", width, height); Disc(cmd, source, plain);
            Bind(plain); LiveNativePostParameters.Texture(_p, "_MaskTex", source); LiveNativePostParameters.Texture(_p, "_EmissiveTex", emissive);
            Draw(cmd, a, "WeightedBlur", 5); return a;
        }
        private void DiscUniforms(float spread, int width, int height)
        {
            LiveNativePostParameters.Scalar(_p, "_MaxCoC", LiveNativePostParameters.MaxCoc(spread, height));
            LiveNativePostParameters.Scalar(_p, "_Aspect", (float)height / width);
        }
        private LivePostTarget Disc(CommandBuffer cmd, LivePostTarget source, LivePostTarget destination)
        {
            // BlurBltDisc0x5106C10: both draws use the SAME maxCoC based on destination height.
            var half = Target("DiscHalf", Math.Max(1, destination.Width >> 1), Math.Max(1, destination.Height >> 1));
            Bind(source); DiscUniforms(_state.Dof.BlurSpread, destination.Width, destination.Height); Draw(cmd, half, "WeightedBlur", 2);
            Bind(half); DiscUniforms(_state.Dof.BlurSpread, destination.Width, destination.Height); Draw(cmd, destination, "WeightedBlur", 2);
            return destination;
        }
        private LivePostTarget Diffusion(CommandBuffer cmd, LivePostTarget source, bool dof)
        {
            // DiffusionFastBloom0x510AB20 always allocates source/4; unlike CreateBloomTexture,
            // it has NO Resolution4k extra divider. DOF diffusion uses PrepareDofParam's working size.
            var size = dof ? _state.Quality.DofSize(_width, _height) : new Vector2Int(Math.Max(1, _width / 4), Math.Max(1, _height / 4));
            var a = Target("DiffusionA", size.x, size.y); var b = Target("DiffusionB", size.x, size.y);
            Vector2Int denominator = dof ? _state.Quality.DofSize(_width, _height) : new Vector2Int(Math.Max(1, _width / 2), Math.Max(1, _height / 2));
            Vector4 pixel = new Vector4(_state.Bloom.diffusionBlurSize * .5f / denominator.x, _state.Bloom.diffusionBlurSize * .5f / denominator.y, 0, 0);
            string family = dof ? "PostDiffusionDofBloom_Rich" : "PostDiffusionBloom_Rich";
            Bind(source); BloomUniforms(); LiveNativePostParameters.Vector(_p, "_PixelSize", pixel); Draw(cmd, a, family, dof ? 6 : 0);
            Bind(a); BloomUniforms(); LiveNativePostParameters.Vector(_p, "_PixelSize", pixel); Draw(cmd, b, family, dof ? 7 : 1);
            return b;
        }
        private LivePostTarget Combined(CommandBuffer cmd, LivePostTarget source)
        {
            var draw = _state.DrawType;
            if (draw == LivePostDrawType.OldDof || draw == LivePostDrawType.OldDofFastBloom)
            {
                var old = OldDof(cmd, source);
                if (draw == LivePostDrawType.OldDofFastBloom)
                {
                    var bloom = Bloom(cmd, old); var dest = Target("OldBloom", _width, _height);
                    Bind(old); BloomUniforms(); LiveNativePostParameters.Texture(_p, "_Bloom", bloom);
                    Draw(cmd, dest, "PostBloom_Rich", 0); old = dest;
                }
                return Films(cmd, old, "PostBlit_Rich", -1, 1, 3, null, null, false);
            }
            if (draw == LivePostDrawType.OverlayOnly) return Films(cmd, source, "PostBlit_Rich", -1, 1, 3, null, null, false);
            if (draw == LivePostDrawType.Bloom || draw == LivePostDrawType.DiffusionBloom)
            {
                LivePostTarget? diffusion = draw == LivePostDrawType.DiffusionBloom ? Diffusion(cmd, source, false) : (LivePostTarget?)null;
                var bloom = Bloom(cmd, source);
                return Films(cmd, source, diffusion.HasValue ? "PostDiffusionBloom_Rich" : "PostBloom_Rich",
                    diffusion.HasValue ? 2 : 0, diffusion.HasValue ? 3 : 1, diffusion.HasValue ? 5 : 3, bloom, diffusion, false);
            }
            bool diff = draw == LivePostDrawType.DiffusionDofBloom;
            string family = diff ? "PostDiffusionDofBloom_Rich" : "PostDofBloom_Rich";
            var coc = Target("DofCoc", _width, _height); var size = _state.Quality.DofSize(_width, _height);
            var down = Target("DofDown", size.x, size.y);
            Bind(source); DofUniforms();
            Draw(cmd, coc, family, (diff ? 9 : 7) + (_state.Dof.Quality == LiveDofQuality.BackgroundAndForeground ? 1 : 0));
            Bind(coc); DofUniforms(); Draw(cmd, down, family, 3);
            var blur = Blur(cmd, down, size.x, size.y);
            if (diff) blur = Diffusion(cmd, blur, true);
            bool useBloom = _state.Bloom.IsEnableBloom && _state.Quality.Bloom;
            LivePostTarget? bloomTarget = useBloom ? Bloom(cmd, coc, down) : (LivePostTarget?)null;
            // DiffusionDOF without bloom uses native defaultPass=-1 (copy), not invented diffusion-only.
            return Films(cmd, coc, family, diff ? (useBloom ? 8 : -1) : (useBloom ? 4 : 0),
                diff ? 11 : 9, diff ? 13 : 11, bloomTarget, blur, true);
        }
        private LivePostTarget Films(CommandBuffer cmd, LivePostTarget source, string family, int defaultPass,
            int firstPass, int followingPass, LivePostTarget? bloom, LivePostTarget? blur, bool dof)
        {
            // PostFilmBlit0x51396A0 always evaluates slot0 first (or its default pass), then
            // slots1/2 with the follow-up pass. Folding all valid slots through pass1 double-applies post.
            var a = Target("FilmA", _width, _height, FilterMode.Point); var b = Target("FilmB", _width, _height, FilterMode.Point);
            var current = source;
            for (int i = 0; i < LiveCameraPostState.FilmCount; i++)
            {
                var film = _state.Films[i]; bool valid = _state.Quality.Film && film.IsValid;
                if (i != 0 && !valid) continue;
                var destination = current.Texture == a.Texture ? b : a;
                if (!valid && defaultPass < 0) { Copy(cmd, current, destination); current = destination; continue; }
                Bind(current); DofUniforms();
                LiveNativePostParameters.Texture(_p, "_Bloom", bloom ?? new LivePostTarget(Texture2D.blackTexture));
                if (blur.HasValue) LiveNativePostParameters.Texture(_p, dof ? "_TapLowBackground" : "_RgbTex", blur.Value);
                if (valid)
                {
                    LiveNativePostParameters.Film(_p, film, current.Width, current.Height);
                    Draw(cmd, destination, family, (i == 0 ? firstPass : followingPass) + (film.Value.inverseVignette ? 1 : 0), FilmKeywords(film));
                }
                else Draw(cmd, destination, family, defaultPass);
                current = destination;
            }
            return current;
        }
        private static readonly string[] FilmModeTokens =
        {
            "", "MODE_LERP", "MODE_ADD", "MODE_MUL", "MODE_VIGNETTE_LERP", "MODE_VIGNETTE_ADD",
            "MODE_VIGNETTE_MUL", "MODE_MONOCHROME", "MODE_SCREENBLEND", "MODE_VIGNETT_SCREENBLEND"
        };
        private static readonly string[] FilmBlendTokens =
        {
            "COLOR_ONLY", "BLEND_LERP", "BLEND_ADD", "BLEND_MUL", "BLEND_NONE"
        };
        private static readonly string[,] CachedFilmKeywords = BuildFilmKeywords();
        private static string[,] BuildFilmKeywords()
        {
            var table = new string[FilmModeTokens.Length, FilmBlendTokens.Length];
            for (int m = 0; m < FilmModeTokens.Length; m++)
                for (int b = 0; b < FilmBlendTokens.Length; b++)
                    table[m, b] = FilmModeTokens[m] + " " + FilmBlendTokens[b];
            return table;
        }
        public static string FilmKeywords(LivePostFilm film)
        {
            int mode = (int)film.Value.filmMode;
            if ((uint)mode >= FilmModeTokens.Length) throw new InvalidOperationException("Invalid authored film mode.");
            int blendIdx = film.Value.layerMode == LiveTimelineKeyPostFilmData.LayerMode.Color ? 0
                : film.ColorBlend == LiveTimelineKeyPostFilmData.ColorBlend.Lerp ? 1
                : film.ColorBlend == LiveTimelineKeyPostFilmData.ColorBlend.Additive ? 2
                : film.ColorBlend == LiveTimelineKeyPostFilmData.ColorBlend.Multiply ? 3 : 4;
            return CachedFilmKeywords[mode, blendIdx];
        }
        private LivePostTarget Radial(CommandBuffer cmd, LivePostTarget source)
        {
            var r = _state.Radial;
            if (r.Downsample <= 0) throw new InvalidOperationException("Native radial downsample must be positive.");
            int width = Math.Max(1, _width / r.Downsample), height = Math.Max(1, _height / r.Downsample);
            var a = Target("RadialA", width, height); var b = Target("RadialB", width, height);
            int pass = ((int)r.Type - 1) * 2;
            if (pass < 0 || pass > 8) throw new InvalidOperationException("Invalid native radial type.");
            string keywords = r.Depth ? (r.CancelRectangle ? "ENABLE_DEPTH ENABLE_DEPTH_CANCEL_RECT" : "ENABLE_DEPTH") : "";
            var current = source;
            for (int i = 0; i < Math.Max(1, r.Iteration); i++)
            {
                var to = current.Texture == a.Texture ? b : a;
                Bind(current); RadialUniforms(r); Draw(cmd, to, "RadialBlur", pass, keywords); current = to;
            }
            var dest = Target("RadialFull", _width, _height);
            Bind(source); RadialUniforms(r); LiveNativePostParameters.Texture(_p, "_BlurTex", current);
            Draw(cmd, dest, "RadialBlur", pass + 1, keywords); return dest;
        }
        private void RadialUniforms(LivePostRadial r)
        {
            LiveNativePostParameters.Vector(_p, "_BlurParam", new Vector4(r.Offset.x, r.Offset.y, r.EllipseDirection.x, r.EllipseDirection.y));
            // Native Quaternion.Euler(0,0,-roll) * Vector2.right, not a power-dependent angle.
            float angle = -r.Roll * Mathf.Deg2Rad;
            LiveNativePostParameters.Vector(_p, "_BlurParamEx", r.Type == MoveBlurType.Roll ? new Vector4(Mathf.Cos(angle), Mathf.Sin(angle), 0, 0) : Vector4.zero);
            LiveNativePostParameters.Scalar(_p, "_BlurStartArea", r.StartArea);
            LiveNativePostParameters.Scalar(_p, "_BlurEndArea", LiveNativePostParameters.RadialAreaDifference(r.StartArea, r.EndArea));
            LiveNativePostParameters.Scalar(_p, "_BlurPower", r.Power);
            float range = Mathf.Max(1, _camera.farClipPlane - _camera.nearClipPlane);
            LiveNativePostParameters.Scalar(_p, "_DepthPowerFront", r.Depth ? Mathf.Clamp01((r.FrontDepth - _camera.nearClipPlane) / range) : 0);
            LiveNativePostParameters.Scalar(_p, "_DepthPowerBack", r.Depth ? Mathf.Clamp01((r.BackDepth - _camera.nearClipPlane) / range) : 0);
            Vector4 rect = r.DepthCancelRectangle; rect.z += rect.x; rect.w += rect.y;
            if (r.ExpandCancelRectangle) rect += new Vector4(-r.CancelBlendLength, -r.CancelBlendLength, r.CancelBlendLength, r.CancelBlendLength);
            LiveNativePostParameters.Vector(_p, "_DepthCancelRect", r.Depth ? rect : Vector4.zero);
            LiveNativePostParameters.Scalar(_p, "_DepthCancelBlendLength", r.Depth ? r.CancelBlendLength : 0);
        }
        private LivePostTarget Tilt(CommandBuffer cmd, LivePostTarget source)
        {
            var t = _state.Tilt;
            int width = t.Downsample > 0 ? Math.Max(1, _width >> t.Downsample) : _width;
            int height = t.Downsample > 0 ? Math.Max(1, _height >> t.Downsample) : _height;
            var low = Target("TiltLow", width, height); var full = Target("TiltFull", _width, _height);
            Bind(source); LiveNativePostParameters.Scalar(_p, "_BlurSize", Mathf.Max(0, t.MaxBlurSize));
            LiveNativePostParameters.Scalar(_p, "_BlurArea", t.BlurArea);
            float roll = t.Roll * Mathf.Deg2Rad;
            LiveNativePostParameters.Vector(_p, "_Params", new Vector4(t.Offset.x, t.Offset.y, Mathf.Sin(roll), Mathf.Cos(roll)));
            Draw(cmd, low, "TiltShiftHdrLensBlur", (int)t.Quality * 2 + (t.Mode == TiltShiftMode.TiltShift ? 0 : 1));
            if (t.Downsample <= 0) return low;
            Bind(source); LiveNativePostParameters.Texture(_p, "_Blurred", low); Draw(cmd, full, "TiltShiftHdrLensBlur", 6);
            return full;
        }
        private LivePostTarget ColorCorrection(CommandBuffer cmd, LivePostTarget source, LivePostColorCorrection value, string name)
        {
            _curves.Update(value, name);
            var dest = Target(name, _width, _height); Bind(source);
            _curves.Bind(_p, name);
            LiveNativePostParameters.Scalar(_p, "_Saturation", value.Saturation);
            LiveNativePostParameters.Scalar(_p, "_PostFilmPower", value.MaskType == 0 ? 0 : value.MaskPower);
            LiveNativePostParameters.Vector(_p, "_PostFilmOffsetParam", value.MaskOffset);
            LiveNativePostParameters.Vector(_p, "_PostFilmOptionParam", value.MaskType == 2 ? value.MaskVignetteOption : value.MaskCornerPower);
            float angle = value.MaskRoll * Mathf.Deg2Rad;
            LiveNativePostParameters.Vector(_p, "_PostFilmRollParameter", new Vector4(Mathf.Sin(angle), Mathf.Cos(angle), (float)_width / _height, 0));
            LiveNativePostParameters.Vector(_p, "_PostFilmScaleParameter", new Vector4(1 / value.MaskScale.x, 1 / value.MaskScale.y, 1, 1));
            LiveNativePostParameters.Scalar(_p, "_PostFilmIsInverseVignette", value.InverseMask ? 1 : 0);
            Draw(cmd, dest, value.Mode == 0 ? "ColorCorrectionCurvesSimple" : "ColorCorrectionCurves", 0,
                value.Mode == 0 ? value.MaskType == 2 ? "MASK_VIGNETTE" : "MASK_RECTANGLE" : "");
            if (value.Selective)
            {
                var selected = Target(name + "Selective", _width, _height); Bind(dest);
                LiveNativePostParameters.Vector(_p, "selColor", value.FromColor); LiveNativePostParameters.Vector(_p, "targetColor", value.ToColor);
                Draw(cmd, selected, "ColorCorrectionSelective", 0); dest = selected;
            }
            if (value.ExcludeCharacters != 0 || value.ExcludeShadows != 0)
                throw new InvalidOperationException("Native exclusions must be composed with real foreground geometry by LivePostExclusionRenderFeature before post processing.");
            return dest;
        }
        private LivePostTarget OldDof(CommandBuffer cmd, LivePostTarget source)
        {
            var d = _state.Dof; float range = _camera.farClipPlane - _camera.nearClipPlane;
            float focal = d.Focal01(_camera);
            if (!d.SimpleTweak && d.FocalTransform == null)
                focal = Mathf.Max(0, (_camera.WorldToViewportPoint(_camera.transform.position + _camera.transform.forward * (d.OldFocalDistance - _camera.nearClipPlane)).z) / range);
            float start = d.SimpleTweak ? 1 / (focal * Mathf.Max(.1f, d.Smoothness)) : d.OldStartCurve;
            float end = d.SimpleTweak ? 1 / (focal * Mathf.Max(.1f, d.Smoothness)) : d.OldEndCurve;
            var curve = new Vector4(start, end, d.FocalSize / range * .5f, focal);
            int w = Math.Max(1, _width / 2), h = Math.Max(1, _height / 2);
            var coc = Target("OldCoc", _width, _height); var medium = Target("OldMedium", w, h);
            var low = Target("OldLow", w, h); var focus = Target("OldFocus", w, h); var dest = Target("OldDofFull", _width, _height);
            Copy(cmd, source, coc); // Native pass3 writes alpha only into the existing source color.
            Bind(source); LiveNativePostParameters.Vector(_p, "_CurveParams", curve); LiveNativePostParameters.Scalar(_p, "_ForegroundBlurExtrude", d.OldForegroundExtrude);
            Draw(cmd, coc, "DepthOfField34", 3);
            OldDownsample(cmd, coc, medium); OldBlur(cmd, medium, medium, 4, d.BlurSpread);
            OldDownsample(cmd, medium, low); OldBlur(cmd, low, low, 0, d.BlurSpread);
            Bind(coc); LiveNativePostParameters.Texture(_p, "_TapLow", low); LiveNativePostParameters.Texture(_p, "_TapMedium", medium);
            Draw(cmd, focus, "SeparableWeightedBlurDof34", 3);
            bool foreground = (int)d.Quality > 1 && d.FocalPoint > _camera.nearClipPlane;
            if (foreground)
            {
                var foregroundFull = Target("OldForeground", _width, _height);
                Bind(coc); LiveNativePostParameters.Vector(_p, "_CurveParams", curve); LiveNativePostParameters.Texture(_p, "_TapLowBackground", focus); LiveNativePostParameters.Texture(_p, "_TapMedium", medium);
                Draw(cmd, foregroundFull, "DepthOfField34", 0);
                Bind(foregroundFull); LiveNativePostParameters.Vector(_p, "_CurveParams", curve); Draw(cmd, coc, "DepthOfField34", 5);
                OldDownsample(cmd, coc, medium); OldBlur(cmd, medium, medium, 2, d.BlurSpread); OldBlur(cmd, medium, low, 1, d.BlurSpread);
                Copy(cmd, low, focus);
            }
            Copy(cmd, coc, dest); // foreground pass4 is RGB-only; preserve source alpha.
            Bind(coc); LiveNativePostParameters.Vector(_p, "_CurveParams", curve);
            LiveNativePostParameters.Scalar(_p, "_ForegroundBlurExtrude", d.OldForegroundExtrude);
            LiveNativePostParameters.Texture(_p, "_TapLowBackground", focus); LiveNativePostParameters.Texture(_p, "_TapLowForeground", focus); LiveNativePostParameters.Texture(_p, "_TapMedium", medium);
            Draw(cmd, dest, "DepthOfField34", foreground ? 4 : 0); return dest;
        }
        private void OldDownsample(CommandBuffer cmd, LivePostTarget source, LivePostTarget destination)
        {
            Bind(source); LiveNativePostParameters.Vector(_p, "_InvRenderTargetSize", new Vector4(1f / destination.Width, 1f / destination.Height, 0, 0));
            Draw(cmd, destination, "DepthOfField34", 6);
        }
        private void OldBlur(CommandBuffer cmd, LivePostTarget source, LivePostTarget destination, int pass, float spread)
        {
            var temp = Target("OldBlur", destination.Width, destination.Height);
            Bind(source); LiveNativePostParameters.Texture(_p, "_TapHigh", source);
            LiveNativePostParameters.Vector(_p, "offsets", new Vector4(0, spread / 512f, 0, 0)); Draw(cmd, temp, "SeparableWeightedBlurDof34", pass);
            // Native OldDofBlurFg0x5109D40 second draw is source -> temp, NOT temp -> source.
            // Preserve this double write when from==to; consumers subsequently use the original source.
            Bind(source); LiveNativePostParameters.Texture(_p, "_TapHigh", source);
            LiveNativePostParameters.Vector(_p, "offsets", new Vector4(spread / ((float)_width / _height) / 512f, 0, 0, 0));
            Draw(cmd, temp, "SeparableWeightedBlurDof34", pass);
        }
        private LivePostTarget Fog(CommandBuffer cmd, LivePostTarget source) => LiveNativePostAuxiliary.Fog(cmd, source, _depth, _hasExplicitDepth, _camera, _state, _targetDelegate, _p, _materials, LastDraws);
        private void ReleaseTargets() { foreach (var rt in _targets.Values) rt?.Release(); _targets.Clear(); }
        public void Dispose()
        {
            if (_disposed) return; _disposed = true; _state.Releasing -= Dispose;
            ReleaseTargets(); _extensions?.Dispose(); _extensions = null; Extensions = null; Exclusion = null;
            foreach (var material in _materials.Values) CoreUtils.Destroy(material); _materials.Clear(); _materialByTuple.Clear(); _curves.Dispose();
        }
    }
}
