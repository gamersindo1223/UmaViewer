using System;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Explicit component identity survives targetTexture=null while a panel hides.
    // Only Director's source-camera array binds this: not monitor/final/UI cameras.
    // Keep a matching file name so Unity recognizes this runtime-added MonoBehaviour.
    [DisallowMultipleComponent]
    public sealed class LiveCameraBloomOwner : MonoBehaviour
    {
        private UnityEngine.Object _owner;
        private UniversalAdditionalCameraData _additional;
        private bool _savedBuiltinPost;
        private PostEffectUpdateInfo_BloomDiffusion _value;
        private LiveCameraPostState _post;
        private bool _everPostBound;
        internal bool HasBinding => !ReferenceEquals(_owner, null);
        public bool WasPostBound => _everPostBound;
        public LivePostCameraRole Role => _post != null ? _post.Role : LivePostCameraRole.Other;

        public static bool OwnsPostIdentity(Camera camera)
        {
            var marker = camera != null ? camera.GetComponent<LiveCameraBloomOwner>() : null;
            return marker != null && marker._everPostBound;
        }

        public static LiveCameraBloomOwner BindPost(Camera camera, UnityEngine.Object owner,
            LivePostCameraRole role, int sourceOrdinal, LivePostQuality quality)
        {
            if (camera == null || owner == null) throw new ArgumentNullException();
            var previous = camera.GetComponent<LiveCameraBloomOwner>();
            if (previous != null && previous.HasBinding)
                throw new InvalidOperationException("Dispose the previous camera owner before binding full post.");
            var state = new LiveCameraPostState(role, sourceOrdinal, quality);
            var component = Bind(camera, owner);
            component._post = state;
            component._post.Bloom = component._value;
            component._everPostBound = true;
            return component;
        }

        public bool TryGetPostState(out LiveCameraPostState state)
        {
            state = _post;
            return _owner != null && state != null && !state.Released;
        }

        public static LiveCameraBloomOwner Bind(Camera camera, UnityEngine.Object owner)
        {
            if (camera == null || owner == null) throw new ArgumentNullException();
            var component = camera.GetComponent<LiveCameraBloomOwner>();
            if (component == null) component = camera.gameObject.AddComponent<LiveCameraBloomOwner>();
            if (component._owner == owner) return component;
            if (component._owner != null) throw new InvalidOperationException("Camera already has a live effect owner.");
            component._owner = owner;
            component._value = LiveMultiCameraBloomEvaluator.NativeDefault();
            component._additional = camera.GetUniversalAdditionalCameraData();
            component._savedBuiltinPost = component._additional.renderPostProcessing;
            // URP's global ColorAdjustments are a main/gacha compatibility adapter, not
            // native inset post. Custom camera-owned bloom is admitted independently.
            component._additional.renderPostProcessing = false;
            return component;
        }

        public bool TryGetSnapshot(out PostEffectUpdateInfo_BloomDiffusion value)
        {
            value = _post != null && !_post.Released ? _post.Bloom : _value;
            return _owner != null;
        }

        public void Apply(UnityEngine.Object owner, PostEffectUpdateInfo_BloomDiffusion value)
        {
            if (_owner == owner && owner != null)
            {
                _value = value;
                if (_post != null && !_post.Released) _post.Bloom = value;
            }
        }

        public void Release(UnityEngine.Object owner)
        {
            if (!ReferenceEquals(_owner, owner)) return;
            ReleaseOwnedState();
        }

        private void ReleaseOwnedState()
        {
            _post?.Release();
            // Retain the released role tombstone. Never fall back to another live's main statics.
            if (_additional != null && !_additional.renderPostProcessing)
                _additional.renderPostProcessing = _savedBuiltinPost;
            _additional = null;
            _owner = null;
            _value = LiveMultiCameraBloomEvaluator.NativeDefault();
        }

        private void OnDestroy() { ReleaseOwnedState(); }
        // No OnDisable reset: native parameter lifetime is not panel visibility.
    }
}
