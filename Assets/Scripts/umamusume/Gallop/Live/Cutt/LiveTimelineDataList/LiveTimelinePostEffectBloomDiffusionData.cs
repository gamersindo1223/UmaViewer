using System;

namespace Gallop.Live.Cutt
{
    // Per-key DofDiffusionBloomOverlay (HDR bloom + diffusion) data — the worksheet's
    // `postEffectBloomDiffusionKeys` track (a key list directly on the sheet, like postFilmKeys).
    // Song 1083 keys this 23 times, so the live bloom is ANIMATED; UmaViewer drives
    // LiveBloomRenderFeature from it each frame (AlterUpdate_PostEffectBloomDiffusion). Field names
    // match the game's serialized layout so the .cutt deserializes into it. Values are authentic
    // (decoded) — no hardcoding. BloomBlendMode kept as int (BloomScreenBlendMode: 0=Screen,1=Add).
    //
    // Per-key ENABLE MASK (decoded from the game's
    // LiveTimelineKeyPostEffectBloomDiffusionData.cs, RVA 0x4A43FC0/0x48D4F90):
    //   ATTR_ENABLE_DIFFUSION = 0x10000  — bit 16 of `attribute` (base field @0x14)
    //   ATTR_ENABLE_BLOOM      = 0x20000  — bit 17
    // The game's DecideDrawType uses these to gate which sub-effect runs. The port's
    // AlterUpdate_PostEffectBloomDiffusion reads IsEnabledBloom/IsEnabledDiffusion and suppresses
    // the disabled layer (threshold→1.0/intensity→0 for bloom; diffThreshold→1.0/diffBlurSize→0
    // for diffusion). Provenance: decoded_windows/LiveTimeline/LiveTimelineKeyPostEffectBloomDiffusionData.cs:25-57.
    [Serializable]
    public class LiveTimelineKeyPostEffectBloomDiffusionData : LiveTimelineKeyWithInterpolate
    {
        public const int ATTR_ENABLE_DIFFUSION = 0x10000;
        public const int ATTR_ENABLE_BLOOM = 0x20000;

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

        public bool IsEnabledDiffusion => ((int)attribute & ATTR_ENABLE_DIFFUSION) != 0;
        public bool IsEnabledBloom => ((int)attribute & ATTR_ENABLE_BLOOM) != 0;
    }

    [Serializable]
    public class LiveTimelineKeyPostEffectBloomDiffusionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyPostEffectBloomDiffusionData>
    {
    }
}
