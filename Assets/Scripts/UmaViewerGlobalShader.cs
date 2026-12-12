using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UmaViewerGlobalShader : MonoBehaviour
{
    //������������Ϸ����shaderȫ�ֱ����ĳ�ʼֵ�����뼴ʱ������ʹ��Editor�ڲ�����
    public float _Global_MaxDensity = 1.0f;
    public float _Global_MaxHeight = 10.0f;
    public float _GlobalOutlineOffset = NativeDefaultOutlineOffset;
    public float _GlobalOutlineWidth = NativeDefaultOutlineWidth;
    public float _GlobalCameraFov = 1.0f;
    public const float NativeOutlineFovBase = 30.0f;
    public const float NativeDefaultOutlineWidth = 1.0f;
    public const float NativeDefaultOutlineOffset = 0.0f;
    public const float LegacySliderNeutralValue = 0.1f;

    // GraphicSettings.SetGlobalCameraFov 0x4579CC0: divss fov/30f (0x5EA3704), minss 1f (0x5C55D6C).
    public static float ComputeNativeGlobalCameraFov(float cameraFieldOfView)
        => Mathf.Min(Mathf.Max(0f, cameraFieldOfView) / NativeOutlineFovBase, 1f);

    // Version2.unity serializes _GlobalOutlineWidth = 0.1 and UISettingsModel._outlineWidthSlider = 0..0.5 (default 0.1)
    // from the legacy 40*dist*tan(fov/2) workaround. Normalize 0.1 -> native 1.0 while preserving 0..5x user scaling.
    public static float NormalizeLegacyOutlineWidth(float sliderOrInspectorValue)
        => Mathf.Max(0f, sliderOrInspectorValue) * (NativeDefaultOutlineWidth / LegacySliderNeutralValue);
    public float _CylinderBlend = 0.0f;
    public Color _GlobalToonColor = new Color(1, 1, 1, 0);
    public Color _Global_FogColor;
    public Color _GlobalDirtRimSpecularColor;
    public Color _GlobalDirtToonColor;
    public Color _GlobalRimColor = new Color(1, 1, 1, 0);
    public Color _GlobalDirtColor;
    public Color _Global_LightmapColor = Color.white;
    public Color _Global_LightmapDensityAddColor = Color.clear;
    public Color _Global_LightmapModulateColor = Color.white;
    public Color _RimColor2;
    List<Vector4> _MainParam = new List<Vector4>();
    public Vector4 _MainParam_0;
    public Vector4 _MainParam_1;
    List<Vector4> _HighParam1 = new List<Vector4>();
    public Vector4 _HighParam1_0 = new Vector4(0, 0, 0, 1);
    public Vector4 _HighParam1_1 = new Vector4(0, 0, 0, 1);
    public Vector4 _HighParam1_2;
    List<Vector4> _HighParam2 = new List<Vector4>();
    public Vector4 _HighParam2_0 = new Vector4(0, 0, 0, 1);
    public Vector4 _HighParam2_1 = new Vector4(0, 0, 0, 1);

    List<Vector4> _ColorArray = new List<Vector4>();
    public Color _ColorArray_0;
    public Color _ColorArray_1;
    public Color _ColorArray_2;
    public Color _ColorArray_3;
    public Color _ColorArray_4;
    public Color _ColorArray_5;
    public Color _ColorArray_6;
    public Color _ColorArray_7;
    public Color _ColorArray_8;
    public Color _ColorArray_9;

    List<float> _DirtRate = new List<float>();
    public float _DirtRate_0;
    public float _DirtRate_1;
    public float _DirtRate_2;

    public Vector4 _Global_FogMinDistance;
    public Vector4 _Global_FogLength;

    public float _RimHorizonOffset;
    public float _UVEmissivePower;
    public Color _AmbientColor;

    public Vector2 scrollPosition = Vector2.zero;

    void setGlobal()
    {
        
        //Color
        Shader.SetGlobalColor("_GlobalToonColor", _GlobalToonColor);
        Shader.SetGlobalColor("_Global_FogColor", _Global_FogColor);
        Shader.SetGlobalColor("_GlobalDirtRimSpecularColor", _GlobalDirtRimSpecularColor);
        Shader.SetGlobalColor("_GlobalDirtToonColor", _GlobalDirtToonColor);
        Shader.SetGlobalColor("_GlobalRimColor", _GlobalRimColor);
        Shader.SetGlobalColor("_GlobalDirtColor", _GlobalDirtColor);
        Shader.SetGlobalColor("_Global_LightmapColor", _Global_LightmapColor);
        Shader.SetGlobalColor("_Global_LightmapDensityAddColor", _Global_LightmapDensityAddColor);
        Shader.SetGlobalColor("_Global_LightmapModulateColor", _Global_LightmapModulateColor);
        Shader.SetGlobalColor("_RimColor2", _RimColor2);
        //Float
        Shader.SetGlobalFloat("_Global_MaxDensity", _Global_MaxDensity);
        Shader.SetGlobalFloat("_Global_MaxHeight", _Global_MaxHeight);
        if (Mathf.Approximately(_GlobalOutlineOffset, LegacySliderNeutralValue))
            _GlobalOutlineOffset = NativeDefaultOutlineOffset;
        if (Mathf.Approximately(_GlobalOutlineWidth, LegacySliderNeutralValue))
            _GlobalOutlineWidth = NativeDefaultOutlineWidth;
        Shader.SetGlobalFloat("_GlobalOutlineOffset", _GlobalOutlineOffset);
        Shader.SetGlobalFloat("_GlobalOutlineWidth", _GlobalOutlineWidth);
        Shader.SetGlobalFloat("_GlobalCameraFov", ComputeNativeGlobalCameraFov(NativeOutlineFovBase));
        Shader.SetGlobalFloat("_CylinderBlend", _CylinderBlend);
        Shader.SetGlobalFloat("_RimHorizonOffset", _RimHorizonOffset);
        Shader.SetGlobalFloat("_UVEmissivePower", _UVEmissivePower);
        //Vector Array
        _MainParam.Clear();
        _MainParam.Add(_MainParam_0);
        _MainParam.Add(_MainParam_1);
        Shader.SetGlobalVectorArray("_MainParam", _MainParam);

        _HighParam1.Clear();
        _HighParam1.Add(_HighParam1_0);
        _HighParam1.Add(_HighParam1_1);
        _HighParam1.Add(_HighParam1_2);
        Shader.SetGlobalVectorArray("_HighParam1", _HighParam1);

        _HighParam2.Clear();
        _HighParam2.Add(_HighParam2_0);
        _HighParam2.Add(_HighParam2_1);
        Shader.SetGlobalVectorArray("_HighParam2", _HighParam2);

        _ColorArray.Clear();
        _ColorArray.Add(_ColorArray_0);
        _ColorArray.Add(_ColorArray_1);
        _ColorArray.Add(_ColorArray_2);
        _ColorArray.Add(_ColorArray_3);
        _ColorArray.Add(_ColorArray_4);
        _ColorArray.Add(_ColorArray_5);
        _ColorArray.Add(_ColorArray_6);
        _ColorArray.Add(_ColorArray_7);
        _ColorArray.Add(_ColorArray_8);
        _ColorArray.Add(_ColorArray_9);
        Shader.SetGlobalVectorArray("_ColorArray", _ColorArray);

        Shader.SetGlobalVector("_Global_FogMinDistance", _Global_FogMinDistance);
        Shader.SetGlobalVector("_Global_FogLength", _Global_FogLength);

        _DirtRate.Clear();
        _DirtRate.Add(_DirtRate_0);
        _DirtRate.Add(_DirtRate_1);
        _DirtRate.Add(_DirtRate_2);
        Shader.SetGlobalFloatArray("_DirtRate", _DirtRate);

        Shader.SetGlobalColor("_AmbientColor", _AmbientColor);
        #if UNITY_ANDROID
        Shader.SetGlobalFloat("_GlobalFarClipLog", 1f);
        Shader.SetGlobalFloat("_GlobalVertexDepthLinear", 1f);
        #endif
    }


    // Start is called before the first frame update
    void Start()
    {
        setGlobal();
    }

    private void LateUpdate()
    {
        // Active Gacha / Cut-in sessions own character outline globals via GachaPresentation.
        if (GachaReplaySession.Active != null) return;

        // Native CameraData.OnBeforeCameraRendering 0x4B74E10 -> GraphicSettings.SetGlobalCameraFov 0x4579CC0:
        // PC DX11 character shaders already scale outlines in clip space and expect _GlobalCameraFov = min(fov/30, 1).
        if (Gallop.Live.Director.instance != null && Gallop.Live.Director.instance._isLiveSetup)
        {
            var liveCam = Camera.main;
            Shader.SetGlobalFloat("_GlobalOutlineWidth", NativeDefaultOutlineWidth);
            Shader.SetGlobalFloat("_GlobalOutlineOffset", NativeDefaultOutlineOffset);
            Shader.SetGlobalFloat("_GlobalCameraFov",
                ComputeNativeGlobalCameraFov(liveCam != null ? liveCam.fieldOfView : NativeOutlineFovBase));
            return;
        }

        if (UmaViewerBuilder.Instance == null) return;
        var aniCamera = UmaViewerBuilder.Instance.AnimationCamera;
        var camera = aniCamera != null && aniCamera.enabled ? aniCamera : Camera.main;
        Shader.SetGlobalFloat("_GlobalCameraFov",
            ComputeNativeGlobalCameraFov(camera != null ? camera.fieldOfView : NativeOutlineFovBase));
    }

   
}
