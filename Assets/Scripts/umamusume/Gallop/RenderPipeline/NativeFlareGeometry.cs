using System;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    /// <summary>Pure October LensFlareManager kernels. Values below are native arithmetic, not content presets.</summary>
    public static class NativeFlareGeometry
    {
        // 0x5113459, literal RVA0x63BDBF8. Directional rays are NOT camera.farClipPlane long.
        public const float DirectionalRayDistance = 10000f;
        // 0x50CB4B3/0x50CB565, literal RVAs0x6150D4C/0x6150E80.
        public const float SizeUnit = 0.01f;
        public const float RotatedSizeFactor = 1.4f;
        public const int InstancesPerDraw = 300; // Initialize0x50CB178 and native instancing CB[900].

        // Native Initialize0x50CB048 field slot0x76C0428 =>FieldInfo0x33408910.
        // Independent key/value-prefix oracles pin field-array base0x33404CB0 (32-byte
        // stride), hence ordinal483/global180199, FE78C65211DD0B56A97024FB61111E686
        // EF1FE054AA132BA58E2891AC496F1EE. Metadata stores exactly these six int32s.
        // Receipt: flare-field-link-M6BeC4R4/prefix-oracle-proof.json (Nov11).
        public static readonly int[] Topology = { 0, 1, 2, 0, 2, 3 };

        public readonly struct Element
        {
            public readonly Vector3 Position;
            public readonly Vector2 Size;
            public readonly Vector4 UV;
            public readonly Color Color;
            public Element(Vector3 position, Vector2 size, Vector4 uv, Color color)
            { Position = position; Size = size; UV = uv; Color = color; }
        }

        // CalculateFlareGetUVCoords0x50CA6E0. In the mixed layout the first THREE lower
        // corners intentionally do not receive the half-texel inset. No modulo/clamp of index.
        public static void Atlas(LensFlareData.Layout layout, int imageIndex, Vector2 pixelOffset,
            out Vector2 uv0, out Vector2 uv1)
        {
            if (layout == LensFlareData.Layout.Large4Small)
            {
                if (imageIndex == 0) { uv0 = pixelOffset; uv1 = new Vector2(1, 0.5f) - pixelOffset; }
                else
                {
                    int x = (imageIndex - 1) & 1, y = (imageIndex - 1) >> 1;
                    uv0 = new Vector2(x * 0.5f, y * 0.25f + 0.5f) + pixelOffset;
                    uv1 = new Vector2((x + 1) * 0.5f, (y + 1) * 0.25f + 0.5f) - pixelOffset;
                }
            }
            else if (layout == LensFlareData.Layout.Large2MedialSmall)
            {
                switch (imageIndex)
                {
                    case 0: uv0 = Vector2.zero; uv1 = new Vector2(1, 0.5f) - pixelOffset; break;
                    case 1: uv0 = new Vector2(0, 0.5f); uv1 = new Vector2(0.5f, 0.75f) - pixelOffset; break;
                    case 2: uv0 = new Vector2(0, 0.75f); uv1 = new Vector2(0.5f, 1) - pixelOffset; break;
                    default:
                        int x = (imageIndex - 3) & 1, y = (imageIndex - 3) >> 1;
                        uv0 = new Vector2(x * 0.25f + 0.5f, y * 0.125f + 0.5f) + pixelOffset;
                        uv1 = new Vector2((x + 1) * 0.25f + 0.5f, (y + 1) * 0.125f + 0.5f) - pixelOffset;
                        break;
                }
            }
            else
            {
                int divisions = (int)layout - 1;
                if (divisions < 1 || divisions > 4) throw new ArgumentOutOfRangeException(nameof(layout));
                float unit = 1f / divisions;
                int x = imageIndex % divisions, y = imageIndex / divisions;
                uv0 = new Vector2(x * unit, y * unit) + pixelOffset;
                uv1 = new Vector2((x + 1) * unit, (y + 1) * unit) - pixelOffset;
            }
        }

        // MakeGeometry0x50CB250. It uses signed camera-space Z, raw visibility for Zoom,
        // LinearToGammaSpace(visibility) for the color fade, and componentwise saturation.
        public static Element Build(LensFlareData.Element source, LensFlareData.Layout layout,
            int textureWidth, int textureHeight, Matrix4x4 worldToCamera, Vector3 position,
            bool directional, float nearClip, float visibility, Color tint, bool useFog, float fogDensity)
        {
            if (textureWidth < 1 || textureHeight < 1) throw new ArgumentOutOfRangeException(nameof(textureWidth));
            Vector3 view = directional ? worldToCamera.MultiplyVector(-position * (nearClip * 2f))
                : worldToCamera.MultiplyPoint3x4(position);
            Vector2 radial = new Vector2(view.x, view.y).normalized; // Unity's native 1e-5 normalization threshold.
            if (useFog) visibility *= 1f - FogFactor(fogDensity, view.z);
            Atlas(layout, source.ImageIndex, new Vector2(0.5f / textureWidth, 0.5f / textureHeight), out var a, out var b);
            a.y = 1f - a.y; b.y = 1f - b.y;
            float size = (view.z * source.Size) * (source.Zoom ? visibility * SizeUnit : SizeUnit);
            Vector2 extent = source.Rotate ? radial * (size * RotatedSizeFactor) : new Vector2(size, size);
            float gamma = Mathf.LinearToGammaSpace(visibility); // 0x50CB584 calls0x5D3EC40; absent from old decomp.
            Color color = source.UseLightColor ? source.Color * tint : source.Color;
            if (!source.UseLightColor || source.Fade) color *= gamma;
            color = new Color(Mathf.Clamp01(color.r), Mathf.Clamp01(color.g), Mathf.Clamp01(color.b), Mathf.Clamp01(color.a));
            view.x += (0f - view.x) * source.Position;
            view.y += (0f - view.y) * source.Position; // chain positions deliberately extrapolate outside [0,1].
            return new Element(view, extent, new Vector4(a.x, a.y, b.x, b.y), color);
        }

        public static float FogFactor(float density, float distance)
            => 1f - Mathf.Exp(-((density * density) * distance) * distance); //0x50CA6B0, EXP not EXP2.

        public static float AdvanceVisibility(float previous, float deltaTime, float fadeSpeed, bool visible)
        {
            float step = deltaTime * fadeSpeed;
            return visible ? Mathf.Min(1f, previous + step) : Mathf.Max(0f, previous - step * 0.5f);
        }

        // UpdateJob.Execute0x51133B0: strict viewport edges and far bound; no near or positive-Z
        // gate. Raycast starts at the camera. Directional position is TransformDirection(back).
        public static bool Ray(Vector3 cameraPosition, float farClip, Vector3 flarePosition,
            Vector3 viewportPosition, bool directional, out Vector3 direction, out float distance)
        {
            direction = default; distance = 0;
            if ((!directional && !(viewportPosition.z < farClip)) || !(viewportPosition.x > 0f && viewportPosition.x < 1f)
                || !(viewportPosition.y > 0f && viewportPosition.y < 1f)) return false;
            if (directional) { direction = -flarePosition; distance = DirectionalRayDistance; }
            else
            {
                Vector3 delta = flarePosition - cameraPosition;
                distance = delta.magnitude;
                // Native divides without a zero guard. Reject the undefined ray rather than make one up.
                if (!(distance > 0f)) return false;
                direction = delta / distance;
            }
            return true;
        }

        // BgLensFlare357 VS programs2/3: SV_VertexID owns the corners, mesh positions are zero.
        public static Vector2 Corner(uint vertexId, Vector2 size)
        {
            switch (vertexId)
            {
                case 0: return -size;
                case 1: return new Vector2(size.y, -size.x);
                case 2: return size;
                default: return new Vector2(-size.y, size.x);
            }
        }
        public static Vector2 CornerUV(uint vertexId, Vector4 uv)
        {
            switch (vertexId)
            {
                case 0: return new Vector2(uv.z, uv.y);
                case 1: return new Vector2(uv.x, uv.y);
                case 2: return new Vector2(uv.x, uv.w);
                default: return new Vector2(uv.z, uv.w);
            }
        }
    }
}
