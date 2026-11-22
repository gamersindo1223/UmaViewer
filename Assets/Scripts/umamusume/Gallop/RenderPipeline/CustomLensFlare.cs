using UnityEngine;

namespace Gallop.RenderPipeline
{
    // October TypeDefIndex31293; .ctor0x50C8490, Awake0x50C82F0, remove0x50C8390.
    // Manager ownership is explicit: the live session can bind inactive stage instances and
    // remove them before unloading bundles. No global manager is fabricated during import.
    public class CustomLensFlare : MonoBehaviour
    {
        public LensFlareData Flare;
        public float Brightness = 1f;
        public float FadeSpeed = 80f; // native ctor float0x42A00000, not a tuned fade.
        public Color Color = Color.white;
        public LayerMask IgnoreLayers = 6; // native ctor literal MASK6, not 1<<6.
        public bool IsDirectional;

        private Transform _cacheTransform;
        private LensFlareManager _manager;
        private int _handle = -1, _poolHandle = -1;
        public Transform CacheTransform => _cacheTransform != null ? _cacheTransform : (_cacheTransform = transform);
        public int HandleID => _handle;
        public int PoolHandle => _poolHandle;
        public LensFlareManager Manager => _manager;

        private void Awake() { _cacheTransform = transform; }
        private void OnEnable() { _manager?.Invalidate(this); }
        // Native disable is observed/reset by the current camera's update, not all cameras.
        // Controller publication for an inset may temporarily disable the component without
        // erasing the main camera's independent visibility history.
        private void OnDestroy() { Bind(null); }

        public void Bind(LensFlareManager manager)
        {
            if (ReferenceEquals(_manager, manager)) return;
            _manager?.RemoveFlare(this);
            _manager = null;
            _handle = _poolHandle = -1;
            if (manager != null) manager.AddFlare(this, out _handle, out _poolHandle);
        }

        internal void SetHandles(LensFlareManager manager, int handle, int pool)
        { _manager = manager; _handle = handle; _poolHandle = pool; }
        internal void Detached(LensFlareManager manager)
        {
            if (!ReferenceEquals(_manager, manager)) return;
            _manager = null; _handle = _poolHandle = -1;
        }
    }
}
