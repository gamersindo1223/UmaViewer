using Gallop.Live;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Native LensFlareRenderPass.Setup0x51194C0: mirror549, normal600. The renderer
    // session orders normal flares600 before main CC604 and final composition1000;
    // mirrors use549. Registrations belong to LiveFlareSession, not feature Create/Dispose.
    public sealed class NativeLensFlareRenderFeature : ScriptableRendererFeature
    {
        public const int MirrorEvent = 549, NormalEvent = 600;
        [SerializeField] private Shader shader;
        private Material _material;
        private FlarePass _pass;
        public override void Create()
        {
            CoreUtils.Destroy(_material);
            if (shader == null) shader = Resources.Load<Shader>("RenderPipeline/NativeLensFlare");
            if (shader == null) shader = Shader.Find("Gallop/3D/Bg/LensFlare");
            _material = shader != null ? CoreUtils.CreateEngineMaterial(shader) : null;
            if (_material != null) _material.enableInstancing = true;
            _pass = new FlarePass(_material);
        }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            var camera = renderingData.cameraData.camera;
            if (_material == null || !LiveFlareSession.TryGet(camera, out var session)
                || !session.Manager.CanRender(camera)) return;
            if (session.HasPublishedTick) session.PrepareCamera(camera);
            _pass.renderPassEvent = (RenderPassEvent)(session.Manager.IsMirror(camera) ? MirrorEvent : NormalEvent);
            renderer.EnqueuePass(_pass);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (_pass != null) _pass.Source = renderer.cameraColorTargetHandle;
        }
        protected override void Dispose(bool disposing)
        {
            _pass = null; CoreUtils.Destroy(_material); _material = null;
            // Deliberately no global registry disposal: URP reconstructs renderers during live.
        }
        private sealed class FlarePass : ScriptableRenderPass
        {
            private readonly Material _material;
            public RTHandle Source;
            public FlarePass(Material material) { _material = material; }
            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                // Native549 may resolve/rebind the target after URP SetupRenderPasses.
                // Acquire the current attachment at execution rather than the former MSAA surface.
                Source = renderingData.cameraData.renderer.cameraColorTargetHandle;
                var camera = renderingData.cameraData.camera;
                if (_material == null || Source == null || !LiveFlareSession.TryGet(camera, out var session)
                    || !session.Manager.CanRender(camera)) return;
                var cmd = CommandBufferPool.Get("NativeLensFlare");
                try
                {
                    CoreUtils.SetRenderTarget(cmd, Source);
                    // Camera pixelRect can be non-origin; rendering into an RTHandle scales the
                    // viewport, not the geometry/atlas. Use the renderer's actual pixel rectangle.
                    MultiCameraCompositeRenderFeature.CurrentImage(ref renderingData, Source, out var viewport);
                    cmd.SetViewport(viewport);
                    session.Manager.RecordGeometry(cmd, camera, _material, renderingData.cameraData.GetViewMatrix(),
                        renderingData.cameraData.GetProjectionMatrix(), RenderSettings.fog, RenderSettings.fogDensity);
                    context.ExecuteCommandBuffer(cmd);
                }
                finally { CommandBufferPool.Release(cmd); }
            }
        }
    }
}
