using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Gallop.Live
{
    public sealed class LiveNativeEffectShaderVariant
    {
        public int Pass { get; }
        public bool Vertex { get; }
        public IReadOnlyList<string> Keywords { get; }
        public string DxbcSha256 { get; }
        public LiveNativeEffectShaderVariant(int pass, bool vertex, string[] keywords, string sha)
        { Pass = pass; Vertex = vertex; Keywords = Array.AsReadOnly((string[])keywords.Clone()); DxbcSha256 = sha; }
    }
    public sealed class LiveNativeEffectShaderFamily
    {
        public string NativeName { get; }
        public long NativePathId { get; }
        public string ResourcePath { get; }
        public string NativeAssetPath { get; }
        public IReadOnlyList<string> LightModes { get; }
        public IReadOnlyList<string> Properties { get; }
        public IReadOnlyList<LiveNativeEffectShaderVariant> Variants { get; }
        public string ProductionName => "Hidden/UmaViewer/LiveNativeEffect/" + NativeName;
        public LiveNativeEffectShaderFamily(string nativeName, long id, string resource, string asset,
            string[] modes, string[] properties, LiveNativeEffectShaderVariant[] variants)
        {
            NativeName = nativeName; NativePathId = id; ResourcePath = resource; NativeAssetPath = asset;
            LightModes = Array.AsReadOnly((string[])modes.Clone()); Properties = Array.AsReadOnly((string[])properties.Clone());
            Variants = Array.AsReadOnly((LiveNativeEffectShaderVariant[])variants.Clone());
        }
    }
    /// <summary>Only editable source shaders with an exact pinned native identity are admitted.</summary>
    public sealed class LiveNativeEffectShaderLibrary
    {
        public const string ProductionPrefix = "Hidden/UmaViewer/LiveNativeEffect/";

        readonly Dictionary<string, LiveNativeEffectShaderFamily> families = new Dictionary<string, LiveNativeEffectShaderFamily>(StringComparer.Ordinal);
        readonly Dictionary<string, Shader> loaded = new Dictionary<string, Shader>(StringComparer.Ordinal);
        readonly Func<string, Shader> load;
        public LiveNativeEffectShaderLibrary(Func<string, Shader> sourceLoader = null)
        {
            load = sourceLoader ?? (path => Resources.Load<Shader>(path));
            foreach (var family in LiveNativeEffectShaderCatalog.Families) families.Add(family.NativeName, family);
        }
        public static string NativeIdentity(string name)
            => name != null && name.StartsWith(ProductionPrefix, StringComparison.Ordinal)
                ? name.Substring(ProductionPrefix.Length) : name;
        public bool ContainsExact(string nativeName, long nativePathId)
            => nativeName != null && families.TryGetValue(nativeName, out var family) && family.NativePathId == nativePathId;
        public bool TryResolveByName(string name, out Shader shader)
        {
            shader = null;
            string identity = NativeIdentity(name);
            if (string.IsNullOrEmpty(identity) || !families.TryGetValue(identity, out var family)) return false;
            shader = Resolve(family.NativeName, family.NativePathId);
            return true;
        }
        public LiveNativeEffectShaderFamily Family(string nativeName)
        {
            if (nativeName == null || !families.TryGetValue(nativeName, out var family))
                throw new NotSupportedException("Native EFFECT shader has no exact production source port: " + nativeName);
            return family;
        }
        public Shader Resolve(string nativeName, long nativePathId)
        {
            var family = Family(nativeName);
            if (nativePathId != family.NativePathId)
                throw new InvalidDataException("Native EFFECT shader identity is from a different pinned source: " + nativeName + "/" + nativePathId);
            if (loaded.TryGetValue(nativeName, out var shader) && shader != null) return shader;
            shader = load(family.ResourcePath);
            if (shader == null || shader.name != family.ProductionName || shader.passCount != family.LightModes.Count)
                throw new InvalidDataException("Native EFFECT production shader missing, replaced or incomplete: " + family.ResourcePath);
            foreach (var property in family.Properties)
                if (shader.FindPropertyIndex(property) < 0) throw new InvalidDataException("Native EFFECT shader property missing: " + nativeName + "/" + property);
            loaded[nativeName] = shader; return shader;
        }
        public void ValidateAll()
        { foreach (var family in LiveNativeEffectShaderCatalog.Families) Resolve(family.NativeName, family.NativePathId); }
    }
}
