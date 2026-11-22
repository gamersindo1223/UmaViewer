using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Per-live still-capture registry. This is not a screenshot exporter and never includes overlay
    // canvases: native CapturePipeline installs a camera callback after post processing.
    public sealed class LiveMonitorScreenCapture : IDisposable
    {
        private sealed class Pending { public int Id, Frame; public float Scale; public RenderTexture Target; public Camera Camera; }
        private static readonly Dictionary<Camera, LiveMonitorScreenCapture> Owners = new Dictionary<Camera, LiveMonitorScreenCapture>();
        private readonly Dictionary<int, Texture2D> images = new Dictionary<int, Texture2D>();
        private readonly Dictionary<int, Texture2D> crops = new Dictionary<int, Texture2D>();
        private readonly List<Pending> pending = new List<Pending>();
        private Material copy;
        private Camera output;
        private bool disposed;
        public int ImageCount => images.Count;
        public int PendingCount => pending.Count;
        public LiveMonitorScreenCaptureEvaluator Evaluator { get; } = new LiveMonitorScreenCaptureEvaluator();
        public event Action<int, Texture2D> Published;
        public LiveMonitorScreenCapture(Camera output)
        {
            SetOutputCamera(output);
            RenderPipelineManager.beginFrameRendering += BeginFrame;
        }
        public void SetOutputCamera(Camera camera)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMonitorScreenCapture));
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (Owners.TryGetValue(camera, out var other) && other != this) throw new InvalidOperationException("Camera already owns another capture registry.");
            if (camera == output) return;
            if (output != null && Owners.TryGetValue(output, out other) && other == this) Owners.Remove(output);
            // Requests not yet recorded belong to the former source; switching cannot silently capture
            // a different camera. Already recorded captures finish normally on the next frame.
            pending.RemoveAll(p => p.Target == null);
            output = camera; Owners[camera] = this;
        }
        public void Request(int id, float scale)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMonitorScreenCapture));
            if (!(scale > 0) || float.IsInfinity(scale)) throw new ArgumentOutOfRangeException(nameof(scale));
            // RegisterImage0x4D90700 does not replace an existing capture ID.
            if (images.ContainsKey(id) || pending.Exists(p => p.Id == id)) return;
            pending.Add(new Pending { Id = id, Scale = scale, Camera = output, Frame = -1 });
        }
        public static bool NeedsCapture(Camera camera) => camera != null && Owners.TryGetValue(camera, out var owner)
            && !owner.disposed && owner.pending.Exists(p => p.Target == null && p.Camera == camera);
        public static void Record(Camera camera, CommandBuffer command, LiveMonitorImageView source, RenderTextureDescriptor descriptor, int frame)
        { if (camera != null && Owners.TryGetValue(camera, out var owner)) owner.RecordPending(camera, command, source, descriptor, frame); }
        public void RecordPending(Camera camera, CommandBuffer command, LiveMonitorImageView source, RenderTextureDescriptor descriptor, int frame)
        {
            if (disposed || camera != output) return;
            foreach (var item in pending)
            {
                if (item.Target != null || item.Camera != camera) continue;
                // ExecuteScreenCapture0x4D90204: trunc(sourceDimension*scale), source format, depth0.
                int width = (int)(source.Size.x * item.Scale), height = (int)(source.Size.y * item.Scale);
                if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(item.Scale), "Capture scale produces an empty image.");
                var targetDescriptor = descriptor; targetDescriptor.width = width; targetDescriptor.height = height;
                targetDescriptor.depthBufferBits = 0; targetDescriptor.msaaSamples = 1; targetDescriptor.useMipMap = false;
                targetDescriptor.autoGenerateMips = false; targetDescriptor.enableRandomWrite = false;
                var target = new RenderTexture(targetDescriptor) { name = "LiveStillCapture" + item.Id, hideFlags = HideFlags.HideAndDontSave };
                try
                {
                    if (!target.Create()) throw new InvalidOperationException("Unable to allocate live still capture.");
                    if (copy == null) copy = LiveMonitorImageCopy.CreateCopyMaterial();
                    LiveMonitorImageCopy.Record(command, source, target, new Rect(0, 0, width, height), copy);
                    item.Target = target; item.Frame = frame;
                }
                catch { target.Release(); CoreUtils.Destroy(target); throw; }
            }
        }
        private void BeginFrame(ScriptableRenderContext _, Camera[] __) => PublishReady(Time.frameCount);
        public void PublishReady(int frame)
        {
            if (disposed) return;
            for (int i = 0; i < pending.Count;)
            {
                var item = pending[i];
                if (item.Target == null || frame <= item.Frame) { i++; continue; }
                Texture2D image = null;
                try
                {
                    if (!images.ContainsKey(item.Id))
                    {
                        image = EncodeNativeImage(item.Target);
                        images.Add(item.Id, image); Published?.Invoke(item.Id, image);
                    }
                }
                finally { item.Target.Release(); CoreUtils.Destroy(item.Target); pending.RemoveAt(i); }
            }
        }
        public static Texture2D EncodeNativeImage(RenderTexture texture)
        {
            if (texture == null) throw new ArgumentNullException(nameof(texture));
            // TextureSaveLoaderUtil.CompressTexture0x4A6D4B0: RGB24/no mips -> ReadPixels ->
            // Apply -> JPG quality90 -> new RGB24 -> LoadImage. Preserve active RT around readback.
            var active = RenderTexture.active;
            Texture2D read = null, result = null;
            try
            {
                read = new Texture2D(texture.width, texture.height, TextureFormat.RGB24, false);
                RenderTexture.active = texture; read.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0); read.Apply();
                var bytes = ImageConversion.EncodeToJPG(read, 90);
                result = new Texture2D(texture.width, texture.height, TextureFormat.RGB24, false) { name = texture.name, hideFlags = HideFlags.HideAndDontSave };
                if (!ImageConversion.LoadImage(result, bytes)) throw new InvalidOperationException("Native live capture JPEG decode failed.");
                return result;
            }
            catch { CoreUtils.Destroy(result); throw; }
            finally { RenderTexture.active = active; CoreUtils.Destroy(read); }
        }
        public Texture2D GetImageWithAspectCrop(LiveTimelineKeyObjectData.ScreenCaptureAspectType aspect, int id)
        {
            if (disposed || !images.TryGetValue(id, out var image)) return null;
            if (aspect != LiveTimelineKeyObjectData.ScreenCaptureAspectType.LSize) return image;
            if (crops.TryGetValue(id, out var cached)) return cached;
            var rect = NativeCropRect(image.width, image.height);
            var crop = new Texture2D(rect.width, rect.height, image.format, false) { name = image.name + " LSize", hideFlags = HideFlags.HideAndDontSave };
            try { crop.SetPixels(image.GetPixels(rect.x, rect.y, rect.width, rect.height)); crop.Apply(); crops.Add(id, crop); return crop; }
            catch { CoreUtils.Destroy(crop); throw; }
        }
        public static RectInt NativeCropRect(int width, int height)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException();
            //0x4D903E2 exact float bits0x3FB6A7F0; RoundToInt helper0x6D9C60, integer center.
            const float aspect = 1.427f;
            int w = width, h = height;
            if ((float)width / height > aspect) w = Mathf.RoundToInt(height * aspect);
            else h = Mathf.RoundToInt(width / aspect);
            return new RectInt((width - w) / 2, (height - h) / 2, w, h);
        }
        public bool IsRegisteredTexture(Texture texture) => texture != null && (images.ContainsValue(texture as Texture2D) || crops.ContainsValue(texture as Texture2D));
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            RenderPipelineManager.beginFrameRendering -= BeginFrame;
            if (output != null && Owners.TryGetValue(output, out var owner) && owner == this) Owners.Remove(output);
            foreach (var item in pending) if (item.Target != null) { item.Target.Release(); CoreUtils.Destroy(item.Target); }
            pending.Clear(); foreach (var image in images.Values) CoreUtils.Destroy(image); foreach (var image in crops.Values) CoreUtils.Destroy(image);
            images.Clear(); crops.Clear(); CoreUtils.Destroy(copy); copy = null; output = null; Published = null; Evaluator.Reset();
        }
    }
}
