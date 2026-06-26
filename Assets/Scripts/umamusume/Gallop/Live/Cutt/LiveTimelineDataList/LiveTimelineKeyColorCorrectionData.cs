using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Decoded Common.ColorCorrectionMode: 0 = normal (RGB tone LUT), 1 = depth (adds depth-curve LUT). 1083 uses 0.
    public enum ColorCorrectionMode { Normal = 0, Depth = 1 }

    // Per-key ColorCorrection data (decoded LiveTimelineKeyColorCorrectionData, channel 67, TypeDefIndex 26572).
    // A per-channel RGB tone-curve LUT post-effect: the game bakes redCurve/greenCurve/blueCurve into a 256-wide LUT
    // (Gallop.ImageEffect.ColorCorrectionParam → ColorCorrectionPass) and blends it onto the scene by blendCurve, with
    // a saturation. Song 1083: 1 group "Color Correction", 3 keys — f0 enable=0, **f6330 enable=1** (~6 frames inside
    // the daruma gag) with redCurve/greenCurve/blueCurve = (0,1)(1,0) (INVERT) + blendCurve (0,0)(1,1) → a brief
    // full-screen INVERT/darken flash, then f6336 enable=0. UmaViewer drives URP's built-in ColorCurves override
    // (which IS per-channel tone curves) from this channel — the DOF-uses-URP-Bokeh precedent — so no custom feature.
    // Field names mirror the decoded class so the .cutt deserializes by name. depth* / selective / keyColor are kept
    // for deserialization fidelity but unused for 1083 (mode=0, selective=false). targetColor unused (selective only).
    [Serializable]
    public class LiveTimelineKeyColorCorrectionData : LiveTimelineKey
    {
        public bool enable;
        public float saturation = 1f;
        public ColorCorrectionMode mode;
        public AnimationCurve redCurve;
        public AnimationCurve greenCurve;
        public AnimationCurve blueCurve;
        public AnimationCurve depthRedCurve;
        public AnimationCurve depthGreenCurve;
        public AnimationCurve depthBlueCurve;
        public AnimationCurve blendCurve;
        public bool selective;
        public Color keyColor = Color.white;
        public Color targetColor = Color.white;
    }

    [Serializable]
    public class LiveTimelineKeyColorCorrectionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyColorCorrectionData>
    {
    }

    // Named timeline-group container (decoded LiveTimelineColorCorrectionData). 1083 group label "Color Correction".
    [Serializable]
    public class LiveTimelineColorCorrectionData : ILiveTimelineGroupDataWithName
    {
        private const string DEFAULT_NAME = "Color Correction";
        public LiveTimelineKeyColorCorrectionDataList keys;
    }

    // Per-frame state pushed from AlterUpdate_ColorCorrection into Director.ApplyColorCorrection (mirrors the decoded
    // ColorCorrectionUpdateInfo). blend = blendCurve.Evaluate(progress-in-key) — the per-frame strength of the effect.
    public struct ColorCorrectionUpdateInfo
    {
        public bool enable;
        public float saturation;
        public float blend;           // 0..1 blend strength (from blendCurve)
        public AnimationCurve redCurve;
        public AnimationCurve greenCurve;
        public AnimationCurve blueCurve;
    }

    public delegate void ColorCorrectionUpdateInfoDelegate(ref ColorCorrectionUpdateInfo info);
}
