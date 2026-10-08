using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // 1:1 reconstruction of the game's live DOF (PostDiffusionDofBloom_Rich), replacing the earlier
    // per-pixel radius ring blur. The game's model is UNIFORM blur + per-pixel CoC LERP:
    //
    //   Pass 0 CoC      : full-res (scene.rgb, coc.a) — coc from reciprocal depth (DXBC .3/.12/.13)
    //   Pass 1 Prefilter: quarter-res box downsample (the game's DOWNSAMPLE pass)
    //   Pass 2/3 Blur   : separable 9-tap gaussian, the game's exact kernel (DXBC .9/.10)
    //   Pass 4 Composite: lerp(scene, blurred, coc) (DXBC .8: `mad r0, r1.w, blurred-scene, scene`)
    //
    // Why this matters: with the authored spread the game's blur radius is maxCoC/2 = up to ~950 px
    // at 1080p, which washes the whole frame toward its local average; the CoC lerp then restores
    // only the in-focus band. A per-pixel variable-radius kernel cannot produce that near-flat
    // reference (measured: ring model left 591 Laplacian variance where the reference has 24).
    //
    // Decoded inputs (source of truth):
    //   CalculateMaxCoc (RVA 0x4B931A0): maxCoC = blurSpread * screenHeight  [pixels]
    //   DofDiffusionBloomOverlayParam ctor: DofSmoothness 0.5, DofMaxBlurSpread 1.75 (authored saturates)
    //   PrepareDofParam (RVA 0x4B98C40): focal distance = distance(camera, focal target)
    //
    // Scale derivation (reconstruction — dimensionally exact, live-tunable):
    //   The CoC alpha is 1 at the edge of the authored sharp band (|d - f| = forcalSize):
    //     BgScale = 1/(1/f - 1/(f+s)) = f(f+s)/s      (behind the focal plane)
    //     FgScale = 1/(1/(f-s) - 1/f) = f(f-s)/s      (in front)
    //   Blur step: the gaussian kernel spans +-4 steps; the blur disc radius is maxCoC/2 full-res px;
    //     the working buffer is quarter-res => step = (maxCoC/2) / 4 / 4 = maxCoC/32 [q-res texels].
    //     BlurRadiusScale = 1.0 keeps this; it is a live knob, not an eyeballed fudge.
    public sealed class LiveDofRenderFeature : ScriptableRendererFeature
    {
        // ---- live-scoped config, driven by Director.ApplyDOF ----
        public static bool Active = false;
        public static float FocusDistance = 10f;
        public static float MaxCoC = 0f;       // spread * screenHeight (pixels)
        public static float FocalSize = 30f;   // authored forcalSize (sharp-band width, world units)
        public static float Smoothness = 0.5f; // authored dofSmoothness (kept for parity/debug)
        public static float BlurRadiusScale = 1.0f; // 1.0 = decoded maxCoC/32 mapping

        public static void Enable() { Active = true; }
        public static void Disable() { Active = false; }

        public static void SetParams(float focusDistance, float blurSpread, float focalSize,
            float smoothness, float nearClip, float farClip)
        {
            FocusDistance = focusDistance;
            MaxCoC = blurSpread * Screen.height;
            FocalSize = focalSize;
            Smoothness = smoothness;
            Active = true;
        }

        [SerializeField] private Shader shader;
        private Material _material;
        private LiveDofPass _pass;

        public override void Create()
        {
            if (shader == null) shader = Shader.Find("Hidden/Gallop/LiveDof");
            _material = (shader != null) ? CoreUtils.CreateEngineMaterial(shader) : null;
            _pass = new LiveDofPass(_material)
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            if (MultiCameraCompositeRenderFeature.IsInsetCamera(cam.camera)) return;
            if (cam.camera == MultiCameraCompositeRenderFeature.ShowcaseCamera) return;
            // Mutual exclusion with TiltShift (same guard as Director.ApplyDOF).
            if (TiltShiftRenderFeature.Active) return;
            _pass.ConfigureInput(ScriptableRenderPassInput.Depth);
            renderer.EnqueuePass(_pass);
        }

        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref readonly var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            if (MultiCameraCompositeRenderFeature.IsInsetCamera(cam.camera)) return;
            if (cam.camera == MultiCameraCompositeRenderFeature.ShowcaseCamera) return;
            _pass.SetSource(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            _pass?.Dispose();
            CoreUtils.Destroy(_material);
        }

        // -------------------------------------------------------------------------
        private sealed class LiveDofPass : ScriptableRenderPass
        {
            private readonly Material _mat;
            private RTHandle _source;
            private RTHandle _cocRT;    // full-res: scene.rgb + coc.a
            private RTHandle _blurA;    // quarter-res ping-pong
            private RTHandle _blurB;

            private static readonly int IdFocus    = Shader.PropertyToID("_FocusDistance");
            private static readonly int IdBgScale  = Shader.PropertyToID("_BgScale");
            private static readonly int IdFgScale  = Shader.PropertyToID("_FgScale");
            private static readonly int IdBlurStep = Shader.PropertyToID("_BlurStep");
            private static readonly int IdMaxCoC   = Shader.PropertyToID("_MaxCoC");
            private static readonly int IdCocTex   = Shader.PropertyToID("_CocTex");
            private static readonly int IdBlurTex  = Shader.PropertyToID("_BlurTex");

            public LiveDofPass(Material mat) { _mat = mat; }
            public void SetSource(RTHandle src) { _source = src; }

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var desc = renderingData.cameraData.cameraTargetDescriptor;
                desc.msaaSamples = 1;
                desc.depthBufferBits = 0;
                RenderingUtils.ReAllocateIfNeeded(ref _cocRT, desc, FilterMode.Bilinear,
                    TextureWrapMode.Clamp, name: "_LiveDofCoc");

                desc.width  = Mathf.Max(1, desc.width  / 4);
                desc.height = Mathf.Max(1, desc.height / 4);
                RenderingUtils.ReAllocateIfNeeded(ref _blurA, desc, FilterMode.Bilinear,
                    TextureWrapMode.Clamp, name: "_LiveDofBlurA");
                RenderingUtils.ReAllocateIfNeeded(ref _blurB, desc, FilterMode.Bilinear,
                    TextureWrapMode.Clamp, name: "_LiveDofBlurB");
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_mat == null || _source == null || _source.rt == null) return;
                if (LiveDofRenderFeature.MaxCoC < 0.01f) return; // no blur authored this frame

                float f = Mathf.Max(LiveDofRenderFeature.FocusDistance, 1e-3f);
                float s = Mathf.Max(LiveDofRenderFeature.FocalSize, 1e-3f);
                // CoC = 1 exactly at the edge of the authored sharp band (see class header).
                float bgScale = f * (f + s) / s;
                float fgScale = (f > s) ? f * (f - s) / s : 0f;
                float blurStep = LiveDofRenderFeature.MaxCoC * LiveDofRenderFeature.BlurRadiusScale / 32f;

                _mat.SetFloat(IdFocus,    f);
                _mat.SetFloat(IdBgScale,  bgScale);
                _mat.SetFloat(IdFgScale,  fgScale);
                _mat.SetFloat(IdBlurStep, blurStep);
                _mat.SetFloat(IdMaxCoC,   LiveDofRenderFeature.MaxCoC);

                var cmd = CommandBufferPool.Get("LiveDof");
                // 0: full-res CoC alpha (scene.rgb + coc.a)
                Blitter.BlitCameraTexture(cmd, _source, _cocRT, _mat, 0);
                // 1: quarter-res prefilter
                Blitter.BlitCameraTexture(cmd, _cocRT, _blurA, _mat, 1);
                // 2/3: separable gaussian (game's 9-tap kernel)
                Blitter.BlitCameraTexture(cmd, _blurA, _blurB, _mat, 2);
                Blitter.BlitCameraTexture(cmd, _blurB, _blurA, _mat, 3);
                // 4: composite lerp(scene, blurred, coc) back into the camera color
                cmd.SetGlobalTexture(IdCocTex, _cocRT);
                cmd.SetGlobalTexture(IdBlurTex, _blurA);
                Blitter.BlitCameraTexture(cmd, _cocRT, _source, _mat, 4);

                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                CommandBufferPool.Release(cmd);
            }

            public void Dispose()
            {
                _cocRT?.Release(); _cocRT = null;
                _blurA?.Release(); _blurA = null;
                _blurB?.Release(); _blurB = null;
            }
        }
    }
}
