using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Only session-installed on cloned renderer data. No mutation of serialized pipeline assets,
    // global Active flags, global volume state, or another camera's post parameters.
    public sealed class LiveCameraPostRenderFeature : ScriptableRendererFeature
    {
        private LiveCameraPostRegistry _registry;
        private LiveNativePostExtensionSession _extensions;
        private LivePostExclusionRenderFeature _exclusion;
        private readonly Dictionary<Camera, CameraPass> _passes = new Dictionary<Camera, CameraPass>();
        public LiveCameraPostRegistry Registry => _registry;
        public Action<CommandBuffer, Camera, LivePostTarget> PreScreenMakeup;
        public const int NativePostEvent = 550; // PostImageEffectFeature.Create/RegisterPass, October pass defaults.
        public void Bind(LiveCameraPostRegistry registry) => Bind(registry, null, null);
        public void Bind(LiveCameraPostRegistry registry, LiveNativePostExtensionSession extensions,
            LivePostExclusionRenderFeature exclusion = null)
        {
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            if (registry.IsDisposed) throw new ObjectDisposedException(nameof(registry));
            if (extensions != null && !ReferenceEquals(extensions.Registry, registry))
                throw new ArgumentException("Extensions belong to another post registry.", nameof(extensions));
            if (extensions != null && extensions.IsDisposed) throw new ObjectDisposedException(nameof(extensions));
            if (!ReferenceEquals(exclusion, null) && (exclusion == null || !ReferenceEquals(exclusion.Registry, registry)))
                throw new ArgumentException("Exclusion belongs to another post registry or is destroyed.", nameof(exclusion));
            // Validate before releasing the old binding. Null optional owners explicitly detach;
            // neither Bind nor renderer Dispose/Create owns the timeline/exclusion session.
            DisposePasses(); _registry = registry; _extensions = extensions; _exclusion = exclusion;
        }
        public void RebindTargets(Camera camera, RTHandle color, RTHandle depth)
        {
            if (camera == null || color == null) throw new ArgumentNullException(camera == null ? nameof(camera) : nameof(color));
            if (_registry == null || !_registry.TryGet(camera, out var state))
                throw new InvalidOperationException("Resolved native post target has no camera owner.");
            // Native FinalBlit549 switches attachments before post550. URP invokes setup
            // before execution, so update the already queued passes, not another camera's state.
            if (_passes.TryGetValue(camera, out var pass) && !pass.Released && ReferenceEquals(pass.State, state))
                pass.BindTargets(color, depth, depth != null);
        }
        public override void Create() { DisposePasses(); }
        // Keep bindings through URP Dispose/Create. Explicit owners release their states.
        protected override void Dispose(bool disposing) { DisposePasses(); }
        private void DisposePasses() { foreach (var p in _passes.Values) p.Dispose(); _passes.Clear(); }
        private void Release(Camera camera)
        {
            if (ReferenceEquals(camera, null) || !_passes.TryGetValue(camera, out var pass)) return;
            pass.Dispose(); _passes.Remove(camera);
        }
        private bool Get(Camera camera, out CameraPass pass)
        {
            pass = null;
            if (_registry == null || !_registry.TryGet(camera, out var state) || !state.IsEffectCamera)
            { Release(camera); return false; }
            LiveNativePostExtensionState extensions = null;
            if (_extensions != null && !_extensions.IsDisposed)
            {
                if (!_extensions.TryGet(camera, out var found) || found == null || !ReferenceEquals(found.CameraState, state))
                    throw new InvalidOperationException("Native extensions do not match this camera's post state.");
                if (!found.Released) extensions = found;
            }
            LivePostExclusionState exclusion = null;
            // Exclusion AddRenderPasses must run first: its receipt belongs to this frame's
            // event250 composition, not a copied mask or a different camera's correction.
            if (_exclusion != null)
            {
                if (!ReferenceEquals(_exclusion.Registry, _registry))
                    throw new InvalidOperationException("Native exclusion was rebound to another post registry.");
                if (_exclusion.TryGet(camera, out var found))
                {
                    if (found == null || !ReferenceEquals(found.Post, state) || !ReferenceEquals(found.Camera, camera))
                        throw new InvalidOperationException("Native exclusion does not match this camera's post state.");
                    exclusion = found;
                }
            }
            if (!state.HasWork && (extensions == null || !extensions.HasWork) && PreScreenMakeup == null)
            { Release(camera); return false; }
            if (!_passes.TryGetValue(camera, out pass) || !ReferenceEquals(pass.State, state) || pass.Released)
            {
                pass?.Dispose(); pass = new CameraPass(camera, state); _passes[camera] = pass;
            }
            pass.Bind(extensions, exclusion, PreScreenMakeup); return true;
        }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            var camera = renderingData.cameraData.camera;
            if (renderingData.cameraData.cameraType != CameraType.Game || !Get(camera, out var pass)) return;
            pass.ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Color);
            renderer.EnqueuePass(pass);
            pass.EnqueueLatePasses(renderer);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (renderingData.cameraData.cameraType != CameraType.Game || !Get(renderingData.cameraData.camera, out var pass)) return;
            // These are the initial attachments, not resolved sampled depth. The549 callback
            // replaces both handles before any post commands or scratch allocation are recorded.
            pass.BindTargets(renderer.cameraColorTargetHandle, renderer.cameraDepthTargetHandle, false);
        }
        public bool TryGetLastDraws(Camera camera, out IReadOnlyList<string> draws)
        {
            draws = null;
            if (camera == null || !_passes.TryGetValue(camera, out var pass) || pass.Released) return false;
            draws = pass.Renderer.LastDraws; return true;
        }
        private sealed class CameraPass : ScriptableRenderPass, IDisposable
        {
            public readonly LiveCameraPostState State;
            public readonly LiveNativePostRenderer Renderer;
            private readonly Dictionary<int, LatePostPass> _late = new Dictionary<int, LatePostPass>();
            private readonly List<int> _extensionEventsScratch = new List<int>(8);
            private readonly List<int> _allEventsScratch = new List<int>(8);
            private readonly Camera _camera;
            private readonly string _cmdName;
            private RTHandle _scratch;
            public RTHandle Source, Depth;
            public bool HasResolvedDepth;
            public bool Released { get; private set; }
            private bool HasWork => State.HasWork || (Renderer.Extensions != null && Renderer.Extensions.HasWork)
                || Renderer.PreScreenMakeup != null;
            public CameraPass(Camera camera, LiveCameraPostState state)
            {
                _camera = camera; State = state; Renderer = new LiveNativePostRenderer(state);
                _cmdName = "Live.NativeCameraPost." + state.Role;
                renderPassEvent = (RenderPassEvent)NativePostEvent; state.Releasing += Dispose;
            }
            public void Bind(LiveNativePostExtensionState extensions, LivePostExclusionState exclusion,
                Action<CommandBuffer, Camera, LivePostTarget> preScreenMakeup)
            {
                if (!ReferenceEquals(Renderer.Extensions, extensions))
                {
                    if (Renderer.Extensions != null) Renderer.Extensions.Releasing -= Dispose;
                    Renderer.BindExtensions(extensions);
                    if (extensions != null) extensions.Releasing += Dispose;
                }
                Renderer.BindExclusion(exclusion); Renderer.PreScreenMakeup = preScreenMakeup;
            }
            public void BindTargets(RTHandle color, RTHandle depth, bool resolvedDepth)
            { Source = color; Depth = depth; HasResolvedDepth = resolvedDepth; }
            public void EnqueueLatePasses(ScriptableRenderer renderer)
            {
                LiveNativePostExtensionOrder.CollectLateEvents(Renderer.Extensions, _extensionEventsScratch);
                _allEventsScratch.Clear();
                for (int i = 0; i < _extensionEventsScratch.Count; i++) _allEventsScratch.Add(_extensionEventsScratch[i]);
                bool color = State.ColorCorrectionEvent > NativePostEvent && State.Quality.ColorCorrection && State.ColorCorrection.Enabled;
                if (color)
                {
                    int ccEvent = State.ColorCorrectionEvent;
                    bool inserted = false;
                    for (int i = 0; i < _allEventsScratch.Count; i++)
                    {
                        if (_allEventsScratch[i] == ccEvent) { inserted = true; break; }
                        if (_allEventsScratch[i] > ccEvent) { _allEventsScratch.Insert(i, ccEvent); inserted = true; break; }
                    }
                    if (!inserted) _allEventsScratch.Add(ccEvent);
                }
                for (int i = 0; i < _allEventsScratch.Count; i++)
                {
                    int nativeEvent = _allEventsScratch[i];
                    if (!_late.TryGetValue(nativeEvent, out var pass))
                    { pass = new LatePostPass(this, nativeEvent); _late.Add(nativeEvent, pass); }
                    pass.Extensions = _extensionEventsScratch.Contains(nativeEvent);
                    pass.ColorCorrection = color && nativeEvent == State.ColorCorrectionEvent;
                    pass.ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Color);
                    renderer.EnqueuePass(pass);
                }
            }
            private static Vector2Int Size(RTHandle source) => source.useScaling
                ? source.GetScaledSize(source.rtHandleProperties.currentViewportSize)
                : new Vector2Int(source.rt.width, source.rt.height);
            private bool Prepare()
            {
                if (Released || !HasWork || Source?.rt == null) return false;
                // Allocate against the actual549-rebound viewport, not URP's earlier setup
                // attachment. All late events borrow this same per-camera scratch, including resize.
                var size = Size(Source);
                RenderingUtils.ReAllocateIfNeeded(ref _scratch, LiveNativePostParameters.Target(size.x, size.y),
                    FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LivePostCameraOutput");
                return _scratch?.rt != null;
            }
            private LivePostTarget SourceView()
            {
                var size = Size(Source);
                return new LivePostTarget(Source.rt, new RectInt(0, 0, size.x, size.y));
            }
            public bool Record(CommandBuffer cmd)
            {
                if (!Prepare()) return false;
                Renderer.Render(cmd, _camera, SourceView(), new LivePostTarget(_scratch.rt), DepthView(), State.ColorCorrectionEvent > NativePostEvent);
                Blitter.BlitCameraTexture(cmd, _scratch, Source); return true;
            }
            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (Released || !ReferenceEquals(renderingData.cameraData.camera, _camera)) return;
                var cmd = CommandBufferPool.Get(_cmdName);
                try { if (Record(cmd)) context.ExecuteCommandBuffer(cmd); }
                finally { CommandBufferPool.Release(cmd); }
            }
            private LivePostTarget? DepthView()
            {
                if (!HasResolvedDepth || Depth?.rt == null) return null;
                var size = Size(Depth);
                return new LivePostTarget(Depth.rt, new RectInt(0, 0, size.x, size.y));
            }
            private bool RecordLate(CommandBuffer cmd, int nativeEvent, bool extensions, bool color)
            {
                color &= State.ColorCorrectionEvent == nativeEvent && State.Quality.ColorCorrection && State.ColorCorrection.Enabled;
                extensions &= Renderer.Extensions != null && Renderer.Extensions.HasWork;
                if ((!extensions && !color) || !Prepare()) return false;
                var source = SourceView(); var destination = new LivePostTarget(_scratch.rt); var depth = DepthView();
                if (extensions)
                {
                    Renderer.RenderExtensions(cmd, _camera, source, destination, nativeEvent, depth,
                        LiveNativePostExtensionSlot.BeforeScreenMakeup,
                        color ? LiveNativePostExtensionSlot.AfterRadial : LiveNativePostExtensionSlot.AfterColor);
                    Blitter.BlitCameraTexture(cmd, _scratch, Source);
                }
                if (color)
                {
                    // October Parameter.Default0x5112635 writes550, main callback0x4D2ABD1
                    // writes604. Ordinary main Lens602/Vortex603 precede that CC. For equal
                    // authored events, RegisterPass0x50D3584/35C8/36F1 requires Exposure < CC < RainSplash.
                    Renderer.RenderColorCorrection(cmd, _camera, source, destination, depth);
                    Blitter.BlitCameraTexture(cmd, _scratch, Source);
                    if (extensions)
                    {
                        Renderer.RenderExtensions(cmd, _camera, source, destination, nativeEvent, depth,
                            LiveNativePostExtensionSlot.AfterColor, LiveNativePostExtensionSlot.AfterColor);
                        Blitter.BlitCameraTexture(cmd, _scratch, Source);
                    }
                }
                return true;
            }
            public sealed class LatePostPass : ScriptableRenderPass
            {
                private readonly CameraPass _owner;
                private readonly string _cmdName;
                public bool Extensions, ColorCorrection;
                public LatePostPass(CameraPass owner, int nativeEvent)
                { _owner = owner; _cmdName = "Live.NativeLatePost." + nativeEvent; renderPassEvent = (RenderPassEvent)nativeEvent; }
                public bool Record(CommandBuffer cmd) => _owner.RecordLate(cmd, (int)renderPassEvent, Extensions, ColorCorrection);
                public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
                {
                    if (_owner.Released || !ReferenceEquals(renderingData.cameraData.camera, _owner._camera)) return;
                    var cmd = CommandBufferPool.Get(_cmdName);
                    try { if (Record(cmd)) context.ExecuteCommandBuffer(cmd); }
                    finally { CommandBufferPool.Release(cmd); }
                }
            }
            public void Dispose()
            {
                if (Released) return; Released = true; State.Releasing -= Dispose;
                if (Renderer.Extensions != null) Renderer.Extensions.Releasing -= Dispose;
                Renderer.PreScreenMakeup = null; Renderer.Dispose();
                _scratch?.Release(); _scratch = null; Source = Depth = null; HasResolvedDepth = false; _late.Clear();
            }
        }
    }
}
