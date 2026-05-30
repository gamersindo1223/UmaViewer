using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    // A live-stage prop instance (mic, fan, flag, ...). Port of Gallop.Live.Props
    // (decoded/Props/Props.cs) adapted to UmaViewer. Created by PropsManager and
    // driven per-frame from the LiveTimeline. Purely additive: it parents itself
    // under a character bone and never modifies the character rig/animator.
    public class LiveProp : MonoBehaviour
    {
        private const string ATTACH_NODE_PREFIX = "prop_attach_";

        private PropGroup _group;
        private bool _isToonProp;
        private bool _isInitialized;
        private bool _isVisible;
        private int _currentLayer;

        private UmaContainerCharacter _chara;
        private Renderer[] _renderers;
        private Material[][] _materials;                 // instanced, per renderer
        private readonly Dictionary<int, Transform> _transformDic = new Dictionary<int, Transform>();
        private readonly Dictionary<string, Transform> _attachNodeDic = new Dictionary<string, Transform>();

        // attach state
        private int _attachNowHash;
        private Transform _attachParent;

        // animation
        private Animation _animation;
        private string _currentAnimationName;

        public PropGroup Group => _group;
        public bool IsVisible => _isVisible;
        public bool IsInitialized => _isInitialized;

        // Mirrors Props.Initialize: cache transforms/renderers/materials, collect the
        // prop's own attach nodes, then start hidden.
        public bool Initialize(UmaContainerCharacter chara, PropGroup group, bool isToonProp)
        {
            _chara = chara;
            _group = group;
            _isToonProp = isToonProp;

            _transformDic.Clear();
            _attachNodeDic.Clear();
            var transforms = GetComponentsInChildren<Transform>(true);
            foreach (var t in transforms)
            {
                int hash = Animator.StringToHash(t.gameObject.name);
                if (!_transformDic.ContainsKey(hash)) _transformDic[hash] = t;
                // a prop may carry its own attach nodes (e.g. prop_attach_00, Mic_Attach_00)
                if (!_attachNodeDic.ContainsKey(t.gameObject.name)) _attachNodeDic[t.gameObject.name] = t;
            }

            _currentLayer = gameObject.layer;
            _renderers = GetComponentsInChildren<Renderer>(true);
            if (_renderers == null || _renderers.Length == 0) { _isInitialized = false; return false; }
            _materials = new Material[_renderers.Length][];
            for (int i = 0; i < _renderers.Length; i++)
                _materials[i] = _renderers[i].materials; // instanced copies so each prop tints independently

            _animation = GetComponentInChildren<Animation>(true);

            _isInitialized = true;
            SetVisible(false);
            return true;
        }

        // ----------------------------------------------------------------- //
        //  Visibility / layer
        // ----------------------------------------------------------------- //
        public void SetVisible(bool value)
        {
            _isVisible = value;
            if (_renderers == null) return;
            foreach (var r in _renderers)
                if (r != null) r.enabled = value;
        }

        public void SetLayer(int layer)
        {
            _currentLayer = layer;
            if (_renderers == null) return;
            foreach (var r in _renderers)
                if (r != null && r.gameObject != null) r.gameObject.layer = layer;
        }

        // ----------------------------------------------------------------- //
        //  Attach (mount the prop onto a character bone)
        // ----------------------------------------------------------------- //
        // Resolves the joint to attach to: a character bone if it exists, else the
        // prop's own attach node (e.g. Mic_Attach_00), then re-parents + offsets.
        public void ChangeAttach(string attachJointName, string copyPositionJointName,
            Vector3 offsetPosition, Quaternion offsetRotation, Vector3 offsetScale, bool isLinkAttachBone)
        {
            if (!_isInitialized || string.IsNullOrEmpty(attachJointName)) return;

            int hash = Animator.StringToHash(attachJointName);
            Transform target = ResolveAttachTarget(attachJointName);
            if (target == null) return;

            if (_attachNowHash != hash || transform.parent != target)
            {
                transform.SetParent(target, false);
                _attachParent = target;
                _attachNowHash = hash;
            }
            transform.localPosition = offsetPosition;
            transform.localRotation = offsetRotation;
            transform.localScale = (offsetScale == Vector3.zero) ? Vector3.one : offsetScale;
        }

        // Initial attach using the prop's configured joint names (from PropsDataGroup).
        public void StartAttach(string[] attachJointNames)
        {
            if (!_isInitialized || attachJointNames == null) return;
            foreach (var name in attachJointNames)
            {
                var t = ResolveAttachTarget(name);
                if (t != null)
                {
                    transform.SetParent(t, false);
                    transform.localPosition = Vector3.zero;
                    transform.localRotation = Quaternion.identity;
                    _attachParent = t;
                    _attachNowHash = Animator.StringToHash(name);
                    return;
                }
            }
        }

        private Transform ResolveAttachTarget(string jointName)
        {
            if (string.IsNullOrEmpty(jointName)) return null;
            // 1) a real bone on the character
            if (_chara != null)
            {
                var bone = _chara.FindBoneByName(jointName);
                if (bone != null) return bone;
            }
            // 2) the prop's own attach node (e.g. Mic_Attach_00 lives on the prop)
            if (_attachNodeDic.TryGetValue(jointName, out var node) && node != null)
                return node;
            return null;
        }

        // ----------------------------------------------------------------- //
        //  Per-frame render state + material driving
        // ----------------------------------------------------------------- //
        public void ChangeRenderState(bool renderEnable, bool isVisibleAttachedCharaLinked,
            bool autoSwitchLayerOnMirrorRendering, bool isCastShadow, in PropMaterialValueSet v, float deltaTime)
        {
            if (!_isInitialized) return;

            if (isVisibleAttachedCharaLinked && _chara != null)
                renderEnable = _chara.LiveVisible;

            if (renderEnable != _isVisible) SetVisible(renderEnable);

            if (_renderers != null)
            {
                var mode = isCastShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
                foreach (var r in _renderers)
                    if (r != null) r.shadowCastingMode = mode;
            }

            if (!_isVisible) return;

            SetColor(v.Color);
            SetToonValue(v.ToonDarkColor, v.ToonBrightColor);
            if (v.IsUpdateToonOutline) SetToonOutlineValue(v.OutlineWidth, v.OutlineColor);
            SetEmissiveColor(v.EmissiveColor);
            if (v.UseDirectionalLight) SetGlobalLightRotation(true, v.DirectionalLightRotation);
        }

        private void SetColor(Color color)
        {
            if (_materials == null) return;
            int id = (_group == PropGroup.Toon) ? PropShaderProps.CharaColor : PropShaderProps.AmbientColor;
            SetMaterialColor(id, color);
        }

        private void SetToonValue(Color dark, Color bright)
        {
            SetMaterialColor(PropShaderProps.ToonDarkColor, dark);
            SetMaterialColor(PropShaderProps.ToonBrightColor, bright);
        }

        private void SetToonOutlineValue(float width, Color color)
        {
            SetMaterialFloat(PropShaderProps.OutlineWidth, width);
            SetMaterialColor(PropShaderProps.OutlineColor, color);
        }

        private void SetEmissiveColor(Color color) => SetMaterialColor(PropShaderProps.EmissiveColor, color);

        private void SetGlobalLightRotation(bool useDirectional, Quaternion rotation)
        {
            if (_materials == null) return;
            Vector3 dir = -(rotation * Vector3.forward).normalized;
            SetMaterialFloat(PropShaderProps.UseOriginalDirectionalLight, useDirectional ? 1f : 0f);
            SetMaterialVector(PropShaderProps.OriginalDirectionalLightDir, dir);
        }

        private void SetMaterialColor(int id, Color c)
        {
            if (_materials == null) return;
            foreach (var mats in _materials)
                if (mats != null)
                    foreach (var m in mats)
                        if (m != null && m.HasProperty(id)) m.SetColor(id, c);
        }

        private void SetMaterialFloat(int id, float f)
        {
            if (_materials == null) return;
            foreach (var mats in _materials)
                if (mats != null)
                    foreach (var m in mats)
                        if (m != null && m.HasProperty(id)) m.SetFloat(id, f);
        }

        private void SetMaterialVector(int id, Vector3 v)
        {
            if (_materials == null) return;
            foreach (var mats in _materials)
                if (mats != null)
                    foreach (var m in mats)
                        if (m != null && m.HasProperty(id)) m.SetVector(id, v);
        }

        // ----------------------------------------------------------------- //
        //  Animation (Phase 4)
        // ----------------------------------------------------------------- //
        public void UpdateAnimation(AnimationClip clip, string clipName, float time)
        {
            // Filled in Phase 4 (AnimationClip scrubbing).
        }

        public void StopAnimation(int clipFrame, bool isApplyReserveWarming)
        {
            // Filled in Phase 4.
        }

        public void AlterLateUpdate()
        {
            // Phase 4: CySpring simulate/apply hook.
        }
    }
}
