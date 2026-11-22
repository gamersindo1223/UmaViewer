using System;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// October Director.SetupOrientation / LowResolutionCameraUtil fitting, separated from
    /// engine object ownership. Dimensions are native logical2D/3D and real UI rects, not
    /// desktop/window aspect guesses. No Camera.main, global Canvas search or fixed UI size.
    /// </summary>
    public static class LiveNativeFrameBufferPresentation
    {
        // Director.DisplayMode TDI28052. None means no transition, NOT vertical pass0.
        public enum DisplayMode { None = 0, Landscape = 1, Portrait = 2 }
        public readonly struct UiFrame
        {
            public readonly Vector2 DisplayArea;
            public readonly bool HasGameCanvas, HasContentsRoot;
            public readonly float GameCanvasHeight, ContentsTopViewportY;
            public UiFrame(Vector2 displayArea, bool hasGameCanvas, float gameCanvasHeight,
                bool hasContentsRoot, float contentsTopViewportY)
            {
                Check(displayArea.x); Check(displayArea.y); Check(gameCanvasHeight); Check(contentsTopViewportY);
                DisplayArea = displayArea; HasGameCanvas = hasGameCanvas; GameCanvasHeight = gameCanvasHeight;
                HasContentsRoot = hasContentsRoot; ContentsTopViewportY = contentsTopViewportY;
            }
        }
        public readonly struct Evaluation
        {
            public readonly LiveNativeFrameBuffer.PresentationParameters Parameters;
            public readonly float FieldOfViewFactor;
            public readonly bool HasTransition;
            public Evaluation(LiveNativeFrameBuffer.PresentationParameters parameters, float fieldOfViewFactor, bool hasTransition = true)
            { Parameters = parameters; FieldOfViewFactor = fieldOfViewFactor; HasTransition = hasTransition; }
        }
        public sealed class UiBindings
        {
            public readonly Camera UiCamera;
            public readonly RectTransform GameCanvas, ContentsRoot, LandscapeDisplay, PortraitDisplay, FullPortraitDisplay;
            readonly Vector3[] corners = new Vector3[4];
            Vector2 previousDisplay;
            public UiBindings(Camera uiCamera, RectTransform gameCanvas, RectTransform contentsRoot,
                RectTransform landscapeDisplay, RectTransform portraitDisplay, RectTransform fullPortraitDisplay)
            {
                UiCamera = uiCamera != null ? uiCamera : throw new ArgumentNullException(nameof(uiCamera));
                GameCanvas = gameCanvas; ContentsRoot = contentsRoot; LandscapeDisplay = landscapeDisplay;
                PortraitDisplay = portraitDisplay; FullPortraitDisplay = fullPortraitDisplay;
            }
            public UiFrame Snapshot(DisplayMode mode) => Snapshot(mode, Matrix4x4.identity);
            /// <summary>Transport measurement POINTS from an owned logical hierarchy into
            /// the explicit UI camera's world. Rect sizes remain LOCAL, exactly as native.
            /// This is not a framebuffer-image transform: CopySurface.Execute0x5104606 uses
            /// full-target Blit; portrait0x51046DF/4724 uses passes8/9 then transfers at4759.
            /// A scaled/mirrored PauseButton must not scale/flip that copied image.</summary>
            public UiFrame Snapshot(DisplayMode mode, Matrix4x4 worldToUiWorld)
            {
                if (UiCamera == null) throw new InvalidOperationException("Native UI measurement camera was destroyed.");
                // LiveViewController.SetOrientationLandscape0x37EAA5E..0x37EABAB:
                // landscape pause rect first; full-portrait pause rect, if present, overrides.
                // Portrait0x37EB21E..0x37EB2C2 uses PortraitUIBase._3DViewportRect.
                previousDisplay = SelectDisplayArea(mode, LandscapeDisplay != null ? (Vector2?)LandscapeDisplay.rect.size : null,
                    PortraitDisplay != null ? (Vector2?)PortraitDisplay.rect.size : null,
                    FullPortraitDisplay != null ? (Vector2?)FullPortraitDisplay.rect.size : null, previousDisplay);
                float top = 0;
                if (ContentsRoot != null)
                {
                    ContentsRoot.GetWorldCorners(corners);
                    // Native0x4A1D462/0x4A1D4B5 projects index1 (local top-left) even
                    // when an ancestor rotates/mirrors it. Never replace it with maxY/AABB.
                    top = UiCamera.WorldToViewportPoint(worldToUiWorld.MultiplyPoint3x4(corners[1])).y;
                }
                return new UiFrame(previousDisplay, GameCanvas != null, GameCanvas != null ? GameCanvas.rect.height : 0,
                    ContentsRoot != null, top);
            }
        }
        public static Vector2 SelectDisplayArea(DisplayMode mode, Vector2? landscape, Vector2? portrait, Vector2? fullPortrait, Vector2 previous)
        {
            if (mode == DisplayMode.None) return previous;
            if (mode == DisplayMode.Landscape)
            { if (landscape.HasValue) previous = landscape.Value; if (fullPortrait.HasValue) previous = fullPortrait.Value; return previous; }
            if (mode == DisplayMode.Portrait) return portrait ?? previous;
            throw new ArgumentOutOfRangeException(nameof(mode));
        }
        public static Evaluation Evaluate(LiveNativeQualityContext quality, Vector2Int normalSize, DisplayMode mode, UiFrame ui)
        {
            if (quality == null) throw new ArgumentNullException(nameof(quality));
            if (normalSize.x <= 0 || normalSize.y <= 0) throw new ArgumentOutOfRangeException(nameof(normalSize));
            if (mode == DisplayMode.None) return new Evaluation(default, 1, false);
            if (mode != DisplayMode.Landscape && mode != DisplayMode.Portrait) throw new ArgumentOutOfRangeException(nameof(mode));
            //0x4D37252/0x4D37260 maps actual live displayMode1/2 to lowRes direction6/8.
            var direction = mode == DisplayMode.Landscape ? LiveNativeFrameBuffer.DrawDirection.Landscape : LiveNativeFrameBuffer.DrawDirection.PortraitWithBack;
            return EvaluateDirection(quality, normalSize, direction, ui, quality.IsFullPortrait);
        }
        public static Evaluation EvaluateDirection(LiveNativeQualityContext quality, Vector2Int normalSize,
            LiveNativeFrameBuffer.DrawDirection direction, UiFrame ui, bool isPortraitFullScreen, float fixedWidthScale = 0)
        {
            if (quality == null) throw new ArgumentNullException(nameof(quality));
            if (normalSize.x <= 0 || normalSize.y <= 0 || (uint)direction > 10) throw new ArgumentOutOfRangeException(nameof(normalSize));
            Check(fixedWidthScale);
            Vector2Int twoD = quality.GetVirtualResolution(quality.LogicalScreenSize);
            Vector2Int threeD = quality.VirtualResolution3D;
            float x = 1, y = 1, offsetX = 0, offsetY = 0, fov = 1;
            if (direction == LiveNativeFrameBuffer.DrawDirection.Portrait || direction == LiveNativeFrameBuffer.DrawDirection.PortraitWithBack)
            {
                FitPortrait(threeD, twoD, ui, !quality.IsFullPortrait, out x, out y, out offsetX, out offsetY, out fov);
                // LowResolutionCameraFrameBuffer.UpdateDirection0x4A1D002..D02F overrides
                // the entire fit for full-portrait, after calling the shared helper.
                if (isPortraitFullScreen)
                { x = y = 1; offsetX = offsetY = 0; fov = threeD.y / (threeD.x * (16f / 9f)); }
            }
            // GallopFrameBuffer.CreateCommandBuffer0x49E1A74..1B93. Keep float order;
            // the0.421875 branch is explicit native binary32(0x3ED80000), not eyeballed.
            float screenScale = quality.IsLandscapeMode && !quality.IsFullPortrait ? .421875f
                : 1f / ((float)twoD.y / (normalSize.y * ((float)twoD.x / normalSize.x)));
            var parameters = new LiveNativeFrameBuffer.PresentationParameters(true, direction,
                LiveNativeFrameBuffer.PassForDirection(direction), twoD, fixedWidthScale, x, y, offsetX, offsetY, screenScale);
            return new Evaluation(parameters, fov);
        }
        public static void FitPortrait(Vector2Int threeD, Vector2Int twoD, UiFrame ui, bool forceWideVision,
            out float fixX, out float fixY, out float offsetX, out float offsetY, out float fovFactor)
        {
            if (threeD.x <= 0 || threeD.y <= 0 || twoD.x <= 0 || twoD.y <= 0) throw new ArgumentOutOfRangeException(nameof(threeD));
            // LowResolutionCameraUtil.SetupScaleForPortrait0x4A1D170. Defaults are real
            // stores0x4A1D240..D253; missing/too-small UI rects return these exact defaults.
            fixX = fixY = fovFactor = 1; offsetX = offsetY = 0;
            if (ui.DisplayArea.x < 1 || ui.DisplayArea.y < 1 || !ui.HasGameCanvas || !ui.HasContentsRoot) return;
            if (!(ui.GameCanvasHeight > 0)) throw new ArgumentException("A bound native game canvas must have a positive rect height.");
            float projected3DHeight = threeD.y * ui.DisplayArea.x / threeD.x;
            fixX = projected3DHeight / ui.DisplayArea.y;
            fixY = ui.GameCanvasHeight / ui.DisplayArea.y;
            float nativeWideWidth = twoD.y * 16f / 9f;
            offsetX = (nativeWideWidth - twoD.x) * .5f / nativeWideWidth;
            float aspect = (float)twoD.y / twoD.x;
            if (aspect > 16f / 9f)
            { offsetY = (1f - ui.ContentsTopViewportY) * fixY; return; }
            if (forceWideVision) return;
            fovFactor = (16f / 9f) / aspect;
            fixX /= fovFactor; fixY /= fovFactor;
            offsetY = (ui.DisplayArea.y - projected3DHeight) * .5f / ui.DisplayArea.y;
        }
        static void Check(float value)
        { if (float.IsNaN(value) || float.IsInfinity(value)) throw new ArgumentException("Nonfinite native UI fitting input."); }
    }
}
