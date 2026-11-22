using UnityEngine;

namespace Gallop
{
    // Native Seaside.OnWillRenderObject0x31E5D50 / SetCurrentTime0x31E5E00:
    // shader property68 (_AppTime) is a per-renderer override, not a global clock.
    public sealed class Seaside : MonoBehaviour
    {
        private Renderer target;
        private UnityEngine.MaterialPropertyBlock block;
        private static readonly int AppTime = Shader.PropertyToID("_AppTime");
        public bool ExternalClock { get; set; }

        private void OnEnable()
        {
            target = GetComponent<Renderer>();
            block = new UnityEngine.MaterialPropertyBlock();
        }

        public void SetCurrentTime(float time)
        {
            if (target == null) target = GetComponent<Renderer>();
            if (target == null) return;
            if (block == null) block = new UnityEngine.MaterialPropertyBlock();
            target.GetPropertyBlock(block);
            block.SetFloat(AppTime, time);
            target.SetPropertyBlock(block);
        }

        private void OnWillRenderObject()
        {
            if (!ExternalClock) SetCurrentTime(Time.time);
        }
    }
}
