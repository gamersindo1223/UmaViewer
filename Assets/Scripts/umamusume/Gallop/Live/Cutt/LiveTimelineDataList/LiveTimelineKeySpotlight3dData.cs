using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // 3D spotlight key (LiveTimelineKeyDataType.Spotlight3d = 68 in UmaViewer's enum). Ported from the
    // decoded LiveTimelineKeySpotlight3dData (TypeDefIndex 26679). Places/aims/colours a 3D follow-spot
    // rig (the additive LightAdd1 billboards under pfb_env_live_cmn_spotlight3d_controller000 — the
    // green-diagonal-beam candidate for live10129, which carries 3 such rigs). `attribute` bit 0x10000 is
    // "billboard DISABLED" so IsEnabledBillboard is its inverse.
    [Serializable]
    public class LiveTimelineKeySpotlight3dData : LiveTimelineKeyWithInterpolate
    {
        public const int ATTR_DISABLE_BILLBOARD = 0x10000;

        public bool isActive;                 // 0x30
        public Color color = Color.white;     // 0x34
        public float colorPower = 1f;         // 0x44
        public float localHeight;             // 0x48
        public Vector3 position;              // 0x4C
        public Vector3 rotation;              // 0x58
        public Vector3 scale = Vector3.one;   // 0x64
        public Vector3 characterPosition;     // 0x70
        public int targetCameraType;          // 0x7C (enum-as-int; deserialization fidelity)
        public int targetCameraIndex;         // 0x80
        public string assetName = string.Empty; // 0x88
        public int characterIndex = -1;       // 0x90

        public bool IsEnabledBillboard => ((int)attribute & ATTR_DISABLE_BILLBOARD) == 0;
    }

    [Serializable]
    public class LiveTimelineKeySpotlight3dDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeySpotlight3dData>
    {
    }

    // Named group container (decoded LiveTimelineSpotlight3dData, TypeDefIndex 27080). Holds the key list
    // plus the asset/character binding. Mirrors LiveTimelineBlinkLightData's group shape.
    [Serializable]
    public class LiveTimelineSpotlight3dData : ILiveTimelineGroupDataWithName
    {
        private const string DEFAULT_NAME = "Spotlight3d";
        public LiveTimelineKeySpotlight3dDataList keys;
        public int _characterIndex = -1;
        public int _assetId = -1;
        public bool _isUpdateController;
        public int _currentCharacterIndex = -1;
    }

    // Per-frame state pushed to the spotlight3d rig driver (decoded Spotlight3dUpdateInfo).
    public struct Spotlight3dUpdateInfo
    {
        public int timelineIndex;
        public LiveCharaPositionFlag characterFlag;
        public bool isActive;
        public bool IsEnabledBillboard;
        public Color color;
        public float colorPower;
        public float localHeight;
        public Vector3 position;
        public Vector3 rotation;
        public Vector3 scale;
        public Transform TargetCameraTransform;
    }

    public delegate void Spotlight3dUpdateInfoDelegate(ref Spotlight3dUpdateInfo info);
}
