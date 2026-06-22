using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Depth-based atmospheric fog (the look the GlobalFog channel is meant to produce). Unity's RenderSettings
    // fog is inert on this stage because every loaded shader is `...NoFog`, so this custom pass fogs the scene
    // by camera depth instead — far geometry (crowd / lanterns / dome) fades into the dimmed fog colour, close
    // characters stay clear. Live-scoped: only runs while Active (set by Director.ApplyGlobalFog), on a post
    // Game camera; disabled in Director.ExitLive. Params are driven 1:1 from the decoded fog keys.
    public sealed class GlobalFogRenderFeature : ScriptableRendererFeature
    {
        public static bool  Active   = false;
        public static Color FogColor = new Color(0.03f, 0.03f, 0.06f, 1f); // already dimmed on the CPU
        public static int   FogMode  = 1;     // 0 Linear, 1 Exponential, 2 Exp2
        public static float Density  = 0.011f; // decoded expDensity
        public static float Start    = 0f;
        public static float End      = 300f;
        // Clamp so the far plane never fully replaces the scene with the tint (keeps depth readable). TUNING.
        // RETUNED 2026-06-21 (R2-E, user "light behind missing"): 0.85 over-darkened the distant festival
        // lanterns to near-black, killing the warm-bokeh backdrop the game shows behind the lead. 0.5 keeps the
        // night atmosphere but lets the bright/emissive lanterns survive the fog and glow. Verify vs the game.
        public static float MaxFactor = 0.5f;

        public static void SetParams(int mode, Color dimmedColor, float density, float start, float end)
        {
            FogMode = mode; FogColor = dimmedColor; Density = density; Start = start; End = end; Active = true;
        }
        public static void Disable() { Active = false; }

        [SerializeField] private Shader shader;
        private Material _material;
        private GlobalFogPass _pass;

        public override void Create()
        {
            if (shader == null) shader = Shader.Find("Hidden/Gallop/GlobalFog");
            _material = (shader != null) ? CoreUtils.CreateEngineMaterial(shader) : null;
            _pass = new GlobalFogPass(_material)
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            // Skip the MultiCamera inset cameras — they show a flat solid-colour matte (BgColor); fogging it
            // toward the dim haze turns the inset background gray. (Inset = char-on-solid-colour, no atmosphere.)
            if (MultiCameraCompositeRenderFeature.IsInsetCamera(cam.camera)) return;
            // Skip the main camera during a char-on-solid-colour SHOWCASE section (fog would gray its matte).
            if (cam.camera == MultiCameraCompositeRenderFeature.ShowcaseCamera) return;
            _pass.ConfigureInput(ScriptableRenderPassInput.Depth);
            renderer.EnqueuePass(_pass);
        }

        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref readonly var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            if (MultiCameraCompositeRenderFeature.IsInsetCamera(cam.camera)) return;
            // Skip the main camera during a char-on-solid-colour SHOWCASE section (fog would gray its matte).
            if (cam.camera == MultiCameraCompositeRenderFeature.ShowcaseCamera) return;
            _pass.SetSource(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            _pass?.Dispose();
            CoreUtils.Destroy(_material);
        }

        // -------------------------------------------------------------------------
        private sealed class GlobalFogPass : ScriptableRenderPass
        {
            private readonly Material _mat;
            private RTHandle _source;
            private RTHandle _scratch;

            private static readonly int IdColor   = Shader.PropertyToID("_FogColor");
            private static readonly int IdMode    = Shader.PropertyToID("_FogMode");
            private static readonly int IdDensity = Shader.PropertyToID("_FogDensity");
            private static readonly int IdStart   = Shader.PropertyToID("_FogStart");
            private static readonly int IdEnd     = Shader.PropertyToID("_FogEnd");
            private static readonly int IdMaxF    = Shader.PropertyToID("_FogMaxFactor");

            public GlobalFogPass(Material mat) { _mat = mat; }
            public void SetSource(RTHandle src) { _source = src; }

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var desc = renderingData.cameraData.cameraTargetDescriptor;
                desc.msaaSamples = 1;
                desc.depthBufferBits = 0;
                RenderingUtils.ReAllocateIfNeeded(ref _scratch, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_GlobalFogScratch");
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_mat == null || _source == null || _source.rt == null) return;
                _mat.SetColor(IdColor,   GlobalFogRenderFeature.FogColor);
                _mat.SetFloat(IdMode,    GlobalFogRenderFeature.FogMode);
                _mat.SetFloat(IdDensity, GlobalFogRenderFeature.Density);
                _mat.SetFloat(IdStart,   GlobalFogRenderFeature.Start);
                _mat.SetFloat(IdEnd,     GlobalFogRenderFeature.End);
                _mat.SetFloat(IdMaxF,    GlobalFogRenderFeature.MaxFactor);

                var cmd = CommandBufferPool.Get("GlobalFog");
                Blitter.BlitCameraTexture(cmd, _source, _scratch, _mat, 0);
                Blitter.BlitCameraTexture(cmd, _scratch, _source);
                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                CommandBufferPool.Release(cmd);
            }

            public void Dispose()
            {
                _scratch?.Release();
                _scratch = null;
            }
        }
    }
}
