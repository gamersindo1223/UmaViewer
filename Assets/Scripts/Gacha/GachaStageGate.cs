using System;
using System.Collections.Generic;
using UnityEngine;

// Native GateDoor0x3207030/0x3207530. Clones and graphs belong to the stage;
// imported prefabs/clips and caller-owned character models are never modified.
internal sealed class GachaStageGate : IDisposable
{
    internal struct State
    {
        public int Rarity, VisibleRarity;
        public bool Open, InstantOpen;
        public float OpenTime, EffectTime;
        public int EffectRarity;
        public long EffectToken;
    }

    private sealed class Variant : IDisposable
    {
        internal readonly GameObject Root;
        private readonly GachaStagePose baseline;
        private readonly GachaClipSampler animation;
        private bool wasOpen;

        internal Variant(GameObject prefab, Transform parent)
        {
            Root = UnityEngine.Object.Instantiate(prefab, parent, false);
            Root.name = prefab.name;
            try
            {
                // SR/SSR use the SAME authored normal_l/normal_r binding paths.
                // Keep the hierarchy and prefab scale instead of rotating leaves.
                baseline = new GachaStagePose(Root.transform);
                var animator = Root.GetComponent<Animator>();
                if (animator == null) animator = Root.AddComponent<Animator>();
                animation = new GachaClipSampler(animator, Root.name);
                Root.SetActive(false);
            }
            catch { GachaStagePose.Destroy(Root); throw; }
        }

        internal void Evaluate(bool visible, State state, AnimationClip opening, AnimationClip opened, float time)
        {
            Root.SetActive(visible);
            if (!visible) return;
            baseline.Restore();
            Root.SetActive(true);
            if (state.Open)
            {
                AnimationClip clip = state.InstantOpen ? opened : opening;
                // open02 is the game's constant already-open pose, not open01's
                // guessed last frame. Clip lengths and rotations stay authored.
                animation.Sample(clip, state.InstantOpen ? 0 : Mathf.Clamp(time - state.OpenTime, 0, clip.length));
            }
            else if (wasOpen)
            {
                // Replace the graph's previous open pose on backward seeks;
                // then restore the actual prefab baseline, not a guessed angle.
                animation.Sample(opening, 0);
                baseline.Restore();
                Root.SetActive(true);
            }
            wasOpen = state.Open;
        }

        public void Dispose() { animation?.Dispose(); GachaStagePose.Destroy(Root); }
    }

    internal readonly Transform Locator;
    private readonly Variant[] variants = new Variant[3];
    private readonly GameObject[] effectPrefabs;
    private readonly AnimationClip opening, opened;
    private readonly GachaStageParticles[] effects = new GachaStageParticles[3];
    private bool disposed;

    internal GachaStageGate(Transform locator, GameObject[] prefabs, GameObject[] effects,
        AnimationClip openingClip, AnimationClip openedClip, int initialRarity, int finalRarity)
    {
        Locator = locator;
        effectPrefabs = effects;
        opening = openingClip; opened = openedClip;
        try
        {
            variants[0] = new Variant(prefabs[0], locator);
            // Native always creates normal, then only variants needed for the
            // assigned rarity or explicit promotion. No procedural gate mesh.
            for (int rarity = 2; rarity <= 3; rarity++)
                if (rarity == initialRarity || rarity == finalRarity)
                    variants[rarity - 1] = new Variant(prefabs[rarity - 1], locator);
        }
        catch { Dispose(); throw; }
    }

    internal void Evaluate(State state, float time)
    {
        if (disposed) throw new ObjectDisposedException(nameof(GachaStageGate));
        if (state.VisibleRarity < 1 || state.VisibleRarity > variants.Length || variants[state.VisibleRarity - 1] == null)
            throw new InvalidOperationException("Unavailable authored gate rarity " + state.VisibleRarity + ".");
        for (int i = 0; i < variants.Length; i++)
            variants[i]?.Evaluate(i + 1 == state.VisibleRarity, state, opening, opened, time);
        int selectedEffect = state.EffectToken >= 0 ? state.EffectRarity - 1 : -1;
        for (int i = 0; i < effects.Length; i++)
            if (i != selectedEffect) effects[i]?.Hide();
        if (selectedEffect < 0) return;
        if (selectedEffect >= effects.Length) throw new InvalidOperationException("Invalid gate effect rarity.");
        // Keep each rarity's instance seed stable across promotion/rewind, instead
        // of destroying and re-randomizing a previously visited effect variant.
        if (effects[selectedEffect] == null)
            effects[selectedEffect] = new GachaStageParticles(effectPrefabs[selectedEffect], Locator);
        effects[selectedEffect].Evaluate(state.EffectToken, Mathf.Max(0, time - state.EffectTime));
    }

    internal void ResetEffects()
    {
        foreach (var effect in effects) effect?.Hide();
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        foreach (var effect in effects) effect?.Dispose();
        foreach (var variant in variants) variant?.Dispose();
    }
}

// Small stage-only snapshot. Background tracks may borrow the same roots; their
// Reset must not accumulate transforms from previously evaluated cut instances.
internal sealed class GachaStagePose
{
    private readonly List<(Transform node, Transform parent, Vector3 position, Quaternion rotation, Vector3 scale, bool active)> nodes
        = new List<(Transform, Transform, Vector3, Quaternion, Vector3, bool)>();

    internal GachaStagePose(Transform root)
    {
        foreach (var node in root.GetComponentsInChildren<Transform>(true))
            nodes.Add((node, node.parent, node.localPosition, node.localRotation, node.localScale, node.gameObject.activeSelf));
    }

    internal void Restore()
    {
        foreach (var item in nodes)
        {
            if (item.node == null) continue;
            item.node.SetParent(item.parent, false);
            item.node.localPosition = item.position;
            item.node.localRotation = item.rotation;
            item.node.localScale = item.scale;
            item.node.gameObject.SetActive(item.active);
        }
    }

    internal static void Destroy(UnityEngine.Object value)
    {
        if (value == null) return;
        if (Application.isPlaying) UnityEngine.Object.Destroy(value);
        else UnityEngine.Object.DestroyImmediate(value);
    }
}

internal sealed class GachaStageParticles : IDisposable
{
    private readonly GameObject root;
    private readonly ParticleSystem[] particles;
    private readonly uint[] seeds;
    private long token = -1;
    private float previous = -1;
    private bool disposed;

    internal GachaStageParticles(GameObject prefab, Transform parent)
    {
        if (prefab == null) throw new InvalidOperationException("Missing authored gate effect prefab.");
        root = UnityEngine.Object.Instantiate(prefab, parent, false);
        root.name = prefab.name;
        try
        {
            particles = root.GetComponentsInChildren<ParticleSystem>(true);
            seeds = new uint[particles.Length];
            foreach (var particle in particles)
                if (particle.useAutoRandomSeed) particle.Play(false);
            for (int i = 0; i < particles.Length; i++)
            {
                var particle = particles[i];
                // GateDoor.PlayEffect0x3207530 disables playOnAwake, NOT looping.
                // Preserve authored seeds; for auto-seeded systems retain the
                // engine-assigned instance seed so seeking does not reroll it.
                seeds[i] = particle.randomSeed;
                var main = particle.main;
                main.playOnAwake = false;
                particle.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                particle.useAutoRandomSeed = false;
                particle.randomSeed = seeds[i];
            }
            root.SetActive(false);
        }
        catch { GachaStagePose.Destroy(root); throw; }
    }

    internal void Evaluate(long eventToken, float elapsed)
    {
        bool restart = token != eventToken || elapsed < previous || !root.activeSelf;
        root.SetActive(true);
        float delta = restart ? elapsed : elapsed - previous;
        if (restart)
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i].Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                particles[i].randomSeed = seeds[i];
            }
        // Simulate each root once; including children for every system would
        // advance nested effects multiple times per evaluation.
        if (restart || delta > 0)
            foreach (var particle in particles)
            {
                bool nested = false;
                for (var parent = particle.transform.parent; parent != null && parent != root.transform.parent; parent = parent.parent)
                    if (parent.GetComponent<ParticleSystem>() != null) { nested = true; break; }
                if (!nested) particle.Simulate(delta, true, restart, false);
            }
        token = eventToken; previous = elapsed;
    }

    internal void Hide()
    {
        if (root == null) return;
        root.SetActive(false);
        token = -1; previous = -1;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        GachaStagePose.Destroy(root);
    }
}
