using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Native TearController static tearmesh lifetime and SetParamMaterial mask cache.
    // All materials are the already-prepared model leases; this owner borrows them.
    public sealed class LiveNativeTearSurface : IDisposable
    {
        sealed class MaskState
        {
            public Material Material;
            public readonly Dictionary<string, float> Original = new Dictionary<string, float>();
            public readonly Dictionary<string, float> Written = new Dictionary<string, float>();
        }
        readonly Renderer[] renderers;
        readonly Material[] materials;
        readonly bool[] originalActive;
        readonly Func<bool> ownerAlive;
        readonly List<MaskState> masks = new List<MaskState>();
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        bool active, usingTear, update = true, fading, componentVisible = true, disposed, locatorUsing;
        float target = 1f, previous, alpha, fadeTime, animationRatio;
        public bool VisibleFade { get; set; } = true; // TearController ctor0x50BC242.
        public bool CharacterFade { get; set; }
        public bool IsUsingTear => usingTear;
        public float Alpha { get => alpha; set => alpha = value; }
        public int RenderQueue { get; private set; }

        public LiveNativeTearSurface(GameObject left, GameObject right, Texture commonTexture,
            Func<Renderer, Material> borrow, Func<bool> ownerAlive)
        {
            if (left == null || right == null || commonTexture == null || borrow == null || ownerAlive == null)
                throw new ArgumentNullException("Native static tear pair/texture/owner is required.");
            this.ownerAlive = ownerAlive;
            renderers = new[] { left.GetComponent<Renderer>(), right.GetComponent<Renderer>() };
            materials = new Material[2]; originalActive = new bool[2];
            for (int i = 0; i < 2; i++)
            {
                if (renderers[i] == null) throw new InvalidOperationException("Native tearmesh renderer is missing.");
                materials[i] = borrow(renderers[i]);
                if (materials[i] == null || renderers[i].sharedMaterial != materials[i]) throw new InvalidOperationException("Native static tear needs a prepared material.");
                originalActive[i] = renderers[i].gameObject.activeSelf;
                // ResourcePath.CharaCommonTearTexutre (October literal) is exact indexed data.
                materials[i].SetTexture("_MainTex", commonTexture);
                var mask = new MaskState { Material = materials[i] };
                foreach (string property in new[] { "_StencilMask", "_Stencil", "_StencilComp", "_StencilOp" })
                    if (materials[i].HasProperty(property)) mask.Original[property] = materials[i].GetFloat(property);
                masks.Add(mask);
            }
            // Initialize0x50BAD35 selects the left material when present; no invented queue.
            RenderQueue = materials[0].renderQueue;
            OnVisible(false);
        }
        bool Alive()
        {
            if (disposed || !ownerAlive()) return false;
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] == null || materials[i] == null || renderers[i].sharedMaterial != materials[i])
                    throw new InvalidOperationException("Native static tear material lease changed.");
            return true;
        }
        static bool EqualLight(float a, float b) => a >= b - .000001f && a <= b + .000001f; //0x1FFC4F0.
        void Fade(bool fadeIn)
        {
            float end = fadeIn ? 1f : 0f, start = fadeIn ? 0f : 1f;
            if (fading && EqualLight(target, end) && EqualLight(previous, start)) return;
            target = end; previous = start; alpha = 0f; fadeTime = 0f; animationRatio = 0f; fading = true;
        }
        void OnVisible(bool value)
        {
            active = true;
            if (value) update = true;
            if (!fading) alpha = value ? 1f : 0f;
            foreach (var renderer in renderers) renderer.gameObject.SetActive(value);
        }
        public void SetUsing(bool value)
        {
            if (!Alive()) return;
            // set_IsUsingTear0x50BC270 deliberately leaves usingTear=true during fade-out.
            if (!VisibleFade)
            {
                usingTear = value && componentVisible;
                OnVisible(usingTear);
                usingTear = value;
                return;
            }
            if (value == usingTear) return;
            if (value) { usingTear = componentVisible; OnVisible(usingTear); }
            Fade(value);
            if (value) usingTear = true;
        }
        public void SetComponentVisible(bool value)
        {
            componentVisible = value;
            if (usingTear && Alive()) OnVisible(value);
        }
        public void BindLocator(float positionX)
        {
            // TearControllerLocator0x50B9A16 uses Cheek_Ctrl.localPosition.x * -100.
            float value = positionX * -100f;
            bool visible = value > .0001f;
            if (locatorUsing != visible) { locatorUsing = visible; SetUsing(visible); }
            if (visible) alpha = value;
        }
        public void Advance(float modelDeltaTime, float componentTimeScale, float engineTimeScale, float characterAlpha)
        {
            if (!Alive() || !active) return;
            if (update)
            {
                if (fading)
                {
                    // Native computes alpha from the OLD time, then adds this model delta.
                    float ratio = Mathf.Clamp01(fadeTime / .2f);
                    fadeTime += modelDeltaTime;
                    alpha = previous + (target - previous) * ratio;
                    if (target <= 0f ? alpha <= 0f : alpha >= 1f) fading = false;
                    if (!fading && target < 1f)
                    {
                        active = usingTear = update = fading = false;
                        foreach (var renderer in renderers) renderer.gameObject.SetActive(false);
                    }
                }
                animationRatio += engineTimeScale * .2f * componentTimeScale; //0x50BC120; not delta-time scaled.
                if (animationRatio > 1f) animationRatio = 0f;
            }
            Sample(characterAlpha);
        }
        public void Sample(float characterAlpha)
        {
            if (!Alive() || !active) return;
            float result = CharacterFade ? alpha * characterAlpha : alpha;
            foreach (var renderer in renderers)
            {
                renderer.GetPropertyBlock(block);
                // Native _tearOffset starts zero and only w is changed by ordinary update.
                block.SetVector("_TexScrollParam", new Vector4(0f, 0f, 0f, result));
                renderer.SetPropertyBlock(block);
            }
        }
        public void SetRenderQueue(int value)
        {
            if (!Alive()) return;
            RenderQueue = value;
            foreach (var material in materials) material.renderQueue = value;
        }
        public void SetupDrawInMask(int? stencil, CompareFunction? comparison, StencilOp? operation)
        {
            if (!Alive()) return;
            foreach (var state in masks)
            {
                void Set(string property, float value)
                { if (state.Original.ContainsKey(property)) { state.Material.SetFloat(property, value); state.Written[property] = value; } }
                if (stencil.HasValue) Set(state.Original.ContainsKey("_StencilMask") ? "_StencilMask" : "_Stencil", stencil.Value);
                if (comparison.HasValue) Set("_StencilComp", (int)comparison.Value);
                if (operation.HasValue) Set("_StencilOp", (int)operation.Value);
            }
        }
        public void ResetDrawInMask(string property = null)
        {
            foreach (var state in masks)
                foreach (var pair in state.Original)
                    if (state.Material != null && (property == null || property == pair.Key))
                    { state.Material.SetFloat(pair.Key, pair.Value); state.Written.Remove(pair.Key); }
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            foreach (var state in masks)
                foreach (var pair in state.Written)
                    if (state.Material != null && state.Material.GetFloat(pair.Key) == pair.Value)
                        state.Material.SetFloat(pair.Key, state.Original[pair.Key]);
            // Root lifetime owns the meshes. Never destroy a borrowed material/texture.
            masks.Clear();
        }
    }
}
