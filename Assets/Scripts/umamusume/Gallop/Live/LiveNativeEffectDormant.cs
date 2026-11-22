using System;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Unsupported shader data is admissible only when it cannot issue any draw.
    /// This is NOT a compiled-native rendering fallback.</summary>
    public static class LiveNativeEffectDormant
    {
        public static void Validate(ParticleSystemRenderer renderer, GameObject effectRoot)
        {
            if (renderer == null || effectRoot == null) throw new ArgumentNullException("Dormant native FX source");
            var particle = renderer.GetComponent<ParticleSystem>();
            if (particle == null || particle.emission.enabled || particle.particleCount != 0
                || particle.trails.enabled || particle.subEmitters.enabled)
                throw new NotSupportedException("Unported native EFFECT shader may render; an exact source port is required.");
            // An Animator can turn emission on. A subemitter can emit despite the target's
            // disabled emission module. Neither may turn an inactive-only asset into a
            // covert production fallback. There is no music/prefab/material-name whitelist.
            if (effectRoot.GetComponentsInChildren<Animator>(true).Length != 0
                || effectRoot.GetComponentsInChildren<Animation>(true).Length != 0)
                throw new NotSupportedException("Animated native EFFECT requires a source port for all potentially active shader slots.");
            foreach (var candidate in effectRoot.GetComponentsInChildren<ParticleSystem>(true))
            {
                var sub = candidate.subEmitters;
                for (int i = 0; i < sub.subEmittersCount; i++)
                    if (sub.GetSubEmitterSystem(i) == particle)
                        throw new NotSupportedException("An incoming native subemitter makes this shader reachable; exact source port required.");
            }
        }
    }
}
