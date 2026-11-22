using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    /// <summary>Explicit per-controller crowd leases; no autonomous callbacks or scene-name inference.</summary>
    public sealed class LiveNativeCrowdBinding : IDisposable
    {
        sealed class MaterialState
        {
            public RendererMaterialLease Lease;
            public Shader Shader, InstalledShader;
            public Texture Texture, LastTexture;
            public Vector2 Offset, LastOffset;
            public bool Animate, WroteTexture, WroteOffset;
        }
        sealed class MeshState
        {
            public MeshFilter Filter;
            public Mesh Original, Instance;
            public Color[][] Patterns;
        }
        readonly Transform root;
        readonly Vector3 originalLocalPosition;
        readonly Renderer[] all, selected;
        readonly Dictionary<Renderer, bool> enabled = new Dictionary<Renderer, bool>();
        readonly Dictionary<Renderer, bool> lastEnabled = new Dictionary<Renderer, bool>();
        readonly List<MaterialState> materials = new List<MaterialState>();
        readonly Dictionary<MeshFilter, MeshState> meshes = new Dictionary<MeshFilter, MeshState>();
        readonly LiveNativeCrowdGlobals globals;
        readonly LiveNativeCrowdPlayback playback = new LiveNativeCrowdPlayback();
        readonly Func<int, Texture2D> texture;
        readonly int frames;
        readonly GameObject mob;
        readonly bool mobActive;
        Vector3 installedLocalPosition;
        bool cyalumeVisible, audienceVisible, disposed, wrotePosition;
        public int AnimationFrame => playback.Frame;
        public bool IsInitialized { get; private set; }

        public LiveNativeCrowdBinding(Transform controller, Renderer[] allRenderers, Renderer[] targetRenderers,
            GameObject mobObject, int authoredFrameCount, bool spreadAudienceUv, Vector3 offset,
            LiveNativeCrowdChoreography initialScore, Func<int, Texture2D> textureForPattern,
            LiveNativeCrowdGlobals globalOwner, Func<int, int, int> random,
            Func<Shader, Shader> sourceShader = null)
        {
            root = controller != null ? controller : throw new ArgumentNullException(nameof(controller));
            all = allRenderers ?? throw new ArgumentNullException(nameof(allRenderers));
            selected = targetRenderers ?? throw new ArgumentNullException(nameof(targetRenderers));
            globals = globalOwner ?? throw new ArgumentNullException(nameof(globalOwner));
            texture = textureForPattern ?? throw new ArgumentNullException(nameof(textureForPattern));
            if (initialScore == null || random == null) throw new ArgumentNullException("Native crowd startup score and RNG are required.");
            frames = authoredFrameCount; mob = mobObject; mobActive = mob != null && mob.activeSelf;
            originalLocalPosition = root.localPosition;
            try
            {
                foreach (var renderer in all)
                {
                    if (renderer == null) throw new InvalidDataException("Native crowd renderer array contains null.");
                    SetEnabled(renderer, false); //0x4E42DA5,4E42F44, before selected materials.
                }
                foreach (var renderer in selected)
                {
                    if (renderer == null) throw new InvalidDataException("Native crowd selected renderer is absent.");
                    if (!enabled.ContainsKey(renderer)) enabled.Add(renderer, renderer.enabled);
                    if (renderer.sharedMaterial == null) throw new InvalidDataException("Native crowd selected first material is absent.");
                    // InitializeCyalumeMaterial0x4E43356 unconditionally requests kind212.
                    AddMaterial(renderer, 0, LiveNativeCrowdShaderLibrary.Require(LiveNativeCrowdShaderLibrary.NativeHighQuality), true);
                    SetEnabled(renderer, true);
                    // Additional slots keep their authored identity, never HQ-force every slot.
                    TranslateRemaining(renderer, 1, sourceShader);
                }
                if (mob != null)
                {
                    mob.SetActive(true);
                    foreach (var renderer in mob.GetComponentsInChildren<Renderer>(true)) TranslateRemaining(renderer, 0, sourceShader);
                }
                int initialIndex = initialScore.FindRow(0f);
                if (initialIndex < 0) throw new InvalidDataException("Native crowd setup has no choreography row at its initial zero clock.");
                int family = initialScore.Profile.ShaderTable[(int)initialScore.Rows[initialIndex].Pattern];
                if (family == 0 || family == 2 || family == 3)
                {
                    foreach (var renderer in selected)
                    {
                        var filter = renderer.GetComponent<MeshFilter>();
                        if (filter == null) throw new InvalidDataException("Native mesh-colour crowd renderer has no MeshFilter.");
                        var state = Mesh(filter);
                        if (state == null) continue; // Native skips a GPU-only mesh, not the renderer.
                        int count = Math.Min(initialScore.Patterns.Count, initialScore.Profile.MaximumPatterns);
                        state.Patterns = new Color[count][];
                        Color[] authored = state.Original.colors;
                        for (int i = 0; i < count; i++) state.Patterns[i] = initialScore.BuildVertexColors(authored,
                            initialScore.Patterns[i], (int)initialScore.Rows[initialIndex].Pattern);
                    }
                }
                if (spreadAudienceUv)
                    foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
                    {
                        // Exact native fallback token is checked on mesh.name, not transform.
                        if (filter.sharedMesh == null || !filter.sharedMesh.name.Contains("_r")) continue;
                        var state = Mesh(filter);
                        if (state != null) state.Instance.uv = initialScore.SpreadAudienceUv(state.Original.vertices, state.Original.uv, random);
                    }
                // Setup.MoveNext0x4E3C4DB..532: WORLD position += authored stage offset.
                root.position += offset; installedLocalPosition = root.localPosition; wrotePosition = true;
                cyalumeVisible = selected.Length > 0; audienceVisible = mob != null;
                globals.InitializeCyalume(cyalumeVisible);
                if (mob != null) globals.InitializeMob(mob, initialScore.InitialMobColor);
                IsInitialized = true;
            }
            catch { Dispose(); throw; }
        }
        void TranslateRemaining(Renderer renderer, int first, Func<Shader, Shader> translate)
        {
            var slots = renderer.sharedMaterials;
            for (int slot = first; slot < slots.Length; slot++)
            {
                if (slots[slot] == null || slots[slot].shader == null) continue;
                Shader shader = LiveNativeCrowdShaderLibrary.IsFamily(slots[slot].shader.name)
                    ? LiveNativeCrowdShaderLibrary.Require(slots[slot].shader.name)
                    : translate != null ? translate(slots[slot].shader)
                    : throw new InvalidOperationException("Crowd subtree has an unported authored shader: " + slots[slot].shader.name);
                if (shader != slots[slot].shader) AddMaterial(renderer, slot, shader, false);
            }
        }
        void AddMaterial(Renderer renderer, int slot, Shader shader, bool animate)
        {
            if (shader == null) throw new InvalidDataException("Native crowd source shader is absent.");
            var lease = RendererMaterialLease.Acquire(renderer, slot);
            var material = lease.Material;
            var state = new MaterialState { Lease = lease, Shader = material.shader, InstalledShader = shader, Animate = animate,
                Texture = material.HasProperty("_MainTex") ? material.GetTexture("_MainTex") : null,
                Offset = material.HasProperty("_MainTex") ? material.GetTextureOffset("_MainTex") : Vector2.zero };
            materials.Add(state); material.shader = shader;
        }
        MeshState Mesh(MeshFilter filter)
        {
            if (meshes.TryGetValue(filter, out var value)) return value;
            var original = filter.sharedMesh;
            if (original == null || !original.isReadable) return null;
            value = new MeshState { Filter = filter, Original = original, Instance = Object.Instantiate(original) };
            value.Instance.name = original.name + " (NativeCrowd)"; filter.sharedMesh = value.Instance;
            meshes.Add(filter, value); return value;
        }
        public void Publish(LiveNativeCrowdChoreography score, float time, bool visibleCyalume, bool visibleAudience)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeCrowdBinding));
            if (playback.Sample(score, time, frames, out bool changed))
            {
                if (changed)
                {
                    var row = playback.PublishedPattern;
                    if (!score.UsesTextureColors)
                        foreach (var pair in meshes)
                        {
                            var state = pair.Value;
                            if (state.Patterns == null) continue;
                            if ((uint)row.PatternId >= (uint)state.Patterns.Length) throw new InvalidDataException("Current native crowd row references an uninitialized startup mesh pattern.");
                            state.Instance.colors = state.Patterns[row.PatternId];
                        }
                    var frameTexture = texture(row.PatternId);
                    foreach (var state in materials) if (state.Animate && state.Lease.IsAlive)
                    {
                        var material = state.Lease.Material; var before = material.GetTexture("_MainTex");
                        if (!state.WroteTexture || before != state.LastTexture) state.Texture = before;
                        material.SetTexture("_MainTex", frameTexture); state.LastTexture = material.GetTexture("_MainTex"); state.WroteTexture = true;
                    }
                }
                if (frames > 0)
                    foreach (var state in materials) if (state.Animate && state.Lease.IsAlive)
                    {
                        var material = state.Lease.Material; var before = material.GetTextureOffset("_MainTex");
                        if (!state.WroteOffset || !before.Equals(state.LastOffset)) state.Offset = before;
                        material.SetTextureOffset("_MainTex", new Vector2(0f, playback.OffsetY));
                        state.LastOffset = material.GetTextureOffset("_MainTex"); state.WroteOffset = true;
                    }
            }
            // AlterUpdate0x4E24290 does state updates BEFORE the two visible setters.
            if (cyalumeVisible != visibleCyalume)
            {
                foreach (var renderer in selected) if (renderer != null) SetEnabled(renderer, visibleCyalume);
                cyalumeVisible = visibleCyalume;
            }
            globals.SetCyalumeEnabled(cyalumeVisible);
            if (audienceVisible != visibleAudience)
            { if (mob != null) mob.SetActive(visibleAudience); audienceVisible = visibleAudience; }
        }
        void SetEnabled(Renderer renderer, bool value)
        {
            if (!lastEnabled.TryGetValue(renderer, out bool last) || renderer.enabled != last) enabled[renderer] = renderer.enabled;
            renderer.enabled = value; lastEnabled[renderer] = value;
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true; IsInitialized = false;
            foreach (var state in materials)
            {
                if (state.Lease.IsAlive)
                {
                    var material = state.Lease.Material;
                    if (material.HasProperty("_MainTex"))
                    {
                        if (state.WroteTexture && material.GetTexture("_MainTex") == state.LastTexture) material.SetTexture("_MainTex", state.Texture);
                        if (state.WroteOffset && material.GetTextureOffset("_MainTex").Equals(state.LastOffset)) material.SetTextureOffset("_MainTex", state.Offset);
                    }
                    if (material.shader == state.InstalledShader) material.shader = state.Shader;
                }
                state.Lease.Dispose();
            }
            materials.Clear();
            foreach (var state in meshes.Values)
            {
                if (state.Filter != null && state.Filter.sharedMesh == state.Instance) state.Filter.sharedMesh = state.Original;
                DestroyOwned(state.Instance);
            }
            meshes.Clear();
            foreach (var pair in enabled)
                if (pair.Key != null && lastEnabled.TryGetValue(pair.Key, out bool last) && pair.Key.enabled == last) pair.Key.enabled = pair.Value;
            if (root != null && wrotePosition && root.localPosition.Equals(installedLocalPosition)) root.localPosition = originalLocalPosition;
            if (mob != null && mob.activeSelf == audienceVisible) mob.SetActive(mobActive);
        }
        internal static void DestroyOwned(Object value)
        { if (value == null) return; if (Application.isPlaying) Object.Destroy(value); else Object.DestroyImmediate(value); }
    }
}
