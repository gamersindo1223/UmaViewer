using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    public enum LiveMonitorCaptureKind { None, DedicatedCamera, PreScreenMakeup, SavedMain, FinalComposite }
    public readonly struct LiveMonitorCaptureStamp
    {
        public readonly int ResourceGeneration, RenderFrame;
        public readonly long TimelineFrame, Sequence;
        public readonly LiveMonitorCaptureKind Kind;
        public bool HasImage => Sequence > 0;
        public LiveMonitorCaptureStamp(int generation, int frame, long timeline, long sequence, LiveMonitorCaptureKind kind)
        { ResourceGeneration = generation; RenderFrame = frame; TimelineFrame = timeline; Sequence = sequence; Kind = kind; }
        public int AgeAt(int renderFrame) => HasImage ? renderFrame - RenderFrame : -1;
    }

    // Native monitor has separately-owned private camera and published textures. Captures describe
    // their actual age; later-depth monitor cameras legitimately supply the preceding frame to main.
    public sealed partial class LiveMonitorSession : IDisposable
    {
        private static readonly Dictionary<Camera, LiveMonitorSession> Owners = new Dictionary<Camera, LiveMonitorSession>();
        private GameObject root;
        private Camera[] cameras = Array.Empty<Camera>();
        private RenderTexture[] cameraTextures = Array.Empty<RenderTexture>(), published = Array.Empty<RenderTexture>();
        private RenderTexture savedMain;
        private Material copyMaterial;
        private LiveMonitorCameraEvaluator evaluator;
        private LiveMonitorUsageState usage;
        private readonly LiveMonitorSourceContext sources;
        private readonly RenderTexture[] previousPublished;
        private readonly RenderTexture previousSavedMain;
        private readonly Action<bool> previousFinalCallback;
        private readonly bool previousIsMonitor;
        private Action<bool> ownedFinalCallback;
        private Camera output;
        private bool disposed, hooked, appliedIsMonitor;
        private ResizeTransaction pendingResize;
        private float widthRate;
        private bool cameraQuality;
        private Vector2Int virtualResolution;
        private long timelineFrame, sequence;
        private LiveMonitorCaptureStamp[] stamps = Array.Empty<LiveMonitorCaptureStamp>();
        private readonly Func<int, int, string, RenderTexture> createTexture;
        public bool FinalCompositeToMonitorZero { get; private set; }
        public IReadOnlyList<Camera> Cameras => cameras;
        public LiveMonitorUsageState Usage => usage;
        public LiveMonitorCameraEvaluator Evaluator => evaluator;
        public Camera OutputCamera => output;
        public RenderTexture SourceTexture(int index) => (uint)index < cameraTextures.Length ? cameraTextures[index] : null;
        public Vector2Int VirtualResolution => virtualResolution;
        public int ResourceGeneration { get; private set; }
        public LiveMonitorCaptureStamp SavedMainStamp { get; private set; }
        public LiveMonitorCaptureStamp CaptureStamp(int index) => (uint)index < stamps.Length ? stamps[index] : default;
        public static bool IsMonitorCamera(Camera camera) => camera != null && Owners.ContainsKey(camera);

        public LiveMonitorSession(LiveTimelineControl control, LiveMonitorSourceContext sources, Vector2Int virtualResolution,
            bool isMonitor, bool isMonitorCamera, string persistentPath, LiveMonitorCameraSettings suppliedCameraSettings = null,
            Func<int, int, string, RenderTexture> textureFactory = null)
        {
            if (control == null || control.data?.worksheetList == null) throw new ArgumentException("Monitor worksheets unavailable.", nameof(control));
            this.sources = sources ?? throw new ArgumentNullException(nameof(sources));
            createTexture = textureFactory ?? CreateTexture;
            previousPublished = sources.MonitorTextures; previousSavedMain = sources.SavedMainCameraTexture;
            previousFinalCallback = sources.SetFinalCompositeToMonitorZero; previousIsMonitor = sources.IsMonitor;
            try
            {
                int count = 0;
                foreach (var sheet in control.data.worksheetList)
                    if (sheet != null) count = Math.Max(count, Math.Max(sheet.monitorCameraPosKeys?.Count ?? 0, sheet.monitorCameraLookAtKeys?.Count ?? 0));
                cameras = new Camera[count]; cameraTextures = new RenderTexture[count]; published = new RenderTexture[Math.Max(count, 1)];
                // Native Awake retains base RT0 even without dedicated monitor cameras. The usage
                // capacity extension only makes that real target addressable, not a fabricated camera.
                usage = new LiveMonitorUsageState(published.Length); stamps = new LiveMonitorCaptureStamp[published.Length];
                widthRate = .25f; var settings = control.data.MonitorCameraSettings;
                if (count > 0 && settings != null && settings.IsEnabledTextureWidthRate) widthRate = Mathf.Clamp(settings.TextureWidthRate, .25f, 1);
                var size = TextureSize(virtualResolution.x, widthRate, isMonitorCamera);
                if (virtualResolution.y <= 0) throw new ArgumentOutOfRangeException(nameof(virtualResolution));
                var cameraSettings = count > 0 ? suppliedCameraSettings ?? LiveMonitorCameraSettings.ReadInstalled(persistentPath) : null;
                root = new GameObject("LiveMonitorSources"); root.transform.SetParent(control.transform, false);
                for (int i = 0; i < published.Length; i++) published[i] = Allocate(size, "MonitorPublished" + i);
                for (int i = 0; i < count; i++)
                {
                    var go = new GameObject("MonitorCamera" + i); go.transform.SetParent(root.transform, false);
                    var camera = go.AddComponent<Camera>(); cameras[i] = camera; cameraSettings.Apply(camera);
                    cameraTextures[i] = Allocate(size, "MonitorCameraSource" + i);
                    camera.targetTexture = cameraTextures[i]; Owners.Add(camera, this); go.SetActive(false);
                }
                if (!isMonitor) savedMain = Allocate(new Vector2Int(virtualResolution.x >> 1, virtualResolution.y >> 1), "MonitorSavedMain");
                evaluator = new LiveMonitorCameraEvaluator(control, cameras);
                ownedFinalCallback = value => FinalCompositeToMonitorZero = value;
                sources.MonitorTextures = published; sources.SavedMainCameraTexture = savedMain;
                sources.SetFinalCompositeToMonitorZero = ownedFinalCallback; sources.IsMonitor = isMonitor; appliedIsMonitor = true;
                this.virtualResolution = virtualResolution; cameraQuality = isMonitorCamera; ResourceGeneration = 1;
                RenderPipelineManager.endCameraRendering += OnCameraRendered; hooked = true;
            }
            catch { Dispose(); throw; }
        }
        //0x4D94A80/0x4D24570: truncate width; integer720/1280 height; camera low quality truncates *0.6.
        public static Vector2Int TextureSize(int virtualWidth, float rate, bool cameraQuality)
        {
            int width = (int)(virtualWidth * Mathf.Clamp(rate, .25f, 1)); int height = width * 720 / 1280;
            if (!cameraQuality) { width = (int)(width * .6f); height = (int)(height * .6f); }
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(virtualWidth));
            return new Vector2Int(width, height);
        }
        private RenderTexture Allocate(Vector2Int size, string name)
        {
            if (size.x <= 0 || size.y <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            var texture = createTexture(size.x, size.y, name);
            if (texture == null) throw new InvalidOperationException("Monitor RT allocation failed: " + name);
            if (texture.width != size.x || texture.height != size.y || !texture.IsCreated())
            { Release(texture); throw new InvalidOperationException("Invalid monitor RT allocation: " + name); }
            return texture;
        }
        private static RenderTexture CreateTexture(int width, int height, string name)
        {
            var texture = new RenderTexture(width, height, 0) { name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            try { if (!texture.Create()) throw new InvalidOperationException("Monitor RT creation failed: " + name); return texture; }
            catch { Release(texture); throw; }
        }
        public ResizeTransaction PrepareResize(Vector2Int resolution, bool isMonitor, bool isMonitorCamera)
            => new ResizeTransaction(this, resolution, isMonitor, isMonitorCamera);
        public bool Resize(Vector2Int resolution, bool isMonitor, bool isMonitorCamera)
            => LiveRenderResizeTransaction.Apply(PrepareResize(resolution, isMonitor, isMonitorCamera));
        public void SetOutputCamera(Camera camera)
        {
            RequireMutable();
            if (camera == output) return;
            // Old monitor images remain valid and keep their real age; output identity changes do not
            // pretend the dedicated cameras have already rendered. Registry removes the previous key.
            output = camera;
        }
        public bool OwnsOutput(Camera camera) => !disposed && camera != null && camera == output && !IsMonitorCamera(camera);
        public bool IsSourceCameraActive(int index) => (uint)index < cameras.Length && cameras[index] != null
            && cameras[index].enabled && cameras[index].gameObject.activeInHierarchy;
        public void BeginTimelineFrame() { RequireMutable(); timelineFrame++; usage.Reset(); }
        public int EvaluateControls(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode, MonitorControlUpdateInfoDelegate consumer)
        {
            RequireMutable();
            return sheet != null && sheet.enableAtRuntime ? usage.Dispatch(sheet.monitorControlList, frame, mode, consumer) : 0;
        }
        public void EvaluateCameras(LiveTimelineWorkSheet sheet, int frame, int oldFrame, float time, float deltaTimeRatio, TimelinePlayerMode mode)
        { RequireMutable(); if (sheet != null && sheet.enableAtRuntime) evaluator.Evaluate(sheet, frame, oldFrame, time, deltaTimeRatio, mode, usage, sources.IsMonitor); }
        private LiveMonitorCaptureStamp Stamp(LiveMonitorCaptureKind kind)
            => new LiveMonitorCaptureStamp(ResourceGeneration, Time.frameCount, timelineFrame, ++sequence, kind);
        private Material CopyMaterial => copyMaterial != null ? copyMaterial : copyMaterial = LiveMonitorImageCopy.CreateCopyMaterial();
        private static Rect Whole(RenderTexture texture) => new Rect(0, 0, texture.width, texture.height);
        private void OnCameraRendered(ScriptableRenderContext context, Camera camera)
        {
            if (disposed || camera == null || !Owners.TryGetValue(camera, out var owner) || owner != this) return;
            int i = Array.IndexOf(cameras, camera);
            if (i < 0 || cameraTextures[i] == null || camera.targetTexture != cameraTextures[i] || published[i] == null) return;
            var command = CommandBufferPool.Get("Monitor source publish");
            try { RecordDedicatedCamera(command, camera); context.ExecuteCommandBuffer(command); }
            finally { CommandBufferPool.Release(command); }
        }
        public bool RecordDedicatedCamera(CommandBuffer command, Camera camera)
        {
            if (disposed || camera == null) return false;
            RequireMutable();
            int i = Array.IndexOf(cameras, camera);
            if (i < 0 || camera.targetTexture != cameraTextures[i]) return false;
            LiveMonitorImageCopy.Record(command, LiveMonitorImageView.Full(cameraTextures[i]), published[i], Whole(published[i]), CopyMaterial);
            stamps[i] = Stamp(LiveMonitorCaptureKind.DedicatedCamera); return true;
        }
        public void RecordPreScreenMakeup(CommandBuffer command, Camera camera, RenderTargetIdentifier source, Vector2Int sourceResolution)
            => RecordPreScreenMakeup(command, camera, new LiveMonitorImageView(source, sourceResolution, LiveMonitorMaterialMath.IdentityUV));
        public void RecordPreScreenMakeup(CommandBuffer command, Camera camera, LiveMonitorImageView source)
        {
            if (!OwnsOutput(camera)) return;
            RequireMutable();
            for (int i = 0; i < published.Length; i++)
            {
                if (IsSourceCameraActive(i) || !usage.IsUseRenderTextureForMonitor(i) || published[i] == null) continue;
                var destination = published[i]; var uv = MainCopyUV(source.Size, new Vector2Int(destination.width, destination.height));
                LiveMonitorImageCopy.Record(command, source.Crop(uv), destination, Whole(destination), CopyMaterial);
                stamps[i] = Stamp(LiveMonitorCaptureKind.PreScreenMakeup);
            }
        }
        public void RecordFinalComposite(CommandBuffer command, Camera camera, Texture compositeSource, Material nativeCompositeMaterial)
        {
            if (compositeSource == null) return;
            RecordFinalComposite(command, camera, new LiveMonitorImageView(compositeSource,
                new Vector2Int(compositeSource.width, compositeSource.height), LiveMonitorMaterialMath.IdentityUV), nativeCompositeMaterial, 0, null);
        }
        public void RecordFinalComposite(CommandBuffer command, Camera camera, LiveMonitorImageView source,
            Material material, int pass, MaterialPropertyBlock properties)
        {
            if (!OwnsOutput(camera) || !FinalCompositeToMonitorZero || material == null) return;
            RequireMutable();
            //0x4D968B0 blends the accumulation/captured intermediate onto RT0, preserving its
            // pre-screen-makeup or dedicated-camera pixels outside the composite. Never clear RT0.
            LiveMonitorImageCopy.Record(command, source, published[0], Whole(published[0]), material, pass, properties);
            stamps[0] = Stamp(LiveMonitorCaptureKind.FinalComposite);
        }
        public void RecordSavedMain(CommandBuffer command, Camera camera, RenderTargetIdentifier source)
            => RecordSavedMain(command, camera, new LiveMonitorImageView(source, virtualResolution, LiveMonitorMaterialMath.IdentityUV));
        public void RecordSavedMain(CommandBuffer command, Camera camera, LiveMonitorImageView source)
        {
            if (!OwnsOutput(camera) || savedMain == null) return;
            RequireMutable();
            LiveMonitorImageCopy.Record(command, source, savedMain, Whole(savedMain), CopyMaterial);
            SavedMainStamp = Stamp(LiveMonitorCaptureKind.SavedMain);
        }
        public void RecordSavedMain(CommandBuffer command, Camera camera, LiveMonitorImageView source,
            LiveNativeFrameBuffer.CaptureStamp sourceStamp)
        {
            if (!OwnsOutput(camera) || savedMain == null) return;
            RequireMutable();
            LiveMonitorImageCopy.Record(command, source, savedMain, Whole(savedMain), CopyMaterial);
            SavedMainStamp = sourceStamp.Valid
                ? new LiveMonitorCaptureStamp(ResourceGeneration, checked((int)sourceStamp.Frame),
                    sourceStamp.TimelineFrame, sourceStamp.Sequence, LiveMonitorCaptureKind.SavedMain)
                : default;
        }
        public static Vector4 MainCopyUV(Vector2Int source, Vector2Int target)
        {
            if (source.x <= 0 || source.y <= 0 || target.x <= 0 || target.y <= 0) throw new ArgumentOutOfRangeException();
            float sourceAspect = (float)source.x / source.y, targetAspect = (float)target.x / target.y;
            if (Mathf.Abs(sourceAspect - targetAspect) < .001f) return LiveMonitorMaterialMath.IdentityUV;
            return LiveMonitorMaterialMath.AspectCrop(new Vector2(source.x, source.y), targetAspect);
        }
        private void RequireMutable()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMonitorSession));
            if (pendingResize != null) throw new InvalidOperationException("Monitor resize must finish before changing its owners or images.");
        }
        public void Dispose()
        {
            if (disposed) return;
            RequireMutable(); disposed = true; LiveMonitorCaptureHooks.Unbind(this);
            if (hooked) RenderPipelineManager.endCameraRendering -= OnCameraRendered; hooked = false;
            for (int i = 0; i < cameras.Length; i++)
            {
                var camera = cameras[i]; if (camera == null) continue;
                if (Owners.TryGetValue(camera, out var owner) && owner == this) Owners.Remove(camera);
                if (camera.targetTexture == cameraTextures[i]) camera.targetTexture = null;
            }
            if (ReferenceEquals(sources.MonitorTextures, published)) sources.MonitorTextures = previousPublished;
            if (ReferenceEquals(sources.SavedMainCameraTexture, savedMain)) sources.SavedMainCameraTexture = previousSavedMain;
            if (ReferenceEquals(sources.SetFinalCompositeToMonitorZero, ownedFinalCallback))
            { sources.SetFinalCompositeToMonitorZero = previousFinalCallback; if (appliedIsMonitor) sources.IsMonitor = previousIsMonitor; }
            for (int i = 0; i < published.Length; i++) if (published[i] != null)
                sources.ReplaceTexture?.Invoke(published[i], previousPublished != null && i < previousPublished.Length ? previousPublished[i] : null);
            if (savedMain != null) sources.ReplaceTexture?.Invoke(savedMain, previousSavedMain);
            foreach (var t in cameraTextures) Release(t); foreach (var t in published) Release(t); Release(savedMain);
            CoreUtils.Destroy(copyMaterial); copyMaterial = null;
            if (root != null) { if (Application.isPlaying) UnityEngine.Object.Destroy(root); else UnityEngine.Object.DestroyImmediate(root); }
            usage?.Reset(); evaluator?.Reset(); output = null;
        }
        private static void Release(RenderTexture texture)
        { if (texture == null) return; texture.Release(); CoreUtils.Destroy(texture); }
    }
}
