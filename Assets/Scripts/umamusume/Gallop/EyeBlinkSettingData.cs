using System;
using UnityEngine;
using Gallop.Live.Cutt;

namespace Gallop
{
    // Exact serialized enum ordinals are already represented by FacialEyeId.
    [Serializable]
    public sealed class EyeBlinkSettingData : ScriptableObject
    {
        public float ProbabilityOfOccurrence;
        public float ForceEyeCloseTime;
        public LiveTimelineDefine.FacialEyeId[] IgnoreEyeBlinkType;
        public LiveTimelineDefine.FacialEyeId[] SingleModeTargetEyeType;
        public LiveTimelineDefine.FacialEyeId[] IgnoreFaceEyeTypeOnFaceChangeArray;
    }
}
