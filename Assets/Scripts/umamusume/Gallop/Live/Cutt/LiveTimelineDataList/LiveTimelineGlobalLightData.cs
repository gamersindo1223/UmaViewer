using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    [Serializable]
    public class LiveTimelineKeyGlobalLightData : LiveTimelineKeyWithInterpolate
    {
        // Static field
        public static readonly Color DefaultRimColor;

        // Public fields
        public Vector3 lightDir;
        public Color rimColor;
        public float rimStep;
        public float rimFeather;
        public float rimSpecRate;
        public float globalRimShadowRate;
        public bool cameraFollow;
        public float RimHorizonOffset;
        public float RimVerticalOffset;
        public float RimHorizonOffset2;
        public float RimVerticalOffset2;
        public Color rimColor2;
        public float rimStep2;
        public float rimFeather2;
        public float rimSpecRate2;
        public float globalRimShadowRate2;
        public LiveCharaPositionFlag flags;
        public string BlinkLightName;
        public int BlinkLightNameHash;
        public int BlinkLightContainerIndex;
        public LiveTimelineKeyLoopType loopType;
        public int loopCount;
        public int loopExecutedCount;
        public int loopIntervalFrame;
        public bool isPasteLoopUnit;
        public bool isChangeLoopInterpolate;

        public bool IsSyncBlinkLightToRimColor => ((int)attribute & 0x10000) != 0;
        public bool IsSyncBlinkLightToRimColor2 => ((int)attribute & 0x20000) != 0;

        // AlterUpdate_GlobalLight 0x49DE560: sample once, keep each authored alpha.
        // A synced destination holds the current color until that key takes over.
        internal void EvaluateRims(LiveBgColor2Evaluator.BlinkColorLookup lookup,
            LiveTimelineKeyGlobalLightData next, float ratio, out Color first, out Color second)
        {
            first = rimColor;
            second = rimColor2;
            if ((IsSyncBlinkLightToRimColor || IsSyncBlinkLightToRimColor2) && lookup != null &&
                lookup(BlinkLightNameHash, BlinkLightContainerIndex, out var rgb))
            {
                if (IsSyncBlinkLightToRimColor) first = new Color(rgb.r, rgb.g, rgb.b, first.a);
                if (IsSyncBlinkLightToRimColor2) second = new Color(rgb.r, rgb.g, rgb.b, second.a);
            }
            if (next == null || next.interpolateType == LiveCameraInterpolateType.None) return;
            if (!next.IsSyncBlinkLightToRimColor) first = Color.LerpUnclamped(first, next.rimColor, ratio);
            if (!next.IsSyncBlinkLightToRimColor2) second = Color.LerpUnclamped(second, next.rimColor2, ratio);
        }
    }

    [Serializable]
    public class LiveTimelineKeyGlobalLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyGlobalLightData>
    {

    }

    [Serializable]
    public class LiveTimelineGlobalLightData : ILiveTimelineGroupDataWithName
    {
        private const string default_name = "GlobalLight";
        public LiveTimelineKeyGlobalLightDataList keys;
    }
}
