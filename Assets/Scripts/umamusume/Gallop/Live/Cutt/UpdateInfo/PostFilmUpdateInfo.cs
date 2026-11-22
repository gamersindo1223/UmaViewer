using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-frame post-film (screen colour grade / vignette) state pushed from the timeline.
    // Faithful subset of struct PostFilmUpdateInfo (dump.cs:966039; LIGHTING_PORT_BODIES.md §D1).
    // Director maps this onto the live URP Volume (ColorAdjustments + Vignette).
    public struct PostFilmUpdateInfo
    {
        public PostFilmMode filmMode;
        public PostColorType colorType;
        public float filmPower;
        public Vector2 filmOffsetParam;
        public Vector4 filmOptionParam;
        public Color color0;
        public Color color1;
        public Color color2;
        public Color color3;
        public float depthPower;
        public float DepthClip;
        public float RollAngle;
        public Vector2 FilmScale;
        public bool inverseVignette;
        public LiveTimelineKeyPostFilmData.LayerMode layerMode;
        public LiveTimelineKeyPostFilmData.ColorBlend colorBlend;
        public float colorBlendFactor;
        public int movieResId, movieFrameOffset;
        public float movieTime;
        public bool movieReverse;
    }

    public delegate void PostFilmUpdateInfoDelegate(ref PostFilmUpdateInfo updateInfo);
}
