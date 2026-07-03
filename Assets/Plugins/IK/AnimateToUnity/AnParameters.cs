// AnimateToUnity (An2U) serialized PARAMETER classes — faithful port from dump_windows.cs (TypeDefIndex 42737..42755).
// These are the typetree-bound data carried by a flash prefab (pf_fl_*): AnRoot._parameter -> AnRootParameter ->
// _motionParameterGroup -> AnMotionParameter[] -> per-object AnObjectParameter/AnPlaneParameter/AnTextParameter.
// Binding rule (same as the CutIn port): NAMESPACE + class name + field NAME/ORDER/TYPE must match the dump verbatim.
//   * System.Collections.Hashtable fields are runtime caches -> [NonSerialized] (Unity can't serialize them).
//   * Back-reference fields (the child->parent pointers) -> [NonSerialized] (avoid circular typetree recursion; rewired at runtime).
//   * UnityEngine.Texture/Mesh/GameObject fields serialize as PPtr asset references.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AnimateToUnity
{
    // base ScriptableObject (TypeDefIndex 42665-ish) — _id serializes FIRST in derived typetrees
    public class AnScriptableObject : ScriptableObject
    {
        public string _id;
    }

    // ---- keyframe channel: List<Vector2> where each Vector2 = (time, value) ----
    [Serializable]
    public class AnKeyParameter
    {
        public List<Vector2> _keyList;
        public int _keyCount;
    }

    [Serializable]
    public class AnObjectControlInfoParameter
    {
        public string _targetName;
        public float _startTime;
        public string _targetLabel;
        public float _targetTime;
        public bool _targetIsStop;
        public AnObjectControlInfoTypes _objectControlInfoType;
    }

    [Serializable]
    public class AnLabelParameter
    {
        public string _name;
        public Vector2 _timeRange;
        public string _nextLabel;
        public AnObjectControlInfoParameter[] _objectControlInfoParamList;
        public int _Index;
        public int _nextIndex;
        [NonSerialized] public Hashtable _actionStartTable;
        [NonSerialized] public Hashtable _actionLoopTable;
        [NonSerialized] public Hashtable _actionEndTable;
        [NonSerialized] public Hashtable _flActionStartTable;
        [NonSerialized] public Hashtable _flActionLoopTable;
        [NonSerialized] public Hashtable _flActionEndTable;
    }

    [Serializable]
    public class AnCollisionParameter
    {
        public AnCollisionTypes _collisionType;
        public Vector3 _offset;
        public float _scale;
        public bool _through;
    }

    [Serializable]
    public class AnUIParameter
    {
        public AnUITypes _uiType;
        public List<string> _parameterKeyList;
        public List<string> _parameterValueList;
        [NonSerialized] public Hashtable _parameterTable;
    }

    // ---- base of AnObjectParameter / AnPlaneParameter / AnTextParameter ----
    [Serializable]
    public class AnObjectParameterBase
    {
        public string _objectName;
        public int _objectIndex;
        public AnObjectTypes _objectType;
        public AnBlendModeTypes _blendModeType;
        public Vector2 _timeRange;
        public Vector2 _size;
        public Vector3 _position;
        public Vector3 _positionOffset;
        public Vector3 _rotate;
        public Vector3 _scale;
        public Vector2 _shear;
        public Color _color;
        public Color _colorOffset;
        public bool _isStabilizeRotation;
        public AnPlaceAnchorTypes _placeAnchorType;
        public AnPlaceAnchorAttachTypes _placeAnchorAttachType;
        public AnPlaceAnchorScaleTypes _placeAnchorScaleType;
        public string _layerName;
        public string _sortLayerName;
        public int _sortOffset;
        public float _depthOffset;
        public int _stencilRef;
        public AnStencilCompareFuncTypes _stencilCompareFunc;
        public AnTimeModeTypes _timeModeType;
        public Vector2 _blurValue;
        public int _blurQuality;
        public int _blurPrecision;
        public List<AnKeyParameter> _positionKeyParamList;
        public List<AnKeyParameter> _positionOffsetKeyParamList;
        public List<AnKeyParameter> _rotateKeyParamList;
        public List<AnKeyParameter> _scaleKeyParamList;
        public List<AnKeyParameter> _shearKeyParamList;
        public List<AnKeyParameter> _colorKeyParamList;
        public List<AnKeyParameter> _colorOffsetKeyParamList;
        public List<AnKeyParameter> _blurKeyParamList;
        public AnCollisionTypes _collisionType;
        public AnCollisionParameter[] _collisionParamList;
        public List<int> _flagKeyList;
        public List<string> _flagValueList;
        public AnUIParameter _uiParameter;
        public string _gameObjectName;
        public GameObject _targetGameObject;
        public GameObject _offsetGameObject;
        public GameObject _attachGameObject;
        public AnTransformAnimationFlags _transformAnimationFlag;
        public AnColorAnimationFlags _colorAnimationFlag;
        public AnBlurAnimationFlags _blurAnimationFlag;
        [NonSerialized] public Hashtable _flagTable;
    }

    [Serializable]
    public class AnObjectParameter : AnObjectParameterBase
    {
        public string _childMotionID;
        public ResetModeTypes _motionResetModeType;
    }

    [Serializable]
    public class AnPlaneParameter : AnObjectParameterBase
    {
        public List<string> _textureNameList;
        public bool _fullNineSlice;
        public List<Color> _vertexColorList;
        public List<Vector2> _uvColorList;
        public List<Vector2> _uvAlphaList;
        public AnKeyParameter _textureKeyParam;
    }

    [Serializable]
    public class AnTextParameter : AnObjectParameterBase
    {
        public AnTextMeshTypes _textMeshType;
        public string _text;
        public string _fontName;
        public int _fontSize;
        public float _lineSpace;
        public TextAnchor _anchor;
        public FontStyle _fontStyle;
        public TextAlignment _alignment;
        public bool _useWrap;
        public bool _useFit;
        public Color32 _textColor;
        public Color32 _shadowColor;
        public float _shadowOffset;
        public float _shadowAngle;
        public Color32 _outlineColor;
        public int _outlineQuality;
        public float _outlineOffset;
        public string _gradationStartObjectName;
        public string _gradationEndObjectName;
        public int _fixOutlineQuality;
        public float _fontUpperAnchorOffset;
        public float _fontMiddleAnchorOffset;
        public float _fontLowerAnchorOffset;
        public float _fontLeftAlignOffset;
        public float _fontCenterAlignOffset;
        public float _fontRightAlignOffset;
        public float _fontLinespaceOffset;
        public int _fontSizeOffset;
        public Vector2 _fontIconOffset;
        public float _fontIconSizeOffset;
        public bool _useCommonFont;
    }

    [Serializable]
    public class AnMotionParameter
    {
        public string _id;
        public string _name;
        public AnLabelParameter[] _labelParamList;
        public List<AnObjectParameter> _objectParamList;
        public List<AnPlaneParameter> _planeParamList;
        public List<AnTextParameter> _textParamList;
        public List<AnObjectParameterBase> _objcectParamBaseList; // (sic) matches the dump's typo
        [NonSerialized] public Hashtable _labelIndexTable;
    }

    [Serializable]
    public class AnMotionParameterGroup
    {
        public List<AnMotionParameter> _motionParameterList;
        [NonSerialized] public Hashtable _motionParameterTable;
    }

    [Serializable]
    public class AnRootLocalizeParameter
    {
        public string _localizeTarget;
        public List<string> _fontNameFromCommonList;
    }

    // ---- root deserialized data (ScriptableObject asset referenced by AnRoot._parameter) ----
    public class AnRootParameter : AnScriptableObject
    {
        public string _rootMotionID;
        public string _layerName;
        public string _sortLayerName;
        public int _sortOffset;
        public int _stencilRefOffset;
        public AnStencilCompareFuncTypes _stencilCompareFunc;
        public float _depthOffset;
        public float _scaleOffset;
        public float _scaleValue;
        public bool _drawTextLater;
        public float _baseFrameRate;
        public float _baseNullSize;
        public AnScreenCastTypes _screenCastType;
        public float _baseCameraSize;
        public bool _fitScreen;
        public Vector2 _baseScreenSize;
        public Vector2 _baseScreenFixSize;
        public Vector2 _screenReferenceSize;
        public bool _useCustomMesh;
        public float _colliderThickness;
        public List<AnRootLocalizeParameter> _localizeParameterList;
        public AnMotionParameterGroup _motionParameterGroup;
        public int _layerIndex;
        public float _oneFrameTime;
        public Vector2 _baseScreenUsingSize;
        [NonSerialized] public Hashtable _fontNameFromCommonTable;
    }

    // ---- mesh atlas data (separate ScriptableObject asset) ----
    [Serializable]
    public class AnMeshInfoParameter
    {
        [NonSerialized] public AnMeshInfoParameterGroup _meshInfoParameterGroup; // back-ref
        public string _textureName;
        public string _fixTextureName;
        public Vector2 _size;
        public Vector2 _offset;
        public Vector2 _uvSize;
        public Vector2 _uvOffset;
        public bool _rotated;
        public AnMeshTypes _meshType;
        public Vector4 _sliceRange;
        public Mesh _baseMesh;
        public Vector3[] _baseMeshVertices;
        public Mesh _baseCustomMesh;
        public Vector3[] _baseCustomMeshVertices;
    }

    [Serializable]
    public class AnMeshInfoParameterGroup
    {
        [NonSerialized] public AnMeshParameter _meshParameter; // back-ref
        public string _textureSetName;
        public Vector2 _textureSetSize;
        public Texture _textureSetColor;
        public Texture _textureSetAlpha;
        public AnColorTextureFormatTypes _textureSetColorFormat;
        public AnAlphaTextureFormatTypes _textureSetAlphaFormat;
        public AnTextureCombinationTypes _textureCombinationType;
        public List<AnMeshInfoParameter> _meshInfoParameterList;
        [NonSerialized] public Hashtable _meshInfoParameterTable;
        [NonSerialized] public Hashtable _materialTable;
        public bool _isWriteAlphaChannel;
    }

    [Serializable]
    public class AnCustomMeshInfoParameter
    {
        [NonSerialized] public AnMeshParameter _meshParameter; // back-ref
        public string _textureName;
        public AnPrimitiveMeshTypes _primitiveMeshType;
        public Mesh _customMesh;
        public Texture _textureColor;
        public Texture _textureAlpha;
        public Vector3 _positionOffset;
        public Vector3 _rotateOffset;
        public Vector3 _scaleOffset;
        public Vector2 _uvPositionOffset;
        public Vector2 _uvScaleOffset;
        public bool _cullingOn;
        public bool _invertNormal;
        public bool _keepMeshSize;
        public bool _keepMeshAspect;
        public float _marginTop;
        public float _marginButtom; // (sic) matches the dump's spelling
        public float _marginRight;
        public float _marginLeft;
    }

    public class AnMeshParameter : AnScriptableObject
    {
        public List<AnCustomMeshInfoParameter> _customMeshInfoParameterList;
        public List<AnMeshInfoParameterGroup> _meshParameterGroupList;
        [NonSerialized] public Hashtable _customMeshInfoParameterTable;
        public bool _initialized;
        public List<int> _rootInstanceTable;
    }

    // ---- runtime aggregator (NOT a serialized bundle field; built at runtime from AnMeshParameter assets) ----
    [Serializable]
    public class AnMeshParameterGroup
    {
        public List<AnMeshParameter> _meshParameterList;
        [NonSerialized] public List<Mesh> _notSharedMeshList;
        [NonSerialized] public Hashtable _notSharedMaterialTable;
    }
}
