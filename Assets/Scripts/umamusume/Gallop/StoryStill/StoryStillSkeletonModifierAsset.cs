using Spine.Unity;
using UnityEngine;

namespace Gallop.StoryStill
{
    public class StoryStillSkeletonModifierAsset : SkeletonDataModifierAsset
    {
        public Material fillMaterialTemplate;
        public Material multiplyMaterialTemplate;
        public Material screenMaterialTemplate;
        public Material additiveMaterialTemplate;
        public bool applyAdditiveMaterial = true;
    }
}
