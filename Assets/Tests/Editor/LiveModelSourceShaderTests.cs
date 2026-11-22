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

// Native is a TEST-ONLY reference. Production always loads the distinct editable source
// resource; these tests must never count a same-shader/native-bundle draw as a port.
// Central runner executes this; source author must not start Unity/imports/tests.
public sealed class LiveModelSourceShaderTests
{
    [TestCaseSource(typeof(LiveModelSourceShaderCensus), nameof(LiveModelSourceShaderCensus.NativeFamilies))]
    public void EveryNativeFamilyHasDistinctSourceIdentityAndCompleteProperties(string nativeName)
    {
        var family = LiveModelSourceShaderCensus.Find(nativeName);
        var source = Resources.Load<Shader>(family.Resource);
        Assert.That(source, Is.Not.Null, "Missing production source family " + nativeName);
        Assert.That(source.name, Is.EqualTo(family.SourceName));
        Assert.That(source.isSupported, Is.True, "Unsupported production source " + nativeName);
        Assert.That(ShaderUtil.ShaderHasError(source), Is.False, "Source shader errors " + nativeName);
        Assert.That(source.passCount, Is.EqualTo(family.Passes.Length));
        Assert.That(source.renderQueue, Is.EqualTo(family.Queue));
        Assert.That(source.GetPropertyCount(), Is.EqualTo(family.Properties.Length));
        for (int property = 0; property < family.Properties.Length; property++)
            Assert.That(source.GetPropertyName(property), Is.EqualTo(family.Properties[property]), nativeName + " property " + property);
        var material = new Material(source);
        try
        {
            for (int pass = 0; pass < family.Passes.Length; pass++)
            {
                Assert.That(material.GetPassName(pass), Is.EqualTo(family.Passes[pass].Name), nativeName + " pass " + pass);
                Assert.That(source.FindPassTagValue(pass, new ShaderTagId("LightMode")).name,
                    Is.EqualTo(family.Passes[pass].LightMode), nativeName + " LightMode " + pass);
            }
        }
        finally { Object.DestroyImmediate(material); }
    }

    [Test]
    public void AllRuntimeRolesShaderTypesAndNativeEffectsResolveToOwnedSourceFiles()
    {
        var names = new HashSet<string>(LiveModelSourceShaderCensus.Families.Select(f => f.Name), StringComparer.Ordinal);
        foreach (LiveModelMaterialRole role in Enum.GetValues(typeof(LiveModelMaterialRole)))
            foreach (int type in Enumerable.Range(0, 11))
                foreach (bool numberBody in new[] { false, true })
                    foreach (string effect in new[]
                    {
                        "Gallop/3D/Chara/Toon/TSER", "Gallop/3D/Chara/Toon/TSEREm",
                        "Gallop/3D/Chara/Toon/TSERRfl", "Gallop/3D/Chara/Toon/TSERAEm",
                        "Gallop/3D/Chara/ToonHair/TSERARfl", "Gallop/3D/Chara/ToonFace/TSEREm"
                    })
                    {
                        string name = LiveNativeShaderLibrary.Name(role, effect, type, numberBody);
                        if (name == null) continue; // A role deliberately retaining its source is not a missing replacement.
                        Assert.That(names.Contains(name), Is.True, role + " / type " + type + " / " + effect + " => " + name);
                        Assert.That(Resources.Load<Shader>("LiveModelShaders/" + name.Replace("/", "__")), Is.Not.Null, name);
                    }
        Assert.That(LiveModelSourceShaderCensus.Families.Length, Is.EqualTo(LiveModelSourceShaderCensus.NativeFamilyCount));
        Assert.That(LiveModelSourceShaderCensus.Families.Sum(f => f.Passes.Length), Is.EqualTo(LiveModelSourceShaderCensus.NativePassCount));
    }

    [Test]
    public void SourceContainsArithmeticNotCompiledOrNativeShaderAliases()
    {
        foreach (var family in LiveModelSourceShaderCensus.Families)
        {
            var source = Resources.Load<Shader>(family.Resource);
            Assert.That(source, Is.Not.Null, family.Name);
            string path = AssetDatabase.GetAssetPath(source);
            Assert.That(path.Replace('\\', '/'), Does.StartWith("Assets/Resources/LiveModelShaders/"));
            string shader = File.ReadAllText(path);
            string hlsl = File.ReadAllText(Path.ChangeExtension(path, ".hlsl"));
            Assert.That(shader, Does.Contain("Shader \"" + family.SourceName + "\""));
            Assert.That(shader, Does.Not.Contain("UsePass "));
            Assert.That(shader, Does.Not.Contain("SubProgram "));
            Assert.That(shader, Does.Contain("Fallback Off"));
            Assert.That(hlsl, Does.Contain("DXBC SHA256"));
            Assert.That(hlsl, Does.Contain("LiveModelVertex("));
            Assert.That(hlsl, Does.Contain("LiveModelFragment("));
            Assert.That(hlsl, Does.Contain("// Native pathID: " + family.PathId));
            Assert.That(hlsl, Does.Not.Contain("AssetBundle"));
            Assert.That(hlsl, Does.Not.Contain("Shader.Find("));
            Assert.That(hlsl, Does.Not.Contain("GetMainLight("), "Do not substitute generic URP toon lighting for decoded instructions.");
        }
    }

    [TestCaseSource(typeof(LiveModelSourceShaderCensus), nameof(LiveModelSourceShaderCensus.NativeFamilies))]
    public void NativeMetadataPropertyDefaultsTagsAndPassesMatch(string nativeName)
    {
        using (var reference = new LiveModelSourceShaderNativeReference())
        {
            var family = LiveModelSourceShaderCensus.Find(nativeName);
            var native = reference.Load(family);
            var source = Resources.Load<Shader>(family.Resource);
            Assert.That(source, Is.Not.Null);
            Assert.That(source, Is.Not.SameAs(native), "A native shader cannot serve as its own source reference.");
            Assert.That(source.name, Is.Not.EqualTo(native.name));
            Assert.That(source.passCount, Is.EqualTo(native.passCount));
            Assert.That(source.renderQueue, Is.EqualTo(native.renderQueue));
            Assert.That(source.GetPropertyCount(), Is.EqualTo(native.GetPropertyCount()));
            var a = new Material(native); var b = new Material(source);
            try
            {
                for (int i = 0; i < native.GetPropertyCount(); i++)
                {
                    string property = native.GetPropertyName(i);
                    Assert.That(source.GetPropertyName(i), Is.EqualTo(property));
                    Assert.That(source.GetPropertyType(i), Is.EqualTo(native.GetPropertyType(i)), property);
                    Assert.That(source.GetPropertyFlags(i), Is.EqualTo(native.GetPropertyFlags(i)), property);
                    var type = native.GetPropertyType(i);
                    if (type == ShaderPropertyType.Texture)
                    {
                        Assert.That(source.GetPropertyTextureDimension(i), Is.EqualTo(native.GetPropertyTextureDimension(i)), property);
                        Assert.That(b.GetTextureScale(property), Is.EqualTo(a.GetTextureScale(property)), property);
                        Assert.That(b.GetTextureOffset(property), Is.EqualTo(a.GetTextureOffset(property)), property);
                    }
                    else if (type == ShaderPropertyType.Color || type == ShaderPropertyType.Vector)
                        Assert.That(b.GetVector(property), Is.EqualTo(a.GetVector(property)), property);
                    else
                    {
                        Assert.That(b.GetFloat(property), Is.EqualTo(a.GetFloat(property)), property);
                        if (type == ShaderPropertyType.Range)
                            Assert.That(source.GetPropertyRangeLimits(i), Is.EqualTo(native.GetPropertyRangeLimits(i)), property);
                    }
                }
                for (int pass = 0; pass < native.passCount; pass++)
                {
                    Assert.That(b.GetPassName(pass), Is.EqualTo(a.GetPassName(pass)));
                    foreach (string tag in new[] { "LightMode", "RenderType", "Queue", "MyShadow", "Mirror", "IgnoreProjector", "ForceNoShadowCasting" })
                        Assert.That(source.FindPassTagValue(pass, new ShaderTagId(tag)).name,
                            Is.EqualTo(native.FindPassTagValue(pass, new ShaderTagId(tag)).name), nativeName + " / pass " + pass + " / " + tag);
                }
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
        }
    }
}

internal sealed class LiveModelSourceShaderNativeReference : IDisposable
{
    private AssetBundle bundle;
    private bool owns;
    internal LiveModelSourceShaderNativeReference()
    {
        if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
            Assert.Ignore("October native reference contains D3D11 shader programs only; native parity remains UNVERIFIED on this device.");
        string path = Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_SHADER_BUNDLE");
        if (string.IsNullOrEmpty(path)) path = "D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
        if (!File.Exists(path)) Assert.Ignore("Native bundle unavailable; native comparison is NOT verified by a skip.");
        using (var hash = SHA256.Create())
        using (var stream = File.OpenRead(path))
            Assert.That(BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant(),
                Is.EqualTo(LiveModelSourceShaderCensus.BundleSha256), "Mismatched native reference bytes");
        bundle = AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(b => b.name == "shader.a");
        if (bundle == null) { bundle = AssetBundle.LoadFromFile(path); owns = true; }
        Assert.That(bundle, Is.Not.Null, "Native TEST reference import failed.");
    }
    internal Shader Load(LiveModelSourceShaderCensus.Family family)
    {
        var shader = bundle.LoadAsset<Shader>(family.AssetPath);
        Assert.That(shader, Is.Not.Null, family.AssetPath + " pathID " + family.PathId);
        Assert.That(shader.name, Is.EqualTo(family.Name));
        Assert.That(shader.isSupported, Is.True, family.Name);
        return shader;
    }
    public void Dispose()
    {
        if (owns && bundle != null) bundle.Unload(true);
        bundle = null;
    }
}
