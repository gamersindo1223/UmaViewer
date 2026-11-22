using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimateToUnity
{
    internal sealed class AnBannerEffect : IDisposable
    {
        readonly GameObject root;
        readonly ParticleSystem[] roots;
        readonly double trigger;
        readonly float lifetime;
        float last = -1;
        Matrix4x4 previousFrame;
        public AnBannerEffect(GameObject prefab, Gallop.FlashActionPlayer.ActionParameter action, Transform parent,
            string sortingLayer, int sortingOffset, double labelTime, int layer, Action<string> warn)
        {
            if (prefab == null) throw new InvalidOperationException("Native eff_in particle prefab missing: " + action.InstantiatePrefabPath);
            if (action.InstantiatePrefabParticleStopTime != 0
                || !string.IsNullOrEmpty(action.InstantiatePrefabParticleStopLinkMotionLabel)
                || (action.InstantiatePrefabParticleStopParameterList?.Count ?? 0) != 0)
                throw new NotSupportedException("Linked native particle stop actions are outside the banner subset.");
            trigger = labelTime + action.InstantiatePrefabDelayTime;
            lifetime = action.InstantiatePrefabLifeTime;
            // Native ActionInstantiate 0x4564B50 resets the effect ROOT TRS, preserves descendants,
            // and replaces renderer order unless the action explicitly requests additional offsets.
            var staging = new GameObject("Native banner effect staging"); staging.SetActive(false);
            try
            {
                root = UnityEngine.Object.Instantiate(prefab, staging.transform);
                root.name = prefab.name;
                root.transform.localPosition = action.InstantiatePrefabPositionOffset;
                root.transform.localRotation = Quaternion.identity; root.transform.localScale = Vector3.one;
                foreach (var transform in root.GetComponentsInChildren<Transform>(true)) transform.gameObject.layer = layer;
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.sortingLayerName = sortingLayer;
                    renderer.sortingOrder = sortingOffset + action.InstantiatePrefabSortingOrderOffset
                        + (action.InstantiatePrefabIsAdditionalOffset ? renderer.sortingOrder : 0);
                    foreach (var material in renderer.sharedMaterials)
                        if (material != null && (material.shader == null || !material.shader.isSupported))
                            warn?.Invoke("Native banner effect material is unsupported by the active pipeline: " + material.name);
                }
                var systems = root.GetComponentsInChildren<ParticleSystem>(true);
                var top = new List<ParticleSystem>();
                foreach (var system in systems)
                {
                    var main = system.main; main.playOnAwake = false;
                    system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    // Manual replay fixes the instance's seed once, not the shared prefab or a content random seed.
                    if (system.useAutoRandomSeed) { uint seed = system.randomSeed; system.useAutoRandomSeed = false; system.randomSeed = seed; }
                    var ancestor = system.transform.parent; bool nested = false;
                    while (ancestor != null && ancestor != root.transform.parent)
                    {
                        if (ancestor.GetComponent<ParticleSystem>() != null) { nested = true; break; }
                        ancestor = ancestor.parent;
                    }
                    if (!nested) top.Add(system);
                }
                roots = top.ToArray();
                root.SetActive(false); root.transform.SetParent(parent, false);
            }
            catch { if (root != null) AnBannerText.Destroy(root); throw; }
            finally { AnBannerText.Destroy(staging); }
        }
        public void SetTime(float elapsed)
        {
            float local = (float)(elapsed - trigger);
            bool active = local >= 0 && (lifetime <= 0 || local < lifetime);
            root.SetActive(active);
            if (!active)
            {
                if (last >= 0) foreach (var system in roots) system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                last = -1; return;
            }
            // October GachaFlashActionHolder.CreateAdd0x35ABF40 passes
            // isApplyScaleToParticle=false. ActionInstantiate0x49DB810 therefore
            // preserves particle transforms, regardless of scalingMode; Local-mode
            // particle sizes are world units, not Flash pixels scaled a second time.
            // World-space particles must follow this camera-space presentation, not leave trails as the cut camera moves.
            Matrix4x4 frame = root.transform.localToWorldMatrix;
            bool restart = last < 0 || local < last || frame != previousFrame;
            if (!restart && local == last) return;
            // Incremental while stationary (e.g. WaitTap), absolute restart after rewind/projection motion.
            // This avoids resimulating an ever-growing elapsed time on every held frame.
            foreach (var system in roots) system.Simulate(restart ? local : local - last, true, restart, false);
            last = local; previousFrame = frame;
        }
        public void Dispose()
        {
            if (root == null) return;
            root.SetActive(false); AnBannerText.Destroy(root);
        }
    }
}
