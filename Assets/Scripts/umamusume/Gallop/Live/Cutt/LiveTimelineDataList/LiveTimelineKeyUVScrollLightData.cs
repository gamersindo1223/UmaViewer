using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // Per-key UVScrollLight data (LiveTimelineKeyDataType.UVScrollLight = 46 — verified
    // LiveTimelineDefine.cs; the decoded "47" comment is the Windows TypeDefIndex, not the dataType).
    // Drives a scrolling-UV additive stage-light pass (shader Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask,
    // material mtl_env_live10129_uv_light000 — the 4 truss neon pillars + neon floor shapes). Shader
    // property names confirmed IN-ENGINE on the live material: _MulColor0/_MulColor1/_ColorPower/
    // _UVScrollX/_UVScrollY/_UVScrollOffsetX/_UVScrollOffsetY/_MainTex/_AppTime. Ported from the decoded
    // LiveTimelineKeyUVScrollLightData (TypeDefIndex 26698) + LiveTimelineUVScrollLightData group (27061).
    [Serializable]
    public class LiveTimelineKeyUVScrollLightData : LiveTimelineKeyWithInterpolate
    {
        // ---- consumed by UVScrollLightController ----
        public Color mulColor0 = Color.white;        // -> _MulColor0
        public Color mulColor1 = Color.white;        // -> _MulColor1
        public float colorPower;                     // -> _ColorPower
        public float scrollOffsetX;                  // -> _UVScrollOffsetX
        public float scrollOffsetY;                  // -> _UVScrollOffsetY
        public float scrollSpeedX;                   // -> _UVScrollX  (speed)
        public float scrollSpeedY;                   // -> _UVScrollY  (speed)
        public Texture2D texture;                    // -> _MainTex (only if IsEnabledTexture)

        // ---- deserialization-fidelity (authored; not read by the driver yet, like BlinkLight) ----
        public ColorType ColorType0;
        public ColorType ColorType1;
        public int CharacterIndex0;
        public int CharacterIndex1;
        public bool IsColorBlend0 = true;
        public bool IsColorBlend1 = true;
        public float ColorBlendRate0;
        public float ColorBlendRate1;
        public Color AltCharaColor0 = Color.white;
        public Color AltCharaColor1 = Color.white;
        public LiveTimelineKeyLoopType loopType;
        public int loopCount;
        public int loopExecutedCount;
        public int loopIntervalFrame;
        public bool isPasteLoopUnit = true;
        public bool isChangeLoopInterpolate = true;

        // attribute high-word flag: when set, the key supplies an override _MainTex.
        public const int ENABLE_TEXTURE = 0x10000;

        public bool IsEnabledTexture => ((int)attribute & ENABLE_TEXTURE) != 0;
    }

    [Serializable]
    public class LiveTimelineKeyUVScrollLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyUVScrollLightData>
    {
    }

    // Named timeline-group container (decoded TypeDefIndex 27061). Mirrors LiveTimelineBlinkLightData:
    // ILiveTimelineGroupDataWithName is a [Serializable] base CLASS (despite the I-prefix) holding the
    // group `name`; this just adds the typed `keys` list. The worksheet holds
    // List<LiveTimelineUVScrollLightData> uvScrollLightList (song 1083 has 1 group).
    [Serializable]
    public class LiveTimelineUVScrollLightData : ILiveTimelineGroupDataWithName
    {
        private const string DEFAULT_NAME = "UVScrollLight";
        public LiveTimelineKeyUVScrollLightDataList keys;
    }

    // Per-frame state pushed from AlterUpdate_UVScrollLight into the UVScrollLightController
    // (decoded UVScrollLightUpdateInfo). Co-located here to avoid a separate file.
    public struct UVScrollLightUpdateInfo
    {
        public Color color0;
        public Color color1;
        public float colorPower;
        public float scrollOffsetX;
        public float scrollOffsetY;
        public float scrollSpeedX;
        public float scrollSpeedY;
        public float progressTime;
        public Texture2D texture;
        public bool isEnabledTexture;
    }

    public delegate void UVScrollLightUpdateInfoDelegate(ref UVScrollLightUpdateInfo info, int nameHash);
}
