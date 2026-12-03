using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    // Extracted reusable kernel; cut-in owner/state untouched. October UpdateTextureParameter
    // 0x5102F90 matches old 0x4B8E700 for simple rows, adds blend/depth/Z rows explicitly.
    public sealed class LiveNativeColorCurves : IDisposable
    {
        public const int Width = 256, Height = 4;
        private sealed class Set
        {
            public Texture2D Rgb, Depth, Z;
            public readonly Color32[] RgbPixels = new Color32[Width * Height];
            public readonly Color32[] DepthPixels = new Color32[Width * Height];
            public readonly Color32[] ZPixels = new Color32[Width];
            // Last LUT source that was actually written; the evaluator republishes the same
            // curves every camera frame, so an exact content check avoids rebuilding the LUT.
            public LivePostColorCorrection Last;
            public bool HasLast;
        }
        private readonly Dictionary<string, Set> _sets = new Dictionary<string, Set>();
        public static LivePostColorCorrection NativeDefault()
        {
            // Parameter.Default0x51123E0: distinct identity curve objects, mask=None/power=0.
            return new LivePostColorCorrection
            {
                Red = AnimationCurve.Linear(0, 0, 1, 1), Green = AnimationCurve.Linear(0, 0, 1, 1), Blue = AnimationCurve.Linear(0, 0, 1, 1),
                BlendRed = AnimationCurve.Linear(0, 0, 1, 1), BlendGreen = AnimationCurve.Linear(0, 0, 1, 1), BlendBlue = AnimationCurve.Linear(0, 0, 1, 1),
                DepthRed = AnimationCurve.Linear(0, 0, 1, 1), DepthGreen = AnimationCurve.Linear(0, 0, 1, 1), DepthBlue = AnimationCurve.Linear(0, 0, 1, 1),
                ZCurve = AnimationCurve.Linear(0, 0, 1, 1), Saturation = 1, MaskScale = Vector2.one,
                FromColor = Color.white, ToColor = Color.white
            };
        }
        public static void WritePixels(LivePostColorCorrection value, Color32[] rgb, Color32[] depth, Color32[] z)
        {
            if (rgb == null || rgb.Length != Width * Height || depth == null || depth.Length != Width * Height || z == null || z.Length != Width)
                throw new ArgumentException("Native RGB/depth LUTs are 256x4 and the Z LUT is 256x1.");
            if (value.Red == null || value.Green == null || value.Blue == null) throw new ArgumentException("RGB curves are authored inputs.");
            if (value.BlendRate > 0 && (value.BlendRed == null || value.BlendGreen == null || value.BlendBlue == null)) throw new ArgumentException("Blend RGB curves are missing.");
            if (value.Mode == 1 && (value.DepthRed == null || value.DepthGreen == null || value.DepthBlue == null || value.ZCurve == null)) throw new ArgumentException("Advanced color correction requires depth and Z curves.");
            for (int i = 0; i < Width; i++)
            {
                // CVTTSS2SI after clamp*255; sample i/256, NOT i/255. Clamp BOTH curve
                // evaluations before the clamped lerp (0x5103037..0x51031B7).
                float t = i * .00390625f;
                rgb[i] = Pixel(Curve(value.Red, value.BlendRed, value.BlendRate, t));
                rgb[i + Width] = Pixel(Curve(value.Green, value.BlendGreen, value.BlendRate, t));
                rgb[i + Width * 2] = Pixel(Curve(value.Blue, value.BlendBlue, value.BlendRate, t));
                if (value.Mode == 1)
                {
                    depth[i] = Pixel(Mathf.Clamp01(value.DepthRed.Evaluate(t)));
                    depth[i + Width] = Pixel(Mathf.Clamp01(value.DepthGreen.Evaluate(t)));
                    depth[i + Width * 2] = Pixel(Mathf.Clamp01(value.DepthBlue.Evaluate(t)));
                    z[i] = Pixel(Mathf.Clamp01(value.ZCurve.Evaluate(t)));
                }
            }
            Array.Clear(rgb, Width * 3, Width); Array.Clear(depth, Width * 3, Width);
        }
        private static float Curve(AnimationCurve a, AnimationCurve b, float blend, float time)
        {
            float first = Mathf.Clamp01(a.Evaluate(time));
            return blend > 0 ? Mathf.Lerp(first, Mathf.Clamp01(b.Evaluate(time)), blend) : first;
        }
        private static Color32 Pixel(float v) { byte b = (byte)(v * 255f); return new Color32(b, b, b, 255); }
        private static Texture2D Make(string name, int height) => new Texture2D(Width, height, TextureFormat.ARGB32, false, true)
        { name = name, hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        public void Update(LivePostColorCorrection value, string name)
        {
            if (!_sets.TryGetValue(name, out var set))
            {
                set = new Set { Rgb = Make(name + " RGB", Height), Depth = Make(name + " depth RGB", Height), Z = Make(name + " Z", 1) };
                _sets.Add(name, set);
            }
            // Only the authored LUT inputs matter here; uniforms such as Saturation/MaskPower are
            // bound separately and do not change the generated pixels.
            if (set.HasLast && CanSkip(ref set.Last, ref value)) return;
            WritePixels(value, set.RgbPixels, set.DepthPixels, set.ZPixels);
            set.Rgb.SetPixels32(set.RgbPixels); set.Rgb.Apply(false, false);
            if (value.Mode == 1) { set.Depth.SetPixels32(set.DepthPixels); set.Depth.Apply(false, false); set.Z.SetPixels32(set.ZPixels); set.Z.Apply(false, false); }
            set.Last = value;
            set.HasLast = true;
        }
        private static bool CanSkip(ref LivePostColorCorrection last, ref LivePostColorCorrection value)
        {
            // Missing authored curves must still reach WritePixels and throw as before.
            if (value.Red == null || value.Green == null || value.Blue == null) return false;
            if (value.BlendRate > 0 && (value.BlendRed == null || value.BlendGreen == null || value.BlendBlue == null)) return false;
            if (value.Mode == 1 && (value.DepthRed == null || value.DepthGreen == null || value.DepthBlue == null || value.ZCurve == null)) return false;
            return last.Mode == value.Mode && last.BlendRate == value.BlendRate
                && SameCurve(last.Red, value.Red) && SameCurve(last.Green, value.Green) && SameCurve(last.Blue, value.Blue)
                && SameCurve(last.BlendRed, value.BlendRed) && SameCurve(last.BlendGreen, value.BlendGreen) && SameCurve(last.BlendBlue, value.BlendBlue)
                && (value.Mode != 1 || (SameCurve(last.DepthRed, value.DepthRed) && SameCurve(last.DepthGreen, value.DepthGreen)
                    && SameCurve(last.DepthBlue, value.DepthBlue) && SameCurve(last.ZCurve, value.ZCurve)));
        }
        // AnimationCurve.keys copies the array; length + the indexer read the same keys allocation-free.
        private static bool SameCurve(AnimationCurve a, AnimationCurve b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a == null || b == null) return false;
            int count = a.length;
            if (count != b.length) return false;
            for (int i = 0; i < count; i++)
            {
                Keyframe left = a[i], right = b[i];
                if (left.time != right.time || left.value != right.value
                    || left.inTangent != right.inTangent || left.outTangent != right.outTangent
                    || left.inWeight != right.inWeight || left.outWeight != right.outWeight
                    || left.weightedMode != right.weightedMode) return false;
            }
            return true;
        }
        public void Bind(MaterialPropertyBlock properties, string name)
        {
            var set = _sets[name];
            LiveNativePostParameters.Texture(properties, "_RgbTex", new LivePostTarget(set.Rgb), false);
            LiveNativePostParameters.Texture(properties, "_RgbDepthTex", new LivePostTarget(set.Depth), false);
            LiveNativePostParameters.Texture(properties, "_ZCurve", new LivePostTarget(set.Z), false);
        }
        public void Dispose()
        {
            foreach (var set in _sets.Values) { CoreUtils.Destroy(set.Rgb); CoreUtils.Destroy(set.Depth); CoreUtils.Destroy(set.Z); }
            _sets.Clear();
        }
    }
}
