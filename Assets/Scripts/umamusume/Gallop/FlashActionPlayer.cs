using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    // Passive carrier. Original fields verified from fa_gacha_chara_name00/01/02_00 bundles;
    // dump_windows.cs 442113-442310, FlashActionPlayer and its nested parameter classes.
    // Never plays or instantiates anything itself: AnManualPlayer owns the explicit clock.
    public sealed class FlashActionPlayer : MonoBehaviour
    {
        public GameObject _flashPrefab;
        public string _flashPrefabPath;
        public List<ActionParameter> _actionParameterList;

        [Serializable]
        public sealed class ActionParameter
        {
            public string MotionObjectName;
            public bool IsFullMatchMotionObjectName;
            public string MotionLabel;
            public int ActionType;
            public GameObject InstantiatePrefab;
            public string InstantiatePrefabPath;
            public float InstantiatePrefabDelayTime;
            public float InstantiatePrefabLifeTime;
            public Vector2 InstantiatePrefabPositionOffset;
            public int InstantiatePrefabSortingOrderOffset;
            public bool InstantiatePrefabIsAdditionalOffset;
            public float InstantiatePrefabParticleStopTime;
            public string InstantiatePrefabParticleStopLinkMotionObjectName;
            public string InstantiatePrefabParticleStopLinkMotionLabel;
            public bool IsDestroyInstantiatePrefabOnLinkMotion;
            public List<ParticleStopParameter> InstantiatePrefabParticleStopParameterList;
            public int AudioId;
            public ParticleSystem[] ParticleArray;
        }

        [Serializable]
        public sealed class ParticleStopParameter
        {
            public string LinkMotionObjectName;
            public string LinkMotionLabel;
            public bool IsDestroy;
        }
    }
}
