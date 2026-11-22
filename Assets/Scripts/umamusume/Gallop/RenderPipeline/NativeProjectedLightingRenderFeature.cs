using Gallop.Live;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // ProjectorFeature.Create0x50D3F21 uses event300 (AfterRenderingOpaques), not an
    // invented fullscreen/post composite. Receivers are actual meshes with their real depth.
    public sealed class NativeProjectedLightingRenderFeature : ScriptableRendererFeature
    {
        private ProjectorPass _pass;
        public override void Create() { _pass = new ProjectorPass { renderPassEvent = RenderPassEvent.AfterRenderingOpaques }; }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (LiveProjectedLightingSession.TryGet(renderingData.cameraData.camera, out var session) && session.ProjectorCount > 0)
                renderer.EnqueuePass(_pass);
        }
        protected override void Dispose(bool disposing) { _pass = null; } // session owns registrations and receiver material leases.
        private sealed class ProjectorPass : ScriptableRenderPass
        {
            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (!LiveProjectedLightingSession.TryGet(renderingData.cameraData.camera, out var session)) return;
                var cmd = CommandBufferPool.Get("NativeProjectedLighting");
                try { session.Record(cmd, renderingData.cameraData.camera); context.ExecuteCommandBuffer(cmd); }
                finally { CommandBufferPool.Release(cmd); }
            }
        }
    }
}
