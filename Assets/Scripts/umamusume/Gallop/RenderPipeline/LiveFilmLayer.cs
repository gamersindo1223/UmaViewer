using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    // ScreenOverlayRender.Render 0x4BC3AC0 + PostBlit_Rich color-vignette programs 129/134/139.
    // The three slots retain timeline order; movie and non-vignette modes stay on the legacy path.
    public static class LiveFilmLayer
    {
        public const int Count = 3;
        public static readonly PostFilmUpdateInfo[] Layers = new PostFilmUpdateInfo[Count];
        public static readonly bool[] Enabled = new bool[Count];

        private static readonly int Mode = Shader.PropertyToID("_FilmMode");
        private static readonly int Color = Shader.PropertyToID("_FilmColor");
        private static readonly int PowerDepth = Shader.PropertyToID("_FilmPowerDepth");
        private static readonly int Offset = Shader.PropertyToID("_FilmOffset");
        private static readonly int Option = Shader.PropertyToID("_FilmOption");
        private static readonly int Roll = Shader.PropertyToID("_FilmRoll");
        private static readonly int Scale = Shader.PropertyToID("_FilmScale");
        private static readonly int Inverse = Shader.PropertyToID("_FilmInverse");

        public static bool Supports(PostFilmUpdateInfo info)
        {
            return info.layerMode == LiveTimelineKeyPostFilmData.LayerMode.Color
                && (info.filmMode == PostFilmMode.VignetteLerp || info.filmMode == PostFilmMode.VignetteAdd
                    || info.filmMode == PostFilmMode.VignetteMul);
        }

        public static void Set(int index, PostFilmUpdateInfo info)
        {
            Layers[index] = info;
            // Native Parameter.IsValidity 0x4BBE9C0: vignette lerp/mul always valid; add needs positive power.
            Enabled[index] = Supports(info) && (info.filmMode != PostFilmMode.VignetteAdd || info.filmPower > 0f);
        }

        public static void Clear()
        {
            System.Array.Clear(Layers, 0, Layers.Length);
            System.Array.Clear(Enabled, 0, Enabled.Length);
        }

        public static void SetProperties(MaterialPropertyBlock properties, PostFilmUpdateInfo info, int width, int height)
        {
            float radians = info.RollAngle * Mathf.Deg2Rad;
            properties.SetFloat(Mode, (int)info.filmMode);
            properties.SetColor(Color, info.color0);
            // Render.Blit transforms DepthClip to max(1.5 - authoredClip, 0), not 1 - clip.
            properties.SetVector(PowerDepth, new Vector4(info.filmPower, info.depthPower, Mathf.Max(1.5f - info.DepthClip, 0f), 0f));
            properties.SetVector(Offset, new Vector4(info.filmOffsetParam.x, info.filmOffsetParam.y, 0f, 0f));
            properties.SetVector(Option, info.filmOptionParam);
            properties.SetVector(Roll, new Vector4(Mathf.Sin(radians), Mathf.Cos(radians), (float)width / height, 0f));
            // Native SetScale (0x4BBE8C0) stores reciprocal authored scale; do not infer one from zero.
            properties.SetVector(Scale, new Vector4(1f / info.FilmScale.x, 1f / info.FilmScale.y, 1f, 1f));
            properties.SetFloat(Inverse, info.inverseVignette ? 1f : 0f);
        }
    }
}
