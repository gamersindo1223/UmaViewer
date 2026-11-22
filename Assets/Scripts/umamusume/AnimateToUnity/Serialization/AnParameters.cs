using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimateToUnity
{
    // Original serialized fields, not runtime caches. Integer enums retain native ordinals.
    // Source: UnityPy type trees pf_fl_gacha_chara_name00_00/01_00/02_00;
    // WindowsApp/dump_windows.cs An*Parameter declarations (763380-764179).
    [Serializable]
    public sealed class AnCustomMeshInfoParameter
    {
        public string _textureName;
        public int _primitiveMeshType;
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
        public float _marginButtom;
        public float _marginRight;
        public float _marginLeft;
    }

    [Serializable]
    public sealed class AnMeshInfoParameterGroup
    {
        public string _textureSetName;
        public Vector2 _textureSetSize;
        public Texture _textureSetColor;
        public Texture _textureSetAlpha;
        public int _textureSetColorFormat;
        public int _textureSetAlphaFormat;
        public int _textureCombinationType;
        public List<AnMeshInfoParameter> _meshInfoParameterList;
    }

    [Serializable]
    public sealed class AnMeshInfoParameter
    {
        public string _textureName;
        public string _fixTextureName;
        public Vector2 _size;
        public Vector2 _offset;
        public Vector2 _uvSize;
        public Vector2 _uvOffset;
        public bool _rotated;
        public int _meshType;
        public Vector4 _sliceRange;
    }

    [Serializable]
    public sealed class AnMeshParameterGroup
    {
        public List<AnMeshParameter> _meshParameterList;
    }

    [Serializable]
    public sealed class AnRootLocalizeParameter
    {
        public string _localizeTarget;
        public List<string> _fontNameFromCommonList;
    }

    [Serializable]
    public sealed class AnMotionParameterGroup
    {
        public List<AnMotionParameter> _motionParameterList;
    }

    [Serializable]
    public sealed class AnMotionParameter
    {
        public string _id;
        public string _name;
        public AnLabelParameter[] _labelParamList;
        public List<AnObjectParameter> _objectParamList;
        public List<AnPlaneParameter> _planeParamList;
        public List<AnTextParameter> _textParamList;
    }

    [Serializable]
    public sealed class AnLabelParameter
    {
        public string _name;
        public Vector2 _timeRange;
        public string _nextLabel;
        public AnObjectControlInfoParameter[] _objectControlInfoParamList;
    }

    [Serializable]
    public sealed class AnObjectControlInfoParameter
    {
        public string _targetName;
        public float _startTime;
        public string _targetLabel;
        public float _targetTime;
        public bool _targetIsStop;
    }

    [Serializable]
    public sealed class AnObjectParameter : AnObjectParameterBase
    {
        public string _childMotionID;
        public int _motionResetModeType;
    }

    [Serializable]
    public sealed class AnKeyParameter
    {
        public List<Vector2> _keyList;
    }

    [Serializable]
    public sealed class AnCollisionParameter
    {
        public int _collisionType;
        public Vector3 _offset;
        public float _scale;
        public bool _through;
    }

    [Serializable]
    public sealed class AnUIParameter
    {
        public int _uiType;
        public List<string> _parameterKeyList;
        public List<string> _parameterValueList;
    }

    [Serializable]
    public sealed class AnPlaneParameter : AnObjectParameterBase
    {
        public List<string> _textureNameList;
        public bool _fullNineSlice;
        public List<Color> _vertexColorList;
        public List<Vector2> _uvColorList;
        public List<Vector2> _uvAlphaList;
        public AnKeyParameter _textureKeyParam;
    }

    [Serializable]
    public sealed class AnTextParameter : AnObjectParameterBase
    {
        public int _textMeshType;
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
    }

    [Serializable]
    public class AnObjectParameterBase
    {
        public string _objectName;
        public int _objectIndex;
        public int _objectType;
        public int _blendModeType;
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
        public int _placeAnchorType;
        public int _placeAnchorAttachType;
        public int _placeAnchorScaleType;
        public string _layerName;
        public string _sortLayerName;
        public int _sortOffset;
        public float _depthOffset;
        public int _stencilRef;
        public int _stencilCompareFunc;
        public int _timeModeType;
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
        public int _collisionType;
        public AnCollisionParameter[] _collisionParamList;
        public List<int> _flagKeyList;
        public List<string> _flagValueList;
        public AnUIParameter _uiParameter;
    }
}
