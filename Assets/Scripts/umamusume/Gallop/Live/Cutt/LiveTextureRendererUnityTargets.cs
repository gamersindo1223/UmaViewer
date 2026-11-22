using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live.Cutt
{
    /// <summary>
    /// Lease of one EXPLICIT renderer/material slot from the native target index. Never calls
    /// Renderer.material(s), never edits imported/shared materials, never writes an MPB.
    /// Existing renderer-wide and per-slot MPBs therefore retain their native precedence intact.
    /// Use one index per slot and reuse it for every alias/channel targeting that slot.
    /// </summary>
    public sealed class LiveTextureAnimationMaterialTarget : ILiveTextureAnimationTarget
    {
        private readonly Renderer renderer;
        private readonly int slot;
        private readonly Material original;
        private readonly Dictionary<string, TextureTransform> baseline = new Dictionary<string, TextureTransform>();
        private readonly HashSet<string> changed = new HashSet<string>();
        private readonly string mainTextureProperty;
        private Material instance;
        private bool disposed;

        private struct TextureTransform
        {
            public Vector2 Scale;
            public Vector2 Offset;
        }

        public LiveTextureAnimationMaterialTarget(Renderer renderer, int materialSlot)
        {
            if (renderer == null) throw new ArgumentNullException(nameof(renderer));
            var materials = renderer.sharedMaterials;
            if (materialSlot < 0 || materialSlot >= materials.Length)
                throw new ArgumentOutOfRangeException(nameof(materialSlot));
            if (materials[materialSlot] == null)
                throw new ArgumentException("The explicitly bound material slot is empty.", nameof(materialSlot));
            this.renderer = renderer;
            slot = materialSlot;
            original = materials[slot];
            foreach (string property in original.GetTexturePropertyNames())
                baseline[property] = new TextureTransform
                {
                    Scale = original.GetTextureScale(property), Offset = original.GetTextureOffset(property)
                };
            mainTextureProperty = GetMainTextureProperty(original);
        }

        private static string GetMainTextureProperty(Material material)
        {
            // Unity Material.set_mainTextureScale/Offset, matching older RVAs 0x5833020/0x5832F40:
            // first ShaderPropertyFlags.MainTexture property, otherwise Unity's _MainTex fallback.
            // Do not assume a URP _BaseMap or whichever texture happened to be enumerated first.
            var shader = material.shader;
            if (shader != null)
                for (int i = 0; i < shader.GetPropertyCount(); ++i)
                    if ((shader.GetPropertyFlags(i) & ShaderPropertyFlags.MainTexture) != 0)
                        return shader.GetPropertyName(i);
            return "_MainTex";
        }

        /// <summary>
        /// The shared session instance for other stage material producers. If a color/movie controller
        /// holds a material reference, initialize it with this instance, not the displaced original.
        /// Returns null if another owner replaced the slot; never steals that replacement.
        /// </summary>
        public Material SessionMaterial
        {
            get
            {
                if (disposed) throw new ObjectDisposedException(nameof(LiveTextureAnimationMaterialTarget));
                return Attach() ? instance : null;
            }
        }

        public void BeginFrame()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveTextureAnimationMaterialTarget));
            ResetChangedProperties();
        }

        private bool Attach()
        {
            if (renderer == null || original == null) return false;
            var materials = renderer.sharedMaterials;
            if (slot >= materials.Length) return false;
            // Another owner may have replaced this slot. Do not overwrite or destroy its material.
            if (materials[slot] != original && materials[slot] != instance) return false;
            if (instance == null)
            {
                // Native RendererUtility.GetMaterials 0x4B83CA0 retains the original material NAME;
                // StageController.Initialize 0x49BAB30 hashes it and retains ALL matching instances.
                instance = new Material(original) { name = original.name, hideFlags = HideFlags.DontSave };
            }
            if (materials[slot] != instance)
            {
                materials[slot] = instance;
                renderer.sharedMaterials = materials;
            }
            return true;
        }

        public bool Apply(TextureAnimationUpdateInfo info, bool forceMainTexture)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveTextureAnimationMaterialTarget));
            bool main = forceMainTexture || info.textureNameEmpty;
            string property = main ? mainTextureProperty : info.textureName;
            if (string.IsNullOrEmpty(property) || !baseline.ContainsKey(property) || !Attach()) return false;
            var offset = LiveTextureRendererEvaluator.CalculateTextureOffset(info);
            // Old 0x49C7670 uses Material setters, not a texture lookup or arbitrary color tween.
            // Movie route 0x49CA100 always uses mainTexture, ignoring the named-property selector.
            if (main)
            {
                instance.mainTextureScale = info.tiling;
                instance.mainTextureOffset = offset;
            }
            else
            {
                instance.SetTextureScale(property, info.tiling);
                instance.SetTextureOffset(property, offset);
            }
            changed.Add(property);
            return true;
        }

        private void ResetChangedProperties()
        {
            if (instance != null)
                foreach (string property in changed)
                {
                    var value = baseline[property];
                    instance.SetTextureScale(property, value.Scale);
                    instance.SetTextureOffset(property, value.Offset);
                }
            changed.Clear();
        }

        public void Restore()
        {
            ResetChangedProperties();
            if (renderer == null || instance == null) return;
            var materials = renderer.sharedMaterials;
            if (slot >= materials.Length || materials[slot] != instance) return;
            materials[slot] = original;
            renderer.sharedMaterials = materials;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            try { Restore(); }
            finally
            {
                if (instance != null)
                {
                    if (Application.isPlaying) UnityEngine.Object.Destroy(instance);
                    else UnityEngine.Object.DestroyImmediate(instance);
                    instance = null;
                }
            }
        }
    }

    /// <summary>Exact Renderer.enabled target (native 0x49CAEB0); never toggles GameObject.activeSelf.</summary>
    public sealed class LiveRendererEnabledTarget : ILiveRendererTimelineTarget
    {
        private readonly Renderer renderer;
        private readonly bool original;
        private bool applied;
        private bool disposed;

        public LiveRendererEnabledTarget(Renderer renderer)
        {
            if (renderer == null) throw new ArgumentNullException(nameof(renderer));
            this.renderer = renderer;
            original = renderer.enabled;
        }

        public bool Apply(bool renderEnable)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveRendererEnabledTarget));
            if (renderer == null) return false;
            renderer.enabled = renderEnable;
            applied = true;
            return true;
        }

        public void Restore()
        {
            if (applied && renderer != null) renderer.enabled = original;
            applied = false;
        }

        public void Dispose()
        {
            if (disposed) return;
            Restore();
            disposed = true;
        }
    }
}
