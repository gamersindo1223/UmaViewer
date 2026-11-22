using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Complete native pass/keyword draw matrix, not compile-only tests and not a
// same-shader comparison. Central runner only; no test execution by source author.
public sealed class LiveModelSourceShaderGpuTests
{
    [TestCaseSource(typeof(LiveModelSourceShaderCensus), nameof(LiveModelSourceShaderCensus.NativeFamilies))]
    public void EveryNativePassAndKeywordMatchesSourceOnAsymmetricMeshAndRealDepth(string nativeName)
    {
        using (var native = new LiveModelSourceShaderNativeReference())
        using (var fixture = new LiveModelSourceShaderGpuFixture())
        {
            var family = LiveModelSourceShaderCensus.Find(nativeName);
            var reference = fixture.Material(native.Load(family));
            var shader = Resources.Load<Shader>(family.Resource);
            Assert.That(shader, Is.Not.Null, family.Resource);
            Assert.That(shader.isSupported, Is.True, family.SourceName);
            Assert.That(ShaderUtil.ShaderHasError(shader), Is.False, family.SourceName);
            Assert.That(shader, Is.Not.SameAs(reference.shader));
            var source = fixture.Material(shader);
            fixture.Bind(reference, 0); fixture.Bind(source, 0);
            var viewport = new Rect(7, 9, 39, 53); // odd portrait, non-origin, padded allocations
            var a = fixture.Target(61, 79);
            var b = fixture.Target(61, 79);
            int draws = 0;
            for (int pass = 0; pass < family.Passes.Length; pass++)
            {
                foreach (var keywords in family.Passes[pass].Keywords)
                {
                    fixture.Keywords(reference, keywords); fixture.Keywords(source, keywords);
                    // Alternate native/source order to cancel mutable GPU history.
                    if ((draws & 1) == 0)
                    {
                        fixture.Render(a, viewport, reference, pass, 0);
                        fixture.Render(b, viewport, source, pass, 0);
                    }
                    else
                    {
                        fixture.Render(b, viewport, source, pass, 0);
                        fixture.Render(a, viewport, reference, pass, 0);
                    }
                    string label = nativeName + " pass " + pass + " " + family.Passes[pass].Name + " [" + string.Join(",", keywords) + "]";
                    LiveModelSourceShaderGpuFixture.AssertImage(fixture.Read(b.Color), fixture.Read(a.Color), .004f, label + " RGBA");
                    // A nonuniform real depth attachment, not an unrelated _CameraDepthTexture.
                    LiveModelSourceShaderGpuFixture.AssertImage(fixture.Compose(b, viewport, true), fixture.Compose(a, viewport, true), .001f, label + " depth");
                    draws++;
                }
                // Repeat native after a source draw; establishes measured noise per pass.
                fixture.Keywords(reference, family.Passes[pass].Keywords[0]);
                fixture.Render(a, viewport, reference, pass, 0);
                var repeated = fixture.Read(a.Color);
                fixture.Render(a, viewport, reference, pass, 0);
                LiveModelSourceShaderGpuFixture.AssertImage(fixture.Read(a.Color), repeated, .0002f, nativeName + " native noise pass " + pass);
            }
            Assert.That(draws, Is.GreaterThanOrEqualTo(family.Passes.Length));
            fixture.Render(a, viewport, null, -1, 0);
            var witness = fixture.Compose(a, viewport, true);
            Assert.That(witness.Max(c => c.b) - witness.Min(c => c.b), Is.GreaterThan(.005f), "Nonuniform real geometry depth is mandatory.");
            Assert.That(witness.Max(c => c.r) - witness.Min(c => c.r), Is.GreaterThan(.05f), "Asymmetric rasterized witness is mandatory.");
        }
    }

    [TestCase("Cygames/Effect/ZIgnore/TransparentZIgnore")]
    [TestCase("Gallop/3D/Chara/Toon/TSER")]
    [TestCase("Gallop/3D/Chara/Toon/TSEREm")]
    [TestCase("Gallop/3D/Chara/Toon/TSERRfl")]
    [TestCase("Gallop/3D/Chara/ToonFace/TSER")]
    [TestCase("Gallop/3D/Chara/ToonHair/TSER")]
    [TestCase("Gallop/3D/Chara/AlphaNolineToon/TSER")]
    [TestCase("Gallop/3D/Chara/AlphaNolineToonHair/TSERRfl")]
    [TestCase("Gallop/3D/Chara/NolineToon/TSERB")]
    [TestCase("Gallop/3D/Chara/DitherToon/TSER")]
    [TestCase("Gallop/3D/Chara/Toon/TSERA")]
    [TestCase("Gallop/3D/Chara/ToonColor/TSER")]
    [TestCase("Gallop/3D/Chara/ToonEye/T")]
    [TestCase("Gallop/3D/Chara/ToonMayu")]
    [TestCase("Gallop/3D/Chara/MultiplyCheek")]
    [TestCase("Gallop/3D/Chara/HologramToon/TSERA")]
    [TestCase("Gallop/3D/Chara/ScreenMappingToon/TSER")]
    [TestCase("Gallop/3D/Chara/UnlitTear")]
    [TestCase("Gallop/3D/Chara/ToonEye/HighlightOnly")]
    public void RuntimeAlphaStencilGradientAndSecondaryCameraStatesMatchNativeThroughFinalComposition(string nativeName)
    {
        using (var native = new LiveModelSourceShaderNativeReference())
        using (var fixture = new LiveModelSourceShaderGpuFixture())
        {
            var family = LiveModelSourceShaderCensus.Find(nativeName);
            var reference = fixture.Material(native.Load(family));
            var shader = Resources.Load<Shader>(family.Resource);
            Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True);
            var source = fixture.Material(shader);
            var primaryA = fixture.Target(61, 79); var primaryB = fixture.Target(61, 79);
            var insetA = fixture.Target(87, 63); var insetB = fixture.Target(87, 63);
            var portrait = new Rect(7, 9, 39, 53); var landscape = new Rect(11, 5, 57, 39);
            for (int state = 0; state < 6; state++)
            {
                fixture.Bind(reference, state); fixture.Bind(source, state);
                var keywords = state % 2 == 0 ? Array.Empty<string>() : new[] { "USE_MASK_COLOR", "_MAIN_LIGHT_SHADOWS", "_ADDITIONAL_LIGHTS", "_ADDITIONAL_LIGHT_SHADOWS" };
                fixture.Keywords(reference, keywords); fixture.Keywords(source, keywords);
                fixture.Render(primaryA, portrait, reference, -2, 0);
                fixture.Render(primaryB, portrait, source, -2, 0);
                fixture.Render(insetB, landscape, source, -2, 1);
                fixture.Render(insetA, landscape, reference, -2, 1);
                var main = fixture.Compose(primaryB, portrait, false);
                var inset = fixture.Compose(insetB, landscape, false);
                LiveModelSourceShaderGpuFixture.AssertImage(main, fixture.Compose(primaryA, portrait, false), .005f, nativeName + " main state " + state);
                LiveModelSourceShaderGpuFixture.AssertImage(inset, fixture.Compose(insetA, landscape, false), .005f, nativeName + " inset state " + state);
                // Reverse camera and reference/source order, with no previous target's viewport globals.
                fixture.Render(insetA, landscape, reference, -2, 1);
                fixture.Render(insetB, landscape, source, -2, 1);
                fixture.Render(primaryB, portrait, source, -2, 0);
                fixture.Render(primaryA, portrait, reference, -2, 0);
                LiveModelSourceShaderGpuFixture.AssertImage(fixture.Compose(primaryB, portrait, false), main, .0002f, nativeName + " main history");
                LiveModelSourceShaderGpuFixture.AssertImage(fixture.Compose(insetB, landscape, false), inset, .0002f, nativeName + " inset history");
            }
            // Verify that source/native really draw over the witness, not merely equal clears.
            fixture.Bind(reference, 0); fixture.Bind(source, 0);
            fixture.Keywords(reference, Array.Empty<string>()); fixture.Keywords(source, Array.Empty<string>());
            fixture.Render(primaryA, portrait, null, -1, 0);
            var background = fixture.Compose(primaryA, portrait, false);
            fixture.Render(primaryA, portrait, reference, -2, 0);
            fixture.Render(primaryB, portrait, source, -2, 0);
            var realReference = fixture.Compose(primaryA, portrait, false);
            var realSource = fixture.Compose(primaryB, portrait, false);
            Assert.That(LiveModelSourceShaderGpuFixture.MaxDifference(background, realReference), Is.GreaterThan(.001f), nativeName + " reference must actually shade visible fragments");
            LiveModelSourceShaderGpuFixture.AssertImage(realSource, realReference, .005f, nativeName + " nonvacuous draw");
        }
    }
}

internal sealed class LiveModelSourceShaderGpuFixture : IDisposable
{
    internal sealed class DrawTarget : IDisposable
    {
        private readonly RTHandleSystem system;
        internal readonly RTHandle ColorHandle, DepthHandle;
        internal RenderTexture Color => ColorHandle.rt;
        internal RenderTexture Depth => DepthHandle.rt;
        internal DrawTarget(int width, int height)
        {
            system = new RTHandleSystem(); system.Initialize(width, height);
            // Independent color/depth RTHandles keep the actual depth attachment sampleable.
            // The logical viewport is smaller than these allocations and deliberately offset.
            ColorHandle = system.Alloc(new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear)
            { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "LiveModelSource GPU color" });
            DepthHandle = system.Alloc(new RenderTexture(width, height, 24, RenderTextureFormat.Depth, RenderTextureReadWrite.Linear)
            { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "LiveModelSource GPU actual depth" });
            Assert.That(Color.Create(), Is.True); Assert.That(Depth.Create(), Is.True);
        }
        public void Dispose()
        {
            ColorHandle.Release(); DepthHandle.Release(); system.Dispose();
        }
    }

    private readonly List<Object> owned = new List<Object>();
    private readonly List<DrawTarget> targets = new List<DrawTarget>();
    private readonly Dictionary<string, float> oldFloats = new Dictionary<string, float>();
    private readonly Dictionary<string, Vector4> oldVectors = new Dictionary<string, Vector4>();
    private readonly Dictionary<string, Matrix4x4> oldMatrices = new Dictionary<string, Matrix4x4>();
    private readonly Dictionary<string, bool> oldKeywords = new Dictionary<string, bool>();
    private readonly Dictionary<string, Texture> oldTextures = new Dictionary<string, Texture>();
    private readonly Dictionary<string, Texture2D> patterns = new Dictionary<string, Texture2D>();
    private readonly Dictionary<string, HashSet<string>> nativeUniforms = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
    private readonly Dictionary<string, RenderTexture> composed = new Dictionary<string, RenderTexture>();
    private readonly Material probe;
    private readonly Mesh actorMesh, witnessMesh;
    private readonly Texture2D readback;
    private bool disposed;
    private static readonly Color Sentinel = new Color(.07f, .13f, .23f, .61f);

    internal LiveModelSourceShaderGpuFixture()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)
            || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat) || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
            Assert.Ignore("Requires a float render target and sampleable real depth; skipped tests are NOT native parity acceptance.");
        foreach (string name in LiveModelSourceShaderCensus.FloatingGlobalNames) oldFloats[name] = Shader.GetGlobalFloat(name);
        foreach (string name in LiveModelSourceShaderCensus.VectorGlobalNames) oldVectors[name] = Shader.GetGlobalVector(name);
        foreach (string name in LiveModelSourceShaderCensus.MatrixGlobalNames) oldMatrices[name] = Shader.GetGlobalMatrix(name);
        foreach (string name in LiveModelSourceShaderCensus.VariantKeywords) oldKeywords[name] = Shader.IsKeywordEnabled(name);
        foreach (string name in new[] { "_ProjectorTex", "_CameraDepthTexture" }) oldTextures[name] = Shader.GetGlobalTexture(name);
        try
        {
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveModelSourceShaderGpuProbe");
            Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True);
            probe = Material(shader);
            actorMesh = CreateActor(); witnessMesh = CreateWitness();
            readback = Own(new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true));
        }
        catch { Dispose(); throw; }
    }
    private T Own<T>(T value) where T : Object
    {
        value.hideFlags = HideFlags.HideAndDontSave; owned.Add(value); return value;
    }
    internal Material Material(Shader shader)
    {
        Assert.That(shader, Is.Not.Null);
        return Own(new Material(shader));
    }
    internal DrawTarget Target(int width, int height)
    {
        var target = new DrawTarget(width, height); targets.Add(target); return target;
    }
    private Texture2D Pattern(string name)
    {
        if (patterns.TryGetValue(name, out var found)) return found;
        int seed = 17;
        foreach (char c in name) seed = unchecked(seed * 31 + c);
        seed &= 0x7fffffff;
        var texture = Own(new Texture2D(17, 13, TextureFormat.RGBAFloat, true, true)
        { name = "Native shader witness " + name, filterMode = seed % 2 == 0 ? FilterMode.Bilinear : FilterMode.Point,
          wrapModeU = seed % 3 == 0 ? TextureWrapMode.Clamp : TextureWrapMode.Repeat,
          wrapModeV = seed % 5 == 0 ? TextureWrapMode.Clamp : TextureWrapMode.Mirror });
        var pixels = new Color[17 * 13];
        for (int y = 0; y < 13; y++) for (int x = 0; x < 17; x++)
        {
            float u = (x + 1f) / 18f, v = (y + 1f) / 14f;
            int checker = (x * 3 + y * 5 + seed % 13) % 9;
            pixels[y * 17 + x] = new Color(.07f + .81f * u, .06f + .78f * v, .12f + .77f * checker / 8f, .18f + .71f * ((x + y * 2) % 7) / 6f);
        }
        texture.SetPixels(pixels); texture.Apply(true, false); patterns.Add(name, texture); return texture;
    }
    private HashSet<string> Uniforms(Shader shader)
    {
        const string prefix = "Hidden/UmaViewer/LiveNative/";
        string name = shader.name.StartsWith(prefix, StringComparison.Ordinal) ? shader.name.Substring(prefix.Length) : shader.name;
        if (nativeUniforms.TryGetValue(name, out var found)) return found;
        var family = LiveModelSourceShaderCensus.Find(name);
        var source = Resources.Load<Shader>(family.Resource);
        Assert.That(source, Is.Not.Null);
        string path = Path.ChangeExtension(AssetDatabase.GetAssetPath(source), ".hlsl");
        found = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in Regex.Matches(File.ReadAllText(path), @"(?m)^(?:float(?:[1-4](?:x[1-4])?)?|int(?:[1-4])?|Texture2D<float4>)\s+(\w+)(?:\[\d+\])?;"))
            found.Add(match.Groups[1].Value);
        nativeUniforms.Add(name, found); return found;
    }
    internal void Bind(Material material, int state)
    {
        var shader = material.shader;
        var uniforms = Uniforms(shader);
        for (int i = 0; i < shader.GetPropertyCount(); i++)
        {
            string name = shader.GetPropertyName(i);
            if (shader.GetPropertyType(i) != ShaderPropertyType.Texture) continue;
            material.SetTexture(name, Pattern(name));
            material.SetTextureScale(name, new Vector2(.71f, 1.23f));
            material.SetTextureOffset(name, new Vector2(.13f, -.07f));
        }
        void Float(string n, float v) { if (material.HasProperty(n)) material.SetFloat(n, v); }
        void Int(string n, int v) { if (material.HasProperty(n)) material.SetInt(n, v); }
        void Vector(string n, Vector4 v) { if (material.HasProperty(n)) material.SetVector(n, v); }
        void ColorValue(string n, Color v) { if (material.HasProperty(n)) material.SetColor(n, v); }
        // These are intentionally hostile TEST inputs, not production fallbacks/defaults.
        foreach (string n in new[] { "_CharaColor", "_LightProbeColor", "_Color", "_EmissiveColor", "_CalcedColor" }) ColorValue(n, new Color(.73f, .61f, .49f, .79f));
        ColorValue("_RimColor", new Color(.4f, .18f, .32f, .51f));
        ColorValue("_RimColor2", new Color(.13f, .31f, .22f, .39f));
        ColorValue("_OutlineColor", new Color(.16f, .08f, .19f, .48f));
        ColorValue("_TopColor", new Color(.7f, .22f, .4f, .8f));
        ColorValue("_BottomColor", new Color(.11f, .5f, .29f, .63f));
        foreach (string channel in new[] { "R", "G", "B" })
            foreach (string number in new[] { "1", "2" })
            {
                ColorValue("_MaskColor" + channel + number, new Color(.8f, .31f, .57f, .72f));
                ColorValue("_MaskToonColor" + channel + number, new Color(.27f, .69f, .41f, .88f));
            }
        Float("_ToonStep", .53f); Float("_ToonFeather", .19f); Float("_SpecularPower", .23f);
        Float("_RimFeather", .31f); Float("_RimFeather2", .27f);
        Float("_Cutoff", state == 1 ? .61f : .25f); Float("_DitherCutt", .39f);
        Float("_Saturation", .77f); Float("_DirtRate", .28f); Float("_DirtScale", .67f);
        Float("_EmissiveIntensity", .37f); Float("_EmissiveRimIntensity", .19f);
        Float("_NormalizeNormal", 1); Float("_EnvRate", .41f); Float("_EnvBias", .57f);
        Float("_EyePupliScale", .79f); Float("_CheekRate", .73f); Float("_NoseVisibility", .8f);
        Float("_HairNormalBlend", .4f); Float("_BillboardScale", .89f);
        Float("_UVEmissivePower", .69f); Vector("_UVEmissiveScroll", new Vector4(.13f, .29f, 0, 0));
        Vector("_UVEmissiveRange", new Vector4(.77f, .69f, .08f, .14f));
        Vector("_HightLightParam", new Vector4(.08f, 1.31f, 1.77f, .67f));
        ColorValue("_HightLightColor", new Color(.31f, .21f, .48f, .72f));
        Vector("_ReflectionOffsetScaleUV", new Vector4(.17f, .08f, .81f, 1.13f));
        Float("_ReflectionPowVal", 1.4f); Float("_ReflectionRate", .51f);
        Float("_ReflectionBias", .3f); ColorValue("_ReflectionMulColor", new Color(.63f, .49f, .71f, .88f));
        Vector("_FaceForward", new Vector4(0, 0, -1, 0)); Vector("_FaceUp", new Vector4(0, 1, 0, 0));
        Vector("_FaceCenterPos", new Vector4(.06f, .03f, -.07f, 1));
        Vector("_OriginalDirectionalLightDir", new Vector4(.23f, .81f, -.51f, 0));
        Int("_UseOriginalDirectionalLight", state % 2); Int("_UseOptionMaskMap", 1);
        Int("_GradientBlendMode", state); Int("_IsGradientScreenMode", state % 2);
        Int("_IsGradientOutline", 1); Float("_GradientBlendAlpha", .43f);
        Float("_GradientScale", 1.21f); Float("_GradientOffset", -.09f);
        Vector("_GradientStartPos", state % 2 == 0 ? new Vector4(-.7f, -.4f, 0, 0) : new Vector4(8, 13, 0, 0));
        Vector("_GradientEndPos", state % 2 == 0 ? new Vector4(.8f, .6f, .2f, 0) : new Vector4(33, 46, 0, 0));
        Float("_OutlineWidth", .83f); Float("_BoldOutlineWidth", 1.17f);
        Float("_ScreenMappingPatternType", state % 3); Float("_ScreenMappingPatternLength", .47f);
        Float("_ScreenMappingPatternInterval", .31f); Float("_ScreenMappingPatternReverse", state % 2);
        Float("_ScreenMappingBlendMode", state % 3); Float("_ScreenMappingColorPower", .37f);
        ColorValue("_ScreenMappingColor", new Color(.61f, .23f, .49f, .71f));
        Float("_ZWrite", state == 1 ? 0 : 1); Float("_ZTest", state == 2 ? (int)CompareFunction.Greater : (int)CompareFunction.LessEqual);
        Int("_StencilMask", 3); Int("_StencilComp", state == 3 ? (int)CompareFunction.Equal : state == 4 ? (int)CompareFunction.NotEqual : (int)CompareFunction.Always);
        Int("_Stencil", (int)CompareFunction.Always); Int("_StencilOp", state == 5 ? (int)StencilOp.Replace : (int)StencilOp.Keep);
        Float("_Cull", state % 3);
        Float("_BlendSrc", (int)BlendMode.SrcAlpha); Float("_BlendDst", (int)BlendMode.OneMinusSrcAlpha); Float("_BlendOp", (int)BlendOp.Add);
        // Native eye packed arrays/matrices and effect uniforms are intentionally not
        // ShaderLab properties; they still must retain native binding names.
        void NativeFloat(string n, float v) { if (uniforms.Contains(n)) material.SetFloat(n, v); }
        void NativeVector(string n, Vector4 v) { if (uniforms.Contains(n)) material.SetVector(n, v); }
        void NativeColor(string n, Color v) { if (uniforms.Contains(n)) material.SetColor(n, v); }
        // Unlike ShaderLab HasProperty, the source census also includes decoded
        // non-property constants. Bind only real native declarations, avoiding warnings
        // from trying eye arrays or hologram uniforms on unrelated character families.
        if (uniforms.Contains("_MainParam")) material.SetVectorArray("_MainParam", new[] { new Vector4(.03f, -.02f, .17f, .81f), new Vector4(.07f, .11f, .91f, .83f) });
        if (uniforms.Contains("_HighParam1")) material.SetVectorArray("_HighParam1", new[] { new Vector4(.03f, -.04f, .21f, .83f), new Vector4(.1f, .07f, -.19f, .93f), new Vector4(.12f, .18f, .79f, .87f) });
        if (uniforms.Contains("_HighParam2")) material.SetVectorArray("_HighParam2", new[] { new Vector4(-.06f, .03f, .29f, .91f), new Vector4(.14f, -.09f, .17f, .88f) });
        if (uniforms.Contains("_faceShadowHeadMat")) material.SetMatrix("_faceShadowHeadMat", Matrix4x4.TRS(new Vector3(.04f, -.03f, .07f), Quaternion.Euler(9, -13, 7), new Vector3(.91f, 1.07f, 1.13f)));
        NativeFloat("_GlobalInvertCulling", state % 2 == 0 ? 1 : -1);
        NativeVector("_MainTex_ST", new Vector4(.71f, 1.23f, .13f, -.07f));
        NativeFloat("_AppTime", .37f); NativeFloat("_ColorFlickerSpeed", .29f);
        NativeVector("_Direction", new Vector4(.19f, .91f, -.23f, 0)); NativeFloat("_Grain", .17f);
        NativeFloat("_HologramAlpha", .63f); NativeFloat("_HologramEmission", .21f);
        NativeColor("_HologramBaseColor", new Color(.29f, .61f, .47f, .83f));
        NativeColor("_HologramRimColor", new Color(.7f, .19f, .59f, .72f));
        NativeFloat("_HologramVoxelIntensity", .19f); NativeFloat("_HologramVoxelSmoothness", .47f);
        NativeFloat("_HologramVoxelEnable", state % 2); NativeFloat("_ScanTiling", 1.3f);
        NativeFloat("_ScanSpeed", .31f); NativeFloat("_GlowTiling", .73f); NativeFloat("_GlowSpeed", .23f);
        NativeFloat("_HologramGlowIntensity", .29f); NativeFloat("_RimHoloIntensity", .17f); NativeFloat("_RimHoloPower", 1.1f);
        NativeFloat("_GlitchSpeed", .71f); NativeFloat("_GlitchIntensity", .11f); NativeFloat("_GlitchNoiseIntensity", .07f);
        if (uniforms.Contains("_HologramNoiseTex")) material.SetTexture("_HologramNoiseTex", Pattern("_HologramNoiseTex"));
    }
    internal void Keywords(Material material, string[] enabled)
    {
        foreach (string keyword in LiveModelSourceShaderCensus.VariantKeywords)
        {
            Shader.DisableKeyword(keyword); material.DisableKeyword(keyword);
        }
        foreach (string keyword in enabled) material.EnableKeyword(keyword);
    }
    private Mesh CreateActor()
    {
        // Curved asymmetric four-sided surface with UV0..UV3, nonunit normals,
        // tangent and vertex color. Exercises native normal/billboard/eye transports.
        var vertices = new[] { new Vector3(-.88f, -.71f, -.08f), new Vector3(.73f, -.59f, .11f), new Vector3(.66f, .82f, -.17f), new Vector3(-.61f, .67f, .19f) };
        var mesh = Own(new Mesh { name = "LiveModelSource asymmetric native-input mesh" });
        mesh.vertices = vertices;
        mesh.normals = new[] { new Vector3(-.22f, .14f, -.91f), new Vector3(.19f, -.17f, -1.07f), new Vector3(.31f, .25f, -.84f), new Vector3(-.29f, .37f, -.96f) };
        mesh.tangents = new[] { new Vector4(1, .11f, .07f, 1), new Vector4(.83f, .17f, -.09f, -1), new Vector4(.91f, -.13f, .19f, 1), new Vector4(1.07f, .23f, -.11f, -1) };
        mesh.colors = new[] { new Color(.13f, .47f, .79f, .81f), new Color(.71f, .19f, .37f, .63f), new Color(.29f, .83f, .21f, .91f), new Color(.59f, .31f, .67f, .47f) };
        for (int channel = 0; channel < 4; channel++)
            mesh.SetUVs(channel, new List<Vector4> { new Vector4(.03f, .09f, .19f + channel * .03f, 1), new Vector4(.91f, .07f, .31f, 1), new Vector4(.87f, .93f, .47f, 1), new Vector4(.11f, .81f, .63f, 1) });
        // Separate front/back triangles preserve native Cull Front/Back behavior.
        mesh.triangles = new[] { 0, 2, 1, 0, 3, 2, 0, 1, 2, 0, 2, 3 };
        mesh.RecalculateBounds(); return mesh;
    }
    private Mesh CreateWitness()
    {
        var mesh = Own(new Mesh { name = "LiveModelSource nonuniform real-depth witness" });
        mesh.vertices = new[]
        {
            new Vector3(-3, -3, .85f), new Vector3(3, -3, 1.37f), new Vector3(3, 3, 1.91f), new Vector3(-3, 3, 1.11f),
            new Vector3(-.16f, -.23f, -.69f), new Vector3(.53f, -.17f, -.43f), new Vector3(.29f, .41f, -.57f)
        };
        mesh.colors = new[] { new Color(.12f,.21f,.31f,.63f), new Color(.41f,.17f,.27f,.71f), new Color(.29f,.51f,.23f,.83f), new Color(.19f,.39f,.43f,.59f), new Color(.81f,.23f,.39f,.77f), new Color(.59f,.69f,.13f,.67f), new Color(.37f,.31f,.71f,.89f) };
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 5, 6 }; mesh.RecalculateBounds(); return mesh;
    }
    internal void Render(DrawTarget target, Rect viewport, Material actor, int pass, int cameraIndex)
    {
        Vector3 cameraPosition = cameraIndex == 0 ? new Vector3(.17f, .13f, -3.1f) : new Vector3(-.31f, .27f, -3.7f);
        Quaternion rotation = Quaternion.LookRotation(new Vector3(.03f, .01f, .02f) - cameraPosition, Vector3.up);
        Matrix4x4 view = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(cameraPosition, rotation, Vector3.one).inverse;
        var projection = GL.GetGPUProjectionMatrix(Matrix4x4.Perspective(cameraIndex == 0 ? 41 : 49, viewport.width / viewport.height, .13f, 13), true);
        Matrix4x4 model = Matrix4x4.TRS(new Vector3(.08f, -.04f, .02f), Quaternion.Euler(11, -9, 7), new Vector3(.91f, 1.09f, .83f));
        using (var command = new CommandBuffer { name = "Native/source character exact-pass witness" })
        {
            command.SetRenderTarget(target.ColorHandle.nameID, target.DepthHandle.nameID);
            command.SetViewport(new Rect(0, 0, target.Color.width, target.Color.height));
            command.ClearRenderTarget(true, true, Sentinel, SystemInfo.usesReversedZBuffer ? 0 : 1);
            command.SetViewport(viewport); command.SetViewProjectionMatrices(view, projection);
            command.SetGlobalMatrix("unity_MatrixV", view); command.SetGlobalMatrix("unity_MatrixInvV", view.inverse);
            command.SetGlobalMatrix("unity_MatrixVP", projection * view); command.SetGlobalMatrix("glstate_matrix_projection", projection);
            command.SetGlobalVector("_WorldSpaceCameraPos", cameraPosition);
            command.SetGlobalVector("_ScreenParams", new Vector4(viewport.width, viewport.height, 1 + 1 / viewport.width, 1 + 1 / viewport.height));
            command.SetGlobalVector("_ProjectionParams", new Vector4(-1, .13f, 13, 1f / 13));
            command.SetGlobalVector("_MainLightPosition", new Vector4(.31f, .77f, -.51f, 0));
            command.SetGlobalVector("_MainLightColor", new Vector4(.81f, .71f, .63f, 1));
            command.SetGlobalVector("_GlobalMipBias", new Vector4(.19f, 1, 0, 0));
            command.SetGlobalVector("_Global_FogMinDistance", new Vector4(.1f, .2f, .3f, 1.9f));
            command.SetGlobalVector("_Global_FogLength", new Vector4(7, 8, 9, 7.1f));
            command.SetGlobalFloat("_Global_MaxDensity", .71f); command.SetGlobalFloat("_Global_MaxHeight", 9.3f);
            command.SetGlobalVector("_Global_FogColor", new Vector4(.17f, .23f, .31f, .47f));
            command.SetGlobalVector("_Global_FogWorld_Origin", new Vector4(.11f, -.09f, .17f, 1));
            command.SetGlobalVector("_GlobalToonColor", new Vector4(.79f, .73f, .83f, .91f));
            command.SetGlobalVector("_GlobalRimColor", new Vector4(.67f, .49f, .71f, .83f));
            command.SetGlobalVector("_GlobalDirtColor", new Vector4(.21f, .17f, .13f, .71f));
            command.SetGlobalVector("_GlobalDirtToonColor", new Vector4(.13f, .17f, .09f, .67f));
            command.SetGlobalVector("_GlobalDirtRimSpecularColor", new Vector4(.37f, .29f, .17f, .79f));
            command.SetGlobalFloat("_GlobalOutlineWidth", 1.13f); command.SetGlobalFloat("_GlobalOutlineOffset", .007f);
            command.SetGlobalFloat("_GlobalCameraFov", cameraIndex == 0 ? 41 : 49);
            command.SetGlobalFloat("_AuraWidth", .031f); command.SetGlobalFloat("_Fresnel", 1.19f);
            command.SetGlobalVector("_ViewDir", new Vector4(.19f, .07f, -.93f, 0));
            command.SetGlobalFloat("_BoldOutlineWidth", .023f); command.SetGlobalVector("_BoldOutlineColor", new Vector4(.19f, .11f, .31f, .63f));
            command.SetGlobalVector("_ProjectorColor", new Vector4(.41f, .31f, .59f, .47f));
            var projector = Matrix4x4.identity; projector.m00 = .43f; projector.m11 = .39f; projector.m03 = .47f; projector.m13 = .53f;
            command.SetGlobalMatrix("unity_Projector", projector);
            var clip = Matrix4x4.identity; clip.m00 = .17f; clip.m11 = .23f; clip.m03 = .5f; clip.m13 = .5f; clip.m23 = .63f;
            command.SetGlobalMatrix("unity_ProjectorClip", clip);
            command.SetGlobalTexture("_ProjectorTex", Pattern("_ProjectorTex"));
            command.DrawMesh(witnessMesh, Matrix4x4.identity, probe, 0, 0);
            if (actor != null)
            {
                if (pass >= 0) command.DrawMesh(actorMesh, model, actor, 0, pass);
                else if (pass == -2)
                {
                    // Schedule the real native character surface sequence, rather than
                    // replacing it with a fixture shader or a generic forward pass.
                    for (int i = 0; i < actor.passCount; i++)
                    {
                        string mode = actor.shader.FindPassTagValue(i, new ShaderTagId("LightMode")).name;
                        if (mode == "PreUniversalForward" || mode == "UniversalForward" || mode == "SRPDEFAULTUNLIT"
                            || mode == "SRPDefaultUnlit" || mode == "Outline" || mode == "BoldOutline" || mode.Length == 0)
                            command.DrawMesh(actorMesh, model, actor, 0, i);
                    }
                }
            }
            Graphics.ExecuteCommandBuffer(command);
        }
    }
    internal Color[] Compose(DrawTarget source, Rect viewport, bool includeDepth)
    {
        int width = (int)viewport.width, height = (int)viewport.height;
        string key = width + "x" + height;
        if (!composed.TryGetValue(key, out var output))
        {
            output = Own(new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear)
            { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp });
            Assert.That(output.Create(), Is.True); composed.Add(key, output);
        }
        using (var command = new CommandBuffer { name = "Native/source final logical viewport" })
        {
            command.SetRenderTarget(output); command.SetViewport(new Rect(0, 0, width, height));
            var block = new MaterialPropertyBlock(); block.SetTexture("_MainTex", source.Color);
            block.SetTexture("_DepthTex", source.Depth);
            block.SetVector("_SourceScaleBias", new Vector4(viewport.width / source.Color.width, viewport.height / source.Color.height, viewport.x / source.Color.width, viewport.y / source.Color.height));
            command.DrawProcedural(Matrix4x4.identity, probe, includeDepth ? 1 : 2, MeshTopology.Triangles, 3, 1, block);
            Graphics.ExecuteCommandBuffer(command);
        }
        return Read(output);
    }
    internal Color[] Read(RenderTexture texture)
    {
        var previous = RenderTexture.active;
        try
        {
            if (readback.width != texture.width || readback.height != texture.height) readback.Reinitialize(texture.width, texture.height);
            RenderTexture.active = texture; readback.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0, false); readback.Apply(false, false);
            return readback.GetPixels();
        }
        finally { RenderTexture.active = previous; }
    }
    internal static float MaxDifference(Color[] a, Color[] b)
    {
        Assert.That(a.Length, Is.EqualTo(b.Length)); float maximum = 0;
        for (int i = 0; i < a.Length; i++) for (int c = 0; c < 4; c++) maximum = Mathf.Max(maximum, Mathf.Abs(a[i][c] - b[i][c]));
        return maximum;
    }
    internal static void AssertImage(Color[] actual, Color[] expected, float tolerance, string label)
    {
        Assert.That(actual.Length, Is.EqualTo(expected.Length), label);
        float maximum = 0; double squareError = 0; int worst = 0, worstChannel = 0;
        for (int i = 0; i < actual.Length; i++) for (int c = 0; c < 4; c++)
        {
            if (float.IsNaN(actual[i][c]) || float.IsInfinity(actual[i][c]) || float.IsNaN(expected[i][c]) || float.IsInfinity(expected[i][c]))
                Assert.Fail(label + " nonfinite GPU output at pixel " + i + " channel " + c);
            float difference = Mathf.Abs(actual[i][c] - expected[i][c]); squareError += difference * difference;
            if (difference > maximum) { maximum = difference; worst = i; worstChannel = c; }
        }
        double rmse = Math.Sqrt(squareError / (actual.Length * 4));
        Assert.That(maximum, Is.LessThanOrEqualTo(tolerance), label + " max=" + maximum + " rmse=" + rmse + " worst=" + worst + "/" + worstChannel);
    }
    public void Dispose()
    {
        if (disposed) return; disposed = true;
        foreach (var pair in oldFloats) Shader.SetGlobalFloat(pair.Key, pair.Value);
        foreach (var pair in oldVectors) Shader.SetGlobalVector(pair.Key, pair.Value);
        foreach (var pair in oldMatrices) Shader.SetGlobalMatrix(pair.Key, pair.Value);
        foreach (var pair in oldTextures) Shader.SetGlobalTexture(pair.Key, pair.Value);
        foreach (var pair in oldKeywords) { if (pair.Value) Shader.EnableKeyword(pair.Key); else Shader.DisableKeyword(pair.Key); }
        foreach (var target in targets) target.Dispose(); targets.Clear();
        for (int i = owned.Count - 1; i >= 0; i--)
        {
            if (owned[i] is RenderTexture rt) rt.Release();
            if (owned[i] != null) Object.DestroyImmediate(owned[i]);
        }
        owned.Clear();
    }
}
