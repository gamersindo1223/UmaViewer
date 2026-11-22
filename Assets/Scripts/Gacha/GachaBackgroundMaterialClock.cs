using System;
using System.Collections.Generic;
using UnityEngine;

// October CutInBgModel.SetTime0x4F6C120 -> RenderUtils.SetFloat0x50D78E0:
// property68 (_AppTime) belongs to every background mesh material, not only Seaside.
public sealed class GachaBackgroundMaterialClock : IDisposable
{
    sealed class Target
    {
        public Renderer Renderer;
        public MaterialPropertyBlock Wide;
        public MaterialPropertyBlock[] Slots;
    }
    readonly List<Target> targets = new List<Target>();
    readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
    static readonly int AppTime = Shader.PropertyToID("_AppTime");
    bool disposed;

    public GachaBackgroundMaterialClock(GameObject root)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
        {
            var target = new Target { Renderer = renderer, Wide = new MaterialPropertyBlock(),
                Slots = new MaterialPropertyBlock[renderer.sharedMaterials.Length] };
            renderer.GetPropertyBlock(target.Wide);
            for (int i = 0; i < target.Slots.Length; i++)
            {
                target.Slots[i] = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(target.Slots[i], i);
            }
            targets.Add(target);
        }
    }

    public void SetTime(float time)
    {
        if (disposed) return;
        if (float.IsNaN(time) || float.IsInfinity(time)) throw new ArgumentOutOfRangeException(nameof(time));
        foreach (var target in targets)
        {
            var renderer = target.Renderer;
            if (renderer == null) continue;
            renderer.GetPropertyBlock(block);
            block.SetFloat(AppTime, time);
            renderer.SetPropertyBlock(block);
            // Nonempty material slots shadow the renderer-wide block. Merge them too;
            // leave empty slots empty so later wide overrides still take effect.
            for (int i = 0; i < renderer.sharedMaterials.Length; i++)
            {
                renderer.GetPropertyBlock(block, i);
                if (block.isEmpty) continue;
                block.SetFloat(AppTime, time);
                renderer.SetPropertyBlock(block, i);
            }
        }
    }

    public void Reset()
    {
        if (disposed) return;
        foreach (var target in targets)
        {
            if (target.Renderer == null) continue;
            target.Renderer.SetPropertyBlock(target.Wide.isEmpty ? null : target.Wide);
            int count = Math.Min(target.Slots.Length, target.Renderer.sharedMaterials.Length);
            for (int i = 0; i < count; i++)
                target.Renderer.SetPropertyBlock(target.Slots[i].isEmpty ? null : target.Slots[i], i);
        }
    }

    public void Dispose()
    {
        if (disposed) return;
        Reset(); disposed = true;
    }
}
