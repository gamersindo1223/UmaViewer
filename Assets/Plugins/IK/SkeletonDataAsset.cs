using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity
{
    public class SkeletonDataAsset : ScriptableObject
    {
        public AtlasAssetBase[] atlasAssets;
        public float scale = 0.01f;
        public TextAsset skeletonJSON;
        public List<SkeletonDataModifierAsset> skeletonDataModifiers = new List<SkeletonDataModifierAsset>();
        public string[] fromAnimation;
        public string[] toAnimation;
        public float[] duration;
        public float defaultMix;
        public RuntimeAnimatorController controller;
    }
}
