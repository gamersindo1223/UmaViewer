using System;
using UnityEngine;

namespace Gallop
{
    // dump_windows.cs:440054-440089; referenced by cut-in facial/ear motion keys.
    [Serializable]
    public class FaceTypeSet
    {
        public int[] faceType;
        public int count;
    }

    [Serializable]
    public class EarTypeSet
    {
        public int[] faceType;
        public int count;
    }

    public sealed class DrivenKeyAnimation : ScriptableObject
    {
        public AnimationClip clip;
        public FaceTypeSet[] animationFaceType;
        public EarTypeSet[] animationEarType;
        [SerializeField] private bool _isCheckEyeRange = false;
        public bool IsCheckEyeRange => _isCheckEyeRange;
    }
}
