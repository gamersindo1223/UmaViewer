using System;
using System.Collections.Generic;
using System.IO;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.Live
{
    /// <summary>
    /// Native graph capture hook for LiveCaptureUtility's owner. Explicit cameras, submitted
    /// source order, retained normal framebuffer and final UI presentation replace its legacy
    /// Camera.Render/scene-global camera search/temporary main-target shortcut. This class
    /// never seeks audio/timeline or certifies a frozen capture as playback verification.
    /// </summary>
    public sealed class LiveNativeFrameBufferCapture
    {
        public readonly struct Overlay
        {
            public readonly Canvas Canvas;
            public readonly float PlaneDistance;
            public Overlay(Canvas canvas, float planeDistance)
            {
                Canvas = canvas != null ? canvas : throw new ArgumentNullException(nameof(canvas));
                if (float.IsNaN(planeDistance) || float.IsInfinity(planeDistance)) throw new ArgumentOutOfRangeException(nameof(planeDistance));
                PlaneDistance = planeDistance;
            }
        }
        public sealed class Request
        {
            public readonly IReadOnlyList<Camera> SourcesInNativeOrder;
            public readonly Camera UiCamera;
            public readonly RenderTexture Output;
            public readonly ulong Frame;
            public readonly long TimelineFrame;
            public readonly IReadOnlyList<Overlay> IncludedOverlays;
            public readonly IReadOnlyList<Behaviour> HiddenBehaviours;
            // The harness supplies this REQUIRED clock/readback assertion. A bare
            // Director._liveCurrentTime assignment is not a valid native seek.
            public readonly Action AssertSampledTimeline;
            public Request(IReadOnlyList<Camera> sourcesInNativeOrder, Camera uiCamera, RenderTexture output,
                ulong frame, long timelineFrame, Action assertSampledTimeline,
                IReadOnlyList<Overlay> includedOverlays = null, IReadOnlyList<Behaviour> hiddenBehaviours = null)
            {
                SourcesInNativeOrder = sourcesInNativeOrder ?? throw new ArgumentNullException(nameof(sourcesInNativeOrder));
                UiCamera = uiCamera != null ? uiCamera : throw new ArgumentNullException(nameof(uiCamera));
                Output = output != null ? output : throw new ArgumentNullException(nameof(output));
                Frame = frame; TimelineFrame = timelineFrame; AssertSampledTimeline = assertSampledTimeline ?? throw new ArgumentNullException(nameof(assertSampledTimeline));
                IncludedOverlays = includedOverlays ?? Array.Empty<Overlay>(); HiddenBehaviours = hiddenBehaviours ?? Array.Empty<Behaviour>();
            }
        }
        public readonly struct Result
        {
            public readonly LiveNativeFrameBuffer.CaptureStamp RetainedNormal;
            public readonly long PresentationSequence;
            public readonly ulong SubmittedFrame;
            public readonly bool IsRetainedCaptureFrame;
            internal Result(LiveNativeFrameBuffer.CaptureStamp normal, long presentation, ulong frame)
            { RetainedNormal = normal; PresentationSequence = presentation; SubmittedFrame = frame; IsRetainedCaptureFrame = normal.Frame != frame; }
        }
        readonly LiveNativeFrameBuffer owner;
        readonly LiveCameraPostRegistry registry;
        bool capturing;
        public LiveNativeFrameBufferCapture(LiveNativeFrameBuffer owner, LiveCameraPostRegistry registry)
        { this.owner = owner ?? throw new ArgumentNullException(nameof(owner)); this.registry = registry ?? throw new ArgumentNullException(nameof(registry)); }
        struct CanvasState { internal Canvas Canvas; internal RenderMode Mode; internal Camera Camera; internal float Plane; }
        struct BehaviourState { internal Behaviour Value; internal bool Enabled; }
        public Result Capture(Request request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (capturing || owner.IsDisposed || owner.HasPendingResize || registry.IsDisposed)
                throw new InvalidOperationException("Native capture cannot recurse or run during teardown/resize.");
            if (!owner.HasPresentationBinding) throw new InvalidOperationException("Native capture requires actual display-mode/UI presentation inputs.");
            if (!registry.TryGet(request.UiCamera, out var uiState) || (uiState.Role != LivePostCameraRole.Other && uiState.Role != LivePostCameraRole.FinalOutput)
                || owner.TryGetSource(request.UiCamera, out _)) throw new InvalidOperationException("Explicit UI/output camera identity required.");
            if (!request.Output.IsCreated() || request.Output.antiAliasing != 1 || request.Output.dimension != TextureDimension.Tex2D
                || request.Output == owner.NormalColor) throw new ArgumentException("Capture output must be a separate created single-sample2D surface.");
            var distinct = new HashSet<Camera>(); bool hasMain = false; float previousDepth = float.NegativeInfinity;
            foreach (var camera in request.SourcesInNativeOrder)
            {
                if (camera == null || !distinct.Add(camera) || camera == request.UiCamera || !registry.TryGet(camera, out _)
                    || !owner.TryGetSource(camera, out var source) || camera.targetTexture != source.CurrentTarget)
                    throw new ArgumentException("Capture source inventory contains a duplicate, foreign or unbound camera.");
                if (camera.depth < previousDepth) throw new ArgumentException("Supply current native source-depth order, not source ordinal order.");
                previousDepth = camera.depth; hasMain |= camera == owner.MainCamera;
                if (camera.targetTexture == request.Output) throw new ArgumentException("A source must not target the UI capture output.");
            }
            if (!hasMain) throw new ArgumentException("Capture inventory must include the explicitly active main.");
            var canvases = new List<CanvasState>(); var hidden = new List<BehaviourState>(); var canvasSet = new HashSet<Canvas>();
            var originalTarget = request.UiCamera.targetTexture; var originalActive = RenderTexture.active;
            var requestType = new UniversalRenderPipeline.SingleCameraRequest();
            // Qualified: inside namespace Gallop.Live a bare RenderPipeline binds to the
            // enclosing Gallop.RenderPipeline namespace, shadowing the URP static owner.
            foreach (var camera in request.SourcesInNativeOrder)
                if (!UnityEngine.Rendering.RenderPipeline.SupportsRenderRequest(camera, requestType)) throw new NotSupportedException("Native capture needs URP SingleCameraRequest.");
            if (!UnityEngine.Rendering.RenderPipeline.SupportsRenderRequest(request.UiCamera, requestType)) throw new NotSupportedException("UI render request unsupported.");
            capturing = true;
            try
            {
                request.AssertSampledTimeline(); owner.BeginFrame(request.Frame, request.TimelineFrame); owner.RefreshPresentation();
                foreach (var value in request.HiddenBehaviours)
                    if (value != null) { hidden.Add(new BehaviourState { Value = value, Enabled = value.enabled }); value.enabled = false; }
                foreach (var item in request.IncludedOverlays)
                {
                    var canvas = item.Canvas; if (canvas == null || !canvasSet.Add(canvas)) continue;
                    if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    {
                        if (canvas.renderMode != RenderMode.ScreenSpaceCamera || canvas.worldCamera != request.UiCamera)
                            throw new InvalidOperationException("Included overlay belongs to another camera; no implicit retargeting.");
                        continue;
                    }
                    if (item.PlaneDistance <= request.UiCamera.nearClipPlane || item.PlaneDistance >= request.UiCamera.farClipPlane)
                        throw new ArgumentException("Explicit overlay plane must be inside the native UI camera clipping range.");
                    canvases.Add(new CanvasState { Canvas = canvas, Mode = canvas.renderMode, Camera = canvas.worldCamera, Plane = canvas.planeDistance });
                    canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = request.UiCamera; canvas.planeDistance = item.PlaneDistance;
                }
                Canvas.ForceUpdateCanvases();
                foreach (var camera in request.SourcesInNativeOrder)
                {
                    owner.TryGetSource(camera, out var source); long before = source.LastPublished.Sequence;
                    using (owner.BeginGlobalBinding(camera, registry))
                    using (owner.BeginFieldOfView(camera))
                    {
                        var render = new UniversalRenderPipeline.SingleCameraRequest { destination = source.CurrentTarget };
                        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera, render);
                    }
                    if (!source.LastPublished.Valid || source.LastPublished.Sequence <= before || source.LastPublished.Frame != request.Frame
                        || source.LastPublished.TimelineFrame != request.TimelineFrame)
                        throw new InvalidOperationException("Native source did not publish a fresh verified capture-frame result.");
                }
                // UI target is separate from the source framebuffer. Native timeline CaptureFrame
                // redirect remains intact; we NEVER use it as an excuse to overwrite NormalColor.
                long presentationBefore = owner.PresentationSequence;
                request.UiCamera.targetTexture = request.Output;
                using (owner.BeginGlobalBinding(request.UiCamera, registry))
                    UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(request.UiCamera, new UniversalRenderPipeline.SingleCameraRequest { destination = request.Output });
                request.AssertSampledTimeline();
                if (owner.PresentationSequence <= presentationBefore || owner.LastPresentationCamera != request.UiCamera
                    || !owner.PresentedStamp.Valid || owner.PresentedStamp.Sequence != owner.NormalStamp.Sequence)
                    throw new InvalidOperationException("Native UI CopySurface did not present the retained source framebuffer.");
                return new Result(owner.PresentedStamp, owner.PresentationSequence, request.Frame);
            }
            finally
            {
                if (request.UiCamera != null && request.UiCamera.targetTexture == request.Output) request.UiCamera.targetTexture = originalTarget;
                for (int i = canvases.Count - 1; i >= 0; i--)
                {
                    var state = canvases[i]; if (state.Canvas == null) continue;
                    if (state.Canvas.renderMode == RenderMode.ScreenSpaceCamera && state.Canvas.worldCamera == request.UiCamera)
                    { state.Canvas.renderMode = state.Mode; state.Canvas.worldCamera = state.Camera; state.Canvas.planeDistance = state.Plane; }
                }
                for (int i = hidden.Count - 1; i >= 0; i--)
                    if (hidden[i].Value != null && !hidden[i].Value.enabled) hidden[i].Value.enabled = hidden[i].Enabled;
                RenderTexture.active = originalActive; capturing = false;
            }
        }
        /// <summary>Read/encode only an already-presented output; never triggers a camera render.
        /// Caller/harness owns path authorization, directory and binary output lifetime.</summary>
        public static byte[] EncodePng(RenderTexture presentedOutput)
        {
            if (presentedOutput == null || !presentedOutput.IsCreated() || presentedOutput.antiAliasing != 1)
                throw new ArgumentException("Readback requires completed single-sample presentation output.");
            var previous = RenderTexture.active; Texture2D readback = null, encoded = null;
            try
            {
                bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear && !presentedOutput.sRGB;
                readback = new Texture2D(presentedOutput.width, presentedOutput.height, linear ? TextureFormat.RGBAFloat : TextureFormat.RGBA32, false, linear);
                RenderTexture.active = presentedOutput; readback.ReadPixels(new Rect(0, 0, presentedOutput.width, presentedOutput.height), 0, 0); readback.Apply(false);
                if (!linear) return readback.EncodeToPNG();
                var pixels = readback.GetPixels();
                for (int i = 0; i < pixels.Length; i++) { float alpha = pixels[i].a; pixels[i] = pixels[i].gamma; pixels[i].a = alpha; }
                encoded = new Texture2D(presentedOutput.width, presentedOutput.height, TextureFormat.RGBA32, false); encoded.SetPixels(pixels); encoded.Apply(false);
                return encoded.EncodeToPNG();
            }
            finally { RenderTexture.active = previous; CoreUtils.Destroy(readback); CoreUtils.Destroy(encoded); }
        }
    }
}
