using UnityEngine;

namespace Gallop.Live
{
    // Which shader family a prop uses; selects which material slot SetColor writes.
    // Mirrors Gallop.Live.Props.Group (decoded/Props/Props.cs).
    public enum PropGroup
    {
        Normal = 0,   // pfb_chr_prop*   -> writes _AmbientColor
        Toon = 1,     // pfb_toon_prop*  -> writes _CharaColor
    }

    // The per-frame bag of material values the timeline pushes to a prop.
    // Mirrors PropMaterialValueSet (decoded/Props/PropsSupport.cs) but only the
    // fields UmaViewer drives.
    public struct PropMaterialValueSet
    {
        public bool LinkColorAttachedCharacter;
        public Color Color;
        public Color ToonDarkColor;
        public Color ToonBrightColor;
        public bool UseDirectionalLight;
        public bool LinkDirectionalLightAttachedCharacter;
        public Quaternion DirectionalLightRotation;
        public bool IsUpdateToonOutline;
        public float OutlineWidth;
        public Color OutlineColor;
        public Color EmissiveColor;
        public float EmissiveScrollTimeScale;
        public float EmissiveScrollEnergyScale;
    }

    // Built each frame by LiveTimelineControl.AlterUpdate_Props from a
    // LiveTimelineKeyPropsData and fanned out to PropsManager.ApplyPropsUpdateInfo.
    public struct PropsUpdateInfo
    {
        public int settingFlags;
        public int propsID;            // -1 == all props of each targeted chara
        public bool renderEnable;
        public bool isVisibleAttachedCharaLinked;
        public bool autoSwitchLayerOnMirrorRendering;
        public bool isCastShadow;
        public PropMaterialValueSet materialValueSet;

        // Animation
        public bool isApplyAnimation;
        public bool isApplyReserveWarming;
        public AnimationClip animationClip;
        public string animationClipName;
        public float startAnimationTime;
        public int animationHeadFrame;
    }

    // Built each frame by LiveTimelineControl.AlterUpdate_PropsAttach from a
    // LiveTimelineKeyPropsAttachData and fanned out to PropsManager.ChangeAttach.
    public struct PropsAttachUpdateInfo
    {
        public int settingFlags;
        public int propsId;            // -1 == all
        public string attachJointName;
        public string copyPositionJointName;
        public Vector3 offsetPosition;
        public Quaternion offsetRotation;
        public Vector3 offsetScale;
        public bool isLinkAttachBone;
    }

    public delegate void PropsUpdateInfoDelegate(ref PropsUpdateInfo info);
    public delegate void PropsAttachUpdateInfoDelegate(ref PropsAttachUpdateInfo info);

    // Cached Shader.PropertyToID values for the prop material slots.
    // Indices verified in decoded/MaybeUseful/ShaderPropertyId.cs.
    internal static class PropShaderProps
    {
        public static readonly int AmbientColor = Shader.PropertyToID("_AmbientColor");   // 152 Normal color
        public static readonly int CharaColor = Shader.PropertyToID("_CharaColor");        // 16  Toon color
        public static readonly int ToonDarkColor = Shader.PropertyToID("_ToonDarkColor");  // 17
        public static readonly int ToonBrightColor = Shader.PropertyToID("_ToonBrightColor"); // 18
        public static readonly int OutlineWidth = Shader.PropertyToID("_OutlineWidth");    // 52
        public static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");    // 53
        public static readonly int EmissiveColor = Shader.PropertyToID("_EmissiveColor");  // 27
        public static readonly int UseOriginalDirectionalLight = Shader.PropertyToID("_UseOriginalDirectionalLight"); // 137
        public static readonly int OriginalDirectionalLightDir = Shader.PropertyToID("_OriginalDirectionalLightDir"); // 138
    }
}
