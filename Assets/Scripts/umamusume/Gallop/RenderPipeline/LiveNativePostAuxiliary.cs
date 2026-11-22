using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    internal static class LiveNativePostAuxiliary
    {
        private static Material Material(Dictionary<string, Material> materials, string family)
        {
            string key = "Aux:" + family;
            if (materials.TryGetValue(key, out var result)) return result;
            var shader = Resources.Load<Shader>("RenderPipeline/LiveNative" + family);
            if (shader == null || !shader.isSupported) throw new InvalidOperationException("Missing native post shader " + family);
            result = CoreUtils.CreateEngineMaterial(shader); materials.Add(key, result); return result;
        }
        internal static LivePostTarget Fog(CommandBuffer cmd, LivePostTarget source, LivePostTarget depth, bool explicitDepth,
            Camera camera, LiveCameraPostState state, Func<string, int, int, FilterMode, LivePostTarget> target,
            MaterialPropertyBlock p, Dictionary<string, Material> materials, List<string> draws)
        {
            var f = state.Fog; var dest = target("Fog", source.Width, source.Height, FilterMode.Bilinear); p.Clear();
            LiveNativePostParameters.Texture(p, "_MainTex", source);
            if (explicitDepth) LiveNativePostParameters.Texture(p, "_CameraDepthTexture", depth);
            else
            {
                cmd.SetGlobalTexture("N_CameraDepthTexture", new RenderTargetIdentifier("_CameraDepthTexture"));
                p.SetVector("N_CameraDepthTexture_LiveST", new Vector4(1, 1, 0, 0));
                p.SetVector("N_CameraDepthTexture_LiveTexel", source.Texel);
            }
            SetFogProperties(p, camera, f, state.ScreenUvScroll);
            int pass = f.Height && f.Distance ? 0 : f.Distance ? 1 : 2;
            cmd.SetRenderTarget((RenderTexture)dest.Texture); cmd.SetViewport(new Rect(0, 0, dest.Width, dest.Height));
            CoreUtils.DrawFullScreen(cmd, Material(materials, "GlobalFog"), p, pass);
            draws.Add("GlobalFog/" + pass); return dest;
        }
        internal static void SetFogProperties(MaterialPropertyBlock p, Camera camera, LivePostFog f, Vector4 scroll)
        {
            // Execute0x5115720 + native GlobalFog programs3/4/5. Native frustum is authored FOV
            // factor * camera FOV, NOT inverse projection (which would drop CameraFovFactor).
            float near = camera.nearClipPlane, far = camera.farClipPlane;
            float tangent = Mathf.Tan(f.CameraFovFactor * camera.fieldOfView * .5f * Mathf.Deg2Rad);
            var transform = camera.transform;
            Vector3 forward = transform.forward * near;
            Vector3 right = transform.right * (tangent * near * camera.aspect);
            Vector3 up = transform.up * (tangent * near);
            Vector3 topLeft = forward - right + up;
            float length = topLeft.magnitude * far / near;
            Vector3 tl = topLeft.normalized * length, tr = (forward + right + up).normalized * length;
            Vector3 br = (forward + right - up).normalized * length, bl = (forward - right - up).normalized * length;
            LiveNativePostParameters.Vector(p, "_FogRayBase", bl);
            LiveNativePostParameters.Vector(p, "_FogRayX", br - bl); LiveNativePostParameters.Vector(p, "_FogRayY", tl - bl);
            LiveNativePostParameters.Vector(p, "_CameraWS", transform.position);
            LiveNativePostParameters.Vector(p, "_ProjectionParams", new Vector4(1, near, far, 1 / far));
            LiveNativePostParameters.Vector(p, "_ZBufferParams", LiveNativePostParameters.ZBuffer(camera));
            LiveNativePostParameters.Vector(p, "_GlobalScreenUVScrollParam", scroll);
            LiveNativePostParameters.Vector(p, "_FogColor", f.Color);
            float diff = transform.position.y - f.FogHeight;
            LiveNativePostParameters.Vector(p, "_HeightParams", new Vector4(f.FogHeight, diff, diff <= 0 ? 1 : 0, f.HeightDensity * .5f));
            LiveNativePostParameters.Vector(p, "_DistanceParams", new Vector4(-Mathf.Max(f.StartDistance, 0), 0, 0, 0));
            float interval = f.Mode == FogMode.Linear ? f.End - f.Start : 0;
            float inv = Mathf.Abs(interval) > .0001f ? 1 / interval : 0;
            LiveNativePostParameters.Vector(p, "_SceneFogParams", new Vector4(f.Density * 1.2011224f, f.Density * 1.442695f,
                f.Mode == FogMode.Linear ? -inv : 0, f.Mode == FogMode.Linear ? f.End * inv : 0));
            // Shader reads this with IEQ (integer bits), native SetGlobalVector is bitcast in DXBC.
            LiveNativePostParameters.Vector(p, "_SceneFogMode", new Vector4(Bits((int)f.Mode), Bits(f.RadialDistance ? 1 : 0), 0, 0));
        }
        private static float Bits(int value) => BitConverter.ToSingle(BitConverter.GetBytes(value), 0);
    }
}
