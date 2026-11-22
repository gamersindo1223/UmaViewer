using System;
using UnityEngine;

namespace Gallop
{
    // October TypeDef821, Apply RVA0x55245B0. Serialized assembly is "umamusume".
    // This is an asset, not a Behaviour to attach to the character hierarchy.
    [Serializable]
    [CreateAssetMenu(menuName = "ScriptableObject/Chara/CharaTransformProcessData")]
    public sealed class CharaTransformProcessData : ScriptableObject
    {
        [Serializable]
        public enum ProcessType
        {
            InverseYRotation_2Hierarchy = 0,
            AddPosition_FromAngle = 1
        }

        [Serializable]
        public sealed class TargetData
        {
            public ProcessType ProcessId;
            public string TargetTransformName;
            public int[] ValueParameterArray;
            public string[] StringParameterArray;
        }

        public TargetData[] TargetDataArray;
    }
}
