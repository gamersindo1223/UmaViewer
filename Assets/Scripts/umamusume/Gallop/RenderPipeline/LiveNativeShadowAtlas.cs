using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    /// <summary>Deterministic native additional-shadow atlas planner, no engine/global state.</summary>
    public sealed class LiveNativeShadowAtlas
    {
        public readonly struct LightRequest
        {
            public readonly int VisibleIndex, Resolution;
            public readonly bool Soft, Point;
            public readonly float CameraDistanceSquared;
            public LightRequest(int visibleIndex, int resolution, bool soft, bool point, float cameraDistanceSquared)
            { VisibleIndex = visibleIndex; Resolution = resolution; Soft = soft; Point = point; CameraDistanceSquared = cameraDistanceSquared; }
        }
        public sealed class Slice
        {
            public int VisibleIndex { get; internal set; }
            public int Face { get; internal set; }
            public int RequestedResolution { get; internal set; }
            public bool Soft { get; internal set; }
            public bool Point { get; internal set; }
            public float CameraDistanceSquared { get; internal set; }
            public RectInt Rect { get; internal set; }
        }
        readonly List<Slice> slices;
        readonly Dictionary<int, int> first = new Dictionary<int, int>();
        public IReadOnlyList<Slice> Slices => slices;
        public int Width { get; }
        public int Height { get; }
        public int Scale { get; }
        public int RemovedSlices { get; }
        public bool Fits { get; }
        public bool TryGet(int visibleIndex, int face, out Slice slice)
        {
            slice = null;
            if (!first.TryGetValue(visibleIndex, out int index)) return false;
            index += face;
            if (index < 0 || index >= slices.Count || slices[index].VisibleIndex != visibleIndex || slices[index].Face != face) return false;
            slice = slices[index]; return slice.Rect.width > 0;
        }
        LiveNativeShadowAtlas(List<Slice> values, int width, int height, int scale, int removed, bool fits)
        {
            slices = values; Width = width; Height = height; Scale = scale; RemovedSlices = removed; Fits = fits;
            for (int i = slices.Count - 1; i >= 0; i--) first[slices[i].VisibleIndex] = i;
        }
        static int Compare(Slice a, Slice b)
        {
            // Gallop0x50F90A0, independently cross-checked with native _work body:
            // resolution DESC, hard before soft, spot before point, nearest first,
            // then visibleLightIndex and cube face ascending. Stable insertion sort.
            int v = b.RequestedResolution.CompareTo(a.RequestedResolution); if (v != 0) return v;
            v = a.Soft.CompareTo(b.Soft); if (v != 0) return v;
            v = a.Point.CompareTo(b.Point); if (v != 0) return v;
            v = a.CameraDistanceSquared.CompareTo(b.CameraDistanceSquared); if (v != 0) return v;
            v = a.VisibleIndex.CompareTo(b.VisibleIndex); return v != 0 ? v : a.Face.CompareTo(b.Face);
        }
        static int Estimate(List<Slice> list, int count, int width)
        {
            long pixels = 0;
            for (int i = 0; i < count; i++) pixels += (long)list[i].RequestedResolution * list[i].RequestedResolution;
            long atlas = (long)width * width; int scale = 1;
            while (pixels > atlas * scale * scale) scale = checked(scale * 2);
            return scale;
        }
        public static LiveNativeShadowAtlas Build(IReadOnlyList<LightRequest> requests, int atlasWidth, int maxVisibleAdditionalLights)
        {
            if (requests == null) throw new ArgumentNullException(nameof(requests));
            if (atlasWidth <= 0 || (atlasWidth & (atlasWidth - 1)) != 0) throw new ArgumentOutOfRangeException(nameof(atlasWidth));
            var list = new List<Slice>(); var identities = new HashSet<int>();
            for (int i = 0; i < requests.Count; i++)
            {
                var request = requests[i];
                if (request.VisibleIndex < 0 || !identities.Add(request.VisibleIndex) || request.Resolution <= 0
                    || (request.Resolution & (request.Resolution - 1)) != 0 || !LiveNativeShadowMath.Finite(request.CameraDistanceSquared))
                    throw new ArgumentException("Invalid or duplicate native shadow request.");
                for (int face = 0; face < (request.Point ? 6 : 1); face++)
                    list.Add(new Slice { VisibleIndex = request.VisibleIndex, Face = face, RequestedResolution = request.Resolution,
                        Soft = request.Soft, Point = request.Point, CameraDistanceSquared = request.CameraDistanceSquared });
            }
            for (int i = 1; i < list.Count; i++)
            {
                Slice value = list[i]; int j = i - 1;
                while (j >= 0 && Compare(value, list[j]) < 0) { list[j + 1] = list[j]; j--; }
                list[j + 1] = value;
            }
            int original = list.Count;
            int admitted = Math.Min(list.Count, LiveNativeShadowMath.SliceCapacity(maxVisibleAdditionalLights));
            int factor = 1;
            // Native Setup0x50FB019: remove smallest-priority whole punctual light when
            // even its minimum hard8/soft16 square will not fit at the estimated scale.
            while (admitted > 0)
            {
                factor = Estimate(list, admitted, atlasWidth);
                Slice last = list[admitted - 1];
                if (last.RequestedResolution >= factor * LiveNativeShadowMath.MinimumResolution(last.Soft)) break;
                admitted -= last.Point ? 6 : 1;
            }
            // A capacity boundary may cut into a point light. Never present a partially
            // admitted cube as six complete source faces; native draw's capacity gate
            // rejects it as a whole. Retain the same accepted complete-prefix result.
            if (admitted > 0 && admitted < list.Count && list[admitted - 1].VisibleIndex == list[admitted].VisibleIndex)
                while (admitted > 0 && list[admitted - 1].VisibleIndex == list[admitted].VisibleIndex) admitted--;
            if (admitted < 0) admitted = 0;
            list.RemoveRange(admitted, list.Count - admitted);
            if (list.Count == 0) return new LiveNativeShadowAtlas(list, 0, 0, factor, original, true);
            bool fits = false, belowMinimum = false;
            var unused = new List<RectInt>();
            while (!fits && !belowMinimum)
            {
                unused.Clear(); unused.Add(new RectInt(0, 0, atlasWidth, atlasWidth)); fits = true;
                for (int index = 0; index < list.Count; index++)
                {
                    int resolution = list[index].RequestedResolution / factor;
                    if (resolution < LiveNativeShadowMath.MinimumResolution(list[index].Soft)) { belowMinimum = true; fits = false; break; }
                    bool placed = false;
                    for (int areaIndex = 0; areaIndex < unused.Count; areaIndex++)
                    {
                        RectInt area = unused[areaIndex];
                        if (area.width < resolution) continue;
                        list[index].Rect = new RectInt(area.x, area.y, resolution, resolution); unused.RemoveAt(areaIndex);
                        int x = area.x, y = area.y, added = 0, remaining = list.Count - index - 1;
                        while (added < remaining)
                        {
                            x += resolution;
                            if (x + resolution > area.xMax) { x = area.x; y += resolution; if (y + resolution > area.yMax) break; }
                            unused.Insert(areaIndex + added, new RectInt(x, y, resolution, resolution)); added++;
                        }
                        placed = true; break;
                    }
                    if (!placed) { fits = false; break; }
                }
                if (!fits && !belowMinimum) factor = checked(factor * 2);
            }
            // Native finally shrinks to POT occupied extents0x50FBF67/0x50FBF76.
            int width = 0, height = 0;
            foreach (var slice in list) { width = Math.Max(width, slice.Rect.xMax); height = Math.Max(height, slice.Rect.yMax); }
            return new LiveNativeShadowAtlas(list, Mathf.NextPowerOfTwo(width), Mathf.NextPowerOfTwo(height), factor, original - admitted, fits);
        }
    }
}
