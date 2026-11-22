using System;
using UnityEngine;

namespace Gallop.Live
{
    // Host-to-native coordinate transport only. UI layout/fitting remains in the decoded
    // presentation owner; the host supplies its real safe-area and camera output rectangle.
    public static class LivePresentationSafeArea
    {
        public static Rect ToLogical(Rect safeAreaPixels, Rect outputPixels, Vector2Int logicalSize)
        {
            if (logicalSize.x <= 0 || logicalSize.y <= 0 || !Valid(safeAreaPixels) || !Valid(outputPixels))
                throw new ArgumentException("Native presentation requires positive finite output/safe-area rectangles and logical size.");
            float x0 = Mathf.Max(safeAreaPixels.xMin, outputPixels.xMin), y0 = Mathf.Max(safeAreaPixels.yMin, outputPixels.yMin);
            float x1 = Mathf.Min(safeAreaPixels.xMax, outputPixels.xMax), y1 = Mathf.Min(safeAreaPixels.yMax, outputPixels.yMax);
            if (!(x1 > x0 && y1 > y0)) throw new InvalidOperationException("The native UI output does not intersect the host safe area.");
            return Rect.MinMaxRect((x0 - outputPixels.xMin) * logicalSize.x / outputPixels.width,
                (y0 - outputPixels.yMin) * logicalSize.y / outputPixels.height,
                (x1 - outputPixels.xMin) * logicalSize.x / outputPixels.width,
                (y1 - outputPixels.yMin) * logicalSize.y / outputPixels.height);
        }
        private static bool Valid(Rect value) => Finite(value.x) && Finite(value.y) && Finite(value.width) && Finite(value.height)
            && Finite(value.xMax) && Finite(value.yMax) && value.width > 0 && value.height > 0;
        private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
