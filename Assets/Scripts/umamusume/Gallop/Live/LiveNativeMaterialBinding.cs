using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gallop.Live
{
    // Owns only explicit slot leases. All authored material values/texture references survive;
    // the only mutations are native role binds, selected palette and declared shader role.
    public sealed class LiveNativeMaterialBinding : IDisposable
    {
        sealed class Bound
        {
            public LiveModelMaterialSlot Slot;
            public RendererMaterialLease Lease;
            public Shader Shader;
            public Dictionary<string, Texture> Dry = new Dictionary<string, Texture>(StringComparer.Ordinal);
            public Dictionary<string, Texture> Wet = new Dictionary<string, Texture>(StringComparer.Ordinal);
            public Dictionary<string, Color> Palette = new Dictionary<string, Color>(StringComparer.Ordinal);
            public bool? Mask;
            public float OptionMask, WetOptionMask;
            public bool HasBodyWet;
        }
        // Unity material property queries can materialize missing defaults/keywords on an
        // imported source. Installed model diagnostic07 reproduced this with HasProperty alone.
        // Read an owned copy during preflight, before any renderer slot is rebound.
        sealed class SourceProperties : IDisposable
        {
            readonly Dictionary<Material, Material> copies = new Dictionary<Material, Material>();
            public Material Get(Material source)
            {
                if (!copies.TryGetValue(source, out var copy))
                {
                    copy = new Material(source) { name = source.name, hideFlags = HideFlags.HideAndDontSave };
                    copies.Add(source, copy);
                }
                return copy;
            }
            public void Dispose()
            {
                foreach (var copy in copies.Values) UnityEngine.Rendering.CoreUtils.Destroy(copy);
                copies.Clear();
            }
        }

        static readonly int IdEmissiveColor = Shader.PropertyToID("_EmissiveColor");
        static readonly int IdEmissiveIntensity = Shader.PropertyToID("_EmissiveIntensity");
        static readonly int IdEmissiveRimPower = Shader.PropertyToID("_EmissiveRimPower");
        static readonly int IdEmissiveRimIntensity = Shader.PropertyToID("_EmissiveRimIntensity");
        static readonly int IdIsEmissiveRimCenter = Shader.PropertyToID("_IsEmissiveRimCenter");
        static readonly int IdDirtRate = Shader.PropertyToID("_DirtRate");
        static readonly int IdGlobalDirtColor = Shader.PropertyToID("_GlobalDirtColor");
        static readonly int IdGlobalDirtRimSpecularColor = Shader.PropertyToID("_GlobalDirtRimSpecularColor");
        static readonly int IdGlobalDirtToonColor = Shader.PropertyToID("_GlobalDirtToonColor");

        readonly List<Bound> bindings = new List<Bound>();
        readonly Dictionary<LiveModelMaterialSlot, Bound> bindingBySlot = new Dictionary<LiveModelMaterialSlot, Bound>();
        readonly List<LiveModelMaterialSlot> slots = new List<LiveModelMaterialSlot>();
        readonly Dictionary<Renderer, int> originalSorting = new Dictionary<Renderer, int>();
        readonly LiveModelPlan plan;
        readonly IReadOnlyDictionary<string, Texture> textures;
        readonly LiveNativeShaderLibrary shaders;
        readonly int shaderType;
        bool disposed;
        Cutt.LiveFormationState? formation;
        public bool IsWet { get; private set; }
        public event Action TexturesRebound;
        public IReadOnlyList<LiveModelMaterialSlot> Slots { get; }
        public IEnumerable<Material> Materials => bindings.Where(binding => binding.Lease.IsAlive).Select(binding => binding.Lease.Material);
        public bool IsAlive
        {
            get
            {
                if (disposed) return false;
                for (int i = 0; i < bindings.Count; i++)
                    if (!bindings[i].Lease.IsAlive) return false;
                return true;
            }
        }

        public LiveNativeMaterialBinding(LiveModelPlan plan, IEnumerable<Renderer> renderers,
            IReadOnlyDictionary<string, Texture> textures, LiveNativeShaderLibrary shaders, int shaderType = 1)
            : this(plan, LiveNativeMaterialSlots.Resolve(plan, renderers), textures, shaders, shaderType) { }

        public LiveNativeMaterialBinding(LiveModelPlan plan, IReadOnlyList<LiveModelMaterialSlot> initialSlots,
            IReadOnlyDictionary<string, Texture> textures, LiveNativeShaderLibrary shaders, int shaderType = 1)
        {
            this.plan = plan ?? throw new ArgumentNullException(nameof(plan));
            this.textures = textures ?? throw new ArgumentNullException(nameof(textures));
            this.shaders = shaders ?? new LiveNativeShaderLibrary(Array.Empty<Shader>());
            this.shaderType = shaderType;
            Slots = slots.AsReadOnly();
            Append(initialSlots ?? throw new ArgumentNullException(nameof(initialSlots)));
        }
        public void RefreshRenderers(IEnumerable<Renderer> renderers)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMaterialBinding));
            if (renderers == null) throw new ArgumentNullException(nameof(renderers));
            foreach (var binding in bindings.Where(binding => binding.Slot.Renderer == null || LiveLoadedModelParts.IsExternallyOwned(binding.Slot.Renderer)).ToArray())
            {
                binding.Lease.Dispose(); slots.Remove(binding.Slot); bindings.Remove(binding); bindingBySlot.Remove(binding.Slot);
            }
            var all = renderers.Where(renderer => renderer != null && !LiveLoadedModelParts.IsExternallyOwned(renderer)).Distinct().ToArray();
            if (all.Length == 0) return;
            var added = LiveNativeMaterialSlots.Resolve(plan, all).Where(slot => !slots.Any(existing => existing.Renderer == slot.Renderer && existing.Slot == slot.Slot)).ToArray();
            if (added.Length != 0) Append(added);
        }
        void Append(IReadOnlyList<LiveModelMaterialSlot> added)
        {
            if (!IsAlive) throw new InvalidOperationException("Native material slots were replaced before additional model renderers could bind.");
            var allSlots = slots.Concat(added).ToArray();
            if (allSlots.GroupBy(slot => new { slot.Renderer, slot.Slot }).Any(group => group.Count() != 1))
                throw new InvalidOperationException("A native renderer/material slot was supplied twice.");
            var prepared = new List<Bound>();
            using var sourceProperties = new SourceProperties();
            foreach (var slot in added)
            {
                if (slot.Renderer == null || slot.Source == null || slot.Source.shader == null)
                    throw new InvalidOperationException("Invalid native material slot.");
                var current = slot.Renderer.sharedMaterials;
                if (slot.Slot >= current.Length || current[slot.Slot] != slot.Source)
                    throw new InvalidOperationException("Native material source changed before binding: " + slot.Renderer.name);
                var target = LiveNativeMaterialSlots.Target(slot.Role);
                var effectOwner = allSlots.FirstOrDefault(value => target == LiveModelTextureTarget.Body ? value.Role == LiveModelMaterialRole.Body && value.NativeMaterialIndex == 0
                    : target == LiveModelTextureTarget.Hair ? value.Role == LiveModelMaterialRole.Hair
                    : target == LiveModelTextureTarget.Face ? value.Role == LiveModelMaterialRole.Face : ReferenceEquals(value, slot));
                var state = new Bound { Slot = slot, Shader = shaders.Resolve(slot, shaderType, plan.Dress.Int("body_setting") == 1,
                    effectOwner?.Source?.shader?.name) };
                int nativeIndex = slot.Role == LiveModelMaterialRole.Body ? slot.NativeMaterialIndex : 0;
                var dryItems = plan.Textures.Where(item => item.Target == target && item.MaterialIndex == nativeIndex).ToArray();
                // SetBodyWetTexture0x50674F0 fans the primary wet tuple to every body
                // material/alpha/prop/billboard; tracksuit0x506FC30 has distinct0/1/2 tuples.
                int wetIndex = target == LiveModelTextureTarget.Body && plan.Dress.Int("body_setting") != 1 ? 0 : nativeIndex;
                var wetItems = plan.Textures.Where(item => item.Target == target && item.MaterialIndex == wetIndex).ToArray();
                var roles = dryItems.Concat(wetItems).Select(item => item.Role).Distinct().ToArray();
                bool bodyWet = target != LiveModelTextureTarget.Body || new[] { LiveNativeTextureRole.Diffuse,
                    LiveNativeTextureRole.MultiBase, LiveNativeTextureRole.ShaderColor }.All(role => wetItems.Any(item => item.Role == role && item.WetKey != null));
                state.HasBodyWet = target == LiveModelTextureTarget.Body && bodyWet;
                foreach (var role in roles)
                {
                    if (target == LiveModelTextureTarget.Body && !plan.Actor.IsMob && role == LiveNativeTextureRole.Area
                        && (slot.Role != LiveModelMaterialRole.Body || nativeIndex != 0)) continue; // SetMaskColorTexture0x506B880 is main body0 only.
                    var dryItem = dryItems.FirstOrDefault(item => item.Role == role);
                    var wetItem = wetItems.FirstOrDefault(item => item.Role == role);
                    string property = Property(role);
                    if (state.Shader.FindPropertyIndex(property) < 0)
                    {
                        if (dryItem?.DryKey != null || bodyWet && wetItem?.WetKey != null)
                            throw new InvalidOperationException("Native texture role lacks production property " + property + " on " + state.Shader.name);
                        continue;
                    }
                    Texture dry = dryItem?.DryKey == null ? sourceProperties.Get(slot.Source).HasProperty(property)
                        ? sourceProperties.Get(slot.Source).GetTexture(property) : null : Exact(textures, dryItem.DryKey);
                    state.Dry[property] = dry;
                    state.Wet[property] = wetItem?.WetKey == null || !bodyWet ? dry : Exact(textures, wetItem.WetKey);
                }
                if (target == LiveModelTextureTarget.Eye)
                    for (int i = 0; i < 3; i++)
                    {
                        var highlight = plan.Textures.FirstOrDefault(item => item.Target == (LiveModelTextureTarget)((int)LiveModelTextureTarget.EyeHighlight0 + i));
                        if (highlight != null) state.Dry["_High" + i + "Tex"] = state.Wet["_High" + i + "Tex"] = Exact(textures, highlight.DryKey);
                    }
                AddPalette(plan, state, target, nativeIndex);
                state.Mask = target == LiveModelTextureTarget.Body && !plan.IsSpecial
                    ? plan.Dress.Int("body_setting") != 2 && (plan.Actor.IsMob || plan.Dress.Int("body_setting") == 4 && slot.Role == LiveModelMaterialRole.Body && nativeIndex == 0)
                    : plan.Actor.IsMob && (target == LiveModelTextureTarget.Face || target == LiveModelTextureTarget.Hair
                        || target == LiveModelTextureTarget.Tail || target == LiveModelTextureTarget.Mayu || target == LiveModelTextureTarget.Eye) ? true : (bool?)null;
                var source = sourceProperties.Get(slot.Source);
                state.OptionMask = source.HasProperty("_UseOptionMaskMap") ? source.GetFloat("_UseOptionMaskMap") : 0;
                // Native SetBodyWetTexture0x50674F0 only changes body when wet diffuse/base/toon
                // all exist, and option use is the presence of the WET control, not dry fallback.
                state.WetOptionMask = wetItems.Any(item => item.Role == LiveNativeTextureRole.MultiOption && item.WetKey != null) ? 1 : 0;
                if (target == LiveModelTextureTarget.Tail && dryItems.Any(item => item.Role == LiveNativeTextureRole.MultiOption && item.DryKey != null)) state.OptionMask = 1;
                prepared.Add(state);
            }
            try
            {
                foreach (var state in prepared)
                {
                    state.Lease = RendererMaterialLease.Acquire(state.Slot.Renderer, state.Slot.Slot, state.Slot.Source);
                    bindings.Add(state); slots.Add(state.Slot); bindingBySlot[state.Slot] = state;
                }
                ApplyPrepared(prepared, IsWet);
                if (formation.HasValue)
                    for (int i = 0; i < prepared.Count; i++)
                        ApplyFormationToMaterial(prepared[i].Lease.Material, formation.Value);
            }
            catch
            {
                foreach (var state in prepared)
                {
                    state.Lease?.Dispose(); bindings.Remove(state); slots.Remove(state.Slot); bindingBySlot.Remove(state.Slot);
                    RestoreSorting(state.Slot.Renderer);
                }
                throw;
            }
        }
        static Texture Exact(IReadOnlyDictionary<string, Texture> source, string key)
        {
            if (key == null || !source.TryGetValue(key, out var texture) || texture == null)
                throw new InvalidOperationException("Missing exact loaded native texture: " + key);
            return texture;
        }
        static void AddPalette(LiveModelPlan plan, Bound state, LiveModelTextureTarget target, int nativeIndex)
        {
            LiveModelRow palette = null; string diffuse = null, toon = null;
            if (target == LiveModelTextureTarget.Body && nativeIndex == 0 && (plan.Actor.IsMob || state.Slot.Role == LiveModelMaterialRole.Body))
            { palette = plan.BodyPalette; diffuse = "color_"; toon = "toon_color_"; }
            else if (plan.Actor.IsMob)
            {
                palette = plan.HairPalette;
                switch (target)
                {
                    case LiveModelTextureTarget.Hair: diffuse = "hair_color_"; toon = "hair_toon_color_"; break;
                    case LiveModelTextureTarget.Face: case LiveModelTextureTarget.Mayu: diffuse = "mayu_color_"; toon = "mayu_toon_color_"; break;
                    case LiveModelTextureTarget.Tail: diffuse = "tail_color_"; toon = "tail_toon_color_"; break;
                    case LiveModelTextureTarget.Eye: diffuse = "eye_color_"; break;
                    default: palette = null; break;
                }
            }
            if (palette == null || diffuse == null) return;
            var channels = new[] { "r1", "r2", "g1", "g2", "b1", "b2" };
            foreach (string channel in channels)
            {
                state.Palette.Add("_MaskColor" + channel.ToUpperInvariant(), ReadColor(palette, diffuse + channel));
                if (toon != null) state.Palette.Add("_MaskToonColor" + channel.ToUpperInvariant(), ReadColor(palette, toon + channel));
            }
        }
        static Color ReadColor(LiveModelRow row, string column)
        {
            string html = row.Text(column);
            if (!html.StartsWith("#", StringComparison.Ordinal)) html = "#" + html;
            if (!ColorUtility.TryParseHtmlString(html, out Color color))
                throw new InvalidOperationException("Invalid native palette " + row.Table + "." + column);
            // TextUtil.ToColor0x4B417C0 / SetupMaskColor0x50705B0: no extra gamma conversion.
            return color;
        }
        public static string Property(LiveNativeTextureRole role)
        {
            switch (role)
            {
                case LiveNativeTextureRole.Diffuse: return "_MainTex";
                case LiveNativeTextureRole.MultiBase: return "_TripleMaskMap";
                case LiveNativeTextureRole.MultiOption: return "_OptionMaskMap";
                case LiveNativeTextureRole.ShaderColor: return "_ToonMap";
                case LiveNativeTextureRole.Emissive: return "_EmissiveTex";
                case LiveNativeTextureRole.Area: return "_MaskColorTex";
                default: throw new ArgumentOutOfRangeException(nameof(role));
            }
        }
        public Material MaterialFor(LiveModelMaterialSlot slot)
        {
            if (slot == null || !bindingBySlot.TryGetValue(slot, out var binding) || binding.Lease == null || !binding.Lease.IsAlive)
                throw new InvalidOperationException("Native model material lease is not alive.");
            return binding.Lease.Material;
        }
        public void ApplyFormation(Cutt.LiveFormationState state)
        {
            if (!IsAlive) throw new InvalidOperationException("Native formation material owner is not alive.");
            if (state.Key == null) throw new ArgumentException("Formation has no current key.", nameof(state));
            formation = state;
            for (int i = 0; i < bindings.Count; i++)
                ApplyFormationToMaterial(bindings[i].Lease.Material, state);
        }
        static void ApplyFormationToMaterial(Material material, Cutt.LiveFormationState state)
        {
            SetColor(material, IdEmissiveColor, state.EmissiveColor);
            SetFloat(material, IdEmissiveIntensity, state.EmissiveIntensity);
            SetFloat(material, IdEmissiveRimPower, state.EmissiveRimPower);
            SetFloat(material, IdEmissiveRimIntensity, state.EmissiveRimIntensity);
            SetFloat(material, IdIsEmissiveRimCenter, state.EmissiveCenter ? 1f : 0f);
            if (material.HasProperty(IdDirtRate)) material.SetVector(IdDirtRate, new Vector4(state.DirtEnergy.x, state.DirtEnergy.y, state.DirtEnergy.z, 0f));
            SetColor(material, IdGlobalDirtColor, state.DirtColor);
            SetColor(material, IdGlobalDirtRimSpecularColor, state.DirtRimSpecularColor);
            SetColor(material, IdGlobalDirtToonColor, state.DirtToonColor);
        }
        static void SetFloat(Material material, int propertyId, float value)
        { if (material.HasProperty(propertyId)) material.SetFloat(propertyId, value); }
        static void SetColor(Material material, int propertyId, Color value)
        { if (material.HasProperty(propertyId)) material.SetColor(propertyId, value); }

        public void SetWet(bool wet)
        {
            RequireAlive();
            if (wet == IsWet) return;
            ApplyTextures(bindings, wet);
            IsWet = wet; TexturesRebound?.Invoke();
        }
        public void Reapply()
        {
            RequireAlive(); ApplyTextures(bindings, IsWet); TexturesRebound?.Invoke();
        }
        void RequireAlive()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMaterialBinding));
            for (int i = 0; i < bindings.Count; i++)
                if (!bindings[i].Lease.IsAlive)
                    throw new InvalidOperationException("Native material slot was externally replaced; no partial rebind was applied.");
        }
        void ApplyTextures(IEnumerable<Bound> target, bool wet)
        {
            // Wet/dry changes own textures only. Never reset an effect shader, a palette
            // timeline write, stencil or render queue merely because the actor got wet.
            foreach (var binding in target)
            {
                Material material = binding.Lease.Material;
                foreach (var pair in wet ? binding.Wet : binding.Dry)
                    if (material.HasProperty(pair.Key)) material.SetTexture(pair.Key, pair.Value);
                if (material.HasProperty("_UseOptionMaskMap"))
                    material.SetFloat("_UseOptionMaskMap", wet && binding.HasBodyWet ? binding.WetOptionMask : binding.OptionMask);
            }
        }
        void ApplyPrepared(IEnumerable<Bound> prepared, bool wet)
        {
            foreach (var binding in prepared)
            {
                Material material = binding.Lease.Material;
                int renderQueue = material.renderQueue;
                material.shader = binding.Shader;
                material.renderQueue = renderQueue;
                foreach (var pair in binding.Palette) if (material.HasProperty(pair.Key)) material.SetColor(pair.Key, pair.Value);
                if (binding.Mask.HasValue)
                {
                    if (binding.Mask.Value) material.EnableKeyword("USE_MASK_COLOR");
                    else material.DisableKeyword("USE_MASK_COLOR");
                }
                // Alpha sorting offset is the renderer suffix, not an invented material slot.
                if (binding.Slot.Role == LiveModelMaterialRole.BodyAlpha || binding.Slot.Role == LiveModelMaterialRole.HairAlpha
                    || binding.Slot.Role == LiveModelMaterialRole.AttachmentAlpha)
                {
                    // ModelController.SetAlphaMeshRenderQueueToTransparent 0x4CA0A80 moves
                    // alpha meshes from their authored opaque queue (e.g. 1999) into the
                    // transparent pass (2501 + 4*order + suffix) so SrcAlpha blends over
                    // the opaque character instead of punching sky-colored holes through it.
                    if (material.renderQueue <= (int)UnityEngine.Rendering.RenderQueue.AlphaTest)
                        material.renderQueue = 2501 + binding.Slot.RenderQueueOffset;
                    if (!originalSorting.ContainsKey(binding.Slot.Renderer)) originalSorting.Add(binding.Slot.Renderer, binding.Slot.Renderer.sortingOrder);
                    binding.Slot.Renderer.sortingOrder = 1000; // CharaPartsHolder.InitializeMaterialFromRenderer0x5064CBx.
                }
            }
            ApplyTextures(prepared, wet);
        }
        void RestoreSorting(Renderer renderer)
        {
            if (renderer != null && originalSorting.TryGetValue(renderer, out int original))
            { if (renderer.sortingOrder == 1000) renderer.sortingOrder = original; originalSorting.Remove(renderer); }
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; TexturesRebound = null;
            foreach (var renderer in originalSorting.Keys.ToArray()) RestoreSorting(renderer);
            originalSorting.Clear();
            for (int i = bindings.Count - 1; i >= 0; i--) bindings[i].Lease?.Dispose();
            bindings.Clear(); slots.Clear(); bindingBySlot.Clear();
        }
    }
}
