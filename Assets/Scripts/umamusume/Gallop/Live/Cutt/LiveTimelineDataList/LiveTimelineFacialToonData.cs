using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    [Serializable]
    public class LiveTimelineKeyFacialToonData : LiveTimelineKeyWithInterpolate
    {
        public float CheekPretenseThreshold;
        public float NosePretenseThreshold;
        public float CylinderBlend;
        public float HairNormalBlend;
        public LiveTimelineDefine.FacialToonLightType UseOriginalDirectionalLight;
        public Vector3 OriginalDirectionalLightDir;
        public float EyeToonStep;
        public float EyeToonFeather;
        public float EyeSaturation;
    }

    [Serializable]
    public class LiveTimelineKeyFacialToonDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyFacialToonData> { }

    [Serializable]
    public class LiveTimelineFacialToonData
    {
        public LiveTimelineKeyFacialToonDataList centerKeys, left1Keys, right1Keys, left2Keys, right2Keys;
        public LiveTimelineKeyFacialToonDataList motion5Keys, motion6Keys, motion7Keys, motion8Keys, motion9Keys;
        public LiveTimelineKeyFacialToonDataList motion10Keys, motion11Keys, motion12Keys, motion13Keys, motion14Keys;
        public LiveTimelineKeyFacialToonDataList motion15Keys, motion16Keys, motion17Keys, motion18Keys, motion19Keys;

        public LiveTimelineKeyFacialToonDataList[] GetKeyListArray()
        {
            // Native GetKeyListArray 0x4A4E440: these are motion-sequence groups, not cast slots.
            return new[] { centerKeys, left1Keys, right1Keys, left2Keys, right2Keys,
                motion5Keys, motion6Keys, motion7Keys, motion8Keys, motion9Keys,
                motion10Keys, motion11Keys, motion12Keys, motion13Keys, motion14Keys,
                motion15Keys, motion16Keys, motion17Keys, motion18Keys, motion19Keys };
        }
    }

    public struct FacialToonDataUpdateInfo
    {
        public int CharacterPos;
        public float CheekPretenseThreshold, NosePretenseThreshold, CylinderBlend, HairNormalBlend;
        public LiveTimelineDefine.FacialToonLightType UseOriginalDirectionalLight;
        public Vector3 OriginalDirectionalLightDir;
        public float EyeToonStep, EyeToonFeather, EyeSaturation;
    }

    public delegate void FacialToonUpdateInfoDelegate(ref FacialToonDataUpdateInfo info);
}
