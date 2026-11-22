using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace AnimateToUnity
{
    /// <summary>Owned native UI Animator + particles, sampled only by presentation seconds.</summary>
    public sealed class AnCompanionPlayer : IDisposable
    {
        sealed class Particle
        {
            public ParticleSystem System;
            public ParticleSystemRenderer Renderer;
            public Mesh Mesh;
            public bool Active;
        }
        sealed class GraphicDraw
        {
            public Graphic Graphic;
            public AnGraphicCapture Capture;
            public readonly MaterialPropertyBlock Properties = new MaterialPropertyBlock();
        }
        readonly AnCameraOverlay overlay;
        readonly GameObject canvasRoot, root;
        readonly Animator animator;
        readonly PlayableGraph graph;
        readonly AnimatorControllerPlayable controller;
        readonly List<Particle> particles = new List<Particle>();
        readonly List<GraphicDraw> graphics = new List<GraphicDraw>();
        readonly AnimationClip inClip, outClip;
        readonly float inSpeed, outSpeed;
        readonly int inState, outState, sortLayer, sortOrder;
        float sampled = -1, outStart = float.PositiveInfinity;
        float nextBoundary;
        bool disposed;
        public GameObject Root => root;
        public float InDuration => inClip.length / inSpeed;
        public float OutDuration => outClip.length / outSpeed;
        public float NormalizedTime { get; private set; }
        public bool IsOutComplete => sampled >= outStart && NormalizedTime >= 1;

        public AnCompanionPlayer(GameObject prefab, AnCameraOverlay overlay, string inStateName, string outStateName,
            int sortingLayer, int sortingOrder)
        {
            this.overlay = overlay ?? throw new ArgumentNullException(nameof(overlay));
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            inState = Animator.StringToHash(inStateName); outState = Animator.StringToHash(outStateName);
            sortLayer = sortingLayer; sortOrder = sortingOrder;
            canvasRoot = new GameObject("Owned native companion canvas", typeof(RectTransform), typeof(Canvas));
            canvasRoot.SetActive(false); canvasRoot.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                var canvas = canvasRoot.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.WorldSpace; canvas.worldCamera = overlay.ProjectionCamera;
                canvas.sortingLayerID = sortLayer; canvas.sortingOrder = sortOrder;
                root = UnityEngine.Object.Instantiate(prefab, canvasRoot.transform, false); root.name = prefab.name;
                var animators = root.GetComponentsInChildren<Animator>(true);
                if (animators.Length != 1 || animators[0].runtimeAnimatorController == null)
                    throw new InvalidDataException("Native companion must provide its Animator controller.");
                animator = animators[0]; var native = animator.runtimeAnimatorController;
                animator.runtimeAnimatorController = null; animator.applyRootMotion = false;
                animator.fireEvents = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (behaviour == null) throw new InvalidDataException("Native companion has a missing UI script; refusing incomplete geometry.");
                    if (!(behaviour is Graphic) && !(behaviour is AspectRatioFitter))
                        throw new NotSupportedException("Native companion behaviour outside UI subset: " + behaviour.GetType().FullName);
                    if (behaviour is Gallop.ImageCommon image && image.HasUnresolvedNativeResource)
                        throw new InvalidDataException("Native companion ImageCommon sprite/material unresolved.");
                }
                foreach (var system in root.GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (system.trails.enabled || system.subEmitters.enabled || system.collision.enabled || system.trigger.enabled)
                        throw new NotSupportedException("Native companion particle callbacks/trails need a dedicated adapter.");
                    var main = system.main; main.playOnAwake = false;
                    system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                    if (system.useAutoRandomSeed) { uint seed = system.randomSeed; system.useAutoRandomSeed = false; system.randomSeed = seed; }
                    var renderer = system.GetComponent<ParticleSystemRenderer>();
                    if (renderer == null) throw new InvalidDataException("Native companion particle renderer missing.");
                    foreach (var material in renderer.sharedMaterials)
                        if (material != null && (material.shader == null || !material.shader.isSupported))
                            throw new NotSupportedException("Native companion shader unsupported: " + material.name);
                    renderer.forceRenderingOff = true;
                    // Native Local-mode particle sizes are world-space; preserve their scale,
                    // unlike FlashAction instantiate effects. The real UICamera defines projection.
                    if (!SortingLayer.layers.Any(layer => layer.id == renderer.sortingLayerID)) renderer.sortingLayerID = sortLayer;
                    particles.Add(new Particle { System = system, Renderer = renderer,
                        Mesh = new Mesh { name = "Owned native particle snapshot" } });
                }
                foreach (var graphic in root.GetComponentsInChildren<Graphic>(true))
                {
                    graphic.raycastTarget = false;
                    graphics.Add(new GraphicDraw { Graphic = graphic, Capture = graphic.gameObject.AddComponent<AnGraphicCapture>() });
                }
                graph = PlayableGraph.Create("Native companion UI"); graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                controller = AnimatorControllerPlayable.Create(graph, native); controller.SetSpeed(0);
                var output = AnimationPlayableOutput.Create(graph, "Native companion UI", animator);
                output.SetSourcePlayable(controller); graph.Play();
                canvasRoot.SetActive(true); root.SetActive(true);
                inClip = StateClip(inState, out inSpeed); outClip = StateClip(outState, out outSpeed);
                if (!(inClip.length > 0) || !(outClip.length > 0) || !(inClip.frameRate > 0) || !(outClip.frameRate > 0))
                    throw new InvalidDataException("Native companion clip duration/rate invalid.");
                Reset(); canvasRoot.SetActive(false);
            }
            catch { Dispose(); throw; }
        }
        AnimationClip StateClip(int state, out float speed)
        {
            controller.Play(state, 0, 0); graph.Evaluate(0);
            var info = controller.GetCurrentAnimatorStateInfo(0);
            if (info.shortNameHash != state) throw new InvalidDataException("Native companion Animator state did not resolve.");
            speed = info.speed * info.speedMultiplier;
            if (!(speed > 0) || float.IsInfinity(speed)) throw new NotSupportedException("Native companion needs forward-playing states.");
            var clips = controller.GetCurrentAnimatorClipInfo(0);
            if (clips.Length != 1 || clips[0].clip == null)
                throw new NotSupportedException("Native companion state is not a single clip.");
            return clips[0].clip;
        }
        public void Reset()
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnCompanionPlayer));
            sampled = -1; outStart = float.PositiveInfinity; nextBoundary = 0; NormalizedTime = 0;
            foreach (var p in particles) { p.System.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear); p.Active = false; }
        }
        public void Hide() { if (canvasRoot != null) canvasRoot.SetActive(false); }
        public void Sample(float elapsed, float exitStartedAt, Vector2 reference)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnCompanionPlayer));
            if (float.IsNaN(elapsed) || float.IsInfinity(elapsed) || elapsed < 0
                || float.IsNaN(exitStartedAt) || exitStartedAt < 0) throw new ArgumentOutOfRangeException(nameof(elapsed));
            // The parent Flash_Center is centered, identity TRS (native GachaMainView).
            // Its RectTransform units follow the same authored base screen as Flash.
            var rect = (RectTransform)canvasRoot.transform;
            bool resized = rect.sizeDelta != reference || rect.localScale.x != overlay.PixelsToWorld;
            rect.sizeDelta = reference; rect.localScale = Vector3.one * overlay.PixelsToWorld;
            rect.localPosition = Vector3.zero; rect.localRotation = Quaternion.identity;
            canvasRoot.SetActive(true); root.SetActive(true);
            if (elapsed < sampled || resized || exitStartedAt < outStart) Reset();
            outStart = exitStartedAt;
            if (sampled < 0) { Apply(0); sampled = 0; nextBoundary = NextBoundary(0); }
            // Sample at imported clip cadence so a single large tick observes authored
            // GameObject activation edges; render cadence cannot change particle birth times.
            while (sampled < elapsed)
            {
                float next = Math.Min(elapsed, nextBoundary);
                if (sampled < outStart && next >= outStart) next = outStart;
                if (next <= sampled) next = elapsed;
                AdvanceParticles(next - sampled);
                sampled = next; Apply(sampled);
                nextBoundary = NextBoundary(sampled);
            }
            // Even with an unchanged clock, a newly installed exit command at this
            // exact timestamp must switch the controller before the completion readback.
            Apply(sampled);
            BuildDraws();
        }
        float NextBoundary(float time)
        {
            var clip = time >= outStart ? outClip : inClip;
            float speed = time >= outStart ? outSpeed : inSpeed;
            float origin = time >= outStart ? outStart : 0;
            float local = (time - origin) * speed;
            if (local >= clip.length) return float.PositiveInfinity;
            int frame = Mathf.FloorToInt(local * clip.frameRate) + 1;
            float next = origin + frame / clip.frameRate / speed;
            // Floating-point rounding at a clip boundary must never skip the remaining keys.
            while (next <= time) next = origin + ++frame / clip.frameRate / speed;
            return Math.Min(next, origin + clip.length / speed);
        }
        void Apply(float time)
        {
            bool exiting = time >= outStart;
            var clip = exiting ? outClip : inClip;
            float local = exiting ? time - outStart : time;
            controller.Play(exiting ? outState : inState, 0, local * (exiting ? outSpeed : inSpeed) / clip.length);
            graph.Evaluate(0);
            // GachaFlashCharaComment.Update 0x3210510 reads AnimatorStateInfo.normalizedTime >= 1.
            NormalizedTime = controller.GetCurrentAnimatorStateInfo(0).normalizedTime;
            foreach (var p in particles)
            {
                bool active = p.System.gameObject.activeInHierarchy;
                if (active && !p.Active)
                {
                    p.System.Simulate(0, false, true, false);
                    p.System.Pause(false);
                }
                else if (!active && p.Active) p.System.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                p.Active = active;
            }
        }
        void AdvanceParticles(float delta)
        {
            foreach (var p in particles)
                if (p.Active) { p.System.Simulate(delta, false, false, false); p.System.Pause(false); }
        }
        void BuildDraws()
        {
            // Generate UI geometry via Unity's own Image (sprite, slicing, rect, alpha),
            // then suppress its default-camera draw. No surrogate quad or baked layout.
            foreach (var draw in graphics) draw.Graphic.canvasRenderer.cull = false;
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvasRoot.transform);
            foreach (var draw in graphics)
            {
                var graphic = draw.Graphic;
                if (graphic.isActiveAndEnabled)
                {
                    graphic.SetVerticesDirty(); graphic.Rebuild(CanvasUpdate.PreRender);
                    draw.Properties.SetTexture("_MainTex", graphic.mainTexture);
                    overlay.Add(draw.Capture.Mesh, graphic.materialForRendering, graphic.transform.localToWorldMatrix,
                        sortLayer, sortOrder, draw.Properties);
                }
                graphic.canvasRenderer.cull = true;
            }
            foreach (var p in particles)
            {
                if (!p.Active || p.System.particleCount == 0) continue;
                p.Renderer.BakeMesh(p.Mesh, overlay.ProjectionCamera,
                    ParticleSystemBakeMeshOptions.BakePosition | ParticleSystemBakeMeshOptions.BakeRotationAndScale);
                // Bake world TRS once; the draw is identity, regardless of particle simulation space.
                overlay.Add(p.Mesh, p.Renderer.sharedMaterial, Matrix4x4.identity,
                    p.Renderer.sortingLayerID, p.Renderer.sortingOrder);
            }
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; Hide();
            if (graph.IsValid()) graph.Destroy();
            foreach (var p in particles) AnBannerText.Destroy(p.Mesh);
            particles.Clear(); graphics.Clear(); AnBannerText.Destroy(canvasRoot);
        }
    }
}
