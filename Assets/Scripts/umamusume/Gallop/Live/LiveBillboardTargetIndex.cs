using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Stage-owned native prefab precedence and exact component-name fallback.</summary>
    public sealed class LiveBillboardTargetIndex
    {
        sealed class Targets
        {
            public string Name;
            public GameObject Instance;
            public BillboardController[] Controllers;
        }
        sealed class CapturedState
        {
            public BillboardController Controller;
            public Transform PreviousCamera;
            public Quaternion LocalRotation;
            public bool Enabled, Written;
        }

        Transform camera;
        readonly Dictionary<int, Targets> prefabs = new Dictionary<int, Targets>();
        readonly Dictionary<int, Targets> named = new Dictionary<int, Targets>();
        readonly Dictionary<BillboardController, CapturedState> captured = new Dictionary<BillboardController, CapturedState>();

        public LiveBillboardTargetIndex(Transform targetCameraTransform) { camera = targetCameraTransform; }

        /// <summary>Call on the exact clone before viewer-specific light hiding.</summary>
        public void RegisterStagePrefab(GameObject prefab, GameObject instance)
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            int hash = LiveBgColor2Evaluator.NameHash(prefab.name);
            if (prefabs.TryGetValue(hash, out var existing))
            {
                if (existing.Name == prefab.name && existing.Instance == instance) return;
                throw new InvalidOperationException("Ambiguous native billboard prefab label: " + existing.Name + " / " + prefab.name);
            }
            // StartStageObject0x4DB11F0 captures BillboardControllerArray. The shared
            // wrapper0xACA650 sets recursive=true, includeInactive=false. Keep empty
            // arrays: UpdateBillboard0x4DB4790 never falls through a matched prefab.
            var controllers = instance.GetComponentsInChildren<BillboardController>();
            foreach (var controller in controllers) Capture(controller);
            prefabs.Add(hash, new Targets { Name = prefab.name, Instance = instance, Controllers = controllers });
        }

        /// <summary>Register collected active-hierarchy components; name is NOT a hierarchy path.</summary>
        public void RegisterNamed(BillboardController controller)
        {
            if (controller == null) throw new ArgumentNullException(nameof(controller));
            // CollectBillboardController0x4DA88C0 hashes Object.name directly. Do not
            // strip Clone, case-fold, or guess a parent/root name for this fallback.
            string name = controller.name;
            int hash = LiveBgColor2Evaluator.NameHash(name);
            if (named.TryGetValue(hash, out var existing))
            {
                if (existing.Name == name && existing.Controllers[0] == controller) return;
                throw new InvalidOperationException("Ambiguous native billboard component label: " + existing.Name + " / " + name);
            }
            Capture(controller);
            named.Add(hash, new Targets { Name = name, Controllers = new[] { controller } });
        }

        void Capture(BillboardController controller)
        {
            if (captured.ContainsKey(controller)) return;
            captured.Add(controller, new CapturedState { Controller = controller,
                PreviousCamera = controller.TargetCameraTransform, LocalRotation = controller.transform.localRotation,
                Enabled = controller.enabled });
            // Viewer stage loads before its camera. Preserve the self-driver until the
            // Director binds a real target; native initialization always receives that camera.
            if (camera != null) controller.Initialize(camera);
        }

        public void SetTargetCamera(Transform targetCameraTransform)
        {
            if (targetCameraTransform == null) return;
            camera = targetCameraTransform;
            foreach (var state in captured.Values)
                if (state.Controller != null) state.Controller.Initialize(camera);
        }

        /// <returns>True only when at least one live resolved component received this update.</returns>
        public bool Apply(BillboardUpdateInfo info)
        {
            // Native0x4DB4790: prefab hash -> its complete controller array; ONLY an
            // absent prefab hash tries the standalone component-name dictionary.
            if (!prefabs.TryGetValue(info.nodeHash, out var targets)
                && !named.TryGetValue(info.nodeHash, out targets)) return false;
            bool applied = false;
            foreach (var controller in targets.Controllers)
            {
                if (controller == null) continue;
                // Native0x4DB4950: manual writes LOCAL rotation and disables automatic
                // LateUpdate; automatic just enables and leaves rotation to that owner.
                controller.enabled = !info.enableManualAngle;
                if (info.enableManualAngle) controller.CachedTransform.localRotation = info.manualRotation;
                captured[controller].Written = true;
                applied = true;
            }
            return applied;
        }

        // Port lifecycle policy for replay/worksheet replacement. Native destroys its
        // stage; restore borrowed component state instead. Not a per-frame missing-key reset.
        public void Reset()
        {
            foreach (var state in captured.Values)
            {
                if (state.Controller != null && state.Written)
                {
                    state.Controller.transform.localRotation = state.LocalRotation;
                    state.Controller.enabled = state.Enabled;
                }
                state.Written = false;
            }
        }

        public void Clear()
        {
            Reset();
            foreach (var state in captured.Values)
                if (state.Controller != null) state.Controller.TargetCameraTransform = state.PreviousCamera;
            prefabs.Clear(); named.Clear(); captured.Clear();
        }
    }
}
