using UnityEngine;

namespace Gallop
{
    // Restore linked spring poses before Director.Update manually samples animation. The late
    // SkirtController phase runs after formation; using two phases avoids changing unrelated springs.
    [DefaultExecutionOrder(-10000)]
    public sealed class SkirtSpringUpdate : MonoBehaviour
    {
        public SkirtController Owner;

        private void Update()
        {
            if (Owner != null && Owner.isActiveAndEnabled && !Owner.ExternalClock) Owner.PrepareFrame(Time.frameCount);
        }
    }
}
