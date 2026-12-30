using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using VRM10.MToon10;

namespace Gallop.Live
{
    // Ordinary live ownership, separate from renderer scratch and saved pipeline assets.
    // Native parameter/capture callbacks retain identity when camera selection or size changes.
    public sealed class LiveRenderSession : IDisposable
    {
        private readonly Director director;
        private readonly LiveTimelineControl control;
        private readonly List<IDisposable> featureBindings = new List<IDisposable>();
        private readonly Dictionary<Camera, float> originalDepth = new Dictionary<Camera, float>();
        private readonly Dictionary<Camera, float> appliedDepth = new Dictionary<Camera, float>();
        private readonly Func<int, (int charaId, int dressId)?> previousCharacter;
        private readonly Action<string> previousReport;
        private readonly Func<int, (int charaId, int dressId)?> characterProvider;
        private readonly Action<string> report;
        private readonly LiveMovieAssetProvider assets;
        private readonly LivePostMovieBinding moviePost;
        private readonly IDisposable movieContext;
        private readonly HashSet<Camera> cameras = new HashSet<Camera>();
        private readonly Dictionary<Camera, IDisposable> cameraFov = new Dictionary<Camera, IDisposable>();
        private readonly Dictionary<Camera, IDisposable> cameraGlobals = new Dictionary<Camera, IDisposable>();
        private readonly HashSet<Camera> reflectionScopes = new HashSet<Camera>();
        private LiveNativeFrameBufferSettings.LayoutInstance presentationLayout;
        private LiveNativePostExtensionMaskFeature mask;
        private LivePostExclusionRenderFeature exclusion;
        private LiveNativeShadowSettingsReader.Settings shadowSettings;
        private LiveNativeShadowSoftTexture shadowSoft;
        private readonly List<LiveNativeShadowRenderFeature> shadowFeatures = new List<LiveNativeShadowRenderFeature>();
        private readonly List<LiveNativeReflectionRenderFeature> reflectionFeatures = new List<LiveNativeReflectionRenderFeature>();
        private readonly Dictionary<Camera, ReflectionCameraLease> reflectionBindings = new Dictionary<Camera, ReflectionCameraLease>();
        private int auxiliaryRenderer, reflectionRenderer;
        private bool disposed, hooked, resizing;
        private IDisposable mainRedirect;
        private GameObject presentationRoot;
        private long tick = -1;
        private float time;

        public LiveNativeQualityContext Quality { get; private set; }
        public LiveNativeModelLayerMap Layers { get; }
        public LiveRenderPipelineLease Pipeline { get; private set; }
        public LiveNativeFrameBuffer FrameBuffer { get; private set; }
        public LiveNativeShadowSession Shadows { get; private set; }
        public LiveNativeReflectionSession Reflections { get; private set; }
        public Camera PresentationCamera { get; private set; }
        public LiveCameraPostRegistry Post { get; private set; }
        public LiveMovieLibrary Movies { get; private set; }
        public LiveMonitorSession Monitor { get; private set; }
        public LiveMultiCameraCompositeSession Composite { get; private set; }
        public LiveMonitorScreenCapture Still { get; private set; }
        public LiveNativePostExtensionSession Extensions { get; private set; }
        public LivePostTimelineSession Timeline { get; private set; }
        public LiveNativeFlareDataResolver FlareData { get; private set; }
        public LiveFlareSession Flares { get; private set; }
        public ILiveMovieExactAssetProvider Assets => assets;
        public Camera MainCamera { get; private set; }
        public IReadOnlyCollection<Camera> RenderCameras => cameras;
        public bool IsDisposed => disposed;

        public IEnumerable<UnityEngine.Object> ReadPropAssets(UmaDatabaseEntry entry)
        {
            RequireMutable();
            return assets.ReadBundleAssets(entry);
        }

        public LiveRenderSession(Director owner, IReadOnlyList<Camera> mainCameras, IReadOnlyList<Camera> insetCameras,
            Camera activeMain, LiveNativeQualityContext quality, LiveNativeModelLayerMap layers,
            bool directorBloomEnabled, string persistentPath, LiveMonitorCameraSettings monitorSettings = null,
            LiveNativeFrameBufferSettings frameBufferSettings = null)
        {
            director = owner != null ? owner : throw new ArgumentNullException(nameof(owner));
            control = owner._liveTimelineControl != null ? owner._liveTimelineControl
                : throw new InvalidOperationException("Native timeline must load before the renderer.");
            Quality = quality ?? throw new ArgumentNullException(nameof(quality));
            Layers = layers ?? throw new ArgumentNullException(nameof(layers));
            if (mainCameras == null || insetCameras == null || activeMain == null)
                throw new ArgumentNullException("Explicit native camera arrays and active main are required.");
            if (!mainCameras.Contains(activeMain) || mainCameras.Any(camera => camera == null)
                || insetCameras.Any(camera => camera == null)
                || mainCameras.Concat(insetCameras).Distinct().Count() != mainCameras.Count + insetCameras.Count)
                throw new InvalidOperationException("Native main and inset cameras must be distinct, complete and ordered.");
            if (control.MonitorSession != null || control.PostTimeline != null || control.NativeComposite != null)
                throw new InvalidOperationException("The timeline already has a render owner.");
            previousCharacter = control.MonitorSources.GetCharacter;
            previousReport = control.MonitorSources.ReportUnresolved;
            characterProvider = Character;
            report = message => throw new InvalidOperationException("Native live source: " + message);
            try
            {
                assets = new LiveMovieAssetProvider(UmaViewerMain.Instance.AbList);
                var performers = owner.NativeActors.Select(actor => new LivePerformer(actor.Plan.Context.CharacterId,
                    actor.Plan.Models.Select(model => model.DressId))).ToArray();
                Movies = LiveMovieLibrary.Load(owner.live.AuthoredSettings, owner.live.MusicId, quality.GameQuality,
                    control.data.worksheetList, performers, quality.LiveFlags.IsMonitor, assets);
                movieContext = Movies.Bind(control.MonitorSources);
                control.MonitorSources.GetCharacter = characterProvider;
                control.MonitorSources.ReportUnresolved = report;
                Post = new LiveCameraPostRegistry(owner, quality.PostQuality);
                shadowSettings = LiveNativeShadowSettingsReader.ReadInstalled(persistentPath);
                shadowSoft = LiveNativeShadowSoftTexture.ReadInstalled(persistentPath);
                Shadows = new LiveNativeShadowSession();
                frameBufferSettings = frameBufferSettings ?? LiveNativeFrameBufferSettings.ReadInstalled(persistentPath);
                FrameBuffer = new LiveNativeFrameBuffer(quality, frameBufferSettings);
                presentationRoot = new GameObject("NativeLivePresentation");
                presentationRoot.SetActive(false);
                presentationRoot.transform.SetParent(owner.transform, false);
                PresentationCamera = presentationRoot.AddComponent<Camera>();
                frameBufferSettings.Apply(PresentationCamera);
                if (frameBufferSettings.NativePresentationLayout == null)
                    throw new InvalidOperationException("Native live presentation requires its exact authored UI rectangle layout.");
                presentationLayout = frameBufferSettings.NativePresentationLayout.Create(PresentationCamera, owner.transform);
                FrameBuffer.BindPresentation((q, size) => presentationLayout.Evaluate(q, size, director.NativeDisplayMode,
                    LivePresentationSafeArea.ToLogical(Screen.safeArea, PresentationCamera.pixelRect, q.LogicalScreenSize)));
                PresentationCamera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
                Post.Bind(PresentationCamera, LivePostCameraRole.Other);
                foreach (var camera in mainCameras)
                {
                    FrameBuffer.BindSource(camera, LiveNativeFrameBuffer.SourceRole.Main, FrameBuffer.NormalColor,
                        LiveNativeFrameBuffer.AntiAliasRequest.Auto);
                    Post.Bind(camera, LivePostCameraRole.Main);
                    LiveNativePostStartup.InitializeMain(Post.State(camera), directorBloomEnabled, true, control.data.maxForcalSize);
                }
                for (int i = 0; i < insetCameras.Count; i++) Post.Bind(insetCameras[i], LivePostCameraRole.Inset, i);
                moviePost = new LivePostMovieBinding(Movies, quality.LiveFlags.IsMonitor);
                Timeline = new LivePostTimelineSession(Post, moviePost, () => MainCamera, control, BlinkColor);
                Timeline.BeforeFog = control.UpdateNativeEnvironmentBeforeFog;
                control.NativeEnvironment.OnMirror += ApplyEnvironmentMirror;
                control.NativeEnvironment.OnWater += ApplyEnvironmentWater;
                control.NativeEnvironment.OnFov += ApplyEnvironmentFovShift;
                Monitor = new LiveMonitorSession(control, control.MonitorSources, quality.VirtualResolution3D,
                    quality.LiveFlags.IsMonitor, quality.LiveFlags.IsMonitorCamera, persistentPath, monitorSettings);
                foreach (var camera in Monitor.Cameras) Post.Bind(camera, LivePostCameraRole.Monitor);
                Monitor.Evaluator.PositionMode = (locator, part) => locator is LiveTimelineCharaLocator actor
                    ? actor.GetNativePosition(part) : throw new InvalidOperationException("Native position locator is unavailable.");
                Monitor.Evaluator.PropsAttachNode = PropsAttachNode;
                Composite = new LiveMultiCameraCompositeSession(activeMain, insetCameras.Count, quality.VirtualResolution3D);
                for (int i = 0; i < insetCameras.Count; i++)
                {
                    Composite.BindSource(i, insetCameras[i]);
                    SetDepth(insetCameras[i], i + 1); // MultiCameraInitializer0x4DBCEF4.
                }
                for (int i = 0; i < insetCameras.Count; i++)
                    FrameBuffer.BindSource(insetCameras[i], LiveNativeFrameBuffer.SourceRole.Inset,
                        Composite.SourceTexture(i), LiveNativeFrameBuffer.AntiAliasRequest.Auto);
                foreach (var camera in Monitor.Cameras)
                    FrameBuffer.BindSource(camera, LiveNativeFrameBuffer.SourceRole.Monitor,
                        camera.targetTexture, LiveNativeFrameBuffer.AntiAliasRequest.Auto);
                FrameBuffer.AfterPublish = SaveMain;
                Still = new LiveMonitorScreenCapture(activeMain);
                // Native extension channels (light shafts/hatching/edge/chromatic/fluctuation/
                // tone/exposure/vortex/transmitted/lens distortion). Providers resolve exact
                // Director state per evaluation, never cached copies.
                Extensions = LiveNativePostExtensionSession.Bind(Post, () => MainCamera, control.data, quality,
                    assets, () => mainCameras);
                Timeline.Extensions = Extensions;
                Extensions.TimelineTimescale = () => control.Timescale;
                // Fluctuation0x4D2B373 reads LiveTimeController.IsCalcElapsedTime,
                // not audio.isPlaying or a comparison against Unity Time.timeScale.
                Extensions.IsPlaying = () => director.NativeIsCalcElapsedTime;
                Extensions.CurrentLiveTime = () => director._liveCurrentTime;
                Extensions.Actors = new LivePostExclusionActors(() => director.NativeActors.Count,
                    ExclusionActorModels, ExclusionActorShadows);
                Extensions.StageRenderers = ExclusionStageRenderers();
                Extensions.NativeSourceMaterial = (renderer, slot) => director._stageController != null
                    ? director._stageController.GetNativeSourceMaterial(renderer, slot) : null;
                FlareData = new LiveNativeFlareDataResolver(UmaViewerMain.Instance.AbList, assets);
                Flares = new LiveFlareSession(control.data.lensFlareSetting, quality.LiveFlags.IsLensflare,
                    quality.LiveFlags.IsLensflare, layers.SystemUiCullingMask, FlareData);
                var template = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                if (template == null) throw new InvalidOperationException("Native live rendering requires the active URP asset.");
                Pipeline = new LiveRenderPipelineLease(owner, template);
                Reflections = new LiveNativeReflectionSession(owner, quality, layers, () => MainCamera,
                    index => index >= 0 && index < insetCameras.Count ? insetCameras[index] : null,
                    camera => Post.TryGet(camera, out var state) && state.Role == LivePostCameraRole.Main
                        ? FrameBuffer.FieldOfViewFactor : 1f, RegisterReflectionCamera)
                {
                    Assets = assets,
                    Actors = () => director.NativeActors,
                    FootTransform = ReflectionAnkle,
                    Props = ReflectionProps,
                    IsPaused = () => director.NativePlaybackPaused,
                    DeltaTime = () => Time.deltaTime,
                    ChangeCharacterLayersOnlyDuringMirrorRendering = control.data.IsChangedCharaLayerOnlyMirrorRendering,
                    RenderMirrorObjectOnlyOnBaseCamera = control.data.IsRenderMirrorObjectOnlyOnBaseCamera,
                    PrepareTargetReplacement = (camera, previous, next) =>
                        FrameBuffer.PrepareLogicalTargetReplacement(camera.Camera, previous, next)
                };
                control.OnUpdateMirrorReflection += ApplyMirror;
                mask = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativePostExtensionMaskFeature>());
                mask.Bind(Extensions);
                exclusion = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LivePostExclusionRenderFeature>());
                exclusion.Bind(Post, Extensions.Actors, layers);
                int renderer = Pipeline.AddSessionRenderer(Pipeline.RendererIndex(activeMain));
                var graph = new List<ScriptableRendererFeature>();
                var reflection = CreateReflectionFeature();
                var post = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveCameraPostRenderFeature>());
                post.Bind(Post, Extensions, exclusion);
                var framebuffer = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativeCopySurfaceRenderFeature>());
                framebuffer.Bind(Post, FrameBuffer, PresentationCamera, (camera, color, depth) =>
                {
                    post.RebindTargets(camera, color, depth);
                    mask.RebindTargets(camera, color, depth);
                    reflection.RebindTargets(camera, color, depth);
                });
                graph.Add(framebuffer); // Descriptor/resolve owner precedes every source target snapshot.
                graph.Add(CreateShadowFeature());
                graph.Add(reflection); // Water history is published before the source's transparent receivers.
                // Equal native events retain insertion order: exclusion before ordinary250,
                // transmitted mask before post550. Event sorting alone cannot enforce these ties.
                graph.Add(exclusion);
                graph.Add(mask);
                post.PreScreenMakeup = (command, camera, source) => Monitor.RecordPreScreenMakeup(command, camera,
                    new LiveMonitorImageView(source.Texture, new Vector2Int(source.Width, source.Height), source.ScaleBias));
                graph.Add(post);
                var objects = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativeCharacterRenderFeature>());
                objects.Bind(Post, camera => new LiveNativeCharacterRenderFeature.CameraContext(
                    LiveNativeCharacterRenderFeature.NativeDefaultRenderingLayerMask));
                graph.Add(objects);
                if (owner.HasVrmActors)
                    graph.Add(Pipeline.OwnFeature(ScriptableObject.CreateInstance<MToonOutlineRenderFeature>()));
                graph.Add(Pipeline.OwnFeature(ScriptableObject.CreateInstance<NativeProjectedLightingRenderFeature>()));
                graph.Add(Pipeline.OwnFeature(ScriptableObject.CreateInstance<NativeLensFlareRenderFeature>()));
                var still = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveMonitorCaptureRenderFeature>());
                still.CapturePreScreenMakeup = false; still.CaptureSavedMain = false; still.CaptureStill = true;
                graph.Add(still);
                var composite = Pipeline.OwnFeature(ScriptableObject.CreateInstance<MultiCameraCompositeRenderFeature>());
                featureBindings.Add(composite.Bind(Composite)); graph.Add(composite);
                Pipeline.SetFeatures(renderer, graph);
                auxiliaryRenderer = Pipeline.AddSessionRenderer(Pipeline.RendererIndex(activeMain));
                var auxiliaryObjects = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativeCharacterRenderFeature>());
                auxiliaryObjects.Bind(Post, camera => new LiveNativeCharacterRenderFeature.CameraContext(
                    LiveNativeCharacterRenderFeature.NativeDefaultRenderingLayerMask));
                var auxiliaryFeatures = new List<ScriptableRendererFeature>
                {
                    CreateShadowFeature(),
                    auxiliaryObjects,
                    Pipeline.OwnFeature(ScriptableObject.CreateInstance<NativeProjectedLightingRenderFeature>())
                };
                if (owner.HasVrmActors)
                    auxiliaryFeatures.Insert(2, Pipeline.OwnFeature(ScriptableObject.CreateInstance<MToonOutlineRenderFeature>()));
                Pipeline.SetFeatures(auxiliaryRenderer, auxiliaryFeatures);
                // Mirrors need their own culling/light/shadow submissions, but never the
                // main camera's bloom, exclusion, monitor capture or final composition.
                reflectionRenderer = Pipeline.AddSessionRenderer(Pipeline.RendererIndex(activeMain));
                var mirrorReflection = CreateReflectionFeature();
                var mirrorFramebuffer = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativeCopySurfaceRenderFeature>());
                mirrorFramebuffer.Bind(Post, FrameBuffer, PresentationCamera, mirrorReflection.RebindTargets);
                var mirrorObjects = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativeCharacterRenderFeature>());
                mirrorObjects.Bind(Post, Reflections.CharacterContext);
                var mirrorFeatures = new List<ScriptableRendererFeature>
                {
                    mirrorFramebuffer,
                    CreateShadowFeature(),
                    mirrorReflection,
                    mirrorObjects,
                    Pipeline.OwnFeature(ScriptableObject.CreateInstance<NativeProjectedLightingRenderFeature>())
                };
                if (owner.HasVrmActors)
                    mirrorFeatures.Insert(4, Pipeline.OwnFeature(ScriptableObject.CreateInstance<MToonOutlineRenderFeature>()));
                Pipeline.SetFeatures(reflectionRenderer, mirrorFeatures);
                int uiRenderer = Pipeline.AddSessionRenderer(Pipeline.RendererIndex(PresentationCamera));
                var presentation = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativeCopySurfaceRenderFeature>());
                presentation.Bind(Post, FrameBuffer, PresentationCamera, post.RebindTargets);
                Pipeline.SetFeatures(uiRenderer, new ScriptableRendererFeature[] { presentation, CreateShadowFeature() });
                Pipeline.BindCamera(PresentationCamera, uiRenderer);
                cameras.Add(PresentationCamera);
                featureBindings.Add(Shadows.RegisterInstalled(PresentationCamera, shadowSettings, () => false, shadowSoft.Texture));
                foreach (var camera in mainCameras.Concat(insetCameras).Concat(Monitor.Cameras))
                {
                    cameras.Add(camera); Pipeline.BindCamera(camera, renderer);
                    Flares.BindCamera(camera); // No FlareLayer on a monitor means native non-admission.
                    featureBindings.Add(Shadows.RegisterInstalled(camera, shadowSettings,
                        () => Quality.LiveFlags.IsRealShadow, shadowSoft.Texture, null, null, EffectiveShadowBias));
                }
                control.NativeLayers = layers;
                control.NativeComposite = Composite;
                control.ScreenCaptures = Still;
                control.PostTimeline = Timeline;
                control.SetMonitorSession(Monitor);
                control.AllowPropsShadow = quality.LiveFlags.IsRealShadow;
                SetMainCamera(activeMain);
                Pipeline.Install();
                presentationRoot.SetActive(true);
                PresentationCamera.enabled = frameBufferSettings.Enabled;
                RenderPipelineManager.beginCameraRendering += BeforeCamera;
                RenderPipelineManager.endCameraRendering += EndCamera;
                hooked = true;
            }
            catch (Exception startup)
            {
                try { Dispose(); }
                catch (Exception cleanup) { throw new AggregateException("Native render startup and rollback failed.", startup, cleanup); }
                throw;
            }
        }

        private (int charaId, int dressId)? Character(int index)
        {
            if (index < 0 || index >= director.NativeActors.Count) return null;
            var actor = director.NativeActors[index];
            return actor?.CurrentContext != null ? (actor.Plan.Context.CharacterId, actor.CurrentContext.DressId)
                : ((int charaId, int dressId)?)null;
        }
        private Transform PropsAttachNode(LiveCharaPositionFlag flags, int propIndex, int nodeIndex)
        {
            for (int i = 0; i < director.NativeActors.Count; i++)
                if (LiveCharaSlots.Contains(flags, i) && director.propsManager.TryGetPropsAttachNodeTransform(i,
                    director.NativeActors[i].ActiveModelIndex, propIndex, nodeIndex, out var node)) return node;
            return null;
        }
        private void ApplyEnvironmentMirror(ref EnvironmentMirrorUpdateInfo info)
        {
            if (Quality.LiveFlags.IsReflection && info.isValid)
                director._stageController?.ApplyEnvironmentMirror(ref info);
        }
        private void ApplyEnvironmentWater(ref EnvironmentWaterReflectionUpdateInfo info)
            => director._stageController?.ApplyEnvironmentWater(ref info);
        private void ApplyEnvironmentFovShift(ref EnvironmentStageFovShiftUpdateInfo info)
            => director._stageController?.ApplyEnvironmentFovShift(ref info);

        private bool BlinkColor(ref Color color, int hash, int index, float power, bool adjusted)
        {
            return director._stageController != null
                && director._stageController.TryGetBlinkLightColor(ref color, hash, index, power, adjusted);
        }
        private void ApplyMirror(in LiveTimelineControl.MirrorReflectionUpdateInfo info) => Reflections.ApplyMirror(in info);
        private Transform ReflectionAnkle(int slot, bool left)
        {
            if (slot < 0 || slot >= director.NativeCharacterShadows.Count)
                throw new InvalidOperationException("Native water actor ankle providers are not initialized.");
            if (!director.NativeCharacterShadows[slot].TryGetAnkleTransform(!left, out var ankle))
                throw new InvalidOperationException("Native water requires the active model's authored ankle, not its shadow Position fallback.");
            return ankle;
        }
        private IReadOnlyList<LiveProp> ReflectionProps()
        {
            var result = new List<LiveProp>();
            for (int actor = 0; actor < director.NativeActors.Count; actor++)
                for (int dress = 0; dress < director.NativeActors[actor].Models.Count; dress++)
                    for (int index = 0; index < director.propsManager.GetPropsCount(actor, dress); index++)
                        if (director.propsManager.TryGetProps(actor, dress, index, out var prop)) result.Add(prop);
            return result;
        }
        private LiveNativeReflectionRenderFeature CreateReflectionFeature()
        {
            var feature = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativeReflectionRenderFeature>());
            feature.Bind(Reflections); reflectionFeatures.Add(feature); return feature;
        }
        private IDisposable RegisterReflectionCamera(LiveNativeReflectionCamera descriptor)
        {
            RequireMutable();
            if (descriptor == null || descriptor.IsDisposed || descriptor.Camera == null || descriptor.TargetTexture == null)
                throw new ArgumentException("A live reflection camera and its created logical target are required.", nameof(descriptor));
            var camera = descriptor.Camera;
            if (cameras.Contains(camera)) throw new InvalidOperationException("Reflection camera already belongs to this render session.");
            var binding = new ReflectionCameraLease(this, camera);
            reflectionBindings.Add(camera, binding);
            try
            {
                Post.Bind(camera, LivePostCameraRole.Mirror);
                Pipeline.BindCamera(camera, reflectionRenderer);
                FrameBuffer.BindSource(camera, LiveNativeFrameBuffer.SourceRole.Mirror, descriptor.TargetTexture,
                    LiveNativeFrameBuffer.AntiAliasRequest.Auto);
                binding.Shadow = Shadows.RegisterInstalled(camera, shadowSettings, () => descriptor.EnableRealShadow,
                    shadowSoft.Texture, null, null, EffectiveShadowBias);
                cameras.Add(camera);
                director._stageController?.RegisterNativeRenderCamera(camera);
                return binding;
            }
            catch (Exception startup)
            {
                try { binding.Dispose(); }
                catch (Exception cleanup) { throw new AggregateException("Reflection camera registration and rollback failed.", startup, cleanup); }
                throw;
            }
        }
        private sealed class ReflectionCameraLease : IDisposable
        {
            private LiveRenderSession owner;
            private readonly Camera camera;
            internal IDisposable Shadow;
            internal ReflectionCameraLease(LiveRenderSession owner, Camera camera) { this.owner = owner; this.camera = camera; }
            public void Dispose()
            {
                if (owner == null) return;
                var session = owner; owner = null;
                var failures = new List<Exception>();
                void Release(Action action) { try { action(); } catch (Exception failure) { failures.Add(failure); } }
                Release(() => session.EndCamera(default, camera));
                Release(() => session.director._stageController?.UnregisterNativeRenderCamera(camera));
                foreach (var feature in session.reflectionFeatures)
                    if (feature != null) Release(() => feature.ForgetCamera(camera));
                Release(() => Shadow?.Dispose()); Shadow = null;
                Release(() => session.FrameBuffer?.UnbindSource(camera));
                Release(() => session.Post?.Unbind(camera));
                Release(() => session.Pipeline?.UnbindCamera(camera));
                session.cameras.Remove(camera);
                if (session.reflectionBindings.TryGetValue(camera, out var current) && ReferenceEquals(current, this))
                    session.reflectionBindings.Remove(camera);
                if (failures.Count != 0) throw new AggregateException("Reflection camera release failed.", failures);
            }
        }
        private LiveNativeShadowRenderFeature CreateShadowFeature()
        {
            // Each bound renderer graph gets its own feature instance; all share the one
            // per-live LiveNativeShadowSession and are torn down by the pipeline lease.
            var feature = Pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveNativeShadowRenderFeature>());
            feature.Bind(Shadows);
            shadowFeatures.Add(feature);
            return feature;
        }
        private Vector2 EffectiveShadowBias(Light light)
        {
            // Native main-light bias resolution: a UniversalAdditionalLightData that opts
            // out of pipeline settings contributes the Light's own authored bias; every
            // other light (component missing or m_UsePipelineSettings @+0x24 true, dump.cs
            // TDI47086) resolves to the installed pipeline's DefaultDepth/NormalBias.
            var data = light != null ? light.GetComponent<UniversalAdditionalLightData>() : null;
            return data != null && !data.usePipelineSettings
                ? new Vector2(light.shadowBias, light.shadowNormalBias)
                : new Vector2(shadowSettings.DefaultDepthBias, shadowSettings.DefaultNormalBias);
        }
        private static readonly IReadOnlyList<Renderer> NoRenderers = Array.Empty<Renderer>();
        private IReadOnlyList<Renderer> ExclusionActorModels(int slot)
        {
            var vrm = director.GetVrmActor(slot);
            if (vrm != null && vrm.Renderers.Count > 0) return vrm.Renderers;
            // CURRENT active outfit only, matching native0x5581660 slots; no name search.
            if (slot < 0 || slot >= director.NativeActors.Count) return NoRenderers;
            var model = director.NativeActors[slot].CurrentModel;
            return model != null ? model.AllRenderers : NoRenderers;
        }
        private IReadOnlyList<Renderer> ExclusionActorShadows(int slot)
        {
            if (slot < 0 || slot >= director.NativeActors.Count) return NoRenderers;
            if (slot >= director.NativeCharacterShadows.Count)
                throw new InvalidOperationException("Native CharacterObject shadow providers are not initialized.");
            return director.NativeCharacterShadows[slot].AllRenderers;
        }
        private IReadOnlyList<Renderer> ExclusionStageRenderers()
        {
            // Transmitted-light stage mask sources: the stage controller's native slots.
            var stage = director._stageController;
            if (stage == null) return NoRenderers;
            var renderers = stage.NativeStageRenderers;
            return renderers != null ? renderers : NoRenderers;
        }
        private void SetDepth(Camera camera, float depth)
        {
            if (!originalDepth.ContainsKey(camera)) originalDepth.Add(camera, camera.depth);
            camera.depth = depth; appliedDepth[camera] = depth;
        }
        public void BindEyeCamera(Camera camera)
        {
            RequireMutable();
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (cameras.Contains(camera)) throw new InvalidOperationException("Eye camera already belongs to this render session.");
            Post.Bind(camera, LivePostCameraRole.Other);
            Pipeline.BindCamera(camera, auxiliaryRenderer);
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            cameras.Add(camera);
        }

        public void SetMainCamera(Camera camera)
        {
            RequireMutable();
            if (camera == null || !Post.TryGet(camera, out var state) || state.Role != LivePostCameraRole.Main)
                throw new InvalidOperationException("Output must be this live's registered main camera.");
            SetDepth(camera, Math.Max(5, Composite.Insets.Length + 1)); // Director0x4D3B1C2.
            if (MainCamera == camera) return;
            mainRedirect?.Dispose(); mainRedirect = null;
            FrameBuffer.SetMain(camera);
            Composite.SetOutputCamera(camera); Still.SetOutputCamera(camera);
            LiveMonitorCaptureHooks.Bind(camera, Monitor);
            MainCamera = camera;
        }
        public void PublishFrame(long sequence, float liveTime, float deltaTime)
        {
            RequireMutable();
            if (sequence == tick) return;
            if (sequence < tick) throw new ArgumentOutOfRangeException(nameof(sequence));
            tick = sequence; time = liveTime;
            UpdateMainRedirect();
            FrameBuffer.RefreshPresentation();
            Reflections.BeforeFrame(sequence);
            Flares.PublishTick(sequence, deltaTime);
        }
        private void UpdateMainRedirect()
        {
            bool capture = Composite.Mode == LiveMultiCameraCompositeSession.FadeMode.CaptureFrame;
            if (capture && mainRedirect == null) mainRedirect = FrameBuffer.RedirectMain(Composite.CapturedMain);
            else if (!capture && mainRedirect != null) { mainRedirect.Dispose(); mainRedirect = null; }
        }
        private void SaveMain(CommandBuffer command, Camera camera, RenderTexture normal, LiveNativeFrameBuffer.CaptureStamp stamp)
        {
            if (camera != MainCamera) return;
            // OnPostRenderDirectorOnlyWithMainCamera0x4D2A520 reads normal ColorBuffer,
            // including the preceding image when CaptureFrame redirected main elsewhere.
            Monitor.RecordSavedMain(command, camera, LiveMonitorImageView.Full(normal), stamp);
        }
        private void BeforeCamera(ScriptableRenderContext context, Camera camera)
        {
            if (disposed || !cameras.Contains(camera)) return;
            RequireMutable();
            Pipeline.AssertCurrent();
            if (cameraGlobals.ContainsKey(camera) || cameraFov.ContainsKey(camera) || reflectionScopes.Contains(camera))
                throw new InvalidOperationException("The same native camera cannot reenter its render scope.");
            FrameBuffer.RefreshPresentation();
            FrameBuffer.BeginFrame((ulong)Time.frameCount, tick);
            try
            {
                // Reflection may replace its own target here, before a framebuffer/global
                // lease is acquired. Its projection already includes the source FOV factor.
                Reflections.BeforeCamera(context, camera);
                if (director.HasVrmActors) director.SyncVrmRenderStates();
                reflectionScopes.Add(camera);
                cameraGlobals.Add(camera, FrameBuffer.BeginGlobalBinding(camera, Post));
                if (FrameBuffer.TryGetSource(camera, out _)) cameraFov.Add(camera, FrameBuffer.BeginFieldOfView(camera));
                if (camera == PresentationCamera) return;
                // Stage roots and dynamic props are attached after render-session creation.
                // Resolve their current inventory instead of retaining the empty startup list.
                Extensions.StageRenderers = ExclusionStageRenderers();
                director._stageController?.PublishNativeLighting(camera, time);
                Flares.PrepareCamera(camera);
            }
            catch
            {
                EndCamera(context, camera);
                throw;
            }
        }
        private void EndCamera(ScriptableRenderContext context, Camera camera)
        {
            try
            {
                if (cameraFov.TryGetValue(camera, out var fov))
                { cameraFov.Remove(camera); fov.Dispose(); }
            }
            finally
            {
                try
                {
                    if (cameraGlobals.TryGetValue(camera, out var globals))
                    { cameraGlobals.Remove(camera); globals.Dispose(); }
                }
                finally
                {
                    if (reflectionScopes.Remove(camera)) Reflections?.AfterCamera(context, camera);
                }
            }
        }
        private RenderTexture SourceTarget(Camera camera)
        {
            for (int i = 0; i < Composite.Insets.Length; i++)
                if (Composite.SourceCamera(i) == camera) return Composite.SourceTexture(i);
            for (int i = 0; i < Monitor.Cameras.Count; i++)
                if (Monitor.Cameras[i] == camera) return Monitor.SourceTexture(i);
            throw new InvalidOperationException("Native source texture has no explicit producer.");
        }
        public bool Resize(LiveNativeQualityContext quality)
        {
            RequireMutable();
            if (quality == null) throw new ArgumentNullException(nameof(quality));
            foreach (var camera in cameras)
                if (FrameBuffer.TryGetSource(camera, out var binding)
                    && (binding.Role == LiveNativeFrameBuffer.SourceRole.Inset || binding.Role == LiveNativeFrameBuffer.SourceRole.Monitor)
                    && (camera.targetTexture != SourceTarget(camera) || !ReferenceEquals(binding.LogicalTarget, SourceTarget(camera))))
                    throw new InvalidOperationException("A foreign camera target prevents coordinated native source resize.");
            resizing = true;
            try
            {
                mainRedirect?.Dispose(); mainRedirect = null;
                // Every producer prepares before any camera/material changes. Inner using scopes
                // dispose earlier preparations even when a later allocation fails before Apply.
                using (var monitor = Monitor.PrepareResize(quality.VirtualResolution3D, quality.LiveFlags.IsMonitor, quality.LiveFlags.IsMonitorCamera))
                using (var composite = Composite.PrepareResize(quality.VirtualResolution3D))
                using (var framebuffer = FrameBuffer.PrepareResize(quality))
                {
                    for (int i = 0; i < Composite.Insets.Length; i++)
                    {
                        var camera = Composite.SourceCamera(i);
                        if (camera != null) framebuffer.StageLogicalTarget(camera, Composite.SourceTexture(i), composite.SourceTexture(i));
                    }
                    for (int i = 0; i < Monitor.Cameras.Count; i++)
                        framebuffer.StageLogicalTarget(Monitor.Cameras[i], Monitor.SourceTexture(i), monitor.SourceTexture(i));
                    bool changed = LiveRenderResizeTransaction.Apply(monitor, composite, framebuffer);
                    Quality = quality; Post.SetQuality(quality.PostQuality);
                    Extensions.SetQuality(quality);
                    Reflections.SetQuality(quality);
                    Flares.SetQuality(quality.LiveFlags.IsLensflare, quality.LiveFlags.IsLensflare);
                    return changed;
                }
            }
            finally
            {
                try { UpdateMainRedirect(); }
                finally { resizing = false; }
            }
        }
        private void RequireMutable()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveRenderSession));
            if (resizing) throw new InvalidOperationException("The native render session cannot change during a resize transaction.");
        }
        public void Dispose()
        {
            if (disposed) return;
            RequireMutable(); disposed = true;
            if (hooked)
            {
                RenderPipelineManager.beginCameraRendering -= BeforeCamera;
                RenderPipelineManager.endCameraRendering -= EndCamera;
            }
            hooked = false;
            var failures = new List<Exception>();
            void Release(Action action)
            {
                try { action(); }
                catch (Exception failure) { failures.Add(failure); }
            }
            // End active per-camera scopes before detaching any reflection roots/providers.
            foreach (var camera in reflectionScopes.ToArray()) Release(() => EndCamera(default, camera));
            // Stage/prop controllers still borrow flare data, movie textures and material leases.
            // Unregister them before their providers, including partially initialized startup.
            if (director._stageController != null && director._stageController.OwnsNativeRendering(this))
                Release(director._stageController.DisposeNativeRendering);
            if (control != null)
            {
                control.NativeEnvironment.OnMirror -= ApplyEnvironmentMirror;
                control.NativeEnvironment.OnWater -= ApplyEnvironmentWater;
                control.NativeEnvironment.OnFov -= ApplyEnvironmentFovShift;
                control.OnUpdateMirrorReflection -= ApplyMirror;
                if (ReferenceEquals(control.PostTimeline, Timeline)) control.PostTimeline = null;
                if (ReferenceEquals(control.NativeComposite, Composite)) control.NativeComposite = null;
                if (ReferenceEquals(control.ScreenCaptures, Still)) control.ScreenCaptures = null;
                if (ReferenceEquals(control.MonitorSession, Monitor)) Release(() => control.SetMonitorSession(null));
                if (ReferenceEquals(control.NativeLayers, Layers)) control.NativeLayers = null;
                if (control.MonitorSources.GetCharacter == characterProvider) control.MonitorSources.GetCharacter = previousCharacter;
                if (control.MonitorSources.ReportUnresolved == report) control.MonitorSources.ReportUnresolved = previousReport;
            }
            foreach (var feature in reflectionFeatures)
                if (feature != null) Release(feature.Unbind);
            Release(() => Reflections?.Dispose());
            foreach (var binding in reflectionBindings.Values.ToArray()) Release(binding.Dispose);
            reflectionBindings.Clear(); reflectionFeatures.Clear(); reflectionScopes.Clear();
            foreach (var binding in featureBindings) Release(binding.Dispose);
            featureBindings.Clear();
            Release(() => mainRedirect?.Dispose());
            mainRedirect = null;
            if (PresentationCamera != null) PresentationCamera.enabled = false;
            foreach (var feature in shadowFeatures)
                if (feature != null) Release(feature.Unbind);
            shadowFeatures.Clear();
            Release(() => Shadows?.Dispose());
            Release(() => shadowSoft?.Dispose()); shadowSoft = null;
            Release(() => Timeline?.Dispose());
            Release(() => Extensions?.Dispose());
            Release(() => Flares?.Dispose());
            Release(() => FrameBuffer?.Dispose());
            cameraFov.Clear(); cameraGlobals.Clear();
            Release(() => presentationLayout?.Dispose()); presentationLayout = null;
            Release(() => Composite?.Dispose());
            Release(() => Still?.Dispose());
            Release(() => Monitor?.Dispose());
            Release(() => Post?.Dispose());
            Release(() => Pipeline?.Dispose());
            if (presentationRoot != null) Release(() => CoreUtils.Destroy(presentationRoot));
            presentationRoot = null; PresentationCamera = null;
            foreach (var pair in originalDepth)
                if (pair.Key != null && appliedDepth.TryGetValue(pair.Key, out float depth) && pair.Key.depth == depth)
                    Release(() => pair.Key.depth = pair.Value);
            originalDepth.Clear(); appliedDepth.Clear(); cameras.Clear();
            Release(() => FlareData?.Dispose());
            Release(() => moviePost?.Dispose());
            Release(() => movieContext?.Dispose());
            Release(() => Movies?.Dispose());
            Release(() => assets?.Dispose());
            MainCamera = null;
            if (failures.Count != 0) throw new AggregateException("Native render teardown failed.", failures);
        }
    }
}
