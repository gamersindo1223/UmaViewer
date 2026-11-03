using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Gallop.Live
{
    /// <summary>
    /// Capture helper for live-stage frames with per-layer toggles (HUD / lyrics / fade).
    ///
    /// WHY THIS EXISTS
    ///     `Camera.Render()` into a RenderTexture does NOT include ScreenSpaceOverlay canvases:
    ///     overlay UI is composited by the display after every camera has finished, so it never
    ///     reaches a camera's target texture. A naive capture therefore silently drops the fade
    ///     overlay, the lyrics and the HUD — which makes a frame-by-frame comparison against a real
    ///     game recording wrong on exactly the frames that matter (any fade, any lyric line), and
    ///     makes them look like large unexplained brightness errors.
    ///
    /// WHAT IT DOES
    ///     For the duration of one capture it can:
    ///       * re-target ScreenSpaceOverlay canvases at the capture camera (ScreenSpaceCamera) so
    ///         they composite into the RenderTexture;
    ///       * independently hide the HUD and/or the lyric text when a comparison wants the clean
    ///         3D frame only.
    ///     Every change is recorded and undone in a finally block, so a capture can never leave the
    ///     live UI in a modified state.
    ///
    /// USAGE
    ///     LiveCaptureUtility.RenderToPng(1920, 1080, path, LiveCaptureUtility.Options.All);
    ///     LiveCaptureUtility.RenderToPng(1920, 1080, path, LiveCaptureUtility.Options.Clean);
    /// </summary>
    public static class LiveCaptureUtility
    {
        public struct Options
        {
            public bool includeHud;    // live HUD: progress bar, buttons, recording label
            public bool includeLyrics; // lyric text
            public bool includeFade;   // full-screen fade overlay

            /// Everything the game shows — use when comparing against a real game recording.
            public static Options All => new Options { includeHud = true, includeLyrics = true, includeFade = true };
            /// 3D stage only — use when comparing stage geometry / lighting / grade.
            public static Options Clean => new Options { includeHud = false, includeLyrics = false, includeFade = false };
            /// 3D stage + fade (fades are part of the authored look, HUD is not).
            public static Options StageWithFade => new Options { includeHud = false, includeLyrics = false, includeFade = true };

            public static Options Parse(string s)
            {
                if (string.IsNullOrEmpty(s)) return Clean;
                var o = new Options();
                foreach (var raw in s.Split(','))
                {
                    switch (raw.Trim().ToLowerInvariant())
                    {
                        case "all": case "hud+lyrics+fade": o.includeHud = o.includeLyrics = o.includeFade = true; break;
                        case "hud":    o.includeHud = true; break;
                        case "lyrics": o.includeLyrics = true; break;
                        case "fade":   o.includeFade = true; break;
                        case "none": case "clean": break;
                    }
                }
                return o;
            }
        }

        private sealed class CanvasState
        {
            public Canvas canvas;
            public RenderMode mode;
            public Camera worldCamera;
            public float planeDistance;
        }

        private sealed class GoState
        {
            public GameObject go;
            public bool activeSelf;
        }

        private sealed class TextState
        {
            public Text text;
            public bool enabled;
        }

        public static Camera FindLiveCamera()
        {
            var director = Director.instance;
            if (director != null && director.MainCameraTransform != null)
            {
                var camera = director.MainCameraTransform.GetComponent<Camera>();
                if (camera != null && camera.isActiveAndEnabled) return camera;
            }
            foreach (var camera in UnityEngine.Object.FindObjectsOfType<Camera>())
            {
                if (camera != null && camera.isActiveAndEnabled && camera.name == "CameraTimeline1")
                    return camera;
            }
            return null;
        }

        public static RenderTextureDescriptor CreateCaptureDescriptor(Camera camera, int width, int height)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));

            RenderTextureDescriptor descriptor;
            if (camera.targetTexture != null)
            {
                descriptor = camera.targetTexture.descriptor;
                descriptor.width = width;
                descriptor.height = height;
            }
            else
            {
                var pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                bool hdr = camera.allowHDR && (pipeline == null || pipeline.supportsHDR);
                var format = SystemInfo.GetGraphicsFormat(hdr ? DefaultFormat.HDR : DefaultFormat.LDR);
                // URP 14 UniversalRenderPipelineCore.MakeRenderTextureGraphicsFormat: preserve the
                // camera's HDR/LDR format rather than forcing an HDR target during an LDR comparison.
                if (hdr)
                {
                    var usage = FormatUsage.Linear | FormatUsage.Render;
                    if (!Graphics.preserveFramebufferAlpha
                        && pipeline != null && pipeline.hdrColorBufferPrecision != HDRColorBufferPrecision._64Bits
                        && SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, usage))
                        format = GraphicsFormat.B10G11R11_UFloatPack32;
                    else if (SystemInfo.IsFormatSupported(GraphicsFormat.R16G16B16A16_SFloat, usage))
                        format = GraphicsFormat.R16G16B16A16_SFloat;
                }
                descriptor = new RenderTextureDescriptor(width, height)
                {
                    graphicsFormat = format,
                    depthBufferBits = 32,
                    msaaSamples = camera.allowMSAA ? (pipeline != null ? pipeline.msaaSampleCount : Mathf.Max(1, QualitySettings.antiAliasing)) : 1,
                    sRGB = QualitySettings.activeColorSpace == ColorSpace.Linear
                };
            }
            descriptor.enableRandomWrite = false;
            descriptor.bindMS = false;
            descriptor.useDynamicScale = false;
            descriptor.msaaSamples = SystemInfo.GetRenderTextureSupportedMSAASampleCount(descriptor);
            if (!SystemInfo.supportsStoreAndResolveAction) descriptor.msaaSamples = 1;
            return descriptor;
        }

        public static string RenderToPng(int w, int h, string path, Options opt)
        {
            var camera = FindLiveCamera();
            if (camera == null)
            {
                Debug.LogWarning("[LiveCapture] No active live camera — is a live loaded?");
                return null;
            }
            return RenderToPng(camera, w, h, path, opt);
        }

        public static string RenderToPng(Camera camera, int width, int height, string path, Options opt)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (string.IsNullOrEmpty(path)) throw new ArgumentException("A capture path is required.", nameof(path));

            var canvases = new List<CanvasState>();
            var gos = new List<GoState>();
            var texts = new List<TextState>();
            var previousTarget = camera.targetTexture;
            var previousAspect = camera.aspect;
            var previousActive = RenderTexture.active;
            RenderTexture target = null;
            Texture2D pixels = null;
            Texture2D encodedPixels = null;

            try
            {
                ApplyUiVisibility(opt, gos, texts);
                RetargetOverlayCanvases(camera, opt, canvases);
                Canvas.ForceUpdateCanvases();

                target = RenderTexture.GetTemporary(CreateCaptureDescriptor(camera, width, height));
                camera.targetTexture = target;
                camera.aspect = (float)width / height;

                // Camera.Render does not render the other cameras. Refresh the enabled inset targets
                // before the output camera samples them, especially when the editor is paused.
                var cameras = new List<Camera>(Camera.allCameras);
                cameras.Sort((left, right) => left.depth.CompareTo(right.depth));
                foreach (var inset in cameras)
                {
                    if (inset != camera && inset.isActiveAndEnabled
                        && Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.IsInsetCamera(inset))
                        inset.Render();
                }
                camera.Render();

                RenderTexture.active = target;
                bool encodeLinear = QualitySettings.activeColorSpace == ColorSpace.Linear && !target.sRGB;
                pixels = new Texture2D(width, height, encodeLinear ? TextureFormat.RGBAFloat : TextureFormat.RGBA32, false, encodeLinear);
                pixels.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                pixels.Apply();
                if (encodeLinear)
                {
                    // Floating-point render targets have no sRGB storage conversion. Preserve their
                    // values until explicit display encoding; RGBA32 readback would clamp first.
                    var colors = pixels.GetPixels();
                    for (int i = 0; i < colors.Length; i++) colors[i] = colors[i].gamma;
                    encodedPixels = new Texture2D(width, height, TextureFormat.RGBA32, false);
                    encodedPixels.SetPixels(colors);
                    encodedPixels.Apply();
                }
                System.IO.File.WriteAllBytes(path, (encodedPixels != null ? encodedPixels : pixels).EncodeToPNG());
                return path;
            }
            finally
            {
                camera.targetTexture = previousTarget;
                camera.aspect = previousAspect;
                RenderTexture.active = previousActive;
                if (target != null) RenderTexture.ReleaseTemporary(target);
                if (pixels != null)
                {
                    if (Application.isPlaying) UnityEngine.Object.Destroy(pixels);
                    else UnityEngine.Object.DestroyImmediate(pixels);
                }
                if (encodedPixels != null)
                {
                    if (Application.isPlaying) UnityEngine.Object.Destroy(encodedPixels);
                    else UnityEngine.Object.DestroyImmediate(encodedPixels);
                }
                RestoreOverlayCanvases(canvases);
                RestoreUiVisibility(gos, texts);
            }
        }

        private static void ApplyUiVisibility(Options opt, List<GoState> gos, List<TextState> texts)
        {
            var viewer = LiveViewerUI.Instance;
            if (viewer == null) return;

            if (!opt.includeLyrics && viewer.LyricsText != null)
            {
                texts.Add(new TextState { text = viewer.LyricsText, enabled = viewer.LyricsText.enabled });
                viewer.LyricsText.enabled = false;
            }
            if (!opt.includeHud)
            {
                // The live HUD roots (progress bar / buttons / recording indicator).
                foreach (var go in new[] { viewer.BottonUITransform != null ? viewer.BottonUITransform.gameObject : null,
                                           viewer.RecordingUI })
                {
                    if (go == null) continue;
                    gos.Add(new GoState { go = go, activeSelf = go.activeSelf });
                    go.SetActive(false);
                }
            }
        }

        private static void RestoreUiVisibility(List<GoState> gos, List<TextState> texts)
        {
            for (int i = 0; i < texts.Count; i++)
                if (texts[i].text != null) texts[i].text.enabled = texts[i].enabled;
            for (int i = 0; i < gos.Count; i++)
                if (gos[i].go != null) gos[i].go.SetActive(gos[i].activeSelf);
            texts.Clear();
            gos.Clear();
        }

        private static void RetargetOverlayCanvases(Camera cam, Options opt, List<CanvasState> saved)
        {
            // Re-target ONLY the canvases whose content the caller asked for. Re-targeting every
            // overlay canvas would drag the HUD into a "clean" capture.
            var wanted = new List<Canvas>();

            if (opt.includeFade)
            {
                foreach (var c in UnityEngine.Object.FindObjectsOfType<Canvas>(true))
                {
                    if (c != null && c.gameObject.name == "LiveFadeOverlay") wanted.Add(c);
                }
            }

            if (opt.includeHud || opt.includeLyrics)
            {
                var viewer = LiveViewerUI.Instance;
                if (viewer != null)
                {
                    AddRootCanvas(viewer.LyricsText != null ? viewer.LyricsText.transform : null, wanted);
                    AddRootCanvas(viewer.BottonUITransform, wanted);
                    AddRootCanvas(viewer.RecordingUI != null ? viewer.RecordingUI.transform : null, wanted);
                }
            }

            // ScreenSpaceCamera canvases already render through a camera and are captured as-is.
            float plane = Mathf.Clamp(cam.nearClipPlane * 2f, 0.01f, Mathf.Max(0.01f, cam.farClipPlane * 0.9f));
            for (int i = 0; i < wanted.Count; i++)
            {
                var c = wanted[i];
                if (c == null || c.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                if (saved.Exists(s => s.canvas == c)) continue;   // no double-save

                saved.Add(new CanvasState
                {
                    canvas = c,
                    mode = c.renderMode,
                    worldCamera = c.worldCamera,
                    planeDistance = c.planeDistance
                });
                c.renderMode = RenderMode.ScreenSpaceCamera;
                c.worldCamera = cam;
                c.planeDistance = plane;
            }
        }

        private static void AddRootCanvas(Transform t, List<Canvas> wanted)
        {
            if (t == null) return;
            var c = t.GetComponentInParent<Canvas>();
            if (c != null && c.isActiveAndEnabled && !wanted.Contains(c)) wanted.Add(c);
        }

        private static void RestoreOverlayCanvases(List<CanvasState> saved)
        {
            for (int i = 0; i < saved.Count; i++)
            {
                var s = saved[i];
                if (s.canvas == null) continue;
                s.canvas.renderMode = s.mode;
                s.canvas.worldCamera = s.worldCamera;
                s.canvas.planeDistance = s.planeDistance;
            }
            saved.Clear();
        }
    }
}
