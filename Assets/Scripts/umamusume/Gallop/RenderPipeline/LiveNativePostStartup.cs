using System;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    public static class LiveNativePostStartup
    {
        // LiveImageEffect.Initialize0x3DDE040 calls base, then changes ONLY auto-disable
        // in the combined parameters (+0x1CB = ImageEffectParam+0x1B0+0x1B).
        // Director.InitializeCamera0x4D2680B/+0x18 and0x4D2681D/+0x1A writes its two gates.
        // No bloom .85/10/3, no diffusion enable, no color grade comes from that native path.
        public static void InitializeMain(LiveCameraPostState state, bool directorBloomEnabled, bool directorDofEnabled,
            float authoredMaxFocalSize)
        {
            if (state == null || state.Released || state.Role != LivePostCameraRole.Main)
                throw new ArgumentException("InitializeMain requires the explicit main source owner.", nameof(state));
            state.Dof = LivePostDof.NativeDefault();
            state.Dof.AutoDisable = true;
            state.Dof.Enabled = directorDofEnabled;
            // Director.GetMaxForcalSize0x4D244B0 / Data.maxForcalSize floor, not a song constant.
            state.Dof.MaxFocalSize = Mathf.Max(30, authoredMaxFocalSize);
            state.Bloom = LiveMultiCameraBloomEvaluator.NativeDefault();
            state.Bloom.IsEnableBloom = directorBloomEnabled;
            state.ColorCorrection = LiveNativeColorCurves.NativeDefault();
            state.PreColorCorrection = LiveNativeColorCurves.NativeDefault();
            for (int i = 0; i < LiveCameraPostState.FilmCount; i++) state.Films[i] = LivePostFilm.NativeDefault();
            state.InvalidateHistory();
        }
    }
}
