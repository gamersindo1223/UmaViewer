using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Gallop.Live;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public sealed class LiveNativeEffectShaderTests
{
    public static IEnumerable<string> Families => LiveNativeEffectShaderCatalog.Families.Select(x => x.NativeName);
    [Test]
    public void CompletePinnedFamilyPassAndVariantCountsRemainVisible()
    {
        Assert.That(LiveNativeEffectShaderCatalog.Families.Count, Is.EqualTo(86));
        Assert.That(LiveNativeEffectShaderCatalog.Families.Sum(x => x.LightModes.Count), Is.EqualTo(105));
        Assert.That(LiveNativeEffectShaderCatalog.Families.Sum(x => x.Variants.Count), Is.EqualTo(220));
        Assert.That(LiveNativeEffectShaderCatalog.Families.Select(x => x.NativePathId).Distinct().Count(), Is.EqualTo(86));
        Assert.That(LiveNativeEffectShaderCatalog.Families.SelectMany(x => x.Variants).Any(x => x.Keywords.Contains("PROCEDURAL_INSTANCING_ON")), Is.True);
        Assert.That(LiveNativeEffectShaderCatalog.Families.SelectMany(x => x.Variants).Any(x => x.Keywords.Contains("INSTANCING_ON")), Is.True);
        var library = new LiveNativeEffectShaderLibrary();
        Assert.Throws<NotSupportedException>(() => library.Family("emoji"));
        Assert.Throws<NotSupportedException>(() => library.Family("cygames/effect/transparent/transparent"));
        Assert.Throws<InvalidDataException>(() => library.Resolve("Cygames/Effect/Transparent/Transparent", 5));
        Assert.That(library.ContainsExact("Particles/Standard Unlit", -3801517640135355048L), Is.False,
            "Dormant native controller data is not a ported production fallback.");
        var flicker = library.Family("Gallop/3D/Live/Particle/Flicker");
        Assert.That(flicker.ProductionName, Is.EqualTo("Hidden/UmaViewer/LiveNativeEffect/Gallop/3D/Live/Particle/Flicker"));
        Assert.That(LiveNativeEffectShaderLibrary.NativeIdentity(flicker.ProductionName), Is.EqualTo("Gallop/3D/Live/Particle/Flicker"));
        Assert.That(LiveNativeEffectShaderLibrary.NativeIdentity("Gallop/3D/Live/Particle/Flicker"), Is.EqualTo("Gallop/3D/Live/Particle/Flicker"));
        Assert.That(library.TryResolveByName("Gallop/3D/Live/Particle/Unknown", out _), Is.False);
    }
    [TestCaseSource(nameof(Families))]
    public void EveryPinnedPassAndPropertyIsAnExplicitEditableSourcePort(string identity)
    {
        var library = new LiveNativeEffectShaderLibrary(); var family = library.Family(identity);
        var shader = library.Resolve(identity, family.NativePathId);
        Assert.That(shader.isSupported, Is.True); Assert.That(ShaderUtil.ShaderHasError(shader), Is.False);
        Assert.That(shader.passCount, Is.EqualTo(family.LightModes.Count));
        Assert.That(shader.name, Is.EqualTo(family.ProductionName));
        var path = Path.GetFullPath(Path.Combine(Application.dataPath, "Resources", family.ResourcePath + ".shader"));
        string source = File.ReadAllText(path), hlsl = File.ReadAllText(Path.ChangeExtension(path, ".hlsl"));
        Assert.That(source, Does.Contain(LiveNativeEffectShaderCatalog.BundleSha256));
        Assert.That(hlsl, Does.Contain("Native shader pathID " + family.NativePathId));
        Assert.That(source, Does.Contain("Fallback Off")); Assert.That(source, Does.Not.Contain("UsePass "));
        Assert.That(source, Does.Not.Contain("SubProgram ")); Assert.That(source, Does.Not.Contain("GrabPass"));
        foreach (string property in family.Properties) Assert.That(shader.FindPropertyIndex(property), Is.GreaterThanOrEqualTo(0));
        foreach (var variant in family.Variants) Assert.That(hlsl, Does.Contain(variant.DxbcSha256), identity + " variant provenance");
        for (int pass = 0; pass < shader.passCount; pass++)
        {
            string actual = shader.FindPassTagValue(pass, new ShaderTagId("LightMode")).name;
            string expected = family.LightModes[pass];
            Assert.That(actual.Length == 0 ? "SRPDefaultUnlit" : actual, Is.EqualTo(expected));
        }
    }
    [TestCaseSource(nameof(Families))]
    public void PinnedNativeOracleAndSourceRetainAllMaterialDefaultsAndRenderTags(string identity)
    {
        using (var native = new LiveNativeEffectShaderReference())
        {
            var family = LiveNativeEffectShaderCatalog.Families.Single(x => x.NativeName == identity);
            var source = new LiveNativeEffectShaderLibrary().Resolve(identity, family.NativePathId);
            var original = native.Load(family);
            Assert.That(source, Is.Not.SameAs(original)); Assert.That(source.passCount, Is.EqualTo(original.passCount));
            Assert.That(source.GetPropertyCount(), Is.EqualTo(original.GetPropertyCount()));
            var a = new Material(original); var b = new Material(source);
            try
            {
                Assert.That(b.renderQueue, Is.EqualTo(a.renderQueue));
                for (int i = 0; i < original.GetPropertyCount(); i++)
                {
                    string name = original.GetPropertyName(i); var type = original.GetPropertyType(i);
                    Assert.That(source.GetPropertyName(i), Is.EqualTo(name)); Assert.That(source.GetPropertyType(i), Is.EqualTo(type));
                    if (type == ShaderPropertyType.Texture)
                    {
                        Assert.That(b.GetTextureScale(name), Is.EqualTo(a.GetTextureScale(name)));
                        Assert.That(b.GetTextureOffset(name), Is.EqualTo(a.GetTextureOffset(name)));
                    }
                    else if (type == ShaderPropertyType.Vector || type == ShaderPropertyType.Color)
                        Assert.That(b.GetVector(name), Is.EqualTo(a.GetVector(name)));
                    else Assert.That(b.GetFloat(name), Is.EqualTo(a.GetFloat(name)));
                }
                for (int i = 0; i < original.passCount; i++)
                    foreach (string tag in new[] { "LightMode", "Queue", "RenderType", "IgnoreProjector", "WriteDepth" })
                        Assert.That(source.FindPassTagValue(i, new ShaderTagId(tag)).name,
                            Is.EqualTo(original.FindPassTagValue(i, new ShaderTagId(tag)).name));
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
        }
    }
}

// Only tests can open the pinned native shader bundle. Production uses Resources source.
internal sealed class LiveNativeEffectShaderReference : IDisposable
{
    AssetBundle bundle; bool owned;
    public LiveNativeEffectShaderReference()
    {
        Assert.That(SystemInfo.graphicsDeviceType, Is.EqualTo(GraphicsDeviceType.Direct3D11), "Pinned oracle requires D3D11; not GPU acceptance on a null device.");
        string path = Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_SHADER_BUNDLE") ?? "D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
        Assert.That(File.Exists(path), Is.True, "Pinned native FX reference is required, not skipped.");
        using (var hash = SHA256.Create()) using (var stream = File.OpenRead(path))
            Assert.That(BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant(), Is.EqualTo(LiveNativeEffectShaderCatalog.BundleSha256));
        var loaded = AssetBundle.GetAllLoadedAssetBundles().Where(x => x.name == "shader.a").ToArray();
        Assert.That(loaded.Length, Is.LessThanOrEqualTo(1), "Ambiguous loaded native shader bundle.");
        bundle = loaded.Length == 1 ? loaded[0] : AssetBundle.LoadFromFile(path); owned = loaded.Length == 0;
        Assert.That(bundle, Is.Not.Null);
    }
    public Shader Load(LiveNativeEffectShaderFamily family)
    {
        var shader = bundle.LoadAsset<Shader>(family.NativeAssetPath); Assert.That(shader, Is.Not.Null);
        Assert.That(shader.name, Is.EqualTo(family.NativeName)); return shader;
    }
    public void Dispose() { if (owned && bundle != null) bundle.Unload(true); bundle = null; }
}
