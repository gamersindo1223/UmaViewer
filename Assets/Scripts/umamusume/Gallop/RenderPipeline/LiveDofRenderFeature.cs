using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Reconstruction of the game's live DOF (PostDiffusionDofBloom_Rich). The game's model is a
    // UNIFORM blur + per-pixel CoC LERP:
    //
    //   Pass 0 CoC       : full-res (scene.rgb, coc.a) — coc from Linear01Depth (DXBC .3/.12/.13)
    //   Pass 1 Downsample: box downsample (also the level-to-level step when BlurLevels > 1)
    //   Pass 2/3 Blur    : separable 9-tap gaussian (DXBC .9/.10 weights; H/V steps from BlurBltMixed)
    //   Pass 4 Composite : lerp(scene, blurred, coc) (DXBC .8: `mad r0, r1.w, blurred-scene, scene`)
    //
    // ===================== FINAL DECODED MODEL (three revisions this file went through) ==============
    // 1. Taps: PrepareDofParam (RVA 0x4B98C40) writes uniform slot 181 = {1/width, 1/height}, so the
    //    game's `mul r0.xz, cb0[150].xxxx, l(1,0,2,0)` places taps at +-1..+-4 TEXELS — a NARROW kernel.
    //    A wide stride subsamples instead of averaging and PASSES the stride frequency: the 26-texel
    //    comb (`maxCoC/(4*iters)`) produced a bright-dot lattice (reproduced 2026-10-09).
    // 2. Blur extent: DECODED from BlurBltMixed (RVA 0x4B92910) — the authored dofBlurType is 1 = Mixed
    //    in 48/50 keys. Its two passes step in UV: H = spread/aspect*0.001953125, V = spread*(1/288)
    //    (landscape). At spread 1.75/1080p that is +-15 px H, +-26 px V at the outermost tap — moderate,
    //    not frame-wide. The old extent `maxCoC/2` (315 working px) was NEVER decoded (CalculateMaxCoc's
    //    body is not in the index; its stub says `/* NEEDS.md */`) and washed the background flat.
    // 3. CoC space: program 3's `mad cb0[23].xy ; div 1/x` IS Unity's Linear01Depth = d/far (grows with
    //    distance). An intermediate revision inverted it (far/d), which flipped every sign and saturated
    //    the CoC to 1 everywhere; the original used metres (dimensionally meaningless). All CoC terms
    //    now live in 0..1 d/far: focal01 = focus/(far-near), planeZ = focal01 + forcalSize*0.5/(far-near),
    //    scale = 1/(focal01*smoothness).
    //
    // Provenance: decoded_windows/RenderPipeline/DofDiffusionBloomOverlayPass.cs (BlurBlt RVA 0x4B92D10,
    //             BlurBltMixed 0x4B92910, BlurBltDisc 0x4B92380, PrepareDofParam 0x4B98C40),
    //             _dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionDofBloom_Rich.{3,8,9,10,12,13}.txt
    //             UNVERIFIED (see not_working.md HANDOFF): range = far-near inference; the Mixed passes'
    //             own DXBC programs (uniform slot 178) not identified — .9/.10 weights assumed.
    public sealed class LiveDofRenderFeature : ScriptableRendererFeature
    {
        // ---- live-scoped config, driven by Director.ApplyDOF ----
        public static bool Active = false;
        public static float FocusDistance = 10f;
        public static float MaxCoC = 0f;       // spread * workingHeight (pixels) — only a "blur authored?" gate now
        public static float BlurSpread = 0f;   // authored blurSpread; drives BlurBltMixed's UV step (decoded)
        public static float FocalSize = 30f;   // authored forcalSize (sharp-band width, world units)
        public static float Smoothness = 0.5f; // authored dofSmoothness (kept for parity/debug)
        public static float ForegroundSize = 0.1f; // authored dofForegroundSize — caps the in-front CoC
        // Ramp scale, applied on top of the decoded 1/(focal01*smoothness) in 0..1 d/far space.
        // SetParams re-applies FocusDistance/FocalSize/Smoothness every frame, so none of them can be
        // probed at runtime — this static is NOT touched by SetParams, which makes it the one live-tunable
        // instrument for the ramp's steepness. 1.0 = the raw decoded value.
        public static float CoCScale = 1.0f;
        // DECODED 2026-10-11: the extent is now exact (WeightedBlur taps +-1/+-2.5/+-4 step, steps from
        // BlurBltMixed) — 1.0 = the game. The 0.5 calibration is superseded; kept as a live knob only.
        public static float BlurRadiusScale = 1.0f; // 1.0 = the decoded BlurBltMixed mapping
        // Number of downsample levels in the blur chain. 1 = the game's single H+V pass (BlurBltMixed);
        // >1 splits the SAME UV reach across more, denser levels (support = 4*step*(2^levels - 1)).
        public static int   BlurLevels = 1;
        // The game's DOF working resolution. DECODED from PrepareDofParam (RVA 0x4B98C40): the pass
        // stores its work size as half the screen (offsets 320/324), and when the quality setting's
        // BlurResolutionMode == 3 it OVERRIDES that to a fixed 640x360 (or 360x640 in portrait).
        // This matters because CalculateMaxCoc scales the CoC by the WORKING height, not the screen's:
        // with the game's 360-px buffer, spread 1.75 gives maxCoC = 630 px across a 360-tall buffer
        // (the blur spans the buffer). Computing it against the 1080-px screen instead gave 1890 and
        // made the frame unreadably soft (t=12.111: port STAGE 1243 vs reference 210).
        public static int   WorkingWidth  = 640;
        public static int   WorkingHeight = 360;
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
            // CalculateMaxCoc (RVA 0x4B931A0): maxCoC = spread * screenHeight — where screenHeight is the
            // DOF WORKING buffer's height (640x360), NOT the display resolution. See WorkingHeight.
            MaxCoC = blurSpread * WorkingHeight;
            BlurSpread = blurSpread;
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
            // Hard cap on the downsample chain (the buffers are allocated up front).
            public const int MaxLevels = 8;

            private readonly Material _mat;
            private RTHandle _source;
            private RTHandle _full;     // full-res single-sample composite scratch
            private RTHandle _cocRT;    // full-res: scene.rgb + coc.a
            private readonly RTHandle[] _levelA = new RTHandle[MaxLevels]; // each level's ping-pong pair
            private readonly RTHandle[] _levelB = new RTHandle[MaxLevels];

            private static readonly int IdFocus    = Shader.PropertyToID("_FocusDistance");
            private static readonly int IdFocalZ   = Shader.PropertyToID("_FocalZ");
            private static readonly int IdBgScale  = Shader.PropertyToID("_BgScale");
            private static readonly int IdFgScale  = Shader.PropertyToID("_FgScale");
            private static readonly int IdFgCap    = Shader.PropertyToID("_FgCap");
            private static readonly int IdFarClip  = Shader.PropertyToID("_FarClip");
            private static readonly int IdBlurStepHV = Shader.PropertyToID("_BlurStepHV");
            private static readonly int IdSrcTexel = Shader.PropertyToID("_SrcTexel");
            private static readonly int IdMaxCoC   = Shader.PropertyToID("_MaxCoC");
            private static readonly int IdDebug    = Shader.PropertyToID("_DebugMode");
            private static readonly int IdCocTex   = Shader.PropertyToID("_CocTex");
            private static readonly int IdBlurTex  = Shader.PropertyToID("_BlurTex");

            public LiveDofPass(Material mat) { _mat = mat; }
            public void SetSource(RTHandle src) { _source = src; }

            // Diagnostic counters — see Execute. EnqueueCount counts AddRenderPasses acks,
            // EarlyReturnCount counts Execute calls that bailed on a null input, ExecuteCount counts
            // full runs. Read them from outside to locate where the pass stops.
            public static int EnqueueCount;
            public static int EarlyReturnCount;
            public static int ExecuteCount;
            // Identity of the target the pass actually writes into, captured during Execute. Compared
            // against the camera's own color target to detect a stale/mismatched handle.
            public static string SourceInfo = "";
            public static int LastFrameCount = -1;
            // The per-level tap steps actually used last frame (working-pixel units), for verification:
            // these are what must stay ~1 texel and must NOT be a single wide stride.
            public static string LastSteps = "";

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var desc = renderingData.cameraData.cameraTargetDescriptor;
                desc.msaaSamples = 1;
                desc.depthBufferBits = 0;
                // Full-res single-sample scratch for the composite (see the pass-4 comment in Execute:
                // blitting a custom material straight into the MSAA camera color silently no-ops).
                RenderingUtils.ReAllocateIfNeeded(ref _full, desc, FilterMode.Bilinear,
                    TextureWrapMode.Clamp, name: "_LiveDofFull");
                // _cocRT carries the CoC in its ALPHA channel (FragCoc: half4(scene, coc)). The camera
                // descriptor is B10G11R11_UFloatPack32 — NO alpha — so every alpha read returned 1.0 and
                // the whole frame took 100% blur (CoC debug view = flat grey). Measured 2026-10-09 at
                // t=10.353 after the reciprocal-space CoC fix: map still flat. Needs a real alpha format.
                var cocDesc = desc;
                cocDesc.graphicsFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat;
                RenderingUtils.ReAllocateIfNeeded(ref _cocRT, cocDesc, FilterMode.Bilinear,
                    TextureWrapMode.Clamp, name: "_LiveDofCoc");

                // Working buffer at the GAME's DOF resolution (640x360, decoded — see WorkingHeight), then
                // HALVED per level. ALPHA FORMAT is mandatory: the decoded WeightedBlur weights every
                // sample by its own coc, so the working chain carries coc in alpha end to end
                // (B10G11R11 has no alpha — the same trap _cocRT hit).
                var lvlDesc = desc;
                lvlDesc.graphicsFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat;
                int w = Mathf.Max(1, LiveDofRenderFeature.WorkingWidth);
                int h = Mathf.Max(1, LiveDofRenderFeature.WorkingHeight);
                for (int k = 0; k < MaxLevels; k++)
                {
                    lvlDesc.width  = Mathf.Max(1, w);
                    lvlDesc.height = Mathf.Max(1, h);
                    RenderingUtils.ReAllocateIfNeeded(ref _levelA[k], lvlDesc, FilterMode.Bilinear,
                        TextureWrapMode.Clamp, name: "_LiveDofLvlA" + k);
                    RenderingUtils.ReAllocateIfNeeded(ref _levelB[k], lvlDesc, FilterMode.Bilinear,
                        TextureWrapMode.Clamp, name: "_LiveDofLvlB" + k);
                    w = Mathf.Max(4, w / 2);
                    h = Mathf.Max(4, h / 2);
                }
            }

            // Point the shader at `src` for the next blit. `_SrcTexel` is the tap unit base, so it MUST
            // be the source's own texel size — this is the game's cb0[150]. Set via the CommandBuffer,
            // not Material.SetVector: a CPU-side set is immediate and not command-buffer recorded, so
            // every blit in one Execute would read the final value (the trap the bloom feature documents).
            private void SetSrc(CommandBuffer cmd, RTHandle src)
            {
                if (src == null || src.rt == null) return;
                cmd.SetGlobalVector(IdSrcTexel, new Vector4(1f / Mathf.Max(1, src.rt.width),
                                                            1f / Mathf.Max(1, src.rt.height),
                                                            src.rt.width, src.rt.height));
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                // Execution counters (diagnostic, 2026-10-08). AddRenderPasses vs Execute vs the early
                // return each increment a different counter, so a single read after a render says exactly
                // where the pass stops. This exists because every guard reads as satisfied from outside
                // while the output stays byte-identical with the pass on and off.
                EnqueueCount++;
                if (_mat == null || _source == null || _source.rt == null) { EarlyReturnCount++; return; }
                ExecuteCount++;
                // Record the target identity + frame so a read-back can prove which RT this pass writes
                // into and whether it changes between frames.
                {
                    var rt = _source.rt;
                    SourceInfo = $"{rt.name}|{rt.width}x{rt.height}|frame={Time.frameCount}";
                }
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

                // ---- CoC model, in the SHADER'S RECIPROCAL DEPTH SPACE ------------------------
                // DXBC program 3 computes `inv = 1/Linear01Depth` = far/d, then
                //     coc = saturate((inv - planeZ) * scale).
                // Everything below is therefore in that same normalised reciprocal space, NOT metres.
                // (Feeding metres here made `(inv - planeZ)` positive for every pixel and saturated the
                // CoC to 1 everywhere — the full-frame blur reproduced 2026-10-09.)
                //
                //   invF   = far / focus                      the reciprocal-space focal distance
                //   planeZ = invF + (forcalSize*0.5)/far      PrepareDofParam v30 (v11 = far)
                //   scale  = 1/(invF * smoothness)             v25 = focalDist01*param[64]; 1/v25
                // forcalSize is authored SIGNED (1083 carries -9.62 and -5). Used as authored: the
                // 0.5*forcalSize/far term is a small shift against invF (~69 at t=112), so the ramp
                // start stays positive and a negative value simply widens the sharp band.
                // CORRECTION 2026-10-09 (later): the "reciprocal far/d" derivation above is WRONG. Program 3's
                // `mad cb0[23].xy ; div 1/x` is Unity's Linear01Depth = d/far (grows with distance), not
                // far/d. The CoC therefore lives in plain 0..1 d/far space:
                //   range   = far - near                         Hex-Rays shows `v11 = v5 - v5`: two camera
                //                                                getter calls (sub_185821B10/D20) = far - near
                //   focal01 = focusMetres / range                FocalDistance01 (RVA 0x4B952F0): viewport z / v11
                //   planeZ  = focal01 + forcalSize*0.5 / range   PrepareDofParam v30
                //   scale   = 1 / (focal01 * smoothness)         PrepareDofParam v25 = v12*param[64]; 1/v25
                // UNVERIFIED: that v11 is exactly (far - near). Confirm with the IDA disassembly of
                // 0x4B98C40 (database not opened this session: idb_open timed out at 30 s on the 1 GB .i64).
                float range   = Mathf.Max(far - near, 1e-3f);
                float focal01 = f / range;
                float planeZ  = focal01 + (s * 0.5f) / range;
                float smooth  = Mathf.Clamp(LiveDofRenderFeature.Smoothness, 1e-3f, 1f);
                // CoCScale stays the one live-tunable instrument on the ramp (SetParams re-applies every
                // other input each frame, so none of them can be probed at runtime).
                float scale   = LiveDofRenderFeature.CoCScale / Mathf.Max(focal01 * smooth, 1e-4f);
                float bgScale = scale;
                float fgScale = scale;
                // Foreground CAP (program 13: `mul r0.y, r0.y, cb0[164].y`). The authored
                // dofForegroundSize (1083: 0.1) limits how much the in-front geometry can blur, which is
                // what keeps the performer crisp while the stage behind washes out.
                float fgCap = Mathf.Clamp(LiveDofRenderFeature.ForegroundSize, 0f, 1f);

                // ---- Blur chain planning ------------------------------------------------------
                // The blur disc radius is maxCoC/2 working px. Radius comes from the DOWNSAMPLE CHAIN:
                // level k's kernel spans +-4 taps, and one level-k texel is 2^k level-0 texels, so the
                // accumulated support is  4 * step * (2^levels - 1)  in level-0 texels. Solving for the
                // step that reaches `totalTexels`:
                //     step = totalTexels / (4 * (2^levels - 1))
                // At the authored spread this lands ~1.25 texels at 6 levels. The step is expressed in
                // the CURRENT level's texels and the shader scales it by that level's _SrcTexel, so the
                // same number keeps every level's taps dense while the levels multiply the reach.
                //
                // The previous revision divided by (4 * levels) instead of 4*(2^levels - 1): that
                // over-stated the step by 2^levels/(2^levels-1) and, worse, was applied at a level count
                // too low to carry the radius, so the kernel degenerated into the sparse comb again
                // (measured baseStep = 19.69 texels at 4 levels — a lattice, not a blur).
                // ---- BLUR EXTENT: DECODED from BlurBltMixed (RVA 0x4B92910), 2026-10-09 (later) ----
                // The old extent `maxCoC/2` (= 315 working px = ~945 px at 1080p) was NEVER decoded:
                // CalculateMaxCoc's body is "NOT FOUND" in the index and the stub in
                // decoded_windows/RenderPipeline/DofDiffusionBloomOverlayPass.cs literally says
                // `return spread * screenHeight; /* NEEDS.md */`. It was 10-30x too wide, which averaged the
                // whole background to grey (measured t=41.481: crowd region lapvar 339 vs reference 47 with
                // the wide blur's colour wash; DOF-off 637).
                // The authored key's dofBlurType is 1 = Mixed (48 of 50 keys; the other two are 3 = BallBlur
                // and are not handled). BlurBltMixed's two passes step in UV by:
                //   H: v25 = (spread / (a1+312)) * 0.001953125      a1+312 = screenW/screenH  (1/512)
                //   V: v34 =  spread * (a1+316)                     a1+316 = 1/288 (0.0034722) if w>h
                //                                                            else 0.0010986  (0xF4)
                // so at spread 1.75, 1920x1080: H = 0.001923 UV, V = 0.006076 UV; with +-4 taps the kernel
                // spans +-0.0077 (H) / +-0.0243 (V) of the frame — a MODERATE blur, not a frame-wide wash.
                // UNVERIFIED: the Mixed passes sample programs that read uniform slot 178, not the
                // cb0[150] programs (.9/.10) this shader copies the weights from. The weights are reused as
                // an assumption. Next step: identify which DXBC programs the slot-178 passes use.
                float screenAspect = (float)renderingData.cameraData.cameraTargetDescriptor.width /
                                     Mathf.Max(1, renderingData.cameraData.cameraTargetDescriptor.height);
                float spread       = LiveDofRenderFeature.BlurSpread * LiveDofRenderFeature.BlurRadiusScale;
                float stepUvH      = spread / Mathf.Max(screenAspect, 1e-3f) * 0.001953125f;
                float stepUvV      = spread * (screenAspect > 1f ? 0.0034722222f : 0.0010986328f);
                int   levels       = Mathf.Clamp(LiveDofRenderFeature.BlurLevels, 1, MaxLevels);
                // BlurLevels > 1 subdivides the SAME UV reach across more, denser levels
                // (support = 3 * step * (2^levels - 1) in the decoded +-1/+-2.5/+-4-step kernel).
                float levelDiv     = Mathf.Pow(2f, levels) - 1f;
                float stepUvHUsed  = stepUvH / levelDiv;
                float stepUvVUsed  = stepUvV / levelDiv;
                float totalTexels  = 4f * stepUvH * (float)Mathf.Max(1, LiveDofRenderFeature.WorkingWidth);   // for the LastSteps readout

                _mat.SetFloat(IdFocus,    f);
                _mat.SetFloat(IdFocalZ,   planeZ);        // reciprocal-space ramp START (far/d units)
                _mat.SetFloat(IdBgScale,  bgScale);
                _mat.SetFloat(IdFgScale,  fgScale);
                _mat.SetFloat(IdFgCap,    fgCap);
                _mat.SetFloat(IdFarClip,  far);
                _mat.SetVector(IdBlurStepHV, new Vector4(stepUvHUsed, stepUvVUsed, 0f, 0f)); // frame-fraction UVs
                _mat.SetFloat(IdMaxCoC,   LiveDofRenderFeature.MaxCoC);
                _mat.SetFloat(IdDebug,    LiveDofRenderFeature.DebugMode);
                LastSteps = $"spread={spread:F2} levels={levels} uvH={stepUvHUsed:F5} uvV={stepUvVUsed:F5} Hspan={3f*stepUvH*1920f:F0}px Vspan={3f*stepUvV*1080f:F0}px@1080p (taps +-1/+-2.5/+-4 step)";

                var cmd = CommandBufferPool.Get("LiveDof");
                // 0: full-res CoC alpha (scene.rgb + coc.a)
                Blitter.BlitCameraTexture(cmd, _source, _cocRT, _mat, 0);
                // 1: full-res -> level 0 box downsample
                SetSrc(cmd, _cocRT);
                Blitter.BlitCameraTexture(cmd, _cocRT, _levelA[0], _mat, 1);
                // 2/3: separable gaussian, ping-pong WITHIN each level, then box-downsample to the next.
                // Every level runs at the SAME texel step, so each successive level doubles the world-space
                // support — the radius accumulates linearly while the taps stay dense.
                for (int k = 0; k < levels; k++)
                {
                    SetSrc(cmd, _levelA[k]);
                    Blitter.BlitCameraTexture(cmd, _levelA[k], _levelB[k], _mat, 2); // horizontal
                    SetSrc(cmd, _levelB[k]);
                    Blitter.BlitCameraTexture(cmd, _levelB[k], _levelA[k], _mat, 3); // vertical
                    if (k + 1 < levels)
                    {
                        SetSrc(cmd, _levelA[k]);
                        Blitter.BlitCameraTexture(cmd, _levelA[k], _levelA[k + 1], _mat, 1); // downsample
                    }
                }
                // 4: composite lerp(scene, blurred, coc) into a NON-MSAA scratch, then copy to the camera.
                //
                // WHY THE SCRATCH (found 2026-10-08): the camera color target is
                // `_CameraColorAttachmentA_..._UFloatPack32_Tex2D_MSAA4x` — MSAA-resolved and a packed
                // 10/11-bit format. Blitting a custom material straight into it silently produced NO
                // change: the pass ran (ExecuteCount proved 3 calls/frame with 0 early returns), set all
                // its uniforms, and the frame stayed byte-identical — including with DebugMode=2, which
                // forces a fully flat output. The sibling features (bloom, fog) avoid this by compositing
                // into their own single-sample RT first, then copying. Doing the same here is what makes
                // the DOF visible at all.
                cmd.SetGlobalTexture(IdCocTex, _cocRT);
                cmd.SetGlobalTexture(IdBlurTex, _levelA[levels - 1]);
                Blitter.BlitCameraTexture(cmd, _cocRT, _full, _mat, 4);
                Blitter.BlitCameraTexture(cmd, _full, _source);

                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                CommandBufferPool.Release(cmd);
            }

            public void Dispose()
            {
                _cocRT?.Release(); _cocRT = null;
                _full?.Release();  _full  = null;
                for (int k = 0; k < MaxLevels; k++)
                {
                    _levelA[k]?.Release(); _levelA[k] = null;
                    _levelB[k]?.Release(); _levelB[k] = null;
                }
            }
        }
    }
}
