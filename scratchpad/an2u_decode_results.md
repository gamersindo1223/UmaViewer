
=== AGENT a9193c8f6664b3d30 ===
{
  "classes": [
    {
      "className": "AnScriptableObject",
      "baseClass": "UnityEngine.ScriptableObject",
      "kind": "ScriptableObject",
      "notes": "AnimateToUnity namespace. Base of AnRootParameter. Single serialized instance field _id (string) at 0x18. Its own base is UnityEngine.ScriptableObject (a Unity type, not An*), so inheritance chain for serialized data stops here.",
      "fields": [
        {
          "name": "_id",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "get_ID",
          "rva": "0x484180",
          "signature": "string get_ID()"
        },
        {
          "name": "set_ID",
          "rva": "0x48A200",
          "signature": "void set_ID(string value)"
        },
        {
          "name": ".ctor",
          "rva": "0x70D820",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnRootParameter",
      "baseClass": "AnimateToUnity.AnScriptableObject",
      "kind": "ScriptableObject",
      "notes": "AnimateToUnity namespace (TypeDefIndex 42753). This is the root deserialized data the flash prefab carries. CRITICAL: Unity typetree binding => declaration ORDER + name + type below is authoritative. Inherited serialized field from base AnScriptableObject: _id (string) is serialized FIRST in the typetree (before _rootMotionID). All listed fields have real non-zero offsets = plain serialized instance fields. EXCEPTION: _fontNameFromCommonTable is a System.Collections.Hashtable which Unity does NOT serialize (it is built at runtime by _CreateFontNameFromCommonTable / _Initialize) — it is a real instance field but will NOT appear in the AssetBundle typetree; do not include it as a [SerializeField] in the port. Enum fields are backed by int in il2cpp: _stencilCompareFunc (AnStencilCompareFuncTypes), _screenCastType (AnScreenCastTypes). NOTE on the task description: this class itself does NOT directly hold mesh-parameter group(s) or a texture list as top-level fields — it holds ONE _motionParameterGroup (AnMotionParameterGroup, which in turn holds the per-object motion params) plus _localizeParameterList; mesh params and texture lists live inside the motion/object parameter sub-objects referenced through _motionParameterGroup. _layerIndex/_oneFrameTime/_baseScreenUsingSize have getters only (no setter) but are real stored instance fields (serialized).",
      "fields": [
        {
          "name": "_id",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_rootMotionID",
          "type": "string",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_layerName",
          "type": "string",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_sortLayerName",
          "type": "string",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_sortOffset",
          "type": "int",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_stencilRefOffset",
          "type": "int",
          "offset": "0x3C",
          "isSerialized": true
        },
        {
          "name": "_stencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes (enum:int)",
          "offset": "0x40",
          "isSerialized": true
        },
        {
          "name": "_depthOffset",
          "type": "float",
          "offset": "0x44",
          "isSerialized": true
        },
        {
          "name": "_scaleOffset",
          "type": "float",
          "offset": "0x48",
          "isSerialized": true
        },
        {
          "name": "_scaleValue",
          "type": "float",
          "offset": "0x4C",
          "isSerialized": true
        },
        {
          "name": "_drawTextLater",
          "type": "bool",
          "offset": "0x50",
          "isSerialized": true
        },
        {
          "name": "_baseFrameRate",
          "type": "float",
          "offset": "0x54",
          "isSerialized": true
        },
        {
          "name": "_baseNullSize",
          "type": "float",
          "offset": "0x58",
          "isSerialized": true
        },
        {
          "name": "_screenCastType",
          "type": "AnimateToUnity.AnScreenCastTypes (enum:int)",
          "offset": "0x5C",
          "isSerialized": true
        },
        {
          "name": "_baseCameraSize",
          "type": "float",
          "offset": "0x60",
          "isSerialized": true
        },
        {
          "name": "_fitScreen",
          "type": "bool",
          "offset": "0x64",
          "isSerialized": true
        },
        {
          "name": "_baseScreenSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x68",
          "isSerialized": true
        },
        {
          "name": "_baseScreenFixSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x70",
          "isSerialized": true
        },
        {
          "name": "_screenReferenceSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x78",
          "isSerialized": true
        },
        {
          "name": "_useCustomMesh",
          "type": "bool",
          "offset": "0x80",
          "isSerialized": true
        },
        {
          "name": "_colliderThickness",
          "type": "float",
          "offset": "0x84",
          "isSerialized": true
        },
        {
          "name": "_localizeParameterList",
          "type": "System.Collections.Generic.List<AnimateToUnity.AnRootLocalizeParameter>",
          "offset": "0x88",
          "isSerialized": true
        },
        {
          "name": "_motionParameterGroup",
          "type": "AnimateToUnity.AnMotionParameterGroup",
          "offset": "0x90",
          "isSerialized": true
        },
        {
          "name": "_layerIndex",
          "type": "int",
          "offset": "0x98",
          "isSerialized": true
        },
        {
          "name": "_oneFrameTime",
          "type": "float",
          "offset": "0x9C",
          "isSerialized": true
        },
        {
          "name": "_baseScreenUsingSize",
          "type": "UnityEngine.Vector2",
          "offset": "0xA0",
          "isSerialized": true
        },
        {
          "name": "_fontNameFromCommonTable",
          "type": "System.Collections.Hashtable",
          "offset": "0xA8",
          "isSerialized": false
        }
      ],
      "methods": [
        {
          "name": "get_RootMotionID",
          "rva": "0x484170",
          "signature": "string get_RootMotionID()"
        },
        {
          "name": "set_RootMotionID",
          "rva": "0x48B790",
          "signature": "void set_RootMotionID(string value)"
        },
        {
          "name": "get_LayerName",
          "rva": "0x484190",
          "signature": "string get_LayerName()"
        },
        {
          "name": "set_LayerName",
          "rva": "0x48B7B0",
          "signature": "void set_LayerName(string value)"
        },
        {
          "name": "get_SortLayerName",
          "rva": "0x4841A0",
          "signature": "string get_SortLayerName()"
        },
        {
          "name": "set_SortLayerName",
          "rva": "0x48B7A0",
          "signature": "void set_SortLayerName(string value)"
        },
        {
          "name": "get_SortOffset",
          "rva": "0x5E5490",
          "signature": "int get_SortOffset()"
        },
        {
          "name": "set_SortOffset",
          "rva": "0x5E54F0",
          "signature": "void set_SortOffset(int value)"
        },
        {
          "name": "get_StencilRefOffset",
          "rva": "0x718C50",
          "signature": "int get_StencilRefOffset()"
        },
        {
          "name": "set_StencilRefOffset",
          "rva": "0x718D50",
          "signature": "void set_StencilRefOffset(int value)"
        },
        {
          "name": "get_StencilCompareFunc",
          "rva": "0x650A40",
          "signature": "AnStencilCompareFuncTypes get_StencilCompareFunc()"
        },
        {
          "name": "set_StencilCompareFunc",
          "rva": "0x650B00",
          "signature": "void set_StencilCompareFunc(AnStencilCompareFuncTypes value)"
        },
        {
          "name": "get_DepthOffset",
          "rva": "0x840A20",
          "signature": "float get_DepthOffset()"
        },
        {
          "name": "set_DepthOffset",
          "rva": "0x840BB0",
          "signature": "void set_DepthOffset(float value)"
        },
        {
          "name": "get_ScaleOffset",
          "rva": "0x1EA98F0",
          "signature": "float get_ScaleOffset()"
        },
        {
          "name": "set_ScaleOffset",
          "rva": "0x1EA9A80",
          "signature": "void set_ScaleOffset(float value)"
        },
        {
          "name": "get_ScaleValue",
          "rva": "0x19EEA00",
          "signature": "float get_ScaleValue()"
        },
        {
          "name": "set_ScaleValue",
          "rva": "0x1EA9A70",
          "signature": "void set_ScaleValue(float value)"
        },
        {
          "name": "get_ColliderThickness",
          "rva": "0x7D66E0",
          "signature": "float get_ColliderThickness()"
        },
        {
          "name": "set_ColliderThickness",
          "rva": "0x1ECA470",
          "signature": "void set_ColliderThickness(float value)"
        },
        {
          "name": "get_DrawTextLater",
          "rva": "0x6E9E30",
          "signature": "bool get_DrawTextLater()"
        },
        {
          "name": "set_DrawTextLater",
          "rva": "0x8DFB50",
          "signature": "void set_DrawTextLater(bool value)"
        },
        {
          "name": "get_BaseScreenSize",
          "rva": "0x1ECA410",
          "signature": "Vector2 get_BaseScreenSize()"
        },
        {
          "name": "set_BaseScreenSize",
          "rva": "0x5FAF10",
          "signature": "void set_BaseScreenSize(Vector2 value)"
        },
        {
          "name": "get_BaseScreenFixSize",
          "rva": "0x1ECA3F0",
          "signature": "Vector2 get_BaseScreenFixSize()"
        },
        {
          "name": "set_BaseScreenFixSize",
          "rva": "0x5EC1D0",
          "signature": "void set_BaseScreenFixSize(Vector2 value)"
        },
        {
          "name": "get_BaseScreenUsingSize",
          "rva": "0x1ECA430",
          "signature": "Vector2 get_BaseScreenUsingSize()"
        },
        {
          "name": "set_BaseScreenUsingSize",
          "rva": "0x6441E0",
          "signature": "void set_BaseScreenUsingSize(Vector2 value)"
        },
        {
          "name": "get_ScreenReferenceSize",
          "rva": "0x1ECA450",
          "signature": "Vector2 get_ScreenReferenceSize()"
        },
        {
          "name": "set_ScreenReferenceSize",
          "rva": "0x6294B0",
          "signature": "void set_ScreenReferenceSize(Vector2 value)"
        },
        {
          "name": "get_BaseFrameRate",
          "rva": "0x6E01F0",
          "signature": "float get_BaseFrameRate()"
        },
        {
          "name": "set_BaseFrameRate",
          "rva": "0x85DA40",
          "signature": "void set_BaseFrameRate(float value)"
        },
        {
          "name": "get_BaseNullSize",
          "rva": "0x1EAE2A0",
          "signature": "float get_BaseNullSize()"
        },
        {
          "name": "set_BaseNullSize",
          "rva": "0x1EAE6F0",
          "signature": "void set_BaseNullSize(float value)"
        },
        {
          "name": "get_ScreenCastType",
          "rva": "0x889DB0",
          "signature": "AnScreenCastTypes get_ScreenCastType()"
        },
        {
          "name": "set_ScreenCastType",
          "rva": "0x143F340",
          "signature": "void set_ScreenCastType(AnScreenCastTypes value)"
        },
        {
          "name": "get_BaseCameraSize",
          "rva": "0x85FE20",
          "signature": "float get_BaseCameraSize()"
        },
        {
          "name": "set_BaseCameraSize",
          "rva": "0x85FE50",
          "signature": "void set_BaseCameraSize(float value)"
        },
        {
          "name": "get_FitScreen",
          "rva": "0x5EB150",
          "signature": "bool get_FitScreen()"
        },
        {
          "name": "set_FitScreen",
          "rva": "0x5EC350",
          "signature": "void set_FitScreen(bool value)"
        },
        {
          "name": "get_UseCustomMesh",
          "rva": "0x7D66C0",
          "signature": "bool get_UseCustomMesh()"
        },
        {
          "name": "set_UseCustomMesh",
          "rva": "0x644260",
          "signature": "void set_UseCustomMesh(bool value)"
        },
        {
          "name": "get_LocalizeParameterList",
          "rva": "0x4D6EE0",
          "signature": "List<AnRootLocalizeParameter> get_LocalizeParameterList()"
        },
        {
          "name": "set_LocalizeParameterList",
          "rva": "0x4D6F40",
          "signature": "void set_LocalizeParameterList(List<AnRootLocalizeParameter> value)"
        },
        {
          "name": "get_MotionParameterGroup",
          "rva": "0x4D6380",
          "signature": "AnMotionParameterGroup get_MotionParameterGroup()"
        },
        {
          "name": "set_MotionParameterGroup",
          "rva": "0x4D66A0",
          "signature": "void set_MotionParameterGroup(AnMotionParameterGroup value)"
        },
        {
          "name": "get_LayerIndex",
          "rva": "0xFF1E90",
          "signature": "int get_LayerIndex()"
        },
        {
          "name": "get_OneFrameTime",
          "rva": "0x1EA9930",
          "signature": "float get_OneFrameTime()"
        },
        {
          "name": "_Initialize",
          "rva": "0x1ECA090",
          "signature": "void _Initialize()"
        },
        {
          "name": "_CreateFontNameFromCommonTable",
          "rva": "0x1EC9DD0",
          "signature": "void _CreateFontNameFromCommonTable()"
        },
        {
          "name": "_UseCommonFont",
          "rva": "0x1ECA140",
          "signature": "bool _UseCommonFont(string fontName)"
        },
        {
          "name": "_InitializeEditor",
          "rva": "0x1ECA060",
          "signature": "void _InitializeEditor()"
        },
        {
          "name": ".ctor",
          "rva": "0x1ECA2C0",
          "signature": "void .ctor()"
        }
      ]
    }
  ]
}

=== AGENT a724a172cf6092dc3 ===
{
  "classes": [
    {
      "className": "AnText",
      "baseClass": "AnimateToUnity.AnObjectBase",
      "kind": "plain",
      "notes": "Namespace AnimateToUnity. TypeDefIndex 42736, dump line 763219. NOT a MonoBehaviour/ScriptableObject — it is a plain runtime wrapper that drives a UnityEngine.TextMesh (main + shadow + outline list). Instance fields start at 0x2B8 (right after AnObjectBase ends at 0x2B0). The very first listed field NOSHARED_SUB_MATERIAL_ID has offset 0x0 -> it is a static/const string, NOT a serialized instance field. SETUP path: .ctor(GameObject) 0x1FD53B0 -> _ApplyData 0x1FCED50 -> _CreateData 0x1FCFFF0 -> _CreateTextMesh 0x1FD0CF0 (creates the TextMesh objects/renderers) -> _CreateMaterial 0x1FD0560 -> _FixData 0x1FD1A50. PER-FRAME path: _UpdateFirst 0x1FD2CF0; _UpdateColor 0x1FB89A0 (the per-frame base color, shared RVA with AnPlane._UpdateColor); _UpdateTextColor 0x1FD3F50 + _UpdateTextColorOffset 0x1FD3C20 -> _ApplyTextColorAndTextColorOffset 0x1FCEE40 (compose final text/shadow/outline colors incl. alpha); _SetShaderValue(mat,target,applyGradation) 0x1FD25D0 + _SetShaderParameter 0x1FD23F0 push color/alpha to material; _UpdateGradation 0x1FD2EA0 / _UpdateGradationLater 0x1FD2DE0 drive the GradationInfo start/end vertex color+alpha. Per-frame alpha is carried inside the UnityEngine.Color fields (_textColor/_currentFixTextColor etc.) — there is no separate float alpha field. Public API setters: SetTextColor 0x1FCEBE0, SetTextShadow 0x1FCEC90, SetTextOutline 0x1FCEC70, SetOverrideGradationAlpha 0x1FCEB80, SetText 0x1FCECE0.",
      "fields": [
        {
          "name": "NOSHARED_SUB_MATERIAL_ID",
          "type": "string",
          "offset": "0x0",
          "isSerialized": false
        },
        {
          "name": "_textParam",
          "type": "AnimateToUnity.AnTextParameter",
          "offset": "0x2B8",
          "isSerialized": true
        },
        {
          "name": "_mainTextMesh",
          "type": "UnityEngine.TextMesh",
          "offset": "0x2C0",
          "isSerialized": true
        },
        {
          "name": "_shadowTextMesh",
          "type": "UnityEngine.TextMesh",
          "offset": "0x2C8",
          "isSerialized": true
        },
        {
          "name": "_outlineTextMeshList",
          "type": "List<UnityEngine.TextMesh>",
          "offset": "0x2D0",
          "isSerialized": true
        },
        {
          "name": "_mainTextMeshRenderer",
          "type": "UnityEngine.MeshRenderer",
          "offset": "0x2D8",
          "isSerialized": true
        },
        {
          "name": "_shadowTextMeshRenderer",
          "type": "UnityEngine.MeshRenderer",
          "offset": "0x2E0",
          "isSerialized": true
        },
        {
          "name": "_outlineTextMeshRendererList",
          "type": "List<UnityEngine.MeshRenderer>",
          "offset": "0x2E8",
          "isSerialized": true
        },
        {
          "name": "_textMeshFlags",
          "type": "int",
          "offset": "0x2F0",
          "isSerialized": true
        },
        {
          "name": "_text",
          "type": "string",
          "offset": "0x2F8",
          "isSerialized": true
        },
        {
          "name": "_fixText",
          "type": "string",
          "offset": "0x300",
          "isSerialized": true
        },
        {
          "name": "_fixTextWithoutRichText",
          "type": "string",
          "offset": "0x308",
          "isSerialized": true
        },
        {
          "name": "_fontSize",
          "type": "int",
          "offset": "0x310",
          "isSerialized": true
        },
        {
          "name": "_lineSpace",
          "type": "float",
          "offset": "0x314",
          "isSerialized": true
        },
        {
          "name": "_currentLinespace",
          "type": "float",
          "offset": "0x318",
          "isSerialized": true
        },
        {
          "name": "_textAnchor",
          "type": "UnityEngine.TextAnchor",
          "offset": "0x31C",
          "isSerialized": true
        },
        {
          "name": "_currentTextAnchor",
          "type": "UnityEngine.TextAnchor",
          "offset": "0x320",
          "isSerialized": true
        },
        {
          "name": "_textAlignment",
          "type": "UnityEngine.TextAlignment",
          "offset": "0x324",
          "isSerialized": true
        },
        {
          "name": "_currentTextAlignment",
          "type": "UnityEngine.TextAlignment",
          "offset": "0x328",
          "isSerialized": true
        },
        {
          "name": "_fontStyle",
          "type": "UnityEngine.FontStyle",
          "offset": "0x32C",
          "isSerialized": true
        },
        {
          "name": "_tabSize",
          "type": "float",
          "offset": "0x330",
          "isSerialized": true
        },
        {
          "name": "_currentTabSize",
          "type": "float",
          "offset": "0x334",
          "isSerialized": true
        },
        {
          "name": "_textOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x338",
          "isSerialized": true
        },
        {
          "name": "_currentTextOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x340",
          "isSerialized": true
        },
        {
          "name": "_textIconOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x348",
          "isSerialized": true
        },
        {
          "name": "_currentTextIconOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x350",
          "isSerialized": true
        },
        {
          "name": "_textIconSizeOffset",
          "type": "float",
          "offset": "0x358",
          "isSerialized": true
        },
        {
          "name": "_currentTextIconSizeOffset",
          "type": "float",
          "offset": "0x35C",
          "isSerialized": true
        },
        {
          "name": "_currentTextRange",
          "type": "UnityEngine.Vector2",
          "offset": "0x360",
          "isSerialized": true
        },
        {
          "name": "_useFit",
          "type": "bool",
          "offset": "0x368",
          "isSerialized": true
        },
        {
          "name": "_currentUseFit",
          "type": "bool",
          "offset": "0x369",
          "isSerialized": true
        },
        {
          "name": "_useWrap",
          "type": "bool",
          "offset": "0x36A",
          "isSerialized": true
        },
        {
          "name": "_currentUseWrap",
          "type": "bool",
          "offset": "0x36B",
          "isSerialized": true
        },
        {
          "name": "_isOverRange",
          "type": "bool",
          "offset": "0x36C",
          "isSerialized": true
        },
        {
          "name": "_textColor",
          "type": "UnityEngine.Color",
          "offset": "0x370",
          "isSerialized": true
        },
        {
          "name": "_currentFixTextColor",
          "type": "UnityEngine.Color",
          "offset": "0x380",
          "isSerialized": true
        },
        {
          "name": "_prevFixTextColor",
          "type": "UnityEngine.Color",
          "offset": "0x390",
          "isSerialized": true
        },
        {
          "name": "_isColorOffsetChangeFlag",
          "type": "bool",
          "offset": "0x3A0",
          "isSerialized": true
        },
        {
          "name": "_shadowColor",
          "type": "UnityEngine.Color",
          "offset": "0x3A4",
          "isSerialized": true
        },
        {
          "name": "_currentFixShadowColor",
          "type": "UnityEngine.Color",
          "offset": "0x3B4",
          "isSerialized": true
        },
        {
          "name": "_prevFixShadowColor",
          "type": "UnityEngine.Color",
          "offset": "0x3C4",
          "isSerialized": true
        },
        {
          "name": "_shadowOffset",
          "type": "float",
          "offset": "0x3D4",
          "isSerialized": true
        },
        {
          "name": "_shadowAngle",
          "type": "float",
          "offset": "0x3D8",
          "isSerialized": true
        },
        {
          "name": "_outlineColor",
          "type": "UnityEngine.Color",
          "offset": "0x3DC",
          "isSerialized": true
        },
        {
          "name": "_currentFixOutlineColor",
          "type": "UnityEngine.Color",
          "offset": "0x3EC",
          "isSerialized": true
        },
        {
          "name": "_prevFixOutlineColor",
          "type": "UnityEngine.Color",
          "offset": "0x3FC",
          "isSerialized": true
        },
        {
          "name": "_outlineQuality",
          "type": "int",
          "offset": "0x40C",
          "isSerialized": true
        },
        {
          "name": "_outlineOffset",
          "type": "float",
          "offset": "0x410",
          "isSerialized": true
        },
        {
          "name": "_isMaterialShared",
          "type": "bool",
          "offset": "0x414",
          "isSerialized": true
        },
        {
          "name": "_isSubMaterialShared",
          "type": "bool",
          "offset": "0x415",
          "isSerialized": true
        },
        {
          "name": "_singleSharedMaterialList",
          "type": "UnityEngine.Material[]",
          "offset": "0x418",
          "isSerialized": true
        },
        {
          "name": "_singleNotSharedMaterialList",
          "type": "UnityEngine.Material[]",
          "offset": "0x420",
          "isSerialized": true
        },
        {
          "name": "_notSharedMaterialList",
          "type": "UnityEngine.Material[]",
          "offset": "0x428",
          "isSerialized": true
        },
        {
          "name": "_sharedMaterial",
          "type": "UnityEngine.Material",
          "offset": "0x430",
          "isSerialized": true
        },
        {
          "name": "_sharedSubMaterial",
          "type": "UnityEngine.Material",
          "offset": "0x438",
          "isSerialized": true
        },
        {
          "name": "_notSharedMaterial",
          "type": "UnityEngine.Material",
          "offset": "0x440",
          "isSerialized": true
        },
        {
          "name": "_notSharedSubMaterial",
          "type": "UnityEngine.Material",
          "offset": "0x448",
          "isSerialized": true
        },
        {
          "name": "_isNormalText",
          "type": "bool",
          "offset": "0x450",
          "isSerialized": true
        },
        {
          "name": "_isTextWithIcons",
          "type": "bool",
          "offset": "0x451",
          "isSerialized": true
        },
        {
          "name": "_isTextWithRichColor",
          "type": "bool",
          "offset": "0x452",
          "isSerialized": true
        },
        {
          "name": "_isMaterialForceUpdate",
          "type": "bool",
          "offset": "0x453",
          "isSerialized": true
        },
        {
          "name": "_fontMaterialTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x458",
          "isSerialized": true
        },
        {
          "name": "_fontIconMaterialTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x460",
          "isSerialized": true
        },
        {
          "name": "_gradationInfo",
          "type": "GradationInfo",
          "offset": "0x468",
          "isSerialized": true
        },
        {
          "name": "_existGradation",
          "type": "bool",
          "offset": "0x470",
          "isSerialized": true
        },
        {
          "name": "_gradationChanged",
          "type": "bool",
          "offset": "0x471",
          "isSerialized": true
        },
        {
          "name": "_tempString00",
          "type": "string",
          "offset": "0x478",
          "isSerialized": true
        },
        {
          "name": "_tempString01",
          "type": "string",
          "offset": "0x480",
          "isSerialized": true
        },
        {
          "name": "_tempString02",
          "type": "string",
          "offset": "0x488",
          "isSerialized": true
        },
        {
          "name": "_textVisibleFlag",
          "type": "bool",
          "offset": "0x490",
          "isSerialized": true
        },
        {
          "name": "_subId",
          "type": "string",
          "offset": "0x498",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": ".ctor",
          "rva": "0x1FD53B0",
          "signature": "void .ctor(UnityEngine.GameObject gameObject)"
        },
        {
          "name": "_ApplyData",
          "rva": "0x1FCED50",
          "signature": "void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_CreateData",
          "rva": "0x1FCFFF0",
          "signature": "void _CreateData()"
        },
        {
          "name": "_CreateTextMesh",
          "rva": "0x1FD0CF0",
          "signature": "void _CreateTextMesh() — SETUP: instantiates main/shadow/outline TextMesh + MeshRenderers"
        },
        {
          "name": "_FixData",
          "rva": "0x1FD1A50",
          "signature": "void _FixData()"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1FD2CF0",
          "signature": "void _UpdateFirst() — per-frame pre pass"
        },
        {
          "name": "_UpdateColor",
          "rva": "0x1FB89A0",
          "signature": "void _UpdateColor() — per-frame base color/alpha (shared RVA with AnPlane._UpdateColor)"
        },
        {
          "name": "_UpdateTransform",
          "rva": "0x1FB8B30",
          "signature": "void _UpdateTransform(bool forceUpdate)"
        },
        {
          "name": "_UpdateText",
          "rva": "0x1FD4FD0",
          "signature": "void _UpdateText()"
        },
        {
          "name": "_UpdateIconSizeText",
          "rva": "0x1FD2EF0",
          "signature": "void _UpdateIconSizeText()"
        },
        {
          "name": "_UpdateTextMesh",
          "rva": "0x1FD44C0",
          "signature": "void _UpdateTextMesh()"
        },
        {
          "name": "_UpdateTextStyle",
          "rva": "0x1FD4930",
          "signature": "void _UpdateTextStyle()"
        },
        {
          "name": "_UpdatePosition",
          "rva": "0x1FD3390",
          "signature": "void _UpdatePosition()"
        },
        {
          "name": "_UpdateTextColor",
          "rva": "0x1FD3F50",
          "signature": "void _UpdateTextColor() — PER-FRAME COLOR: text/shadow/outline color"
        },
        {
          "name": "_UpdateTextColorOffset",
          "rva": "0x1FD3C20",
          "signature": "void _UpdateTextColorOffset() — PER-FRAME COLOR OFFSET"
        },
        {
          "name": "_ApplyTextColorAndTextColorOffset",
          "rva": "0x1FCEE40",
          "signature": "void _ApplyTextColorAndTextColorOffset() — composes final color incl. alpha"
        },
        {
          "name": "_UpdateMaterial",
          "rva": "0x1FD3270",
          "signature": "void _UpdateMaterial()"
        },
        {
          "name": "_IsUpdateMaterial",
          "rva": "0x1FD1F60",
          "signature": "bool _IsUpdateMaterial()"
        },
        {
          "name": "_CreateMaterial",
          "rva": "0x1FD0560",
          "signature": "void _CreateMaterial() — SETUP: builds shared/notShared material lists"
        },
        {
          "name": "_SetShaderParameter",
          "rva": "0x1FD23F0",
          "signature": "void _SetShaderParameter()"
        },
        {
          "name": "_SetShaderValue",
          "rva": "0x1FD25D0",
          "signature": "void _SetShaderValue(UnityEngine.Material mat, AnTextTargetTypes target, bool applyGradation) — pushes color/alpha to material"
        },
        {
          "name": "_SetMaterialToTextMesh",
          "rva": "0x1FD21C0",
          "signature": "void _SetMaterialToTextMesh()"
        },
        {
          "name": "_UpdateEnableRenderer",
          "rva": "0x1FD2A40",
          "signature": "void _UpdateEnableRenderer(bool enable)"
        },
        {
          "name": "_UpdateSortLayer",
          "rva": "0x1FD3820",
          "signature": "void _UpdateSortLayer()"
        },
        {
          "name": "_UpdateSortOrder",
          "rva": "0x1FD3A00",
          "signature": "void _UpdateSortOrder()"
        },
        {
          "name": "_CheckGradation",
          "rva": "0x1FCF960",
          "signature": "void _CheckGradation()"
        },
        {
          "name": "_UpdateGradation",
          "rva": "0x1FD2EA0",
          "signature": "void _UpdateGradation() — per-frame gradient start/end vertex color+alpha"
        },
        {
          "name": "_UpdateGradationLater",
          "rva": "0x1FD2DE0",
          "signature": "void _UpdateGradationLater()"
        },
        {
          "name": "SetText",
          "rva": "0x1FCECE0",
          "signature": "void SetText(string text)"
        },
        {
          "name": "SetTextColor",
          "rva": "0x1FCEBE0",
          "signature": "void SetTextColor(UnityEngine.Color color)"
        },
        {
          "name": "SetTextShadow",
          "rva": "0x1FCEC90",
          "signature": "void SetTextShadow(UnityEngine.Color color, float offset, float angle)"
        },
        {
          "name": "SetTextOutline",
          "rva": "0x1FCEC70",
          "signature": "void SetTextOutline(UnityEngine.Color color, float offset)"
        },
        {
          "name": "SetOverrideGradationAlpha",
          "rva": "0x1FCEB80",
          "signature": "void SetOverrideGradationAlpha(bool enable, float overrideAlpha)"
        },
        {
          "name": "_Destroy",
          "rva": "0x1FD14C0",
          "signature": "void _Destroy()"
        }
      ]
    },
    {
      "className": "AnObjectBase",
      "baseClass": "AnimateToUnity.AnBase",
      "kind": "plain",
      "notes": "Namespace AnimateToUnity. TypeDefIndex 42733, dump line 762977. Direct base of AnText (and AnPlane). Plain runtime class. All listed fields are real instance fields (offsets 0x138..0x2B0); none are static/const. These offsets continue from AnBase (whose last instance field is at 0x130). Inherited by AnText so all are part of the port's state. Per-frame color update entry _UpdateColor 0x1FB56E0 (AnText overrides it). Note _baseColor/_baseColorOffset carry alpha; SetBaseAlpha 0x1FB3000 / SetBaseAlphaOffset 0x1FB2FC0.",
      "fields": [
        {
          "name": "_parentMotion",
          "type": "AnimateToUnity.AnMotion",
          "offset": "0x138",
          "isSerialized": true
        },
        {
          "name": "_parameter",
          "type": "AnimateToUnity.AnObjectParameterBase",
          "offset": "0x140",
          "isSerialized": true
        },
        {
          "name": "_objectIndex",
          "type": "int",
          "offset": "0x148",
          "isSerialized": true
        },
        {
          "name": "_offsetObject",
          "type": "UnityEngine.GameObject",
          "offset": "0x150",
          "isSerialized": true
        },
        {
          "name": "_offsetTransform",
          "type": "UnityEngine.Transform",
          "offset": "0x158",
          "isSerialized": true
        },
        {
          "name": "_existOffsetObject",
          "type": "bool",
          "offset": "0x160",
          "isSerialized": true
        },
        {
          "name": "_blendModeType",
          "type": "AnimateToUnity.AnBlendModeTypes",
          "offset": "0x164",
          "isSerialized": true
        },
        {
          "name": "_existCollider",
          "type": "int",
          "offset": "0x168",
          "isSerialized": true
        },
        {
          "name": "_collider",
          "type": "UnityEngine.Collider",
          "offset": "0x170",
          "isSerialized": true
        },
        {
          "name": "_collider2D",
          "type": "UnityEngine.Collider2D",
          "offset": "0x178",
          "isSerialized": true
        },
        {
          "name": "_existSubCollider",
          "type": "int",
          "offset": "0x180",
          "isSerialized": true
        },
        {
          "name": "_subCollider",
          "type": "UnityEngine.Collider",
          "offset": "0x188",
          "isSerialized": true
        },
        {
          "name": "_basePlaceOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x190",
          "isSerialized": true
        },
        {
          "name": "_placeOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x19C",
          "isSerialized": true
        },
        {
          "name": "_placeScale",
          "type": "UnityEngine.Vector3",
          "offset": "0x1A8",
          "isSerialized": true
        },
        {
          "name": "_currentPosition",
          "type": "UnityEngine.Vector3",
          "offset": "0x1B4",
          "isSerialized": true
        },
        {
          "name": "_currentPositionOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x1C0",
          "isSerialized": true
        },
        {
          "name": "_currentRotate",
          "type": "UnityEngine.Vector3",
          "offset": "0x1CC",
          "isSerialized": true
        },
        {
          "name": "_currentScale",
          "type": "UnityEngine.Vector3",
          "offset": "0x1D8",
          "isSerialized": true
        },
        {
          "name": "_currentShear",
          "type": "UnityEngine.Vector2",
          "offset": "0x1E4",
          "isSerialized": true
        },
        {
          "name": "_prevPosition",
          "type": "UnityEngine.Vector3",
          "offset": "0x1EC",
          "isSerialized": true
        },
        {
          "name": "_prevPositionOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x1F8",
          "isSerialized": true
        },
        {
          "name": "_prevRotate",
          "type": "UnityEngine.Vector3",
          "offset": "0x204",
          "isSerialized": true
        },
        {
          "name": "_prevScale",
          "type": "UnityEngine.Vector3",
          "offset": "0x210",
          "isSerialized": true
        },
        {
          "name": "_prevShear",
          "type": "UnityEngine.Vector2",
          "offset": "0x21C",
          "isSerialized": true
        },
        {
          "name": "_currentShearCosSin",
          "type": "UnityEngine.Vector4",
          "offset": "0x224",
          "isSerialized": true
        },
        {
          "name": "_positionChanged",
          "type": "bool",
          "offset": "0x234",
          "isSerialized": true
        },
        {
          "name": "_positionOffsetChanged",
          "type": "bool",
          "offset": "0x235",
          "isSerialized": true
        },
        {
          "name": "_rotateChanged",
          "type": "bool",
          "offset": "0x236",
          "isSerialized": true
        },
        {
          "name": "_scaleChanged",
          "type": "bool",
          "offset": "0x237",
          "isSerialized": true
        },
        {
          "name": "_shearChanged",
          "type": "bool",
          "offset": "0x238",
          "isSerialized": true
        },
        {
          "name": "_positionKeyIndex",
          "type": "int[]",
          "offset": "0x240",
          "isSerialized": true
        },
        {
          "name": "_positionOffsetKeyIndex",
          "type": "int[]",
          "offset": "0x248",
          "isSerialized": true
        },
        {
          "name": "_rotateKeyIndex",
          "type": "int[]",
          "offset": "0x250",
          "isSerialized": true
        },
        {
          "name": "_scaleKeyIndex",
          "type": "int[]",
          "offset": "0x258",
          "isSerialized": true
        },
        {
          "name": "_shearKeyIndex",
          "type": "int[]",
          "offset": "0x260",
          "isSerialized": true
        },
        {
          "name": "_localDepthOffset",
          "type": "float",
          "offset": "0x268",
          "isSerialized": true
        },
        {
          "name": "_fixLocalDepthOffset",
          "type": "float",
          "offset": "0x26C",
          "isSerialized": true
        },
        {
          "name": "_baseColor",
          "type": "UnityEngine.Color",
          "offset": "0x270",
          "isSerialized": true
        },
        {
          "name": "_baseColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x280",
          "isSerialized": true
        },
        {
          "name": "_colorChanged",
          "type": "bool",
          "offset": "0x290",
          "isSerialized": true
        },
        {
          "name": "_colorOffsetChanged",
          "type": "bool",
          "offset": "0x291",
          "isSerialized": true
        },
        {
          "name": "_colorKeyIndex",
          "type": "int[]",
          "offset": "0x298",
          "isSerialized": true
        },
        {
          "name": "_colorOffsetKeyIndex",
          "type": "int[]",
          "offset": "0x2A0",
          "isSerialized": true
        },
        {
          "name": "_blurChanged",
          "type": "bool",
          "offset": "0x2A8",
          "isSerialized": true
        },
        {
          "name": "_blurValueKeyIndex",
          "type": "int[]",
          "offset": "0x2B0",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": ".ctor",
          "rva": "0x1FB79E0",
          "signature": "void .ctor(UnityEngine.GameObject gameObject)"
        },
        {
          "name": "_CreateEditorData",
          "rva": "0x1FB44A0",
          "signature": "void _CreateEditorData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_ApplyData",
          "rva": "0x1FB3380",
          "signature": "void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_CreateData",
          "rva": "0x1FB3E50",
          "signature": "void _CreateData()"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1FB5E10",
          "signature": "void _UpdateFirst()"
        },
        {
          "name": "_UpdateSecond",
          "rva": "0x1FB69A0",
          "signature": "void _UpdateSecond()"
        },
        {
          "name": "_UpdateVisible",
          "rva": "0x1FB7900",
          "signature": "void _UpdateVisible()"
        },
        {
          "name": "_UpdateColor",
          "rva": "0x1FB56E0",
          "signature": "void _UpdateColor() — base per-frame color/alpha (AnText overrides)"
        },
        {
          "name": "_UpdateTransform",
          "rva": "0x1FB6B70",
          "signature": "void _UpdateTransform(bool forceUpdate)"
        },
        {
          "name": "SetBaseColor",
          "rva": "0x1FB30B0",
          "signature": "void SetBaseColor(UnityEngine.Color value)"
        },
        {
          "name": "SetBaseAlpha",
          "rva": "0x1FB3000",
          "signature": "void SetBaseAlpha(float alpha)"
        },
        {
          "name": "SetBaseColorOffset",
          "rva": "0x1FB3040",
          "signature": "void SetBaseColorOffset(UnityEngine.Color value)"
        },
        {
          "name": "SetBaseAlphaOffset",
          "rva": "0x1FB2FC0",
          "signature": "void SetBaseAlphaOffset(float value)"
        }
      ]
    },
    {
      "className": "AnBase",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "Namespace AnimateToUnity. TypeDefIndex 42666, dump line 761355. Root of the An object hierarchy (NOT a MonoBehaviour/ScriptableObject — plain System.Object). Instance fields 0x10..0x130. The trailing _tempVector3_0.._tempVector4_0 fields have offsets restarting at 0x0/0xC/0x18/0x24/0x30/0x3C -> these are STATIC scratch buffers (shared temps), NOT instance fields, so isSerialized=false. _multiplyColor/_colorOffset/_currentColor/_currentColorOffset/_prevColor/_prevColorOffset carry the per-frame color+alpha state used by _UpdateColor; SetMultiplyAlpha 0x1F8EC40 / SetAlphaOffset 0x1F8EAA0.",
      "fields": [
        {
          "name": "_root",
          "type": "AnimateToUnity.AnRoot",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_id",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_gameObject",
          "type": "UnityEngine.GameObject",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_transform",
          "type": "UnityEngine.Transform",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_visible",
          "type": "bool",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_visibleInHierarchy",
          "type": "bool",
          "offset": "0x31",
          "isSerialized": true
        },
        {
          "name": "_isInTimeRange",
          "type": "bool",
          "offset": "0x32",
          "isSerialized": true
        },
        {
          "name": "_isResetTime",
          "type": "bool",
          "offset": "0x33",
          "isSerialized": true
        },
        {
          "name": "_objectType",
          "type": "AnimateToUnity.AnObjectTypes",
          "offset": "0x34",
          "isSerialized": true
        },
        {
          "name": "_updateFlag",
          "type": "bool",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_multiplyColor",
          "type": "UnityEngine.Color",
          "offset": "0x3C",
          "isSerialized": true
        },
        {
          "name": "_colorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x4C",
          "isSerialized": true
        },
        {
          "name": "_currentColor",
          "type": "UnityEngine.Color",
          "offset": "0x5C",
          "isSerialized": true
        },
        {
          "name": "_currentColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x6C",
          "isSerialized": true
        },
        {
          "name": "_prevColor",
          "type": "UnityEngine.Color",
          "offset": "0x7C",
          "isSerialized": true
        },
        {
          "name": "_prevColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x8C",
          "isSerialized": true
        },
        {
          "name": "_visibleByAlpha",
          "type": "bool",
          "offset": "0x9C",
          "isSerialized": true
        },
        {
          "name": "_blurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xA0",
          "isSerialized": true
        },
        {
          "name": "_currentBlurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xA8",
          "isSerialized": true
        },
        {
          "name": "_prevBlurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xB0",
          "isSerialized": true
        },
        {
          "name": "_blurPrecision",
          "type": "int",
          "offset": "0xB8",
          "isSerialized": true
        },
        {
          "name": "_currentBlurPrecision",
          "type": "int",
          "offset": "0xBC",
          "isSerialized": true
        },
        {
          "name": "_prevBlurPrecision",
          "type": "int",
          "offset": "0xC0",
          "isSerialized": true
        },
        {
          "name": "_blurQuality",
          "type": "int",
          "offset": "0xC4",
          "isSerialized": true
        },
        {
          "name": "_currentBlurQuality",
          "type": "int",
          "offset": "0xC8",
          "isSerialized": true
        },
        {
          "name": "_prevBlurQuality",
          "type": "int",
          "offset": "0xCC",
          "isSerialized": true
        },
        {
          "name": "_isGrayscale",
          "type": "bool",
          "offset": "0xD0",
          "isSerialized": true
        },
        {
          "name": "_prevIsGrayscale",
          "type": "bool",
          "offset": "0xD1",
          "isSerialized": true
        },
        {
          "name": "_layerName",
          "type": "string",
          "offset": "0xD8",
          "isSerialized": true
        },
        {
          "name": "_layerIndex",
          "type": "int",
          "offset": "0xE0",
          "isSerialized": true
        },
        {
          "name": "_sortOffset",
          "type": "int",
          "offset": "0xE4",
          "isSerialized": true
        },
        {
          "name": "_localSortOffset",
          "type": "int",
          "offset": "0xE8",
          "isSerialized": true
        },
        {
          "name": "_sortLayerName",
          "type": "string",
          "offset": "0xF0",
          "isSerialized": true
        },
        {
          "name": "_sortOrderIndex",
          "type": "int",
          "offset": "0xF8",
          "isSerialized": true
        },
        {
          "name": "_sortOrder",
          "type": "int",
          "offset": "0xFC",
          "isSerialized": true
        },
        {
          "name": "_sortOrderIndexForDrawTextLater",
          "type": "int",
          "offset": "0x100",
          "isSerialized": true
        },
        {
          "name": "_motionSpeed",
          "type": "float",
          "offset": "0x104",
          "isSerialized": true
        },
        {
          "name": "_enableCollider",
          "type": "bool",
          "offset": "0x108",
          "isSerialized": true
        },
        {
          "name": "_colliderThrough",
          "type": "bool",
          "offset": "0x109",
          "isSerialized": true
        },
        {
          "name": "_colliderThicknessOffset",
          "type": "float",
          "offset": "0x10C",
          "isSerialized": true
        },
        {
          "name": "_stencilRef",
          "type": "int",
          "offset": "0x110",
          "isSerialized": true
        },
        {
          "name": "_prevStencilRef",
          "type": "int",
          "offset": "0x114",
          "isSerialized": true
        },
        {
          "name": "_localStencilRefOffset",
          "type": "int",
          "offset": "0x118",
          "isSerialized": true
        },
        {
          "name": "_stencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x11C",
          "isSerialized": true
        },
        {
          "name": "_prevStencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x120",
          "isSerialized": true
        },
        {
          "name": "_localStencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x124",
          "isSerialized": true
        },
        {
          "name": "_timeModeType",
          "type": "AnimateToUnity.AnTimeModeTypes",
          "offset": "0x128",
          "isSerialized": true
        },
        {
          "name": "_onAfterUpdateFirst",
          "type": "System.Action",
          "offset": "0x130",
          "isSerialized": true
        },
        {
          "name": "_tempVector3_0",
          "type": "UnityEngine.Vector3",
          "offset": "0x0 (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_1",
          "type": "UnityEngine.Vector3",
          "offset": "0xC (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_2",
          "type": "UnityEngine.Vector3",
          "offset": "0x18 (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_3",
          "type": "UnityEngine.Vector3",
          "offset": "0x24 (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_4",
          "type": "UnityEngine.Vector3",
          "offset": "0x30 (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector4_0",
          "type": "UnityEngine.Vector4",
          "offset": "0x3C (static)",
          "isSerialized": false
        }
      ],
      "methods": [
        {
          "name": "_Update",
          "rva": "0x1F8EF50",
          "signature": "void _Update()"
        },
        {
          "name": "_UpdateForce",
          "rva": "0x1F8EDC0",
          "signature": "void _UpdateForce()"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1F8EDB0",
          "signature": "void _UpdateFirst()"
        },
        {
          "name": "_UpdateSecond",
          "rva": "0x1F8EE20",
          "signature": "void _UpdateSecond()"
        },
        {
          "name": "SetVisible",
          "rva": "0x1F8ECE0",
          "signature": "void SetVisible(bool visible)"
        },
        {
          "name": "SetMultiplyColor",
          "rva": "0x1F8EC80",
          "signature": "void SetMultiplyColor(UnityEngine.Color value)"
        },
        {
          "name": "SetMultiplyAlpha",
          "rva": "0x1F8EC40",
          "signature": "void SetMultiplyAlpha(float alpha)"
        },
        {
          "name": "SetColorOffset",
          "rva": "0x1F8EB10",
          "signature": "void SetColorOffset(UnityEngine.Color value)"
        },
        {
          "name": "SetAlphaOffset",
          "rva": "0x1F8EAA0",
          "signature": "void SetAlphaOffset(float value)"
        }
      ]
    },
    {
      "className": "GradationInfo",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "Global namespace (no namespace). TypeDefIndex 42735, dump line 763198. NOT an An* base — it is a small plain helper OWNED by AnText (field AnText._gradationInfo at 0x468). Included because it carries the per-frame gradient start/end vertex COLOR + ALPHA that AnText._UpdateGradation drives. Holds back-reference _parent (AnText) and two AnObjectBase endpoints. _enableOverrideGradationAlpha + _overrideGradationStartAlpha/_overrideGradationEndAlpha back AnText.SetOverrideGradationAlpha. All listed fields are real instance fields.",
      "fields": [
        {
          "name": "_parent",
          "type": "AnimateToUnity.AnText",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_gradationStart",
          "type": "AnimateToUnity.AnObjectBase",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_gradationEnd",
          "type": "AnimateToUnity.AnObjectBase",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_prevGradStartPosition",
          "type": "UnityEngine.Vector3",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_prevGradEndPosition",
          "type": "UnityEngine.Vector3",
          "offset": "0x34",
          "isSerialized": true
        },
        {
          "name": "_prevGradStartColor",
          "type": "UnityEngine.Color",
          "offset": "0x40",
          "isSerialized": true
        },
        {
          "name": "_prevGradEndColor",
          "type": "UnityEngine.Color",
          "offset": "0x50",
          "isSerialized": true
        },
        {
          "name": "_enableOverrideGradationAlpha",
          "type": "bool",
          "offset": "0x60",
          "isSerialized": true
        },
        {
          "name": "_overrideGradationStartAlpha",
          "type": "float",
          "offset": "0x64",
          "isSerialized": true
        },
        {
          "name": "_overrideGradationEndAlpha",
          "type": "float",
          "offset": "0x68",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": ".ctor",
          "rva": "0x1FD5B20",
          "signature": "void .ctor(AnText parent)"
        },
        {
          "name": "_ResetPrevValue",
          "rva": "0x1FD5740",
          "signature": "void _ResetPrevValue()"
        },
        {
          "name": "_Update",
          "rva": "0x1FD58C0",
          "signature": "void _Update() — per-frame gradient start/end color+alpha"
        },
        {
          "name": "_UpdateLater",
          "rva": "0x1FD5820",
          "signature": "void _UpdateLater()"
        }
      ]
    }
  ]
}

=== AGENT ad87d165c2d9c077b ===
{
  "classes": [
    {
      "className": "AnMotion",
      "baseClass": "AnimateToUnity.AnBase",
      "kind": "plain",
      "notes": "Runtime timeline-instance class (NOT a MonoBehaviour/ScriptableObject — it is a plain C# object wrapping a GameObject/Transform; the SERIALIZED asset data lives in AnMotionParameter). dump line 762761, TypeDefIndex 42730. Holds the live playback state for one motion: current/next label, current time, state (Playing/Pause), and the per-frame object-control lists. All listed fields are real instance fields (own offsets start at 0x138, after AnBase which ends at 0x130). The timeline model = labels (in/loop/out, from AnMotionParameter._labelParamList) + per-object keyframes (AnObjectParameterBase.*KeyParamList of AnKeyParameter). TIMELINE-RELEVANT METHODS captured in methods[]: Play(label) = SetMotionPlay overloads; core = _SetMotionPlayBase; SetCurrentTime = set_CurrentTime; Update = _UpdateFirst/_UpdateSecond/_UpdateTime/_UpdateState/_UpdateObjectControlInfoList. Interpolation itself is in AnKeyParameter._GetValue / GetInterpolatedDegreeValue.",
      "fields": [
        {
          "name": "_childGameObjectTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x138",
          "isSerialized": true
        },
        {
          "name": "_parameter",
          "type": "AnimateToUnity.AnMotionParameter",
          "offset": "0x140",
          "isSerialized": true
        },
        {
          "name": "_objectList",
          "type": "List<AnimateToUnity.AnObjectBase>",
          "offset": "0x148",
          "isSerialized": true
        },
        {
          "name": "_parentObject",
          "type": "AnimateToUnity.AnObject",
          "offset": "0x150",
          "isSerialized": true
        },
        {
          "name": "_existParentObject",
          "type": "bool",
          "offset": "0x158",
          "isSerialized": true
        },
        {
          "name": "_resetModeType",
          "type": "ResetModeTypes",
          "offset": "0x15C",
          "isSerialized": true
        },
        {
          "name": "_currentStateType",
          "type": "StateTypes",
          "offset": "0x160",
          "isSerialized": true
        },
        {
          "name": "_currentLabelName",
          "type": "string",
          "offset": "0x168",
          "isSerialized": true
        },
        {
          "name": "_currentLabelIndex",
          "type": "int",
          "offset": "0x170",
          "isSerialized": true
        },
        {
          "name": "_currentLabelTimeRange",
          "type": "UnityEngine.Vector2",
          "offset": "0x174",
          "isSerialized": true
        },
        {
          "name": "_nextLabelName",
          "type": "string",
          "offset": "0x180",
          "isSerialized": true
        },
        {
          "name": "_nextLabelIndex",
          "type": "int",
          "offset": "0x188",
          "isSerialized": true
        },
        {
          "name": "_allObjectControlInfoList",
          "type": "List<List<AnimateToUnity.AnObjectControlInfo>>",
          "offset": "0x190",
          "isSerialized": true
        },
        {
          "name": "_currentObjectControlInfoList",
          "type": "List<AnimateToUnity.AnObjectControlInfo>",
          "offset": "0x198",
          "isSerialized": true
        },
        {
          "name": "_labelActionStart",
          "type": "System.Action",
          "offset": "0x1A0",
          "isSerialized": true
        },
        {
          "name": "_labelActionLoop",
          "type": "System.Action",
          "offset": "0x1A8",
          "isSerialized": true
        },
        {
          "name": "_labelActionEnd",
          "type": "System.Action",
          "offset": "0x1B0",
          "isSerialized": true
        },
        {
          "name": "_existLabelActionStart",
          "type": "bool",
          "offset": "0x1B8",
          "isSerialized": true
        },
        {
          "name": "_existLabelActionLoop",
          "type": "bool",
          "offset": "0x1B9",
          "isSerialized": true
        },
        {
          "name": "_existLabelActionEnd",
          "type": "bool",
          "offset": "0x1BA",
          "isSerialized": true
        },
        {
          "name": "_labelFlActionStart",
          "type": "AnimateToUnity.AnAction",
          "offset": "0x1C0",
          "isSerialized": true
        },
        {
          "name": "_labelFlActionLoop",
          "type": "AnimateToUnity.AnAction",
          "offset": "0x1C8",
          "isSerialized": true
        },
        {
          "name": "_labelFlActionEnd",
          "type": "AnimateToUnity.AnAction",
          "offset": "0x1D0",
          "isSerialized": true
        },
        {
          "name": "_existLabelFlActionStart",
          "type": "bool",
          "offset": "0x1D8",
          "isSerialized": true
        },
        {
          "name": "_existLabelFlActionLoop",
          "type": "bool",
          "offset": "0x1D9",
          "isSerialized": true
        },
        {
          "name": "_existLabelFlActionEnd",
          "type": "bool",
          "offset": "0x1DA",
          "isSerialized": true
        },
        {
          "name": "_currentTime",
          "type": "float",
          "offset": "0x1DC",
          "isSerialized": true
        },
        {
          "name": "_prevTime",
          "type": "float",
          "offset": "0x1E0",
          "isSerialized": true
        },
        {
          "name": "_objectTime",
          "type": "float",
          "offset": "0x1E4",
          "isSerialized": true
        },
        {
          "name": "_objectTimeWithoutLastFrame",
          "type": "float",
          "offset": "0x1E8",
          "isSerialized": true
        },
        {
          "name": "_fixObjectTime",
          "type": "float",
          "offset": "0x1EC",
          "isSerialized": true
        },
        {
          "name": "_restCurrentTime",
          "type": "float",
          "offset": "0x1F0",
          "isSerialized": true
        },
        {
          "name": "_updateLowerFlag",
          "type": "bool",
          "offset": "0x1F4",
          "isSerialized": true
        },
        {
          "name": "_meshRenderList",
          "type": "UnityEngine.MeshRenderer[]",
          "offset": "0x1F8",
          "isSerialized": true
        },
        {
          "name": "_colliderList",
          "type": "UnityEngine.Collider[]",
          "offset": "0x200",
          "isSerialized": true
        },
        {
          "name": "_collider2DList",
          "type": "UnityEngine.Collider2D[]",
          "offset": "0x208",
          "isSerialized": true
        },
        {
          "name": "_tempTransformList",
          "type": "UnityEngine.Transform[]",
          "offset": "0x210",
          "isSerialized": true
        },
        {
          "name": "_tempChildBaseList",
          "type": "List<AnimateToUnity.AnBase>",
          "offset": "0x218",
          "isSerialized": true
        },
        {
          "name": "_childBaseList",
          "type": "AnimateToUnity.AnBase[]",
          "offset": "0x220",
          "isSerialized": true
        },
        {
          "name": "_existStencilRefCountUp",
          "type": "bool",
          "offset": "0x228",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": ".ctor",
          "rva": "0x1FB2A70",
          "signature": "void .ctor(UnityEngine.GameObject gameObject)"
        },
        {
          "name": "get_Parameter",
          "rva": "0x1EC9140",
          "signature": "AnMotionParameter get_Parameter()"
        },
        {
          "name": "_CreateEditorData",
          "rva": "0x1FB0A20",
          "signature": "void _CreateEditorData(AnMotionParameter parameter, AnObject parentObject, AnRoot root)"
        },
        {
          "name": "_ApplyData",
          "rva": "0x1FAFD70",
          "signature": "void _ApplyData(AnMotionParameter parameter, AnObject parentObject, AnRoot root)"
        },
        {
          "name": "_CreateData",
          "rva": "0x1FB05B0",
          "signature": "void _CreateData()"
        },
        {
          "name": "_FixData",
          "rva": "0x1FB0AC0",
          "signature": "void _FixData()"
        },
        {
          "name": "get_CurrentLabelName",
          "rva": "0x6BE0C0",
          "signature": "string get_CurrentLabelName()"
        },
        {
          "name": "get_CurrentLabelTimeRange",
          "rva": "0x1FB2CE0",
          "signature": "Vector2 get_CurrentLabelTimeRange()"
        },
        {
          "name": "get_CurrentLabelTimeLength",
          "rva": "0x1FB2CC0",
          "signature": "float get_CurrentLabelTimeLength()"
        },
        {
          "name": "get_CurrentLabelTime",
          "rva": "0x1FB2D00",
          "signature": "float get_CurrentLabelTime()"
        },
        {
          "name": "get_CurrentLabelFrame",
          "rva": "0x1FB2BD0",
          "signature": "int get_CurrentLabelFrame()"
        },
        {
          "name": "get_CurrentLabelNormalizeTime",
          "rva": "0x1FB2C90",
          "signature": "float get_CurrentLabelNormalizeTime()"
        },
        {
          "name": "get_CurrentState",
          "rva": "0x1FB2D30",
          "signature": "StateTypes get_CurrentState()"
        },
        {
          "name": "get_CurrentTime",
          "rva": "0x1ECF310",
          "signature": "float get_CurrentTime()"
        },
        {
          "name": "set_CurrentTime",
          "rva": "0x1ECF600",
          "signature": "void set_CurrentTime(float value)  // SetCurrentTime"
        },
        {
          "name": "get_ObjectTime",
          "rva": "0x1ECF2C0",
          "signature": "float get_ObjectTime()"
        },
        {
          "name": "get_FixObjectTime",
          "rva": "0x1ECF270",
          "signature": "float get_FixObjectTime()"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1FB19C0",
          "signature": "void _UpdateFirst()  // Update pass 1"
        },
        {
          "name": "_UpdateSecond",
          "rva": "0x1FB22E0",
          "signature": "void _UpdateSecond()  // Update pass 2"
        },
        {
          "name": "_UpdateState",
          "rva": "0x1FB2410",
          "signature": "void _UpdateState()"
        },
        {
          "name": "_UpdateTime",
          "rva": "0x1FB2630",
          "signature": "void _UpdateTime()"
        },
        {
          "name": "_UpdateObjectControlInfoList",
          "rva": "0x1FB2130",
          "signature": "void _UpdateObjectControlInfoList()"
        },
        {
          "name": "_UpdateColor",
          "rva": "0x1FB1630",
          "signature": "void _UpdateColor()"
        },
        {
          "name": "_UpdateVisible",
          "rva": "0x1FB2A00",
          "signature": "void _UpdateVisible()"
        },
        {
          "name": "_UpdateBlurValue",
          "rva": "0x1FB1360",
          "signature": "void _UpdateBlurValue()"
        },
        {
          "name": "_UpdateChildren",
          "rva": "0x1FB1450",
          "signature": "void _UpdateChildren()"
        },
        {
          "name": "_ResetTime",
          "rva": "0x1FB0E10",
          "signature": "void _ResetTime()"
        },
        {
          "name": "SetResetModeType",
          "rva": "0x1FAF7A0",
          "signature": "void SetResetModeType(ResetModeTypes resetModeType)"
        },
        {
          "name": "SetMotionPlay",
          "rva": "0x1FAF620",
          "signature": "void SetMotionPlay()  // Play(current/default)"
        },
        {
          "name": "SetMotionPlay",
          "rva": "0x1FAF480",
          "signature": "void SetMotionPlay(string labelName)  // Play(label)"
        },
        {
          "name": "SetMotionPlay",
          "rva": "0x1FAF4D0",
          "signature": "void SetMotionPlay(string labelName, float timeOffset)"
        },
        {
          "name": "SetMotionPlay",
          "rva": "0x1FAF550",
          "signature": "void SetMotionPlay(string labelName, int frameOffset)"
        },
        {
          "name": "SetMotionPlay",
          "rva": "0x1FAF530",
          "signature": "void SetMotionPlay(float time)"
        },
        {
          "name": "SetMotionPlay",
          "rva": "0x1FAF5D0",
          "signature": "void SetMotionPlay(int frame)"
        },
        {
          "name": "SetMotionPause",
          "rva": "0x1FAF450",
          "signature": "void SetMotionPause()"
        },
        {
          "name": "SetMotionPause",
          "rva": "0x1FAF350",
          "signature": "void SetMotionPause(string labelName)"
        },
        {
          "name": "SetMotionPause",
          "rva": "0x1FAF3F0",
          "signature": "void SetMotionPause(string labelName, float timeOffset)"
        },
        {
          "name": "SetMotionPause",
          "rva": "0x1FAF2C0",
          "signature": "void SetMotionPause(string labelName, int frameOffset)"
        },
        {
          "name": "SetMotionPause",
          "rva": "0x1FAF460",
          "signature": "void SetMotionPause(float time)"
        },
        {
          "name": "SetMotionPause",
          "rva": "0x1FAF3A0",
          "signature": "void SetMotionPause(int frame)"
        },
        {
          "name": "SetMotionReset",
          "rva": "0x1FAF630",
          "signature": "void SetMotionReset()"
        },
        {
          "name": "SetMotionStop",
          "rva": "0x1FAF770",
          "signature": "void SetMotionStop()"
        },
        {
          "name": "_SetMotionPlayBase",
          "rva": "0x1FB1170",
          "signature": "void _SetMotionPlayBase(float time, bool pause, bool resetByStartLabel)  // CORE play/seek entry"
        },
        {
          "name": "SetAction",
          "rva": "0x1FAEC90",
          "signature": "void SetAction(string labelName, System.Action action, AnMotionActionTypes actionType)"
        },
        {
          "name": "AddAction",
          "rva": "0x1FAE260",
          "signature": "void AddAction(string labelName, AnMotionActionTypes actionType, Action<object> action, object value, int id)"
        },
        {
          "name": "SetMotionSpeed",
          "rva": "0x1FAF690",
          "signature": "void SetMotionSpeed(float speed, bool children)"
        },
        {
          "name": "SetTimeModeType",
          "rva": "0x1FAFA50",
          "signature": "void SetTimeModeType(AnTimeModeTypes timeModeType, bool children)"
        }
      ]
    },
    {
      "className": "AnMotionParameter",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "Plain serialized data class (dump line 763677, TypeDefIndex 42746) — the AUTHORED timeline asset for one motion. This is the typetree-bound data. Field order/types below are the binding order. _labelParamList = the in/loop/out labels (AnLabelParameter[], each with _timeRange + _nextLabel forming the loop graph). The per-frame keyframes live one level down in _objectParamList -> AnObjectParameterBase.*KeyParamList (List<AnKeyParameter>). _labelIndexTable is a runtime-built Hashtable (likely NOT serialized in the bundle; rebuilt in _Initialize). The driver methods that map label+time into the AnMotion runtime are in methods[] (_SetCurrentLabel, _SetMotionLabelData, _UpdateMotionTime, _GetLabel/_GetLabelIndex).",
      "fields": [
        {
          "name": "_id",
          "type": "string",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_name",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_labelParamList",
          "type": "AnimateToUnity.AnLabelParameter[]",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_objectParamList",
          "type": "List<AnimateToUnity.AnObjectParameter>",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_planeParamList",
          "type": "List<AnimateToUnity.AnPlaneParameter>",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_textParamList",
          "type": "List<AnimateToUnity.AnTextParameter>",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_objcectParamBaseList",
          "type": "List<AnimateToUnity.AnObjectParameterBase>",
          "offset": "0x40",
          "isSerialized": true
        },
        {
          "name": "_labelIndexTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x48",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": ".ctor",
          "rva": "0x4883F0",
          "signature": "void .ctor()"
        },
        {
          "name": "_Initialize",
          "rva": "0x1EC6F80",
          "signature": "void _Initialize()  // builds _labelIndexTable + _objcectParamBaseList"
        },
        {
          "name": "_CreateHierarchy",
          "rva": "0x1EC62B0",
          "signature": "void _CreateHierarchy(AnRoot root, GameObject parentObject)"
        },
        {
          "name": "_ApplyData",
          "rva": "0x1EC5930",
          "signature": "void _ApplyData(AnObject parentObject, AnRoot root)"
        },
        {
          "name": "_CreateEditorData",
          "rva": "0x1EC6080",
          "signature": "void _CreateEditorData(AnObject parentObject, AnRoot root)"
        },
        {
          "name": "_CreateObjectParamBaseList",
          "rva": "0x1EC6620",
          "signature": "void _CreateObjectParamBaseList()"
        },
        {
          "name": "_UpdateMotionTime",
          "rva": "0x1EC7B90",
          "signature": "void _UpdateMotionTime(AnMotion motion)  // advances motion time within label, handles loop/next"
        },
        {
          "name": "_ExecuteAction",
          "rva": "0x1EC6C30",
          "signature": "bool _ExecuteAction(AnMotion motion, bool existFlag, System.Action action, bool playOneTime)"
        },
        {
          "name": "_ExecuteFlAction",
          "rva": "0x1EC6CA0",
          "signature": "bool _ExecuteFlAction(AnMotion motion, bool existFlag, AnAction flAction, bool playOneTime)"
        },
        {
          "name": "_GetLabel",
          "rva": "0x1EC6E80",
          "signature": "AnLabelParameter _GetLabel(string labelName)"
        },
        {
          "name": "_GetLabel",
          "rva": "0x1EC6E00",
          "signature": "AnLabelParameter _GetLabel(float time)"
        },
        {
          "name": "_GetLabelIndex",
          "rva": "0x1EC6D40",
          "signature": "int _GetLabelIndex(string labelName)"
        },
        {
          "name": "_ExistLabel",
          "rva": "0x1EC6D10",
          "signature": "bool _ExistLabel(string labelName)"
        },
        {
          "name": "_SetCurrentLabel",
          "rva": "0x1EC7340",
          "signature": "void _SetCurrentLabel(AnMotion motion, string labelName)"
        },
        {
          "name": "_SetCurrentLabel",
          "rva": "0x1EC7200",
          "signature": "void _SetCurrentLabel(AnMotion motion, float time)"
        },
        {
          "name": "_SetMotionLabelData",
          "rva": "0x1EC7AC0",
          "signature": "void _SetMotionLabelData(AnMotion motion, AnLabelParameter label, float time)"
        },
        {
          "name": "_SetMotionAction",
          "rva": "0x1EC7520",
          "signature": "void _SetMotionAction(AnMotion motion, string labelName)"
        },
        {
          "name": "_CreateAllObjectControlInfoList",
          "rva": "0x1EC5C00",
          "signature": "void _CreateAllObjectControlInfoList(AnMotion motion)"
        },
        {
          "name": "_SetCurrentObjectControlInfoList",
          "rva": "0x1EC7420",
          "signature": "void _SetCurrentObjectControlInfoList(AnMotion motion)"
        }
      ]
    },
    {
      "className": "AnBase",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "Base class of AnMotion (and AnObjectBase). dump line 761355, TypeDefIndex 42666. Plain runtime base — holds the shared per-object visual state (gameObject/transform refs, visibility, color/colorOffset, blur, layer/sort, stencil, collider, time-mode/speed). Inherited by AnMotion so the port needs these fields too. NOTE the offset list is unusual: the reference fields _root.._onAfterUpdateFirst run 0x10..0x130, then a SECOND block of temp scratch (_tempVector3_0.._tempVector4_0) is listed at 0x0..0x3C — the dumper shows these temps with low offsets (likely a struct/value-type sub-layout or [System.NonSerialized] scratch); treat the temp* fields as transient scratch, not asset data. AnMotion's own fields begin at 0x138.",
      "fields": [
        {
          "name": "_root",
          "type": "AnimateToUnity.AnRoot",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_id",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_gameObject",
          "type": "UnityEngine.GameObject",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_transform",
          "type": "UnityEngine.Transform",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_visible",
          "type": "bool",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_visibleInHierarchy",
          "type": "bool",
          "offset": "0x31",
          "isSerialized": true
        },
        {
          "name": "_isInTimeRange",
          "type": "bool",
          "offset": "0x32",
          "isSerialized": true
        },
        {
          "name": "_isResetTime",
          "type": "bool",
          "offset": "0x33",
          "isSerialized": true
        },
        {
          "name": "_objectType",
          "type": "AnimateToUnity.AnObjectTypes",
          "offset": "0x34",
          "isSerialized": true
        },
        {
          "name": "_updateFlag",
          "type": "bool",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_multiplyColor",
          "type": "UnityEngine.Color",
          "offset": "0x3C",
          "isSerialized": true
        },
        {
          "name": "_colorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x4C",
          "isSerialized": true
        },
        {
          "name": "_currentColor",
          "type": "UnityEngine.Color",
          "offset": "0x5C",
          "isSerialized": true
        },
        {
          "name": "_currentColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x6C",
          "isSerialized": true
        },
        {
          "name": "_prevColor",
          "type": "UnityEngine.Color",
          "offset": "0x7C",
          "isSerialized": true
        },
        {
          "name": "_prevColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x8C",
          "isSerialized": true
        },
        {
          "name": "_visibleByAlpha",
          "type": "bool",
          "offset": "0x9C",
          "isSerialized": true
        },
        {
          "name": "_blurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xA0",
          "isSerialized": true
        },
        {
          "name": "_currentBlurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xA8",
          "isSerialized": true
        },
        {
          "name": "_prevBlurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xB0",
          "isSerialized": true
        },
        {
          "name": "_blurPrecision",
          "type": "int",
          "offset": "0xB8",
          "isSerialized": true
        },
        {
          "name": "_currentBlurPrecision",
          "type": "int",
          "offset": "0xBC",
          "isSerialized": true
        },
        {
          "name": "_prevBlurPrecision",
          "type": "int",
          "offset": "0xC0",
          "isSerialized": true
        },
        {
          "name": "_blurQuality",
          "type": "int",
          "offset": "0xC4",
          "isSerialized": true
        },
        {
          "name": "_currentBlurQuality",
          "type": "int",
          "offset": "0xC8",
          "isSerialized": true
        },
        {
          "name": "_prevBlurQuality",
          "type": "int",
          "offset": "0xCC",
          "isSerialized": true
        },
        {
          "name": "_isGrayscale",
          "type": "bool",
          "offset": "0xD0",
          "isSerialized": true
        },
        {
          "name": "_prevIsGrayscale",
          "type": "bool",
          "offset": "0xD1",
          "isSerialized": true
        },
        {
          "name": "_layerName",
          "type": "string",
          "offset": "0xD8",
          "isSerialized": true
        },
        {
          "name": "_layerIndex",
          "type": "int",
          "offset": "0xE0",
          "isSerialized": true
        },
        {
          "name": "_sortOffset",
          "type": "int",
          "offset": "0xE4",
          "isSerialized": true
        },
        {
          "name": "_localSortOffset",
          "type": "int",
          "offset": "0xE8",
          "isSerialized": true
        },
        {
          "name": "_sortLayerName",
          "type": "string",
          "offset": "0xF0",
          "isSerialized": true
        },
        {
          "name": "_sortOrderIndex",
          "type": "int",
          "offset": "0xF8",
          "isSerialized": true
        },
        {
          "name": "_sortOrder",
          "type": "int",
          "offset": "0xFC",
          "isSerialized": true
        },
        {
          "name": "_sortOrderIndexForDrawTextLater",
          "type": "int",
          "offset": "0x100",
          "isSerialized": true
        },
        {
          "name": "_motionSpeed",
          "type": "float",
          "offset": "0x104",
          "isSerialized": true
        },
        {
          "name": "_enableCollider",
          "type": "bool",
          "offset": "0x108",
          "isSerialized": true
        },
        {
          "name": "_colliderThrough",
          "type": "bool",
          "offset": "0x109",
          "isSerialized": true
        },
        {
          "name": "_colliderThicknessOffset",
          "type": "float",
          "offset": "0x10C",
          "isSerialized": true
        },
        {
          "name": "_stencilRef",
          "type": "int",
          "offset": "0x110",
          "isSerialized": true
        },
        {
          "name": "_prevStencilRef",
          "type": "int",
          "offset": "0x114",
          "isSerialized": true
        },
        {
          "name": "_localStencilRefOffset",
          "type": "int",
          "offset": "0x118",
          "isSerialized": true
        },
        {
          "name": "_stencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x11C",
          "isSerialized": true
        },
        {
          "name": "_prevStencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x120",
          "isSerialized": true
        },
        {
          "name": "_localStencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x124",
          "isSerialized": true
        },
        {
          "name": "_timeModeType",
          "type": "AnimateToUnity.AnTimeModeTypes",
          "offset": "0x128",
          "isSerialized": true
        },
        {
          "name": "_onAfterUpdateFirst",
          "type": "System.Action",
          "offset": "0x130",
          "isSerialized": true
        },
        {
          "name": "_tempVector3_0",
          "type": "UnityEngine.Vector3",
          "offset": "0x0",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_1",
          "type": "UnityEngine.Vector3",
          "offset": "0xC",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_2",
          "type": "UnityEngine.Vector3",
          "offset": "0x18",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_3",
          "type": "UnityEngine.Vector3",
          "offset": "0x24",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_4",
          "type": "UnityEngine.Vector3",
          "offset": "0x30",
          "isSerialized": false
        },
        {
          "name": "_tempVector4_0",
          "type": "UnityEngine.Vector4",
          "offset": "0x3C",
          "isSerialized": false
        }
      ],
      "methods": [
        {
          "name": "_Update",
          "rva": "0x1F8EF50",
          "signature": "void _Update()"
        },
        {
          "name": "_UpdateForce",
          "rva": "0x1F8EDC0",
          "signature": "void _UpdateForce()"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1F8EDB0",
          "signature": "void _UpdateFirst()"
        },
        {
          "name": "_UpdateSecond",
          "rva": "0x1F8EE20",
          "signature": "void _UpdateSecond()"
        },
        {
          "name": "_ResetPrevValue",
          "rva": "0x1F8ED20",
          "signature": "void _ResetPrevValue()"
        },
        {
          "name": "SetVisible",
          "rva": "0x1F8ECE0",
          "signature": "void SetVisible(bool visible)"
        },
        {
          "name": "SetMotionSpeed",
          "rva": "0x1F8EC30",
          "signature": "void SetMotionSpeed(float speed, bool affectChildren)"
        },
        {
          "name": "SetTimeModeType",
          "rva": "0x1F8ECD0",
          "signature": "void SetTimeModeType(AnTimeModeTypes timeModeType, bool affectChildren)"
        }
      ]
    },
    {
      "className": "AnLabelParameter",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "TIMELINE LABEL data (in/loop/out marker). dump line 763480, TypeDefIndex 42740. Each label = a named time window (_timeRange = Vector2(startTime, endTime), seconds) plus _nextLabel/_nextIndex for the loop/transition graph (e.g. an 'in' label points next to 'loop', 'loop' points to itself or 'out'). _objectControlInfoParamList holds per-label child-motion control (start/stop/seek of nested AnObject child motions). The action Hashtables are runtime callback tables (start/loop/end + 'Fl' flash variants), built in _Initialize — not authored payload. This is the 'labels (in/loop/out)' half of the assigned timeline model.",
      "fields": [
        {
          "name": "_name",
          "type": "string",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_timeRange",
          "type": "UnityEngine.Vector2",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_nextLabel",
          "type": "string",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_objectControlInfoParamList",
          "type": "AnimateToUnity.AnObjectControlInfoParameter[]",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_Index",
          "type": "int",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_nextIndex",
          "type": "int",
          "offset": "0x34",
          "isSerialized": true
        },
        {
          "name": "_actionStartTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_actionLoopTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x40",
          "isSerialized": true
        },
        {
          "name": "_actionEndTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x48",
          "isSerialized": true
        },
        {
          "name": "_flActionStartTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x50",
          "isSerialized": true
        },
        {
          "name": "_flActionLoopTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x58",
          "isSerialized": true
        },
        {
          "name": "_flActionEndTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x60",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": ".ctor",
          "rva": "0x1FC52A0",
          "signature": "void .ctor()"
        },
        {
          "name": "_Initialize",
          "rva": "0x1FC5110",
          "signature": "void _Initialize()"
        }
      ]
    },
    {
      "className": "AnKeyParameter",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "PER-FRAME KEYFRAME data + the INTERPOLATION method (the second half of the timeline model). dump line 763466, TypeDefIndex 42739. _keyList = List<UnityEngine.Vector2> where each Vector2 packs (x = keyframe time/frame, y = channel value); _keyCount caches the count. One AnKeyParameter instance per animated channel; the channels live on AnObjectParameterBase as separate lists: _positionKeyParamList/_positionOffsetKeyParamList/_rotateKeyParamList/_scaleKeyParamList/_shearKeyParamList/_colorKeyParamList/_colorOffsetKeyParamList/_blurKeyParamList (each a List<AnKeyParameter>, indexed per Vector component). INTERPOLATION: _GetValue(float original, AnMotion motion, int startIndex, bool isStabilizeRotation) RVA 0x1FC4C40 evaluates the channel at the motion's current time (uses motion._objectTime / _fixObjectTime), returning the interpolated scalar; GetInterpolatedDegreeValue(deg1, deg2, ratio) RVA 0x1FC4B00 is the angle-aware lerp for rotation (shortest-arc). Decompile these two RVAs for the exact easing/lerp curve.",
      "fields": [
        {
          "name": "_keyList",
          "type": "List<UnityEngine.Vector2>",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_keyCount",
          "type": "int",
          "offset": "0x18",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": ".ctor",
          "rva": "0x4883F0",
          "signature": "void .ctor()"
        },
        {
          "name": "_GetValue",
          "rva": "0x1FC4C40",
          "signature": "float _GetValue(float original, AnMotion motion, int startIndex, bool isStabilizeRotation)  // KEYFRAME INTERPOLATION"
        },
        {
          "name": "GetInterpolatedDegreeValue",
          "rva": "0x1FC4B00",
          "signature": "float GetInterpolatedDegreeValue(float degreeVal1, float degreeVal2, float ratio)  // angle lerp"
        }
      ]
    },
    {
      "className": "ResetModeTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "Global-namespace enum (no AnimateToUnity prefix in dump, line 762742, TypeDefIndex 42728). int-backed. Used by AnMotion._resetModeType and AnObjectParameter._motionResetModeType. Values: ResetAll, None, ResetLabel (declaration order; underlying int values not shown in dump — verify ordinals from il2cpp metadata if exact int needed).",
      "fields": [
        {
          "name": "ResetAll",
          "type": "ResetModeTypes",
          "isSerialized": false
        },
        {
          "name": "None",
          "type": "ResetModeTypes",
          "isSerialized": false
        },
        {
          "name": "ResetLabel",
          "type": "ResetModeTypes",
          "isSerialized": false
        }
      ],
      "methods": []
    },
    {
      "className": "StateTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "Global-namespace enum (line 762752, TypeDefIndex 42729). int-backed. Used by AnMotion._currentStateType / get_CurrentState. Values: Playing, Pause.",
      "fields": [
        {
          "name": "Playing",
          "type": "StateTypes",
          "isSerialized": false
        },
        {
          "name": "Pause",
          "type": "StateTypes",
          "isSerialized": false
        }
      ],
      "methods": []
    },
    {
      "className": "AnMotionActionTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "AnimateToUnity enum (line 761914, TypeDefIndex 42695). int-backed. Selects which label-action table (start/loop/end) AnMotion.SetAction/AddAction/RemoveAction targets. Values: Start, Loop, End.",
      "fields": [
        {
          "name": "Start",
          "type": "AnimateToUnity.AnMotionActionTypes",
          "isSerialized": false
        },
        {
          "name": "Loop",
          "type": "AnimateToUnity.AnMotionActionTypes",
          "isSerialized": false
        },
        {
          "name": "End",
          "type": "AnimateToUnity.AnMotionActionTypes",
          "isSerialized": false
        }
      ],
      "methods": []
    }
  ]
}

=== AGENT ae2c41fd6d5053016 ===
{
  "classes": [
    {
      "className": "AnRoot",
      "baseClass": "AnimateToUnity.AnMonoBehaviour",
      "kind": "MonoBehaviour",
      "notes": "dump line 764182, TypeDefIndex 42756. Inheritance chain: AnRoot : AnMonoBehaviour : UnityEngine.MonoBehaviour (AnBase is NOT in this chain — it is the base of the data-node hierarchy AnObjectBase/AnMotion/etc.; reported separately because it was assigned). AnRoot is the runtime controller that builds the mesh/text/collider hierarchy from its AnRootParameter. IMPORTANT for typetree: although these are all public instance fields, most are RUNTIME state not persisted data — Hashtables (_dataTable/_meshRendererTable/_meshFilterTable/_colliderTable/_textMeshTable) are NOT Unity-serializable, and List<AnBase>/List<AnMotion>/List<AnObjectBase> hold plain (non-UnityEngine.Object, non-[Serializable]) runtime nodes so they won't round-trip either. The only field a bound AssetBundle MonoBehaviour realistically carries is _parameter (AnRootParameter, a referenced asset) and possibly _meshParameterGroup; everything else is rebuilt in _Initialize/_CreateHierarchy. NO Start/Play/Update/SetText/SetTexture/SetColor methods exist on AnRoot — lifecycle is Awake -> _Initialize -> _BootManager -> _CreateHierarchy/_Create*Table; per-frame work is _UpdateRoot(updateTime) -> _UpdateStart/_UpdateTime/_UpdateChildren/_UpdateVisible/_UpdateEnd. RVA 0x4929B0 is the shared empty/no-op stub (used for _UpdateInitialize and _Initialize_PostProcess => effectively abstract/unimplemented here). Generic Find* methods (FindComponent/Find/FindUI/FindAndInitUI) have RVA -1 (generic, not instantiated). _tempVector3_0 at 0x1E8 is a scratch working field.",
      "fields": [
        {
          "name": "_parameter",
          "type": "AnimateToUnity.AnRootParameter",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_meshParameterGroup",
          "type": "AnimateToUnity.AnMeshParameterGroup",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_rootMotion",
          "type": "AnimateToUnity.AnMotion",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_dataList",
          "type": "System.Collections.Generic.List<AnimateToUnity.AnBase>",
          "offset": "0x40",
          "isSerialized": true
        },
        {
          "name": "_motionList",
          "type": "System.Collections.Generic.List<AnimateToUnity.AnMotion>",
          "offset": "0x48",
          "isSerialized": true
        },
        {
          "name": "_objectList",
          "type": "System.Collections.Generic.List<AnimateToUnity.AnObjectBase>",
          "offset": "0x50",
          "isSerialized": true
        },
        {
          "name": "_finalizeTargetDataList",
          "type": "System.Collections.Generic.List<AnimateToUnity.AnBase>",
          "offset": "0x58",
          "isSerialized": true
        },
        {
          "name": "_currentCreateDataIndex",
          "type": "int",
          "offset": "0x60",
          "isSerialized": true
        },
        {
          "name": "_dataTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x68",
          "isSerialized": true
        },
        {
          "name": "_meshRendererTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x70",
          "isSerialized": true
        },
        {
          "name": "_meshFilterTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x78",
          "isSerialized": true
        },
        {
          "name": "_colliderTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x80",
          "isSerialized": true
        },
        {
          "name": "_textMeshTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x88",
          "isSerialized": true
        },
        {
          "name": "_transform",
          "type": "UnityEngine.Transform",
          "offset": "0x90",
          "isSerialized": true
        },
        {
          "name": "_topObject",
          "type": "UnityEngine.GameObject",
          "offset": "0x98",
          "isSerialized": true
        },
        {
          "name": "_topObjectTransform",
          "type": "UnityEngine.Transform",
          "offset": "0xA0",
          "isSerialized": true
        },
        {
          "name": "_topObjectCurrentLocalPosition",
          "type": "UnityEngine.Vector3",
          "offset": "0xA8",
          "isSerialized": true
        },
        {
          "name": "_topObjectCurrentLocalRotate",
          "type": "UnityEngine.Quaternion",
          "offset": "0xB4",
          "isSerialized": true
        },
        {
          "name": "_topObjectCurrentLocalScale",
          "type": "UnityEngine.Vector3",
          "offset": "0xC4",
          "isSerialized": true
        },
        {
          "name": "_parentObject",
          "type": "UnityEngine.GameObject",
          "offset": "0xD0",
          "isSerialized": true
        },
        {
          "name": "_parentObjectTransform",
          "type": "UnityEngine.Transform",
          "offset": "0xD8",
          "isSerialized": true
        },
        {
          "name": "_initializeFlag",
          "type": "bool",
          "offset": "0xE0",
          "isSerialized": true
        },
        {
          "name": "_isDestroy",
          "type": "bool",
          "offset": "0xE1",
          "isSerialized": true
        },
        {
          "name": "_selectedFlag",
          "type": "bool",
          "offset": "0xE2",
          "isSerialized": true
        },
        {
          "name": "_sortOrderInterval",
          "type": "int",
          "offset": "0xE4",
          "isSerialized": true
        },
        {
          "name": "_sortOrderCount",
          "type": "int",
          "offset": "0xE8",
          "isSerialized": true
        },
        {
          "name": "_sortOderCountForDrawTextLater",
          "type": "int",
          "offset": "0xEC",
          "isSerialized": true
        },
        {
          "name": "_defaultSortOffset",
          "type": "int",
          "offset": "0xF0",
          "isSerialized": true
        },
        {
          "name": "_defaultStencilRefOffset",
          "type": "int",
          "offset": "0xF4",
          "isSerialized": true
        },
        {
          "name": "_defaultStencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0xF8",
          "isSerialized": true
        },
        {
          "name": "_stencilRefInterval",
          "type": "int",
          "offset": "0xFC",
          "isSerialized": true
        },
        {
          "name": "_stencilRefCount",
          "type": "int",
          "offset": "0x100",
          "isSerialized": true
        },
        {
          "name": "_defaultDepthOffset",
          "type": "float",
          "offset": "0x104",
          "isSerialized": true
        },
        {
          "name": "_defaultScaleOffset",
          "type": "float",
          "offset": "0x108",
          "isSerialized": true
        },
        {
          "name": "_defaultScaleValue",
          "type": "float",
          "offset": "0x10C",
          "isSerialized": true
        },
        {
          "name": "_defaultColliderThickness",
          "type": "float",
          "offset": "0x110",
          "isSerialized": true
        },
        {
          "name": "_drawTextLater",
          "type": "bool",
          "offset": "0x114",
          "isSerialized": true
        },
        {
          "name": "_screenBaseRightPosition",
          "type": "UnityEngine.Vector2",
          "offset": "0x118",
          "isSerialized": true
        },
        {
          "name": "_screenBaseLeftPosition",
          "type": "UnityEngine.Vector2",
          "offset": "0x120",
          "isSerialized": true
        },
        {
          "name": "_screenBaseAspect",
          "type": "float",
          "offset": "0x128",
          "isSerialized": true
        },
        {
          "name": "_screenReferenceSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x12C",
          "isSerialized": true
        },
        {
          "name": "_screenReferenceFixSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x134",
          "isSerialized": true
        },
        {
          "name": "_screenReferenceAspect",
          "type": "float",
          "offset": "0x13C",
          "isSerialized": true
        },
        {
          "name": "_screenEdgeRightPosition",
          "type": "UnityEngine.Vector2",
          "offset": "0x140",
          "isSerialized": true
        },
        {
          "name": "_screenEdgeLeftPosition",
          "type": "UnityEngine.Vector2",
          "offset": "0x148",
          "isSerialized": true
        },
        {
          "name": "_screenEdgeSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x150",
          "isSerialized": true
        },
        {
          "name": "_screenEdgeAspect",
          "type": "float",
          "offset": "0x158",
          "isSerialized": true
        },
        {
          "name": "_screenMarginRightPosition",
          "type": "UnityEngine.Vector2",
          "offset": "0x15C",
          "isSerialized": true
        },
        {
          "name": "_screenMarginLeftPosition",
          "type": "UnityEngine.Vector2",
          "offset": "0x164",
          "isSerialized": true
        },
        {
          "name": "_screenMarginSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x16C",
          "isSerialized": true
        },
        {
          "name": "_screenMarginOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x174",
          "isSerialized": true
        },
        {
          "name": "_screenMarginAspect",
          "type": "float",
          "offset": "0x17C",
          "isSerialized": true
        },
        {
          "name": "_ignoreMargin",
          "type": "bool",
          "offset": "0x180",
          "isSerialized": true
        },
        {
          "name": "_screenRightPosition",
          "type": "UnityEngine.Vector2",
          "offset": "0x184",
          "isSerialized": true
        },
        {
          "name": "_screenLeftPosition",
          "type": "UnityEngine.Vector2",
          "offset": "0x18C",
          "isSerialized": true
        },
        {
          "name": "_screenSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x194",
          "isSerialized": true
        },
        {
          "name": "_screenOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x19C",
          "isSerialized": true
        },
        {
          "name": "_screenScale",
          "type": "float",
          "offset": "0x1A4",
          "isSerialized": true
        },
        {
          "name": "_screenVirtualSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x1A8",
          "isSerialized": true
        },
        {
          "name": "_baseScreenSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x1B0",
          "isSerialized": true
        },
        {
          "name": "_screenCastType",
          "type": "AnimateToUnity.AnScreenCastTypes",
          "offset": "0x1B8",
          "isSerialized": true
        },
        {
          "name": "_baseCameraSize",
          "type": "float",
          "offset": "0x1BC",
          "isSerialized": true
        },
        {
          "name": "_fitScreen",
          "type": "bool",
          "offset": "0x1C0",
          "isSerialized": true
        },
        {
          "name": "_screenSizeChangeFlag",
          "type": "bool",
          "offset": "0x1C1",
          "isSerialized": true
        },
        {
          "name": "_deltaTime",
          "type": "float",
          "offset": "0x1C4",
          "isSerialized": true
        },
        {
          "name": "_syncTime",
          "type": "float",
          "offset": "0x1C8",
          "isSerialized": true
        },
        {
          "name": "_useCustomSyncTime",
          "type": "bool",
          "offset": "0x1CC",
          "isSerialized": true
        },
        {
          "name": "_customSyncTime",
          "type": "float",
          "offset": "0x1D0",
          "isSerialized": true
        },
        {
          "name": "_useCustomDeltaTime",
          "type": "bool",
          "offset": "0x1D4",
          "isSerialized": true
        },
        {
          "name": "_customDeltaTime",
          "type": "float",
          "offset": "0x1D8",
          "isSerialized": true
        },
        {
          "name": "_updateInterval",
          "type": "int",
          "offset": "0x1DC",
          "isSerialized": true
        },
        {
          "name": "_updateGroup",
          "type": "int",
          "offset": "0x1E0",
          "isSerialized": true
        },
        {
          "name": "_currentUpdateState",
          "type": "int",
          "offset": "0x1E4",
          "isSerialized": true
        },
        {
          "name": "_tempVector3_0",
          "type": "UnityEngine.Vector3",
          "offset": "0x1E8",
          "isSerialized": true
        },
        {
          "name": "_isWriteAlphaChannel",
          "type": "bool",
          "offset": "0x1F4",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "Awake",
          "rva": "0x1ECA480",
          "signature": "void Awake()"
        },
        {
          "name": "OnDestroy",
          "rva": "0x1ECA4E0",
          "signature": "void OnDestroy()"
        },
        {
          "name": "Release",
          "rva": "0x1ECA4E0",
          "signature": "void Release()"
        },
        {
          "name": "_Initialize",
          "rva": "0x1ECBAB0",
          "signature": "void _Initialize()"
        },
        {
          "name": "_UpdateInitialize",
          "rva": "0x4929B0",
          "signature": "void _UpdateInitialize() // 0x4929B0 = shared empty no-op stub"
        },
        {
          "name": "_Initialize_PostProcess",
          "rva": "0x4929B0",
          "signature": "void _Initialize_PostProcess() // no-op stub"
        },
        {
          "name": "_BootManager",
          "rva": "0x1ECA9E0",
          "signature": "void _BootManager()"
        },
        {
          "name": "_CreateHierarchy",
          "rva": "0x1ECACC0",
          "signature": "void _CreateHierarchy()"
        },
        {
          "name": "_CreateMeshRendererTable",
          "rva": "0x1ECB090",
          "signature": "void _CreateMeshRendererTable()"
        },
        {
          "name": "_CreateMeshFilterTable",
          "rva": "0x1ECAF90",
          "signature": "void _CreateMeshFilterTable()"
        },
        {
          "name": "_CreateColliderTable",
          "rva": "0x1ECAA70",
          "signature": "void _CreateColliderTable()"
        },
        {
          "name": "_CreateTextMeshTable",
          "rva": "0x1ECB190",
          "signature": "void _CreateTextMeshTable()"
        },
        {
          "name": "_UpdateScreenSizeAll",
          "rva": "0x1ECD010",
          "signature": "void _UpdateScreenSizeAll()"
        },
        {
          "name": "_ResetTransform",
          "rva": "0x1ECC380",
          "signature": "void _ResetTransform()"
        },
        {
          "name": "_UpdateScreenSize",
          "rva": "0x1ECD110",
          "signature": "void _UpdateScreenSize()"
        },
        {
          "name": "_RevertTransform",
          "rva": "0x1ECC860",
          "signature": "void _RevertTransform()"
        },
        {
          "name": "_ApplyData",
          "rva": "0x1ECA840",
          "signature": "void _ApplyData()"
        },
        {
          "name": "_CreateData",
          "rva": "0x1ECAC20",
          "signature": "bool _CreateData()"
        },
        {
          "name": "_FixData",
          "rva": "0x1ECB590",
          "signature": "void _FixData()"
        },
        {
          "name": "_UpdateRoot",
          "rva": "0x1ECCE10",
          "signature": "void _UpdateRoot(bool updateTime)"
        },
        {
          "name": "_UpdateStart",
          "rva": "0x1ECD9F0",
          "signature": "void _UpdateStart()"
        },
        {
          "name": "_UpdateVisible",
          "rva": "0x1ECDBC0",
          "signature": "void _UpdateVisible()"
        },
        {
          "name": "_UpdateChildren",
          "rva": "0x1ECCCA0",
          "signature": "void _UpdateChildren()"
        },
        {
          "name": "_UpdateUpdateInterval",
          "rva": "0x1ECDB60",
          "signature": "void _UpdateUpdateInterval()"
        },
        {
          "name": "_ResetUpdateInterval",
          "rva": "0x1ECC830",
          "signature": "void _ResetUpdateInterval()"
        },
        {
          "name": "_UpdateEnd",
          "rva": "0x1ECCCE0",
          "signature": "void _UpdateEnd()"
        },
        {
          "name": "_UpdateTime",
          "rva": "0x1ECDA70",
          "signature": "void _UpdateTime()"
        },
        {
          "name": "_UpdateScreenSizeChangeFlag",
          "rva": "0x1ECD0A0",
          "signature": "void _UpdateScreenSizeChangeFlag()"
        },
        {
          "name": "_Destroy",
          "rva": "0x1ECB390",
          "signature": "void _Destroy()"
        },
        {
          "name": "SetVisible",
          "rva": "0x1ECA820",
          "signature": "void SetVisible(bool visible)"
        },
        {
          "name": "SetCustomDeltaTime",
          "rva": "0x1ECA570",
          "signature": "void SetCustomDeltaTime(bool enable, float deltaTime)"
        },
        {
          "name": "SetCustomSyncTime",
          "rva": "0x1ECA580",
          "signature": "void SetCustomSyncTime(bool enable, float syncTime)"
        },
        {
          "name": "SetUpdateInterval",
          "rva": "0x1ECA790",
          "signature": "void SetUpdateInterval(int interval)"
        },
        {
          "name": "SetBaseScreenSize",
          "rva": "0x1ECA560",
          "signature": "void SetBaseScreenSize(UnityEngine.Vector2 baseScreenSize)"
        },
        {
          "name": "SetBaseCameraSize",
          "rva": "0x1ECA550",
          "signature": "void SetBaseCameraSize(float baseCameraSize)"
        },
        {
          "name": "SetFitScreen",
          "rva": "0x1ECA760",
          "signature": "void SetFitScreen(bool fitScreen)"
        },
        {
          "name": "SetScreenCastType",
          "rva": "0x1ECA770",
          "signature": "void SetScreenCastType(AnimateToUnity.AnScreenCastTypes screenCastType)"
        },
        {
          "name": "SetScreenReferenceSize",
          "rva": "0x1ECA780",
          "signature": "void SetScreenReferenceSize(UnityEngine.Vector2 screenReferenceSize)"
        },
        {
          "name": "SetDefaultDepthOffset",
          "rva": "0x1ECA5D0",
          "signature": "void SetDefaultDepthOffset(float defaultDepthOffset)"
        },
        {
          "name": "SetDefaultScaleOffset",
          "rva": "0x1ECA600",
          "signature": "void SetDefaultScaleOffset(float defalutScaleOffset)"
        },
        {
          "name": "SetDefaultScaleValue",
          "rva": "0x1ECA630",
          "signature": "void SetDefaultScaleValue(float scaleValue)"
        },
        {
          "name": "SetDefaultSortOffset",
          "rva": "0x1ECA660",
          "signature": "void SetDefaultSortOffset(int defaultSortOffset)"
        },
        {
          "name": "SetDefaultStencilRefOffset",
          "rva": "0x1ECA6E0",
          "signature": "void SetDefaultStencilRefOffset(int defaultStencilRefOffset)"
        },
        {
          "name": "SetDefaultStencilCompareFunc",
          "rva": "0x1ECA6A0",
          "signature": "void SetDefaultStencilCompareFunc(AnimateToUnity.AnStencilCompareFuncTypes stencilCompareFunc)"
        },
        {
          "name": "SetDefaultColliderThickness",
          "rva": "0x1ECA590",
          "signature": "void SetDefaultColliderThickness(float defaultColliderThickness)"
        },
        {
          "name": "SetDrawTextLater",
          "rva": "0x1ECA720",
          "signature": "void SetDrawTextLater(bool drawTextLater)"
        },
        {
          "name": "FindComponent<T>",
          "rva": "-1",
          "signature": "T FindComponent(UnityEngine.GameObject rootObject, string path, bool fullMatch) // generic, not instantiated"
        },
        {
          "name": "Find<T>",
          "rva": "-1",
          "signature": "T Find(UnityEngine.GameObject rootObject, string path, bool fullMatch) / List<T> Find(GameObject rootObject)"
        },
        {
          "name": "FindUI<T>",
          "rva": "-1",
          "signature": "T FindUI(UnityEngine.GameObject rootObject, string path, bool fullMatch)"
        },
        {
          "name": "FindAndInitUI<T>",
          "rva": "-1",
          "signature": "T FindAndInitUI(UnityEngine.GameObject rootObject, string path, bool fullMatch)"
        },
        {
          "name": "_GetMeshParameterGroupMaterial",
          "rva": "0x1ECB980",
          "signature": "bool _GetMeshParameterGroupMaterial(string textureName, AnimateToUnity.AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnimateToUnity.AnStencilCompareFuncTypes stencilCompareFunc, bool useCustomMesh, UnityEngine.Material material)"
        },
        {
          "name": "_CloneMeshParameterGroupMaterial",
          "rva": "0x1ECAA40",
          "signature": "bool _CloneMeshParameterGroupMaterial(UnityEngine.Material baseMaterial, string id, UnityEngine.Material material)"
        },
        {
          "name": ".ctor",
          "rva": "0x1ECDC10",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnMonoBehaviour",
      "baseClass": "UnityEngine.MonoBehaviour",
      "kind": "MonoBehaviour",
      "notes": "dump line 761491, TypeDefIndex 42667. Direct base of AnRoot. Only two serialized instance fields (both bool flags). NOTE field-name collision: AnRoot's own data also re-declares _visible-like state via this base; the AnBase data-node class (unrelated chain) ALSO has _visible/_visibleInHierarchy at its own offsets — they are distinct types.",
      "fields": [
        {
          "name": "_visible",
          "type": "bool",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_visibleInHierarchy",
          "type": "bool",
          "offset": "0x21",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "get_Visible",
          "rva": "0x5B2C20",
          "signature": "bool get_Visible()"
        },
        {
          "name": "get_VisibleInHierarchy",
          "rva": "0x5B2C10",
          "signature": "bool get_VisibleInHierarchy()"
        },
        {
          "name": "SetVisible",
          "rva": "0x5F0000",
          "signature": "void SetVisible(bool visible)"
        },
        {
          "name": ".ctor",
          "rva": "0x6F7EE0",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnBase",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "dump line 761355, TypeDefIndex 42666. PLAIN C# class (base = object, NOT a MonoBehaviour/ScriptableObject and NOT in AnRoot's inheritance chain — it is the base type of the runtime data-node hierarchy: AnObjectBase, AnMotion, AnText, etc., the nodes stored in AnRoot._dataList/_objectList/_motionList). Reported because it was explicitly assigned. Real instance fields run contiguously from 0x10 (_root) to 0x130 (_onAfterUpdateFirst). The final six _tempVector3_*/_tempVector4_0 fields are reported by the dumper with offsets 0x0..0x3C that OVERLAP the object header/real fields — this is a dump artifact: they are scratch/working reuse buffers (effectively [NonSerialized] in the original An2U source), so I mark them isSerialized=false. RVA 0x4929B0 is the shared empty no-op stub => _CreateData/_FixData/_FinalizeData/_ResetTime/_SetGrayscaleBase/_UpdateSortOrder/etc. are virtual hooks with empty base bodies (overridden in derived nodes).",
      "fields": [
        {
          "name": "_root",
          "type": "AnimateToUnity.AnRoot",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_id",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_gameObject",
          "type": "UnityEngine.GameObject",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_transform",
          "type": "UnityEngine.Transform",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_visible",
          "type": "bool",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_visibleInHierarchy",
          "type": "bool",
          "offset": "0x31",
          "isSerialized": true
        },
        {
          "name": "_isInTimeRange",
          "type": "bool",
          "offset": "0x32",
          "isSerialized": true
        },
        {
          "name": "_isResetTime",
          "type": "bool",
          "offset": "0x33",
          "isSerialized": true
        },
        {
          "name": "_objectType",
          "type": "AnimateToUnity.AnObjectTypes",
          "offset": "0x34",
          "isSerialized": true
        },
        {
          "name": "_updateFlag",
          "type": "bool",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_multiplyColor",
          "type": "UnityEngine.Color",
          "offset": "0x3C",
          "isSerialized": true
        },
        {
          "name": "_colorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x4C",
          "isSerialized": true
        },
        {
          "name": "_currentColor",
          "type": "UnityEngine.Color",
          "offset": "0x5C",
          "isSerialized": true
        },
        {
          "name": "_currentColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x6C",
          "isSerialized": true
        },
        {
          "name": "_prevColor",
          "type": "UnityEngine.Color",
          "offset": "0x7C",
          "isSerialized": true
        },
        {
          "name": "_prevColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x8C",
          "isSerialized": true
        },
        {
          "name": "_visibleByAlpha",
          "type": "bool",
          "offset": "0x9C",
          "isSerialized": true
        },
        {
          "name": "_blurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xA0",
          "isSerialized": true
        },
        {
          "name": "_currentBlurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xA8",
          "isSerialized": true
        },
        {
          "name": "_prevBlurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xB0",
          "isSerialized": true
        },
        {
          "name": "_blurPrecision",
          "type": "int",
          "offset": "0xB8",
          "isSerialized": true
        },
        {
          "name": "_currentBlurPrecision",
          "type": "int",
          "offset": "0xBC",
          "isSerialized": true
        },
        {
          "name": "_prevBlurPrecision",
          "type": "int",
          "offset": "0xC0",
          "isSerialized": true
        },
        {
          "name": "_blurQuality",
          "type": "int",
          "offset": "0xC4",
          "isSerialized": true
        },
        {
          "name": "_currentBlurQuality",
          "type": "int",
          "offset": "0xC8",
          "isSerialized": true
        },
        {
          "name": "_prevBlurQuality",
          "type": "int",
          "offset": "0xCC",
          "isSerialized": true
        },
        {
          "name": "_isGrayscale",
          "type": "bool",
          "offset": "0xD0",
          "isSerialized": true
        },
        {
          "name": "_prevIsGrayscale",
          "type": "bool",
          "offset": "0xD1",
          "isSerialized": true
        },
        {
          "name": "_layerName",
          "type": "string",
          "offset": "0xD8",
          "isSerialized": true
        },
        {
          "name": "_layerIndex",
          "type": "int",
          "offset": "0xE0",
          "isSerialized": true
        },
        {
          "name": "_sortOffset",
          "type": "int",
          "offset": "0xE4",
          "isSerialized": true
        },
        {
          "name": "_localSortOffset",
          "type": "int",
          "offset": "0xE8",
          "isSerialized": true
        },
        {
          "name": "_sortLayerName",
          "type": "string",
          "offset": "0xF0",
          "isSerialized": true
        },
        {
          "name": "_sortOrderIndex",
          "type": "int",
          "offset": "0xF8",
          "isSerialized": true
        },
        {
          "name": "_sortOrder",
          "type": "int",
          "offset": "0xFC",
          "isSerialized": true
        },
        {
          "name": "_sortOrderIndexForDrawTextLater",
          "type": "int",
          "offset": "0x100",
          "isSerialized": true
        },
        {
          "name": "_motionSpeed",
          "type": "float",
          "offset": "0x104",
          "isSerialized": true
        },
        {
          "name": "_enableCollider",
          "type": "bool",
          "offset": "0x108",
          "isSerialized": true
        },
        {
          "name": "_colliderThrough",
          "type": "bool",
          "offset": "0x109",
          "isSerialized": true
        },
        {
          "name": "_colliderThicknessOffset",
          "type": "float",
          "offset": "0x10C",
          "isSerialized": true
        },
        {
          "name": "_stencilRef",
          "type": "int",
          "offset": "0x110",
          "isSerialized": true
        },
        {
          "name": "_prevStencilRef",
          "type": "int",
          "offset": "0x114",
          "isSerialized": true
        },
        {
          "name": "_localStencilRefOffset",
          "type": "int",
          "offset": "0x118",
          "isSerialized": true
        },
        {
          "name": "_stencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x11C",
          "isSerialized": true
        },
        {
          "name": "_prevStencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x120",
          "isSerialized": true
        },
        {
          "name": "_localStencilCompareFunc",
          "type": "AnimateToUnity.AnStencilCompareFuncTypes",
          "offset": "0x124",
          "isSerialized": true
        },
        {
          "name": "_timeModeType",
          "type": "AnimateToUnity.AnTimeModeTypes",
          "offset": "0x128",
          "isSerialized": true
        },
        {
          "name": "_onAfterUpdateFirst",
          "type": "System.Action",
          "offset": "0x130",
          "isSerialized": true
        },
        {
          "name": "_tempVector3_0",
          "type": "UnityEngine.Vector3",
          "offset": "0x0",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_1",
          "type": "UnityEngine.Vector3",
          "offset": "0xC",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_2",
          "type": "UnityEngine.Vector3",
          "offset": "0x18",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_3",
          "type": "UnityEngine.Vector3",
          "offset": "0x24",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_4",
          "type": "UnityEngine.Vector3",
          "offset": "0x30",
          "isSerialized": false
        },
        {
          "name": "_tempVector4_0",
          "type": "UnityEngine.Vector4",
          "offset": "0x3C",
          "isSerialized": false
        }
      ],
      "methods": [
        {
          "name": "get_Root",
          "rva": "0x4841B0",
          "signature": "AnimateToUnity.AnRoot get_Root()"
        },
        {
          "name": "_CreateData",
          "rva": "0x4929B0",
          "signature": "void _CreateData() // empty no-op stub (virtual hook)"
        },
        {
          "name": "_FixData",
          "rva": "0x4929B0",
          "signature": "void _FixData() // empty no-op stub"
        },
        {
          "name": "_FinalizeData",
          "rva": "0x4929B0",
          "signature": "void _FinalizeData() // empty no-op stub"
        },
        {
          "name": "_ResetPrevValue",
          "rva": "0x1F8ED20",
          "signature": "void _ResetPrevValue()"
        },
        {
          "name": "_Update",
          "rva": "0x1F8EF50",
          "signature": "void _Update()"
        },
        {
          "name": "_UpdateForce",
          "rva": "0x1F8EDC0",
          "signature": "void _UpdateForce()"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1F8EDB0",
          "signature": "void _UpdateFirst()"
        },
        {
          "name": "_UpdateSecond",
          "rva": "0x1F8EE20",
          "signature": "void _UpdateSecond()"
        },
        {
          "name": "_ResetTime",
          "rva": "0x4929B0",
          "signature": "void _ResetTime() // empty no-op stub"
        },
        {
          "name": "SetVisible",
          "rva": "0x1F8ECE0",
          "signature": "void SetVisible(bool visible)"
        },
        {
          "name": "SetMultiplyColor",
          "rva": "0x1F8EC80",
          "signature": "void SetMultiplyColor(UnityEngine.Color value)"
        },
        {
          "name": "SetMultiplyAlpha",
          "rva": "0x1F8EC40",
          "signature": "void SetMultiplyAlpha(float alpha)"
        },
        {
          "name": "SetColorOffset",
          "rva": "0x1F8EB10",
          "signature": "void SetColorOffset(UnityEngine.Color value)"
        },
        {
          "name": "SetAlphaOffset",
          "rva": "0x1F8EAA0",
          "signature": "void SetAlphaOffset(float value)"
        },
        {
          "name": "SetGrayscale",
          "rva": "0x1F8EB70",
          "signature": "void SetGrayscale(bool enable)"
        },
        {
          "name": "SetLayer",
          "rva": "0x1F8EBB0",
          "signature": "void SetLayer(string layerName) / void SetLayer(int layerIndex) @0x1F8EBF0"
        },
        {
          "name": "SetSortOffset",
          "rva": "0xFF75A0",
          "signature": "void SetSortOffset(int sortOffset)"
        },
        {
          "name": "SetSortLayer",
          "rva": "0x4D6FE0",
          "signature": "void SetSortLayer(string sortLayerName)"
        },
        {
          "name": "SetTimeModeType",
          "rva": "0x1F8ECD0",
          "signature": "void SetTimeModeType(AnimateToUnity.AnTimeModeTypes timeModeType, bool affectChildren)"
        },
        {
          "name": "SetMotionSpeed",
          "rva": "0x1F8EC30",
          "signature": "void SetMotionSpeed(float speed, bool affectChildren)"
        },
        {
          "name": "SetEnableCollider",
          "rva": "0x1F8EB60",
          "signature": "void SetEnableCollider(bool enable, bool affectChildren)"
        },
        {
          "name": "SetBlurQuality",
          "rva": "0x1F8EAE0",
          "signature": "void SetBlurQuality(int blurQuality, int blurPrecision, bool affectChildren)"
        },
        {
          "name": "SetBlurValue",
          "rva": "0x6441E0",
          "signature": "void SetBlurValue(UnityEngine.Vector2 blurValue, bool affectChildren)"
        },
        {
          "name": "_UpdateStencilRef",
          "rva": "0x1F8EEF0",
          "signature": "void _UpdateStencilRef(bool affectChildren)"
        },
        {
          "name": "_UpdateStencilCompareFunc",
          "rva": "0x1F8EE80",
          "signature": "void _UpdateStencilCompareFunc(bool affectChildren)"
        },
        {
          "name": ".ctor",
          "rva": "0x1F8F1D0",
          "signature": "void .ctor()"
        },
        {
          "name": ".cctor",
          "rva": "0x1F8EFC0",
          "signature": "void .cctor()"
        }
      ]
    }
  ]
}

=== AGENT ad3bfd382c355110e ===
{
  "classes": [
    {
      "className": "AnPlane",
      "baseClass": "AnimateToUnity.AnObjectBase",
      "kind": "plain",
      "notes": "TypeDefIndex 42734, dump line 763090. Runtime wrapper that renders a textured quad (MeshFilter+MeshRenderer). NOT a MonoBehaviour/ScriptableObject; the serialized authoring data lives in AnPlaneParameter (line 763931). Fields are listed in declaration order starting at 0x2B8 (after AnObjectBase). Mesh build: _CreateMeshAndMaterialList (RVA 0x1FC9BB0), _CreateUVList (0x1FCA320), _CreateVertexColorList (0x1FCA860). Per-frame update: _UpdateFirst (0x1FCCC20), _UpdateSecond (0x1FCD1A0), _UpdatePlane (0x1FCCE30), _UpdateMeshIndex (0x1FCCCB0), _UpdateVertexColor (0x1FCD950), _UpdateVertexPosition (0x1FCDC00), _UpdateUVParameter (0x1FCD310), _UpdateMesh (0x1FCCDC0), _UpdateColor (0x1FB89A0 - shares AnObject._UpdateColor RVA). _vertexPositionListGroup is a jagged Vector3[][] (one vertex array per mesh index).",
      "fields": [
        {
          "name": "_planeParam",
          "type": "AnPlaneParameter",
          "offset": "0x2B8",
          "isSerialized": true
        },
        {
          "name": "_existMesh",
          "type": "bool",
          "offset": "0x2C0",
          "isSerialized": true
        },
        {
          "name": "_meshVisibleFlag",
          "type": "bool",
          "offset": "0x2C1",
          "isSerialized": true
        },
        {
          "name": "_meshRenderer",
          "type": "UnityEngine.MeshRenderer",
          "offset": "0x2C8",
          "isSerialized": true
        },
        {
          "name": "_meshFilter",
          "type": "UnityEngine.MeshFilter",
          "offset": "0x2D0",
          "isSerialized": true
        },
        {
          "name": "_meshParamList",
          "type": "AnMeshInfoParameter[]",
          "offset": "0x2D8",
          "isSerialized": true
        },
        {
          "name": "_meshTypeList",
          "type": "AnMeshTypes[]",
          "offset": "0x2E0",
          "isSerialized": true
        },
        {
          "name": "_meshList",
          "type": "UnityEngine.Mesh[]",
          "offset": "0x2E8",
          "isSerialized": true
        },
        {
          "name": "_currentMeshIndex",
          "type": "int",
          "offset": "0x2F0",
          "isSerialized": true
        },
        {
          "name": "_prevMeshIndex",
          "type": "int",
          "offset": "0x2F4",
          "isSerialized": true
        },
        {
          "name": "_meshKeyIndex",
          "type": "int",
          "offset": "0x2F8",
          "isSerialized": true
        },
        {
          "name": "_currentMaterial",
          "type": "UnityEngine.Material",
          "offset": "0x300",
          "isSerialized": true
        },
        {
          "name": "_currentMaterialList",
          "type": "UnityEngine.Material[]",
          "offset": "0x308",
          "isSerialized": true
        },
        {
          "name": "_currentMaterialIDList",
          "type": "int[]",
          "offset": "0x310",
          "isSerialized": true
        },
        {
          "name": "_isCurrentMaterialShared",
          "type": "bool",
          "offset": "0x318",
          "isSerialized": true
        },
        {
          "name": "_tempMaterial",
          "type": "UnityEngine.Material",
          "offset": "0x320",
          "isSerialized": true
        },
        {
          "name": "_prevMaterialID",
          "type": "int",
          "offset": "0x328",
          "isSerialized": true
        },
        {
          "name": "_vertexPositionListGroup",
          "type": "UnityEngine.Vector3[][]",
          "offset": "0x330",
          "isSerialized": true
        },
        {
          "name": "_uvColorInfoList",
          "type": "UnityEngine.Vector2[]",
          "offset": "0x338",
          "isSerialized": true
        },
        {
          "name": "_uvAlphaInfoList",
          "type": "UnityEngine.Vector2[]",
          "offset": "0x340",
          "isSerialized": true
        },
        {
          "name": "_currentUvColorAnimation",
          "type": "UnityEngine.Vector2",
          "offset": "0x348",
          "isSerialized": true
        },
        {
          "name": "_currentUvAlphaAnimation",
          "type": "UnityEngine.Vector2",
          "offset": "0x350",
          "isSerialized": true
        },
        {
          "name": "_prevUvColorAnimation",
          "type": "UnityEngine.Vector2",
          "offset": "0x358",
          "isSerialized": true
        },
        {
          "name": "_prevUvAlphaAnimation",
          "type": "UnityEngine.Vector2",
          "offset": "0x360",
          "isSerialized": true
        },
        {
          "name": "_uvColorChanged",
          "type": "bool",
          "offset": "0x368",
          "isSerialized": true
        },
        {
          "name": "_uvAlphaChanged",
          "type": "bool",
          "offset": "0x369",
          "isSerialized": true
        },
        {
          "name": "_uvChanged",
          "type": "bool",
          "offset": "0x36A",
          "isSerialized": true
        },
        {
          "name": "_vertexColorList",
          "type": "UnityEngine.Color[]",
          "offset": "0x370",
          "isSerialized": true
        },
        {
          "name": "_currentVertexColorList",
          "type": "UnityEngine.Color[]",
          "offset": "0x378",
          "isSerialized": true
        },
        {
          "name": "_currentVertexColorOffsetList0",
          "type": "UnityEngine.Vector2[]",
          "offset": "0x380",
          "isSerialized": true
        },
        {
          "name": "_currentVertexColorOffsetList1",
          "type": "UnityEngine.Vector2[]",
          "offset": "0x388",
          "isSerialized": true
        },
        {
          "name": "_outerTextureColor",
          "type": "UnityEngine.Texture",
          "offset": "0x390",
          "isSerialized": true
        },
        {
          "name": "_outerTextureAlpha",
          "type": "UnityEngine.Texture",
          "offset": "0x398",
          "isSerialized": true
        },
        {
          "name": "_outerTextureColorID",
          "type": "int",
          "offset": "0x3A0",
          "isSerialized": true
        },
        {
          "name": "_outerTextureAlphaID",
          "type": "int",
          "offset": "0x3A4",
          "isSerialized": true
        },
        {
          "name": "_prevOuterTextureColorID",
          "type": "int",
          "offset": "0x3A8",
          "isSerialized": true
        },
        {
          "name": "_prevOuterTextureAlphaID",
          "type": "int",
          "offset": "0x3AC",
          "isSerialized": true
        },
        {
          "name": "_outerTextureType",
          "type": "AnTextureTypes",
          "offset": "0x3B0",
          "isSerialized": true
        },
        {
          "name": "_prevOuterTextureType",
          "type": "AnTextureTypes",
          "offset": "0x3B4",
          "isSerialized": true
        },
        {
          "name": "_outerTextureVertexPositionList",
          "type": "UnityEngine.Vector3[]",
          "offset": "0x3B8",
          "isSerialized": true
        },
        {
          "name": "_outerTextureScale",
          "type": "UnityEngine.Vector2",
          "offset": "0x3C0",
          "isSerialized": true
        },
        {
          "name": "_outerTextureOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x3C8",
          "isSerialized": true
        },
        {
          "name": "_outerTextureKeepSize",
          "type": "bool",
          "offset": "0x3D4",
          "isSerialized": true
        },
        {
          "name": "_outerTextureKeepCenter",
          "type": "bool",
          "offset": "0x3D5",
          "isSerialized": true
        },
        {
          "name": "_fillType",
          "type": "AnFillType",
          "offset": "0x3D8",
          "isSerialized": true
        },
        {
          "name": "_currentFillValue",
          "type": "float",
          "offset": "0x3DC",
          "isSerialized": true
        },
        {
          "name": "_prevFillValue",
          "type": "float",
          "offset": "0x3E0",
          "isSerialized": true
        },
        {
          "name": "_changeFillValue",
          "type": "bool",
          "offset": "0x3E4",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "get_OuterTextureColor",
          "rva": "0x1EE6F40",
          "signature": "UnityEngine.Texture get_OuterTextureColor()"
        },
        {
          "name": "get_PlaneParameter",
          "rva": "0x1EE6A40",
          "signature": "AnPlaneParameter get_PlaneParameter()"
        },
        {
          "name": "get_MeshRenderer",
          "rva": "0x1EE6AD0",
          "signature": "UnityEngine.MeshRenderer get_MeshRenderer()"
        },
        {
          "name": "get_MeshFilter",
          "rva": "0x1EE6AC0",
          "signature": "UnityEngine.MeshFilter get_MeshFilter()"
        },
        {
          "name": "get_MeshList",
          "rva": "0x1EE6E80",
          "signature": "UnityEngine.Mesh[] get_MeshList()"
        },
        {
          "name": "get_UVColorInfoList",
          "rva": "0x1EE6E40",
          "signature": "UnityEngine.Vector2[] get_UVColorInfoList()"
        },
        {
          "name": "get_UVAlphaInfoList",
          "rva": "0x1EE6E30",
          "signature": "UnityEngine.Vector2[] get_UVAlphaInfoList()"
        },
        {
          "name": "get_VertexColorList",
          "rva": "0x1EE6F00",
          "signature": "UnityEngine.Color[] get_VertexColorList()"
        },
        {
          "name": "get_FillValue",
          "rva": "0x1FCEB70",
          "signature": "float get_FillValue()"
        },
        {
          "name": "get_FillType",
          "rva": "0x1FCEB60",
          "signature": "AnFillType get_FillType()"
        },
        {
          "name": "get_CurrentMaterial",
          "rva": "0x1EE6D90",
          "signature": "UnityEngine.Material get_CurrentMaterial()"
        },
        {
          "name": "get_CurrentMaterialList",
          "rva": "0x1EE6DE0",
          "signature": "UnityEngine.Material[] get_CurrentMaterialList()"
        },
        {
          "name": ".ctor",
          "rva": "0x1FCE960",
          "signature": "void .ctor(UnityEngine.GameObject gameObject)"
        },
        {
          "name": "_CreateEditorData",
          "rva": "0x1FC98A0",
          "signature": "void _CreateEditorData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_ApplyData",
          "rva": "0x1FC94A0",
          "signature": "void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_CreateData",
          "rva": "0x1FC95A0",
          "signature": "void _CreateData()"
        },
        {
          "name": "_CreateMeshAndMaterialList",
          "rva": "0x1FC9BB0",
          "signature": "void _CreateMeshAndMaterialList()"
        },
        {
          "name": "_CreateUVList",
          "rva": "0x1FCA320",
          "signature": "void _CreateUVList()"
        },
        {
          "name": "_CreateVertexColorList",
          "rva": "0x1FCA860",
          "signature": "void _CreateVertexColorList()"
        },
        {
          "name": "_FixData",
          "rva": "0x1FCACA0",
          "signature": "void _FixData()"
        },
        {
          "name": "_SetMaterial",
          "rva": "0x1FCB090",
          "signature": "void _SetMaterial()"
        },
        {
          "name": "_SetParameterToMaterial",
          "rva": "0x1FCB230",
          "signature": "void _SetParameterToMaterial()"
        },
        {
          "name": "_SetUVParameter",
          "rva": "0x1FCB340",
          "signature": "void _SetUVParameter()"
        },
        {
          "name": "_SetBlurParameter",
          "rva": "0x1FCAF70",
          "signature": "void _SetBlurParameter()"
        },
        {
          "name": "_IsDefaultUVList",
          "rva": "0x1FCAD30",
          "signature": "bool _IsDefaultUVList(UnityEngine.Vector2[] uvList)"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1FCCC20",
          "signature": "void _UpdateFirst()"
        },
        {
          "name": "_UpdateSecond",
          "rva": "0x1FCD1A0",
          "signature": "void _UpdateSecond()"
        },
        {
          "name": "_UpdateColor",
          "rva": "0x1FB89A0",
          "signature": "void _UpdateColor()"
        },
        {
          "name": "_UpdatePlane",
          "rva": "0x1FCCE30",
          "signature": "void _UpdatePlane()"
        },
        {
          "name": "_UpdateMeshIndex",
          "rva": "0x1FCCCB0",
          "signature": "void _UpdateMeshIndex()"
        },
        {
          "name": "_UpdateCurrentMaterialList",
          "rva": "0x1FCBB70",
          "signature": "void _UpdateCurrentMaterialList()"
        },
        {
          "name": "_UpdateCurrentMaterial",
          "rva": "0x1FCCB30",
          "signature": "void _UpdateCurrentMaterial()"
        },
        {
          "name": "_UpdateVertexColor",
          "rva": "0x1FCD950",
          "signature": "void _UpdateVertexColor()"
        },
        {
          "name": "_UpdateVertexPosition",
          "rva": "0x1FCDC00",
          "signature": "void _UpdateVertexPosition()"
        },
        {
          "name": "_UpdateUVParameter",
          "rva": "0x1FCD310",
          "signature": "void _UpdateUVParameter()"
        },
        {
          "name": "_UpdateBlurParameter",
          "rva": "0x1FCB990",
          "signature": "void _UpdateBlurParameter()"
        },
        {
          "name": "_UpdateMeshRendererMaterial",
          "rva": "0x1FCCD60",
          "signature": "void _UpdateMeshRendererMaterial()"
        },
        {
          "name": "_UpdateMesh",
          "rva": "0x1FCCDC0",
          "signature": "void _UpdateMesh()"
        },
        {
          "name": "_ResetTime",
          "rva": "0x1FCAEA0",
          "signature": "void _ResetTime()"
        },
        {
          "name": "_UpdateEnableRenderer",
          "rva": "0x1FCCB80",
          "signature": "void _UpdateEnableRenderer(bool enable)"
        },
        {
          "name": "_UpdateSortOrder",
          "rva": "0x1FCD290",
          "signature": "void _UpdateSortOrder()"
        },
        {
          "name": "_UpdateSortLayer",
          "rva": "0x1FCD220",
          "signature": "void _UpdateSortLayer()"
        },
        {
          "name": "_UpdateStencilRefBase",
          "rva": "0x1FCD2F0",
          "signature": "void _UpdateStencilRefBase()"
        },
        {
          "name": "_UpdateStencilCompareFuncBase",
          "rva": "0x1FCD2F0",
          "signature": "void _UpdateStencilCompareFuncBase()"
        },
        {
          "name": "_SetGrayscaleBase",
          "rva": "0x1FCB070",
          "signature": "void _SetGrayscaleBase(bool enable)"
        },
        {
          "name": "SetUV",
          "rva": "0x1FC92F0",
          "signature": "void SetUV(UnityEngine.Vector2 value, AnUVValueTypes target, bool alpha, bool updateMaterial)"
        },
        {
          "name": "SetVertexColor",
          "rva": "0x1FC93A0",
          "signature": "void SetVertexColor(int index, UnityEngine.Color color)"
        },
        {
          "name": "SetOuterTexture",
          "rva": "0x1FC8CF0",
          "signature": "void SetOuterTexture(UnityEngine.Texture colorTexture, UnityEngine.Texture alphaTexture, bool keepUV, bool keepSize, float width, float height, float offsetX, float offsetY, bool keepCenter, float uvSizeX, float uvSizeY, float uvOffsetX, float uvOffsetY, bool uvRotated)"
        },
        {
          "name": "SetOuterTextureFromMeshParameter",
          "rva": "0x1FC8A90",
          "signature": "void SetOuterTextureFromMeshParameter(string textureName, AnMeshParameter meshParameter, bool keepSize, float width, float height, float offsetX, float offsetY, bool keepCenter)"
        },
        {
          "name": "SetFill",
          "rva": "0x1FC8A60",
          "signature": "void SetFill(float fillValue, AnFillType fillType)"
        },
        {
          "name": "SetBlurQuality",
          "rva": "0x1FC8A30",
          "signature": "void SetBlurQuality(int blurQuality, int blurPrecision, bool affectChildren)"
        },
        {
          "name": "_UpdateScreenSize",
          "rva": "0x1FCD180",
          "signature": "void _UpdateScreenSize()"
        },
        {
          "name": "SetCurrentMaterials",
          "rva": "0x1EE7490",
          "signature": "void SetCurrentMaterials(UnityEngine.Material[] materials)"
        }
      ]
    },
    {
      "className": "AnObject",
      "baseClass": "AnimateToUnity.AnObjectBase",
      "kind": "plain",
      "notes": "TypeDefIndex 42732, dump line 762938. Runtime wrapper for a nested motion node (a child AnMotion container). Only 3 own fields (after AnObjectBase, starting 0x2B8). NOT a MonoBehaviour; authoring data is in AnObjectParameter.",
      "fields": [
        {
          "name": "_objParam",
          "type": "AnObjectParameter",
          "offset": "0x2B8",
          "isSerialized": true
        },
        {
          "name": "_childMotion",
          "type": "AnMotion",
          "offset": "0x2C0",
          "isSerialized": true
        },
        {
          "name": "_existChildMotion",
          "type": "bool",
          "offset": "0x2C8",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "get_ObjectParameter",
          "rva": "0x1EE6A40",
          "signature": "AnObjectParameter get_ObjectParameter()"
        },
        {
          "name": "get_ChildMotion",
          "rva": "0x1EE6A30",
          "signature": "AnMotion get_ChildMotion()"
        },
        {
          "name": "set_ChildMotion",
          "rva": "0x1EE7230",
          "signature": "void set_ChildMotion(AnMotion value)"
        },
        {
          "name": "get_ExistChildMotion",
          "rva": "0x1FB8BF0",
          "signature": "bool get_ExistChildMotion()"
        },
        {
          "name": ".ctor",
          "rva": "0x1FB8BE0",
          "signature": "void .ctor(UnityEngine.GameObject gameObject)"
        },
        {
          "name": "_CreateEditorData",
          "rva": "0x1FB8670",
          "signature": "void _CreateEditorData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_ApplyData",
          "rva": "0x1FB8460",
          "signature": "void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_CreateData",
          "rva": "0x1FB8550",
          "signature": "void _CreateData()"
        },
        {
          "name": "_FixData",
          "rva": "0x1FB8760",
          "signature": "void _FixData()"
        },
        {
          "name": "_Update",
          "rva": "0x1FB8B90",
          "signature": "void _Update()"
        },
        {
          "name": "_UpdateForce",
          "rva": "0x1FB89C0",
          "signature": "void _UpdateForce()"
        },
        {
          "name": "_UpdateColor",
          "rva": "0x1FB89A0",
          "signature": "void _UpdateColor()"
        },
        {
          "name": "_UpdateTransform",
          "rva": "0x1FB8B30",
          "signature": "void _UpdateTransform(bool forceUpdate)"
        },
        {
          "name": "_UpdateStencilRef",
          "rva": "0x1FB8AD0",
          "signature": "void _UpdateStencilRef(bool affectChildren)"
        },
        {
          "name": "_UpdateStencilCompareFunc",
          "rva": "0x1FB8A70",
          "signature": "void _UpdateStencilCompareFunc(bool affectChildren)"
        },
        {
          "name": "_SetGrayscaleBase",
          "rva": "0x1FB87C0",
          "signature": "void _SetGrayscaleBase(bool enable)"
        },
        {
          "name": "_ResetTime",
          "rva": "0x1FB8770",
          "signature": "void _ResetTime()"
        },
        {
          "name": "SetSortOffset",
          "rva": "0x1FB8280",
          "signature": "void SetSortOffset(int sortOffset)"
        },
        {
          "name": "SetSortLayer",
          "rva": "0x1FB8200",
          "signature": "void SetSortLayer(string sortLayerName)"
        },
        {
          "name": "SetTimeModeType",
          "rva": "0x1FB8410",
          "signature": "void SetTimeModeType(AnTimeModeTypes timeModeType, bool affectChildren)"
        },
        {
          "name": "SetMotionSpeed",
          "rva": "0x1FB81B0",
          "signature": "void SetMotionSpeed(float speed, bool affectChildren)"
        },
        {
          "name": "SetColliderThrough",
          "rva": "0x1FB80A0",
          "signature": "void SetColliderThrough(bool through, bool affectChildren)"
        },
        {
          "name": "SetColliderThicknessOffset",
          "rva": "0x1FB8020",
          "signature": "void SetColliderThicknessOffset(float thicknessOffset, bool affectChildren)"
        },
        {
          "name": "_UpdateColliderThickness",
          "rva": "0x1FB8820",
          "signature": "void _UpdateColliderThickness(bool affectChildren)"
        },
        {
          "name": "SetEnableCollider",
          "rva": "0x1FB80F0",
          "signature": "void SetEnableCollider(bool enable, bool affectChildren)"
        },
        {
          "name": "SetSubCollider",
          "rva": "0x1FB82F0",
          "signature": "void SetSubCollider(UnityEngine.Collider subCollider, bool affectChildren)"
        },
        {
          "name": "SetBlurQuality",
          "rva": "0x1FB7EE0",
          "signature": "void SetBlurQuality(int blurQuality, int blurPrecision, bool affectChildren)"
        },
        {
          "name": "SetBlurValue",
          "rva": "0x1FB7F90",
          "signature": "void SetBlurValue(UnityEngine.Vector2 blurValue, bool affectChildren)"
        },
        {
          "name": "_UpdateScreenSize",
          "rva": "0x1FB8A10",
          "signature": "void _UpdateScreenSize()"
        }
      ]
    },
    {
      "className": "AnObjectBase",
      "baseClass": "AnimateToUnity.AnBase",
      "kind": "plain",
      "notes": "TypeDefIndex 42733, dump line 762977. Shared base of AnPlane/AnObject/AnText. Own fields start at 0x138 (after AnBase). Holds per-object transform/color/blur animation state plus key-index caches (int[] cursors into the parameter's keyframe arrays). NOT a MonoBehaviour. Key per-frame methods: _UpdateFirst (0x1FB5E10), _UpdateSecond (0x1FB69A0), _UpdateColor (0x1FB56E0), _UpdateTransform (0x1FB6B70), _UpdateShear (0x1FB6A50), _UpdateBlurValue (0x1FB52E0). Build: _CreateData (0x1FB3E50), _ApplyData (0x1FB3380).",
      "fields": [
        {
          "name": "_parentMotion",
          "type": "AnMotion",
          "offset": "0x138",
          "isSerialized": true
        },
        {
          "name": "_parameter",
          "type": "AnObjectParameterBase",
          "offset": "0x140",
          "isSerialized": true
        },
        {
          "name": "_objectIndex",
          "type": "int",
          "offset": "0x148",
          "isSerialized": true
        },
        {
          "name": "_offsetObject",
          "type": "UnityEngine.GameObject",
          "offset": "0x150",
          "isSerialized": true
        },
        {
          "name": "_offsetTransform",
          "type": "UnityEngine.Transform",
          "offset": "0x158",
          "isSerialized": true
        },
        {
          "name": "_existOffsetObject",
          "type": "bool",
          "offset": "0x160",
          "isSerialized": true
        },
        {
          "name": "_blendModeType",
          "type": "AnBlendModeTypes",
          "offset": "0x164",
          "isSerialized": true
        },
        {
          "name": "_existCollider",
          "type": "int",
          "offset": "0x168",
          "isSerialized": true
        },
        {
          "name": "_collider",
          "type": "UnityEngine.Collider",
          "offset": "0x170",
          "isSerialized": true
        },
        {
          "name": "_collider2D",
          "type": "UnityEngine.Collider2D",
          "offset": "0x178",
          "isSerialized": true
        },
        {
          "name": "_existSubCollider",
          "type": "int",
          "offset": "0x180",
          "isSerialized": true
        },
        {
          "name": "_subCollider",
          "type": "UnityEngine.Collider",
          "offset": "0x188",
          "isSerialized": true
        },
        {
          "name": "_basePlaceOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x190",
          "isSerialized": true
        },
        {
          "name": "_placeOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x19C",
          "isSerialized": true
        },
        {
          "name": "_placeScale",
          "type": "UnityEngine.Vector3",
          "offset": "0x1A8",
          "isSerialized": true
        },
        {
          "name": "_currentPosition",
          "type": "UnityEngine.Vector3",
          "offset": "0x1B4",
          "isSerialized": true
        },
        {
          "name": "_currentPositionOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x1C0",
          "isSerialized": true
        },
        {
          "name": "_currentRotate",
          "type": "UnityEngine.Vector3",
          "offset": "0x1CC",
          "isSerialized": true
        },
        {
          "name": "_currentScale",
          "type": "UnityEngine.Vector3",
          "offset": "0x1D8",
          "isSerialized": true
        },
        {
          "name": "_currentShear",
          "type": "UnityEngine.Vector2",
          "offset": "0x1E4",
          "isSerialized": true
        },
        {
          "name": "_prevPosition",
          "type": "UnityEngine.Vector3",
          "offset": "0x1EC",
          "isSerialized": true
        },
        {
          "name": "_prevPositionOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x1F8",
          "isSerialized": true
        },
        {
          "name": "_prevRotate",
          "type": "UnityEngine.Vector3",
          "offset": "0x204",
          "isSerialized": true
        },
        {
          "name": "_prevScale",
          "type": "UnityEngine.Vector3",
          "offset": "0x210",
          "isSerialized": true
        },
        {
          "name": "_prevShear",
          "type": "UnityEngine.Vector2",
          "offset": "0x21C",
          "isSerialized": true
        },
        {
          "name": "_currentShearCosSin",
          "type": "UnityEngine.Vector4",
          "offset": "0x224",
          "isSerialized": true
        },
        {
          "name": "_positionChanged",
          "type": "bool",
          "offset": "0x234",
          "isSerialized": true
        },
        {
          "name": "_positionOffsetChanged",
          "type": "bool",
          "offset": "0x235",
          "isSerialized": true
        },
        {
          "name": "_rotateChanged",
          "type": "bool",
          "offset": "0x236",
          "isSerialized": true
        },
        {
          "name": "_scaleChanged",
          "type": "bool",
          "offset": "0x237",
          "isSerialized": true
        },
        {
          "name": "_shearChanged",
          "type": "bool",
          "offset": "0x238",
          "isSerialized": true
        },
        {
          "name": "_positionKeyIndex",
          "type": "int[]",
          "offset": "0x240",
          "isSerialized": true
        },
        {
          "name": "_positionOffsetKeyIndex",
          "type": "int[]",
          "offset": "0x248",
          "isSerialized": true
        },
        {
          "name": "_rotateKeyIndex",
          "type": "int[]",
          "offset": "0x250",
          "isSerialized": true
        },
        {
          "name": "_scaleKeyIndex",
          "type": "int[]",
          "offset": "0x258",
          "isSerialized": true
        },
        {
          "name": "_shearKeyIndex",
          "type": "int[]",
          "offset": "0x260",
          "isSerialized": true
        },
        {
          "name": "_localDepthOffset",
          "type": "float",
          "offset": "0x268",
          "isSerialized": true
        },
        {
          "name": "_fixLocalDepthOffset",
          "type": "float",
          "offset": "0x26C",
          "isSerialized": true
        },
        {
          "name": "_baseColor",
          "type": "UnityEngine.Color",
          "offset": "0x270",
          "isSerialized": true
        },
        {
          "name": "_baseColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x280",
          "isSerialized": true
        },
        {
          "name": "_colorChanged",
          "type": "bool",
          "offset": "0x290",
          "isSerialized": true
        },
        {
          "name": "_colorOffsetChanged",
          "type": "bool",
          "offset": "0x291",
          "isSerialized": true
        },
        {
          "name": "_colorKeyIndex",
          "type": "int[]",
          "offset": "0x298",
          "isSerialized": true
        },
        {
          "name": "_colorOffsetKeyIndex",
          "type": "int[]",
          "offset": "0x2A0",
          "isSerialized": true
        },
        {
          "name": "_blurChanged",
          "type": "bool",
          "offset": "0x2A8",
          "isSerialized": true
        },
        {
          "name": "_blurValueKeyIndex",
          "type": "int[]",
          "offset": "0x2B0",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "get_Parameter",
          "rva": "0x1EC9140",
          "signature": "AnObjectParameterBase get_Parameter()"
        },
        {
          "name": "get_ParentMotion",
          "rva": "0x1EC9240",
          "signature": "AnMotion get_ParentMotion()"
        },
        {
          "name": "get_OffsetObject",
          "rva": "0x5EAC30",
          "signature": "UnityEngine.GameObject get_OffsetObject()"
        },
        {
          "name": "get_ExistOffsetObject",
          "rva": "0x1FB7EB0",
          "signature": "bool get_ExistOffsetObject()"
        },
        {
          "name": "get_BlendModeType",
          "rva": "0x87BFB0",
          "signature": "AnBlendModeTypes get_BlendModeType()"
        },
        {
          "name": "get_ObjectIndex",
          "rva": "0x87C2A0",
          "signature": "int get_ObjectIndex()"
        },
        {
          "name": "get_CurrentPosition",
          "rva": "0x1FB7E30",
          "signature": "UnityEngine.Vector3 get_CurrentPosition()"
        },
        {
          "name": "get_CurrentPositionOffset",
          "rva": "0x1FB7E10",
          "signature": "UnityEngine.Vector3 get_CurrentPositionOffset()"
        },
        {
          "name": "get_CurrentRotate",
          "rva": "0x1FB7E50",
          "signature": "UnityEngine.Vector3 get_CurrentRotate()"
        },
        {
          "name": "get_CurrentScale",
          "rva": "0x1FB7E70",
          "signature": "UnityEngine.Vector3 get_CurrentScale()"
        },
        {
          "name": "get_CurrentShear",
          "rva": "0x1FB7E90",
          "signature": "UnityEngine.Vector2 get_CurrentShear()"
        },
        {
          "name": "get_BaseColor",
          "rva": "0x1FB7E00",
          "signature": "UnityEngine.Color get_BaseColor()"
        },
        {
          "name": "get_BaseAlpha",
          "rva": "0x1FB7DE0",
          "signature": "float get_BaseAlpha()"
        },
        {
          "name": "get_BaseColorOffset",
          "rva": "0x1FB7DF0",
          "signature": "UnityEngine.Color get_BaseColorOffset()"
        },
        {
          "name": "get_BaseAlphaOffset",
          "rva": "0x1FB7DD0",
          "signature": "float get_BaseAlphaOffset()"
        },
        {
          "name": "get_Collider",
          "rva": "0x87C3D0",
          "signature": "UnityEngine.Collider get_Collider()"
        },
        {
          "name": "set_Collider",
          "rva": "0x1EC9290",
          "signature": "void set_Collider(UnityEngine.Collider value)"
        },
        {
          "name": "get_Collider2D",
          "rva": "0x87C3C0",
          "signature": "UnityEngine.Collider2D get_Collider2D()"
        },
        {
          "name": "get_SubCollider",
          "rva": "0x87C3E0",
          "signature": "UnityEngine.Collider get_SubCollider()"
        },
        {
          "name": "get_ExistSubCollider",
          "rva": "0x1EC98C0",
          "signature": "int get_ExistSubCollider()"
        },
        {
          "name": ".ctor",
          "rva": "0x1FB79E0",
          "signature": "void .ctor(UnityEngine.GameObject gameObject)"
        },
        {
          "name": "_CreateEditorData",
          "rva": "0x1FB44A0",
          "signature": "void _CreateEditorData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_ApplyData",
          "rva": "0x1FB3380",
          "signature": "void _ApplyData(AnObjectParameterBase parameter, AnMotion parentMotion)"
        },
        {
          "name": "_CreateData",
          "rva": "0x1FB3E50",
          "signature": "void _CreateData()"
        },
        {
          "name": "_CheckCollision",
          "rva": "0x1FB35E0",
          "signature": "void _CheckCollision()"
        },
        {
          "name": "_CheckParentMotion",
          "rva": "0x1FB3940",
          "signature": "void _CheckParentMotion()"
        },
        {
          "name": "_ResetPrevValue",
          "rva": "0x1FB4960",
          "signature": "void _ResetPrevValue()"
        },
        {
          "name": "_ResetTime",
          "rva": "0x1FB4A70",
          "signature": "void _ResetTime()"
        },
        {
          "name": "_FixData",
          "rva": "0x1FB46F0",
          "signature": "void _FixData()"
        },
        {
          "name": "_FinalizeData",
          "rva": "0x1FB46A0",
          "signature": "void _FinalizeData()"
        },
        {
          "name": "_UpdateBasePlaceOffset",
          "rva": "0x1FB4F70",
          "signature": "void _UpdateBasePlaceOffset()"
        },
        {
          "name": "_UpdatePlaceOffset",
          "rva": "0x1FB5F10",
          "signature": "void _UpdatePlaceOffset()"
        },
        {
          "name": "_SetDepth",
          "rva": "0x1FB4E20",
          "signature": "void _SetDepth()"
        },
        {
          "name": "_CheckUI",
          "rva": "0x1FB3DD0",
          "signature": "void _CheckUI()"
        },
        {
          "name": "_CreateUI",
          "rva": "0x1FB4660",
          "signature": "void _CreateUI()"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1FB5E10",
          "signature": "void _UpdateFirst()"
        },
        {
          "name": "_UpdateSecond",
          "rva": "0x1FB69A0",
          "signature": "void _UpdateSecond()"
        },
        {
          "name": "_UpdateVisible",
          "rva": "0x1FB7900",
          "signature": "void _UpdateVisible()"
        },
        {
          "name": "_UpdateColor",
          "rva": "0x1FB56E0",
          "signature": "void _UpdateColor()"
        },
        {
          "name": "_UpdateTransform",
          "rva": "0x1FB6B70",
          "signature": "void _UpdateTransform(bool forceUpdate)"
        },
        {
          "name": "_UpdateShear",
          "rva": "0x1FB6A50",
          "signature": "void _UpdateShear()"
        },
        {
          "name": "_UpdateBlurValue",
          "rva": "0x1FB52E0",
          "signature": "void _UpdateBlurValue()"
        },
        {
          "name": "_UpdateEnableCollision",
          "rva": "0x1FB5D10",
          "signature": "void _UpdateEnableCollision(bool enable)"
        },
        {
          "name": "_UpdateSortOrder",
          "rva": "0x1FB23A0",
          "signature": "void _UpdateSortOrder()"
        },
        {
          "name": "_UpdateSortLayer",
          "rva": "0x1FB6AE0",
          "signature": "void _UpdateSortLayer()"
        },
        {
          "name": "SetSortOffset",
          "rva": "0x1FB3280",
          "signature": "void SetSortOffset(int sortOffset)"
        },
        {
          "name": "SetSortLayer",
          "rva": "0x1FB3240",
          "signature": "void SetSortLayer(string sortLayerName)"
        },
        {
          "name": "SetColliderThrough",
          "rva": "0x1F8EB00",
          "signature": "void SetColliderThrough(bool through, bool affectChildren)"
        },
        {
          "name": "SetColliderThicknessOffset",
          "rva": "0x1FB31B0",
          "signature": "void SetColliderThicknessOffset(float thicknessOffset, bool affectChildren)"
        },
        {
          "name": "_UpdateColliderThickness",
          "rva": "0x1FB5590",
          "signature": "void _UpdateColliderThickness(bool affectChildren)"
        },
        {
          "name": "SetEnableCollider",
          "rva": "0x1FB31D0",
          "signature": "void SetEnableCollider(bool enable, bool affectChildren)"
        },
        {
          "name": "SetSubCollider",
          "rva": "0x1FB32A0",
          "signature": "void SetSubCollider(UnityEngine.Collider subCollider, bool affectChildren)"
        },
        {
          "name": "GetFlagValue",
          "rva": "0x1FB2E70",
          "signature": "string GetFlagValue(int flagNo)"
        },
        {
          "name": "SetBaseColor",
          "rva": "0x1FB30B0",
          "signature": "void SetBaseColor(UnityEngine.Color value)"
        },
        {
          "name": "SetBaseAlpha",
          "rva": "0x1FB3000",
          "signature": "void SetBaseAlpha(float alpha)"
        },
        {
          "name": "SetBaseColorOffset",
          "rva": "0x1FB3040",
          "signature": "void SetBaseColorOffset(UnityEngine.Color value)"
        },
        {
          "name": "SetBaseAlphaOffset",
          "rva": "0x1FB2FC0",
          "signature": "void SetBaseAlphaOffset(float value)"
        },
        {
          "name": "SetBlurQuality",
          "rva": "0x1FB3120",
          "signature": "void SetBlurQuality(int blurQuality, int blurPrecision, bool affectChildren)"
        },
        {
          "name": "SetBlurValue",
          "rva": "0x1FB3170",
          "signature": "void SetBlurValue(UnityEngine.Vector2 blurValue, bool affectChildren)"
        },
        {
          "name": "_UpdateScreenSize",
          "rva": "0x1FB6980",
          "signature": "void _UpdateScreenSize()"
        }
      ]
    },
    {
      "className": "AnBase",
      "baseClass": "(none)",
      "kind": "plain",
      "notes": "TypeDefIndex 42666, dump line 761355. Root runtime base of the An* object hierarchy (plain C# class, NOT MonoBehaviour - wraps a GameObject/Transform reference). Instance fields run 0x10..0x130. The trailing _tempVector3_0.._tempVector4_0 have low offsets (0x0,0xC,0x18,0x24,0x30,0x3C) that overlap the instance region, so they are STATIC scratch fields (isSerialized=false). _multiplyColor/_colorOffset are the authored color; _current*/_prev* are runtime animation state.",
      "fields": [
        {
          "name": "_root",
          "type": "AnRoot",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_id",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_gameObject",
          "type": "UnityEngine.GameObject",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_transform",
          "type": "UnityEngine.Transform",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_visible",
          "type": "bool",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_visibleInHierarchy",
          "type": "bool",
          "offset": "0x31",
          "isSerialized": true
        },
        {
          "name": "_isInTimeRange",
          "type": "bool",
          "offset": "0x32",
          "isSerialized": true
        },
        {
          "name": "_isResetTime",
          "type": "bool",
          "offset": "0x33",
          "isSerialized": true
        },
        {
          "name": "_objectType",
          "type": "AnObjectTypes",
          "offset": "0x34",
          "isSerialized": true
        },
        {
          "name": "_updateFlag",
          "type": "bool",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_multiplyColor",
          "type": "UnityEngine.Color",
          "offset": "0x3C",
          "isSerialized": true
        },
        {
          "name": "_colorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x4C",
          "isSerialized": true
        },
        {
          "name": "_currentColor",
          "type": "UnityEngine.Color",
          "offset": "0x5C",
          "isSerialized": true
        },
        {
          "name": "_currentColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x6C",
          "isSerialized": true
        },
        {
          "name": "_prevColor",
          "type": "UnityEngine.Color",
          "offset": "0x7C",
          "isSerialized": true
        },
        {
          "name": "_prevColorOffset",
          "type": "UnityEngine.Color",
          "offset": "0x8C",
          "isSerialized": true
        },
        {
          "name": "_visibleByAlpha",
          "type": "bool",
          "offset": "0x9C",
          "isSerialized": true
        },
        {
          "name": "_blurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xA0",
          "isSerialized": true
        },
        {
          "name": "_currentBlurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xA8",
          "isSerialized": true
        },
        {
          "name": "_prevBlurValue",
          "type": "UnityEngine.Vector2",
          "offset": "0xB0",
          "isSerialized": true
        },
        {
          "name": "_blurPrecision",
          "type": "int",
          "offset": "0xB8",
          "isSerialized": true
        },
        {
          "name": "_currentBlurPrecision",
          "type": "int",
          "offset": "0xBC",
          "isSerialized": true
        },
        {
          "name": "_prevBlurPrecision",
          "type": "int",
          "offset": "0xC0",
          "isSerialized": true
        },
        {
          "name": "_blurQuality",
          "type": "int",
          "offset": "0xC4",
          "isSerialized": true
        },
        {
          "name": "_currentBlurQuality",
          "type": "int",
          "offset": "0xC8",
          "isSerialized": true
        },
        {
          "name": "_prevBlurQuality",
          "type": "int",
          "offset": "0xCC",
          "isSerialized": true
        },
        {
          "name": "_isGrayscale",
          "type": "bool",
          "offset": "0xD0",
          "isSerialized": true
        },
        {
          "name": "_prevIsGrayscale",
          "type": "bool",
          "offset": "0xD1",
          "isSerialized": true
        },
        {
          "name": "_layerName",
          "type": "string",
          "offset": "0xD8",
          "isSerialized": true
        },
        {
          "name": "_layerIndex",
          "type": "int",
          "offset": "0xE0",
          "isSerialized": true
        },
        {
          "name": "_sortOffset",
          "type": "int",
          "offset": "0xE4",
          "isSerialized": true
        },
        {
          "name": "_localSortOffset",
          "type": "int",
          "offset": "0xE8",
          "isSerialized": true
        },
        {
          "name": "_sortLayerName",
          "type": "string",
          "offset": "0xF0",
          "isSerialized": true
        },
        {
          "name": "_sortOrderIndex",
          "type": "int",
          "offset": "0xF8",
          "isSerialized": true
        },
        {
          "name": "_sortOrder",
          "type": "int",
          "offset": "0xFC",
          "isSerialized": true
        },
        {
          "name": "_sortOrderIndexForDrawTextLater",
          "type": "int",
          "offset": "0x100",
          "isSerialized": true
        },
        {
          "name": "_motionSpeed",
          "type": "float",
          "offset": "0x104",
          "isSerialized": true
        },
        {
          "name": "_enableCollider",
          "type": "bool",
          "offset": "0x108",
          "isSerialized": true
        },
        {
          "name": "_colliderThrough",
          "type": "bool",
          "offset": "0x109",
          "isSerialized": true
        },
        {
          "name": "_colliderThicknessOffset",
          "type": "float",
          "offset": "0x10C",
          "isSerialized": true
        },
        {
          "name": "_stencilRef",
          "type": "int",
          "offset": "0x110",
          "isSerialized": true
        },
        {
          "name": "_prevStencilRef",
          "type": "int",
          "offset": "0x114",
          "isSerialized": true
        },
        {
          "name": "_localStencilRefOffset",
          "type": "int",
          "offset": "0x118",
          "isSerialized": true
        },
        {
          "name": "_stencilCompareFunc",
          "type": "AnStencilCompareFuncTypes",
          "offset": "0x11C",
          "isSerialized": true
        },
        {
          "name": "_prevStencilCompareFunc",
          "type": "AnStencilCompareFuncTypes",
          "offset": "0x120",
          "isSerialized": true
        },
        {
          "name": "_localStencilCompareFunc",
          "type": "AnStencilCompareFuncTypes",
          "offset": "0x124",
          "isSerialized": true
        },
        {
          "name": "_timeModeType",
          "type": "AnTimeModeTypes",
          "offset": "0x128",
          "isSerialized": true
        },
        {
          "name": "_onAfterUpdateFirst",
          "type": "System.Action",
          "offset": "0x130",
          "isSerialized": true
        },
        {
          "name": "_tempVector3_0",
          "type": "UnityEngine.Vector3",
          "offset": "0x0 (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_1",
          "type": "UnityEngine.Vector3",
          "offset": "0xC (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_2",
          "type": "UnityEngine.Vector3",
          "offset": "0x18 (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_3",
          "type": "UnityEngine.Vector3",
          "offset": "0x24 (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector3_4",
          "type": "UnityEngine.Vector3",
          "offset": "0x30 (static)",
          "isSerialized": false
        },
        {
          "name": "_tempVector4_0",
          "type": "UnityEngine.Vector4",
          "offset": "0x3C (static)",
          "isSerialized": false
        }
      ],
      "methods": [
        {
          "name": "get_Root",
          "rva": "0x4841B0",
          "signature": "AnRoot get_Root()"
        },
        {
          "name": "get_GameObject",
          "rva": "0x484170",
          "signature": "UnityEngine.GameObject get_GameObject()"
        },
        {
          "name": "get_Transform",
          "rva": "0x484190",
          "signature": "UnityEngine.Transform get_Transform()"
        },
        {
          "name": "get_ID",
          "rva": "0x484180",
          "signature": "string get_ID()"
        },
        {
          "name": "get_Visible",
          "rva": "0x5CF820",
          "signature": "bool get_Visible()"
        },
        {
          "name": "get_VisibleInHierarchy",
          "rva": "0x5EB9C0",
          "signature": "bool get_VisibleInHierarchy()"
        },
        {
          "name": "get_ObjectType",
          "rva": "0x5B53B0",
          "signature": "AnObjectTypes get_ObjectType()"
        },
        {
          "name": "get_IsGrayscale",
          "rva": "0x644090",
          "signature": "bool get_IsGrayscale()"
        },
        {
          "name": "_CreateData",
          "rva": "0x4929B0",
          "signature": "void _CreateData() [stub]"
        },
        {
          "name": "_FixData",
          "rva": "0x4929B0",
          "signature": "void _FixData() [stub]"
        },
        {
          "name": "_FinalizeData",
          "rva": "0x4929B0",
          "signature": "void _FinalizeData() [stub]"
        },
        {
          "name": "_ResetPrevValue",
          "rva": "0x1F8ED20",
          "signature": "void _ResetPrevValue()"
        },
        {
          "name": "_Update",
          "rva": "0x1F8EF50",
          "signature": "void _Update()"
        },
        {
          "name": "_UpdateForce",
          "rva": "0x1F8EDC0",
          "signature": "void _UpdateForce()"
        },
        {
          "name": "_UpdateFirst",
          "rva": "0x1F8EDB0",
          "signature": "void _UpdateFirst()"
        },
        {
          "name": "_UpdateSecond",
          "rva": "0x1F8EE20",
          "signature": "void _UpdateSecond()"
        },
        {
          "name": "_ResetTime",
          "rva": "0x4929B0",
          "signature": "void _ResetTime() [stub]"
        },
        {
          "name": "SetVisible",
          "rva": "0x1F8ECE0",
          "signature": "void SetVisible(bool visible)"
        },
        {
          "name": "SetMultiplyColor",
          "rva": "0x1F8EC80",
          "signature": "void SetMultiplyColor(UnityEngine.Color value)"
        },
        {
          "name": "SetMultiplyAlpha",
          "rva": "0x1F8EC40",
          "signature": "void SetMultiplyAlpha(float alpha)"
        },
        {
          "name": "SetColorOffset",
          "rva": "0x1F8EB10",
          "signature": "void SetColorOffset(UnityEngine.Color value)"
        },
        {
          "name": "SetAlphaOffset",
          "rva": "0x1F8EAA0",
          "signature": "void SetAlphaOffset(float value)"
        },
        {
          "name": "SetGrayscale",
          "rva": "0x1F8EB70",
          "signature": "void SetGrayscale(bool enable)"
        },
        {
          "name": "SetLayer",
          "rva": "0x1F8EBB0",
          "signature": "void SetLayer(string layerName)"
        },
        {
          "name": "SetLayer",
          "rva": "0x1F8EBF0",
          "signature": "void SetLayer(int layerIndex)"
        },
        {
          "name": "SetSortOffset",
          "rva": "0xFF75A0",
          "signature": "void SetSortOffset(int sortOffset)"
        },
        {
          "name": "SetSortLayer",
          "rva": "0x4D6FE0",
          "signature": "void SetSortLayer(string sortLayerName)"
        },
        {
          "name": "SetTimeModeType",
          "rva": "0x1F8ECD0",
          "signature": "void SetTimeModeType(AnTimeModeTypes timeModeType, bool affectChildren)"
        },
        {
          "name": "SetMotionSpeed",
          "rva": "0x1F8EC30",
          "signature": "void SetMotionSpeed(float speed, bool affectChildren)"
        },
        {
          "name": "_UpdateStencilRef",
          "rva": "0x1F8EEF0",
          "signature": "void _UpdateStencilRef(bool affectChildren)"
        },
        {
          "name": "_UpdateStencilCompareFunc",
          "rva": "0x1F8EE80",
          "signature": "void _UpdateStencilCompareFunc(bool affectChildren)"
        },
        {
          "name": "SetBlurQuality",
          "rva": "0x1F8EAE0",
          "signature": "void SetBlurQuality(int blurQuality, int blurPrecision, bool affectChildren)"
        },
        {
          "name": "SetBlurValue",
          "rva": "0x6441E0",
          "signature": "void SetBlurValue(UnityEngine.Vector2 blurValue, bool affectChildren)"
        }
      ]
    }
  ]
}

=== AGENT a70603651fff8ee6a ===
{
  "classes": [
    {
      "className": "AnMeshParameter",
      "baseClass": "AnimateToUnity.AnScriptableObject",
      "kind": "ScriptableObject",
      "notes": "ASSIGNED root type. AnimateToUnity namespace, TypeDefIndex 42743, dump line 763620. Serialized bundle asset (ScriptableObject). Typetree binds NAMESPACE 'AnimateToUnity' + class name 'AnMeshParameter' + field name/order. Inherited serialized field from AnScriptableObject: _id (string) comes FIRST in the typetree (base fields precede derived). The Hashtable field (_customMeshInfoParameterTable) is NOT Unity-serializable and will NOT appear in the typetree (runtime-built in _Initialize) — listed with isSerialized true only per the offset rule; exclude from the ported [Serializable]/typetree layout. Actual serialized order: _id, _customMeshInfoParameterList, _meshParameterGroupList, _initialized, _rootInstanceTable. Real data lives in _meshParameterGroupList (groups -> mesh infos with verts/uv) and _customMeshInfoParameterList.",
      "fields": [
        {
          "name": "_customMeshInfoParameterList",
          "type": "List<AnimateToUnity.AnCustomMeshInfoParameter>",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_meshParameterGroupList",
          "type": "List<AnimateToUnity.AnMeshInfoParameterGroup>",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_customMeshInfoParameterTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_initialized",
          "type": "bool",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_rootInstanceTable",
          "type": "List<int>",
          "offset": "0x40",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "get_MeshParameterGroupList",
          "rva": "0x484190",
          "signature": "List<AnMeshInfoParameterGroup> get_MeshParameterGroupList()"
        },
        {
          "name": "set_MeshParameterGroupList",
          "rva": "0x48B7B0",
          "signature": "void set_MeshParameterGroupList(List<AnMeshInfoParameterGroup> value)"
        },
        {
          "name": "get_CustomMeshInfoParameterList",
          "rva": "0x484170",
          "signature": "List<AnCustomMeshInfoParameter> get_CustomMeshInfoParameterList()"
        },
        {
          "name": "set_CustomMeshInfoParameterList",
          "rva": "0x48B790",
          "signature": "void set_CustomMeshInfoParameterList(List<AnCustomMeshInfoParameter> value)"
        },
        {
          "name": "AddRoot",
          "rva": "0x1FC8060",
          "signature": "void AddRoot(AnRoot root)"
        },
        {
          "name": "_Initialize",
          "rva": "0x1FC8720",
          "signature": "void _Initialize(bool isWriteAlphaChannel)"
        },
        {
          "name": "_CreateMesh",
          "rva": "0x1FC81A0",
          "signature": "bool _CreateMesh(string textureName, List<UnityEngine.Mesh> meshList, bool useCustomMesh, AnMeshInfoParameter meshInfo, UnityEngine.Mesh mesh)"
        },
        {
          "name": "_GetCustomMeshInfoParam",
          "rva": "0x1FC8390",
          "signature": "AnCustomMeshInfoParameter _GetCustomMeshInfoParam(string textureName)"
        },
        {
          "name": "_GetMaterial",
          "rva": "0x1FC8470",
          "signature": "bool _GetMaterial(string textureName, AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, bool useCustomMesh, UnityEngine.Material material)"
        },
        {
          "name": "_Destroy",
          "rva": "0x1FC82A0",
          "signature": "void _Destroy(AnRoot root)"
        },
        {
          "name": "_SearchMesh",
          "rva": "0x1FC8920",
          "signature": "bool _SearchMesh(string textureName, AnMeshInfoParameterGroup meshInfoParamGroup, AnMeshInfoParameter meshInfoParam)"
        },
        {
          "name": ".ctor",
          "rva": "0x6EA790",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnScriptableObject",
      "baseClass": "UnityEngine.ScriptableObject",
      "kind": "ScriptableObject",
      "notes": "Base of AnMeshParameter (and all An* SO data assets). AnimateToUnity namespace, TypeDefIndex 42669, dump line 761527. Contributes one inherited serialized field (_id) that precedes the derived class's fields in the Unity typetree.",
      "fields": [
        {
          "name": "_id",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "get_ID",
          "rva": "0x484180",
          "signature": "string get_ID()"
        },
        {
          "name": "set_ID",
          "rva": "0x48A200",
          "signature": "void set_ID(string value)"
        },
        {
          "name": ".ctor",
          "rva": "0x70D820",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnMeshInfoParameterGroup",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42742, dump line 763575. Plain [Serializable] data class nested in AnMeshParameter._meshParameterGroupList. Represents one texture-set/atlas and the list of mesh infos packed into it. NOTE: _meshParameter (0x10) is a BACK-REFERENCE up to the owning AnMeshParameter — would cause circular typetree recursion; almost certainly re-wired at runtime in _Initialize (treat as [NonSerialized] in the port). The two Hashtable fields (_meshInfoParameterTable, _materialTable) are NOT Unity-serializable runtime caches — exclude from typetree. Effective serialized order: _textureSetName, _textureSetSize, _textureSetColor(PPtr), _textureSetAlpha(PPtr), _textureSetColorFormat, _textureSetAlphaFormat, _textureCombinationType, _meshInfoParameterList, _isWriteAlphaChannel. Texture refs serialize as PPtr<Texture>.",
      "fields": [
        {
          "name": "_meshParameter",
          "type": "AnimateToUnity.AnMeshParameter",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_textureSetName",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_textureSetSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_textureSetColor",
          "type": "UnityEngine.Texture",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_textureSetAlpha",
          "type": "UnityEngine.Texture",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_textureSetColorFormat",
          "type": "AnimateToUnity.AnColorTextureFormatTypes",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_textureSetAlphaFormat",
          "type": "AnimateToUnity.AnAlphaTextureFormatTypes",
          "offset": "0x3C",
          "isSerialized": true
        },
        {
          "name": "_textureCombinationType",
          "type": "AnimateToUnity.AnTextureCombinationTypes",
          "offset": "0x40",
          "isSerialized": true
        },
        {
          "name": "_meshInfoParameterList",
          "type": "List<AnimateToUnity.AnMeshInfoParameter>",
          "offset": "0x48",
          "isSerialized": true
        },
        {
          "name": "_meshInfoParameterTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x50",
          "isSerialized": true
        },
        {
          "name": "_materialTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x58",
          "isSerialized": true
        },
        {
          "name": "_isWriteAlphaChannel",
          "type": "bool",
          "offset": "0x60",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "_Initialize",
          "rva": "0x1FC6DD0",
          "signature": "void _Initialize(bool isWriteAlphaChannel)"
        },
        {
          "name": "_CreateMesh",
          "rva": "0x1FC66B0",
          "signature": "bool _CreateMesh(string textureName, List<UnityEngine.Mesh> meshList, bool useCustomMesh, AnMeshInfoParameter meshInfo, UnityEngine.Mesh mesh)"
        },
        {
          "name": "_GetMaterial",
          "rva": "0x1FC6C00",
          "signature": "bool _GetMaterial(string textureName, AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, bool useCustomMesh, UnityEngine.Material material)"
        },
        {
          "name": "_CreateMaterial",
          "rva": "0x1FC5C50",
          "signature": "void _CreateMaterial(AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, UnityEngine.Material material)"
        },
        {
          "name": "_CreateCustomMeshMaterial",
          "rva": "0x1FC5300",
          "signature": "void _CreateCustomMeshMaterial(UnityEngine.Texture colorTexture, UnityEngine.Texture alphaTexture, AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, UnityEngine.Material material)"
        },
        {
          "name": "_Destroy",
          "rva": "0x1FC6880",
          "signature": "void _Destroy()"
        },
        {
          "name": "_SearchMesh",
          "rva": "0x1FC6FE0",
          "signature": "bool _SearchMesh(string textureName, AnMeshInfoParameter meshInfoParam)"
        },
        {
          "name": ".ctor",
          "rva": "0x1FC7270",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnMeshInfoParameter",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42741, dump line 763525. Plain [Serializable] per-sprite mesh record (THIS is the mesh verts/UV/index payload). One entry per texture region inside a group's atlas. _size/_offset = quad size+offset (pixels), _uvSize/_uvOffset = atlas UV rect, _rotated = atlas-rotated-90 flag, _sliceRange (Vector4) = 9-slice borders for NineSlice meshType. _baseMesh / _baseCustomMesh are UnityEngine.Mesh PPtr refs (the actual triangle indices live in the Mesh asset, not here); _baseMeshVertices / _baseCustomMeshVertices are cached Vector3[] vertex arrays. UVs produced at runtime by _GetUVList (RVA 0x1FC7D50) from _uvOffset/_uvSize/_rotated. NOTE: _meshInfoParameterGroup (0x10) is a back-reference -> treat as [NonSerialized] (rewired in _Initialize) to avoid circular typetree recursion. Mesh refs serialize as PPtr<Mesh>; Vector3[] serialize as arrays.",
      "fields": [
        {
          "name": "_meshInfoParameterGroup",
          "type": "AnimateToUnity.AnMeshInfoParameterGroup",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_textureName",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_fixTextureName",
          "type": "string",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_size",
          "type": "UnityEngine.Vector2",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_offset",
          "type": "UnityEngine.Vector2",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_uvSize",
          "type": "UnityEngine.Vector2",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_uvOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x40",
          "isSerialized": true
        },
        {
          "name": "_rotated",
          "type": "bool",
          "offset": "0x48",
          "isSerialized": true
        },
        {
          "name": "_meshType",
          "type": "AnimateToUnity.AnMeshTypes",
          "offset": "0x4C",
          "isSerialized": true
        },
        {
          "name": "_sliceRange",
          "type": "UnityEngine.Vector4",
          "offset": "0x50",
          "isSerialized": true
        },
        {
          "name": "_baseMesh",
          "type": "UnityEngine.Mesh",
          "offset": "0x60",
          "isSerialized": true
        },
        {
          "name": "_baseMeshVertices",
          "type": "UnityEngine.Vector3[]",
          "offset": "0x68",
          "isSerialized": true
        },
        {
          "name": "_baseCustomMesh",
          "type": "UnityEngine.Mesh",
          "offset": "0x70",
          "isSerialized": true
        },
        {
          "name": "_baseCustomMeshVertices",
          "type": "UnityEngine.Vector3[]",
          "offset": "0x78",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "get_Vertices",
          "rva": "0x4924E0",
          "signature": "Vector3[] get_Vertices()  // returns _baseMeshVertices"
        },
        {
          "name": "get_CustomMeshVertices",
          "rva": "0x4A74D0",
          "signature": "Vector3[] get_CustomMeshVertices()  // returns _baseCustomMeshVertices"
        },
        {
          "name": "_Initialize",
          "rva": "0x1FC7EF0",
          "signature": "void _Initialize()"
        },
        {
          "name": "_CreateMesh",
          "rva": "0x1FC72D0",
          "signature": "UnityEngine.Mesh _CreateMesh(List<UnityEngine.Mesh> meshList, bool useCustomMesh)"
        },
        {
          "name": "_GetUVList",
          "rva": "0x1FC7D50",
          "signature": "UnityEngine.Vector2[] _GetUVList()"
        },
        {
          "name": "_Destroy",
          "rva": "0x1FC7B80",
          "signature": "void _Destroy()"
        },
        {
          "name": ".ctor",
          "rva": "0x1FC7F30",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnCustomMeshInfoParameter",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42738, dump line 763401. Plain [Serializable] data class nested in AnMeshParameter._customMeshInfoParameterList. Per-texture override that replaces the default flat quad with a primitive (_primitiveMeshType) or an authored _customMesh, plus transform/UV offsets and margins. _meshParameter (0x10) is a back-reference -> treat as [NonSerialized]. _customMesh is PPtr<Mesh>; _textureColor/_textureAlpha are PPtr<Texture>. Booleans at 0x74-0x77 pack tightly (1 byte each).",
      "fields": [
        {
          "name": "_meshParameter",
          "type": "AnimateToUnity.AnMeshParameter",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_textureName",
          "type": "string",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_primitiveMeshType",
          "type": "AnimateToUnity.AnPrimitiveMeshTypes",
          "offset": "0x20",
          "isSerialized": true
        },
        {
          "name": "_customMesh",
          "type": "UnityEngine.Mesh",
          "offset": "0x28",
          "isSerialized": true
        },
        {
          "name": "_textureColor",
          "type": "UnityEngine.Texture",
          "offset": "0x30",
          "isSerialized": true
        },
        {
          "name": "_textureAlpha",
          "type": "UnityEngine.Texture",
          "offset": "0x38",
          "isSerialized": true
        },
        {
          "name": "_positionOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x40",
          "isSerialized": true
        },
        {
          "name": "_rotateOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x4C",
          "isSerialized": true
        },
        {
          "name": "_scaleOffset",
          "type": "UnityEngine.Vector3",
          "offset": "0x58",
          "isSerialized": true
        },
        {
          "name": "_uvPositionOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x64",
          "isSerialized": true
        },
        {
          "name": "_uvScaleOffset",
          "type": "UnityEngine.Vector2",
          "offset": "0x6C",
          "isSerialized": true
        },
        {
          "name": "_cullingOn",
          "type": "bool",
          "offset": "0x74",
          "isSerialized": true
        },
        {
          "name": "_invertNormal",
          "type": "bool",
          "offset": "0x75",
          "isSerialized": true
        },
        {
          "name": "_keepMeshSize",
          "type": "bool",
          "offset": "0x76",
          "isSerialized": true
        },
        {
          "name": "_keepMeshAspect",
          "type": "bool",
          "offset": "0x77",
          "isSerialized": true
        },
        {
          "name": "_marginTop",
          "type": "float",
          "offset": "0x78",
          "isSerialized": true
        },
        {
          "name": "_marginButtom",
          "type": "float",
          "offset": "0x7C",
          "isSerialized": true
        },
        {
          "name": "_marginRight",
          "type": "float",
          "offset": "0x80",
          "isSerialized": true
        },
        {
          "name": "_marginLeft",
          "type": "float",
          "offset": "0x84",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": ".ctor",
          "rva": "0x1FC4910",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnMeshParameterGroup",
      "baseClass": "System.Object",
      "kind": "plain",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42744, dump line 763644. RUNTIME container/aggregator (NOT a serialized bundle field of AnMeshParameter — distinct type, do NOT confuse with AnMeshInfoParameterGroup). Holds runtime lists of AnMeshParameter assets and the not-shared mesh/material caches. Included for completeness; the port can build it at runtime. _notSharedMaterialTable is a Hashtable cache.",
      "fields": [
        {
          "name": "_meshParameterList",
          "type": "List<AnimateToUnity.AnMeshParameter>",
          "offset": "0x10",
          "isSerialized": true
        },
        {
          "name": "_notSharedMeshList",
          "type": "List<UnityEngine.Mesh>",
          "offset": "0x18",
          "isSerialized": true
        },
        {
          "name": "_notSharedMaterialTable",
          "type": "System.Collections.Hashtable",
          "offset": "0x20",
          "isSerialized": true
        }
      ],
      "methods": [
        {
          "name": "_Initialize",
          "rva": "0x1EC5490",
          "signature": "void _Initialize(bool isWriteAlpha)"
        },
        {
          "name": "AddRoot",
          "rva": "0x1EC48A0",
          "signature": "void AddRoot(AnRoot root)"
        },
        {
          "name": "_CreateMesh",
          "rva": "0x1EC4BF0",
          "signature": "bool _CreateMesh(string textureName, bool useCustomMesh, AnMeshInfoParameter meshInfo, UnityEngine.Mesh mesh)"
        },
        {
          "name": "_GetMaterial",
          "rva": "0x1EC52E0",
          "signature": "bool _GetMaterial(string textureName, AnShaderTypes shaderType, int stencilRef, int baseStencilRef, AnStencilCompareFuncTypes stencilCompareFunc, bool useCustomMesh, UnityEngine.Material material)"
        },
        {
          "name": "_CloneMaterial",
          "rva": "0x1EC4950",
          "signature": "bool _CloneMaterial(UnityEngine.Material baseMaterial, string id, UnityEngine.Material material)"
        },
        {
          "name": "_Destroy",
          "rva": "0x1EC4D40",
          "signature": "void _Destroy(AnRoot root)"
        },
        {
          "name": ".ctor",
          "rva": "0x4883F0",
          "signature": "void .ctor()"
        }
      ]
    },
    {
      "className": "AnMeshTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42692, dump line 761883. int32 enum. Values sequential from 0 in declaration order (dump shows no explicit literals). Used by AnMeshInfoParameter._meshType.",
      "fields": [
        {
          "name": "Normal",
          "type": "int",
          "offset": "0",
          "isSerialized": false
        },
        {
          "name": "NineSlice",
          "type": "int",
          "offset": "1",
          "isSerialized": false
        },
        {
          "name": "Mesh",
          "type": "int",
          "offset": "2",
          "isSerialized": false
        },
        {
          "name": "Model",
          "type": "int",
          "offset": "3",
          "isSerialized": false
        }
      ],
      "methods": []
    },
    {
      "className": "AnPrimitiveMeshTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42704, dump line 762020. int32 enum, values 0..5 sequential. Used by AnCustomMeshInfoParameter._primitiveMeshType.",
      "fields": [
        {
          "name": "None",
          "type": "int",
          "offset": "0",
          "isSerialized": false
        },
        {
          "name": "Sphere",
          "type": "int",
          "offset": "1",
          "isSerialized": false
        },
        {
          "name": "Cube",
          "type": "int",
          "offset": "2",
          "isSerialized": false
        },
        {
          "name": "Ring",
          "type": "int",
          "offset": "3",
          "isSerialized": false
        },
        {
          "name": "Cylinder",
          "type": "int",
          "offset": "4",
          "isSerialized": false
        },
        {
          "name": "Plane",
          "type": "int",
          "offset": "5",
          "isSerialized": false
        }
      ],
      "methods": []
    },
    {
      "className": "AnTextureCombinationTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42701, dump line 761988. int32 enum, values 0..3. Used by AnMeshInfoParameterGroup._textureCombinationType. Describes how color+alpha textures combine.",
      "fields": [
        {
          "name": "None",
          "type": "int",
          "offset": "0",
          "isSerialized": false
        },
        {
          "name": "ColorRGB_And_AlphaR",
          "type": "int",
          "offset": "1",
          "isSerialized": false
        },
        {
          "name": "ColorRGB_And_AlphaA",
          "type": "int",
          "offset": "2",
          "isSerialized": false
        },
        {
          "name": "ColorRGBA",
          "type": "int",
          "offset": "3",
          "isSerialized": false
        }
      ],
      "methods": []
    },
    {
      "className": "AnColorTextureFormatTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42702, dump line 761999. int32 enum, values 0..3. Used by AnMeshInfoParameterGroup._textureSetColorFormat.",
      "fields": [
        {
          "name": "Compress",
          "type": "int",
          "offset": "0",
          "isSerialized": false
        },
        {
          "name": "RGB16Bit",
          "type": "int",
          "offset": "1",
          "isSerialized": false
        },
        {
          "name": "RGB24Bit",
          "type": "int",
          "offset": "2",
          "isSerialized": false
        },
        {
          "name": "None",
          "type": "int",
          "offset": "3",
          "isSerialized": false
        }
      ],
      "methods": []
    },
    {
      "className": "AnAlphaTextureFormatTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42703, dump line 762010. int32 enum, values 0..2. Used by AnMeshInfoParameterGroup._textureSetAlphaFormat.",
      "fields": [
        {
          "name": "Compress",
          "type": "int",
          "offset": "0",
          "isSerialized": false
        },
        {
          "name": "A8Bit",
          "type": "int",
          "offset": "1",
          "isSerialized": false
        },
        {
          "name": "None",
          "type": "int",
          "offset": "2",
          "isSerialized": false
        }
      ],
      "methods": []
    },
    {
      "className": "AnShaderTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42679, dump line 761694. int32 enum, values 0..26 sequential. The An2U blend/shader-mode enum (the 'blend enum'). NOT a field on the mesh data classes but consumed by AnMeshParameter._GetMaterial/_CreateMaterial and AnMeshInfoParameterGroup material methods; needed for the material port.",
      "fields": [
        {
          "name": "Normal",
          "type": "int",
          "offset": "0",
          "isSerialized": false
        },
        {
          "name": "Add",
          "type": "int",
          "offset": "1",
          "isSerialized": false
        },
        {
          "name": "Sub",
          "type": "int",
          "offset": "2",
          "isSerialized": false
        },
        {
          "name": "Multiply",
          "type": "int",
          "offset": "3",
          "isSerialized": false
        },
        {
          "name": "HardLight",
          "type": "int",
          "offset": "4",
          "isSerialized": false
        },
        {
          "name": "Invert",
          "type": "int",
          "offset": "5",
          "isSerialized": false
        },
        {
          "name": "Opaque",
          "type": "int",
          "offset": "6",
          "isSerialized": false
        },
        {
          "name": "Mask",
          "type": "int",
          "offset": "7",
          "isSerialized": false
        },
        {
          "name": "AlphaMask",
          "type": "int",
          "offset": "8",
          "isSerialized": false
        },
        {
          "name": "AlphaMaskMultiply",
          "type": "int",
          "offset": "9",
          "isSerialized": false
        },
        {
          "name": "Grayscale",
          "type": "int",
          "offset": "10",
          "isSerialized": false
        },
        {
          "name": "StencilMask",
          "type": "int",
          "offset": "11",
          "isSerialized": false
        },
        {
          "name": "StencilAlphaMask",
          "type": "int",
          "offset": "12",
          "isSerialized": false
        },
        {
          "name": "ObjectMask",
          "type": "int",
          "offset": "13",
          "isSerialized": false
        },
        {
          "name": "ObjectAlphaMask",
          "type": "int",
          "offset": "14",
          "isSerialized": false
        },
        {
          "name": "Normal3D",
          "type": "int",
          "offset": "15",
          "isSerialized": false
        },
        {
          "name": "Add3D",
          "type": "int",
          "offset": "16",
          "isSerialized": false
        },
        {
          "name": "NormalBlur",
          "type": "int",
          "offset": "17",
          "isSerialized": false
        },
        {
          "name": "AddBlur",
          "type": "int",
          "offset": "18",
          "isSerialized": false
        },
        {
          "name": "MultiplyBlur",
          "type": "int",
          "offset": "19",
          "isSerialized": false
        },
        {
          "name": "GrayscaleBlur",
          "type": "int",
          "offset": "20",
          "isSerialized": false
        },
        {
          "name": "NormalHorizontalFade",
          "type": "int",
          "offset": "21",
          "isSerialized": false
        },
        {
          "name": "NormalVerticalFade",
          "type": "int",
          "offset": "22",
          "isSerialized": false
        },
        {
          "name": "NormalGradation",
          "type": "int",
          "offset": "23",
          "isSerialized": false
        },
        {
          "name": "AddGradation",
          "type": "int",
          "offset": "24",
          "isSerialized": false
        },
        {
          "name": "MultiplyGradation",
          "type": "int",
          "offset": "25",
          "isSerialized": false
        },
        {
          "name": "GrayscaleGradation",
          "type": "int",
          "offset": "26",
          "isSerialized": false
        }
      ],
      "methods": []
    },
    {
      "className": "AnStencilCompareFuncTypes",
      "baseClass": "System.Enum",
      "kind": "enum",
      "notes": "AnimateToUnity namespace, TypeDefIndex 42705, dump line 762033. int32 enum, values 0..9 sequential. Consumed by the material/get-material methods of AnMeshParameter & AnMeshInfoParameterGroup (stencilCompareFunc args). Needed for the mesh->material port.",
      "fields": [
        {
          "name": "None",
          "type": "int",
          "offset": "0",
          "isSerialized": false
        },
        {
          "name": "Disabled",
          "type": "int",
          "offset": "1",
          "isSerialized": false
        },
        {
          "name": "Never",
          "type": "int",
          "offset": "2",
          "isSerialized": false
        },
        {
          "name": "Less",
          "type": "int",
          "offset": "3",
          "isSerialized": false
        },
        {
          "name": "Equal",
          "type": "int",
          "offset": "4",
          "isSerialized": false
        },
        {
          "name": "LessEqual",
          "type": "int",
          "offset": "5",
          "isSerialized": false
        },
        {
          "name": "Greater",
          "type": "int",
          "offset": "6",
          "isSerialized": false
        },
        {
          "name": "NotEqual",
          "type": "int",
          "offset": "7",
          "isSerialized": false
        },
        {
          "name": "GreaterEqual",
          "type": "int",
          "offset": "8",
          "isSerialized": false
        },
        {
          "name": "Always",
          "type": "int",
          "offset": "9",
          "isSerialized": false
        }
      ],
      "methods": []
    }
  ]
}

=== AGENT a44402fd1c673e4e4 ===
I now have all bodies decoded. Here is the precise port spec.

---

# Gallop.FlashPlayer / Gallop.FlashActionPlayer — Port Spec

Both are `UnityEngine.MonoBehaviour`. FlashActionPlayer is the **outer wrapper** (loads/instantiates the flash prefab, owns one FlashPlayer); FlashPlayer is the **thin façade** over the AnimateToUnity runtime (`AnRoot` + `AnMotion` + `AnPlane`/`AnText`). UmaViewer's gacha code drives `FlashActionPlayer.Load(...).Play(label, ...)`.

Native-sub → managed mapping (inferred from usage, consistent across all bodies):
- `get_gameObject` / `get_transform`; `GameObject.activeSelf` / `SetActive` / `set_layer`; `Object.Destroy`; `Object == null`.
- `string.IsNullOrEmpty`, string equality.
- `GetComponent<AnRoot>` / `GetComponent<FlashActionPlayer>` (type-token component get).
- **AnRoot finders** `AnRoot.Get<T>(searchRootGO, name, fullMatch)` — type token selects `AnMotion`/`AnPlane`/`AnText`; plus a dedicated `AnRoot.GetMotion(...)`.
- **AnMotion**: `Play(label,int frameOffset)`, `Play(label,float timeOffset)`, `Play(label)`, `Stop()`, `SetActionCallBack(label,Action,actionType)`, `AddActionCallBack(label,actionType,Action<object>,obj,-1)`, `FindLabelIndex(label)`, and vtable slots: **+664 SetSortOffset(int)**, **+680 SetSortLayer(string)**, **+712 Pause/SetSpeed(speed,bool)**, **+536/+544 set Color**, **+552/+560 set Alpha**, current-label at `+360`, speed at `+260`, label-list at `+320`.
- **AnRoot vtable +376 SetVisible(bool)**.
- **AnPlane**: `SetTexture(tex, alphaTex, ..., keepSize, ..., keepCenter, uvScaleX,uvScaleY,uvOffX,uvOffY,0)`, `SetVertexColor(index,Color)`, `gameObject` at `+32`.
- **AnText**: `set_Text(string)`, `set_Color(Color)`.

---

## FlashPlayer — fields (exact names + offsets)
```
int        _sortOffset;       // 0x20
string     _sortLayer;        // 0x28
bool       _isOneShot;        // 0x30
string     _playLabel;        // 0x38  (ctor seeds a default label const)
bool       _isInit;           // 0x40
System.Action _endFunction;   // 0x48
AnMotion   _motion;           // 0x50  (the ROOT motion / current target motion)
AnRoot     _root;             // 0x58
float      _lastMotionSpeed;  // 0x60
bool       _pause;            // 0x64
```
Properties: `SortOffset{get;set}` (setter writes `_sortOffset`, calls `Init`, then applies to all motions), `SortLayer{get;set}` (setter writes `_sortLayer`, `Init`, apply-all), `IsOneShot{get;set}`, `Motion{get;set}` (`get`→`_motion`; `set` not in dump — trivial field write), `Root{get}`→`_root`, `IsPaused{get}` (RVA 0x5EB150 not in index; returns `_pause`).

## FlashPlayer — methods

**`void Init(string strPlayMot)`** — lazy init, the heart of `_root`/`_motion` resolution.
1. If `_isInit` already true → no-op.
2. Cache `gameObject.activeSelf`; force `SetActive(true)` (so child lookups work even if disabled).
3. `_root = GetComponent<AnRoot>()` (resolved via the transform/owner; in practice `GetComponentInChildren<AnRoot>` on the instantiated flash prefab).
4. `_motion = _root.GetMotion(strPlayMot)` (root/main `AnMotion`, looked up by the play-label/object name; type token = AnMotion).
5. If `_motion != null` → apply current `_sortOffset` to every motion (the internal `SetSortOffset` loop, slot +664).
6. `_isInit = true`; restore `SetActive(cachedActiveSelf)`.

**`bool Play(System.Action endFunction)`** — `return Play(_playLabel, endFunction, (int)0);`

**`bool Play(string label, System.Action endFunction, int frameOffset)`** — primary play.
1. `gameObject.SetActive(true)`.
2. `Init(defaultLabel)` (the `aJ1t` const — empty/default; ensures `_root`/`_motion`).
3. `_endFunction = endFunction`.
4. Build an end-callback delegate that targets **this.End** (`new Action(this.End)`).
5. If `_motion != null` → `_motion.SetActionCallBack(label, endDelegate, actionType=2)` (registers End to fire at the motion's end/label-2 event).
6. `return _motion.Play(label, frameOffset);` (AnMotion.Play int-offset).

**`bool Play(string label, System.Action endFunction, float timeOffset)`** — identical to the int overload except the last call is `_motion.Play(label, timeOffset)` (float-offset).

**`bool PlayWithChildren(string label, string[] children, System.Action endFunction, int frameOffset)`**
1. `Play(label, endFunction, frameOffset)` (root motion).
2. For each `name` in `children`: `var m = _root.GetMotion(name)`; if `m != null` → set its flag (`m+348 = 1`) and `m.Play(label)` (no offset). Plays the same label on every named child motion.

**`void SetActionCallBack(string labelName, System.Action action, AnMotionActionTypes actiontype)`** — `_motion.SetActionCallBack(labelName, action, actiontype)` (null-check `_motion`). Direct plumb to the current motion.

**`void AddActionCallBack(string labelName, System.Action<object> action, AnMotionActionTypes actiontype, object obj)`** — `_motion.AddActionCallBack(labelName, actiontype, action, obj, -1)`.

**`void SetLabelCallBackAll(System.Action<string> action, AnMotionActionTypes actionType, string name)`** — iterate `_motion`'s child-motion collection (`_motion+320`); for each whose name matches `name`, build an `AnLabelCallBack` wrapper holding `action`, and `childMotion.SetActionCallBack(matchedName, wrapper, actionType)`. (Broadcasts one label callback to all matching child motions.)

**`void RemoveAction / RemoveAllAction / RemoveOnlyAdditionalAction(...)`** — thin pass-throughs to `_motion`'s remove-callback API (bodies not pulled; mirror SetActionCallBack plumbing).

**`void Stop()`** — `Init(default); _motion.Stop();`

**`void End()`** — the registered end-callback.
1. If `_endFunction != null` → `_endFunction.Invoke()`.
2. If `_isOneShot` → `Object.Destroy(gameObject)`.

**`void SetVisible(bool visible)`** — `_root.SetVisible(visible)` (AnRoot vtable +376).

**`void SetColor(UnityEngine.Color col)`** — `Init(default); _motion.Color = col` (vtable +536), then apply (vtable +552, the alpha/refresh slot).

**`void SetAlpha(float alpha)`** — `Init(default); _motion.Alpha = alpha` (vtable +552).

**`void SetVertexColor(string childName, UnityEngine.Color col)`**
1. `var plane = _root.GetPlane(childName)` (type AnPlane).
2. If found → `for (i=0;i<4;i++) plane.SetVertexColor(i, col);` (all 4 verts).

**`AnPlane GetPlane(string childName, bool fullMatch, GameObject rootGameObject)`** — if `rootGameObject==null` use `_root.gameObject`; `return _root.Get<AnPlane>(searchRoot, childName, fullMatch);`

**`AnText GetText(string childName, bool fullMatch, GameObject rootGameObject)`** — same pattern, type AnText.

**`AnMotion GetMotion(string childName, bool fullMatch, GameObject rootGameObject)`** — same pattern, dedicated `AnRoot.GetMotion`, type AnMotion.

**`void SetMotion(string childName, bool fullMatch, GameObject rootGameObject)`** — `_motion = _root.GetMotion(childName, ...)`; then `_motion.SetSortOffset(_sortOffset)` (vtable +664). (Re-targets `_motion`.)

**`void SetMotion(AnMotion motion)`** — `_motion = motion; _motion.SetSortOffset(_sortOffset);`

**`void SetTexture(string childName, Texture texture, bool keepCenter, bool keepSize, bool fullMatch, GameObject rootGameObject, Texture alphaTexture)`**
1. `var plane = GetPlane(childName, fullMatch, rootGameObject)`.
2. If found → `plane.SetTexture(texture, alphaTexture, keepSize, keepCenter, uvScale=(1,1), uvOffset=(0,0))`. (Full UV.)

**`void SetSprite(string childName, Sprite sprite, bool keepCenter, bool keepSize, bool fullMatch, GameObject rootGameObject, Texture alphaTexture)`** — like SetTexture but computes the sub-rect UVs from `sprite.textureRect / texture.width/height` (offX = rect.x/texW, offY = rect.y/texH, scaleX = rect.w/texW, scaleY = rect.h/texH) and calls the same `AnPlane.SetTexture(sprite.texture, alphaTexture, keepSize, keepCenter, scale, offset)`.

**`void SetTextureVisible(string childName, bool enabled)`** — `GetPlane(childName).gameObject.SetActive(enabled)`.

**`void SetText(string text, string childName, bool fullMatch, GameObject rootGameObject)`** — `var t = GetText(childName,...); if(t!=null) t.Text = text;`

**`void SetTextColor(UnityEngine.Color color, string childName, bool fullMatch, GameObject rootGameObject)`** — `GetText(childName).Color = color;`

**`void SetTextOutlineColor / SetTextOutline(...)`** — same `GetText(childName)` lookup → AnText outline setters (bodies not pulled; analogous).

**`void SetLayer(int layer)`** — `gameObject.layer = layer`, then recurse into every child transform's GameObject setting the same layer.

**`void SetSortOffset(int sortOffset)`** (RVA 0x4569A80, the apply-all routine called by the property setter and Init) — enumerate every motion under `_root` and call `motion.SetSortOffset(sortOffset)` (vtable +664).

**`void SetSortLayer(string sortLayer)`** (RVA 0x4569910) — enumerate `_root` motions → `motion.SetSortLayer(sortLayer)` (vtable +680).

**`void SetCurrentTimeAllMotion(float seekTime)`** — enumerate `_root` motions; for each, if it's looping (`m+368 == m+392`) wrap `seekTime` via `Mathf.Repeat(seekTime, duration)` where `duration = m.end(+376) - m.start(+372)`; set `m.currentTime(+476) = seekTime + m.start`. (Scrub support.)

**`void Pause(bool isForceSetting)`** — if `(!_pause || isForceSetting) && _motion != null`: `_lastMotionSpeed = _motion.speed`; `_motion.Pause(_lastMotionSpeed, true)` (vtable +712); `_pause = true`.

**`void Resume()`** — if `_pause`: `_motion.Pause(..., true)` (vtable +712, resume); `_pause = false`.

**`void SetScale(UnityEngine.Vector3 scale)`** — `_root.transform.localScale = scale`.

**`string GetCurrentLabel()`** — `return _motion.currentLabel` (`_motion+360`).

**`FlashPlayer()` (ctor)** — `_playLabel = <default label const>`; base init. (Other fields default.)

---

## FlashActionPlayer — fields (exact names + offsets)
```
GameObject                         _flashPrefab;             // 0x20  (direct prefab ref, if any)
string                             _flashPrefabPath;         // 0x28  (resource path, if no direct ref)
List<ActionParameter>              _actionParameterList;     // 0x30  (ctor: new List)
FlashPlayer                        _flashPlayer;             // 0x38  (the owned/instantiated FlashPlayer)
int                                _sortOffset;              // 0x40
string                             _sortLayer;               // 0x48  (ctor: default const)
int                                _playSeekLastLabelIndex;  // 0x50  (ctor: -1)
List<ValueTuple<Renderer,int>>     _particleRendererCache;   // 0x58  (ctor: new List)
bool                               _isApplyScaleToParticle;  // 0x60
Action<ParticleSystem[]>           _onInstantiatedParticles; // 0x68
Action<bool>                       _onPauseAction;           // 0x70
Action                             _onStopAction;            // 0x78
```
Properties: `FlashPlayer{get}`→`_flashPlayer`, `SortOffset{get}`, `SortLayer{get}`.

## FlashActionPlayer — methods

**`FlashActionPlayer Load(string path, Transform root, LayerIndex layer, ResourceScope scope, ResourceHash resourceHash)`** — the static entry point gacha calls.
1. Load the prefab asset via ResourcesManager, selecting by `scope`: scope 0 → load(path); scope 1 → load(path); scope 2 → load-by-hash(path, resourceHash). (Three distinct loader subs.)
2. If the loaded asset is null → return null.
3. `var go = Object.Instantiate(loadedPrefab, root)`.
4. If `layer != 25` (the default LayerIndex) → convert `layer`→int and `FlashPlayer.SetLayer`-style recurse the layer onto `go`.
5. `return go.GetComponent<FlashActionPlayer>();`

**`FlashPlayer LoadFlashPlayer(bool isApplyScaleToParticle, bool loadOnScene)`** — lazily creates the inner FlashPlayer.
1. If `_flashPlayer != null` → return it.
2. `_isApplyScaleToParticle = isApplyScaleToParticle`.
3. If `_flashPrefab != null` → instantiate `_flashPrefab` under `this.transform` (worldPositionStays=true), grab its `FlashPlayer` → `_flashPlayer`; then `ApplayActionParameters()`.
4. Else if `!string.IsNullOrEmpty(_flashPrefabPath)` → load the prefab from `_flashPrefabPath` via the resource manager (the `loadOnScene` flag picks scene-scope vs global-scope loader) and run the **load+instantiate+attach helper** (`sub_184567E20`): instantiates under `this.transform` at layer **25** with the default label, returns the `FlashPlayer`; assign `_flashPlayer`; `ApplayActionParameters()`.
5. Return `_flashPlayer` (null on load failure).

**`FlashPlayer LoadFlashPlayer(ResourceHash hash)`** — same as above but path-load-by-hash, helper mode 2, passes `hash` through; `ApplayActionParameters()`; returns `_flashPlayer`.

**`void Play(string label, string objectName)`**
1. If `_flashPlayer == null` → no-op.
2. If `objectName` is null/empty → `objectName = <default object name>` (from a manager singleton).
3. `var param = GetActionParameter(label, objectName)`.
4. If `param != null`: `var m = _flashPlayer.GetMotion(param.objectName, param.fullMatch)`; if `m != null` → `m.Play(param.label)`.
5. Else (no param): `_flashPlayer.Play(label, null, 0)` (root motion, int-offset path → the full Init + End-callback + AnMotion.Play chain in FlashPlayer.Play).

**`void Play(string label, float timeOffset, string objectName)`** — same routing, but:
- param branch → `m.Play(param.label, timeOffset)` (float-offset);
- no-param branch → inlines FlashPlayer.Play's float path on `_flashPlayer` (`Init`; `_endFunction=null`; register End callback; `_motion.Play(label, timeOffset)`).

**`void PlaySeek(string label, float seekTime)`** — scrub/seek (timeline-driven).
1. If `_flashPlayer == null` → no-op.
2. `var param = GetActionParameter(label, <defaultObjectName>)`.
3. If `param != null`: `m = _flashPlayer.GetMotion(param...)`; if `m` has a label list → `idx = m.FindLabelIndex(label)`; if `idx != _playSeekLastLabelIndex` → `_playSeekLastLabelIndex = idx; m.Play(param.label)` (re-trigger only on label change).
4. `_flashPlayer.SetCurrentTimeAllMotion(seekTime)` (seek all motions).

**`ActionParameter GetActionParameter(string label, string objectName)`** — build a transient query key `{label, objectName}` and `_actionParameterList.Find(match)`; returns the matching `ActionParameter` or null.

**`AnMotion GetActionMotion(string motionObjectName, bool isFullMatch)`** — `_flashPlayer.GetMotion(motionObjectName, isFullMatch)` (body not pulled; thin pass-through).

**`void ApplayActionParameters()` / `ApplayActionParameter(ActionParameter param)`** — apply each registered `ActionParameter` to the loaded `_flashPlayer` (binds action callbacks / instantiation hooks on the motions; bodies not pulled — needed only for the action-instancing subsystem, not basic play).

**`void SetSortOffset(int sortOffset)`** — `_sortOffset = sortOffset`; if `_flashPlayer != null` → `_flashPlayer.SortOffset = sortOffset` (writes field, Init, apply-all), then iterate cached particle renderers applying `sortingOrder += sortOffset`.

**`void SetSortLayer(string sortLayer)`** — `_sortLayer = sortLayer`; if `_flashPlayer != null` → `_flashPlayer.SortLayer = sortLayer`, then iterate cached particle renderers setting `sortingLayerName = sortLayer`.

**`void Stop()`** — if `_flashPlayer != null`: `_flashPlayer.Init(default); _flashPlayer._motion.Stop()`. Then if `_onStopAction != null` → invoke it.

**`void Pause(bool isPause)`** — drives the inner FlashPlayer's motion pause via the same vtable +712 path (pause: cache speed at FlashPlayer+96, set `_pause`; resume: clear `_pause`), guarded by `_flashPlayer._pause`. Then if `_onPauseAction != null` → `_onPauseAction(isPause)`.

**`void SetOnInstantiatedParticle(Action<ParticleSystem[]> cb)`** — `_onInstantiatedParticles = cb`.

**Action-instancing subsystem** (bodies not fully pulled, secondary to gacha play): `RemoveActionParameter`, `EnableActionParameter`, `OnAction`, `OnActionInstanciate`, `ActionInstantiate`, `UpdateParticle`, `SetParticleStopParameter`, `StopParticles`, `OnActionAudio`, `SetKeepInstanceAll`, `CleanupActionInstance`, `OnDestroy` (RVA 0x32B14E0 not in index). These spawn/stop particle prefabs & audio bound to motion labels via `ActionParameter`s; the `_particleRendererCache`/`_isApplyScaleToParticle`/`_onInstantiatedParticles` fields feed them.

**`FlashActionPlayer()` (ctor)** — `_actionParameterList = new List<ActionParameter>(); _sortLayer = <default const>; _playSeekLastLabelIndex = -1; _particleRendererCache = new List<>();` + base init.

---

## Minimal port for UmaViewer's gacha (the load → play → end-callback path)
1. **Load+instantiate:** `FlashActionPlayer.Load(path, parent, layer, scope, hash)` → loads the flash prefab via UmaViewer's asset system (`AbList[path].Get<GameObject>()` / instantiate under `parent`), returns the `FlashActionPlayer` on the clone.
2. **Inner player:** first `Play` triggers `LoadFlashPlayer` → instantiates the AnimateToUnity flash prefab, `GetComponentInChildren<AnRoot>()` → `_root`, `_root.GetMotion(label)` → `_motion`.
3. **Play with end callback:** `Play(label, objectName)` → `_motion.SetActionCallBack(label, new Action(this.End), type=2)` then `_motion.Play(label, offset)`; when the motion reaches its end label, `End()` fires → invokes `_endFunction` and (if `_isOneShot`) destroys the GO.
4. **Content plumbing onto `_root`/`_motion`:** `SetText(text,childName)`→`_root.GetText(child).Text`; `SetTexture/SetSprite(child,...)`→`_root.GetPlane(child).SetTexture`; `SetColor/SetAlpha`→`_motion` color/alpha vtable; `SetVisible`→`_root.SetVisible`; `SetActionCallBack`→`_motion.SetActionCallBack`.
5. **Scrub (optional):** `PlaySeek(label, seekTime)` for timeline-synced seeking.

Source files read in full: `D:/coding-essentials/project/Il2cppDumperUmamusume/WindowsApp/decoded_windows/Common/FlashPlayer.cs` and `.../Common/FlashActionPlayer.cs` (signature-only); decompiled bodies pulled via `.../decoded_windows/_tools/get_body.py <RVA>`.

