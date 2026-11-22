using System;
using System.Globalization;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Native Props.Group is a resource family, independent of IsToonProp.
    // October TypeDefIndex28228 / Props.SetColor0x4DA17E0.
    public enum PropGroup
    {
        Live = 0,
        Chara = 1,
        Normal = Live, // source-compatible names retained; callers should use Live/Chara.
        Toon = Chara,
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
        public bool UseLightDirectionFix;
    }

    // Values supplied by the actor's ordinary BgColor1/GlobalLight consumers. Native
    // linked props read current LiveModelController state, never a material/name average.
    public struct PropCharacterMaterialState
    {
        public Color Color, ToonDarkColor, ToonBrightColor;
        public bool UseDirectionalLight;
        public Quaternion DirectionalLightRotation;
    }

    // Built each frame by LiveTimelineControl.AlterUpdate_Props from a
    // LiveTimelineKeyPropsData and fanned out to PropsManager.ApplyPropsUpdateInfo.
    public struct PropsUpdateInfo
    {
        public int TimelineNameHash;
        public int clipFrame;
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
        public int TimelineNameHash;
        public int attachJointHash, copyPositionJointHash;
        public Cutt.LiveTimelineKeyPropsAttachData.AttachType attachType;
        public int attachPropId;
        public string attachPropNodeName;
        public int settingFlags;
        public int propsId;            // -1 == all
        public string attachJointName;
        public string copyPositionJointName;
        public Vector3 offsetPosition;
        public Quaternion offsetRotation;
        public Vector3 offsetScale;
        public bool isLinkAttachBone;
    }

    public struct PropsLateUpdateInfo
    {
        public int TimelineNameHash, settingFlags, propsID;
        public PropMaterialValueSet materialValueSet;
    }

    public delegate void PropsUpdateInfoDelegate(ref PropsUpdateInfo info);
    public delegate void PropsAttachUpdateInfoDelegate(ref PropsAttachUpdateInfo info);
    public delegate void PropsLateUpdateInfoDelegate(ref PropsLateUpdateInfo info);

    // Immutable creation descriptor. Resource and condition decisions remain in the proven
    // LivePropContext helpers; no shared worksheet gender/load-id mutation is introduced.
    public sealed class LivePropDescriptor
    {
        public LiveTimelinePropsSettings.PropsDataGroup Source { get; }
        public int SourceGroupIndex { get; }
        public int Gender { get; }
        public int PropId { get; }
        public string AssetKey { get; }
        public string ClothAssetKey { get; }
        public string FlareCollisionParamPath { get; }
        public PropGroup Group { get; }
        public bool IsToonProp { get; }
        public bool IsDepthWriteAlphaMesh { get; }
        public bool HasShadow { get; }
        public bool IsInfluenceOfCharaHeight { get; }
        public string[] AttachJointNames { get; }

        public LivePropDescriptor(LiveTimelinePropsSettings.PropsDataGroup source, int gender, int sourceGroupIndex = -1)
        {
            Source = source ?? throw new ArgumentNullException(nameof(source));
            SourceGroupIndex = sourceGroupIndex; Gender = gender;
            Group = source.isCharaProps ? PropGroup.Chara : PropGroup.Live;
            IsToonProp = source.IsToonProp; IsDepthWriteAlphaMesh = source.IsDepthWriteAlphaMesh;
            HasShadow = source.hasShadow; IsInfluenceOfCharaHeight = source.isInfluenceOfCharaHeight;
            AttachJointNames = source.attachJointNames == null ? Array.Empty<string>() : (string[])source.attachJointNames.Clone();
            AssetKey = LivePropContext.AssetKey(source, gender);
            ClothAssetKey = source.isCharaProps ? LivePropContext.ClothAssetKey(source, gender) : null;
            LivePropContext.SelectIds(source, gender, out int major, out int minor);
            PropId = checked(major * 100 + minor); // GetPropIdFromFileName0x540E5B0, major/minor protocol.
            if (source.IsFlareCollisionEnabled && source.isCharaProps)
            {
                string token = major.ToString("D4", CultureInfo.InvariantCulture) + "_" + minor.ToString("D2", CultureInfo.InvariantCulture);
                // Deliberately preserve October GetFlareCollisionParamPath0x4E23440:
                // !Toon -> Rich, Toon&&!Rich -> Toon, Toon&&Rich -> normal. This is
                // NOT the prefab-family branch. Resolve its result against AbList.
                FlareCollisionParamPath = !source.IsToonProp
                    ? "3d/chara/richprop/rich_prop" + token + "/flares/ast_rich_prop" + token + "_flare"
                    : !source.IsRichProp ? "3d/chara/toonprop/toon_prop" + token + "/flares/ast_toon_prop" + token + "_flare"
                    : "3d/chara/prop/prop" + token + "/flares/ast_chr_prop" + token + "_flare";
            }
        }
    }

    // Resolved source for the props-only ParentConstraint receiver. Main resolves the
    // authored SourceType/TargetIndex/NodeName/PropId against stable actor/prop owners.
    // Unity transforms may disappear during teardown; native drops their contribution.
    public readonly struct LivePropConstraintSource
    {
        public Transform Transform { get; }
        public float Weight { get; }
        public LivePropConstraintSource(Transform transform, float weight)
        {
            LiveProp.ValidateFinite(weight, nameof(weight));
            Transform = transform; Weight = Mathf.Clamp01(weight); // ConstraintUtil.Source.set_Weight0x3DE4620.
        }
    }

    // ParentConstraintComponent0x3DE1F80/0x3DE29F0, callable independently by tests.
    // Rotation averaging is logarithmic axis-angle averaging, not sequential slerp.
    public static class LivePropConstraint
    {
        public static bool Apply(Transform target, float weight, bool influenceOfSourceScale,
            System.Collections.Generic.IReadOnlyList<LivePropConstraintSource> sources)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (sources == null) throw new ArgumentNullException(nameof(sources));
            LiveProp.ValidateFinite(weight, nameof(weight));
            Vector3 position = Vector3.zero, scale = Vector3.zero;
            float total = 0f;
            Quaternion first = Quaternion.identity;
            bool found = false;
            foreach (var source in sources)
            {
                if (source.Transform == null) continue;
                if (!found) { first = source.Transform.rotation; found = true; }
                total += source.Weight;
                position += source.Transform.position * source.Weight;
                if (influenceOfSourceScale) scale += source.Transform.lossyScale * source.Weight;
            }
            const float epsilon = 1e-6f; // native Math.EPSILON0x6150D34.
            if (!found || total < epsilon) return false;
            weight = Mathf.Clamp01(weight);
            target.position = Vector3.Lerp(target.position, position / total, weight);
            Vector3 logarithm = Vector3.zero;
            foreach (var source in sources)
            {
                if (source.Transform == null || source.Weight < epsilon) continue;
                var rotation = source.Transform.rotation;
                if (Quaternion.Dot(first, rotation) < 0f)
                    rotation = new Quaternion(-rotation.x, -rotation.y, -rotation.z, -rotation.w);
                rotation.ToAngleAxis(out float degrees, out var axis);
                float radians = degrees * Mathf.Deg2Rad;
                if (radians < epsilon) continue;
                logarithm += axis.normalized * ((source.Weight / total) * (radians * .5f));
            }
            float magnitude = logarithm.magnitude;
            Quaternion average = Quaternion.identity;
            if (magnitude >= epsilon)
            {
                Vector3 xyz = logarithm.normalized * Mathf.Sin(magnitude);
                average = new Quaternion(xyz.x, xyz.y, xyz.z, Mathf.Cos(magnitude)).normalized;
            }
            target.rotation = Quaternion.Slerp(target.rotation, average, weight);
            if (influenceOfSourceScale)
            {
                Vector3 parentScale = target.parent != null ? target.parent.lossyScale : Vector3.one;
                if (parentScale.x == 0f || parentScale.y == 0f || parentScale.z == 0f)
                    throw new InvalidOperationException("Native prop constraint parent has zero scale.");
                scale /= total;
                target.localScale = Vector3.Lerp(target.localScale,
                    new Vector3(scale.x / parentScale.x, scale.y / parentScale.y, scale.z / parentScale.z), weight);
            }
            return true;
        }
    }

    // Cached Shader.PropertyToID values for the prop material slots.
    // Names verified against October ShaderManager.PropertyId (native ordinals below).
    internal static class PropShaderProps
    {
        public static readonly int AmbientColor = Shader.PropertyToID("_AmbientColor");   // 153 Live
        public static readonly int CharaColor = Shader.PropertyToID("_CharaColor");        // 17 Chara
        public static readonly int ToonDarkColor = Shader.PropertyToID("_ToonDarkColor");  // 18
        public static readonly int ToonBrightColor = Shader.PropertyToID("_ToonBrightColor"); // 19
        public static readonly int OutlineWidth = Shader.PropertyToID("_OutlineWidth");    // 53
        public static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");    // 54
        public static readonly int EmissiveColor = Shader.PropertyToID("_EmissiveColor");  // 28
        public static readonly int UseOriginalDirectionalLight = Shader.PropertyToID("_UseOriginalDirectionalLight"); // 138
        public static readonly int OriginalDirectionalLightDir = Shader.PropertyToID("_OriginalDirectionalLightDir"); // 139
    }
}
