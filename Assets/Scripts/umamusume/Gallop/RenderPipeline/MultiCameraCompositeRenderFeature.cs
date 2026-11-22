using System;
using System.Collections.Generic;
using Gallop.Live;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Gallop.RenderPipeline
{
    public sealed class MultiCameraCompositeRenderFeature : ScriptableRendererFeature
    {
        // Legacy control compatibility only. An explicit session uses its authored source count,
        // never this capacity. Ordinary startup binds LiveMultiCameraCompositeSession.
        public const int MaxInsets = 4;
        // AfterRenderingFeature.Create0x50C4350 installs both native source and final
        // callbacks at1000, after flare600 and main color correction604, before URP final blit1001.
        public const RenderPassEvent NativeCompositeEvent = RenderPassEvent.AfterRendering;
        public struct InsetState
        {
            public Vector4 transform;
            public int lineType;
            public Color lineColor;
            public float lineThickness, lineAntialiasing, fadeValue;
            public bool active, fullFrame;
            public bool IsDrawable => active && fadeValue > 0;
        }
        private static readonly InsetState[] LegacyInsets = new InsetState[MaxInsets];
        private static readonly RenderTexture[] LegacyTargets = new RenderTexture[MaxInsets];
        public static LiveMultiCameraCompositeSession CurrentSession { get; private set; }
        public static InsetState[] Insets => CurrentSession != null && !CurrentSession.IsDisposed ? CurrentSession.Insets : LegacyInsets;
        public static int SourceCount => Insets.Length;
        public static bool Active;
        public static Camera MainCamera, ShowcaseCamera;
        public static string DebugStatus = "(idle)";
        private LiveMultiCameraCompositeSession bound;
        private readonly Dictionary<Camera, CompositePass> passes = new Dictionary<Camera, CompositePass>();
        private Material[] legacyMaterials;
        [SerializeField] private Shader shader;

        public IDisposable Bind(LiveMultiCameraCompositeSession session)
        {
            if (session == null || session.IsDisposed) throw new ArgumentNullException(nameof(session));
            if (bound != null && bound != session) throw new InvalidOperationException("Renderer feature already binds another compositor.");
            var oldCurrent = CurrentSession; bound = session; CurrentSession = session;
            return new Binding(this, session, oldCurrent);
        }
        private sealed class Binding : IDisposable
        {
            private MultiCameraCompositeRenderFeature feature;
            private readonly LiveMultiCameraCompositeSession session, previous;
            public Binding(MultiCameraCompositeRenderFeature feature, LiveMultiCameraCompositeSession session, LiveMultiCameraCompositeSession previous)
            { this.feature = feature; this.session = session; this.previous = previous; }
            public void Dispose()
            {
                if (feature == null) return;
                if (feature.bound == session) { feature.bound = null; feature.passes.Clear(); }
                if (CurrentSession == session) CurrentSession = previous != session && previous != null && !previous.IsDisposed ? previous : null;
                feature = null;
            }
        }
        public override void Create()
        {
            DisposeScratch(); // OnEnable and renderer constructor can both call Create.
            if (shader == null) shader = Shader.Find("Hidden/Gallop/MultiCameraComposite");
        }
        protected override void Dispose(bool disposing) => DisposeScratch();
        private void DisposeScratch()
        {
            passes.Clear();
            if (legacyMaterials != null) foreach (var material in legacyMaterials) CoreUtils.Destroy(material);
            legacyMaterials = null;
            // Do not clear bound/CurrentSession: URP disposes its renderer on clone invalidation.
            // The returned Bind lease, not the renderer's scratch lifetime, releases the binding.
        }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            Camera camera = renderingData.cameraData.camera;
            bool owned = bound != null && !bound.IsDisposed && (bound.IsOutput(camera)
                || LiveMultiCameraCompositeSession.TryGetSource(camera, out var owner, out _) && owner == bound);
            if (!owned && !(bound == null && IsOutputCamera(camera))) return;
            if (!passes.TryGetValue(camera, out var pass))
            {
                pass = new CompositePass(this);
                passes.Add(camera, pass);
            }
            pass.renderPassEvent = owned ? NativeCompositeEvent : RenderPassEvent.AfterRenderingPostProcessing;
            pass.ConfigureInput(ScriptableRenderPassInput.Color);
            renderer.EnqueuePass(pass);
        }
        private sealed class CompositePass : ScriptableRenderPass
        {
            private readonly MultiCameraCompositeRenderFeature feature;
            public CompositePass(MultiCameraCompositeRenderFeature feature) { this.feature = feature; }
            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                var camera = renderingData.cameraData.camera;
                // URP swaps cameraColorTargetHandle during post; reacquire here, never SetupRenderPasses.
                var target = renderingData.cameraData.renderer.cameraColorTargetHandle;
                if (target == null) return;
                var source = CurrentImage(ref renderingData, target, out var viewport);
                var command = CommandBufferPool.Get("Live multicamera composition");
                try
                {
                    var session = feature.bound;
                    if (session != null && !session.IsDisposed)
                    {
                        if (session.IsOutput(camera)) session.RecordOutput(command, camera, source, target.nameID, viewport, Time.frameCount);
                        else session.RecordSource(command, camera, source, Time.frameCount);
                        DebugStatus = "Owned " + camera.name + " generation=" + session.ResourceGeneration + " order=" + string.Join(",", session.RenderOrder);
                    }
                    else feature.RecordLegacy(command, target.nameID, viewport);
                    context.ExecuteCommandBuffer(command);
                }
                finally { CommandBufferPool.Release(command); }
            }
        }
        // URP intermediate camera image starts at0,0 even when camera.pixelRect is offset;
        // its active size is cameraTargetDescriptor. Backbuffer/direct target uses pixelRect.
        public static LiveMonitorImageView CurrentImage(ref RenderingData data, RTHandle target, out Rect viewport)
        {
            var descriptor = data.cameraData.cameraTargetDescriptor;
            var size = new Vector2Int(descriptor.width, descriptor.height);
            if (target.rt != null)
            {
                var allocation = new Vector2Int(target.rt.width, target.rt.height);
                int width = Math.Min(size.x, allocation.x), height = Math.Min(size.y, allocation.y);
                var pixels = new RectInt(0, 0, width, height);
                viewport = new Rect(0, 0, width, height);
                return LiveMonitorImageView.Viewport(target.nameID, allocation, pixels);
            }
            var rect = data.cameraData.camera.pixelRect;
            viewport = rect;
            var full = new Vector2Int(Mathf.Max(size.x, Mathf.CeilToInt(rect.xMax)), Mathf.Max(size.y, Mathf.CeilToInt(rect.yMax)));
            return LiveMonitorImageView.Viewport(target.nameID, full, new RectInt(Mathf.RoundToInt(rect.x), Mathf.RoundToInt(rect.y), Mathf.RoundToInt(rect.width), Mathf.RoundToInt(rect.height)));
        }
        private void RecordLegacy(CommandBuffer command, RenderTargetIdentifier destination, Rect viewport)
        {
            if (legacyMaterials == null)
            {
                if (shader == null) throw new InvalidOperationException("Native compositor source shader unavailable.");
                legacyMaterials = new Material[MaxInsets];
                for (int i = 0; i < MaxInsets; i++) legacyMaterials[i] = CoreUtils.CreateEngineMaterial(shader);
            }
            for (int i = 0; i < MaxInsets; i++)
            {
                var state = LegacyInsets[i]; var texture = LegacyTargets[i];
                if (!state.IsDrawable || texture == null) continue;
                var properties = new MaterialPropertyBlock();
                properties.SetVector("_Transform", state.transform); properties.SetColor("_LineColor", state.lineColor);
                properties.SetFloat("_LineThickness", state.fullFrame ? -1 : state.lineThickness);
                properties.SetFloat("_LineAntialiasing", state.lineAntialiasing); properties.SetFloat("_FadeValue", state.fadeValue);
                LiveMonitorImageCopy.Record(command, LiveMonitorImageView.Full(texture), destination, viewport, legacyMaterials[i], state.lineType, properties);
            }
        }
        public static bool IsInsetCamera(Camera camera)
        {
            if (LiveMultiCameraCompositeSession.TryGetSource(camera, out _, out _)) return true;
            var target = camera != null ? camera.targetTexture : null;
            if (target == null) return false;
            foreach (var texture in LegacyTargets) if (texture == target) return true;
            return false;
        }
        public static bool IsOutputCamera(Camera camera)
            => LiveMultiCameraCompositeSession.TryGetOutput(camera, out _) || Active && MainCamera != null && camera == MainCamera && !IsInsetCamera(camera);
        public static RenderTexture EnsureInsetRT(int index, int width, int height)
        {
            if (CurrentSession != null && !CurrentSession.IsDisposed)
            {
                CurrentSession.Resize(new Vector2Int(width, height));
                return CurrentSession.SourceTexture(index);
            }
            if ((uint)index >= LegacyTargets.Length) return null;
            width = Mathf.Max(1, width); height = Mathf.Max(1, height);
            var old = LegacyTargets[index];
            if (old != null && old.width == width && old.height == height) return old;
            var next = new RenderTexture(width, height, 24, RenderTextureFormat.DefaultHDR) { name = "_MultiCameraInset" + index };
            try { if (!next.Create()) throw new InvalidOperationException("Inset RT creation failed."); }
            catch { CoreUtils.Destroy(next); throw; }
            ReleaseInset(index); LegacyTargets[index] = next; return next;
        }
        public static RenderTexture GetInsetRT(int index) => CurrentSession != null && !CurrentSession.IsDisposed
            ? CurrentSession.SourceTexture(index) : (uint)index < LegacyTargets.Length ? LegacyTargets[index] : null;
        public static void RefreshActiveState(Camera mainCamera)
        {
            Active = false; foreach (var state in Insets) Active |= state.active;
            MainCamera = Active ? mainCamera : null;
            if (CurrentSession != null && !CurrentSession.IsDisposed && mainCamera != null) CurrentSession.SetOutputCamera(mainCamera);
        }
        public static void Disable()
        { for (int i = 0; i < Insets.Length; i++) Insets[i].active = false; Active = false; MainCamera = null; }
        private static void ReleaseInset(int index)
        {
            var target = LegacyTargets[index]; if (target == null) return;
            foreach (var camera in Object.FindObjectsOfType<Camera>(true)) if (camera.targetTexture == target) camera.targetTexture = null;
            target.Release(); CoreUtils.Destroy(target); LegacyTargets[index] = null;
        }
        public static void ReleaseAll()
        {
            for (int i = 0; i < LegacyTargets.Length; i++) { LegacyInsets[i] = default; ReleaseInset(i); }
            // Explicit scene session is disposed by its ordinary live owner, never by a renderer.
            Active = false; MainCamera = null;
        }
    }
}
