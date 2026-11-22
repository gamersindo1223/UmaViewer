using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Faithful native Stage.Pause operations over explicitly bound stage collections.
    /// Main calls BeforeEffects(paused), NativeEffects.Pause(paused),
    /// Globals.SetEffectTimeScale(paused), then AfterEffects(paused), in that order0x4DADD50.
    /// It owns neither the live clock nor EFFECT particles and never scans the whole scene.</summary>
    public sealed class LiveNativeStagePause : IDisposable
    {
        private Animation[][] stageObjectAnimations;
        private Animation[] backgroundAnimations;
        private ParticleController[] particleControllers;
        public bool IsDisposed { get; private set; }
        public bool ParticlesEnabled { get; private set; }
        public IReadOnlyList<ParticleController> ParticleControllers => Array.AsReadOnly(particleControllers);

        public LiveNativeStagePause(IReadOnlyList<Animation[]> stageObjectAnimations,
            IReadOnlyList<Animation> backgroundAnimations, IReadOnlyList<ParticleController> particleControllers)
        {
            if (stageObjectAnimations == null) throw new ArgumentNullException(nameof(stageObjectAnimations));
            this.stageObjectAnimations = new Animation[stageObjectAnimations.Count][];
            for (int i = 0; i < stageObjectAnimations.Count; i++)
                this.stageObjectAnimations[i] = stageObjectAnimations[i] == null ? null : (Animation[])stageObjectAnimations[i].Clone();
            this.backgroundAnimations = Copy(backgroundAnimations);
            this.particleControllers = Copy(particleControllers);
            ValidateStageOwnership();
        }
        private static T[] Copy<T>(IReadOnlyList<T> values)
        {
            if (values == null) return Array.Empty<T>();
            var copy = new T[values.Count];
            for (int i = 0; i < values.Count; i++) copy[i] = values[i];
            return copy;
        }

        /// <summary>Call at native StartStageObject capture time, after the admitted stage prefab
        /// instances are placed, before runtime EFFECT/props roots are added. The caller supplies
        /// actual instances in authored order; null omitted stage slots are retained.</summary>
        public static LiveNativeStagePause FromStageInstances(IReadOnlyList<GameObject> admittedStageInstances,
            IReadOnlyList<ParticleController> exactParticleControllers)
        {
            if (admittedStageInstances == null) throw new ArgumentNullException(nameof(admittedStageInstances));
            var perStage = new Animation[admittedStageInstances.Count][];
            var background = new List<Animation>();
            for (int i = 0; i < admittedStageInstances.Count; i++)
            {
                var root = admittedStageInstances[i];
                if (root == null) continue;
                RequireInstance(root);
                ParticleController.RequireStageOwned(root.transform);
                // StartStageObject0x4DB2174→0xACA650: ALL active descendants including
                // root, in engine component order. _bgAnimation assembled at4DB25F6/27FD.
                background.AddRange(root.GetComponentsInChildren<Animation>());
                // StageObjectInfo.animations0x4DB261A/2653: GetChildren(true) excludes
                // the root, retains inactive descendants; one GetComponent<Animation>
                // from each GameObject. This is distinct from _animationObjects.
                var children = root.GetComponentsInChildren<Transform>(true);
                var animations = new List<Animation>();
                foreach (var child in children)
                {
                    if (child == root.transform) continue;
                    var animation = child.GetComponent<Animation>();
                    if (animation != null) animations.Add(animation);
                }
                perStage[i] = animations.Count == 0 ? null : animations.ToArray();
            }
            return new LiveNativeStagePause(perStage, background, exactParticleControllers);
        }

        /// <summary>Native StartStageObject0x4DB2830 searches only the exact instantiated stage
        /// root for authored ParticleController components, not all ParticleSystem descendants.</summary>
        public static ParticleController[] CaptureParticleControllers(GameObject stageControllerRoot)
        {
            RequireInstance(stageControllerRoot);
            ParticleController.RequireStageOwned(stageControllerRoot.transform);
            var controllers = stageControllerRoot.GetComponentsInChildren<ParticleController>();
            foreach (var controller in controllers) ParticleController.RequireStageOwned(controller.transform);
            return controllers;
        }
        private static void RequireInstance(GameObject root)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            if (!root.scene.IsValid()) throw new ArgumentException("Stage pause requires instantiated scene objects, not prefab assets.");
        }
        private void ValidateStageOwnership()
        {
            foreach (var animations in stageObjectAnimations)
                if (animations != null) foreach (var animation in animations)
                {
                    if (animation == null) throw new ArgumentException("A native stage animation array contains a missing Animation.");
                    RequireInstance(animation.gameObject); ParticleController.RequireStageOwned(animation.transform);
                }
            foreach (var animation in backgroundAnimations)
            {
                if (animation == null) throw new ArgumentException("Native background-animation list contains a missing Animation.");
                RequireInstance(animation.gameObject); ParticleController.RequireStageOwned(animation.transform);
            }
            foreach (var controller in particleControllers)
            {
                if (controller == null) throw new ArgumentException("Native particle-controller array contains a missing group.");
                RequireInstance(controller.gameObject); ParticleController.RequireStageOwned(controller.transform);
            }
        }

        /// <summary>Explicit native SetParticleControllers0x4DAEC40 initialization. Does not
        /// enable the Stage._isEnabledParticle gate; SetupParticle owns that subsequent step.</summary>
        public void InitializeParticleControllers(Action<Material> translateMaterial = null)
        {
            RequireAlive();
            foreach (var controller in particleControllers)
            {
                if (controller == null) throw new InvalidOperationException("Native stage lost a particle controller before initialization.");
                controller.Initialize(translateMaterial);
                if (controller.gameObject.isStatic) StaticBatchingUtility.Combine(controller.gameObject);
            }
        }
        public void SetupParticle()
        {
            RequireAlive();
            //0x4DB0AF0: gate=true BEFORE activating the exact group objects. An empty
            // native list is valid; it does not authorize substituting all scene particles.
            ParticlesEnabled = true;
            foreach (var controller in particleControllers)
            {
                if (controller == null) throw new InvalidOperationException("Native stage lost a particle controller.");
                controller.gameObject.SetActive(true);
            }
        }
        public void BeforeEffects(bool paused)
        {
            RequireAlive();
            //0x4DBB170: no state.enabled/isPlaying/camera filter and no Animator speed.
            float speed = paused ? 0f : 1f;
            foreach (var animations in stageObjectAnimations)
                if (animations != null) SetAnimationSpeed(animations, speed);
            //0x4DBA530: group status and pause-transition gates live in ParticleController.
            if (ParticlesEnabled)
                foreach (var controller in particleControllers)
                {
                    if (controller == null) throw new InvalidOperationException("Native stage lost a particle controller.");
                    if (paused) controller.Pause(); else controller.Resume();
                }
        }
        public void AfterEffects(bool paused)
        {
            RequireAlive();
            //0x4DB3F60: same exact 0/1, ALL states of captured _bgAnimation.
            SetAnimationSpeed(backgroundAnimations, paused ? 0f : 1f);
        }
        private static void SetAnimationSpeed(IReadOnlyList<Animation> animations, float speed)
        {
            foreach (var animation in animations)
            {
                if (animation == null) throw new InvalidOperationException("Native stage lost an initialized Animation.");
                foreach (AnimationState state in animation) state.speed = speed;
            }
        }
        private void RequireAlive()
        {
            if (IsDisposed) throw new ObjectDisposedException(nameof(LiveNativeStagePause));
        }
        public void Dispose()
        {
            if (IsDisposed) return;
            IsDisposed = true; ParticlesEnabled = false;
            // Lifetime teardown is not native Resume: do not play stopped/dying emitters.
            // Main owns destruction/ParticleController.Dispose of these scene instances.
            stageObjectAnimations = Array.Empty<Animation[]>();
            backgroundAnimations = Array.Empty<Animation>();
            particleControllers = Array.Empty<ParticleController>();
        }
    }
}
