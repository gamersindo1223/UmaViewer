using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using Gallop.Live.ShaderParam;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Native Stage.StartShaderParam/UpdateBgColor1, borrowing current material slots.</summary>
    public sealed class LiveStageRuntimeAmbient : IDisposable
    {
        static readonly int AmbientHash = LiveBgColor2Evaluator.NameHash("BgBL");
        readonly ShaderParamController controller;
        readonly ShaderParamVector4 ambient, timer;
        readonly ShaderParamVector4[] previousVectors, installedVectors;
        readonly Vector4 oldAmbient;
        readonly LiveShaderGlobalScope globals;
        readonly bool ownsGlobals;
        readonly List<RendererMaterialLease> materials = new List<RendererMaterialLease>();
        readonly Dictionary<Material, Vector4> originals = new Dictionary<Material, Vector4>();
        Vector4 appliedAmbient;
        bool disposed, wroteAmbient;
        public bool HasAuthoredAmbient => ambient != null;
        public Vector4 Ambient => ambient != null ? ambient.Param : default;

        public LiveStageRuntimeAmbient(ShaderParamController controller, IEnumerable<Renderer> renderers,
            Action<Material> translate = null, LiveShaderGlobalScope globals = null)
        {
            this.controller = controller;
            if (controller == null) return; // Native ambient gate is the authored parameter, not a default white value.
            this.globals = globals ?? new LiveShaderGlobalScope(); ownsGlobals = globals == null;
            previousVectors = controller.m_ShaderParamVector;
            foreach (var value in previousVectors ?? Array.Empty<ShaderParamVector4>())
                if (value != null && value.Name == "_AmbientColor") { ambient = value; break; }
            if (ambient != null) oldAmbient = ambient.Param;
            timer = new ShaderParamVector4 { Name = "_LocalTimer", Param = Vector4.zero };
            try
            {
                this.globals.Register(controller);
                // Stage.StartShaderParam0x4DB0F2A starts the new timer before AddShaderParam.
                // Global publication thereafter belongs to the generic changed-only Update.
                controller.StartParameter(timer);
                controller.AddShaderParam(timer);
                installedVectors = controller.m_ShaderParamVector;
                var seen = new HashSet<Renderer>();
                if (renderers != null) foreach (var renderer in renderers)
                {
                    if (renderer == null || LiveLoadedModelParts.IsPropOwned(renderer)
                        || LiveNativeEffectSession.IsOwnedRenderer(renderer) || LiveNativeCrowdSession.IsOwnedRenderer(renderer)
                        || !seen.Add(renderer)) continue;
                    bool hasAmbient = false;
                    //0x4DB0F6D..118B tests EVERY shared slot, but0x4DB4371 writes
                    // renderer.GetMaterial() (the FIRST slot), even for a match in a later slot.
                    foreach (var source in renderer.sharedMaterials)
                        if (source != null && source.HasProperty("_AmbientColor")) { hasAmbient = true; break; }
                    if (!hasAmbient || renderer.sharedMaterial == null) continue;
                    var lease = RendererMaterialLease.Acquire(renderer, 0); materials.Add(lease);
                    if (lease.IsFirstLease) translate?.Invoke(lease.Material);
                    if (lease.Material.HasProperty("_AmbientColor")) originals[lease.Material] = lease.Material.GetVector("_AmbientColor");
                }
            }
            catch { Dispose(); throw; }
        }
        public bool Apply(ref BgColor1UpdateInfo info)
        {
            if (disposed || ambient == null || info.TimelineNameHash != AmbientHash) return false;
            // October0x4DB420F..4261 uses all RGBA lanes times power, no luminance/gain.
            ambient.Param = (Vector4)(info.color * info.colorPower); appliedAmbient = ambient.Param; wroteAmbient = true;
            foreach (var lease in materials)
                if (lease.IsAlive && lease.Material.HasProperty("_AmbientColor")) lease.Material.SetVector("_AmbientColor", ambient.Param);
            return true;
        }
        public void Publish(float time)
        {
            if (disposed) return;
            if (timer != null)
            {
                // Stage.AlterUpdate0x4DA7BBC..BF8 only stores Param. The authored
                // ShaderParamController.Update publishes changed values in its own order.
                timer.Param = new Vector4(time * .05f, time, time + time, time * 3f);
            }
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            if (controller != null) globals?.Unregister(controller);
            if (ambient != null && wroteAmbient && ambient.Param.Equals(appliedAmbient)) ambient.Param = oldAmbient;
            if (controller != null && ReferenceEquals(controller.m_ShaderParamVector, installedVectors)) controller.m_ShaderParamVector = previousVectors;
            foreach (var pair in originals)
                if (pair.Key != null && wroteAmbient && pair.Key.GetVector("_AmbientColor").Equals(appliedAmbient))
                    pair.Key.SetVector("_AmbientColor", pair.Value);
            foreach (var lease in materials) lease.Dispose(); materials.Clear(); originals.Clear();
            if (ownsGlobals) globals?.Dispose();
        }
    }
}
