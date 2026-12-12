using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity
{
    public abstract class AtlasAssetBase : ScriptableObject
    {
    }

    public abstract class SkeletonDataModifierAsset : ScriptableObject
    {
    }

    public class SkeletonRenderer : MonoBehaviour
    {
        public SkeletonDataAsset skeletonDataAsset;
        public string initialSkinName;
        public bool initialFlipX;
        public bool initialFlipY;
        public string[] separatorSlotNames;
        public float zSpacing;
        public bool useClipping = true;
        public bool immutableTriangles;
        public bool pmaVertexColors = true;
        public bool clearStateOnDisable;
        public bool tintBlack;
        public bool singleSubmesh;
        public bool addNormals;
        public bool calculateTangents;
        public bool disableRenderingOnOverride = true;
    }

    public class SkeletonAnimation : SkeletonRenderer
    {
        public string _animationName;
        public bool loop;
        public float timeScale = 1f;
    }
}
