using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Faithful port of the game's MultiCameraComposite (split-screen inset compositing) as a custom URP
    // feature. Each inset MultiCamera renders the scene from its viewpoint into a feature-owned HDR
    // RenderTexture; this feature then composites each active inset over the FINAL graded/bloomed live
    // frame through the decoded rolled-wedge mask shader (Hidden/Gallop/MultiCameraComposite). It runs at
    // AfterRenderingPostProcessing (event 600) — post is done, but URP's final blit (1000) hasn't, so the
    // captured cameraColorTargetHandle is the valid intermediate to draw over.
    //
    // The mask geometry param (_Transform) is binary-EXACT (LiveTimelineControl.BuildMultiCameraTransform,
    // from the decoded AlterUpdate_MultiCameraPosition 0x49E7EE0 + maskType->base-angle 0x49FB5B0); the
    // shader math mirrors the decoded dxasm. Live-scoped: only runs while Active (set by
    // LiveTimelineControl when an inset is enabled, cleared on a non-enabled frame / Director.ExitLive),
    // and ONLY on the live output camera — the inset cameras are also Game+post cameras and must not
    // re-composite. So the model viewer is unaffected.
    public sealed class MultiCameraCompositeRenderFeature : ScriptableRendererFeature
    {
        public const int MaxInsets = 4;

        public struct InsetState
        {
            public Vector4 transform;     // _Transform (x,y=maskOffset, z=centre turns, w=half-angle turns)
            public int     lineType;      // DivideLineType: 0 Fade pass / 1 Color pass
            public Color   lineColor;
            public float   lineThickness;
            public float   lineAntialiasing;
            public float   fadeValue;     // authored per-key fade opacity
            public bool    active;

            // MultiCameraComposite.AfterRenderingCallback, old Windows RVA 0x49A6440:
            // the native callback skips the whole draw at zero opacity, including divider pixels.
            public bool IsDrawable => active && fadeValue > 0f;
        }

        // ---- live-scoped state, written per-frame by the timeline dispatcher ----
        public static bool   Active     = false;
        public static Camera MainCamera = null;                         // live output cam (informational)
        public static Camera ShowcaseCamera = null;                     // active main cam during a char-on-colour
                                                                        // showcase section — GlobalFog skips it
        public static readonly InsetState[] Insets = new InsetState[MaxInsets];

        // Runtime diagnostic — updated by the pass so the gate/execute path can be inspected from the editor.
        public static string DebugStatus = "(idle)";

        // The feature OWNS the inset RTs (centralises blit + release); the control assigns the returned RT
        // to its inset camera's targetTexture.
        private static readonly RenderTexture[] _insetRT = new RenderTexture[MaxInsets];

        public static RenderTexture EnsureInsetRT(int i, int width, int height)
        {
            if (i < 0 || i >= MaxInsets) return null;
            width = Mathf.Max(1, width); height = Mathf.Max(1, height);
            var rt = _insetRT[i];
            if (rt == null || rt.width != width || rt.height != height)
            {
                if (rt != null) ReleaseInset(i);
                rt = new RenderTexture(width, height, 24, RenderTextureFormat.DefaultHDR)
                {
                    name = "_MultiCameraInset" + i
                };
                rt.Create();
                _insetRT[i] = rt;
            }
            return rt;
        }

        public static RenderTexture GetInsetRT(int i) => (i >= 0 && i < MaxInsets) ? _insetRT[i] : null;

        // Fade-end crossing flags keep parameter updates alive, not the final composite.
        public static void RefreshActiveState(Camera mainCamera)
        {
            Active = false;
            for (int i = 0; i < MaxInsets; i++) Active |= Insets[i].active;
            MainCamera = Active ? mainCamera : null;
        }

        // Mark all insets inactive (keeps RTs for reuse). Split-screen off this frame / mid-burst exit.
        public static void Disable()
        {
            for (int i = 0; i < MaxInsets; i++) Insets[i].active = false;
            Active = false;
            MainCamera = null;
        }

        private static void ReleaseInset(int index)
        {
            var target = _insetRT[index];
            if (target == null) return;
            foreach (var camera in Object.FindObjectsOfType<Camera>(true))
                if (camera.targetTexture == target) camera.targetTexture = null;
            target.Release();
            CoreUtils.Destroy(target);
            _insetRT[index] = null;
        }

        // Full teardown — release the inset RTs (Director.ExitLive), so the model viewer is unaffected.
        public static void ReleaseAll()
        {
            for (int i = 0; i < MaxInsets; i++)
            {
                Insets[i].active = false;
                ReleaseInset(i);
            }
            Active = false;
            MainCamera = null;
        }

        [SerializeField] private Shader shader;
        private Material[] _materials;          // one per inset (multi-blit last-write-wins on a shared mat)
        private CompositePass _pass;

        public override void Create()
        {
            if (shader == null) shader = Shader.Find("Hidden/Gallop/MultiCameraComposite");
            _materials = new Material[MaxInsets];
            if (shader != null)
                for (int i = 0; i < MaxInsets; i++) _materials[i] = CoreUtils.CreateEngineMaterial(shader);
            _pass = new CompositePass(_materials)
            {
                renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing
            };
        }

        // An inset camera renders the scene into one of our inset RTs — it must NOT re-composite. This is a
        // timing-independent gate (no dependence on resolving the live output camera each frame): the
        // composite runs on every other Game+post camera (during a live, that is just the active output cam).
        // Public so other live features (e.g. GlobalFog) can SKIP the inset cameras.
        public static bool IsInsetCamera(Camera cam)
        {
            var tt = cam != null ? cam.targetTexture : null;
            if (tt == null) return false;
            for (int i = 0; i < MaxInsets; i++) if (GetInsetRT(i) == tt) return true;
            return false;
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || _materials == null) return;
            ref var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            if (IsInsetCamera(cam.camera)) return;                        // skip the inset cameras
            renderer.EnqueuePass(_pass);
        }

        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (!Active || _materials == null) return;
            ref readonly var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            if (IsInsetCamera(cam.camera)) return;
            _pass.SetSource(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            _pass?.Dispose();
            if (_materials != null)
                for (int i = 0; i < _materials.Length; i++) CoreUtils.Destroy(_materials[i]);
        }

        // -------------------------------------------------------------------------
        private sealed class CompositePass : ScriptableRenderPass
        {
            private readonly Material[] _mats;
            private RTHandle _source;
            private readonly MaterialPropertyBlock _properties = new MaterialPropertyBlock();
            private static readonly int IdSource = Shader.PropertyToID("_BlitTexture");
            private static readonly int IdScaleBias = Shader.PropertyToID("_BlitScaleBias");

            private static readonly int IdTransform = Shader.PropertyToID("_Transform");
            private static readonly int IdLineColor = Shader.PropertyToID("_LineColor");
            private static readonly int IdLineThick = Shader.PropertyToID("_LineThickness");
            private static readonly int IdLineAA    = Shader.PropertyToID("_LineAntialiasing");
            private static readonly int IdFade      = Shader.PropertyToID("_FadeValue");

            public CompositePass(Material[] mats) { _mats = mats; }
            public void SetSource(RTHandle src) { _source = src; }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                // URP 14 PostProcessPass swaps camera color targets before event 600. The handle
                // captured in SetupRenderPasses is no longer the image used by the final blit.
                _source = renderingData.cameraData.renderer.cameraColorTargetHandle;
                if (_mats == null || _source == null || _source.rt == null)
                {
                    DebugStatus = $"Execute SKIP: mats={_mats!=null} source={_source!=null} srcRt={(_source!=null && _source.rt!=null)}";
                    return;
                }
                int composited = 0;
                var cmd = CommandBufferPool.Get("MultiCameraComposite");
                try
                {
                    for (int i = 0; i < MaxInsets; i++)
                    {
                        var state = Insets[i];
                        if (!state.IsDrawable) continue;
                        var material = _mats[i];
                        var texture = GetInsetRT(i);
                        if (material == null || texture == null) continue;

                        // RTHandles.Alloc(RenderTexture) owns the texture in Core 14. A draw property
                        // block borrows it without destroying an inset camera's target on disposal.
                        _properties.Clear();
                        _properties.SetTexture(IdSource, texture);
                        _properties.SetVector(IdScaleBias, new Vector4(1f, 1f, 0f, 0f));
                        _properties.SetVector(IdTransform, state.transform);
                        _properties.SetColor(IdLineColor, state.lineColor);
                        _properties.SetFloat(IdLineThick, state.lineThickness);
                        _properties.SetFloat(IdLineAA, state.lineAntialiasing);
                        _properties.SetFloat(IdFade, state.fadeValue);
                        CoreUtils.SetRenderTarget(cmd, _source);
                        CoreUtils.DrawFullScreen(cmd, material, _properties, Mathf.Clamp(state.lineType, 0, 1));
                        composited++;
                    }
                    context.ExecuteCommandBuffer(cmd);
                    DebugStatus = $"Execute on '{renderingData.cameraData.camera.name}' src={_source.rt.width}x{_source.rt.height} composited={composited}";
                }
                finally
                {
                    CommandBufferPool.Release(cmd);
                }
            }

            public void Dispose() { _source = null; }
        }
    }
}
