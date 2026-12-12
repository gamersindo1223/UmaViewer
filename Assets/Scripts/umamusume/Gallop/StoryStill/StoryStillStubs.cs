using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

namespace Gallop.StoryStill
{
    public class StoryStillSpineController : MonoBehaviour
    {
        public int CharaId = -1;
        public SkeletonDataAsset SkeletonDataAsset;
        public SkeletonAnimation Skeleton;
        public MeshRenderer SkeletonRenderer;
        public float _animationTimeScale = 1f;
    }

    public class StoryStillSpineControllerBase : StoryStillSpineController
    {
    }

    public class StoryStillSpineControllerChara : StoryStillSpineController
    {
    }

    public class StoryStillSpineControllerEtcetera : StoryStillSpineController
    {
    }

    public class StoryStillSpineControllerMouth : StoryStillSpineController
    {
    }

    public class StoryStillSpineControllerEye : StoryStillSpineController
    {
        public float MinEyeBlinkDuration = 0.1f;
        public float MaxEyeBlinkDuration = 0.4f;
    }

    public class StoryStillPlayer : MonoBehaviour
    {
        public List<StoryStillSpineController> SpineList = new List<StoryStillSpineController>();
        public List<StoryStillSpineControllerBase> BaseSpineList = new List<StoryStillSpineControllerBase>();
        public List<StoryStillSpineControllerChara> CharaSpineList = new List<StoryStillSpineControllerChara>();
        public List<StoryStillSpineControllerEye> EyeSpineList = new List<StoryStillSpineControllerEye>();
        public List<StoryStillSpineControllerMouth> MouthSpineList = new List<StoryStillSpineControllerMouth>();
        public List<StoryStillSpineControllerEtcetera> EtceteraSpineList = new List<StoryStillSpineControllerEtcetera>();
        public List<GameObject> ParticleRootList = new List<GameObject>();
        public List<ParticleSystem> _particleSystemList = new List<ParticleSystem>();
    }
}
