using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Central runner only. This source never treats shader census/compilation as GPU acceptance.
// Every native pass and every shipped keyword cross-product is compared to a DISTINCT source.
public sealed class LiveStageSourceShaderGpuTests
{
    [TestCaseSource(typeof(LiveStageSourceShaderCensus), nameof(LiveStageSourceShaderCensus.NativeFamilies))]
    public void AllPassesAndNativeKeywordsMatchOnRealDepthStencilAndAsymmetricPaddedTargets(string identity)
    {
        using (var native = new LiveStageSourceShaderNativeReference())
        using (var fixture = new LiveStageSourceShaderGpuFixture())
        {
            var family = LiveStageSourceShaderCensus.Find(identity);
            var reference = fixture.Material(native.Load(family));
            var source = fixture.Material(LiveStageSourceShaderLibrary.Require(identity));
            Assert.That(source.shader, Is.Not.SameAs(reference.shader));
            Assert.That(ShaderUtil.ShaderHasError(source.shader), Is.False);
            var a = fixture.Target(61, 79); var b = fixture.Target(61, 79);
            var viewport = new Rect(7, 9, 39, 53);
            fixture.Bind(reference, family, 0); fixture.Bind(source, family, 0);
            int draws = 0;
            for (int pass = 0; pass < family.Passes.Length; pass++)
            {
                foreach (var keywords in family.Passes[pass].Keywords)
                {
                    fixture.Keywords(reference, keywords); fixture.Keywords(source, keywords);
                    if ((draws & 1) == 0)
                    {
                        fixture.Render(a, viewport, reference, pass, 0, 0);
                        fixture.Render(b, viewport, source, pass, 0, 0);
                    }
                    else
                    {
                        fixture.Render(b, viewport, source, pass, 0, 0);
                        fixture.Render(a, viewport, reference, pass, 0, 0);
                    }
                    string label = identity + " pass " + pass + " " + family.Passes[pass].Name + " [" + string.Join(",", keywords) + "]";
                    LiveStageSourceShaderGpuFixture.AssertImage(fixture.Read(b.Color), fixture.Read(a.Color), .004f, label + " RGBA");
                    LiveStageSourceShaderGpuFixture.AssertImage(fixture.Compose(b, viewport, true), fixture.Compose(a, viewport, true), .001f, label + " real depth");
                    LiveStageSourceShaderGpuFixture.AssertImage(fixture.ReadStencil(b, viewport), fixture.ReadStencil(a, viewport), 0f, label + " stencil");
                    draws++;
                }
                fixture.Keywords(reference, family.Passes[pass].Keywords[0]);
                fixture.Render(a, viewport, reference, pass, 0, 0);
                var repeated = fixture.Read(a.Color);
                fixture.Render(a, viewport, reference, pass, 0, 0);
                LiveStageSourceShaderGpuFixture.AssertImage(fixture.Read(a.Color), repeated, .0002f, identity + " native repeat noise pass " + pass);
            }
            Assert.That(draws, Is.GreaterThanOrEqualTo(family.Passes.Length));
            fixture.Render(a, viewport, null, -1, 0, 0);
            var witness = fixture.Compose(a, viewport, true);
            Assert.That(witness.Max(c => c.b) - witness.Min(c => c.b), Is.GreaterThan(.005f), "Real depth must be nonuniform, not a clear/depth-texture substitute.");
            Assert.That(witness.Max(c => c.r) - witness.Min(c => c.r), Is.GreaterThan(.05f), "Asymmetric background must actually rasterize.");
        }
    }

    [TestCaseSource(typeof(LiveStageSourceShaderCensus), nameof(LiveStageSourceShaderCensus.NativeFamilies))]
    public void SurfaceSequenceParameterStatesAndReverseCameraOrderMatchThroughFinalComposition(string identity)
    {
        using (var native = new LiveStageSourceShaderNativeReference())
        using (var fixture = new LiveStageSourceShaderGpuFixture())
        {
            var family = LiveStageSourceShaderCensus.Find(identity);
            var reference = fixture.Material(native.Load(family)); var source = fixture.Material(LiveStageSourceShaderLibrary.Require(identity));
            var mainA = fixture.Target(61, 79); var mainB = fixture.Target(61, 79);
            var insetA = fixture.Target(87, 63); var insetB = fixture.Target(87, 63);
            var portrait = new Rect(7, 9, 39, 53); var landscape = new Rect(11, 5, 57, 39);
            var active = family.Passes.SelectMany(p => p.Keywords).OrderByDescending(k => k.Length).First();
            for (int state = 0; state < 4; state++)
            {
                fixture.Bind(reference, family, state); fixture.Bind(source, family, state);
                fixture.Keywords(reference, active); fixture.Keywords(source, active);
                fixture.Render(mainA, portrait, reference, -2, 0, state);
                fixture.Render(mainB, portrait, source, -2, 0, state);
                fixture.Render(insetB, landscape, source, -2, 1, state);
                fixture.Render(insetA, landscape, reference, -2, 1, state);
                var main = fixture.Compose(mainB, portrait, false); var inset = fixture.Compose(insetB, landscape, false);
                LiveStageSourceShaderGpuFixture.AssertImage(main, fixture.Compose(mainA, portrait, false), .005f, identity + " main state " + state);
                LiveStageSourceShaderGpuFixture.AssertImage(inset, fixture.Compose(insetA, landscape, false), .005f, identity + " inset state " + state);
                fixture.Render(insetA, landscape, reference, -2, 1, state);
                fixture.Render(insetB, landscape, source, -2, 1, state);
                fixture.Render(mainB, portrait, source, -2, 0, state);
                fixture.Render(mainA, portrait, reference, -2, 0, state);
                LiveStageSourceShaderGpuFixture.AssertImage(fixture.Compose(mainB, portrait, false), main, .0002f, identity + " main history");
                LiveStageSourceShaderGpuFixture.AssertImage(fixture.Compose(insetB, landscape, false), inset, .0002f, identity + " inset history");
            }
            // Native deliberately contains zero-position/zero-fragment placeholder passes;
            // per-pass equality alone can be vacuous. Require the REAL family sequence to
            // change either color OR actual depth OR stencil against the same background.
            fixture.Bind(reference, family, 0); fixture.Bind(source, family, 0);
            fixture.Keywords(reference, Array.Empty<string>()); fixture.Keywords(source, Array.Empty<string>());
            fixture.Render(mainA, portrait, null, -1, 0, 0);
            var background = fixture.Compose(mainA, portrait, false); var backgroundDepth = fixture.Compose(mainA, portrait, true);
            var backgroundStencil = fixture.ReadStencil(mainA, portrait);
            fixture.Render(mainA, portrait, reference, -2, 0, 0);
            fixture.Render(mainB, portrait, source, -2, 0, 0);
            var actualReference = fixture.Compose(mainA, portrait, false);
            var actualSource = fixture.Compose(mainB, portrait, false);
            float effect = Mathf.Max(LiveStageSourceShaderGpuFixture.MaxDifference(background, actualReference),
                LiveStageSourceShaderGpuFixture.MaxDifference(backgroundDepth, fixture.Compose(mainA, portrait, true)),
                LiveStageSourceShaderGpuFixture.MaxDifference(backgroundStencil, fixture.ReadStencil(mainA, portrait)));
            Assert.That(effect, Is.GreaterThan(.001f), identity + " family witness must not be an equal-clear/no-op comparison.");
            LiveStageSourceShaderGpuFixture.AssertImage(actualSource, actualReference, .005f, identity + " nonvacuous source sequence");
        }
    }

    [TestCase("Gallop/3D/Live/Stage/DefaultShadow")]
    [TestCase("Gallop/3D/Live/Stage/DefaultShadowNoAmbient")]
    [TestCase("Gallop/3D/Live/Stage/StageDefaultShadowPanel")]
    public void NativeAdditionalShadowLoopAndComparisonSamplerActuallyAffectOutput(string identity)
    {
        using (var native = new LiveStageSourceShaderNativeReference())
        using (var fixture = new LiveStageSourceShaderGpuFixture())
        {
            var family = LiveStageSourceShaderCensus.Find(identity);
            var reference = fixture.Material(native.Load(family)); var source = fixture.Material(LiveStageSourceShaderLibrary.Require(identity));
            var a = fixture.Target(61, 79); var b = fixture.Target(61, 79); var viewport = new Rect(7, 9, 39, 53);
            fixture.Bind(reference, family, 0); fixture.Bind(source, family, 0);
            var keywords = new[] { "_MAIN_LIGHT_SHADOWS", "_ADDITIONAL_LIGHTS", "_ADDITIONAL_LIGHT_SHADOWS", "USE_SHADOW_PARAM" };
            fixture.Keywords(reference, keywords); fixture.Keywords(source, keywords);
            fixture.Render(a, viewport, reference, -2, 0, 0, true);
            fixture.Render(b, viewport, source, -2, 0, 0, true);
            var shadowed = fixture.Compose(a, viewport, false);
            LiveStageSourceShaderGpuFixture.AssertImage(fixture.Compose(b, viewport, false), shadowed, .005f, identity + " real comparison-shadow loop");
            fixture.Render(a, viewport, reference, -2, 0, 0, false);
            fixture.Render(b, viewport, source, -2, 0, 0, false);
            var unshadowed = fixture.Compose(a, viewport, false);
            Assert.That(LiveStageSourceShaderGpuFixture.MaxDifference(shadowed, unshadowed), Is.GreaterThan(.001f), "Test must exercise native additional-shadow arrays/loops, not disable their count or use a white shadow map.");
            LiveStageSourceShaderGpuFixture.AssertImage(fixture.Compose(b, viewport, false), unshadowed, .005f, identity + " zero shadow-strength control");
        }
    }
}

internal sealed class LiveStageSourceShaderGpuFixture : IDisposable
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
            ColorHandle = system.Alloc(new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear)
                { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "StageSource color" });
            DepthHandle = system.Alloc(new RenderTexture(width, height, 24, RenderTextureFormat.Depth, RenderTextureReadWrite.Linear)
                { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "StageSource actual depth/stencil" });
            Assert.That(Color.Create(), Is.True); Assert.That(Depth.Create(), Is.True);
        }
        public void Dispose() { ColorHandle.Release(); DepthHandle.Release(); system.Dispose(); }
    }

    private readonly List<Object> owned = new List<Object>();
    private readonly List<DrawTarget> targets = new List<DrawTarget>();
    private readonly Dictionary<string, float> oldFloats = new Dictionary<string, float>();
    private readonly Dictionary<string, Vector4> oldVectors = new Dictionary<string, Vector4>();
    private readonly Dictionary<string, Matrix4x4> oldMatrices = new Dictionary<string, Matrix4x4>();
    private readonly Dictionary<string, Texture> oldTextures = new Dictionary<string, Texture>();
    private readonly Dictionary<string, bool> oldKeywords = new Dictionary<string, bool>();
    private readonly Dictionary<string, Texture2D> patterns = new Dictionary<string, Texture2D>();
    private readonly Dictionary<string, RenderTexture> composed = new Dictionary<string, RenderTexture>();
    private readonly Material probe;
    private readonly Mesh surface, witness;
    private readonly Texture2D readback;
    private readonly RenderTexture shadowMap;
    private readonly int shadowSlots, lightSlots, customSlots, mainShadowSlots;
    private bool disposed;
    private static readonly Color Sentinel = new Color(.07f, .13f, .23f, .61f);

    internal LiveStageSourceShaderGpuFixture()
    {
        if (!SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat) || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)
            || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth) || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Shadowmap))
            Assert.Ignore("Requires float color and actual depth/comparison attachments; skip is NOT native parity acceptance.");
        foreach (string name in LiveStageSourceShaderCensus.FloatGlobals) oldFloats[name] = Shader.GetGlobalFloat(name);
        foreach (string name in LiveStageSourceShaderCensus.VectorGlobals.Concat(new[] { "_ProjectionParams" }).Distinct()) oldVectors[name] = Shader.GetGlobalVector(name);
        foreach (string name in LiveStageSourceShaderCensus.MatrixGlobals) oldMatrices[name] = Shader.GetGlobalMatrix(name);
        // Native array globals are supplied via a per-draw property block, avoiding
        // persistent Shader.SetGlobal*Array state that Unity cannot reset to empty.
        foreach (string name in LiveStageSourceShaderCensus.VariantKeywords) oldKeywords[name] = Shader.IsKeywordEnabled(name);
        foreach (string name in new[] { "_ProjectorTex", "_CameraDepthTexture", "_MainLightShadowmapTexture", "_AdditionalLightsShadowmapTexture", "_LightTexture0" }) oldTextures[name] = Shader.GetGlobalTexture(name);
        try
        {
            probe = Material(Shader.Find("Hidden/UmaViewer/Tests/LiveStageSourceShaderGpuProbe"));
            surface = CreateSurface(); witness = CreateWitness(); readback = Own(new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true));
            shadowMap = Own(new RenderTexture(47, 31, 24, RenderTextureFormat.Shadowmap, RenderTextureReadWrite.Linear)
                { name = "StageSource comparison depth", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp });
            Assert.That(shadowMap.Create(), Is.True);
            using (var command = new CommandBuffer { name = "Asymmetric real shadow depth" })
            {
                command.SetRenderTarget(shadowMap); command.SetViewport(new Rect(0, 0, shadowMap.width, shadowMap.height));
                command.ClearRenderTarget(true, false, Color.clear, SystemInfo.usesReversedZBuffer ? 0 : 1);
                command.DrawProcedural(Matrix4x4.identity, probe, 3, MeshTopology.Triangles, 3);
                Graphics.ExecuteCommandBuffer(command);
            }
            // Native schema supplies these counts; never size arrays from song content.
            shadowSlots = LiveStageSourceShaderCpuReference.AdditionalShadowSlots;
            lightSlots = LiveStageSourceShaderCpuReference.AdditionalLightSlots;
            customSlots = LiveStageSourceShaderCpuReference.CustomLightSlots;
            mainShadowSlots = LiveStageSourceShaderCpuReference.MainShadowSlots;
        }
        catch { Dispose(); throw; }
    }
    private T Own<T>(T value) where T : Object { value.hideFlags = HideFlags.HideAndDontSave; owned.Add(value); return value; }
    internal Material Material(Shader shader) { Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True); return Own(new Material(shader)); }
    internal DrawTarget Target(int width, int height) { var target = new DrawTarget(width, height); targets.Add(target); return target; }
    private Texture2D Pattern(string name)
    {
        if (patterns.TryGetValue(name, out var found)) return found;
        int seed = 17; foreach (char c in name) seed = unchecked(seed * 31 + c); seed &= 0x7fffffff;
        var texture = Own(new Texture2D(17, 13, TextureFormat.RGBAFloat, true, true)
            { name = "StageSource pattern " + name, filterMode = FilterMode.Bilinear, wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Mirror });
        var pixels = new Color[17 * 13];
        for (int y = 0; y < 13; y++) for (int x = 0; x < 17; x++)
            pixels[y * 17 + x] = new Color(.07f + .81f * (x + 1f) / 18f, .06f + .78f * (y + 1f) / 14f,
                .12f + .77f * ((x * 3 + y * 5 + seed % 13) % 9) / 8f, .18f + .71f * ((x + y * 2) % 7) / 6f);
        texture.SetPixels(pixels); texture.Apply(true, false); patterns.Add(name, texture); return texture;
    }
    internal void Bind(Material material, LiveStageSourceShaderCensus.Family family, int state)
    {
        var uniforms = new HashSet<string>(family.Uniforms, StringComparer.Ordinal);
        for (int i = 0; i < material.shader.GetPropertyCount(); i++)
        {
            string name = material.shader.GetPropertyName(i); var type = material.shader.GetPropertyType(i);
            if (type == ShaderPropertyType.Texture)
            {
                material.SetTexture(name, Pattern(name)); material.SetTextureScale(name, new Vector2(.71f, 1.23f)); material.SetTextureOffset(name, new Vector2(.13f, -.07f));
            }
            else if (type == ShaderPropertyType.Color) material.SetColor(name, new Color(.73f, .61f, .49f, .79f));
        }
        // Deliberately adversarial TEST inputs, not production constants/fallbacks.
        void F(string name, float value) { if (material.HasProperty(name) || uniforms.Contains(name)) material.SetFloat(name, value); }
        void I(string name, int value) { if (material.HasProperty(name) || uniforms.Contains(name)) material.SetInt(name, value); }
        void V(string name, Vector4 value) { if (material.HasProperty(name) || uniforms.Contains(name)) material.SetVector(name, value); }
        V("_MainTex_ST", new Vector4(.71f, 1.23f, .13f, -.07f)); V("_AmbientColor", new Vector4(.61f, .49f, .73f, .83f));
        V("_BlinkLightColor", new Vector4(.79f, .37f, .61f, .11f)); V("_MulColor0", new Vector4(.63f, .77f, .41f, .71f));
        V("_AddColor", new Vector4(.07f, .13f, .19f, .23f)); V("_UVAdjust", new Vector4(.81f, 1.17f, .09f, -.11f));
        F("_ColorPower", .83f); F("_ColorPowerMultiply", .67f); F("_ColorFade", .79f); F("_BlendFactor", .61f);
        F("_UseNormalCorrection", state % 2); F("_AlphaCutoff", state == 1 ? .67f : .31f); F("_Cutoff", state == 1 ? .61f : .23f);
        F("_CutoffHeight", state == 1 ? .21f : -.37f); F("_FadeoutHeightStart", .53f); F("_FadeoutHeightEnd", -.41f); F("_FadeoutHeightLength", .94f);
        F("_AppTime", .37f + state * .29f); F("_UVScrollX", .13f); F("_UVScrollY", -.19f); F("_UVScrollOffsetX", .11f); F("_UVScrollOffsetY", -.07f);
        V("_WaveDir", new Vector4(.13f, .83f, -.27f, 0)); F("_WaveFreq", 1.73f); F("_WaveSpeed", .43f); F("_WaveSize", .037f); F("_WaveAmp", .041f);
        F("_IsWorldWave", state % 2); F("_IsWaveVertexPower", (state + 1) % 2); F("_IsResetWaveVertexAlpha", state % 2);
        F("_IsWaveDirNormal", state == 2 ? 1 : 0); F("_IsWaveHorizontal", state == 3 ? 1 : 0);
        V("_WorldSize", new Vector4(2.7f, 3.9f, 1.7f, 1)); F("_HeightCutoff", -.47f); F("_HeightFactor", .79f); F("_WindPowerSub", .073f);
        F("_USpeed", .17f); F("_VSpeed", .23f); F("_XPower", .31f); F("_ZPower", .29f);
        F("_SubTextureAlpha", .47f); F("_DistortionPower", .031f); F("_DistortionSubTexPower", .71f); F("_DistortionSubTexOffset", .13f);
        F("_TransmittedLightMaskScale", .73f); F("_Bias", .29f); F("_ShineContrast", 1.31f); F("_ShineContrastCenter", .47f);
        F("_PrismThresholdMin", .13f); F("_PrismThresholdMax", .71f); F("_FresnelThreshold", .31f); F("_PrismRate", .57f); F("_LightRate", .43f);
        V("_ShadowFadeCenter", new Vector4(.13f, -.11f, .09f, 0)); V("_ShadowFadeFront", new Vector4(.31f, .17f, -.79f, 0));
        V("_ShadowFadeParam", new Vector4(3.7f, .11f, 2.3f, .19f)); V("_ShadowStartColor", new Vector4(.13f, .29f, .41f, 1)); V("_ShadowEndColor", new Vector4(.67f, .53f, .31f, 1));
        F("_AdditionalLightShadowRenderType", state % 2);
        F("_ToonStep", .53f); F("_ToonFeather", .19f); F("_SpecularPower", .23f); F("_RimFeather", .31f); F("_RimFeather2", .27f);
        F("_NormalizeNormal", 1); F("_EnvRate", .41f); F("_EnvBias", .57f); F("_DirtRate", .28f); F("_DirtScale", .67f); F("_Saturation", .77f);
        F("_EmissiveIntensity", .37f); F("_EmissiveRimIntensity", .19f); F("_EmissiveRimPower", 1.3f); F("_OutlineWidth", .83f);
        V("_OriginalDirectionalLightDir", new Vector4(.23f, .81f, -.51f, 0)); I("_UseOriginalDirectionalLight", state % 2); I("_UseOptionMaskMap", 1);
        I("_GradientBlendMode", state); I("_IsGradientScreenMode", state % 2); I("_IsGradientOutline", 1);
        F("_GradientBlendAlpha", .43f); F("_GradientScale", 1.21f); F("_GradientOffset", -.09f);
        V("_GradientStartPos", new Vector4(-.7f, -.4f, 0, 0)); V("_GradientEndPos", new Vector4(.8f, .6f, .2f, 0));
        V("_ReflectionOffsetScaleUV", new Vector4(.17f, .08f, .81f, 1.13f)); F("_ReflectionPowVal", 1.4f); F("_ReflectionRate", .51f); F("_ReflectionBias", .3f);
        V("_HightLightParam", new Vector4(.08f, 1.31f, 1.77f, .67f)); V("_UVEmissiveRange", new Vector4(.77f, .69f, .08f, .14f)); V("_UVEmissiveScroll", new Vector4(.13f, .29f, 0, 0)); F("_UVEmissivePower", .69f);
        F("_HologramAlpha", .63f); F("_HologramEmission", .21f); F("_HologramVoxelEnable", state % 2); F("_HologramVoxelIntensity", .19f); F("_HologramVoxelSmoothness", .47f);
        V("_HologramBaseColor", new Vector4(.29f, .61f, .47f, .83f)); V("_HologramRimColor", new Vector4(.7f, .19f, .59f, .72f));
        V("_Direction", new Vector4(.19f, .91f, -.23f, 0)); F("_Grain", .17f); F("_ColorFlickerSpeed", .29f); F("_ScanTiling", 1.3f); F("_ScanSpeed", .31f);
        F("_GlowTiling", .73f); F("_GlowSpeed", .23f); F("_HologramGlowIntensity", .29f); F("_RimHoloIntensity", .17f); F("_RimHoloPower", 1.1f); F("_GlitchSpeed", .71f); F("_GlitchIntensity", .11f);
        F("_ZWrite", state == 1 ? 0 : 1); F("_ZTest", state == 2 ? (int)CompareFunction.Greater : (int)CompareFunction.LessEqual);
        I("_StencilMask", 3); I("_StencilComp", state == 2 ? (int)CompareFunction.NotEqual : (int)CompareFunction.Always); I("_StencilOp", state == 3 ? (int)StencilOp.Zero : (int)StencilOp.Replace);
        F("_Cull", state % 3); F("_CullMode", state % 3); F("_SrcBlend", (int)BlendMode.SrcAlpha); F("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        F("_BlendSrc", (int)BlendMode.SrcAlpha); F("_BlendDst", (int)BlendMode.OneMinusSrcAlpha); F("_BlendOp", (int)BlendOp.Add);
        foreach (string texture in new[] { "_HologramNoiseTex", "_LightTexture0" }) if (uniforms.Contains(texture)) material.SetTexture(texture, Pattern(texture));
    }
    internal void Keywords(Material material, string[] enabled)
    {
        foreach (string keyword in LiveStageSourceShaderCensus.VariantKeywords) { Shader.DisableKeyword(keyword); material.DisableKeyword(keyword); }
        foreach (string keyword in enabled) material.EnableKeyword(keyword);
    }
    private Mesh CreateSurface()
    {
        var mesh = Own(new Mesh { name = "StageSource asymmetric native mesh" });
        // Separate front/back regions, not coincident reverse triangles: Cull Off cannot
        // accidentally pass by producing the same visible winding as native Cull Back.
        mesh.vertices = new[] { new Vector3(-.88f,-.71f,-.08f), new Vector3(.73f,-.59f,.11f), new Vector3(.66f,.82f,-.17f), new Vector3(-.61f,.67f,.19f), new Vector3(-.77f,.23f,-.09f), new Vector3(-.19f,.13f,-.13f), new Vector3(-.43f,.71f,-.07f) };
        mesh.normals = new[] { new Vector3(-.22f,.14f,-.91f), new Vector3(.19f,-.17f,-1.07f), new Vector3(.31f,.25f,-.84f), new Vector3(-.29f,.37f,-.96f), Vector3.back, Vector3.back, Vector3.back };
        mesh.tangents = Enumerable.Repeat(new Vector4(.91f,.17f,.07f,1),7).ToArray();
        mesh.colors = new[] { new Color(.13f,.47f,.79f,.81f),new Color(.71f,.19f,.37f,.63f),new Color(.29f,.83f,.21f,.91f),new Color(.59f,.31f,.67f,.47f),new Color(.73f,.17f,.41f,.61f),new Color(.31f,.79f,.19f,.83f),new Color(.43f,.23f,.71f,.59f) };
        for (int channel=0;channel<4;channel++) mesh.SetUVs(channel,new List<Vector4>{new Vector4(.03f,.09f,.19f+channel*.03f,1),new Vector4(.91f,.07f,.31f,1),new Vector4(.87f,.93f,.47f,1),new Vector4(.11f,.81f,.63f,1),new Vector4(.17f,.29f,.39f,1),new Vector4(.73f,.19f,.51f,1),new Vector4(.43f,.83f,.67f,1)});
        mesh.triangles = new[] {0,2,1,0,3,2,4,5,6}; mesh.RecalculateBounds(); return mesh;
    }
    private Mesh CreateWitness()
    {
        var mesh=Own(new Mesh{name="StageSource nonuniform depth/stencil witness"});
        mesh.vertices=new[]{new Vector3(-3,-3,.85f),new Vector3(3,-3,1.37f),new Vector3(3,3,1.91f),new Vector3(-3,3,1.11f),new Vector3(-.16f,-.23f,-.69f),new Vector3(.53f,-.17f,-.43f),new Vector3(.29f,.41f,-.57f)};
        mesh.colors=new[]{new Color(.12f,.21f,.31f,.63f),new Color(.41f,.17f,.27f,.71f),new Color(.29f,.51f,.23f,.83f),new Color(.19f,.39f,.43f,.59f),new Color(.81f,.23f,.39f,.77f),new Color(.59f,.69f,.13f,.67f),new Color(.37f,.31f,.71f,.89f)};
        mesh.triangles=new[]{0,1,2,0,2,3,4,5,6};mesh.RecalculateBounds();return mesh;
    }
    private void Shadows(CommandBuffer command, MaterialPropertyBlock block, bool enabled, int state)
    {
        var shadow = Matrix4x4.identity; shadow.m00=.23f;shadow.m11=.27f;shadow.m22=.13f;shadow.m03=.47f;shadow.m13=.51f;shadow.m23=.43f;
        block.SetMatrixArray("_MainLightWorldToShadow", Enumerable.Repeat(shadow,mainShadowSlots).ToArray());
        command.SetGlobalVector("_MainLightShadowParams",new Vector4(enabled?.79f:0, state%2, .07f,.13f));
        command.SetGlobalVector("_MainLightShadowmapSize",new Vector4(1f/shadowMap.width,1f/shadowMap.height,shadowMap.width,shadowMap.height));
        command.SetGlobalTexture("_MainLightShadowmapTexture",shadowMap);command.SetGlobalTexture("_AdditionalLightsShadowmapTexture",shadowMap);
        var positions=new Vector4[lightSlots];var parameters=new Vector4[shadowSlots];var ranges=new Vector4[shadowSlots];var matrices=new Matrix4x4[shadowSlots];var lightMatrices=new Matrix4x4[shadowSlots];
        for(int i=0;i<shadowSlots;i++)
        {
            parameters[i]=new Vector4(enabled?.71f:0,state%2,0,-1);ranges[i]=new Vector4(.03f,.97f,.07f,.93f);matrices[i]=shadow;lightMatrices[i]=shadow;
        }
        for(int i=0;i<Math.Min(2,shadowSlots);i++){parameters[i].w=i;positions[i]=new Vector4(.31f+i*.47f,.73f-i*.13f,-1.17f,1);}
        // This skip path proves the native continue branch and signed ftoi/ilt are live.
        if(shadowSlots>2)parameters[2].w=-1;
        var indices=new float[customSlots];indices[0]=1;if(customSlots>1)indices[1]=0;
        command.SetGlobalVector("_AdditionalLightsCount",new Vector4(3,0,0,0));
        // The native loop uses min(_AdditionalLightsCount.x,unity_LightData.y).
        // Supply the per-draw lane as well as the global to defeat engine defaults.
        block.SetVector("unity_LightData",new Vector4(0,3,1,0));
        block.SetVectorArray("_AdditionalLightsPosition",positions);block.SetVectorArray("_AdditionalShadowParams",parameters);
        block.SetVectorArray("_AdditionalShadowSliceUvRanges",ranges);block.SetMatrixArray("_AdditionalLightsWorldToShadow",matrices);
        block.SetMatrixArray("_AdditionalLightsWorldToLight",lightMatrices);block.SetFloatArray("_CustomLightIndices",indices);
        command.SetGlobalVector("_AdditionalShadowmapSize",new Vector4(1f/shadowMap.width,1f/shadowMap.height,shadowMap.width,shadowMap.height));
        command.SetGlobalTexture("_LightTexture0",Pattern("_LightTexture0"));
    }
    internal void Render(DrawTarget target,Rect viewport,Material actor,int pass,int cameraIndex,int state,bool shadows=true)
    {
        Vector3 position=cameraIndex==0?new Vector3(.17f,.13f,-3.1f):new Vector3(-.31f,.27f,-3.7f);
        var rotation=Quaternion.LookRotation(new Vector3(.03f,.01f,.02f)-position,Vector3.up);
        Matrix4x4 view=Matrix4x4.Scale(new Vector3(1,1,-1))*Matrix4x4.TRS(position,rotation,Vector3.one).inverse;
        var projection=GL.GetGPUProjectionMatrix(Matrix4x4.Perspective(cameraIndex==0?41:49,viewport.width/viewport.height,.13f,13),true);
        var model=Matrix4x4.TRS(new Vector3(.08f,-.04f,.02f),Quaternion.Euler(11,-9,7),new Vector3(.91f,1.09f,.83f));
        using(var command=new CommandBuffer{name="Exact native/source stage pass witness"})
        {
            command.SetRenderTarget(target.ColorHandle.nameID,target.DepthHandle.nameID);command.SetViewport(new Rect(0,0,target.Color.width,target.Color.height));
            command.ClearRenderTarget(true,true,Sentinel,SystemInfo.usesReversedZBuffer?0:1);command.SetViewport(viewport);command.SetViewProjectionMatrices(view,projection);
            command.SetGlobalMatrix("unity_MatrixV",view);command.SetGlobalMatrix("unity_MatrixInvV",view.inverse);command.SetGlobalMatrix("unity_MatrixVP",projection*view);command.SetGlobalMatrix("glstate_matrix_projection",projection);
            command.SetGlobalVector("_WorldSpaceCameraPos",position);command.SetGlobalVector("_ScreenParams",new Vector4(viewport.width,viewport.height,1+1/viewport.width,1+1/viewport.height));
            command.SetGlobalVector("_ProjectionParams",new Vector4(-1,.13f,13,1f/13));command.SetGlobalVector("_Time",new Vector4(.037f,.74f,1.48f,2.22f));
            command.SetGlobalFloat("_GlobalTimeScale",.83f);command.SetGlobalVector("_MainLightPosition",new Vector4(.31f,.77f,-.51f,0));command.SetGlobalVector("_MainLightColor",new Vector4(.81f,.71f,.63f,1));
            command.SetGlobalVector("_GlobalMipBias",new Vector4(.19f,1,0,0));command.SetGlobalVector("_Global_FogMinDistance",new Vector4(.1f,.2f,.3f,1.9f));
            command.SetGlobalVector("_Global_FogLength",new Vector4(7,8,9,7.1f));command.SetGlobalFloat("_Global_MaxDensity",.71f);command.SetGlobalFloat("_Global_MaxHeight",9.3f);
            command.SetGlobalVector("_Global_FogColor",new Vector4(.17f,.23f,.31f,.47f));command.SetGlobalVector("_Global_FogWorld_Origin",new Vector4(.11f,-.09f,.17f,1));
            command.SetGlobalVector("_GlobalToonColor",new Vector4(.79f,.73f,.83f,.91f));command.SetGlobalVector("_GlobalRimColor",new Vector4(.67f,.49f,.71f,.83f));
            command.SetGlobalVector("_GlobalDirtColor",new Vector4(.21f,.17f,.13f,.71f));command.SetGlobalVector("_GlobalDirtToonColor",new Vector4(.13f,.17f,.09f,.67f));
            command.SetGlobalVector("_GlobalDirtRimSpecularColor",new Vector4(.37f,.29f,.17f,.79f));command.SetGlobalFloat("_GlobalOutlineWidth",1.13f);command.SetGlobalFloat("_GlobalOutlineOffset",.007f);command.SetGlobalFloat("_GlobalCameraFov",cameraIndex==0?41:49);
            command.SetGlobalVector("_AmbientColor",new Vector4(.67f,.53f,.71f,.81f));command.SetGlobalVector("_Color",new Vector4(.73f,.61f,.49f,.79f));command.SetGlobalVector("_ProjectorColor",new Vector4(.41f,.31f,.59f,.47f));
            var projector=Matrix4x4.identity;projector.m00=.43f;projector.m11=.39f;projector.m03=.47f;projector.m13=.53f;
            command.SetGlobalMatrix("unity_Projector",projector);var clip=projector;clip.m23=.63f;command.SetGlobalMatrix("unity_ProjectorClip",clip);command.SetGlobalTexture("_ProjectorTex",Pattern("_ProjectorTex"));
            var actorProperties = new MaterialPropertyBlock();
            Shadows(command,actorProperties,shadows,state);command.DrawMesh(witness,Matrix4x4.identity,probe,0,0);
            if(actor!=null)
            {
                if(pass>=0)command.DrawMesh(surface,model,actor,0,pass,actorProperties);
                else if(pass==-2)
                {
                    int scheduled = 0;
                    for(int i=0;i<actor.passCount;i++)
                    {
                        string mode=actor.shader.FindPassTagValue(i,new ShaderTagId("LightMode")).name;
                        if(mode.Length==0||mode=="PreUniversalForward"||mode=="UniversalForward"||mode=="AfterUniversalForward"||mode=="Outline"||mode=="SRPDEFAULTUNLIT"||mode=="SRPDefaultUnlit"||mode=="TransmittedLightMask")
                        { command.DrawMesh(surface,model,actor,0,i,actorProperties); scheduled++; }
                    }
                    // Special-only families (e.g. native StageDepthOnly) have no forward
                    // surface. Exercise their own authored passes, not a fabricated one.
                    if(scheduled==0)for(int i=0;i<actor.passCount;i++)command.DrawMesh(surface,model,actor,0,i,actorProperties);
                }
            }
            Graphics.ExecuteCommandBuffer(command);
        }
    }
    internal Color[] Compose(DrawTarget source,Rect viewport,bool depth)
    {
        string key=viewport.width+"x"+viewport.height;
        if(!composed.TryGetValue(key,out var output))
        {
            output=Own(new RenderTexture((int)viewport.width,(int)viewport.height,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp});
            Assert.That(output.Create(),Is.True);composed.Add(key,output);
        }
        using(var command=new CommandBuffer{name="StageSource final logical viewport composition"})
        {
            command.SetRenderTarget(output);command.SetViewport(new Rect(0,0,viewport.width,viewport.height));var block=new MaterialPropertyBlock();
            block.SetTexture("_MainTex",source.Color);block.SetTexture("_DepthTex",source.Depth);block.SetVector("_SourceScaleBias",new Vector4(viewport.width/source.Color.width,viewport.height/source.Color.height,viewport.x/source.Color.width,viewport.y/source.Color.height));
            command.DrawProcedural(Matrix4x4.identity,probe,depth?1:2,MeshTopology.Triangles,3,1,block);Graphics.ExecuteCommandBuffer(command);
        }
        return Read(output);
    }
    internal Color[] ReadStencil(DrawTarget source,Rect viewport)
    {
        using(var command=new CommandBuffer{name="StageSource actual stencil readback"})
        {
            command.SetRenderTarget(source.ColorHandle.nameID,source.DepthHandle.nameID);command.SetViewport(new Rect(0,0,source.Color.width,source.Color.height));command.ClearRenderTarget(false,true,Color.clear);
            command.SetViewport(viewport);command.DrawProcedural(Matrix4x4.identity,probe,4,MeshTopology.Triangles,3);Graphics.ExecuteCommandBuffer(command);
        }
        return Read(source.Color);
    }
    internal Color[] Read(RenderTexture texture)
    {
        var previous=RenderTexture.active;
        try
        {
            if(readback.width!=texture.width||readback.height!=texture.height)readback.Reinitialize(texture.width,texture.height);
            RenderTexture.active=texture;readback.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0,false);readback.Apply(false,false);return readback.GetPixels();
        }
        finally{RenderTexture.active=previous;}
    }
    internal static float MaxDifference(Color[] a,Color[] b)
    {
        Assert.That(a.Length,Is.EqualTo(b.Length));float maximum=0;
        for(int i=0;i<a.Length;i++)for(int c=0;c<4;c++)maximum=Mathf.Max(maximum,Mathf.Abs(a[i][c]-b[i][c]));return maximum;
    }
    internal static void AssertImage(Color[] actual,Color[] expected,float tolerance,string label)
    {
        Assert.That(actual.Length,Is.EqualTo(expected.Length),label);float maximum=0;double square=0;int worst=0,channel=0;
        for(int i=0;i<actual.Length;i++)for(int c=0;c<4;c++)
        {
            Assert.That(float.IsNaN(actual[i][c])||float.IsInfinity(actual[i][c])||float.IsNaN(expected[i][c])||float.IsInfinity(expected[i][c]),Is.False,label+" nonfinite pixel "+i+"/"+c);
            float difference=Mathf.Abs(actual[i][c]-expected[i][c]);square+=difference*difference;if(difference>maximum){maximum=difference;worst=i;channel=c;}
        }
        double rmse=Math.Sqrt(square/(actual.Length*4));
        TestContext.Progress.WriteLine(label+" max="+maximum+" rmse="+rmse+" worst="+worst+"/"+channel);
        Assert.That(maximum,Is.LessThanOrEqualTo(tolerance),label+" max="+maximum+" rmse="+rmse+" worst="+worst+"/"+channel);
    }
    public void Dispose()
    {
        if(disposed)return;disposed=true;
        foreach(var p in oldFloats)Shader.SetGlobalFloat(p.Key,p.Value);foreach(var p in oldVectors)Shader.SetGlobalVector(p.Key,p.Value);foreach(var p in oldMatrices)Shader.SetGlobalMatrix(p.Key,p.Value);
        foreach(var p in oldTextures)Shader.SetGlobalTexture(p.Key,p.Value);foreach(var p in oldKeywords){if(p.Value)Shader.EnableKeyword(p.Key);else Shader.DisableKeyword(p.Key);}
        foreach(var target in targets)target.Dispose();targets.Clear();
        for(int i=owned.Count-1;i>=0;i--){if(owned[i]is RenderTexture rt)rt.Release();if(owned[i]!=null)Object.DestroyImmediate(owned[i]);}owned.Clear();
    }
}
