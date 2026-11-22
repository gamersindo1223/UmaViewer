using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    // Main owns the pipeline clone, this owns durable source identity/parameters. Render feature
    // scratch/history subscribes to State.Releasing and is never shared between source cameras.
    public sealed class LiveCameraPostRegistry : IDisposable
    {
        private UnityEngine.Object _owner;
        private readonly Dictionary<Camera, LiveCameraBloomOwner> _cameras = new Dictionary<Camera, LiveCameraBloomOwner>();
        private readonly List<LiveCameraBloomOwner> _sources = new List<LiveCameraBloomOwner>();
        public IReadOnlyList<LiveCameraBloomOwner> Sources => _sources;
        public LivePostQuality Quality { get; private set; }
        public bool IsDisposed => ReferenceEquals(_owner, null);
        public LiveCameraPostRegistry(UnityEngine.Object owner, LivePostQuality quality)
        {
            if (owner == null) throw new ArgumentNullException(nameof(owner));
            _owner = owner; Quality = quality;
        }
        public LiveCameraBloomOwner Bind(Camera camera, LivePostCameraRole role, int sourceOrdinal = -1)
        {
            if (IsDisposed) throw new ObjectDisposedException(nameof(LiveCameraPostRegistry));
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (_cameras.ContainsKey(camera)) throw new InvalidOperationException("Camera already registered.");
            if (role == LivePostCameraRole.Inset && sourceOrdinal < 0) throw new ArgumentOutOfRangeException(nameof(sourceOrdinal));
            if (sourceOrdinal >= 0 && sourceOrdinal < _sources.Count && _sources[sourceOrdinal] != null)
                throw new ArgumentException("Duplicate source ordinal.", nameof(sourceOrdinal));
            var marker = LiveCameraBloomOwner.BindPost(camera, _owner, role, sourceOrdinal, Quality);
            _cameras.Add(camera, marker);
            if (sourceOrdinal >= 0)
            {
                while (_sources.Count <= sourceOrdinal) _sources.Add(null);
                _sources[sourceOrdinal] = marker;
            }
            return marker;
        }
        // Detach identity before Releasing callbacks run, while the camera is still alive.
        public void Unbind(Camera camera)
        {
            if (ReferenceEquals(camera, null) || !_cameras.TryGetValue(camera, out var marker)) return;
            _cameras.Remove(camera);
            // Keep native source ordinals sparse; destroyed Unity markers still have managed identity.
            for (int i = 0; i < _sources.Count; i++)
                if (ReferenceEquals(_sources[i], marker)) _sources[i] = null;
            if (marker != null) marker.Release(_owner);
        }
        public bool TryGet(Camera camera, out LiveCameraPostState state)
        {
            state = null;
            return !IsDisposed && camera != null && _cameras.TryGetValue(camera, out var marker)
                && marker != null && marker.TryGetPostState(out state);
        }
        public LiveCameraPostState State(Camera camera)
        {
            if (!TryGet(camera, out var state)) throw new InvalidOperationException("Camera is not owned by this render session.");
            return state;
        }
        public bool TryGetSource(int nativeCameraNo, out LiveCameraPostState state)
        {
            state = null;
            return !IsDisposed && nativeCameraNo >= 0 && nativeCameraNo < _sources.Count
                && _sources[nativeCameraNo] != null && _sources[nativeCameraNo].TryGetPostState(out state);
        }
        public void SetQuality(LivePostQuality quality)
        {
            if (IsDisposed) throw new ObjectDisposedException(nameof(LiveCameraPostRegistry));
            Quality = quality;
            foreach (var marker in _cameras.Values)
                if (marker != null && marker.TryGetPostState(out var state)) { state.Quality = quality; state.InvalidateHistory(); }
        }
        public void ApplyBloom(ref PostEffectUpdateInfo_BloomDiffusion value, int cameraNo)
        { if (TryGetSource(cameraNo, out var state)) state.Bloom = value; }
        public void ApplyDof(LivePostDof value, int cameraNo)
        { if (TryGetSource(cameraNo, out var state)) state.Dof = value; }
        public void ApplyFilm(LivePostFilm value, int cameraNo, int slot)
        {
            if ((uint)slot >= LiveCameraPostState.FilmCount) throw new ArgumentOutOfRangeException(nameof(slot));
            if (TryGetSource(cameraNo, out var state)) state.Films[slot] = value;
        }
        public void ApplyRadial(LivePostRadial value, int cameraNo)
        { if (TryGetSource(cameraNo, out var state)) state.Radial = value; }
        public void ApplyTilt(LivePostTilt value, int cameraNo)
        { if (TryGetSource(cameraNo, out var state) && !state.Tilt.UnlinkTimeline) state.Tilt = value; }
        public void ApplyColorCorrection(LivePostColorCorrection value, int cameraNo)
        { if (TryGetSource(cameraNo, out var state)) state.ColorCorrection = value; }
        public void ApplyMainFog(Camera main, LivePostFog value)
        {
            var state = State(main);
            if (state.Role != LivePostCameraRole.Main) throw new InvalidOperationException("Global fog belongs only to the explicit main camera.");
            state.Fog = value;
        }
        public void InvalidateHistory()
        {
            foreach (var marker in _cameras.Values)
                if (marker != null && marker.TryGetPostState(out var state)) state.InvalidateHistory();
        }
        public void Dispose()
        {
            if (IsDisposed) return;
            foreach (var marker in _cameras.Values) if (marker != null) marker.Release(_owner);
            _cameras.Clear(); _sources.Clear(); _owner = null;
        }
    }
}
