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
        // Clamp on the depth-fog lerp weight. The DECODED shader has NO clamp — fogFactor=exp(-depth·density) alone
        // gates it (the far DOME fully fogs to the colour; near geometry barely). RAISED 2026-06-24 (0.5 → 0.9) now
        // that the fog colour is the AUTHENTIC FULL colour (was pre-dimmed dark navy): the old 0.5 only fogged the
        // dome HALFway so its navy zenith stayed dark (the "weird oval"); 0.9 lets the far dome lift to the blue/
        // violet atmosphere + kills the oval, while the depth gradient (density 0.010) keeps NEAR lanterns/chars
        // bright (they barely fog). The earlier "0.85 over-darkened lanterns" was with the DIMMED dark colour;
        // with the full lighter colour the far lanterns TINT toward atmosphere, not blacken. Runtime-tunable; verify.
        // 2026-06-24: RE-EVALUATED for the real HEIGHT fog. The old 0.9 was a band-aid clamping the uniform depth
        // fog so it didn't over-blue the whole sky; with correct height fog the upper sky is unfogged by
        // construction, so this can be 1.0 (faithful, no clamp). Runtime-tunable; lower keeps more scene through.
        public static float MaxFactor = 1.0f;

        // Half-space HEIGHT + distance fog params (decoded GlobalFog DXBC program 3). 1083 is height-only.
        public static float Height = 10f;       // FH (key.height)
        public static float HeightDensity = 0f; // key.heightDensity (may be negative)
        public static float StartDistance = 0f; // key.startDistance
        public static float IsHeight = 1f;      // 0/1 (key.isHeight)
        public static float IsDistance = 0f;    // 0/1 (key.isDistance)

        public static void SetParams(int mode, Color dimmedColor, float density, float start, float end,
            bool isHeight, float height, float heightDensity, bool isDistance, float startDistance)
        {
            FogMode = mode; FogColor = dimmedColor; Density = density; Start = start; End = end;
            IsHeight = isHeight ? 1f : 0f; Height = height; HeightDensity = heightDensity;
            IsDistance = isDistance ? 1f : 0f; StartDistance = startDistance;
            Active = true;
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
            if (LiveCameraBloomOwner.OwnsPostIdentity(cam.camera)) return;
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
            if (LiveCameraBloomOwner.OwnsPostIdentity(cam.camera)) return;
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
            private static readonly int IdHeight  = Shader.PropertyToID("_FogHeight");
            private static readonly int IdHDens   = Shader.PropertyToID("_FogHeightDensity");
            private static readonly int IdIsHgt   = Shader.PropertyToID("_FogIsHeight");
            private static readonly int IdStartD  = Shader.PropertyToID("_FogStartDistance");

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
                _mat.SetFloat(IdHeight,  GlobalFogRenderFeature.Height);
                _mat.SetFloat(IdHDens,   GlobalFogRenderFeature.HeightDensity);
                _mat.SetFloat(IdIsHgt,   GlobalFogRenderFeature.IsHeight);
                _mat.SetFloat(IdStartD,  GlobalFogRenderFeature.StartDistance);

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
