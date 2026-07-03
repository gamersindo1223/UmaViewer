## AnScriptableObject : UnityEngine.ScriptableObject  [ScriptableObject]
  NOTE: AnimateToUnity namespace. Base of AnRootParameter. Single serialized instance field _id (string) at 0x18. Its own base is UnityEngine.ScriptableObject (a Unity type, not An*), so inheritance chain for serialized data stops here.
  FIELDS:
    _id : string
  KEY METHODS:
    .ctor  rva=0x70D820  void .ctor()

## AnRootParameter : AnimateToUnity.AnScriptableObject  [ScriptableObject]
  NOTE: AnimateToUnity namespace (TypeDefIndex 42753). This is the root deserialized data the flash prefab carries. CRITICAL: Unity typetree binding => declaration ORDER + name + type below is authoritative. Inherited serialized field from base AnScriptableObject: _id (string) is serialized FIRST in the typetree (before _rootMotionID). All listed fields have real non-zero offsets = plain serialized instance fields. EXCEPTION: _fontNameFromCommonTable is a System.Collections.Hashtable which Unity does NOT serialize (it is built at runtime by _CreateFontNameFromCommonTable / _Initialize) — it is a real instance field but will NOT appear in the AssetBundle typetree; do not include it as a [SerializeField] in the port. Enum fields are backed by int in il2cpp: _stencilCompareFunc (AnStencilCompareFuncTypes), _screenCastType (AnScreenCastTypes). NOTE on the task description: this class itself does NOT directly hold mesh-parameter group(s) or a texture list as top-level fields — it holds ONE _motionParameterGroup (AnMotionParameterGroup, which in turn holds the per-object motion params) plus _localizeParameterList; mesh params and texture lists live inside the motion/object parameter sub-objects referenced through _motionParameterGroup. _layerIndex/_oneFrameTime/_baseScreenUsingSize have getters only (no setter) but are real stored instance fields (serialized).
  FIELDS:
    _id : string
    _rootMotionID : string
    _layerName : string
    _sortLayerName : string
    _sortOffset : int
    _stencilRefOffset : int
    _stencilCompareFunc : AnimateToUnity.AnStencilCompareFuncTypes (enum:int)
    _depthOffset : float
    _scaleOffset : float
    _scaleValue : float
    _drawTextLater : bool
    _baseFrameRate : float
    _baseNullSize : float
    _screenCastType : AnimateToUnity.AnScreenCastTypes (enum:int)
    _baseCameraSize : float
    _fitScreen : bool
    _baseScreenSize : UnityEngine.Vector2
    _baseScreenFixSize : UnityEngine.Vector2
    _screenReferenceSize : UnityEngine.Vector2
    _useCustomMesh : bool
    _colliderThickness : float
    _localizeParameterList : System.Collections.Generic.List<AnimateToUnity.AnRootLocalizeParameter>
    _motionParameterGroup : AnimateToUnity.AnMotionParameterGroup
    _layerIndex : int
    _oneFrameTime : float
    _baseScreenUsingSize : UnityEngine.Vector2
    _fontNameFromCommonTable : System.Collections.Hashtable (NOT-serialized)
  KEY METHODS:
    _Initialize  rva=0x1ECA090  void _Initialize()
    _CreateFontNameFromCommonTable  rva=0x1EC9DD0  void _CreateFontNameFromCommonTable()
    _UseCommonFont  rva=0x1ECA140  bool _UseCommonFont(string fontName)
    _InitializeEditor  rva=0x1ECA060  void _InitializeEditor()
    .ctor  rva=0x1ECA2C0  void .ctor()

## AnText : AnimateToUnity.AnObjectBase  [plain]
  NOTE: Namespace AnimateToUnity. TypeDefIndex 42736, dump line 763219. NOT a MonoBehaviour/ScriptableObject — it is a plain runtime wrapper that drives a UnityEngine.TextMesh (main + shadow + outline list). Instance fields start at 0x2B8 (right after AnObjectBase ends at 0x2B0). The very first listed field NOSHARED_SUB_MATERIAL_ID has offset 0x0 -> it is a static/const string, NOT a serialized instance field. SETUP path: .ctor(GameObject) 0x1FD53B0 -> _ApplyData 0x1FCED50 -> _CreateData 0x1FCFFF0 -> _CreateTextMesh 0x1FD0CF0 (creates the TextMesh objects/renderers) -> _CreateMaterial 0x1FD0560 -> _FixData 0x1FD1A50. PER-FRAME path: _UpdateFirst 0x1FD2CF0; _UpdateColor 0x1FB89A0 (the per-frame base color, shared RVA with AnPlane._UpdateColor); _UpdateTextColor 0x1FD3F50 + _UpdateTextColorOffset 0x1FD3C20 -> _ApplyTextColorAndTextColorOffset 0x1FCEE40 (compose final text/shadow/outline colors incl. alpha); _SetShaderValue(mat,target,applyGradation) 0x1FD25D0 + _SetShaderParameter 0x1FD23F0 push color/alpha to material; _UpdateGradation 0x1FD2EA0 / _UpdateGradationLater 0x1FD2DE0 drive the GradationInfo start/end vertex color+alpha. Per-frame alpha is carried inside the UnityEngine.Color fields (_textColor/_currentFixTextColor etc.) — there is no separate float alpha field. Public API setters: SetTextColor 0x1FCEBE0, SetTextShadow 0x1FCEC90, SetTextOutline 0x1FCEC70, SetOverrideGradationAlpha 0x1FCEB80, SetText 0x1FCECE0.
  FIELDS:
    NOSHARED_SUB_MATERIAL_ID : string (NOT-serialized)
    _textParam : AnimateToUnity.AnTextParameter
    _mainTextMesh : UnityEngine.TextMesh
    _shadowTextMesh : UnityEngine.TextMesh
    _outlineTextMeshList : List<UnityEngine.TextMesh>
    _mainTextMeshRenderer : UnityEngine.MeshRenderer
    _shadowTextMeshRenderer : UnityEngine.MeshRenderer
    _outlineTextMeshRendererList : List<UnityEngine.MeshRenderer>
    _textMeshFlags : int
    _text : string
    _fixText : string
    _fixTextWithoutRichText : string
    _fontSize : int
    _lineSpace : float
    _currentLinespace : float
    _textAnchor : UnityEngine.TextAnchor
    _currentTextAnchor : UnityEngine.TextAnchor
    _textAlignment : UnityEngine.TextAlignment
    _currentTextAlignment : UnityEngine.TextAlignment
    _fontStyle : UnityEngine.FontStyle
    _tabSize : float
    _currentTabSize : float
    _textOffset : UnityEngine.Vector2
    _currentTextOffset : UnityEngine.Vector2
    _textIconOffset : UnityEngine.Vector2
    _currentTextIconOffset : UnityEngine.Vector2
    _textIconSizeOffset : float
    _currentTextIconSizeOffset : float
    _currentTextRange : UnityEngine.Vector2
    _useFit : bool
    _currentUseFit : bool
    _useWrap : bool
    _currentUseWrap : bool
    _isOverRange : bool
    _textColor : UnityEngine.Color
    _currentFixTextColor : UnityEngine.Color
    _prevFixTextColor : UnityEngine.Color
    _isColorOffsetChangeFlag : bool
    _shadowColor : UnityEngine.Color
    _currentFixShadowColor : UnityEngine.Color
    _prevFixShadowColor : UnityEngine.Color
    _shadowOffset : float
    _shadowAngle : float
    _outlineColor : UnityEngine.Color
    _currentFixOutlineColor : UnityEngine.Color
    _prevFixOutlineColor : UnityEngine.Color
    _outlineQuality : int
    _outlineOffset : float
    _isMaterialShared : bool
    _isSubMaterialShared : bool
    _singleSharedMaterialList : UnityEngine.Material[]
    _singleNotSharedMaterialList : UnityEngine.Material[]
    _notSharedMaterialList : UnityEngine.Material[]
    _sharedMaterial : UnityEngine.Material
    _sharedSubMaterial : UnityEngine.Material
    _notSharedMaterial : UnityEngine.Material
    _notSharedSubMaterial : UnityEngine.Material
    _isNormalText : bool
    _isTextWithIcons : bool
    _isTextWithRichColor : bool
    _isMaterialForceUpdate : bool
    _fontMaterialTable : System.Collections.Hashtable
    _fontIconMaterialTable : System.Collections.Hashtable
    _gradationInfo : GradationInfo
    _existGradation : bool
    _gradationChanged : bool
    _tempString00 : string
    _tempString01 : string
    _tempString02 : string
    _textVisibleFlag : bool
    _subId : string
  KEY METHODS:
    .ctor  rva=0x1FD53B0  void .ctor(UnityEngine.GameObject gameObject)
    _ApplyData  rva=0x1FCED50  void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)
    _CreateData  rva=0x1FCFFF0  void _CreateData()
    _CreateTextMesh  rva=0x1FD0CF0  void _CreateTextMesh() — SETUP: instantiates main/shadow/outline TextMesh + MeshRenderers
    _FixData  rva=0x1FD1A50  void _FixData()
    _UpdateFirst  rva=0x1FD2CF0  void _UpdateFirst() — per-frame pre pass
    _UpdateColor  rva=0x1FB89A0  void _UpdateColor() — per-frame base color/alpha (shared RVA with AnPlane._UpdateColor)
    _UpdateTransform  rva=0x1FB8B30  void _UpdateTransform(bool forceUpdate)
    _UpdateText  rva=0x1FD4FD0  void _UpdateText()
    _UpdateIconSizeText  rva=0x1FD2EF0  void _UpdateIconSizeText()
    _UpdateTextMesh  rva=0x1FD44C0  void _UpdateTextMesh()
    _UpdateTextStyle  rva=0x1FD4930  void _UpdateTextStyle()
    _UpdatePosition  rva=0x1FD3390  void _UpdatePosition()
    _UpdateTextColor  rva=0x1FD3F50  void _UpdateTextColor() — PER-FRAME COLOR: text/shadow/outline color
    _UpdateTextColorOffset  rva=0x1FD3C20  void _UpdateTextColorOffset() — PER-FRAME COLOR OFFSET
    _ApplyTextColorAndTextColorOffset  rva=0x1FCEE40  void _ApplyTextColorAndTextColorOffset() — composes final color incl. alpha
    _UpdateMaterial  rva=0x1FD3270  void _UpdateMaterial()
    _IsUpdateMaterial  rva=0x1FD1F60  bool _IsUpdateMaterial()
    _CreateMaterial  rva=0x1FD0560  void _CreateMaterial() — SETUP: builds shared/notShared material lists
    _SetShaderParameter  rva=0x1FD23F0  void _SetShaderParameter()
    _SetShaderValue  rva=0x1FD25D0  void _SetShaderValue(UnityEngine.Material mat, AnTextTargetTypes target, bool applyGradation) — pushes color/alpha to material
    _SetMaterialToTextMesh  rva=0x1FD21C0  void _SetMaterialToTextMesh()
    _UpdateEnableRenderer  rva=0x1FD2A40  void _UpdateEnableRenderer(bool enable)
    _UpdateSortLayer  rva=0x1FD3820  void _UpdateSortLayer()
    _UpdateSortOrder  rva=0x1FD3A00  void _UpdateSortOrder()
    _CheckGradation  rva=0x1FCF960  void _CheckGradation()
    _UpdateGradation  rva=0x1FD2EA0  void _UpdateGradation() — per-frame gradient start/end vertex color+alpha
    _UpdateGradationLater  rva=0x1FD2DE0  void _UpdateGradationLater()
    SetText  rva=0x1FCECE0  void SetText(string text)
    SetTextColor  rva=0x1FCEBE0  void SetTextColor(UnityEngine.Color color)
    SetTextShadow  rva=0x1FCEC90  void SetTextShadow(UnityEngine.Color color, float offset, float angle)
    SetTextOutline  rva=0x1FCEC70  void SetTextOutline(UnityEngine.Color color, float offset)
    SetOverrideGradationAlpha  rva=0x1FCEB80  void SetOverrideGradationAlpha(bool enable, float overrideAlpha)
    _Destroy  rva=0x1FD14C0  void _Destroy()

## AnObjectBase : AnimateToUnity.AnBase  [plain]
  NOTE: Namespace AnimateToUnity. TypeDefIndex 42733, dump line 762977. Direct base of AnText (and AnPlane). Plain runtime class. All listed fields are real instance fields (offsets 0x138..0x2B0); none are static/const. These offsets continue from AnBase (whose last instance field is at 0x130). Inherited by AnText so all are part of the port's state. Per-frame color update entry _UpdateColor 0x1FB56E0 (AnText overrides it). Note _baseColor/_baseColorOffset carry alpha; SetBaseAlpha 0x1FB3000 / SetBaseAlphaOffset 0x1FB2FC0.
  FIELDS:
    _parentMotion : AnimateToUnity.AnMotion
    _parameter : AnimateToUnity.AnObjectParameterBase
    _objectIndex : int
    _offsetObject : UnityEngine.GameObject
    _offsetTransform : UnityEngine.Transform
    _existOffsetObject : bool
    _blendModeType : AnimateToUnity.AnBlendModeTypes
    _existCollider : int
    _collider : UnityEngine.Collider
    _collider2D : UnityEngine.Collider2D
    _existSubCollider : int
    _subCollider : UnityEngine.Collider
    _basePlaceOffset : UnityEngine.Vector3
    _placeOffset : UnityEngine.Vector3
    _placeScale : UnityEngine.Vector3
    _currentPosition : UnityEngine.Vector3
    _currentPositionOffset : UnityEngine.Vector3
    _currentRotate : UnityEngine.Vector3
    _currentScale : UnityEngine.Vector3
    _currentShear : UnityEngine.Vector2
    _prevPosition : UnityEngine.Vector3
    _prevPositionOffset : UnityEngine.Vector3
    _prevRotate : UnityEngine.Vector3
    _prevScale : UnityEngine.Vector3
    _prevShear : UnityEngine.Vector2
    _currentShearCosSin : UnityEngine.Vector4
    _positionChanged : bool
    _positionOffsetChanged : bool
    _rotateChanged : bool
    _scaleChanged : bool
    _shearChanged : bool
    _positionKeyIndex : int[]
    _positionOffsetKeyIndex : int[]
    _rotateKeyIndex : int[]
    _scaleKeyIndex : int[]
    _shearKeyIndex : int[]
    _localDepthOffset : float
    _fixLocalDepthOffset : float
    _baseColor : UnityEngine.Color
    _baseColorOffset : UnityEngine.Color
    _colorChanged : bool
    _colorOffsetChanged : bool
    _colorKeyIndex : int[]
    _colorOffsetKeyIndex : int[]
    _blurChanged : bool
    _blurValueKeyIndex : int[]
  KEY METHODS:
    .ctor  rva=0x1FB79E0  void .ctor(UnityEngine.GameObject gameObject)
    _CreateEditorData  rva=0x1FB44A0  void _CreateEditorData(AnObjectParameterBase parameter, AnMotion parentMotion)
    _ApplyData  rva=0x1FB3380  void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)
    _CreateData  rva=0x1FB3E50  void _CreateData()
    _UpdateFirst  rva=0x1FB5E10  void _UpdateFirst()
    _UpdateSecond  rva=0x1FB69A0  void _UpdateSecond()
    _UpdateVisible  rva=0x1FB7900  void _UpdateVisible()
    _UpdateColor  rva=0x1FB56E0  void _UpdateColor() — base per-frame color/alpha (AnText overrides)
    _UpdateTransform  rva=0x1FB6B70  void _UpdateTransform(bool forceUpdate)
    SetBaseColor  rva=0x1FB30B0  void SetBaseColor(UnityEngine.Color value)
    SetBaseAlpha  rva=0x1FB3000  void SetBaseAlpha(float alpha)
    SetBaseColorOffset  rva=0x1FB3040  void SetBaseColorOffset(UnityEngine.Color value)
    SetBaseAlphaOffset  rva=0x1FB2FC0  void SetBaseAlphaOffset(float value)

## AnBase : System.Object  [plain]
  NOTE: Namespace AnimateToUnity. TypeDefIndex 42666, dump line 761355. Root of the An object hierarchy (NOT a MonoBehaviour/ScriptableObject — plain System.Object). Instance fields 0x10..0x130. The trailing _tempVector3_0.._tempVector4_0 fields have offsets restarting at 0x0/0xC/0x18/0x24/0x30/0x3C -> these are STATIC scratch buffers (shared temps), NOT instance fields, so isSerialized=false. _multiplyColor/_colorOffset/_currentColor/_currentColorOffset/_prevColor/_prevColorOffset carry the per-frame color+alpha state used by _UpdateColor; SetMultiplyAlpha 0x1F8EC40 / SetAlphaOffset 0x1F8EAA0.
  FIELDS:
    _root : AnimateToUnity.AnRoot
    _id : string
    _gameObject : UnityEngine.GameObject
    _transform : UnityEngine.Transform
    _visible : bool
    _visibleInHierarchy : bool
    _isInTimeRange : bool
    _isResetTime : bool
    _objectType : AnimateToUnity.AnObjectTypes
    _updateFlag : bool
    _multiplyColor : UnityEngine.Color
    _colorOffset : UnityEngine.Color
    _currentColor : UnityEngine.Color
    _currentColorOffset : UnityEngine.Color
    _prevColor : UnityEngine.Color
    _prevColorOffset : UnityEngine.Color
    _visibleByAlpha : bool
    _blurValue : UnityEngine.Vector2
    _currentBlurValue : UnityEngine.Vector2
    _prevBlurValue : UnityEngine.Vector2
    _blurPrecision : int
    _currentBlurPrecision : int
    _prevBlurPrecision : int
    _blurQuality : int
    _currentBlurQuality : int
    _prevBlurQuality : int
    _isGrayscale : bool
    _prevIsGrayscale : bool
    _layerName : string
    _layerIndex : int
    _sortOffset : int
    _localSortOffset : int
    _sortLayerName : string
    _sortOrderIndex : int
    _sortOrder : int
    _sortOrderIndexForDrawTextLater : int
    _motionSpeed : float
    _enableCollider : bool
    _colliderThrough : bool
    _colliderThicknessOffset : float
    _stencilRef : int
    _prevStencilRef : int
    _localStencilRefOffset : int
    _stencilCompareFunc : AnimateToUnity.AnStencilCompareFuncTypes
    _prevStencilCompareFunc : AnimateToUnity.AnStencilCompareFuncTypes
    _localStencilCompareFunc : AnimateToUnity.AnStencilCompareFuncTypes
    _timeModeType : AnimateToUnity.AnTimeModeTypes
    _onAfterUpdateFirst : System.Action
    _tempVector3_0 : UnityEngine.Vector3 (NOT-serialized)
    _tempVector3_1 : UnityEngine.Vector3 (NOT-serialized)
    _tempVector3_2 : UnityEngine.Vector3 (NOT-serialized)
    _tempVector3_3 : UnityEngine.Vector3 (NOT-serialized)
    _tempVector3_4 : UnityEngine.Vector3 (NOT-serialized)
    _tempVector4_0 : UnityEngine.Vector4 (NOT-serialized)
  KEY METHODS:
    _Update  rva=0x1F8EF50  void _Update()
    _UpdateForce  rva=0x1F8EDC0  void _UpdateForce()
    _UpdateFirst  rva=0x1F8EDB0  void _UpdateFirst()
    _UpdateSecond  rva=0x1F8EE20  void _UpdateSecond()
    SetVisible  rva=0x1F8ECE0  void SetVisible(bool visible)
    SetMultiplyColor  rva=0x1F8EC80  void SetMultiplyColor(UnityEngine.Color value)
    SetMultiplyAlpha  rva=0x1F8EC40  void SetMultiplyAlpha(float alpha)
    SetColorOffset  rva=0x1F8EB10  void SetColorOffset(UnityEngine.Color value)
    SetAlphaOffset  rva=0x1F8EAA0  void SetAlphaOffset(float value)

## GradationInfo : System.Object  [plain]
  NOTE: Global namespace (no namespace). TypeDefIndex 42735, dump line 763198. NOT an An* base — it is a small plain helper OWNED by AnText (field AnText._gradationInfo at 0x468). Included because it carries the per-frame gradient start/end vertex COLOR + ALPHA that AnText._UpdateGradation drives. Holds back-reference _parent (AnText) and two AnObjectBase endpoints. _enableOverrideGradationAlpha + _overrideGradationStartAlpha/_overrideGradationEndAlpha back AnText.SetOverrideGradationAlpha. All listed fields are real instance fields.
  FIELDS:
    _parent : AnimateToUnity.AnText
    _gradationStart : AnimateToUnity.AnObjectBase
    _gradationEnd : AnimateToUnity.AnObjectBase
    _prevGradStartPosition : UnityEngine.Vector3
    _prevGradEndPosition : UnityEngine.Vector3
    _prevGradStartColor : UnityEngine.Color
    _prevGradEndColor : UnityEngine.Color
    _enableOverrideGradationAlpha : bool
    _overrideGradationStartAlpha : float
    _overrideGradationEndAlpha : float
  KEY METHODS:
    .ctor  rva=0x1FD5B20  void .ctor(AnText parent)
    _ResetPrevValue  rva=0x1FD5740  void _ResetPrevValue()
    _Update  rva=0x1FD58C0  void _Update() — per-frame gradient start/end color+alpha
    _UpdateLater  rva=0x1FD5820  void _UpdateLater()

## AnMotion : AnimateToUnity.AnBase  [plain]
  NOTE: Runtime timeline-instance class (NOT a MonoBehaviour/ScriptableObject — it is a plain C# object wrapping a GameObject/Transform; the SERIALIZED asset data lives in AnMotionParameter). dump line 762761, TypeDefIndex 42730. Holds the live playback state for one motion: current/next label, current time, state (Playing/Pause), and the per-frame object-control lists. All listed fields are real instance fields (own offsets start at 0x138, after AnBase which ends at 0x130). The timeline model = labels (in/loop/out, from AnMotionParameter._labelParamList) + per-object keyframes (AnObjectParameterBase.*KeyParamList of AnKeyParameter). TIMELINE-RELEVANT METHODS captured in methods[]: Play(label) = SetMotionPlay overloads; core = _SetMotionPlayBase; SetCurrentTime = set_CurrentTime; Update = _UpdateFirst/_UpdateSecond/_UpdateTime/_UpdateState/_UpdateObjectControlInfoList. Interpolation itself is in AnKeyParameter._GetValue / GetInterpolatedDegreeValue.
  FIELDS:
    _childGameObjectTable : System.Collections.Hashtable
    _parameter : AnimateToUnity.AnMotionParameter
    _objectList : List<AnimateToUnity.AnObjectBase>
    _parentObject : AnimateToUnity.AnObject
    _existParentObject : bool
    _resetModeType : ResetModeTypes
    _currentStateType : StateTypes
    _currentLabelName : string
    _currentLabelIndex : int
    _currentLabelTimeRange : UnityEngine.Vector2
    _nextLabelName : string
    _nextLabelIndex : int
    _allObjectControlInfoList : List<List<AnimateToUnity.AnObjectControlInfo>>
    _currentObjectControlInfoList : List<AnimateToUnity.AnObjectControlInfo>
    _labelActionStart : System.Action
    _labelActionLoop : System.Action
    _labelActionEnd : System.Action
    _existLabelActionStart : bool
    _existLabelActionLoop : bool
    _existLabelActionEnd : bool
    _labelFlActionStart : AnimateToUnity.AnAction
    _labelFlActionLoop : AnimateToUnity.AnAction
    _labelFlActionEnd : AnimateToUnity.AnAction
    _existLabelFlActionStart : bool
    _existLabelFlActionLoop : bool
    _existLabelFlActionEnd : bool
    _currentTime : float
    _prevTime : float
    _objectTime : float
    _objectTimeWithoutLastFrame : float
    _fixObjectTime : float
    _restCurrentTime : float
    _updateLowerFlag : bool
    _meshRenderList : UnityEngine.MeshRenderer[]
    _colliderList : UnityEngine.Collider[]
    _collider2DList : UnityEngine.Collider2D[]
    _tempTransformList : UnityEngine.Transform[]
    _tempChildBaseList : List<AnimateToUnity.AnBase>
    _childBaseList : AnimateToUnity.AnBase[]
    _existStencilRefCountUp : bool
  KEY METHODS:
    .ctor  rva=0x1FB2A70  void .ctor(UnityEngine.GameObject gameObject)
    _CreateEditorData  rva=0x1FB0A20  void _CreateEditorData(AnMotionParameter parameter, AnObject parentObject, AnRoot root)
    _ApplyData  rva=0x1FAFD70  void _ApplyData(AnMotionParameter parameter, AnObject parentObject, AnRoot root)
    _CreateData  rva=0x1FB05B0  void _CreateData()
    _FixData  rva=0x1FB0AC0  void _FixData()
    _UpdateFirst  rva=0x1FB19C0  void _UpdateFirst()  // Update pass 1
    _UpdateSecond  rva=0x1FB22E0  void _UpdateSecond()  // Update pass 2
    _UpdateState  rva=0x1FB2410  void _UpdateState()
    _UpdateTime  rva=0x1FB2630  void _UpdateTime()
    _UpdateObjectControlInfoList  rva=0x1FB2130  void _UpdateObjectControlInfoList()
    _UpdateColor  rva=0x1FB1630  void _UpdateColor()
    _UpdateVisible  rva=0x1FB2A00  void _UpdateVisible()
    _UpdateBlurValue  rva=0x1FB1360  void _UpdateBlurValue()
    _UpdateChildren  rva=0x1FB1450  void _UpdateChildren()
    _ResetTime  rva=0x1FB0E10  void _ResetTime()
    SetResetModeType  rva=0x1FAF7A0  void SetResetModeType(ResetModeTypes resetModeType)
    SetMotionPlay  rva=0x1FAF620  void SetMotionPlay()  // Play(current/default)
    SetMotionPlay  rva=0x1FAF480  void SetMotionPlay(string labelName)  // Play(label)
    SetMotionPlay  rva=0x1FAF4D0  void SetMotionPlay(string labelName, float timeOffset)
    SetMotionPlay  rva=0x1FAF550  void SetMotionPlay(string labelName, int frameOffset)
    SetMotionPlay  rva=0x1FAF530  void SetMotionPlay(float time)
    SetMotionPlay  rva=0x1FAF5D0  void SetMotionPlay(int frame)
    SetMotionPause  rva=0x1FAF450  void SetMotionPause()
    SetMotionPause  rva=0x1FAF350  void SetMotionPause(string labelName)
    SetMotionPause  rva=0x1FAF3F0  void SetMotionPause(string labelName, float timeOffset)
    SetMotionPause  rva=0x1FAF2C0  void SetMotionPause(string labelName, int frameOffset)
    SetMotionPause  rva=0x1FAF460  void SetMotionPause(float time)
    SetMotionPause  rva=0x1FAF3A0  void SetMotionPause(int frame)
    SetMotionReset  rva=0x1FAF630  void SetMotionReset()
    SetMotionStop  rva=0x1FAF770  void SetMotionStop()
    _SetMotionPlayBase  rva=0x1FB1170  void _SetMotionPlayBase(float time, bool pause, bool resetByStartLabel)  // CORE play/seek entry
    SetAction  rva=0x1FAEC90  void SetAction(string labelName, System.Action action, AnMotionActionTypes actionType)
    AddAction  rva=0x1FAE260  void AddAction(string labelName, AnMotionActionTypes actionType, Action<object> action, object value, int id)
    SetMotionSpeed  rva=0x1FAF690  void SetMotionSpeed(float speed, bool children)
    SetTimeModeType  rva=0x1FAFA50  void SetTimeModeType(AnTimeModeTypes timeModeType, bool children)

## AnMotionParameter : System.Object  [plain]
  NOTE: Plain serialized data class (dump line 763677, TypeDefIndex 42746) — the AUTHORED timeline asset for one motion. This is the typetree-bound data. Field order/types below are the binding order. _labelParamList = the in/loop/out labels (AnLabelParameter[], each with _timeRange + _nextLabel forming the loop graph). The per-frame keyframes live one level down in _objectParamList -> AnObjectParameterBase.*KeyParamList (List<AnKeyParameter>). _labelIndexTable is a runtime-built Hashtable (likely NOT serialized in the bundle; rebuilt in _Initialize). The driver methods that map label+time into the AnMotion runtime are in methods[] (_SetCurrentLabel, _SetMotionLabelData, _UpdateMotionTime, _GetLabel/_GetLabelIndex).
  FIELDS:
    _id : string
    _name : string
    _labelParamList : AnimateToUnity.AnLabelParameter[]
    _objectParamList : List<AnimateToUnity.AnObjectParameter>
    _planeParamList : List<AnimateToUnity.AnPlaneParameter>
    _textParamList : List<AnimateToUnity.AnTextParameter>
    _objcectParamBaseList : List<AnimateToUnity.AnObjectParameterBase>
    _labelIndexTable : System.Collections.Hashtable
  KEY METHODS:
    .ctor  rva=0x4883F0  void .ctor()
    _Initialize  rva=0x1EC6F80  void _Initialize()  // builds _labelIndexTable + _objcectParamBaseList
    _CreateHierarchy  rva=0x1EC62B0  void _CreateHierarchy(AnRoot root, GameObject parentObject)
    _ApplyData  rva=0x1EC5930  void _ApplyData(AnObject parentObject, AnRoot root)
    _CreateEditorData  rva=0x1EC6080  void _CreateEditorData(AnObject parentObject, AnRoot root)
    _CreateObjectParamBaseList  rva=0x1EC6620  void _CreateObjectParamBaseList()
    _UpdateMotionTime  rva=0x1EC7B90  void _UpdateMotionTime(AnMotion motion)  // advances motion time within label, handles loop/next
    _ExecuteAction  rva=0x1EC6C30  bool _ExecuteAction(AnMotion motion, bool existFlag, System.Action action, bool playOneTime)
    _ExecuteFlAction  rva=0x1EC6CA0  bool _ExecuteFlAction(AnMotion motion, bool existFlag, AnAction flAction, bool playOneTime)
    _GetLabel  rva=0x1EC6E80  AnLabelParameter _GetLabel(string labelName)
    _GetLabel  rva=0x1EC6E00  AnLabelParameter _GetLabel(float time)
    _GetLabelIndex  rva=0x1EC6D40  int _GetLabelIndex(string labelName)
    _ExistLabel  rva=0x1EC6D10  bool _ExistLabel(string labelName)
    _SetCurrentLabel  rva=0x1EC7340  void _SetCurrentLabel(AnMotion motion, string labelName)
    _SetCurrentLabel  rva=0x1EC7200  void _SetCurrentLabel(AnMotion motion, float time)
    _SetMotionLabelData  rva=0x1EC7AC0  void _SetMotionLabelData(AnMotion motion, AnLabelParameter label, float time)
    _SetMotionAction  rva=0x1EC7520  void _SetMotionAction(AnMotion motion, string labelName)
    _CreateAllObjectControlInfoList  rva=0x1EC5C00  void _CreateAllObjectControlInfoList(AnMotion motion)
    _SetCurrentObjectControlInfoList  rva=0x1EC7420  void _SetCurrentObjectControlInfoList(AnMotion motion)

## AnLabelParameter : System.Object  [plain]
  NOTE: TIMELINE LABEL data (in/loop/out marker). dump line 763480, TypeDefIndex 42740. Each label = a named time window (_timeRange = Vector2(startTime, endTime), seconds) plus _nextLabel/_nextIndex for the loop/transition graph (e.g. an 'in' label points next to 'loop', 'loop' points to itself or 'out'). _objectControlInfoParamList holds per-label child-motion control (start/stop/seek of nested AnObject child motions). The action Hashtables are runtime callback tables (start/loop/end + 'Fl' flash variants), built in _Initialize — not authored payload. This is the 'labels (in/loop/out)' half of the assigned timeline model.
  FIELDS:
    _name : string
    _timeRange : UnityEngine.Vector2
    _nextLabel : string
    _objectControlInfoParamList : AnimateToUnity.AnObjectControlInfoParameter[]
    _Index : int
    _nextIndex : int
    _actionStartTable : System.Collections.Hashtable
    _actionLoopTable : System.Collections.Hashtable
    _actionEndTable : System.Collections.Hashtable
    _flActionStartTable : System.Collections.Hashtable
    _flActionLoopTable : System.Collections.Hashtable
    _flActionEndTable : System.Collections.Hashtable
  KEY METHODS:
    .ctor  rva=0x1FC52A0  void .ctor()
    _Initialize  rva=0x1FC5110  void _Initialize()

## AnKeyParameter : System.Object  [plain]
  NOTE: PER-FRAME KEYFRAME data + the INTERPOLATION method (the second half of the timeline model). dump line 763466, TypeDefIndex 42739. _keyList = List<UnityEngine.Vector2> where each Vector2 packs (x = keyframe time/frame, y = channel value); _keyCount caches the count. One AnKeyParameter instance per animated channel; the channels live on AnObjectParameterBase as separate lists: _positionKeyParamList/_positionOffsetKeyParamList/_rotateKeyParamList/_scaleKeyParamList/_shearKeyParamList/_colorKeyParamList/_colorOffsetKeyParamList/_blurKeyParamList (each a List<AnKeyParameter>, indexed per Vector component). INTERPOLATION: _GetValue(float original, AnMotion motion, int startIndex, bool isStabilizeRotation) RVA 0x1FC4C40 evaluates the channel at the motion's current time (uses motion._objectTime / _fixObjectTime), returning the interpolated scalar; GetInterpolatedDegreeValue(deg1, deg2, ratio) RVA 0x1FC4B00 is the angle-aware lerp for rotation (shortest-arc). Decompile these two RVAs for the exact easing/lerp curve.
  FIELDS:
    _keyList : List<UnityEngine.Vector2>
    _keyCount : int
  KEY METHODS:
    .ctor  rva=0x4883F0  void .ctor()
    _GetValue  rva=0x1FC4C40  float _GetValue(float original, AnMotion motion, int startIndex, bool isStabilizeRotation)  // KEYFRAME INTERPOLATION
    GetInterpolatedDegreeValue  rva=0x1FC4B00  float GetInterpolatedDegreeValue(float degreeVal1, float degreeVal2, float ratio)  // angle lerp

## ResetModeTypes : System.Enum  [enum]
  NOTE: Global-namespace enum (no AnimateToUnity prefix in dump, line 762742, TypeDefIndex 42728). int-backed. Used by AnMotion._resetModeType and AnObjectParameter._motionResetModeType. Values: ResetAll, None, ResetLabel (declaration order; underlying int values not shown in dump — verify ordinals from il2cpp metadata if exact int needed).
  FIELDS:
    ResetAll : ResetModeTypes (NOT-serialized)
    None : ResetModeTypes (NOT-serialized)
    ResetLabel : ResetModeTypes (NOT-serialized)

## StateTypes : System.Enum  [enum]
  NOTE: Global-namespace enum (line 762752, TypeDefIndex 42729). int-backed. Used by AnMotion._currentStateType / get_CurrentState. Values: Playing, Pause.
  FIELDS:
    Playing : StateTypes (NOT-serialized)
    Pause : StateTypes (NOT-serialized)

## AnMotionActionTypes : System.Enum  [enum]
  NOTE: AnimateToUnity enum (line 761914, TypeDefIndex 42695). int-backed. Selects which label-action table (start/loop/end) AnMotion.SetAction/AddAction/RemoveAction targets. Values: Start, Loop, End.
  FIELDS:
    Start : AnimateToUnity.AnMotionActionTypes (NOT-serialized)
    Loop : AnimateToUnity.AnMotionActionTypes (NOT-serialized)
    End : AnimateToUnity.AnMotionActionTypes (NOT-serialized)

## AnRoot : AnimateToUnity.AnMonoBehaviour  [MonoBehaviour]
  NOTE: dump line 764182, TypeDefIndex 42756. Inheritance chain: AnRoot : AnMonoBehaviour : UnityEngine.MonoBehaviour (AnBase is NOT in this chain — it is the base of the data-node hierarchy AnObjectBase/AnMotion/etc.; reported separately because it was assigned). AnRoot is the runtime controller that builds the mesh/text/collider hierarchy from its AnRootParameter. IMPORTANT for typetree: although these are all public instance fields, most are RUNTIME state not persisted data — Hashtables (_dataTable/_meshRendererTable/_meshFilterTable/_colliderTable/_textMeshTable) are NOT Unity-serializable, and List<AnBase>/List<AnMotion>/List<AnObjectBase> hold plain (non-UnityEngine.Object, non-[Serializable]) runtime nodes so they won't round-trip either. The only field a bound AssetBundle MonoBehaviour realistically carries is _parameter (AnRootParameter, a referenced asset) and possibly _meshParameterGroup; everything else is rebuilt in _Initialize/_CreateHierarchy. NO Start/Play/Update/SetText/SetTexture/SetColor methods exist on AnRoot — lifecycle is Awake -> _Initialize -> _BootManager -> _CreateHierarchy/_Create*Table; per-frame work is _UpdateRoot(updateTime) -> _UpdateStart/_UpdateTime/_UpdateChildren/_UpdateVisible/_UpdateEnd. RVA 0x4929B0 is the shared empty/no-op stub (used for _UpdateInitialize and _Initialize_PostProcess => effectively abstract/unimplemented here). Generic Find* methods (FindComponent/Find/FindUI/FindAndInitUI) have RVA -1 (generic, not instantiated). _tempVector3_0 at 0x1E8 is a scratch working field.
  FIELDS:
    _parameter : AnimateToUnity.AnRootParameter
    _meshParameterGroup : AnimateToUnity.AnMeshParameterGroup
    _rootMotion : AnimateToUnity.AnMotion
    _dataList : System.Collections.Generic.List<AnimateToUnity.AnBase>
    _motionList : System.Collections.Generic.List<AnimateToUnity.AnMotion>
    _objectList : System.Collections.Generic.List<AnimateToUnity.AnObjectBase>
    _finalizeTargetDataList : System.Collections.Generic.List<AnimateToUnity.AnBase>
    _currentCreateDataIndex : int
    _dataTable : System.Collections.Hashtable
    _meshRendererTable : System.Collections.Hashtable
    _meshFilterTable : System.Collections.Hashtable
    _colliderTable : System.Collections.Hashtable
    _textMeshTable : System.Collections.Hashtable
    _transform : UnityEngine.Transform
    _topObject : UnityEngine.GameObject
    _topObjectTransform : UnityEngine.Transform
    _topObjectCurrentLocalPosition : UnityEngine.Vector3
    _topObjectCurrentLocalRotate : UnityEngine.Quaternion
    _topObjectCurrentLocalScale : UnityEngine.Vector3
    _parentObject : UnityEngine.GameObject
    _parentObjectTransform : UnityEngine.Transform
    _initializeFlag : bool
    _isDestroy : bool
    _selectedFlag : bool
    _sortOrderInterval : int
    _sortOrderCount : int
    _sortOderCountForDrawTextLater : int
    _defaultSortOffset : int
    _defaultStencilRefOffset : int
    _defaultStencilCompareFunc : AnimateToUnity.AnStencilCompareFuncTypes
    _stencilRefInterval : int
    _stencilRefCount : int
    _defaultDepthOffset : float
    _defaultScaleOffset : float
    _defaultScaleValue : float
    _defaultColliderThickness : float
    _drawTextLater : bool
    _screenBaseRightPosition : UnityEngine.Vector2
    _screenBaseLeftPosition : UnityEngine.Vector2
    _screenBaseAspect : float
    _screenReferenceSize : UnityEngine.Vector2
    _screenReferenceFixSize : UnityEngine.Vector2
    _screenReferenceAspect : float
    _screenEdgeRightPosition : UnityEngine.Vector2
    _screenEdgeLeftPosition : UnityEngine.Vector2
    _screenEdgeSize : UnityEngine.Vector2
    _screenEdgeAspect : float
    _screenMarginRightPosition : UnityEngine.Vector2
    _screenMarginLeftPosition : UnityEngine.Vector2
    _screenMarginSize : UnityEngine.Vector2
    _screenMarginOffset : UnityEngine.Vector2
    _screenMarginAspect : float
    _ignoreMargin : bool
    _screenRightPosition : UnityEngine.Vector2
    _screenLeftPosition : UnityEngine.Vector2
    _screenSize : UnityEngine.Vector2
    _screenOffset : UnityEngine.Vector2
    _screenScale : float
    _screenVirtualSize : UnityEngine.Vector2
    _baseScreenSize : UnityEngine.Vector2
    _screenCastType : AnimateToUnity.AnScreenCastTypes
    _baseCameraSize : float
    _fitScreen : bool
    _screenSizeChangeFlag : bool
    _deltaTime : float
    _syncTime : float
    _useCustomSyncTime : bool
    _customSyncTime : float
    _useCustomDeltaTime : bool
    _customDeltaTime : float
    _updateInterval : int
    _updateGroup : int
    _currentUpdateState : int
    _tempVector3_0 : UnityEngine.Vector3
    _isWriteAlphaChannel : bool
  KEY METHODS:
    Awake  rva=0x1ECA480  void Awake()
    OnDestroy  rva=0x1ECA4E0  void OnDestroy()
    Release  rva=0x1ECA4E0  void Release()
    _Initialize  rva=0x1ECBAB0  void _Initialize()
    _UpdateInitialize  rva=0x4929B0  void _UpdateInitialize() // 0x4929B0 = shared empty no-op stub
    _Initialize_PostProcess  rva=0x4929B0  void _Initialize_PostProcess() // no-op stub
    _BootManager  rva=0x1ECA9E0  void _BootManager()
    _CreateHierarchy  rva=0x1ECACC0  void _CreateHierarchy()
    _CreateMeshRendererTable  rva=0x1ECB090  void _CreateMeshRendererTable()
    _CreateMeshFilterTable  rva=0x1ECAF90  void _CreateMeshFilterTable()
    _CreateColliderTable  rva=0x1ECAA70  void _CreateColliderTable()
    _CreateTextMeshTable  rva=0x1ECB190  void _CreateTextMeshTable()
    _UpdateScreenSizeAll  rva=0x1ECD010  void _UpdateScreenSizeAll()
    _ResetTransform  rva=0x1ECC380  void _ResetTransform()
    _UpdateScreenSize  rva=0x1ECD110  void _UpdateScreenSize()
    _RevertTransform  rva=0x1ECC860  void _RevertTransform()
    _ApplyData  rva=0x1ECA840  void _ApplyData()
    _CreateData  rva=0x1ECAC20  bool _CreateData()
    _FixData  rva=0x1ECB590  void _FixData()
    _UpdateRoot  rva=0x1ECCE10  void _UpdateRoot(bool updateTime)
    _UpdateStart  rva=0x1ECD9F0  void _UpdateStart()
    _UpdateVisible  rva=0x1ECDBC0  void _UpdateVisible()
    _UpdateChildren  rva=0x1ECCCA0  void _UpdateChildren()
    _UpdateUpdateInterval  rva=0x1ECDB60  void _UpdateUpdateInterval()
    _ResetUpdateInterval  rva=0x1ECC830  void _ResetUpdateInterval()
    _UpdateEnd  rva=0x1ECCCE0  void _UpdateEnd()
    _UpdateTime  rva=0x1ECDA70  void _UpdateTime()
    _UpdateScreenSizeChangeFlag  rva=0x1ECD0A0  void _UpdateScreenSizeChangeFlag()
    _Destroy  rva=0x1ECB390  void _Destroy()
    SetVisible  rva=0x1ECA820  void SetVisible(bool visible)
    SetCustomDeltaTime  rva=0x1ECA570  void SetCustomDeltaTime(bool enable, float deltaTime)
    SetCustomSyncTime  rva=0x1ECA580  void SetCustomSyncTime(bool enable, float syncTime)
    SetUpdateInterval  rva=0x1ECA790  void SetUpdateInterval(int interval)
    SetBaseScreenSize  rva=0x1ECA560  void SetBaseScreenSize(UnityEngine.Vector2 baseScreenSize)
    SetBaseCameraSize  rva=0x1ECA550  void SetBaseCameraSize(float baseCameraSize)
    SetFitScreen  rva=0x1ECA760  void SetFitScreen(bool fitScreen)
    SetScreenCastType  rva=0x1ECA770  void SetScreenCastType(AnimateToUnity.AnScreenCastTypes screenCastType)
    SetScreenReferenceSize  rva=0x1ECA780  void SetScreenReferenceSize(UnityEngine.Vector2 screenReferenceSize)
    SetDefaultDepthOffset  rva=0x1ECA5D0  void SetDefaultDepthOffset(float defaultDepthOffset)
    SetDefaultScaleOffset  rva=0x1ECA600  void SetDefaultScaleOffset(float defalutScaleOffset)
    SetDefaultScaleValue  rva=0x1ECA630  void SetDefaultScaleValue(float scaleValue)
    SetDefaultSortOffset  rva=0x1ECA660  void SetDefaultSortOffset(int defaultSortOffset)
    SetDefaultStencilRefOffset  rva=0x1ECA6E0  void SetDefaultStencilRefOffset(int defaultStencilRefOffset)
    SetDefaultStencilCompareFunc  rva=0x1ECA6A0  void SetDefaultStencilCompareFunc(AnimateToUnity.AnStencilCompareFuncTypes stencilCompareFunc)
    SetDefaultColliderThickness  rva=0x1ECA590  void SetDefaultColliderThickness(float defaultColliderThickness)
    SetDrawTextLater  rva=0x1ECA720  void SetDrawTextLater(bool drawTextLater)
    FindComponent<T>  rva=-1  T FindComponent(UnityEngine.GameObject rootObject, string path, bool fullMatch) // generic, not instantiated
    Find<T>  rva=-1  T Find(UnityEngine.GameObject rootObject, string path, bool fullMatch) / List<T> Find(GameObject rootObject)
    FindUI<T>  rva=-1  T FindUI(UnityEngine.GameObject rootObject, string path, bool fullMatch)
    FindAndInitUI<T>  rva=-1  T FindAndInitUI(UnityEngine.GameObject rootObject, string path, bool fullMatch)
    _GetMeshParameterGroupMaterial  rva=0x1ECB980  bool _GetMeshParameterGroupMaterial(string textureName, AnimateToUnity.AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnimateToUnity.AnStencilCompareFuncTypes stencilCompareFunc, bool useCustomMesh, UnityEngine.Material material)
    _CloneMeshParameterGroupMaterial  rva=0x1ECAA40  bool _CloneMeshParameterGroupMaterial(UnityEngine.Material baseMaterial, string id, UnityEngine.Material material)
    .ctor  rva=0x1ECDC10  void .ctor()

## AnMonoBehaviour : UnityEngine.MonoBehaviour  [MonoBehaviour]
  NOTE: dump line 761491, TypeDefIndex 42667. Direct base of AnRoot. Only two serialized instance fields (both bool flags). NOTE field-name collision: AnRoot's own data also re-declares _visible-like state via this base; the AnBase data-node class (unrelated chain) ALSO has _visible/_visibleInHierarchy at its own offsets — they are distinct types.
  FIELDS:
    _visible : bool
    _visibleInHierarchy : bool
  KEY METHODS:
    SetVisible  rva=0x5F0000  void SetVisible(bool visible)
    .ctor  rva=0x6F7EE0  void .ctor()

## AnPlane : AnimateToUnity.AnObjectBase  [plain]
  NOTE: TypeDefIndex 42734, dump line 763090. Runtime wrapper that renders a textured quad (MeshFilter+MeshRenderer). NOT a MonoBehaviour/ScriptableObject; the serialized authoring data lives in AnPlaneParameter (line 763931). Fields are listed in declaration order starting at 0x2B8 (after AnObjectBase). Mesh build: _CreateMeshAndMaterialList (RVA 0x1FC9BB0), _CreateUVList (0x1FCA320), _CreateVertexColorList (0x1FCA860). Per-frame update: _UpdateFirst (0x1FCCC20), _UpdateSecond (0x1FCD1A0), _UpdatePlane (0x1FCCE30), _UpdateMeshIndex (0x1FCCCB0), _UpdateVertexColor (0x1FCD950), _UpdateVertexPosition (0x1FCDC00), _UpdateUVParameter (0x1FCD310), _UpdateMesh (0x1FCCDC0), _UpdateColor (0x1FB89A0 - shares AnObject._UpdateColor RVA). _vertexPositionListGroup is a jagged Vector3[][] (one vertex array per mesh index).
  FIELDS:
    _planeParam : AnPlaneParameter
    _existMesh : bool
    _meshVisibleFlag : bool
    _meshRenderer : UnityEngine.MeshRenderer
    _meshFilter : UnityEngine.MeshFilter
    _meshParamList : AnMeshInfoParameter[]
    _meshTypeList : AnMeshTypes[]
    _meshList : UnityEngine.Mesh[]
    _currentMeshIndex : int
    _prevMeshIndex : int
    _meshKeyIndex : int
    _currentMaterial : UnityEngine.Material
    _currentMaterialList : UnityEngine.Material[]
    _currentMaterialIDList : int[]
    _isCurrentMaterialShared : bool
    _tempMaterial : UnityEngine.Material
    _prevMaterialID : int
    _vertexPositionListGroup : UnityEngine.Vector3[][]
    _uvColorInfoList : UnityEngine.Vector2[]
    _uvAlphaInfoList : UnityEngine.Vector2[]
    _currentUvColorAnimation : UnityEngine.Vector2
    _currentUvAlphaAnimation : UnityEngine.Vector2
    _prevUvColorAnimation : UnityEngine.Vector2
    _prevUvAlphaAnimation : UnityEngine.Vector2
    _uvColorChanged : bool
    _uvAlphaChanged : bool
    _uvChanged : bool
    _vertexColorList : UnityEngine.Color[]
    _currentVertexColorList : UnityEngine.Color[]
    _currentVertexColorOffsetList0 : UnityEngine.Vector2[]
    _currentVertexColorOffsetList1 : UnityEngine.Vector2[]
    _outerTextureColor : UnityEngine.Texture
    _outerTextureAlpha : UnityEngine.Texture
    _outerTextureColorID : int
    _outerTextureAlphaID : int
    _prevOuterTextureColorID : int
    _prevOuterTextureAlphaID : int
    _outerTextureType : AnTextureTypes
    _prevOuterTextureType : AnTextureTypes
    _outerTextureVertexPositionList : UnityEngine.Vector3[]
    _outerTextureScale : UnityEngine.Vector2
    _outerTextureOffset : UnityEngine.Vector3
    _outerTextureKeepSize : bool
    _outerTextureKeepCenter : bool
    _fillType : AnFillType
    _currentFillValue : float
    _prevFillValue : float
    _changeFillValue : bool
  KEY METHODS:
    .ctor  rva=0x1FCE960  void .ctor(UnityEngine.GameObject gameObject)
    _CreateEditorData  rva=0x1FC98A0  void _CreateEditorData(AnObjectParameterBase parameter, AnMotion parentMotion)
    _ApplyData  rva=0x1FC94A0  void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)
    _CreateData  rva=0x1FC95A0  void _CreateData()
    _CreateMeshAndMaterialList  rva=0x1FC9BB0  void _CreateMeshAndMaterialList()
    _CreateUVList  rva=0x1FCA320  void _CreateUVList()
    _CreateVertexColorList  rva=0x1FCA860  void _CreateVertexColorList()
    _FixData  rva=0x1FCACA0  void _FixData()
    _SetMaterial  rva=0x1FCB090  void _SetMaterial()
    _SetParameterToMaterial  rva=0x1FCB230  void _SetParameterToMaterial()
    _SetUVParameter  rva=0x1FCB340  void _SetUVParameter()
    _SetBlurParameter  rva=0x1FCAF70  void _SetBlurParameter()
    _IsDefaultUVList  rva=0x1FCAD30  bool _IsDefaultUVList(UnityEngine.Vector2[] uvList)
    _UpdateFirst  rva=0x1FCCC20  void _UpdateFirst()
    _UpdateSecond  rva=0x1FCD1A0  void _UpdateSecond()
    _UpdateColor  rva=0x1FB89A0  void _UpdateColor()
    _UpdatePlane  rva=0x1FCCE30  void _UpdatePlane()
    _UpdateMeshIndex  rva=0x1FCCCB0  void _UpdateMeshIndex()
    _UpdateCurrentMaterialList  rva=0x1FCBB70  void _UpdateCurrentMaterialList()
    _UpdateCurrentMaterial  rva=0x1FCCB30  void _UpdateCurrentMaterial()
    _UpdateVertexColor  rva=0x1FCD950  void _UpdateVertexColor()
    _UpdateVertexPosition  rva=0x1FCDC00  void _UpdateVertexPosition()
    _UpdateUVParameter  rva=0x1FCD310  void _UpdateUVParameter()
    _UpdateBlurParameter  rva=0x1FCB990  void _UpdateBlurParameter()
    _UpdateMeshRendererMaterial  rva=0x1FCCD60  void _UpdateMeshRendererMaterial()
    _UpdateMesh  rva=0x1FCCDC0  void _UpdateMesh()
    _ResetTime  rva=0x1FCAEA0  void _ResetTime()
    _UpdateEnableRenderer  rva=0x1FCCB80  void _UpdateEnableRenderer(bool enable)
    _UpdateSortOrder  rva=0x1FCD290  void _UpdateSortOrder()
    _UpdateSortLayer  rva=0x1FCD220  void _UpdateSortLayer()
    _UpdateStencilRefBase  rva=0x1FCD2F0  void _UpdateStencilRefBase()
    _UpdateStencilCompareFuncBase  rva=0x1FCD2F0  void _UpdateStencilCompareFuncBase()
    _SetGrayscaleBase  rva=0x1FCB070  void _SetGrayscaleBase(bool enable)
    SetUV  rva=0x1FC92F0  void SetUV(UnityEngine.Vector2 value, AnUVValueTypes target, bool alpha, bool updateMaterial)
    SetVertexColor  rva=0x1FC93A0  void SetVertexColor(int index, UnityEngine.Color color)
    SetOuterTexture  rva=0x1FC8CF0  void SetOuterTexture(UnityEngine.Texture colorTexture, UnityEngine.Texture alphaTexture, bool keepUV, bool keepSize, float width, float height, float offsetX, float offsetY, bool keepCenter, float uvSizeX, float uvSizeY, float uvOffsetX, float uvOffsetY, bool uvRotated)
    SetOuterTextureFromMeshParameter  rva=0x1FC8A90  void SetOuterTextureFromMeshParameter(string textureName, AnMeshParameter meshParameter, bool keepSize, float width, float height, float offsetX, float offsetY, bool keepCenter)
    SetFill  rva=0x1FC8A60  void SetFill(float fillValue, AnFillType fillType)
    SetBlurQuality  rva=0x1FC8A30  void SetBlurQuality(int blurQuality, int blurPrecision, bool affectChildren)
    _UpdateScreenSize  rva=0x1FCD180  void _UpdateScreenSize()
    SetCurrentMaterials  rva=0x1EE7490  void SetCurrentMaterials(UnityEngine.Material[] materials)

## AnObject : AnimateToUnity.AnObjectBase  [plain]
  NOTE: TypeDefIndex 42732, dump line 762938. Runtime wrapper for a nested motion node (a child AnMotion container). Only 3 own fields (after AnObjectBase, starting 0x2B8). NOT a MonoBehaviour; authoring data is in AnObjectParameter.
  FIELDS:
    _objParam : AnObjectParameter
    _childMotion : AnMotion
    _existChildMotion : bool
  KEY METHODS:
    .ctor  rva=0x1FB8BE0  void .ctor(UnityEngine.GameObject gameObject)
    _CreateEditorData  rva=0x1FB8670  void _CreateEditorData(AnObjectParameterBase parameter, AnMotion parentMotion)
    _ApplyData  rva=0x1FB8460  void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)
    _CreateData  rva=0x1FB8550  void _CreateData()
    _FixData  rva=0x1FB8760  void _FixData()
    _Update  rva=0x1FB8B90  void _Update()
    _UpdateForce  rva=0x1FB89C0  void _UpdateForce()
    _UpdateColor  rva=0x1FB89A0  void _UpdateColor()
    _UpdateTransform  rva=0x1FB8B30  void _UpdateTransform(bool forceUpdate)
    _UpdateStencilRef  rva=0x1FB8AD0  void _UpdateStencilRef(bool affectChildren)
    _UpdateStencilCompareFunc  rva=0x1FB8A70  void _UpdateStencilCompareFunc(bool affectChildren)
    _SetGrayscaleBase  rva=0x1FB87C0  void _SetGrayscaleBase(bool enable)
    _ResetTime  rva=0x1FB8770  void _ResetTime()
    SetSortOffset  rva=0x1FB8280  void SetSortOffset(int sortOffset)
    SetSortLayer  rva=0x1FB8200  void SetSortLayer(string sortLayerName)
    SetTimeModeType  rva=0x1FB8410  void SetTimeModeType(AnTimeModeTypes timeModeType, bool affectChildren)
    SetMotionSpeed  rva=0x1FB81B0  void SetMotionSpeed(float speed, bool affectChildren)
    SetColliderThrough  rva=0x1FB80A0  void SetColliderThrough(bool through, bool affectChildren)
    SetColliderThicknessOffset  rva=0x1FB8020  void SetColliderThicknessOffset(float thicknessOffset, bool affectChildren)
    _UpdateColliderThickness  rva=0x1FB8820  void _UpdateColliderThickness(bool affectChildren)
    SetEnableCollider  rva=0x1FB80F0  void SetEnableCollider(bool enable, bool affectChildren)
    SetSubCollider  rva=0x1FB82F0  void SetSubCollider(UnityEngine.Collider subCollider, bool affectChildren)
    SetBlurQuality  rva=0x1FB7EE0  void SetBlurQuality(int blurQuality, int blurPrecision, bool affectChildren)
    SetBlurValue  rva=0x1FB7F90  void SetBlurValue(UnityEngine.Vector2 blurValue, bool affectChildren)
    _UpdateScreenSize  rva=0x1FB8A10  void _UpdateScreenSize()

## AnMeshParameter : AnimateToUnity.AnScriptableObject  [ScriptableObject]
  NOTE: ASSIGNED root type. AnimateToUnity namespace, TypeDefIndex 42743, dump line 763620. Serialized bundle asset (ScriptableObject). Typetree binds NAMESPACE 'AnimateToUnity' + class name 'AnMeshParameter' + field name/order. Inherited serialized field from AnScriptableObject: _id (string) comes FIRST in the typetree (base fields precede derived). The Hashtable field (_customMeshInfoParameterTable) is NOT Unity-serializable and will NOT appear in the typetree (runtime-built in _Initialize) — listed with isSerialized true only per the offset rule; exclude from the ported [Serializable]/typetree layout. Actual serialized order: _id, _customMeshInfoParameterList, _meshParameterGroupList, _initialized, _rootInstanceTable. Real data lives in _meshParameterGroupList (groups -> mesh infos with verts/uv) and _customMeshInfoParameterList.
  FIELDS:
    _customMeshInfoParameterList : List<AnimateToUnity.AnCustomMeshInfoParameter>
    _meshParameterGroupList : List<AnimateToUnity.AnMeshInfoParameterGroup>
    _customMeshInfoParameterTable : System.Collections.Hashtable
    _initialized : bool
    _rootInstanceTable : List<int>
  KEY METHODS:
    AddRoot  rva=0x1FC8060  void AddRoot(AnRoot root)
    _Initialize  rva=0x1FC8720  void _Initialize(bool isWriteAlphaChannel)
    _CreateMesh  rva=0x1FC81A0  bool _CreateMesh(string textureName, List<UnityEngine.Mesh> meshList, bool useCustomMesh, AnMeshInfoParameter meshInfo, UnityEngine.Mesh mesh)
    _GetCustomMeshInfoParam  rva=0x1FC8390  AnCustomMeshInfoParameter _GetCustomMeshInfoParam(string textureName)
    _GetMaterial  rva=0x1FC8470  bool _GetMaterial(string textureName, AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, bool useCustomMesh, UnityEngine.Material material)
    _Destroy  rva=0x1FC82A0  void _Destroy(AnRoot root)
    _SearchMesh  rva=0x1FC8920  bool _SearchMesh(string textureName, AnMeshInfoParameterGroup meshInfoParamGroup, AnMeshInfoParameter meshInfoParam)
    .ctor  rva=0x6EA790  void .ctor()

## AnMeshInfoParameterGroup : System.Object  [plain]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42742, dump line 763575. Plain [Serializable] data class nested in AnMeshParameter._meshParameterGroupList. Represents one texture-set/atlas and the list of mesh infos packed into it. NOTE: _meshParameter (0x10) is a BACK-REFERENCE up to the owning AnMeshParameter — would cause circular typetree recursion; almost certainly re-wired at runtime in _Initialize (treat as [NonSerialized] in the port). The two Hashtable fields (_meshInfoParameterTable, _materialTable) are NOT Unity-serializable runtime caches — exclude from typetree. Effective serialized order: _textureSetName, _textureSetSize, _textureSetColor(PPtr), _textureSetAlpha(PPtr), _textureSetColorFormat, _textureSetAlphaFormat, _textureCombinationType, _meshInfoParameterList, _isWriteAlphaChannel. Texture refs serialize as PPtr<Texture>.
  FIELDS:
    _meshParameter : AnimateToUnity.AnMeshParameter
    _textureSetName : string
    _textureSetSize : UnityEngine.Vector2
    _textureSetColor : UnityEngine.Texture
    _textureSetAlpha : UnityEngine.Texture
    _textureSetColorFormat : AnimateToUnity.AnColorTextureFormatTypes
    _textureSetAlphaFormat : AnimateToUnity.AnAlphaTextureFormatTypes
    _textureCombinationType : AnimateToUnity.AnTextureCombinationTypes
    _meshInfoParameterList : List<AnimateToUnity.AnMeshInfoParameter>
    _meshInfoParameterTable : System.Collections.Hashtable
    _materialTable : System.Collections.Hashtable
    _isWriteAlphaChannel : bool
  KEY METHODS:
    _Initialize  rva=0x1FC6DD0  void _Initialize(bool isWriteAlphaChannel)
    _CreateMesh  rva=0x1FC66B0  bool _CreateMesh(string textureName, List<UnityEngine.Mesh> meshList, bool useCustomMesh, AnMeshInfoParameter meshInfo, UnityEngine.Mesh mesh)
    _GetMaterial  rva=0x1FC6C00  bool _GetMaterial(string textureName, AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, bool useCustomMesh, UnityEngine.Material material)
    _CreateMaterial  rva=0x1FC5C50  void _CreateMaterial(AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, UnityEngine.Material material)
    _CreateCustomMeshMaterial  rva=0x1FC5300  void _CreateCustomMeshMaterial(UnityEngine.Texture colorTexture, UnityEngine.Texture alphaTexture, AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, UnityEngine.Material material)
    _Destroy  rva=0x1FC6880  void _Destroy()
    _SearchMesh  rva=0x1FC6FE0  bool _SearchMesh(string textureName, AnMeshInfoParameter meshInfoParam)
    .ctor  rva=0x1FC7270  void .ctor()

## AnMeshInfoParameter : System.Object  [plain]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42741, dump line 763525. Plain [Serializable] per-sprite mesh record (THIS is the mesh verts/UV/index payload). One entry per texture region inside a group's atlas. _size/_offset = quad size+offset (pixels), _uvSize/_uvOffset = atlas UV rect, _rotated = atlas-rotated-90 flag, _sliceRange (Vector4) = 9-slice borders for NineSlice meshType. _baseMesh / _baseCustomMesh are UnityEngine.Mesh PPtr refs (the actual triangle indices live in the Mesh asset, not here); _baseMeshVertices / _baseCustomMeshVertices are cached Vector3[] vertex arrays. UVs produced at runtime by _GetUVList (RVA 0x1FC7D50) from _uvOffset/_uvSize/_rotated. NOTE: _meshInfoParameterGroup (0x10) is a back-reference -> treat as [NonSerialized] (rewired in _Initialize) to avoid circular typetree recursion. Mesh refs serialize as PPtr<Mesh>; Vector3[] serialize as arrays.
  FIELDS:
    _meshInfoParameterGroup : AnimateToUnity.AnMeshInfoParameterGroup
    _textureName : string
    _fixTextureName : string
    _size : UnityEngine.Vector2
    _offset : UnityEngine.Vector2
    _uvSize : UnityEngine.Vector2
    _uvOffset : UnityEngine.Vector2
    _rotated : bool
    _meshType : AnimateToUnity.AnMeshTypes
    _sliceRange : UnityEngine.Vector4
    _baseMesh : UnityEngine.Mesh
    _baseMeshVertices : UnityEngine.Vector3[]
    _baseCustomMesh : UnityEngine.Mesh
    _baseCustomMeshVertices : UnityEngine.Vector3[]
  KEY METHODS:
    _Initialize  rva=0x1FC7EF0  void _Initialize()
    _CreateMesh  rva=0x1FC72D0  UnityEngine.Mesh _CreateMesh(List<UnityEngine.Mesh> meshList, bool useCustomMesh)
    _GetUVList  rva=0x1FC7D50  UnityEngine.Vector2[] _GetUVList()
    _Destroy  rva=0x1FC7B80  void _Destroy()
    .ctor  rva=0x1FC7F30  void .ctor()

## AnCustomMeshInfoParameter : System.Object  [plain]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42738, dump line 763401. Plain [Serializable] data class nested in AnMeshParameter._customMeshInfoParameterList. Per-texture override that replaces the default flat quad with a primitive (_primitiveMeshType) or an authored _customMesh, plus transform/UV offsets and margins. _meshParameter (0x10) is a back-reference -> treat as [NonSerialized]. _customMesh is PPtr<Mesh>; _textureColor/_textureAlpha are PPtr<Texture>. Booleans at 0x74-0x77 pack tightly (1 byte each).
  FIELDS:
    _meshParameter : AnimateToUnity.AnMeshParameter
    _textureName : string
    _primitiveMeshType : AnimateToUnity.AnPrimitiveMeshTypes
    _customMesh : UnityEngine.Mesh
    _textureColor : UnityEngine.Texture
    _textureAlpha : UnityEngine.Texture
    _positionOffset : UnityEngine.Vector3
    _rotateOffset : UnityEngine.Vector3
    _scaleOffset : UnityEngine.Vector3
    _uvPositionOffset : UnityEngine.Vector2
    _uvScaleOffset : UnityEngine.Vector2
    _cullingOn : bool
    _invertNormal : bool
    _keepMeshSize : bool
    _keepMeshAspect : bool
    _marginTop : float
    _marginButtom : float
    _marginRight : float
    _marginLeft : float
  KEY METHODS:
    .ctor  rva=0x1FC4910  void .ctor()

## AnMeshParameterGroup : System.Object  [plain]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42744, dump line 763644. RUNTIME container/aggregator (NOT a serialized bundle field of AnMeshParameter — distinct type, do NOT confuse with AnMeshInfoParameterGroup). Holds runtime lists of AnMeshParameter assets and the not-shared mesh/material caches. Included for completeness; the port can build it at runtime. _notSharedMaterialTable is a Hashtable cache.
  FIELDS:
    _meshParameterList : List<AnimateToUnity.AnMeshParameter>
    _notSharedMeshList : List<UnityEngine.Mesh>
    _notSharedMaterialTable : System.Collections.Hashtable
  KEY METHODS:
    _Initialize  rva=0x1EC5490  void _Initialize(bool isWriteAlpha)
    AddRoot  rva=0x1EC48A0  void AddRoot(AnRoot root)
    _CreateMesh  rva=0x1EC4BF0  bool _CreateMesh(string textureName, bool useCustomMesh, AnMeshInfoParameter meshInfo, UnityEngine.Mesh mesh)
    _GetMaterial  rva=0x1EC52E0  bool _GetMaterial(string textureName, AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, bool useCustomMesh, UnityEngine.Material material)
    _CloneMaterial  rva=0x1EC4950  bool _CloneMaterial(UnityEngine.Material baseMaterial, string id, UnityEngine.Material material)
    _Destroy  rva=0x1EC4D40  void _Destroy(AnRoot root)
    .ctor  rva=0x4883F0  void .ctor()

## AnMeshTypes : System.Enum  [enum]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42692, dump line 761883. int32 enum. Values sequential from 0 in declaration order (dump shows no explicit literals). Used by AnMeshInfoParameter._meshType.
  FIELDS:
    Normal : int (NOT-serialized)
    NineSlice : int (NOT-serialized)
    Mesh : int (NOT-serialized)
    Model : int (NOT-serialized)

## AnPrimitiveMeshTypes : System.Enum  [enum]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42704, dump line 762020. int32 enum, values 0..5 sequential. Used by AnCustomMeshInfoParameter._primitiveMeshType.
  FIELDS:
    None : int (NOT-serialized)
    Sphere : int (NOT-serialized)
    Cube : int (NOT-serialized)
    Ring : int (NOT-serialized)
    Cylinder : int (NOT-serialized)
    Plane : int (NOT-serialized)

## AnTextureCombinationTypes : System.Enum  [enum]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42701, dump line 761988. int32 enum, values 0..3. Used by AnMeshInfoParameterGroup._textureCombinationType. Describes how color+alpha textures combine.
  FIELDS:
    None : int (NOT-serialized)
    ColorRGB_And_AlphaR : int (NOT-serialized)
    ColorRGB_And_AlphaA : int (NOT-serialized)
    ColorRGBA : int (NOT-serialized)

## AnColorTextureFormatTypes : System.Enum  [enum]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42702, dump line 761999. int32 enum, values 0..3. Used by AnMeshInfoParameterGroup._textureSetColorFormat.
  FIELDS:
    Compress : int (NOT-serialized)
    RGB16Bit : int (NOT-serialized)
    RGB24Bit : int (NOT-serialized)
    None : int (NOT-serialized)

## AnAlphaTextureFormatTypes : System.Enum  [enum]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42703, dump line 762010. int32 enum, values 0..2. Used by AnMeshInfoParameterGroup._textureSetAlphaFormat.
  FIELDS:
    Compress : int (NOT-serialized)
    A8Bit : int (NOT-serialized)
    None : int (NOT-serialized)

## AnShaderTypes : System.Enum  [enum]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42679, dump line 761694. int32 enum, values 0..26 sequential. The An2U blend/shader-mode enum (the 'blend enum'). NOT a field on the mesh data classes but consumed by AnMeshParameter._GetMaterial/_CreateMaterial and AnMeshInfoParameterGroup material methods; needed for the material port.
  FIELDS:
    Normal : int (NOT-serialized)
    Add : int (NOT-serialized)
    Sub : int (NOT-serialized)
    Multiply : int (NOT-serialized)
    HardLight : int (NOT-serialized)
    Invert : int (NOT-serialized)
    Opaque : int (NOT-serialized)
    Mask : int (NOT-serialized)
    AlphaMask : int (NOT-serialized)
    AlphaMaskMultiply : int (NOT-serialized)
    Grayscale : int (NOT-serialized)
    StencilMask : int (NOT-serialized)
    StencilAlphaMask : int (NOT-serialized)
    ObjectMask : int (NOT-serialized)
    ObjectAlphaMask : int (NOT-serialized)
    Normal3D : int (NOT-serialized)
    Add3D : int (NOT-serialized)
    NormalBlur : int (NOT-serialized)
    AddBlur : int (NOT-serialized)
    MultiplyBlur : int (NOT-serialized)
    GrayscaleBlur : int (NOT-serialized)
    NormalHorizontalFade : int (NOT-serialized)
    NormalVerticalFade : int (NOT-serialized)
    NormalGradation : int (NOT-serialized)
    AddGradation : int (NOT-serialized)
    MultiplyGradation : int (NOT-serialized)
    GrayscaleGradation : int (NOT-serialized)

## AnStencilCompareFuncTypes : System.Enum  [enum]
  NOTE: AnimateToUnity namespace, TypeDefIndex 42705, dump line 762033. int32 enum, values 0..9 sequential. Consumed by the material/get-material methods of AnMeshParameter & AnMeshInfoParameterGroup (stencilCompareFunc args). Needed for the mesh->material port.
  FIELDS:
    None : int (NOT-serialized)
    Disabled : int (NOT-serialized)
    Never : int (NOT-serialized)
    Less : int (NOT-serialized)
    Equal : int (NOT-serialized)
    LessEqual : int (NOT-serialized)
    Greater : int (NOT-serialized)
    NotEqual : int (NOT-serialized)
    GreaterEqual : int (NOT-serialized)
    Always : int (NOT-serialized)


