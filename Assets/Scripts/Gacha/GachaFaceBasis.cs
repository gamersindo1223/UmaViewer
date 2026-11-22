using System;
using System.Collections.Generic;
using Gallop;
using UnityEngine;

// Gacha owns the external model clock, so UmaContainerCharacter.FixedUpdate never
// publishes these uniforms. Call after spring solving, not while sampling Animators.
public sealed class GachaFaceBasis : IDisposable
{
    public readonly struct HeadOffsets
    {
        public readonly float CenterY, CenterZ, TubeZ;
        public HeadOffsets(float centerY, float centerZ, float tubeZ)
        { CenterY = centerY; CenterZ = centerZ; TubeZ = tubeZ; }
    }

    sealed class Target
    {
        public Renderer Renderer;
        public Material Material;
        public int Slot;
        public bool IsFace;
        public MaterialPropertyBlock Saved;
    }

    readonly List<Target> targets = new List<Target>();
    readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
    readonly UmaContainerCharacter character;
    readonly Action<string> warn;
    readonly HeadOffsets offsets;
    Transform head;
    float shadowEndY, shadowLength;
    bool hasShadowBounds, warnedHead;
    bool disposed;

    public bool IsAvailable { get; private set; }
    public Transform HeadTransform => head;
    public HeadOffsets Offsets => offsets;

    public GachaFaceBasis(UmaContainerCharacter character, Action<string> warn = null)
    {
        this.character = character;
        this.warn = warn;
        if (character == null || character.IsMini) return;
        var holder = character.Head != null ? character.Head.GetComponent<AssetHolder>() : null;
        if (!TryReadHeadOffsets(holder, out offsets))
        {
            warn?.Invoke("Gacha face basis needs the loaded head's finite, unique head_center_offset_y, head_center_offset_z and head_tube_center_offset_z values; no offsets were invented.");
            return;
        }

        // Capture restoration snapshots now, before presentation/highlight writers.
        // Head binding waits until Publish because MergeModel's duplicate Head may
        // still be pending deferred Destroy during this construction frame.
        foreach (var renderer in character.GetComponentsInChildren<Renderer>(true))
        {
            var materials = renderer.sharedMaterials;
            for (int slot = 0; slot < materials.Length; slot++)
            {
                var material = materials[slot];
                bool eye = IsEyeMaterial(material);
                bool face = !eye && IsFaceMaterial(material);
                if (!eye && !face) continue;
                var saved = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(saved, slot);
                targets.Add(new Target { Renderer = renderer, Material = material, Slot = slot, IsFace = face, Saved = saved });
            }
        }
    }

    bool TryBindHead()
    {
        if (character == null) return false;
        // GetHeadTransform0x519AB80 and FaceShadow.OnInitialize0x5094259 use the
        // same named Head selector. Retry pending duplicates without relaxing identity.
        var skeleton = character.Position != null ? character.Position : character.transform;
        var expectedHead = character.HeadBone != null ? character.HeadBone.transform : null;
        var namedHead = FindUnique(skeleton, "Head");
        if (expectedHead == null || namedHead != expectedHead)
        {
            if (!warnedHead)
            {
                warnedHead = true;
                warn?.Invoke("Gacha face basis could not yet match HeadBone to the unique final skeleton Head; publication will retry without substituting a matrix.");
            }
            return false;
        }
        head = namedHead;
        var shadeStart = FindUnique(head, "Head_shade_start");
        if (shadeStart != null)
        {
            // FaceShadow.SetShaderDefaultParam0x5094500: the offset node supplies
            // only these bounds. The matrix is Head.worldToLocalMatrix, NOT its matrix.
            shadowLength = shadeStart.localScale.y * 0.01f;
            shadowEndY = shadeStart.localPosition.y - shadowLength;
            hasShadowBounds = true;
        }
        else warn?.Invoke("Gacha face shadow bounds need the final Head_shade_start node; existing bounds were retained.");
        IsAvailable = true;
        return true;
    }

    public static bool IsEyeMaterial(Material material)
        => material != null && material.shader != null && (material.shader == UmaAssetManager.EyeShader
            || material.shader.name == "Gallop/3D/Chara/ToonEye/T");

    public static bool IsFaceMaterial(Material material)
        => material != null && material.shader != null && (material.shader == UmaAssetManager.FaceShader
            || Gallop.Live.LiveFaceLighting.IsFaceMaterial(material));

    public static bool TryReadHeadOffsets(AssetHolder holder, out HeadOffsets value)
    {
        value = default;
        // InitFaceLight0x519C560 reads VALUES from the actual loaded head AssetHolder.
        // AssetTableValue's indexer returns -1 on a miss; that is not an authored offset.
        var values = holder != null ? holder._assetTableValue?.list : null;
        if (!TryReadValue(values, "head_center_offset_y", out float y)
            || !TryReadValue(values, "head_center_offset_z", out float z)
            || !TryReadValue(values, "head_tube_center_offset_z", out float tubeZ)) return false;
        value = new HeadOffsets(y, z, tubeZ);
        return true;
    }

    static bool TryReadValue(List<StringValuePair> values, string key, out float value)
    {
        value = 0;
        bool found = false;
        if (values == null) return false;
        foreach (var pair in values)
        {
            if (pair == null || pair.Key != key) continue;
            if (found || float.IsNaN(pair.Value) || float.IsInfinity(pair.Value)) return false;
            found = true;
            value = pair.Value;
        }
        return found;
    }

    static Transform FindUnique(Transform root, string name)
    {
        Transform found = null;
        if (root == null) return null;
        foreach (var node in root.GetComponentsInChildren<Transform>(true))
        {
            if (node.name != name) continue;
            if (found != null) return null;
            found = node;
        }
        return found;
    }

    public void Publish(float totalScale = 1f, bool adjustHeadCenter = false)
    {
        if (disposed || targets.Count == 0) return;
        if (!IsAvailable && !TryBindHead()) return;
        if (head == null) return;
        if (float.IsNaN(totalScale) || float.IsInfinity(totalScale))
            throw new ArgumentOutOfRangeException(nameof(totalScale));
        // SetScale0x51A6801 scales offsets only when IsEnabledScaleAdjust is true.
        // ModelController.ctor0x51AE200 leaves that nonserialized bool false;
        // AlterUpdateCharacterScale0x5015B2F changes it only for a valid authored key.
        // The session must pass that state, not infer it from a non-unit BodyScale.
        float scale = adjustHeadCenter ? totalScale : 1f;
        // UpdateFaceLight0x51A9F00: face+eye use tube center, not the hair's
        // P + U*head_center_offset_y + F*head_center_offset_z center.
        Vector3 center = head.position + head.forward * (offsets.TubeZ * scale);
        Vector3 up = head.up, forward = head.forward;
        Matrix4x4 shadowMatrix = head.worldToLocalMatrix;
        foreach (var target in targets)
        {
            if (!StillBound(target)) continue;
            target.Renderer.GetPropertyBlock(properties, target.Slot);
            if (properties.isEmpty) target.Renderer.GetPropertyBlock(properties);
            properties.SetVector("_FaceCenterPos", new Vector4(center.x, center.y, center.z, 0));
            properties.SetVector("_FaceUp", new Vector4(up.x, up.y, up.z, 0));
            properties.SetVector("_FaceForward", new Vector4(forward.x, forward.y, forward.z, 0));
            if (target.IsFace)
            {
                // AfterCySpringEndSimulation0x5093F40 -> ApplyMaterialProperty0x5093F60.
                // Preserve existing alpha/color; this helper owns basis and bounds only.
                properties.SetMatrix("_faceShadowHeadMat", shadowMatrix);
                if (hasShadowBounds)
                {
                    properties.SetFloat("_faceShadowEndY", shadowEndY);
                    properties.SetFloat("_faceShadowLength", shadowLength);
                }
            }
            // Merge the effective per-slot block, retaining presentation and highlight arrays.
            target.Renderer.SetPropertyBlock(properties, target.Slot);
        }
    }

    static bool StillBound(Target target)
    {
        if (target.Renderer == null) return false;
        var materials = target.Renderer.sharedMaterials;
        return target.Slot < materials.Length && materials[target.Slot] == target.Material;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        foreach (var target in targets)
            if (StillBound(target)) target.Renderer.SetPropertyBlock(target.Saved.isEmpty ? null : target.Saved, target.Slot);
    }
}
