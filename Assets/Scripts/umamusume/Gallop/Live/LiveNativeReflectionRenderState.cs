using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    /// <summary>
    /// Conditional ownership of the native reflection render globals. The session itself
    /// never writes GL.invertCulling. Commands restore the incoming cull state rather than
    /// assuming false, and never overwrite a later foreign shader-global write.
    /// </summary>
    public sealed class LiveNativeReflectionRenderState
    {
        static readonly int Invert = Shader.PropertyToID("_GlobalInvertCulling");
        static readonly int Draw = Shader.PropertyToID("_DrawObjectPassData");
        static readonly int Scale = Shader.PropertyToID("_ScaleBiasRt");
        readonly bool previousCulling;
        readonly float previousInvert;
        readonly Vector4 previousDraw, previousScale;
        float appliedInvert;
        Vector4 appliedDraw, appliedScale;
        bool began, wroteDraw, restored;
        public bool PreviousCulling => previousCulling;
        public LiveNativeReflectionRenderState()
        {
            previousCulling = GL.invertCulling; previousInvert = Shader.GetGlobalFloat(Invert);
            previousDraw = Shader.GetGlobalVector(Draw); previousScale = Shader.GetGlobalVector(Scale);
        }
        public void Begin(CommandBuffer command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (began || restored) throw new InvalidOperationException("Reflection render-state scope has already begun.");
            began = true; appliedInvert = 1f;
            command.SetInvertCulling(true); command.SetGlobalFloat(Invert, appliedInvert);
        }
        public void SetDraw(CommandBuffer command, bool opaque, bool flipped)
        {
            if (!began || restored) throw new InvalidOperationException("Reflection render-state scope is not active.");
            appliedDraw = new Vector4(0, 0, 0, opaque ? 1 : 0);
            appliedScale = flipped ? new Vector4(-1, 1, -1, 1) : new Vector4(1, 0, 1, 1);
            command.SetGlobalVector(Draw, appliedDraw); command.SetGlobalVector(Scale, appliedScale); wroteDraw = true;
        }
        public void Restore(CommandBuffer command)
        {
            if (restored) return; restored = true;
            if (!began) return;
            // SRP can defer Begin until after Restore records its commands. Pair winding
            // unconditionally; the CPU global may still contain the pre-mirror value.
            command.SetInvertCulling(previousCulling);
            float current = Shader.GetGlobalFloat(Invert);
            if (current.Equals(appliedInvert) || current.Equals(previousInvert))
                command.SetGlobalFloat(Invert, previousInvert);
            if (!wroteDraw) return;
            Vector4 draw = Shader.GetGlobalVector(Draw), scale = Shader.GetGlobalVector(Scale);
            if (draw.Equals(appliedDraw) || draw.Equals(previousDraw)) command.SetGlobalVector(Draw, previousDraw);
            if (scale.Equals(appliedScale) || scale.Equals(previousScale)) command.SetGlobalVector(Scale, previousScale);
        }
    }
}
