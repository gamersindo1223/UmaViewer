using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Native textureAnimation/renderer callbacks borrow the ordinary stage's renderer-slot
    // clone. The older isolated target creates another clone and cannot be used here.
    public sealed class LiveStageRuntimeTextureTarget : ILiveTextureAnimationTarget
    {
        readonly RendererMaterialLease lease;
        readonly Dictionary<string, (Vector2 Scale, Vector2 Offset)> original = new Dictionary<string, (Vector2, Vector2)>(StringComparer.Ordinal);
        readonly HashSet<string> changed = new HashSet<string>(StringComparer.Ordinal);
        readonly string main;
        bool disposed;
        public LiveStageRuntimeTextureTarget(Renderer renderer, int slot)
        {
            lease = RendererMaterialLease.Acquire(renderer, slot);
            try
            {
                var material = lease.Material;
                foreach (var property in material.GetTexturePropertyNames())
                    original[property] = (material.GetTextureScale(property), material.GetTextureOffset(property));
                main = "_MainTex";
                if (material.shader != null)
                    for (int i = 0; i < material.shader.GetPropertyCount(); i++)
                        if ((material.shader.GetPropertyFlags(i) & ShaderPropertyFlags.MainTexture) != 0)
                        { main = material.shader.GetPropertyName(i); break; }
            }
            catch { lease.Dispose(); throw; }
        }
        public void BeginFrame() { } // Native retains other named textures; no per-frame restore.
        public bool Apply(TextureAnimationUpdateInfo info, bool forceMainTexture)
        {
            if (disposed || !lease.IsAlive) return false;
            string property = forceMainTexture || info.textureNameEmpty ? main : info.textureName;
            if (property == null || !original.ContainsKey(property) || !lease.Material.HasProperty(property)) return false;
            lease.Material.SetTextureScale(property, info.tiling);
            lease.Material.SetTextureOffset(property, LiveTextureRendererEvaluator.CalculateTextureOffset(info));
            changed.Add(property); return true;
        }
        public void Restore()
        {
            if (!lease.IsAlive) return;
            foreach (var property in changed)
            {
                var value = original[property];
                lease.Material.SetTextureScale(property, value.Scale); lease.Material.SetTextureOffset(property, value.Offset);
            }
            changed.Clear();
        }
        public void Dispose() { if (disposed) return; Restore(); disposed = true; lease.Dispose(); }
    }
}
