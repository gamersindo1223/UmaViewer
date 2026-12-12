using System;
using System.Collections.Generic;

namespace Gallop.RenderPipeline
{
    public static class LiveNativePostExtensionOrder
    {
        // RegisterPass0x50D2D70 is the tie order; Parameter.RenderPassEvent is primary.
        // Main LiveImageEffect.Initialize0x3DDE040 changes Lens602 and Vortex603 only.
        public static void CollectLateEvents(LiveNativePostExtensionState state, List<int> destination)
        {
            destination.Clear();
            if(state==null || state.Released || !state.CameraState.IsEffectCamera) return;
            void Add(bool enabled, int value)
            {
                if (!enabled || value <= 550) return;
                for (int i = 0; i < destination.Count; i++)
                {
                    if (destination[i] == value) return;
                    if (destination[i] > value) { destination.Insert(i, value); return; }
                }
                destination.Add(value);
            }
            Add(state.Quality.SunShafts && state.SunShafts.Enabled,state.SunShafts.RenderEvent);
            Add(state.Quality.IndirectLightShafts && state.LightShafts.Enabled,state.LightShafts.RenderEvent);
            Add(state.Vortex.Enabled,state.Vortex.RenderEvent);Add(state.Hatching.IsValid,state.Hatching.RenderEvent);
            Add((state.Quality.Fluctuation || state.Fluctuation.DisableGraphicSettings) && state.Fluctuation.Enabled,state.Fluctuation.RenderEvent);
            Add(state.Quality.LensDistortion && state.LensDistortion.IsValid,state.LensDistortion.RenderEvent);
            Add(state.Quality.ChromaticAberration && state.Chromatic.Enabled,state.Chromatic.RenderEvent);
            Add(state.Quality.ToneCurve && state.ToneCurve.Enabled,state.ToneCurve.RenderEvent);
            Add(state.Quality.Exposure && state.Exposure.Enabled,state.Exposure.RenderEvent);
            Add(state.Quality.RainSplash && state.Edge.Enabled,state.Edge.RenderEvent);
        }
        public static int[] LateEvents(LiveNativePostExtensionState state)
        {
            if(state==null || state.Released || !state.CameraState.IsEffectCamera)return Array.Empty<int>();
            var events = new List<int>(8);
            CollectLateEvents(state, events);
            return events.Count == 0 ? Array.Empty<int>() : events.ToArray();
        }
        public static IReadOnlyList<string> Native550Order { get; } = Array.AsReadOnly(new[]{
            "GlobalFog","SunShafts","TransmittedLight","IndirectLightShafts","Vortex","PreScreenMakeup",
            "DofDiffusionBloomOverlay","TiltShift","Hatching","RadialBlur","Fluctuation","LensDistortion",
            "ChromaticAberration","ToneCurve","Exposure","ColorCorrection","RainSplash"
        });
    }
}
