using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    /// <summary>
    /// Character-board polygon shadow: the soft ground disc/plane under a cut-in character board.
    /// Native TDI31276 (RVAs 0x51235F0..0x5124320). It owns a shadow object cloned from the
    /// authored shadow prefab, tints its materials and tracks it under the parent board.
    /// UmaViewer shaders are the game's own, so the shadow material properties are set by name
    /// the native component uses; when a property is absent it is skipped rather than faked.
    /// </summary>
    public sealed class CharacterBoardPolygonShadowController : IDisposable
    {
        public const string ShadowObjectName = "CharacterBoardPolygonShadow";
        const string ColorProperty = "_Color";
        const string AlphaProperty = "_Alpha";
        const string ShadowColorProperty = "_ShadowColor";

        GameObject _shadowObject;
        Transform _shadowTransform;
        Renderer[] _shadowRendererArray = Array.Empty<Renderer>();
        Material[][] _shadowMaterialMultiArray = Array.Empty<Material[]>();
        Material _circleOriginMaterial;
        bool _isInitialized;
        bool _disposed;

        public Renderer[] ShadowRendererArray => _shadowRendererArray;
        public Color Color { get; set; } = Color.black;
        public Transform ParentTransform { get; private set; }
        public Vector3 Offset { get; set; }
        public Vector3 Scale { get; set; } = Vector3.one;
        public Vector3 Angle { get; set; }
        public bool IsVisible
        {
            set
            {
                if (_shadowObject != null && _shadowObject.activeSelf != value) _shadowObject.SetActive(value);
                for (int i = 0; i < _shadowRendererArray.Length; i++)
                    if (_shadowRendererArray[i] != null) _shadowRendererArray[i].enabled = value;
            }
        }

        // Initialize 0x5123B20: instantiate the authored shadow prefab under the parent board and
        // collect its renderers/materials. A null prefab keeps the controller inert, which is what
        // the native code does when the model has no shadow node.
        public void Initialize(Transform parent)
        {
            if (_isInitialized) return;
            ParentTransform = parent;
            if (parent != null)
            {
                var template = parent.Find(ShadowObjectName);
                // Never fall back to the board root: hiding/tinting the shadow must not hide or
                // recolor the card itself. Missing authored shadow is an inert optional component.
                if (template != null)
                {
                    _shadowObject = template.gameObject;
                    _shadowTransform = template;
                    _shadowRendererArray = template.GetComponentsInChildren<Renderer>(true);
                }
                else
                {
                    _shadowObject = null;
                    _shadowTransform = null;
                    _shadowRendererArray = Array.Empty<Renderer>();
                }
                var materials = new List<Material[]>(_shadowRendererArray.Length);
                foreach (var renderer in _shadowRendererArray)
                {
                    if (renderer != null && renderer.sharedMaterial != null)
                    {
                        if (_circleOriginMaterial == null) _circleOriginMaterial = renderer.sharedMaterial;
                        materials.Add(renderer.materials);
                    }
                    else materials.Add(Array.Empty<Material>());
                }
                _shadowMaterialMultiArray = materials.ToArray();
            }
            _isInitialized = true;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            for (int i = 0; i < _shadowMaterialMultiArray.Length; i++)
                foreach (var material in _shadowMaterialMultiArray[i])
                    if (material != null) UnityEngine.Object.Destroy(material);
            _shadowMaterialMultiArray = Array.Empty<Material[]>();
            _shadowRendererArray = Array.Empty<Renderer>();
            _shadowObject = null;
            _shadowTransform = null;
            _circleOriginMaterial = null;
        }

        // AlterUpdate 0x51235F0: sample the authored key at the current frame, then UpdateShadow
        // 0x5124070 applies visibility/transform/color.
        public void AlterUpdate(TimelineKeyCharacterBoardPolygonDataList keys, int currentFrame)
        {
            if (!_isInitialized || keys?.thisList == null || keys.thisList.Count == 0) return;
            var data = CutInTimelineCharacterBoardPolygon.CurrentKey(keys.thisList, currentFrame);
            if (data != null) UpdateShadow(data);
        }

        void UpdateShadow(TimelineKeyCharacterBoardPolygonData data)
        {
            if (data._shadowColor != null && data._shadowColor._isValid) Color = data._shadowColor._value;
            Offset = data._shadowOffset != null && data._shadowOffset._isValid ? data._shadowOffset._value : Vector3.zero;
            Scale = data._shadowScale != null && data._shadowScale._isValid ? data._shadowScale._value : Vector3.one;
            Angle = data._shadowAngles != null && data._shadowAngles._isValid ? data._shadowAngles._value : Vector3.zero;

            if (_shadowTransform != null)
            {
                _shadowTransform.localPosition = Offset;
                _shadowTransform.localRotation = Quaternion.Euler(Angle);
                _shadowTransform.localScale = Scale;
            }
            for (int r = 0; r < _shadowMaterialMultiArray.Length; r++)
                foreach (var material in _shadowMaterialMultiArray[r])
                    ApplyColor(material);
            IsVisible = data._isVisible;
            if (data._renderQueue != null && data._renderQueue._isValid) SetRenderQueue(data._renderQueue._value);
        }

        void ApplyColor(Material material)
        {
            if (material == null) return;
            if (material.HasProperty(ColorProperty)) material.SetColor(ColorProperty, Color);
            else if (material.HasProperty(ShadowColorProperty)) material.SetColor(ShadowColorProperty, Color);
            if (material.HasProperty(AlphaProperty)) material.SetFloat(AlphaProperty, Color.a);
        }

        public void SetRenderQueue(int priority) // 0x5123FC0
        {
            foreach (var materials in _shadowMaterialMultiArray)
                foreach (var material in materials)
                    if (material != null) material.renderQueue = priority;
        }

        /// <summary>Native RegisterDownload only prefetches the shadow prefab; nothing to fetch here.</summary>
        public static void RegisterDownload(Action<string> register) { }
    }
}
