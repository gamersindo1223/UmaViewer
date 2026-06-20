using System;

namespace Gallop.Live.Cutt
{
    // Per-key DofDiffusionBloomOverlay (HDR bloom + diffusion) data — the worksheet's
    // `postEffectBloomDiffusionKeys` track (a key list directly on the sheet, like postFilmKeys).
    // Song 1083 keys this 23 times, so the live bloom is ANIMATED; UmaViewer drives
    // LiveBloomRenderFeature from it each frame (AlterUpdate_PostEffectBloomDiffusion). Field names
    // match the game's serialized layout so the .cutt deserializes into it. Values are authentic
    // (decoded) — no hardcoding. BloomBlendMode kept as int (BloomScreenBlendMode: 0=Screen,1=Add).
    [Serializable]
    public class LiveTimelineKeyPostEffectBloomDiffusionData : LiveTimelineKeyWithInterpolate
    {
        public float bloomDofWeight;
        public float threshold;
        public float intensity;
        public float BloomBlurSize;
        public int BloomBlendMode;
        public float diffusionBlurSize;
        public float diffusionBright;
        public float diffusionThreshold;
        public float diffusionSaturation;
        public float diffusionContrast;
    }

    [Serializable]
    public class LiveTimelineKeyPostEffectBloomDiffusionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyPostEffectBloomDiffusionData>
    {
    }
}
