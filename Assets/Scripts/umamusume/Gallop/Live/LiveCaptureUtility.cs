using System.Collections.Generic;
using UnityEngine;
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
            foreach (var c in UnityEngine.Object.FindObjectsOfType<Camera>())
            {
                if (c != null && c.name == "CameraTimeline1") return c;
            }
            return null;
        }

        /// <summary>
        /// Render the live output camera at w x h to a PNG. Returns the path on success, or null
        /// (with a warning) when the live camera is not present.
        /// </summary>
        public static string RenderToPng(int w, int h, string path, Options opt)
        {
            var cam = FindLiveCamera();
            if (cam == null)
            {
                Debug.LogWarning("[LiveCapture] CameraTimeline1 not found — is a live loaded?");
                return null;
            }

            var canvases = new List<CanvasState>();
            var gos = new List<GoState>();
            var texts = new List<TextState>();

            try
            {
                ApplyUiVisibility(opt, gos, texts);
                RetargetOverlayCanvases(cam, opt, canvases);

                var desc = new RenderTextureDescriptor(w, h, RenderTextureFormat.ARGBHalf, 0);
                var rt = RenderTexture.GetTemporary(desc);
                var prevTarget = cam.targetTexture;
                var prevAspect = cam.aspect;
                cam.targetTexture = rt;
                cam.aspect = (float)w / h;
                cam.Render();

                var prevActive = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                RenderTexture.active = prevActive;
                System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());

                cam.targetTexture = prevTarget;
                cam.aspect = prevAspect;
                RenderTexture.ReleaseTemporary(rt);
                UnityEngine.Object.Destroy(tex);
                return path;
            }
            finally
            {
                // Always restore, even if the render threw — a capture must not mutate the live UI.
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
