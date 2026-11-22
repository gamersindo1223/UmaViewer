using System;
using Gallop.CutIn.Cutt;
using Gallop.Live.Cutt;
using UnityEngine;

// Cut-ins use ScreenOverlay.Overlay.PostFilmMode, NOT the shorter live timeline enum.
// _dump_oct/artifacts/dump.cs:1199004-1199017; FlushOverlay 0x482CBB0 copies it unchanged.
public enum GachaPostFilmMode
{
    None = 0, Lerp = 1, Add = 2, Mul = 3, VignetteLerp = 4, VignetteAdd = 5,
    VignetteMul = 6, Monochrome = 7, ScreenBlend = 8, VignetteScreenBlend = 9
}

/// <summary>Camera-local cut-in state. No live renderer statics or content-specific defaults.</summary>
public sealed class GachaPostProcessingState
{
    // ApplyFilm 0x481F6C0 uploads two mandatory slots and an optional third, in order.
    public const int FilmLayerCount = 3;
    // ColorCorrectionPass.UpdateTextureParameter 0x4B8E700 / SetupInstance 0x4B8DF60.
    public const int CurveWidth = 256;
    public const int CurveHeight = 4;

    private readonly PostFilmUpdateInfo[] _films = new PostFilmUpdateInfo[FilmLayerCount];
    public ColorCorrectionSample ColorCorrection { get; private set; }
    public PostFilmUpdateInfo GetFilm(int index) => _films[index];
    public void SetFilm(int index, PostFilmUpdateInfo film) => _films[index] = film;

    public bool HasFilm
    {
        get
        {
            foreach (var film in _films)
                if (SupportsFilm(film) && GachaPresentation.IsFilmActive(film)) return true;
            return false;
        }
    }

    public bool HasColorCorrection => ColorCorrection.Enabled && ColorCorrection.IsSupported;
    public bool HasWork => HasFilm || HasColorCorrection;

    public void Reset()
    {
        Array.Clear(_films, 0, _films.Length);
        ColorCorrection = default;
    }

    public static bool SupportsFilm(PostFilmUpdateInfo film)
    {
        if (film.layerMode != LiveTimelineKeyPostFilmData.LayerMode.Color) return false;
        switch ((GachaPostFilmMode)film.filmMode)
        {
            case GachaPostFilmMode.Lerp:
            case GachaPostFilmMode.Add:
                // Native inverse passes contain only vignette variants (PostBlit pass 2/4).
                // The active cut-ins use false here; do not invent a keyword fallback for true.
                return !film.inverseVignette;
            case GachaPostFilmMode.VignetteLerp:
            case GachaPostFilmMode.VignetteAdd:
            case GachaPostFilmMode.VignetteMul:
            case GachaPostFilmMode.VignetteScreenBlend:
                return true;
            default:
                return false; // Movie, monochrome, multiply and non-vignette screen are not claimed.
        }
    }

    public readonly struct ColorCorrectionSample
    {
        public readonly bool Enabled;
        public readonly float Saturation;
        public readonly AnimationCurve Red, Green, Blue;
        public readonly uint IgnoreCharacterFlags;
        public readonly bool IgnoreDraw, DrawDepthForIgnoreCharacterLayer;
        public bool HasAuthoredCurves => Red != null && Green != null && Blue != null;
        public bool HasExclusions => IgnoreCharacterFlags != 0 || IgnoreDraw || DrawDepthForIgnoreCharacterLayer;
        public bool IsSupported => HasAuthoredCurves && !HasExclusions;

        public ColorCorrectionSample(bool enabled, float saturation, AnimationCurve red, AnimationCurve green,
            AnimationCurve blue, uint ignoreCharacterFlags = 0, bool ignoreDraw = false, bool drawDepth = false)
        {
            Enabled = enabled; Saturation = saturation; Red = red; Green = green; Blue = blue;
            IgnoreCharacterFlags = ignoreCharacterFlags; IgnoreDraw = ignoreDraw;
            DrawDepthForIgnoreCharacterLayer = drawDepth;
        }

        public ColorCorrectionSample Disabled() => new ColorCorrectionSample(false, Saturation, Red, Green, Blue,
            IgnoreCharacterFlags, IgnoreDraw, DrawDepthForIgnoreCharacterLayer);
    }

    public static ColorCorrectionSample SampleColorCorrection(TimelineKeyPostEffectData current,
        TimelineKeyPostEffectData next, float ratio)
    {
        if (current == null) throw new ArgumentNullException(nameof(current));
        // ApplyColorCorrection 0x481D270: current enable + current RGB curve references;
        // ONLY saturation interpolates, unclamped. Caller supplies destination _params[0]'s ratio.
        return new ColorCorrectionSample(current._colorCorrectionEnable,
            current._colorCorrectionEnable && next != null
                ? Mathf.LerpUnclamped(current._colorCorrectionSaturation, next._colorCorrectionSaturation, ratio)
                : current._colorCorrectionSaturation,
            current._colorCorrectionRedChannel, current._colorCorrectionGreenChannel, current._colorCorrectionBlueChannel,
            current.ColorCorrectionIgnoreCharacterFlags, current.IsColorCorrectionIgnoreDraw,
            current.DrawDepthForIgnoreCharacterLayer);
    }

    public void SetColorCorrection(ColorCorrectionSample sample)
    {
        // 0x481D270 returns after enable=false; inactive values are retained.
        ColorCorrection = sample.Enabled ? sample : ColorCorrection.Disabled();
    }

    public static void WriteCurvePixels(ColorCorrectionSample sample, Color32[] pixels)
    {
        if (!sample.HasAuthoredCurves)
            throw new ArgumentException("Cut-in color correction requires all three authored RGB curves.", nameof(sample));
        if (pixels == null || pixels.Length != CurveWidth * CurveHeight)
            throw new ArgumentException("Native RGB lookup is 256 by 4.", nameof(pixels));
        for (int i = 0; i < CurveWidth; i++)
        {
            // Machine code 0x4B8E754/0x4B8E784-0x4B8E7A2: i * 0.00390625, NOT i / 255.
            // 0x4B8E92B-0x4B8E9CA uses CVTTSS2SI after clamp01 * 255 (truncate, do not round).
            float t = (float)i / CurveWidth;
            byte r = (byte)(Mathf.Clamp01(sample.Red.Evaluate(t)) * 255f);
            byte g = (byte)(Mathf.Clamp01(sample.Green.Evaluate(t)) * 255f);
            byte b = (byte)(Mathf.Clamp01(sample.Blue.Evaluate(t)) * 255f);
            pixels[i] = new Color32(r, r, r, 255);
            pixels[i + CurveWidth] = new Color32(g, g, g, 255);
            pixels[i + CurveWidth * 2] = new Color32(b, b, b, 255);
        }
        // Native allocates 1024 zeroed Color32s and only writes the first three rows.
        Array.Clear(pixels, CurveWidth * 3, CurveWidth);
    }

    public static Texture2D CreateCurveTexture()
    {
        // SetupInstance 0x4B8DF60 -> Texture2D.ctor 0x5850C10(256,4,5,false,true), wrapMode=1.
        // TextureFormat 5 is ARGB32. Linear, no mips; bilinear is the native Texture2D default.
        return new Texture2D(CurveWidth, CurveHeight, TextureFormat.ARGB32, false, true)
        {
            name = "Gacha authored RGB curves", hideFlags = HideFlags.HideAndDontSave,
            wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
        };
    }

    public static void SetFilmProperties(MaterialPropertyBlock properties, PostFilmUpdateInfo film, int width, int height)
    {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        float radians = film.RollAngle * Mathf.Deg2Rad;
        properties.SetFloat("_GachaFilmMode", (int)film.filmMode);
        properties.SetColor("_GachaFilmColor0", film.color0);
        properties.SetColor("_GachaFilmColor1", film.color1);
        properties.SetColor("_GachaFilmColor2", film.color2);
        properties.SetColor("_GachaFilmColor3", film.color3);
        // Render.Blit 0x4BC3AC0, clip transform 0x4BC3BEF-0x4BC3C39.
        properties.SetVector("_GachaFilmPowerDepth", new Vector4(film.filmPower, film.depthPower,
            Mathf.Max(1.5f - film.DepthClip, 0f), 0f));
        properties.SetVector("_GachaFilmOffset", new Vector4(film.filmOffsetParam.x, film.filmOffsetParam.y, 0f, 0f));
        properties.SetVector("_GachaFilmOption", film.filmOptionParam);
        properties.SetVector("_GachaFilmRoll", new Vector4(Mathf.Sin(radians), Mathf.Cos(radians), (float)width / height, 0f));
        // SetScale 0x4BBE8C0; authored zero remains a reciprocal infinity, never an invented unit scale.
        properties.SetVector("_GachaFilmScale", new Vector4(1f / film.FilmScale.x, 1f / film.FilmScale.y, 1f, 1f));
        properties.SetFloat("_GachaFilmInverse", film.inverseVignette ? 1f : 0f);
    }
}
