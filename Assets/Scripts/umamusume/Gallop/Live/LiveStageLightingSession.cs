using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Owns wash/mesh-projector consumers and authored laser timeline ordinals.</summary>
    public sealed class LiveStageLightingSession : IDisposable
    {
        private sealed class WashBinding { public int Hash; public WashLightController Controller; }
        private readonly List<WashBinding> _wash = new List<WashBinding>();
        private readonly List<ProjectorController> _projectors = new List<ProjectorController>();
        private readonly List<FakeLightSource> _fakeLights = new List<FakeLightSource>();
        private readonly Dictionary<int, LaserController> _lasers = new Dictionary<int, LaserController>();
        private readonly int _actorRayMask;
        private bool _disposed;
        public bool WashEnabled { get; set; } = true;
        public bool LaserEnabled { get; set; } = true;
        public LiveStageLightingSession(int actorRayMask) { _actorRayMask = actorRayMask; }
        public void AddRoot(GameObject root, string suffix = "")
        {
            ThrowIfDisposed(); if (root == null) throw new ArgumentNullException(nameof(root));
            AddWashLights(root.GetComponentsInChildren<WashLightController>(true), suffix);
            AddProjectors(root.GetComponentsInChildren<ProjectorController>(true), suffix);
            AddFakeLights(root.GetComponentsInChildren<FakeLightSource>(true));
        }
        // FakeLightSource TDI28730: native publishes at most two fake lights into global shader
        // slots 0/1. Registration order decides the slot, so a stage never reshuffles lights
        // between frames; extra lights keep their authored data but publish nothing (they must
        // not fall back onto slot 1 and overwrite the second registered light).
        public void AddFakeLights(IReadOnlyList<FakeLightSource> lights)
        {
            ThrowIfDisposed(); if (lights == null) throw new ArgumentNullException(nameof(lights));
            foreach (var light in lights)
            {
                if (light == null || _fakeLights.Contains(light)) continue;
                FakeLightSource.TryGetLocators(light.transform, out var start, out var end);
                light.Initialize(start, end, _actorRayMask);
                int slot = NextFreeFakeLightSlot();
                light.SuppressPublishing = slot < 0;
                if (slot >= 0) light.Publish(slot);
                _fakeLights.Add(light);
            }
        }

        int NextFreeFakeLightSlot()
        {
            for (int slot = 0; slot < FakeLightSource.FakeLightMax; slot++)
            {
                bool taken = false;
                foreach (var registered in _fakeLights)
                    if (registered != null && registered.Slot == slot) { taken = true; break; }
                if (!taken) return slot;
            }
            return -1;
        }

        public void RemoveFakeLights(IReadOnlyList<FakeLightSource> lights)
        {
            if (lights == null) return;
            foreach (var light in lights)
            {
                if (light == null || !_fakeLights.Remove(light)) continue;
                if (light.Slot >= 0) FakeLightSource.ResetSlot(light.Slot);
                light.SuppressPublishing = true;
            }
        }
        // Exact authored prop/controller arrays. Hash collisions/duplicate names are legal across
        // outfits: native dispatch updates every registered match, not a last-wins dictionary.
        public void AddWashLights(IReadOnlyList<WashLightController> controllers, string suffix = "")
        {
            ThrowIfDisposed(); if (controllers == null) throw new ArgumentNullException(nameof(controllers));
            foreach (var wash in controllers)
            {
                if (wash == null || _wash.Exists(x => x.Controller == wash)) continue;
                wash.Initialize(_actorRayMask);
                _wash.Add(new WashBinding { Hash = LiveBgColor2Evaluator.NameHash(wash.name + (suffix ?? string.Empty)), Controller = wash });
            }
        }
        public void RemoveWashLights(IReadOnlyList<WashLightController> controllers)
        {
            if (controllers == null) return;
            foreach (var wash in controllers)
                for (int i = _wash.Count - 1; i >= 0; i--)
                    if (ReferenceEquals(_wash[i].Controller, wash))
                    { if (wash != null) wash.Release(); _wash.RemoveAt(i); }
        }
        public void AddProjectors(IReadOnlyList<ProjectorController> controllers, string suffix = "")
        {
            ThrowIfDisposed(); if (controllers == null) throw new ArgumentNullException(nameof(controllers));
            foreach (var projector in controllers)
                if (projector != null && !_projectors.Contains(projector))
                { projector.Initialize(projector.ProjectorName + (suffix ?? string.Empty)); _projectors.Add(projector); }
        }
        public void RemoveProjectors(IReadOnlyList<ProjectorController> controllers)
        {
            if (controllers == null) return;
            foreach (var projector in controllers)
                if (_projectors.Remove(projector) && projector != null) projector.Release();
        }
        public void RemoveRoot(GameObject root)
        {
            if (root == null) return;
            RemoveWashLights(root.GetComponentsInChildren<WashLightController>(true));
            RemoveProjectors(root.GetComponentsInChildren<ProjectorController>(true));
            RemoveFakeLights(root.GetComponentsInChildren<FakeLightSource>(true));
        }
        // timelineIndex is the ORIGINAL worksheet laserList ordinal, not object/material id or
        // filtered-list index. Main instantiates ObjectIndex and supplies MaterialIndex's template.
        public LaserController AddLaser(int timelineIndex, GameObject instance, Material nativeMaterial = null, bool ownsInstance = false)
        {
            ThrowIfDisposed();
            if (timelineIndex < 0) throw new ArgumentOutOfRangeException(nameof(timelineIndex));
            if (_lasers.ContainsKey(timelineIndex)) throw new InvalidOperationException("Laser timeline index already registered.");
            var laser = new LaserController();
            try { laser.Initialize(instance, _actorRayMask, nativeMaterial, ownsInstance); _lasers.Add(timelineIndex, laser); return laser; }
            catch { laser.Dispose(); throw; }
        }
        public void RemoveLaser(int timelineIndex)
        {
            if (!_lasers.TryGetValue(timelineIndex, out var laser)) return;
            _lasers.Remove(timelineIndex); laser.Dispose();
        }
        public void Evaluate(IReadOnlyList<LiveTimelineWashLightData> wash, IReadOnlyList<LiveTimelineLaserData> lasers,
            IReadOnlyList<LiveTimelineProjectorData> projectors, int frame, float time, TimelinePlayerMode mode)
        {
            if (_disposed) return;
            if (wash != null && WashEnabled) foreach (var group in wash)
            {
                if (group == null || !LiveTextureRendererEvaluator.IsEnabled(group.keys, mode)) continue;
                var found = group.keys.FindKeyCached(frame, true); if (!(found.key is LiveTimelineKeyWashLightData current)) continue;
                var info = LiveWashLightEvaluator.Evaluate(group, current, group.keys.At(found.index + 1) as LiveTimelineKeyWashLightData, frame);
                foreach (var target in _wash)
                    if (target.Controller != null && (info.IsAllSettings || target.Hash == info.NameHash)) target.Controller.SetUpdateInfo(ref info);
            }
            if (lasers != null) for (int i = 0; i < lasers.Count; i++)
            {
                if (!_lasers.TryGetValue(i, out var target) || !LiveLaserEvaluator.TryEvaluate(lasers[i], i, frame, time, mode, out var info)) continue;
                info.isEnabledRender &= LaserEnabled; target.UpdateInfo(ref info);
            }
            if (projectors != null) foreach (var group in projectors)
                if (LiveProjectorEvaluator.TryEvaluate(group, frame, mode, out var info)) foreach (var target in _projectors)
                    if (target != null && target.NameHash == info.nameHash) target.UpdateStatus(ref info);
        }
        // Call after native material channels, immediately before EACH source/main/mirror camera.
        public void Publish(Camera camera, float time)
        {
            if (_disposed || camera == null) return;
            if (WashEnabled) foreach (var wash in _wash) if (wash.Controller != null) wash.Controller.Publish(camera, time);
            // Fake lights are shader globals, not camera-local. Publish the two stable slots once
            // per camera evaluation so source/mirror cameras see the same authored state.
            foreach (var light in _fakeLights) if (light != null && !light.SuppressPublishing) light.Publish(light.Slot);
            if (LaserEnabled) foreach (var laser in _lasers.Values) laser.Publish(camera);
        }
        public void RemoveCamera(Camera camera) { foreach (var wash in _wash) if (wash.Controller != null) wash.Controller.RemoveCamera(camera); }
        private void ThrowIfDisposed() { if (_disposed) throw new ObjectDisposedException(nameof(LiveStageLightingSession)); }
        public void Dispose()
        {
            if (_disposed) return;
            foreach (var wash in _wash) if (wash.Controller != null) wash.Controller.Release();
            foreach (var projector in _projectors) if (projector != null) projector.Release();
            foreach (var laser in _lasers.Values) laser.Dispose();
            foreach (var light in _fakeLights)
            {
                if (light == null) continue;
                if (light.Slot >= 0) FakeLightSource.ResetSlot(light.Slot);
                light.SuppressPublishing = true;
            }
            _wash.Clear(); _projectors.Clear(); _fakeLights.Clear(); _lasers.Clear(); _disposed = true;
        }
    }
}
