using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // A logical image view, not an allocation-sized rectangle. Source addressing includes active
    // viewport, RTHandle padding and explicit platform flip; callers must not apply a second flip.
    public readonly struct LiveMonitorImageView
    {
        public readonly RenderTargetIdentifier Target;
        public readonly Vector2Int Size;
        public readonly Vector4 ScaleBias;
        public LiveMonitorImageView(RenderTargetIdentifier target, Vector2Int size, Vector4 scaleBias)
        {
            if (size.x <= 0 || size.y <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            Target = target; Size = size; ScaleBias = scaleBias;
        }
        public static LiveMonitorImageView Full(RenderTexture texture)
        {
            if (texture == null) throw new ArgumentNullException(nameof(texture));
            return new LiveMonitorImageView(texture, new Vector2Int(texture.width, texture.height), LiveMonitorMaterialMath.IdentityUV);
        }
        public static LiveMonitorImageView Viewport(RenderTargetIdentifier target, Vector2Int allocation,
            RectInt viewport, bool flipY = false)
        {
            if (allocation.x <= 0 || allocation.y <= 0 || viewport.width <= 0 || viewport.height <= 0
                || viewport.x < 0 || viewport.y < 0 || viewport.xMax > allocation.x || viewport.yMax > allocation.y)
                throw new ArgumentOutOfRangeException(nameof(viewport));
            float sx = (float)viewport.width / allocation.x, sy = (float)viewport.height / allocation.y;
            float ox = (float)viewport.x / allocation.x, oy = (float)viewport.y / allocation.y;
            return new LiveMonitorImageView(target, new Vector2Int(viewport.width, viewport.height),
                new Vector4(sx, flipY ? -sy : sy, ox, flipY ? oy + sy : oy));
        }
        public LiveMonitorImageView Crop(Vector4 logicalCrop)
        {
            return new LiveMonitorImageView(Target, Size, new Vector4(ScaleBias.x * logicalCrop.x,
                ScaleBias.y * logicalCrop.y, ScaleBias.z + ScaleBias.x * logicalCrop.z,
                ScaleBias.w + ScaleBias.y * logicalCrop.w));
        }
    }

    public static class LiveMonitorImageCopy
    {
        // Use the same URP procedural image addressing for capture, accumulation and native final
        // blend. No RTHandles.Alloc(existingRT): that wrapper would own a borrowed texture.
        private static readonly int Source = Shader.PropertyToID("_BlitTexture");
        private static readonly int ScaleBias = Shader.PropertyToID("_BlitScaleBias");
        public static void Record(CommandBuffer command, LiveMonitorImageView source,
            RenderTargetIdentifier destination, Rect viewport, Material material, int pass = 0, MaterialPropertyBlock properties = null)
        {
            if (command == null || material == null) throw new ArgumentNullException();
            command.SetGlobalTexture(Source, source.Target);
            var block = properties ?? new MaterialPropertyBlock();
            block.SetVector(ScaleBias, source.ScaleBias);
            command.SetRenderTarget(destination);
            command.SetViewport(viewport);
            CoreUtils.DrawFullScreen(command, material, block, pass);
        }
        public static Material CreateCopyMaterial()
        {
            var shader = Shader.Find("Hidden/Gallop/LiveMonitorCopy");
            if (shader == null || !shader.isSupported) throw new InvalidOperationException("Live monitor copy shader is unavailable.");
            return CoreUtils.CreateEngineMaterial(shader);
        }
    }
}
