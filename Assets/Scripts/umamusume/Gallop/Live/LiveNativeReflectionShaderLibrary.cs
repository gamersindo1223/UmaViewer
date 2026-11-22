using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    /// <summary>Editable source ports of the matching October reflection shaders.</summary>
    public sealed class LiveNativeReflectionShaderLibrary : IDisposable
    {
        public const string BundleSha256 = "7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3";
        public const string SourcePrefix = "Hidden/UmaViewer/LiveNativeReflection/";
        public const string ReceiveMirror = "Cygames/MirrorAndShadow/ReceiveMirror";
        public const string ReceiveDistortionMirror = "Cygames/MirrorAndShadow/ReceiveDistortionMirror";
        public const string ReceiveWater = "Cygames/MirrorAndShadow/ReceiveWater";
        public const string WaterWave = "Cygames/MirrorAndShadow/WaterWave";
        public const string SimplePaint = "Gallop/MirrorAndShadow/SimplePaint";
        public const string UnlitMirror = "Gallop/3D/Bg/UnlitMirrorNoFog";
        public const string FastBlur = "Hidden/FastBlurCustom";
        public static readonly IReadOnlyList<string> NativeNames = Array.AsReadOnly(new[]
        { ReceiveMirror, ReceiveDistortionMirror, ReceiveWater, WaterWave, SimplePaint, UnlitMirror, FastBlur });

        sealed class ShaderBinding { internal Shader Original, Applied; internal Func<bool> Current; }
        readonly Dictionary<string, Shader> shaders = new Dictionary<string, Shader>(StringComparer.Ordinal);
        readonly Dictionary<Material, ShaderBinding> borrowed = new Dictionary<Material, ShaderBinding>();
        readonly Func<string, Shader> load;
        bool disposed;

        public LiveNativeReflectionShaderLibrary(Func<string, Shader> loadSource = null)
        { load = loadSource ?? (path => Resources.Load<Shader>(path)); }

        public static string NativeIdentity(string name)
        {
            if (name != null && name.StartsWith(SourcePrefix, StringComparison.Ordinal)) name = name.Substring(SourcePrefix.Length);
            foreach (string identity in NativeNames) if (string.Equals(identity, name, StringComparison.Ordinal)) return identity;
            return null;
        }
        public static bool Owns(string name) => NativeIdentity(name) != null;
        public static bool TryResolve(string nativeName, out Shader source)
        {
            source = null;
            string identity = NativeIdentity(nativeName);
            if (identity == null) return false;
            string resource = "RenderPipeline/LiveNativeReflection_" + identity.Replace("/", "__");
            source = Resources.Load<Shader>(resource);
            ValidateSource(source, identity, resource);
            return true;
        }
        static void ValidateSource(Shader source, string identity, string resource)
        {
            int passes = identity == FastBlur ? 5 : 2;
            if (source == null || source.name != SourcePrefix + identity || !source.isSupported || source.passCount != passes)
                throw new InvalidOperationException("Exact source reflection shader unavailable: " + resource);
        }
        public Shader Get(string nativeIdentity)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionShaderLibrary));
            string identity = NativeIdentity(nativeIdentity) ?? throw new ArgumentException("Unknown native reflection shader: " + nativeIdentity);
            if (shaders.TryGetValue(identity, out var shader) && shader != null) return shader;
            string resource = "RenderPipeline/LiveNativeReflection_" + identity.Replace("/", "__");
            shader = load(resource);
            ValidateSource(shader, identity, resource);
            shaders[identity] = shader;
            return shader;
        }

        /// <summary>Translate ONLY a current RendererMaterialLease material, never the native template.</summary>
        public void Bind(RendererMaterialLease lease)
        {
            if (lease == null || !lease.IsAlive) throw new InvalidOperationException("A current renderer-slot lease is required.");
            BindLeasedMaterial(lease.Material, () => lease.IsAlive);
        }
        // Central Stage's translator already holds the shared slot lease. This entrypoint
        // permits that owner to translate before AddRoot, without another material clone.
        public bool TryBindLeasedMaterial(Material material)
        {
            if (material == null || material.shader == null || !Owns(material.shader.name)) return false;
            BindLeasedMaterial(material); return true;
        }
        void BindLeasedMaterial(Material material, Func<bool> current = null)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionShaderLibrary));
            string identity = NativeIdentity(material.shader.name) ?? throw new InvalidOperationException("Reflection receiver has no matching source family.");
            var source = Get(identity);
            if (material.shader == source) return;
            if (!borrowed.TryGetValue(material, out var binding))
            { binding = new ShaderBinding { Original = material.shader }; borrowed.Add(material, binding); }
            else if (material.shader != binding.Applied) binding.Original = material.shader;
            binding.Current = current;
            int queue = material.renderQueue;
            material.shader = source; binding.Applied = source;
            material.renderQueue = queue;
        }
        internal void ReleaseBinding(Material material)
        {
            if (ReferenceEquals(material, null) || !borrowed.TryGetValue(material, out var binding)) return;
            borrowed.Remove(material);
            if (material != null && (binding.Current == null || binding.Current()) && material.shader == binding.Applied)
            { int queue = material.renderQueue; material.shader = binding.Original; material.renderQueue = queue; }
        }
        public Material CreateHelper(string nativeIdentity, Material template = null)
        {
            var shader = Get(nativeIdentity);
            if (template != null && NativeIdentity(template.shader != null ? template.shader.name : null) != NativeIdentity(nativeIdentity))
                throw new InvalidOperationException("Native water helper template has the wrong shader identity.");
            var material = new Material(shader) { name = template != null ? template.name : nativeIdentity, hideFlags = HideFlags.HideAndDontSave };
            if (template != null)
            {
                material.CopyPropertiesFromMaterial(template);
                material.shader = shader;
                material.renderQueue = template.renderQueue;
            }
            return material;
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            foreach (var material in new List<Material>(borrowed.Keys)) ReleaseBinding(material);
            borrowed.Clear(); shaders.Clear(); // All Shader assets are borrowed Resources.
        }
    }
}
