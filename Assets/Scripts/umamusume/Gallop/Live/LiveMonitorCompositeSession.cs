using System;
using System.Collections.Generic;
using Gallop.RenderPipeline;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Runtime compositor ownership is separate from the renderer-feature lifetime. Renderer clones
    // may be recreated without losing camera bindings, captured one-shot images or timeline state.
    public sealed partial class LiveMultiCameraCompositeSession : IDisposable
    {
        public enum FadeMode { Normal = 0, Single = 1, CaptureFrame = 2 }
        private static readonly Dictionary<Camera, LiveMultiCameraCompositeSession> Outputs = new Dictionary<Camera, LiveMultiCameraCompositeSession>();
        private static readonly Dictionary<Camera, SourceLease> Sources = new Dictionary<Camera, SourceLease>();
        private readonly SourceLease[] sourceLeases;
        private readonly Func<int, int, string, RenderTexture> allocate;
        private Material maskMaterial, finalMaterial, copyMaterial;
        private RenderTexture accumulation, capturedMain;
        private readonly List<int> renderOrder = new List<int>();
        private int renderFrame = -1;
        private long sequence, timelineFrame;
        private bool disposed;
        private ResizeTransaction pendingResize;
        private FadeMode mode;
        private float fadeValue = 1;
        public Camera OutputCamera { get; private set; }
        public Vector2Int VirtualResolution { get; private set; }
        public int ResourceGeneration { get; private set; }
        public MultiCameraCompositeRenderFeature.InsetState[] Insets { get; }
        public IReadOnlyList<int> RenderOrder => renderOrder;
        public RenderTexture Accumulation => accumulation;
        public RenderTexture CapturedMain => capturedMain;
        public LiveMonitorCaptureStamp CaptureStamp { get; private set; }
        public LiveMonitorCaptureStamp CompositeStamp { get; private set; }
        public FadeMode Mode { get => mode; set { RequireMutable(); if ((uint)value > 2) throw new ArgumentOutOfRangeException(nameof(value)); mode = value; } }
        public float FadeValue { get => fadeValue; set { RequireMutable(); fadeValue = Mathf.Clamp01(value); } }
        public bool IsDisposed => disposed;
        public bool IsOutput(Camera camera) => !disposed && camera != null && camera == OutputCamera;
        public bool HasDrawableInsets
        { get { foreach (var state in Insets) if (state.IsDrawable) return true; return false; } }

        public LiveMultiCameraCompositeSession(Camera output, int sourceCount, Vector2Int virtualResolution,
            Func<int, int, string, RenderTexture> textureFactory = null)
        {
            if (sourceCount < 0) throw new ArgumentOutOfRangeException(nameof(sourceCount));
            if (output == null) throw new ArgumentNullException(nameof(output));
            Insets = new MultiCameraCompositeRenderFeature.InsetState[sourceCount]; sourceLeases = new SourceLease[sourceCount];
            allocate = textureFactory ?? CreateNativeTarget;
            try
            {
                Resize(virtualResolution);
                maskMaterial = Material("Hidden/Gallop/MultiCameraComposite");
                finalMaterial = Material("Hidden/Gallop/MultiCameraFinalComposite"); copyMaterial = LiveMonitorImageCopy.CreateCopyMaterial();
                SetOutputCamera(output);
            }
            catch { Dispose(); throw; }
        }
        public static bool TryGetOutput(Camera camera, out LiveMultiCameraCompositeSession session)
        { session = null; return camera != null && Outputs.TryGetValue(camera, out session) && !session.disposed; }
        public static bool TryGetSource(Camera camera, out LiveMultiCameraCompositeSession session, out int ordinal)
        {
            session = null; ordinal = -1;
            if (camera == null || !Sources.TryGetValue(camera, out var source) || !source.IsAlive) return false;
            session = source.Session; ordinal = source.Ordinal; return true;
        }
        public void SetOutputCamera(Camera output)
        {
            RequireMutable();
            if (output == null) throw new ArgumentNullException(nameof(output));
            if (Sources.ContainsKey(output) || LiveMonitorSession.IsMonitorCamera(output)) throw new InvalidOperationException("A source camera cannot also own final composition.");
            if (Outputs.TryGetValue(output, out var existing) && existing != this) throw new InvalidOperationException("Output belongs to another compositor.");
            if (OutputCamera == output) return;
            if (OutputCamera != null && Outputs.TryGetValue(OutputCamera, out existing) && existing == this) Outputs.Remove(OutputCamera);
            OutputCamera = output; Outputs[output] = this;
            // A one-shot capture is tied to output identity; do not blend a previous camera's snapshot
            // into a newly selected output. Dedicated/source texture ages remain observable separately.
            CaptureStamp = default; renderFrame = -1; CompositeStamp = default;
        }
        public IDisposable BindSource(int ordinal, Camera camera, RenderTexture target = null)
        {
            RequireMutable();
            if ((uint)ordinal >= sourceLeases.Length) throw new ArgumentOutOfRangeException(nameof(ordinal));
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (sourceLeases[ordinal] != null || Sources.ContainsKey(camera) || Outputs.ContainsKey(camera) || LiveMonitorSession.IsMonitorCamera(camera))
                throw new InvalidOperationException("Camera or source ordinal already belongs to a render owner.");
            bool owns = target == null;
            if (owns) target = CreateSourceTarget(VirtualResolution.x, VirtualResolution.y, "LiveInset" + ordinal);
            var lease = new SourceLease(this, ordinal, camera, target, owns);
            try { sourceLeases[ordinal] = lease; Sources.Add(camera, lease); camera.targetTexture = target; return lease; }
            catch { lease.Dispose(); throw; }
        }
        public RenderTexture SourceTexture(int ordinal) => (uint)ordinal < sourceLeases.Length ? sourceLeases[ordinal]?.Target : null;
        public Camera SourceCamera(int ordinal) => (uint)ordinal < sourceLeases.Length ? sourceLeases[ordinal]?.Camera : null;
        public LiveMonitorCaptureStamp SourceStamp(int ordinal) => (uint)ordinal < sourceLeases.Length && sourceLeases[ordinal] != null ? sourceLeases[ordinal].Stamp : default;
        public void BeginTimelineFrame() { if (disposed) return; RequireMutable(); timelineFrame++; }
        public void UpdateFinalState(LiveTimelineWorkSheet sheet, int frame, int oldFrame, TimelinePlayerMode playMode)
        {
            if (disposed || sheet == null || !sheet.enableAtRuntime) return;
            RequireMutable();
            bool single = false, capture = false; float opacity = 0;
            // AlterUpdate_MultiCameraPosition0x4DD8920/0x4DD91C7. This must follow the
            // ordinary position switcher, whose fadeValue is the exact source of final opacity.
            foreach (var group in sheet.multiCameraPosKeys)
            {
                var keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(playMode)) continue;
                LiveTimelineControl.FindTimelineKey(out var current, out _, keys, frame);
                var key = current as LiveTimelineKeyMultiCameraPositionData;
                if (key == null || key.maskType != LiveTimelineKeyMultiCameraPositionData.MaskType.Single) continue;
                int end = key.frame + Mathf.FloorToInt(key.fadeTime * LiveTimelineControl.kTargetFpsF);
                if (frame >= end || (uint)group.MultiCameraNo >= Insets.Length) continue;
                single = true; opacity = Insets[group.MultiCameraNo].fadeValue;
                if (oldFrame < key.frame) capture = true;
            }
            mode = single ? capture ? FadeMode.CaptureFrame : FadeMode.Single : FadeMode.Normal;
            FadeValue = single ? opacity : 1;
            if (single)
                for (int i = 0; i < sourceLeases.Length; i++)
                {
                    Insets[i].active = false;
                    // Inactive source cameras still retain their owned target for the next key;
                    // this owner never reassigns scene-foreign targets on reactivation.
                    if (sourceLeases[i]?.Camera != null) sourceLeases[i].Camera.enabled = false;
                }
        }
        private void EnsureFrame(CommandBuffer command, int frame)
        {
            if (renderFrame == frame) return;
            renderFrame = frame; renderOrder.Clear();
            command.SetRenderTarget(accumulation); command.ClearRenderTarget(false, true, Color.clear);
            CompositeStamp = default;
        }
        // Source camera callback AFTER its complete post/flare stack, native0x4D95BA0. Compositing
        // order is the ACTUAL callback order (not source ordinal/depth guessed in this owner).
        public bool RecordSource(CommandBuffer command, Camera camera, LiveMonitorImageView source, int frame)
        {
            if (!TryGetSource(camera, out var session, out int ordinal) || session != this) return false;
            RequireMutable();
            var state = Insets[ordinal];
            sourceLeases[ordinal].Stamp = Stamp(frame, LiveMonitorCaptureKind.DedicatedCamera);
            EnsureFrame(command, frame);
            if (!state.IsDrawable || mode != FadeMode.Normal) return false;
            var properties = new MaterialPropertyBlock();
            properties.SetVector("_Transform", state.transform);
            properties.SetColor("_LineColor", state.lineColor);
            // October0x4D95CD9: !IsScreenDivide is -1. Preserve mask offset/roll even in All.
            properties.SetFloat("_LineThickness", state.fullFrame ? -1 : state.lineThickness);
            properties.SetFloat("_LineAntialiasing", state.lineAntialiasing);
            properties.SetFloat("_FadeValue", state.fadeValue);
            if (state.lineType < 0 || state.lineType > 1) throw new InvalidOperationException("Unsupported authored divide-line type.");
            LiveMonitorImageCopy.Record(command, source, accumulation, Whole(accumulation), maskMaterial, state.lineType, properties);
            renderOrder.Add(ordinal); CompositeStamp = Stamp(frame, LiveMonitorCaptureKind.FinalComposite); return true;
        }
        public bool RecordOutput(CommandBuffer command, Camera camera, LiveMonitorImageView main,
            RenderTargetIdentifier destination, Rect destinationViewport, int frame)
        {
            if (!IsOutput(camera)) return false;
            RequireMutable();
            EnsureFrame(command, frame);
            if (mode == FadeMode.CaptureFrame)
            {
                // Director0x4D39520 switches main into compositeTexture for this phase. Copying the
                // owned pipeline's same final source is equivalent without mutating borrowed targets.
                LiveMonitorImageCopy.Record(command, main, capturedMain, Whole(capturedMain), copyMaterial);
                CaptureStamp = Stamp(frame, LiveMonitorCaptureKind.SavedMain); return false;
            }
            if (!(fadeValue > 0)) return false;
            if (mode == FadeMode.Single && (!CaptureStamp.HasImage || CaptureStamp.ResourceGeneration != ResourceGeneration)) return false;
            if (mode == FadeMode.Normal && !CompositeStamp.HasImage) return false;
            var source = LiveMonitorImageView.Full(mode == FadeMode.Normal ? accumulation : capturedMain);
            int pass = mode == FadeMode.Normal ? 0 : 1;
            var properties = new MaterialPropertyBlock(); properties.SetFloat("_FadeValue", fadeValue);
            // Native0x4D968B0 draws this same intermediate/material into RT0 BEFORE the final output.
            LiveMonitorCaptureHooks.FinalComposite(command, camera, source, finalMaterial, pass, properties);
            LiveMonitorImageCopy.Record(command, source, destination, destinationViewport, finalMaterial, pass, properties);
            return true;
        }
        public ResizeTransaction PrepareResize(Vector2Int resolution) => new ResizeTransaction(this, resolution);
        public bool Resize(Vector2Int resolution) => LiveRenderResizeTransaction.Apply(PrepareResize(resolution));
        private RenderTexture Allocate(Vector2Int size, string name)
        {
            var texture = allocate(size.x, size.y, name);
            if (texture == null) throw new InvalidOperationException("Composite texture allocation failed: " + name);
            if (!texture.IsCreated() || texture.width != size.x || texture.height != size.y)
            { Release(texture); throw new InvalidOperationException("Invalid composite texture allocation: " + name); }
            return texture;
        }
        private static RenderTexture CreateNativeTarget(int width, int height, string name)
            => CreateTarget(width, height, 0, RenderTextureFormat.ARGB32, name);
        private static RenderTexture CreateSourceTarget(int width, int height, string name)
            => CreateTarget(width, height, 0, RenderTextureFormat.ARGB32, name);
        private static RenderTexture CreateTarget(int width, int height, int depth, RenderTextureFormat format, string name)
        {
            // Native MultiCamera.MakeRenderTexture0x4D972F0 uses format0/ARGB32 for accumulation
            // and capture, depth0; source callbacks read URP's intermediate scene color/depth before
            // it resolves to this native-format destination. Main can also supply an explicit target.
            var texture = new RenderTexture(width, height, depth, format) { name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            try { if (!texture.Create()) throw new InvalidOperationException("Composite texture creation failed."); return texture; }
            catch { Release(texture); throw; }
        }
        private static Material Material(string name)
        {
            var shader = Shader.Find(name);
            if (shader == null || !shader.isSupported) throw new InvalidOperationException("Live compositor shader unavailable: " + name);
            return CoreUtils.CreateEngineMaterial(shader);
        }
        private LiveMonitorCaptureStamp Stamp(int frame, LiveMonitorCaptureKind kind)
            => new LiveMonitorCaptureStamp(ResourceGeneration, frame, timelineFrame, ++sequence, kind);
        private static Rect Whole(RenderTexture target) => new Rect(0, 0, target.width, target.height);
        private static void Release(RenderTexture texture) { if (texture == null) return; texture.Release(); CoreUtils.Destroy(texture); }
        private sealed class SourceLease : IDisposable
        {
            public readonly LiveMultiCameraCompositeSession Session;
            public readonly int Ordinal;
            public readonly Camera Camera;
            public readonly bool OwnsTarget;
            private readonly RenderTexture previous;
            public RenderTexture Target { get; private set; }
            public LiveMonitorCaptureStamp Stamp;
            private bool disposed;
            public bool IsAlive => !disposed && !Session.disposed && Camera != null && Target != null && Camera.targetTexture == Target;
            public SourceLease(LiveMultiCameraCompositeSession session, int ordinal, Camera camera, RenderTexture target, bool owns)
            { Session = session; Ordinal = ordinal; Camera = camera; Target = target; OwnsTarget = owns; previous = camera.targetTexture; }
            public void PublishTarget(RenderTexture target, LiveMonitorCaptureStamp stamp)
            { Target = target; Stamp = stamp; }
            public void Dispose()
            {
                if (disposed) return;
                if (!Session.disposed) Session.RequireMutable();
                disposed = true;
                if (Camera != null && Camera.targetTexture == Target) Camera.targetTexture = previous;
                if (Camera != null && Sources.TryGetValue(Camera, out var lease) && ReferenceEquals(lease, this)) Sources.Remove(Camera);
                if (ReferenceEquals(Session.sourceLeases[Ordinal], this)) Session.sourceLeases[Ordinal] = null;
                if (OwnsTarget) Release(Target); Target = null;
            }
        }
        private void RequireMutable()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMultiCameraCompositeSession));
            if (pendingResize != null) throw new InvalidOperationException("Compositor resize must finish before changing its owners or images.");
        }
        public void Dispose()
        {
            if (disposed) return;
            RequireMutable(); disposed = true;
            if (OutputCamera != null && Outputs.TryGetValue(OutputCamera, out var current) && current == this) Outputs.Remove(OutputCamera);
            foreach (var source in sourceLeases) source?.Dispose();
            Release(accumulation); Release(capturedMain); accumulation = null; capturedMain = null;
            CoreUtils.Destroy(maskMaterial); CoreUtils.Destroy(finalMaterial); CoreUtils.Destroy(copyMaterial);
            maskMaterial = finalMaterial = copyMaterial = null; OutputCamera = null; renderOrder.Clear();
        }
    }
}
