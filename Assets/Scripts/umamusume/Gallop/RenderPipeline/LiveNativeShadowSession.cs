using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    /// <summary>
    /// Per-live ownership and per-camera resolution of native shadow settings. No global
    /// singleton, Camera.main inference, default-camera leakage or borrowed asset disposal.
    /// </summary>
    public sealed class LiveNativeShadowSession : IDisposable
    {
        readonly Dictionary<Camera, Registration> cameras = new Dictionary<Camera, Registration>();
        public bool IsDisposed { get; private set; }
        internal event Action<Camera> CameraReleased;
        internal sealed class Registration
        {
            internal Camera Camera;
            internal Func<Camera, LiveNativeShadowCameraParameters> Resolve;
        }
        public IDisposable Register(Camera camera, Func<Camera, LiveNativeShadowCameraParameters> parameters)
        {
            RequireAlive(); if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (parameters == null) throw new ArgumentNullException(nameof(parameters));
            if (cameras.ContainsKey(camera)) throw new InvalidOperationException("Native shadow camera already registered.");
            var registration = new Registration { Camera = camera, Resolve = parameters }; cameras.Add(camera, registration);
            return new Lease(this, registration);
        }
        public IDisposable RegisterInstalled(Camera camera, LiveNativeShadowSettingsReader.Settings settings,
            Func<bool> isRealShadow, Texture2D borrowedNativeSoft, Func<float?> maxDistance = null,
            Func<LiveNativeShadowCascadeOffset> offsets = null, Func<Light, Vector2> effectiveBias = null)
        {
            if (settings == null || isRealShadow == null) throw new ArgumentNullException("Native shadow settings/admission provider required.");
            return Register(camera, value => settings.ForCamera(value, isRealShadow(), borrowedNativeSoft,
                maxDistance?.Invoke(), offsets?.Invoke(), effectiveBias));
        }
        internal bool TryGet(Camera camera, out Registration registration, out LiveNativeShadowCameraParameters parameters)
        {
            registration = null; parameters = null;
            if (IsDisposed || camera == null || !cameras.TryGetValue(camera, out registration)) return false;
            parameters = registration.Resolve(camera);
            if (parameters == null) throw new InvalidOperationException("Native shadow camera provider returned no resolved settings.");
            return true;
        }
        internal bool Alive(Registration registration) => !IsDisposed && registration.Camera != null
            && cameras.TryGetValue(registration.Camera, out var current) && ReferenceEquals(current, registration);
        void Release(Registration registration)
        {
            if (registration == null || !cameras.TryGetValue(registration.Camera, out var current) || !ReferenceEquals(current, registration)) return;
            cameras.Remove(registration.Camera); CameraReleased?.Invoke(registration.Camera);
        }
        void RequireAlive() { if (IsDisposed) throw new ObjectDisposedException(nameof(LiveNativeShadowSession)); }
        public void Dispose()
        {
            if (IsDisposed) return;
            var registrations = new List<Registration>(cameras.Values);
            foreach (var registration in registrations) Release(registration);
            cameras.Clear(); IsDisposed = true;
        }
        sealed class Lease : IDisposable
        {
            LiveNativeShadowSession owner; Registration registration;
            internal Lease(LiveNativeShadowSession session, Registration value) { owner = session; registration = value; }
            public void Dispose() { owner?.Release(registration); owner = null; registration = null; }
        }
    }
}
