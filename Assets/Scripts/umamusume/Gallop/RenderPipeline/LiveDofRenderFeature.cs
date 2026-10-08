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
        public static float ForegroundSize = 0.1f; // authored dofForegroundSize — caps the in-front CoC
        public static float BlurRadiusScale = 1.0f; // 1.0 = decoded maxCoC/32 mapping
        public static int   BlurIterations  = 3;    // ping-pong rounds of the decoded 9-tap kernel
        // Debug views (0 = normal). 1 = show the CoC map, 2 = force full blur. See LiveDof.shader pass 4:
        // a silent depth-binding failure is otherwise indistinguishable from "the pass does nothing".
        public static float DebugMode = 0f;
        public static float NearClip = 0.8f;   // camera near plane (authored camera key)
        public static float FarClip  = 900f;   // camera far plane
        public static void Enable() { Active = true; }
        public static void Disable() { Active = false; }

        public static void SetParams(float focusDistance, float blurSpread, float focalSize,
            float smoothness, float foregroundSize, float nearClip, float farClip)
        {
            FocusDistance = focusDistance;
            MaxCoC = blurSpread * Screen.height;
            FocalSize = focalSize;
            Smoothness = smoothness;
            ForegroundSize = foregroundSize;
            NearClip = nearClip;
            FarClip = farClip;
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
            private static readonly int IdFocalZ   = Shader.PropertyToID("_FocalZ");
            private static readonly int IdBgScale  = Shader.PropertyToID("_BgScale");
            private static readonly int IdFgScale  = Shader.PropertyToID("_FgScale");
            private static readonly int IdFgCap    = Shader.PropertyToID("_FgCap");
            private static readonly int IdBlurStep = Shader.PropertyToID("_BlurStep");
            private static readonly int IdBlurTexel= Shader.PropertyToID("_BlurTexel");
            private static readonly int IdSrcTexel = Shader.PropertyToID("_SrcTexel");
            private static readonly int IdMaxCoC   = Shader.PropertyToID("_MaxCoC");
            private static readonly int IdDebug    = Shader.PropertyToID("_DebugMode");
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

                // Linear 0..1 depth model (the game's program-3 form). focalZ / band are in the same
                // 0..1 space the shader computes with Linear01Depth. Use the ACTUAL camera clip planes
                // (not the authored fallbacks): Linear01Depth uses the camera's own near/far, so a
                // mismatch silently rescales every CoC (the live camera here is near=1 far=900).
                var unityCam = renderingData.cameraData.camera;
                float near = Mathf.Max(unityCam != null ? unityCam.nearClipPlane : LiveDofRenderFeature.NearClip, 1e-3f);
                float far  = Mathf.Max(unityCam != null ? unityCam.farClipPlane  : LiveDofRenderFeature.FarClip, near + 1e-3f);
                float f    = Mathf.Clamp(LiveDofRenderFeature.FocusDistance, near, far);
                float s    = Mathf.Max(LiveDofRenderFeature.FocalSize, 1e-3f);

                float focalZ  = (f - near) / (far - near);
                // DECODED — the exact cb0[140] vector uploaded by PrepareDofParam (RVA 0x4B98C40).
                // The _mm_shuffle_ps chain (v28->v32->v33->v34->v43) resolves to:
                //     cb0[140] = (scale, scale, focalPlaneZ, default)
                // where
                //     v25         = focalZ * DofSmoothness
                //     scale       = 1 / v25            (sub_1837E7380 decoded: a1/a2, zero-guarded)
                //     focalPlaneZ = focalZ + (DofFocalSize / (far-near)) * 0.5
                // and program 3 applies  coc = saturate((Linear01Depth - cb0[140].z) * cb0[140].y).
                //
                // The ramp therefore STARTS at focalPlaneZ (focal plane + half the authored forcalSize):
                // everything CLOSER than that is exactly sharp. Passing the bare focalZ here instead
                // blurred the character's own body (measured CoC 0.45 at the feet while the reference
                // keeps the whole figure crisp — centre cell 747 vs 144).
                float bandHalf = Mathf.Clamp(s * 0.5f / (far - near), 1e-7f, 1f);
                float focalPlaneZ = focalZ + bandHalf;
                float smooth = Mathf.Clamp(LiveDofRenderFeature.Smoothness, 1e-3f, 1f);
                float scale = 1f / Mathf.Max(focalZ * smooth, 1e-7f);
                float bgScale = scale;   // behind the ramp start
                float fgScale = scale;   // in front (same family — program 13 uses cb0[140].x there too)
                // Foreground CAP (program 13: `mul r0.y, r0.y, cb0[164].y`). The authored
                // dofForegroundSize (1083: 0.1) limits how much the foreground can blur, which is what
                // keeps the performer crisp while the stage behind washes out. Values > 1 would blur the
                // foreground MORE than the background; the authored range is 0..1.
                float fgCap = Mathf.Clamp(LiveDofRenderFeature.ForegroundSize, 0f, 1f);
                // Per-iteration step: the total blur radius is maxCoC/2 full-res px = maxCoC/8 quarter-res
                // texels; split across BlurIterations ping-pong rounds so each round's 9-tap kernel stays
                // dense (a single giant-step pass aliases instead of blurring).
                float totalTexels = LiveDofRenderFeature.MaxCoC * LiveDofRenderFeature.BlurRadiusScale / 8f;
                int   iters = Mathf.Clamp(LiveDofRenderFeature.BlurIterations, 1, 8);
                float blurStep = Mathf.Max(totalTexels / (4f * iters), 0.5f);  // ±4 kernel span per round

                _mat.SetFloat(IdFocus,    f);
                _mat.SetFloat(IdFocalZ,   focalPlaneZ);   // ramp START (decoded cb0[140].z), not the focus point
                _mat.SetFloat(IdBgScale,  bgScale);
                _mat.SetFloat(IdFgScale,  fgScale);
                _mat.SetFloat(IdFgCap,    fgCap);
                _mat.SetFloat(IdBlurStep, blurStep);
                _mat.SetFloat(IdMaxCoC,   LiveDofRenderFeature.MaxCoC);
                _mat.SetFloat(IdDebug,    LiveDofRenderFeature.DebugMode);
                if (_blurA != null && _blurA.rt != null)
                {
                    _mat.SetVector(IdBlurTexel, new Vector4(1f / Mathf.Max(1, _blurA.rt.width),
                                                            1f / Mathf.Max(1, _blurA.rt.height),
                                                            _blurA.rt.width, _blurA.rt.height));
                }
                // _SrcTexel is what the PREFILTER samples: pass 1 reads _cocRT (full res) and writes the
                // quarter-res working buffer. Blit.hlsl leaves _BlitTexture_TexelSize unpopulated for
                // camera-texture blits, so without this the prefilter's 4-tap box read at zero offset.
                if (_source != null && _source.rt != null)
                {
                    _mat.SetVector(IdSrcTexel, new Vector4(1f / Mathf.Max(1, _source.rt.width),
                                                           1f / Mathf.Max(1, _source.rt.height),
                                                           _source.rt.width, _source.rt.height));
                }

                var cmd = CommandBufferPool.Get("LiveDof");
                // 0: full-res CoC alpha (scene.rgb + coc.a)
                Blitter.BlitCameraTexture(cmd, _source, _cocRT, _mat, 0);
                // 1: quarter-res prefilter
                Blitter.BlitCameraTexture(cmd, _cocRT, _blurA, _mat, 1);
                // 2/3: separable gaussian (game's 9-tap kernel), ping-pong `iters` times
                for (int k = 0; k < iters; k++)
                {
                    Blitter.BlitCameraTexture(cmd, _blurA, _blurB, _mat, 2);
                    Blitter.BlitCameraTexture(cmd, _blurB, _blurA, _mat, 3);
                }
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
