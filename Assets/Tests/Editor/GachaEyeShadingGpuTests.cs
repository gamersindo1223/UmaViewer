using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Native ToonEye/T DXBC 46ae1780ef0740c2c4c369c4541d9d8178fce55d9666917af7f9efc43cfe7b27.
// Analytic native-shader pixels, not a complete character or official-image parity test.
public class GachaEyeShadingGpuTests
{
    const string AssetPath = "assets/_gallop/resources/shader/3d/character/charactertooneyet.shader";

    [TestCase(.5f, .8f)]
    [TestCase(.5625f, .74f)]
    [TestCase(.625f, .68f)]
    [TestCase(.75f, .56f)]
    public void NativeEyeShaderUsesTheLinearToonRamp(float step, float expectedRed)
    {
        using (var f = new Fixture())
        {
            var pixel = f.Render(step, .25f, false);
            AssertColor(pixel, new Color(expectedRed, expectedRed / 2, expectedRed / 4, .65f));
        }
    }

    [Test]
    public void PresentationUploadsReachNativeEyePixelsRatherThanAnUnusedEyeToonUniform()
    {
        using (var f = new Fixture())
        {
            var direct = f.Render(.625f, .25f, false);
            var throughPresentation = f.Render(.625f, .25f, true);
            AssertColor(direct, new Color(.68f, .34f, .17f, .65f));
            AssertColor(throughPresentation, direct);
            f.Material.SetFloat("_EyeToonStep", 1);
            AssertColor(f.Render(.625f, .25f, true), direct);
        }
    }

    [Test]
    public void PixelFixtureRestoresNativeMatricesKeywordAndRenderTarget()
    {
        var view = Shader.GetGlobalMatrix("unity_MatrixV");
        var viewProjection = Shader.GetGlobalMatrix("unity_MatrixVP");
        bool maskKeyword = Shader.IsKeywordEnabled("USE_MASK_COLOR");
        var previous = RenderTexture.active;
        try
        {
            Shader.EnableKeyword("USE_MASK_COLOR");
            using (var f = new Fixture()) AssertColor(f.Render(.625f, .25f, true), new Color(.68f, .34f, .17f, .65f));
            Assert.That(Shader.IsKeywordEnabled("USE_MASK_COLOR"), Is.True);
            Assert.That(Shader.GetGlobalMatrix("unity_MatrixV"), Is.EqualTo(view));
            Assert.That(Shader.GetGlobalMatrix("unity_MatrixVP"), Is.EqualTo(viewProjection));
            Assert.That(RenderTexture.active, Is.SameAs(previous));
        }
        finally
        {
            if (maskKeyword) Shader.EnableKeyword("USE_MASK_COLOR"); else Shader.DisableKeyword("USE_MASK_COLOR");
        }
    }

    static void AssertColor(Color actual, Color expected)
    {
        Assert.That(actual.r, Is.EqualTo(expected.r).Within(.0001f));
        Assert.That(actual.g, Is.EqualTo(expected.g).Within(.0001f));
        Assert.That(actual.b, Is.EqualTo(expected.b).Within(.0001f));
        Assert.That(actual.a, Is.EqualTo(expected.a).Within(.0001f));
    }

    sealed class Fixture : IDisposable
    {
        readonly List<Object> objects = new List<Object>();
        readonly Dictionary<string, Vector4> globals = new Dictionary<string, Vector4>();
        readonly Dictionary<string, float> floats = new Dictionary<string, float>();
        readonly AssetBundle ownedBundle;
        readonly Mesh mesh;
        readonly RenderTexture target;
        readonly Texture2D pixels;
        readonly Renderer renderer;
        readonly UmaContainerCharacter character;
        readonly GachaPresentation presentation;
        readonly Matrix4x4 savedView, savedViewProjection;
        public Material Material { get; private set; }
        T Own<T>(T value) where T : Object { objects.Add(value); return value; }
        public Fixture()
        {
            if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11) Assert.Ignore("Native retained shader requires D3D11.");
            try
            {
                var shader = Shader.Find("Gallop/3D/Chara/ToonEye/T");
                if (shader == null)
                {
                    var bundle = AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(b => b.Contains(AssetPath));
                    if (bundle == null)
                    {
                        string path = Environment.GetEnvironmentVariable("UMA_NATIVE_SHADER_BUNDLE");
                        if (string.IsNullOrEmpty(path)) Assert.Ignore("Set UMA_NATIVE_SHADER_BUNDLE to the retained local decoded shader bundle.");
                        Assert.That(File.Exists(path), Is.True, "No download or substitute shader is allowed.");
                        bundle = ownedBundle = AssetBundle.LoadFromFile(path);
                    }
                    Assert.That(bundle, Is.Not.Null);
                    shader = bundle.LoadAsset<Shader>(AssetPath);
                }
                Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True);
                savedView = Shader.GetGlobalMatrix("unity_MatrixV"); savedViewProjection = Shader.GetGlobalMatrix("unity_MatrixVP");
                Material = Own(new Material(shader));
                var diffuse = Own(new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true));
                diffuse.SetPixel(0, 0, new Color(.8f, .4f, .2f, .65f)); diffuse.Apply();
                Material.SetTexture("_MainTex", diffuse);
                foreach (string name in new[] { "_High0Tex", "_High1Tex", "_High2Tex" }) Material.SetTexture(name, Texture2D.blackTexture);
                Material.SetVector("_MainTex_ST", new Vector4(1, 1, 0, 0)); Material.SetVector("_High0Tex_ST", new Vector4(1, 1, 0, 0));
                Material.SetVectorArray("_MainParam", new[] { Vector4.zero, Vector4.zero });
                Material.SetVectorArray("_HighParam1", new[] { Vector4.zero, Vector4.zero, Vector4.zero });
                Material.SetVectorArray("_HighParam2", new[] { Vector4.zero, Vector4.zero });
                Material.SetVector("_Offset", Vector4.zero); Material.SetFloat("_EyePupliScale", 1);
                Material.SetFloat("_NormalizeNormal", 0); Material.SetFloat("_CylinderBlend", 0);
                Material.SetVector("_FaceUp", Vector3.up); Material.SetVector("_FaceCenterPos", new Vector3(10, 0, 0));
                Material.SetFloat("_UseOriginalDirectionalLight", 1); Material.SetVector("_OriginalDirectionalLightDir", Vector3.up);
                Material.SetColor("_CharaColor", Color.white); Material.SetColor("_LightProbeColor", Color.white);
                Material.SetColor("_ToonBrightColor", new Color(1, 1, 1, 0)); Material.SetColor("_ToonDarkColor", new Color(1, 1, 1, 0));
                Material.SetFloat("_Silhouette", 0); Material.SetFloat("_Saturation", 1); Material.SetFloat("_Limit", .5f);
                Material.SetFloat("_GradientBlendMode", 0); Material.SetFloat("_GradientBlendAlpha", 0);
                Material.SetFloat("_ZTest", (int)CompareFunction.Always); Material.SetFloat("_ZWrite", 0);
                Material.SetFloat("_StencilComp", (int)CompareFunction.Always); Material.SetFloat("_StencilOp", (int)StencilOp.Keep);
                SetGlobal("_GlobalToonColor", Color.white); SetGlobal("_MainLightPosition", Vector3.up);
                SetGlobal("_Global_FogColor", Vector4.zero); SetGlobal("_Global_FogMinDistance", Vector4.zero);
                SetGlobal("_Global_FogLength", Vector4.one); SetGlobal("_GlobalMipBias", Vector4.zero);
                SetGlobal("_Global_MaxHeight", 1); SetGlobal("_Global_MaxDensity", 1);
                mesh = Own(new Mesh());
                mesh.vertices = new[] { new Vector3(-1, -1, 0), new Vector3(1, 1, 0), new Vector3(1, -1, 0), new Vector3(-1, 1, 0) };
                mesh.normals = new[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward };
                mesh.uv = mesh.uv2 = mesh.uv3 = new[] { Vector2.zero, Vector2.one, Vector2.right, Vector2.up };
                // Native ToonEye pass culls back faces; direct clip-space matrices do not
                // apply the projection flip used by camera-based quad fixtures.
                mesh.triangles = new[] { 0, 2, 1, 0, 1, 3 };
                target = Own(new RenderTexture(8, 8, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear));
                Assert.That(target.Create(), Is.True);
                pixels = Own(new Texture2D(8, 8, TextureFormat.RGBAFloat, false, true));
                var actor = Own(new GameObject("native eye pixel fixture")); actor.SetActive(false);
                character = actor.AddComponent<UmaContainerCharacter>(); renderer = actor.AddComponent<MeshRenderer>(); renderer.sharedMaterial = Material;
                var camera = Own(new GameObject("native eye pixel camera")).AddComponent<Camera>(); camera.enabled = false;
                var light = Own(new GameObject("native eye pixel light")).AddComponent<Light>(); light.type = LightType.Directional;
                presentation = new GachaPresentation(camera, null, light);
            }
            catch { Dispose(); throw; }
        }
        void SetGlobal(string name, Vector4 value) { globals.Add(name, Shader.GetGlobalVector(name)); Shader.SetGlobalVector(name, value); }
        void SetGlobal(string name, float value) { floats.Add(name, Shader.GetGlobalFloat(name)); Shader.SetGlobalFloat(name, value); }
        public Color Render(float step, float feather, bool usePresentation)
        {
            var block = new MaterialPropertyBlock();
            if (usePresentation)
            {
                var group = new TimelineCharacterGroupData();
                group._characterColorKeys.Add(new TimelineKeyCharacterColorDataList { thisList = new List<TimelineKeyCharacterColorData>
                {
                    new TimelineKeyCharacterColorData { EyeToonStep = new KeyFloatSlider { _isValid = true, _value = step },
                        EyeToonFeather = new KeyFloatSlider { _isValid = true, _value = feather }, LightDir = new KeyVector3 { _isValid = true, _value = new Vector3(90, 0, 0) } }
                } });
                presentation.ApplyCharacter(character, group, 0); renderer.GetPropertyBlock(block, 0);
            }
            else { block.SetFloat("_ToonStep", step); block.SetFloat("_ToonFeather", feather); }
            var previous = RenderTexture.active;
            bool maskKeyword = Shader.IsKeywordEnabled("USE_MASK_COLOR");
            using (var cmd = new CommandBuffer())
            {
                try
                {
                    cmd.DisableShaderKeyword("USE_MASK_COLOR");
                    cmd.SetRenderTarget(target); cmd.ClearRenderTarget(true, true, Color.magenta);
                    // This native pass reads only these two global matrices. Do not convert a
                    // captured GPU projection again through SetViewProjectionMatrices.
                    cmd.SetGlobalMatrix("unity_MatrixV", Matrix4x4.identity);
                    cmd.SetGlobalMatrix("unity_MatrixVP", Matrix4x4.identity);
                    cmd.DrawMesh(mesh, Matrix4x4.identity, Material, 0, 0, block);
                    Graphics.ExecuteCommandBuffer(cmd); RenderTexture.active = target;
                    pixels.ReadPixels(new Rect(0, 0, 8, 8), 0, 0); pixels.Apply(); return pixels.GetPixel(4, 4);
                }
                finally
                {
                    cmd.Clear();
                    cmd.SetGlobalMatrix("unity_MatrixV", savedView); cmd.SetGlobalMatrix("unity_MatrixVP", savedViewProjection);
                    if (maskKeyword) cmd.EnableShaderKeyword("USE_MASK_COLOR"); else cmd.DisableShaderKeyword("USE_MASK_COLOR");
                    Graphics.ExecuteCommandBuffer(cmd);
                    RenderTexture.active = previous;
                }
            }
        }
        public void Dispose()
        {
            presentation?.Dispose();
            foreach (var pair in globals) Shader.SetGlobalVector(pair.Key, pair.Value);
            foreach (var pair in floats) Shader.SetGlobalFloat(pair.Key, pair.Value);
            if (target != null) target.Release();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            if (ownedBundle != null) ownedBundle.Unload(true);
        }
    }
}
