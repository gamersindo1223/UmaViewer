using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Gallop.Live;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Native bundle is TEST-ONLY. Central engine owner runs these after source freeze.
// Metadata/CPU/source tests alone do not constitute GPU or ordinary-live acceptance.
public sealed class LiveStageSourceShaderTests
{
    [Test]
    public void RegistryIsTheExactNativeCensusAndNormalizesOnlyItsOwnPrefix()
    {
        CollectionAssert.AreEquivalent(LiveStageSourceShaderCensus.Families.Select(f => f.Name), LiveStageSourceShaderLibrary.NativeShaderNames);
        Assert.That(LiveStageSourceShaderLibrary.NativeShaderNames.Count, Is.EqualTo(LiveStageSourceShaderCensus.NativeFamilyCount));
        foreach (var family in LiveStageSourceShaderCensus.Families)
        {
            Assert.That(LiveStageSourceShaderLibrary.Contains(family.Name), Is.True);
            Assert.That(LiveStageSourceShaderLibrary.Contains(family.SourceName), Is.True);
            Assert.That(LiveStageSourceShaderLibrary.NativeIdentity(family.SourceName), Is.EqualTo(family.Name));
            Assert.That(LiveStageSourceShaderLibrary.SourceResourcePath(family.SourceName), Is.EqualTo(family.Resource));
            Assert.That(LiveStageSourceShaderLibrary.SourceShaderName(family.SourceName), Is.EqualTo(family.SourceName));
        }
        Assert.That(LiveStageSourceShaderLibrary.Contains("Gallop/3D/Live/Stage/Neon"), Is.False, "Neon is a material role, not an authored shader identity.");
        foreach (string unknown in new[] { "Gallop/3D/Live/Stage/Unknown", "gallop/3d/live/stage/default", "Gallop/3D/Live/Stage/Default ", "Hidden/UmaViewer/LightBlinkDoubleSided", "Gallop/3D/Live/Stage/Monitor", "Gallop/3D/Live/Stage/StageBeamLight", "../../Default" })
            Assert.Throws<InvalidOperationException>(() => LiveStageSourceShaderLibrary.Require(unknown), unknown);
        Assert.Throws<ArgumentException>(() => LiveStageSourceShaderLibrary.Require(" "));
        Assert.Throws<ArgumentNullException>(() => LiveStageSourceShaderLibrary.Require((Shader)null));
    }

    [TestCaseSource(typeof(LiveStageSourceShaderCensus), nameof(LiveStageSourceShaderCensus.NativeFamilies))]
    public void EveryFamilyLinksDistinctSourceWithExactPassesPropertiesStatesAndKeywords(string identity)
    {
        var family = LiveStageSourceShaderCensus.Find(identity);
        var shader = LiveStageSourceShaderLibrary.Require(identity);
        Assert.That(shader.name, Is.EqualTo(family.SourceName));
        Assert.That(shader.isSupported, Is.True);
        Assert.That(ShaderUtil.ShaderHasError(shader), Is.False, identity);
        Assert.That(LiveStageSourceShaderLibrary.Require(shader), Is.SameAs(shader), "Own source names must be idempotent.");
        Assert.That(shader.passCount, Is.EqualTo(family.Passes.Length));
        Assert.That(shader.renderQueue, Is.EqualTo(family.Queue));
        Assert.That(shader.GetPropertyCount(), Is.EqualTo(family.Properties.Length));
        for (int i = 0; i < family.Properties.Length; i++)
            Assert.That(shader.GetPropertyName(i), Is.EqualTo(family.Properties[i]), identity + " property " + i);
        string path = AssetDatabase.GetAssetPath(shader).Replace('\\', '/');
        Assert.That(path, Is.EqualTo("Assets/Resources/" + family.Resource + ".shader"));
        string text = File.ReadAllText(path);
        string hlsl = File.ReadAllText(Path.ChangeExtension(path, ".hlsl"));
        Assert.That(text, Does.Contain("Shader \"" + family.SourceName + "\""));
        Assert.That(text, Does.Contain("Fallback Off"));
        Assert.That(text, Does.Not.Contain("UsePass "));
        Assert.That(text, Does.Not.Contain("SubProgram "));
        Assert.That(hlsl, Does.Contain("// Native pathID: " + family.PathId));
        Assert.That(hlsl, Does.Contain(LiveStageSourceShaderCensus.BundleSha256));
        Assert.That(hlsl, Does.Contain("LiveStageVertex("));
        Assert.That(hlsl, Does.Contain("LiveStageFragment("));
        Assert.That(hlsl, Does.Not.Contain("GetMainLight("), "Generic URP lighting is not the native kernel.");
        var sourcePasses = Regex.Split(text, @"(?m)^        // Native pass ").Skip(1).ToArray();
        Assert.That(sourcePasses.Length, Is.EqualTo(family.Passes.Length));
        var material = new Material(shader);
        try
        {
            for (int i = 0; i < family.Passes.Length; i++)
            {
                var pass = family.Passes[i];
                Assert.That(material.GetPassName(i), Is.EqualTo(pass.Name), identity + " pass " + i);
                Assert.That(shader.FindPassTagValue(i, new ShaderTagId("LightMode")).name, Is.EqualTo(pass.LightMode));
                string state = sourcePasses[i].Split(new[] { "HLSLPROGRAM" }, StringSplitOptions.None)[0];
                foreach (string line in pass.StateLines) Assert.That(state, Does.Contain(line), identity + " pass " + i + " native state " + line);
                foreach (string keyword in pass.Keywords.SelectMany(k => k).Distinct())
                    Assert.That(Regex.IsMatch(sourcePasses[i], @"#pragma multi_compile(?:_vertex|_fragment)? _ " + Regex.Escape(keyword) + @"\b"), Is.True, identity + " " + keyword);
            }
        }
        finally { Object.DestroyImmediate(material); }
    }

    [TestCaseSource(typeof(LiveStageSourceShaderCensus), nameof(LiveStageSourceShaderCensus.NativeFamilies))]
    public void NativeReferenceSchemaMatchesEveryPropertyDefaultTagAndPass(string identity)
    {
        using (var reference = new LiveStageSourceShaderNativeReference())
        {
            var family = LiveStageSourceShaderCensus.Find(identity);
            var native = reference.Load(family); var source = LiveStageSourceShaderLibrary.Require(native);
            Assert.That(source, Is.Not.SameAs(native));
            Assert.That(source.name, Is.Not.EqualTo(native.name));
            Assert.That(source.passCount, Is.EqualTo(native.passCount));
            Assert.That(source.renderQueue, Is.EqualTo(native.renderQueue));
            Assert.That(source.GetPropertyCount(), Is.EqualTo(native.GetPropertyCount()));
            var a = new Material(native); var b = new Material(source);
            try
            {
                foreach (string tag in new[] { "Queue", "RenderType", "IgnoreProjector", "DisableBatching", "ForceNoShadowCasting", "Mirror", "MyShadow" })
                    Assert.That(b.GetTag(tag, false), Is.EqualTo(a.GetTag(tag, false)), identity + " subshader tag " + tag);
                for (int i = 0; i < native.GetPropertyCount(); i++)
                {
                    string name = native.GetPropertyName(i);
                    Assert.That(source.GetPropertyName(i), Is.EqualTo(name));
                    Assert.That(source.GetPropertyType(i), Is.EqualTo(native.GetPropertyType(i)), name);
                    Assert.That(source.GetPropertyFlags(i), Is.EqualTo(native.GetPropertyFlags(i)), name);
                    Assert.That(source.GetPropertyDescription(i), Is.EqualTo(native.GetPropertyDescription(i)), name);
                    var type = native.GetPropertyType(i);
                    if (type == ShaderPropertyType.Texture)
                    {
                        Assert.That(source.GetPropertyTextureDimension(i), Is.EqualTo(native.GetPropertyTextureDimension(i)), name);
                        Assert.That(b.GetTextureScale(name), Is.EqualTo(a.GetTextureScale(name)), name);
                        Assert.That(b.GetTextureOffset(name), Is.EqualTo(a.GetTextureOffset(name)), name);
                        Assert.That(b.GetTexture(name)?.name, Is.EqualTo(a.GetTexture(name)?.name), name + " default texture");
                    }
                    else if (type == ShaderPropertyType.Color || type == ShaderPropertyType.Vector)
                        Assert.That(b.GetVector(name), Is.EqualTo(a.GetVector(name)), name);
                    else
                    {
                        Assert.That(b.GetFloat(name), Is.EqualTo(a.GetFloat(name)), name);
                        if (type == ShaderPropertyType.Range)
                            Assert.That(source.GetPropertyRangeLimits(i), Is.EqualTo(native.GetPropertyRangeLimits(i)), name);
                    }
                }
                for (int pass = 0; pass < native.passCount; pass++)
                {
                    Assert.That(b.GetPassName(pass), Is.EqualTo(a.GetPassName(pass)));
                    foreach (string tag in new[] { "LightMode", "RenderType", "Queue", "Mirror", "MyShadow", "IgnoreProjector", "ForceNoShadowCasting" })
                        Assert.That(source.FindPassTagValue(pass, new ShaderTagId(tag)).name, Is.EqualTo(native.FindPassTagValue(pass, new ShaderTagId(tag)).name), identity + " pass " + pass + " tag " + tag);
                }
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
        }
    }

    [Test]
    public void ShaderLabPropertiesUseDecimalNotExponentLiterals()
    {
        // Unity's ShaderLab parser reports TVAL_ID/expected comma for Range(1e-4,1).
        // HLSL exponent tokens remain legal; this regression scans Properties only.
        foreach (var family in LiveStageSourceShaderCensus.Families)
        {
            string text = File.ReadAllText(AssetDatabase.GetAssetPath(LiveStageSourceShaderLibrary.Require(family.Name)));
            string block = text.Split(new[] { "    Properties" }, StringSplitOptions.None)[1]
                .Split(new[] { "    SubShader" }, StringSplitOptions.None)[0];
            string numeric = Regex.Replace(block, "\"(?:\\\\.|[^\"\\\\])*\"", "\"\"");
            Assert.That(Regex.IsMatch(numeric, @"(?<![\w.])[-+]?\d+(?:\.\d*)?[eE][+-]?\d+(?!\w)"), Is.False, family.Name);
        }
    }

    [Test]
    public void SourceLibraryNeverLoadsCompiledNativeShaderOrApproximateAlias()
    {
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "Scripts/umamusume/Gallop/Live/LiveStageSourceShaderLibrary.cs"));
        string code = File.ReadAllText(root);
        Assert.That(code, Does.Contain("Resources.Load<Shader>(resource)"));
        foreach (string forbidden in new[] { "AssetBundle.Load", "Shader.Find(", "LightBlinkDoubleSided", "return source;" })
            Assert.That(code, Does.Not.Contain(forbidden));
    }
}

internal sealed class LiveStageSourceShaderNativeReference : IDisposable
{
    private AssetBundle bundle;
    private readonly bool owns;
    internal LiveStageSourceShaderNativeReference()
    {
        if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
            Assert.Ignore("Pinned native reference is D3D11-only; a skip is NOT GPU parity acceptance.");
        string path = Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_SHADER_BUNDLE");
        if (string.IsNullOrEmpty(path)) path = "D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
        if (!File.Exists(path)) Assert.Ignore("Pinned native reference unavailable; reference acceptance remains UNVERIFIED.");
        using (var hash = SHA256.Create())
        using (var stream = File.OpenRead(path))
            Assert.That(BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant(), Is.EqualTo(LiveStageSourceShaderCensus.BundleSha256));
        bundle = AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(b => b.name == "shader.a");
        if (bundle == null) { bundle = AssetBundle.LoadFromFile(path); owns = true; }
        Assert.That(bundle, Is.Not.Null);
    }
    internal Shader Load(LiveStageSourceShaderCensus.Family family)
    {
        var shader = bundle.LoadAsset<Shader>(family.AssetPath);
        Assert.That(shader, Is.Not.Null, family.AssetPath + " pathID " + family.PathId);
        Assert.That(shader.name, Is.EqualTo(family.Name));
        Assert.That(shader.isSupported, Is.True);
        return shader;
    }
    public void Dispose()
    {
        if (owns && bundle != null) bundle.Unload(true);
        bundle = null;
    }
}
