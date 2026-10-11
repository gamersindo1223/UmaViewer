using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Post-DOF overlay for the 2D-style gag effects (emoji discs, the face-gag marks: eye/ear/namida/face).
    //
    // WHY THIS EXISTS (both symptoms reported 2026-10-09 at t≈104-109):
    //   1. "emojis got blurred like bg" — the gag sprites are transparent quads; they never write into
    //      _CameraDepthTexture, so LiveDof's CoC pass reads the depth BEHIND them and the composite
    //      applies the background's blur to them. In the game they stay sharp over a defocused
    //      background (reference perframe/ref/r_0104.png — same beat, same lyric line).
    //   2. "see thru" — the face-gag marks rendered in the transparent queue over the hands; with the
    //      game's depth-correct result the hands must occlude them.
    // The game's own order places its overlay work after the DofDiffusionBloom composite
    // (ScreenOverlayRender lives INSIDE DofDiffusionBloomOverlayPass, after the effects), so the
    // faithful structure is: draw these sprites AFTER the post chain, depth-tested against the camera
    // depth that is still bound (hands occlude them), NOT blurred by DOF, NOT touched by URP volume post.
    //
    // MECHANISM: LiveEffectController moves the spawned emoji/attack/piyo effects to the "LivePostFx"
    // layer (29) and registers their renderers here. LiveTimelineControl.GameCullingMask strips bit 29
    // from every camera key's mask so the normal forward pass never draws them (no double draw, no DOF).
    // This pass then draws the registered renderers explicitly after URP post.
    public sealed class LivePostFxRenderFeature : ScriptableRendererFeature
    {
        public static bool Active = false;

        private LivePostFxPass _pass;

        public override void Create()
        {
            _pass = new LivePostFxPass
            {
                renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || Gallop.Live.LiveEffectController.PostFxRenderers.Count == 0) return;
            ref var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            renderer.EnqueuePass(_pass);
        }

        protected override void Dispose(bool disposing) { }

        private sealed class LivePostFxPass : ScriptableRenderPass
        {
            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                var renderers = Gallop.Live.LiveEffectController.PostFxRenderers;
                if (renderers.Count == 0) return;

                var cmd = CommandBufferPool.Get("LivePostFxOverlay");
                // Explicit draws: these renderers are culled out of the camera's mask, so the normal
                // pipeline never draws them. DrawRenderer bypasses culling; skip dead/inactive entries
                // (the registry is only cleaned on live exit).
                for (int i = 0; i < renderers.Count; i++)
                {
                    var r = renderers[i];
                    if (r == null || !r.gameObject.activeInHierarchy || !r.enabled) continue;
                    var mats = r.sharedMaterials;
                    if (mats == null) continue;
                    for (int m = 0; m < mats.Length; m++)
                    {
                        if (mats[m] == null) continue;
                        cmd.DrawRenderer(r, mats[m], 0);
                    }
                }
                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                CommandBufferPool.Release(cmd);
            }
        }
    }
}
