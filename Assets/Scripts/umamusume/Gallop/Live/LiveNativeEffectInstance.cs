using System;
using System.Collections.Generic;
using System.IO;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    /// <summary>One native Effect state machine and its private instance/material lifetime.</summary>
    internal sealed class LiveNativeEffectInstance : IDisposable
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int MulColor0Id = Shader.PropertyToID("_MulColor0");
        static readonly int ColorPowerId = Shader.PropertyToID("_ColorPower");
        readonly LiveNativeEffectSession session;
        readonly LiveNativeEffectResources.Prefab source;
        readonly List<RendererMaterialLease> materials = new List<RendererMaterialLease>();
        readonly List<ParticleSystemRenderer> dormant = new List<ParticleSystemRenderer>();
        readonly Dictionary<int, ParticleSystem> namedParticles = new Dictionary<int, ParticleSystem>();
        readonly Dictionary<Renderer, MaterialPropertyBlock> sourceProperties = new Dictionary<Renderer, MaterialPropertyBlock>();
        readonly UnityEngine.MaterialPropertyBlock colorBlock = new UnityEngine.MaterialPropertyBlock();
        ParticleSystem rootParticle;
        ParticleSystem[] particles;
        Animator[] animators;
        Renderer[] renderers;
        Transform[] allTransforms;
        float[] authoredSpeeds;
        readonly List<ParticleSystem> simulationRoots = new List<ParticleSystem>();
        ParticleSystem[][] simulationSubtrees;
        readonly List<ParticleSystem> suspendedScratch = new List<ParticleSystem>();
        readonly HashSet<ParticleSystem> nativePlaying = new HashSet<ParticleSystem>();
        readonly HashSet<ParticleSystem> controlled = new HashSet<ParticleSystem>();
        bool isPlaying, enabled, disposed, colorEnabled, paused, hasKey;
        int updatedKeyFrame; // Native group .ctor zero-initializes updatedKeyFrame, not -1.
        int attribute;
        float speed = -1f, animatorTime, particleClock;
        Color previousColor = Color.white;
        float previousPower = 1f;
        int previousColorProperty;
        bool previousRgbOnly;
        LiveTimelineKeyEffectData latestKey;
        LiveNativeEffectAttachment attachment;
        IDisposable dynamicRegistration;
        public GameObject Root { get; private set; }
        public int GroupOrdinal { get; }
        public bool IsPlaying => isPlaying;
        public bool IsEnabled => enabled;
        public bool IsTransparent => LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.Transparent);
        public bool ExcludeColorCorrection => !IsTransparent && LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.ExcludeColorCorrection);
        public float ParticleClock => particleClock;
        public float AnimatorClock => animatorTime;
        public int PlayCount { get; private set; }
        public int ClearCount { get; private set; }
        public int StopCount { get; private set; }
        public int AdvanceCount { get; private set; }
        public LiveNativeEffectAttachment Attachment => attachment;
        public IReadOnlyList<Renderer> Renderers => renderers;

        internal LiveNativeEffectInstance(LiveNativeEffectSession session, LiveNativeEffectResources.Prefab source, int ordinal)
        {
            this.session = session; this.source = source; GroupOrdinal = ordinal;
            try
            {
                Root = Object.Instantiate(source.Asset, session.InactiveRoot, false);
                Root.name = source.Asset.name;
                var marker = Root.AddComponent<LiveNativeEffectRoot>();
                marker.Session = session; marker.GroupOrdinal = ordinal; marker.Source = source.Source;
                particles = ActiveComponents<ParticleSystem>(Root.transform);
                rootParticle = particles.Length == 0 ? null : particles[0];
                // Exact generic thunk0xAC9D70 calls GetComponentInChildren(type,false).
                // Native prefab wrappers have no ParticleSystem; their first active
                // descendant is the controller, normally parenting all emitters.
                if (rootParticle == null) throw new InvalidDataException("Native EFFECT has no active descendant ParticleSystem: " + source.Source.CatalogKey);
                animators = ActiveComponents<Animator>(Root.transform);
                renderers = ActiveComponents<Renderer>(Root.transform);
                allTransforms = Root.GetComponentsInChildren<Transform>(true);
                authoredSpeeds = new float[particles.Length];
                for (int i = 0; i < particles.Length; i++)
                {
                    var ps = particles[i]; authoredSpeeds[i] = ps.main.simulationSpeed;
                    if (ps == rootParticle || ps.transform.IsChildOf(rootParticle.transform)) controlled.Add(ps);
                    bool nested = false;
                    for (var parent = ps.transform.parent; parent != null && parent != Root.transform; parent = parent.parent)
                        if (parent.GetComponent<ParticleSystem>() != null) { nested = true; break; }
                    if (!nested) simulationRoots.Add(ps);
                    int hash = LiveBgColor2Evaluator.NameHash(ps.name);
                    // Native Initialize0x4D86Fxx uses ContainsKey before Add: duplicate
                    // particle names have first traversal precedence, unlike asset loading.
                    if (!namedParticles.ContainsKey(hash)) namedParticles.Add(hash, ps);
                }
                simulationSubtrees = new ParticleSystem[simulationRoots.Count][];
                for (int i = 0; i < simulationRoots.Count; i++)
                    simulationSubtrees[i] = simulationRoots[i].GetComponentsInChildren<ParticleSystem>(true);
                foreach (var renderer in renderers)
                {
                    var before = new UnityEngine.MaterialPropertyBlock(); renderer.GetPropertyBlock(before);
                    sourceProperties.Add(renderer, before);
                }
                InstallMaterials();
                rootParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                foreach (var animator in animators) { animator.speed = 0; animator.enabled = false; }
                SetLayer(false, false);
                Root.transform.SetParent(session.Parent, true);
                // Rare native wrappers have sibling emitter trees outside the first
                // controller (e.g. laser/smoke). Initialize only stops the first tree;
                // independent playOnAwake systems retain their own clock, never vanish.
                foreach (var system in simulationRoots)
                    if (!controlled.Contains(system) && system.main.playOnAwake)
                    { system.Play(true); foreach (var child in system.GetComponentsInChildren<ParticleSystem>()) nativePlaying.Add(child); }
                foreach (var system in simulationRoots) system.Pause(true);
                // Initialize leaves the renderer's authored enabled flag untouched.
                // The separate native isEnable latch starts false and only a changed
                // owner-admission value invokes SetEnable. Never hide a valid tail here.
                dynamicRegistration = session.RegisterRoot?.Invoke(Root, source.Source);
            }
            catch { Dispose(); throw; }
        }
        static T[] ActiveComponents<T>(Transform root) where T : Component
        {
            // The private preparation parent is inactive for safety. Reproduce native
            // includeInactive=false relative to the prefab root, not that temporary parent.
            var result = new List<T>();
            void Visit(Transform node, bool first)
            {
                if (!first && !node.gameObject.activeSelf) return;
                result.AddRange(node.GetComponents<T>());
                for (int i = 0; i < node.childCount; i++) Visit(node.GetChild(i), false);
            }
            Visit(root, true); return result.ToArray();
        }
        void InstallMaterials()
        {
            var bound = new HashSet<Renderer>();
            foreach (var item in source.Renderers)
            {
                var renderer = item.Resolve(Root);
                if (!bound.Add(renderer)) throw new InvalidDataException("Duplicate native EFFECT renderer source.");
                var slots = renderer.sharedMaterials;
                if (slots.Length != item.Materials.Count) throw new InvalidDataException("Native EFFECT renderer material slot count changed during import.");
                for (int i = 0; i < slots.Length; i++) slots[i] = item.Materials[i]?.Material;
                renderer.sharedMaterials = slots; // Only this privately instantiated renderer.
                for (int i = 0; i < slots.Length; i++)
                {
                    var material = item.Materials[i]; if (material == null) continue;
                    if (material.DormantOnly)
                    {
                        if (!(renderer is ParticleSystemRenderer particleRenderer))
                            throw new NotSupportedException("Unported native EFFECT shader is attached to a drawable renderer: " + material.NativeShaderName);
                        LiveNativeEffectDormant.Validate(particleRenderer, Root);
                        if (!dormant.Contains(particleRenderer)) dormant.Add(particleRenderer);
                        continue; // Retain exact source data, but no production shader draw.
                    }
                    Shader shader = session.Shaders.Resolve(material.NativeShaderName, material.NativeShaderPathId);
                    var lease = RendererMaterialLease.Acquire(renderer, i, material.Material); materials.Add(lease);
                    int queue = lease.Material.renderQueue; var keywords = lease.Material.shaderKeywords;
                    lease.Material.shader = shader; lease.Material.renderQueue = queue; lease.Material.shaderKeywords = keywords;
                    if (lease.Material.HasProperty("_Color") || lease.Material.HasProperty("_MulColor0")) colorEnabled = true;
                }
            }
            if (bound.Count != Root.GetComponentsInChildren<Renderer>(true).Length)
                throw new InvalidDataException("Imported EFFECT renderer inventory does not match exact native PPtrs.");
        }
        internal void Update(LiveTimelineKeyEffectData current, LiveTimelineKeyEffectData next, float factor,
            LiveNativeEffectClock clock)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeEffectInstance));
            if (current == null) return; // Native FindTimelineKey skips when no current key.
            LiveNativeEffectClock.Finite(factor, nameof(factor));
            attribute = (int)current.attribute;
            bool clear = LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.Clear);
            if (clear && updatedKeyFrame != current.frame) Stop(true);
            bool ownerEnabled = session.Attachments.IsOwnerEnabled(current.owner);
            bool resolved = session.Attachments.TryResolve(current, out var target);
            if (ownerEnabled && !resolved)
                throw new InvalidDataException("Native EFFECT attachment unresolved: owner=" + current.owner
                    + ", spot=" + current.occurrenceSpot + ", stage=" + current.ParentStageObjectName + ", props=" + current.PropsIndex);
            SetEnabled(ownerEnabled);
            if (resolved)
            {
                Transform parent = (int)current.owner == 18 ? session.Parent : target.Transform;
                if (parent == null) throw new InvalidDataException("Native EFFECT attachment has no explicit parent.");
                if (parent == Root.transform || parent.IsChildOf(Root.transform)) throw new InvalidDataException("Cyclic native EFFECT attachment.");
                if (Root.transform.parent != parent) Root.transform.SetParent(parent, true);
                attachment = target;
                Vector3 position = current.offset, angles = current.offsetAngle, scale = current.offsetScale;
                if (next != null && next.interpolateType != 0)
                {
                    position = Vector3.LerpUnclamped(position, next.offset, factor);
                    angles = Vector3.LerpUnclamped(angles, next.offsetAngle, factor);
                    scale = Vector3.LerpUnclamped(scale, next.offsetScale, factor);
                }
                LiveNativeEffectTransform.Apply(Root.transform, position, angles, scale,
                    current.IsLinkOwnerPositionX, current.IsLinkOwnerPositionY, current.IsLinkOwnerPositionZ, current.IsLinkOwnerRotate);
            }
            SetLayer(IsTransparent, ExcludeColorCorrection);
            float nextSpeed = LiveNativeEffectFlags.Speed(attribute, clock.TimelineSpeed);
            if (speed != nextSpeed)
            {
                speed = nextSpeed;
                for (int i = 0; i < particles.Length; i++)
                { var main = particles[i].main; main.simulationSpeed = authoredSpeeds[i] * speed; }
            }
            if (LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.ParticleParameter)) ApplyParticleParameters(current.ParticleParamArray);
            bool play = LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.Play);
            if (play != isPlaying)
            {
                if (play) Play(LiveNativeEffectFlags.InitialProgress(attribute, current.frame, clock.TimelineTime, speed));
                else Stop(false);
            }
            // Native root-only loop write occurs AFTER the Play edge (not on all children).
            var rootMain = rootParticle.main;
            bool loop = LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.Loop);
            if (rootMain.loop != loop) rootMain.loop = loop;
            Color color = current.color;
            if (current.IsSyncBlinkLight)
            {
                var lookup = session.BlinkColor ?? throw new InvalidOperationException("Native EFFECT Blink color provider is missing.");
                lookup(ref color, LiveBgColor2Evaluator.NameHash(current.BlinkLightName ?? string.Empty), current.BlinkLightContainerIndex,
                    current.BlinkLightBrightnessPower, current.IsAdjustedBlinkLightColor);
            }
            float power = current.colorPower;
            if (next != null && next.interpolateType != 0)
            { color = Color.LerpUnclamped(color, next.color, factor); power += (next.colorPower - power) * factor; }
            ApplyColor(color, power, current.ColorProperty, LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.ColorPowerRgb));
            latestKey = current; updatedKeyFrame = current.frame; hasKey = true;
            if (paused != clock.Paused) Pause(clock.Paused);
            foreach (var renderer in dormant) LiveNativeEffectDormant.Validate(renderer, Root);
        }
        void SetLayer(bool transparent, bool excludeColorCorrection)
        {
            int layer = session.Layers.ResolveGraphicLayer(transparent ? 8 : excludeColorCorrection ? 5 : 3);
            for (int i = 0; i < allTransforms.Length; i++)
            {
                var node = allTransforms[i];
                if (node != null && node.gameObject.layer != layer) node.gameObject.layer = layer;
            }
        }
        void SetEnabled(bool value)
        {
            if (value == enabled) return;
            foreach (var renderer in renderers) renderer.enabled = value;
            enabled = value;
        }
        void Play(float elapsed)
        {
            // Native0x4D87440: one recursive root call, fixedTimeStep=false. Calling
            // every child recursively duplicates bursts/subemitters and advances twice.
            rootParticle.Simulate(elapsed, true, true, false);
            rootParticle.Play(true); rootParticle.Pause(true);
            foreach (var particle in controlled) nativePlaying.Add(particle);
            particleClock = elapsed;
            foreach (var animator in animators)
            {
                animator.enabled = true; animator.speed = 1f;
                if (!isPlaying)
                {
                    animator.Update(0f);
                    var state = animator.GetCurrentAnimatorStateInfo(0);
                    animator.PlayInFixedTime(state.shortNameHash, 0, elapsed); animator.Update(0f);
                }
                animator.enabled = false;
            }
            animatorTime = elapsed; isPlaying = true; PlayCount++;
        }
        void Stop(bool clear)
        {
            rootParticle.Stop(true, clear ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting);
            foreach (var particle in controlled) nativePlaying.Remove(particle);
            foreach (var animator in animators) { animator.speed = 0f; animator.enabled = false; }
            isPlaying = false; StopCount++;
            if (clear) { particleClock = 0; ClearCount++; }
        }
        internal void Pause(bool value)
        {
            paused = value;
            // Particle simulation is always manual; do not enable an implicit PlayerLoop
            // clock on Resume. Native animator Resume sets speed1 even for a stopped FX.
            foreach (var animator in animators) animator.speed = value ? 0f : 1f;
        }
        internal void Advance(float nativeDelta)
        {
            if (disposed || paused || nativeDelta == 0) return;
            foreach (var renderer in dormant) LiveNativeEffectDormant.Validate(renderer, Root);
            if (Root.activeInHierarchy)
            {
                for (int s = 0; s < simulationRoots.Count; s++)
                {
                    var system = simulationRoots[s];
                    if (nativePlaying.Contains(system) || system.IsAlive(true))
                    {
                        // Resume logical emission before a bounded manual simulation. A
                        // previous Simulate leaves Unity paused; never confuse that with
                        // the native playing flag used by ParticleParam duration/seed gates.
                        bool emitting = nativePlaying.Contains(system);
                        if (emitting) system.Play(true);
                        // Simulate is a sampling transport, not the native StopEmitting
                        // state. Explicitly preserve stopped emission while aging existing
                        // particles; keep the authored module value after the paused step.
                        suspendedScratch.Clear();
                        var subtree = simulationSubtrees[s];
                        for (int c = 0; c < subtree.Length; c++)
                        {
                            var child = subtree[c];
                            if (child != null && !nativePlaying.Contains(child) && child.emission.enabled)
                            { var emission = child.emission; emission.enabled = false; suspendedScratch.Add(child); }
                        }
                        try { system.Simulate(nativeDelta, true, false, false); }
                        finally
                        {
                            for (int c = 0; c < suspendedScratch.Count; c++)
                            { var emission = suspendedScratch[c].emission; emission.enabled = true; }
                            suspendedScratch.Clear();
                        }
                        if (system == rootParticle) { particleClock += nativeDelta * Math.Max(0f, speed); AdvanceCount++; }
                        if (emitting && !system.main.loop && !system.IsAlive(true))
                            for (int c = 0; c < subtree.Length; c++)
                            {
                                var particle = subtree[c];
                                if (particle != null && particle.gameObject.activeInHierarchy) nativePlaying.Remove(particle);
                            }
                    }
                }
            }
            foreach (var animator in animators)
            {
                if (!animator.gameObject.activeInHierarchy || animator.speed == 0f) continue;
                animator.enabled = true; animator.Update(nativeDelta); animator.enabled = false;
                // This is the native animator clock, not the timeline-scaled particle clock.
            }
            if (isPlaying && Root.activeInHierarchy) animatorTime += nativeDelta;
        }
        internal void ApplyScale(LiveTimelineKeyEffectData key)
        {
            if (disposed || !hasKey || !ReferenceEquals(latestKey, key) || (int)key.owner == 18
                || !session.Attachments.IsOwnerEnabled(key.owner) || attachment.Transform == null) return;
            // Separate late consumer0x4D87EC0. Do not repeatedly divide on captures.
            LiveNativeEffectTransform.CancelOwnerScale(Root.transform, attachment.Transform.localScale, (int)key.attribute);
        }
        void ApplyColor(Color color, float power, int property, bool rgbOnly)
        {
            if (!colorEnabled) return;
            // Unity Color!= native threshold0x2EDBE6FE. No tint clamp/gamma conversion.
            bool changed = color != previousColor || power != previousPower || property != previousColorProperty || rgbOnly != previousRgbOnly;
            if (!changed) return;
            previousColor = color; previousPower = power; previousColorProperty = property; previousRgbOnly = rgbOnly;
            if (property != 0 && property != 1) throw new InvalidDataException("Unsupported native EFFECT ShaderColorProperty " + property);
            foreach (var renderer in renderers)
            {
                renderer.GetPropertyBlock(colorBlock);
                if (property == 0) colorBlock.SetColor(ColorId, LiveNativeEffectTransform.Power(color, power, rgbOnly));
                else { colorBlock.SetColor(MulColor0Id, color); colorBlock.SetFloat(ColorPowerId, power); }
                renderer.SetPropertyBlock(colorBlock);
            }
        }
        void ApplyParticleParameters(ParticleParam[] parameters)
        {
            if (parameters == null) throw new InvalidDataException("Enabled native EFFECT ParticleParamArray is null.");
            foreach (var value in parameters)
            {
                if (value == null) throw new InvalidDataException("Null native EFFECT ParticleParam.");
                int hash = LiveBgColor2Evaluator.NameHash(value.ObjectName ?? string.Empty);
                if (!namedParticles.TryGetValue(hash, out var particle)) continue; // Native TryGetValue; not root fallback.
                particle.gameObject.SetActive(value.IsEnabled);
                var main = particle.main;
                if (!nativePlaying.Contains(particle) && !Mathf.Approximately(main.duration, value.MainDuration)) main.duration = value.MainDuration;
                main.loop = value.MainLooping;
                if (value.IsUpdateMainSimulationSpace)
                {
                    int space = (int)value.MainSimulationSpace;
                    if (space == 0 || space == 1)
                    {
                        if (value.IsSetAllMainSimulationSpace)
                            foreach (var item in particles) { var m = item.main; m.simulationSpace = (ParticleSystemSimulationSpace)space; }
                        else main.simulationSpace = (ParticleSystemSimulationSpace)space;
                    }
                }
                var color = main.startColor;
                if (color.mode == ParticleSystemGradientMode.Color) main.startColor = new ParticleSystem.MinMaxGradient(value.MainStartColorMax);
                else if (color.mode == ParticleSystemGradientMode.TwoColors)
                    main.startColor = new ParticleSystem.MinMaxGradient(value.MainStartColorMin, value.MainStartColorMax);
                // Gradient/RandomColor modes retain their authored gradients, regardless of name/shader.
                var emission = particle.emission; emission.rateOverTimeMultiplier = value.EmissionRateOverTimeMultiplier;
                var shape = particle.shape; shape.scale = value.ShapeScale;
                if (value.IsUpdateRandomSeed)
                {
                    if (value.IsSetAllRandomSeed) foreach (var item in particles) Seed(item, value.RandomSeed);
                    else Seed(particle, value.RandomSeed);
                }
            }
        }
        void Seed(ParticleSystem particle, int seed)
        {
            if (nativePlaying.Contains(particle)) return; // Native playing state, not the manual transport's paused API flag.
            particle.useAutoRandomSeed = seed == 0;
            if (seed != 0) particle.randomSeed = unchecked((uint)seed);
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            dynamicRegistration?.Dispose(); dynamicRegistration = null;
            if (rootParticle != null) rootParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            foreach (var pair in sourceProperties) if (pair.Key != null) pair.Key.SetPropertyBlock(pair.Value);
            for (int i = materials.Count - 1; i >= 0; i--) materials[i].Dispose();
            materials.Clear(); sourceProperties.Clear(); namedParticles.Clear();
            if (Root != null) { Root.SetActive(false); Root.transform.SetParent(null, true); CoreUtils.Destroy(Root); }
            Root = null;
        }
    }

    public static class LiveNativeEffectTransform
    {
        public static void Apply(Transform target, Vector3 offset, Vector3 angles, Vector3 scale,
            bool linkX, bool linkY, bool linkZ, bool linkRotation)
        {
            // UpdatePosition0x4D87D80: local offset first; independently mix resulting
            // WORLD coordinates with raw offset. Parenting alone cannot express this.
            target.localPosition = offset;
            Vector3 world = target.position;
            target.position = new Vector3(linkX ? world.x : offset.x, linkY ? world.y : offset.y, linkZ ? world.z : offset.z);
            Quaternion rotation = Quaternion.Euler(angles);
            if (linkRotation) target.localRotation = rotation; else target.rotation = rotation;
            target.localScale = scale; // Authored zero is zero. No zero->one substitution.
        }
        public static void CancelOwnerScale(Transform target, Vector3 ownerLocalScale, int attribute)
        {
            var scale = target.localScale;
            if (LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.CancelOwnerScaleX)) scale.x = Divide(scale.x, ownerLocalScale.x);
            if (LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.CancelOwnerScaleY)) scale.y = Divide(scale.y, ownerLocalScale.y);
            if (LiveNativeEffectFlags.Has(attribute, LiveNativeEffectFlags.CancelOwnerScaleZ)) scale.z = Divide(scale.z, ownerLocalScale.z);
            target.localScale = scale;
        }
        public static float Divide(float value, float denominator)
            // Native safe-div0x3BC8CD0, constant bits0x358637BD; not Mathf.Epsilon/one.
            => Math.Abs(denominator) < 0.000001f ? 0f : value / denominator;
        public static Color Power(Color color, float power, bool rgbOnly)
            => new Color(color.r * power, color.g * power, color.b * power, rgbOnly ? color.a : color.a * power);
    }
}
