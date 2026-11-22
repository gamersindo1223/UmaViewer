using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimateToUnity
{
    // Serialization carrier only. Fields verified from all three pf_fl_gacha_chara_name bundles.
    // Original MonoScript assembly is Plugins; this folder compiles into that same assembly.
    public sealed class AnRootParameter : ScriptableObject
    {
        public string _id;
        public string _rootMotionID;
        public string _layerName;
        public string _sortLayerName;
        public int _sortOffset;
        public int _stencilRefOffset;
        public int _stencilCompareFunc;
        public float _depthOffset;
        public float _scaleOffset;
        public float _scaleValue;
        public bool _drawTextLater;
        public float _baseFrameRate;
        public float _baseNullSize;
        public int _screenCastType;
        public float _baseCameraSize;
        public bool _fitScreen;
        public Vector2 _baseScreenSize;
        public Vector2 _baseScreenFixSize;
        public Vector2 _screenReferenceSize;
        public bool _useCustomMesh;
        public float _colliderThickness;
        public List<AnRootLocalizeParameter> _localizeParameterList;
        public AnMotionParameterGroup _motionParameterGroup;
    }
}
