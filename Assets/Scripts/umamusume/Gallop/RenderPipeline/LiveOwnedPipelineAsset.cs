using System.Reflection;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Transient session asset. Stock URP OnDisable invokes global pipeline cleanup even when
    // destroying an unregistered temporary asset; dispose only this asset's renderer instances.
    public sealed class LiveOwnedPipelineAsset : UniversalRenderPipelineAsset
    {
        private static readonly MethodInfo DestroyOwned = typeof(UniversalRenderPipelineAsset).GetMethod(
            "DestroyRenderers", BindingFlags.Instance | BindingFlags.NonPublic);

        public void ReleaseOwnedRenderers()
        {
            if (DestroyOwned == null) throw new System.NotSupportedException("URP renderer disposal API changed.");
            DestroyOwned.Invoke(this, null);
        }

        protected override void OnDisable() { ReleaseOwnedRenderers(); }
        protected override void OnValidate() { }
    }
}
