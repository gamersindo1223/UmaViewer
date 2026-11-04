using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    [Serializable]
    public class SkirtParamDataElement
    {
        public string _rootBoneName;
        public string _childBoneName;
        public bool _isCheckRightLeg;
        public bool _isCheckLeftLeg;
        public bool IsIgnoreRaceRun;
    }

    [Serializable]
    public class SkirtParamDataOverrideCollision
    {
        public int CharaId;
        public float KneeCollisionSize;
        public float AnkleCollisionSize;
    }

    // Serialized by the game's ast_bdy*_skirt* assets (umamusume/Gallop.SkirtParamDataAsset).
    public class SkirtParamDataAsset : ScriptableObject
    {
        public bool _isLongSkirt;
        public string _centerBoneName;
        public string _kneeLBoneName;
        public string _kneeRBoneName;
        public string _ankleLBoneName;
        public string _ankleRBoneName;
        public float _kneeColliderRadius;
        public float _ankleColliderRadius;
        public float _influenceAngle;
        public float _influenceMaxAngle;
        public bool IsOffsetAngleTargetEndNode = true;
        public bool IsScaleCollision;
        public List<SkirtParamDataOverrideCollision> OverrideCollisionList = new List<SkirtParamDataOverrideCollision>();
        public List<SkirtParamDataElement> _skirtBone = new List<SkirtParamDataElement>();

        public SkirtParamDataOverrideCollision GetOverrideData(int charaId)
        {
            // Native GetOverrideData, Windows RVA 0x44F5720: first matching entry wins.
            if (OverrideCollisionList != null)
                foreach (var item in OverrideCollisionList)
                    if (item != null && item.CharaId == charaId) return item;
            return null;
        }
    }
}
