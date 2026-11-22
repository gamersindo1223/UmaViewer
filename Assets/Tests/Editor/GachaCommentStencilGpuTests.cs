using System;
using System.Reflection;
using AnimateToUnity;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

// Analytic DXBC regression, not official reference-image parity.
public class GachaCommentStencilGpuTests
{
    [Test]
    public void OverlayProjectionKeepsPositiveCameraYAboveTheCenterOnRenderTextures()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Requires a graphics device.");
        var shader = Resources.Load<Shader>("AnBanner");
        Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True);
        var cameraObject = new GameObject("asymmetric overlay projection fixture", typeof(Camera));
        var camera = cameraObject.GetComponent<Camera>(); camera.enabled = false;
        camera.orthographic = true; camera.orthographicSize = 1; camera.aspect = 1;
        camera.nearClipPlane = -1; camera.farClipPlane = 5;
        var material = new Material(shader); var mesh = new Mesh();
        var target = new RenderTexture(32, 32, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        var readback = new Texture2D(32, 32, TextureFormat.RGBAFloat, false, true);
        var previous = RenderTexture.active; var cmd = new CommandBuffer();
        try
        {
            mesh.vertices = new[] { new Vector3(-.5f, .25f, 2), new Vector3(.5f, .75f, 2),
                new Vector3(.5f, .25f, 2), new Vector3(-.5f, .75f, 2) };
            mesh.uv = new[] { Vector2.zero, Vector2.one, Vector2.right, Vector2.up };
            mesh.colors = new[] { Color.white, Color.white, Color.white, Color.white };
            mesh.triangles = new[] { 0, 1, 2, 0, 3, 1 };
            material.SetTexture("_MainTex", Texture2D.whiteTexture);
            material.SetColor("_MultiplyColor", Color.green);
            Assert.That(target.Create(), Is.True);
            cmd.SetRenderTarget(target); cmd.ClearRenderTarget(true, true, Color.blue);
            var apply = typeof(AnCameraOverlay).GetMethod("SetProjection", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(apply, Is.Not.Null);
            apply.Invoke(null, new object[] { cmd, camera });
            cmd.DrawMesh(mesh, Matrix4x4.identity, material);
            Graphics.ExecuteCommandBuffer(cmd); RenderTexture.active = target;
            readback.ReadPixels(new Rect(0, 0, 32, 32), 0, 0); readback.Apply();
            Assert.That(readback.GetPixel(16, 24).g, Is.EqualTo(1).Within(.0001), "Positive camera Y must remain above center.");
            Assert.That(readback.GetPixel(16, 8).b, Is.EqualTo(1).Within(.0001), "An extra GPU projection conversion flips the patch below center.");
        }
        finally
        {
            RenderTexture.active = previous; cmd.Dispose(); target.Release();
            foreach (var obj in new UnityEngine.Object[] { material, mesh, target, readback, cameraObject }) UnityEngine.Object.DestroyImmediate(obj);
        }
    }

    [TestCase(.499f, false)]
    [TestCase(.5f, true)]
    [TestCase(.501f, true)]
    public void NativeMaskClipsTextureAlphaOnlyAndNeverWritesColor(float alpha, bool passes)
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Requires a graphics device.");
        var shader = Resources.Load<Shader>("AnBanner");
        Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True);
        var mask = new Material(shader); var reader = new Material(shader);
        var maskTexture = new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true);
        var mesh = new Mesh(); var target = new RenderTexture(8, 8, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        var readback = new Texture2D(8, 8, TextureFormat.RGBAFloat, false, true);
        var previous = RenderTexture.active; var cmd = new CommandBuffer();
        try
        {
            mesh.vertices = new[] { new Vector3(-1, -1, 0), new Vector3(1, 1, 0), new Vector3(1, -1, 0), new Vector3(-1, 1, 0) };
            mesh.uv = new[] { Vector2.zero, Vector2.one, Vector2.right, Vector2.up };
            mesh.colors = new[] { Color.clear, Color.clear, Color.clear, Color.clear };
            mesh.triangles = new[] { 0, 1, 2, 0, 3, 1 };
            maskTexture.SetPixel(0, 0, new Color(1, 0, 0, alpha)); maskTexture.Apply();
            mask.SetTexture("_MainTex", maskTexture); mask.SetFloat("_StencilAlphaMask", 1);
            mask.SetFloat("_Stencil", 3); mask.SetFloat("_StencilComp", (int)CompareFunction.Always);
            mask.SetFloat("_StencilOp", (int)StencilOp.Replace); mask.SetFloat("_ColorMask", 0);
            // The native pixel program ignores vertex/multiplier/offset alpha entirely.
            mask.SetColor("_MultiplyColor", Color.clear); mask.SetColor("_ColorOffset", new Color(5, 5, 5, -10));
            reader.SetTexture("_MainTex", Texture2D.whiteTexture); reader.SetFloat("_Stencil", 3);
            reader.SetFloat("_StencilComp", (int)CompareFunction.Equal);
            reader.SetColor("_MultiplyColor", Color.clear); reader.SetColor("_ColorOffset", new Color(0, 1, 0, 1));
            target.Create(); cmd.SetRenderTarget(target); cmd.ClearRenderTarget(true, true, new Color(0, 0, 1, .37f));
            cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
            cmd.DrawMesh(mesh, Matrix4x4.identity, mask); cmd.DrawMesh(mesh, Matrix4x4.identity, reader);
            Graphics.ExecuteCommandBuffer(cmd); RenderTexture.active = target;
            readback.ReadPixels(new Rect(0, 0, 8, 8), 0, 0); readback.Apply(); var pixel = readback.GetPixel(4, 4);
            Assert.That(pixel.r, Is.EqualTo(0).Within(.0001));
            Assert.That(pixel.g, Is.EqualTo(passes ? 1 : 0).Within(.0001));
            Assert.That(pixel.b, Is.EqualTo(passes ? 0 : 1).Within(.0001));
            Assert.That(pixel.a, Is.EqualTo(.37f).Within(.0001), "Neither mask nor color planes may overwrite destination alpha.");
        }
        finally
        {
            RenderTexture.active = previous; cmd.Dispose(); target.Release();
            foreach (var obj in new UnityEngine.Object[] { mask, reader, maskTexture, mesh, target, readback }) UnityEngine.Object.DestroyImmediate(obj);
        }
    }
}
