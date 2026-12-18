// Adapted from WutheringWaves/tools/extractor/ModelExporter.cs @ dc9a850011e90197f06519ee1acefea8fd28df65.
using System.Numerics;
using System.Text;
using CUE4Parse.FileProvider;
using CUE4Parse.UE4.Assets.Exports;
using CUE4Parse.UE4.Assets.Exports.Animation;
using CUE4Parse.UE4.Assets.Exports.Material;
using CUE4Parse.UE4.Assets.Exports.SkeletalMesh;
using CUE4Parse.UE4.Objects.Core.Math;
using CUE4Parse.UE4.Objects.UObject;
using CUE4Parse_Conversion.Dto;
using CUE4Parse_Conversion.Options;
using Newtonsoft.Json;

namespace UmaViewer.Import.WuWa;

internal sealed record VerificationMetrics(
    [property: JsonProperty("windingAgreeRatio")] float WindingAgreeRatio,
    [property: JsonProperty("trianglesChecked")] int TrianglesChecked,
    [property: JsonProperty("windingInverted")] bool WindingInverted,
    [property: JsonProperty("maxRestPoseSkinError")] float MaxRestPoseSkinError,
    [property: JsonProperty("maxBindPoseIdentityError")] float MaxBindPoseIdentityError,
    [property: JsonProperty("maxBoneChainError")] float MaxBoneChainError,
    [property: JsonProperty("meanVertexToBoneDistMeters")] float MeanVertexToBoneDistMeters,
    [property: JsonProperty("uvRangeMin")] float[] UvRangeMin,
    [property: JsonProperty("uvRangeMax")] float[] UvRangeMax,
    [property: JsonProperty("vertexColorChannelStats")] object? VertexColorChannelStats);

internal static class ModelExporter
{
    private const uint GmdlVersion = 1;
    private const uint FlagNormals = 1u << 0;
    private const uint FlagTangents = 1u << 1;
    private const uint FlagColors = 1u << 2;
    private const uint FlagSkin4 = 1u << 3;

    public static void ExtractModel(DefaultFileProvider provider, USkeletalMesh mesh, string id,
        string package, string vfs, string outDir)
    {
        var exportOptions = new ExportOptions(
            naniteMeshFormat: ENaniteMeshFormat.NoNanite,
            meshQuality: EMeshQuality.Highest,
            textureFormat: ETextureFormat.Png,
            exportHdrTexturesAsHdr: false,
            exportMorphTargets: true);
        var dto = new SkeletalMeshDto(mesh, exportOptions);
        if (dto.LODs.Count == 0 || dto.LODs[0].Vertices.Length == 0)
            throw new InvalidDataException("Empty skeletal mesh.");

        // A single selected mesh keeps the reference skeleton indices from CUE4Parse unchanged.
        var skeleton = mesh.ReferenceSkeleton;
        int boneCount = skeleton.FinalRefBoneInfo.Length;
        if (boneCount == 0 || skeleton.FinalRefBonePose.Length != boneCount)
            throw new InvalidDataException("Missing reference pose.");
        var bonesList = new List<object>(boneCount);
        var worldUnity = new float[boneCount][];
        var bindPoseUnity = new float[boneCount][];
        var worldUe = new FTransform[boneCount];
        float maxBoneChainErr = 0f;
        float maxBindIdentityErr = 0f;

        for (int i = 0; i < boneCount; i++)
        {
            var info = skeleton.FinalRefBoneInfo[i];
            int parent = info.ParentIndex;
            if (parent < -1 || parent >= i || (parent == -1) != (i == 0))
                throw new InvalidDataException("Invalid reference hierarchy.");
            var pose = skeleton.FinalRefBonePose[i];
            var pos = CoordinateMath.UePosToUnity(pose.Translation);
            var rot = CoordinateMath.UeQuatToUnity(pose.Rotation);
            var scale = CoordinateMath.UeScaleToUnity(pose.Scale3D);
            var localM = CoordinateMath.BuildTrsRowMajor(pos, rot, scale);
            worldUnity[i] = parent >= 0 ? CoordinateMath.Mul4x4(worldUnity[parent], localM) : localM;
            bindPoseUnity[i] = CoordinateMath.Invert4x4(worldUnity[i]);

            // Independent UE FTransform chain: UE child * parent
            worldUe[i] = parent >= 0 ? pose * worldUe[parent] : pose;
            var worldFromUe = CoordinateMath.UeTransformToUnityMatrix(worldUe[i]);
            for (int k = 0; k < 16; k++)
                maxBoneChainErr = MathF.Max(maxBoneChainErr, MathF.Abs(worldUnity[i][k] - worldFromUe[k]));

            var prod = CoordinateMath.Mul4x4(worldUnity[i], bindPoseUnity[i]);
            var identity = CoordinateMath.Identity4x4();
            for (int k = 0; k < 16; k++)
                maxBindIdentityErr = MathF.Max(maxBindIdentityErr, MathF.Abs(prod[k] - identity[k]));

            bonesList.Add(new
            {
                index = i,
                name = info.Name.Text,
                parentIndex = parent,
                localPosition = new[] { pos.X, pos.Y, pos.Z },
                localRotation = new[] { rot.X, rot.Y, rot.Z, rot.W },
                localScale = new[] { scale.X, scale.Y, scale.Z },
                bindPose = bindPoseUnity[i]
            });
        }

        if (Path.Exists(outDir)) throw new IOException("Output already exists.");
        Directory.CreateDirectory(outDir);
        Directory.CreateDirectory(Path.Combine(outDir, "meshes"));
        Directory.CreateDirectory(Path.Combine(outDir, "textures"));
        var extractedTextures = new Dictionary<string, ExtractedTextureInfo>(StringComparer.OrdinalIgnoreCase);
        var materialsList = new List<Dictionary<string, object?>>();
        var materialIndexByPath = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var slotToMatIndex = new int[dto.Materials.Length];
        for (int s = 0; s < dto.Materials.Length; s++)
        {
            var matDto = dto.Materials[s];
            UUnrealMaterial? loadedMat = null;
            if (matDto.Material is { IsNull: false } && matDto.Material.TryLoad<UUnrealMaterial>(out var mObj))
                loadedMat = mObj;
            slotToMatIndex[s] = RegisterMaterial(
                loadedMat,
                matDto.SlotName ?? $"Slot_{s}",
                materialsList,
                materialIndexByPath,
                extractedTextures,
                outDir,
                exportOptions);
        }
        AttachOutlineCompanionInfo(materialsList);

        const string binFile = "meshes/0.bin";
        var (entry, min, max, verification) = WriteSkeletalMeshBin(provider, vfs, mesh, dto, dto.LODs[0],
            slotToMatIndex, worldUnity, bindPoseUnity, maxBindIdentityErr, maxBoneChainErr,
            binFile, Path.Combine(outDir, binFile));

        void WriteJson(string file, object data)
        {
            using var stream = new FileStream(Path.Combine(outDir, file), FileMode.CreateNew, FileAccess.Write);
            using var writer = new StreamWriter(stream);
            writer.Write(JsonConvert.SerializeObject(data, Formatting.Indented));
        }
        WriteJson("skeleton.json", new { bones = bonesList });
        WriteJson("materials.json", new { materials = materialsList });
        WriteJson("model.json", new
        {
            formatVersion = 1,
            game = "wutheringwaves",
            id,
            name = mesh.Name,
            category = "character",
            sourcePath = package,
            vfsPath = vfs,
            coordinateSystem = "unity_lh_yup_meters",
            boundsMin = new[] { min.X, min.Y, min.Z },
            boundsMax = new[] { max.X, max.Y, max.Z },
            skeletonFile = "skeleton.json",
            materialsFile = "materials.json",
            meshes = new[] { entry },
            verification
        });
    }

    private static void AttachOutlineCompanionInfo(List<Dictionary<string, object?>> materials)
    {
        var outlineByPart = new Dictionary<string, Dictionary<string, object?>>(StringComparer.OrdinalIgnoreCase);
        foreach (var m in materials)
        {
            var slot = m.GetValueOrDefault("slotName")?.ToString() ?? "";
            if (slot.StartsWith("OL_", StringComparison.OrdinalIgnoreCase))
            {
                outlineByPart[slot[3..]] = m;
            }
        }
        foreach (var m in materials)
        {
            var slot = m.GetValueOrDefault("slotName")?.ToString() ?? "";
            if (slot.StartsWith("MI_", StringComparison.OrdinalIgnoreCase))
            {
                var part = slot[3..];
                if (outlineByPart.TryGetValue(part, out var ol))
                {
                    m["outlineMaterialIndex"] = ol["index"];
                    m["outlineMaterialName"] = ol["name"];
                }
            }
        }
    }

    private static (object MeshEntry, Vector3 BMin, Vector3 BMax, VerificationMetrics Verify) WriteSkeletalMeshBin(
        DefaultFileProvider provider,
        string meshVfsPath,
        USkeletalMesh sm,
        SkeletalMeshDto dto,
        MeshLodDto<SkinnedMeshVertex> lod,
        int[] slotToMatIndex,
        float[][] worldUnity,
        float[][] bindPoseUnity,
        float maxBindIdentityErr,
        float maxBoneChainErr,
        string binRel,
        string binAbs)
    {
        int vertCount = lod.Vertices.Length;
        int uvChannels = 1 + lod.ExtraUvs.Length;
        bool hasColors = lod.VertexColors is { Length: > 0 } && lod.VertexColors[0].Colors.Length >= vertCount;

        var positions = new Vector3[vertCount];
        var normals = new Vector3[vertCount];
        var tangents = new Vector4[vertCount];
        var uvs = new Vector2[uvChannels][];
        for (int c = 0; c < uvChannels; c++) uvs[c] = new Vector2[vertCount];
        var colors = hasColors ? new byte[vertCount * 4] : null;
        var boneIndices = new ushort[checked(vertCount * 4)];
        var boneWeights = new float[boneIndices.Length];

        var bMin = new Vector3(float.MaxValue);
        var bMax = new Vector3(float.MinValue);
        var uvMin = new Vector2(float.MaxValue);
        var uvMax = new Vector2(float.MinValue);

        // Detect whether UV1 encodes tangent-space smooth outline normals in [-1, +1]^2
        // (Kuro WuWa character/monster/weapon skeletal meshes store smooth outline normal XY in UV1).
        bool uv1IsSmoothNormal = false;
        if (uvChannels > 1)
        {
            var rawUv1 = lod.ExtraUvs[0];
            for (int i = 0; i < vertCount; i++)
            {
                if (rawUv1[i].U < -0.05f || rawUv1[i].V < -0.05f)
                {
                    uv1IsSmoothNormal = true;
                    break;
                }
            }
        }

        for (int i = 0; i < vertCount; i++)
        {
            var v = lod.Vertices[i];
            var p = CoordinateMath.UePosToUnity(v.Position);
            positions[i] = p;
            bMin = Vector3.Min(bMin, p);
            bMax = Vector3.Max(bMax, p);

            var n = CoordinateMath.UeDirToUnity(new FVector(v.Normal.X, v.Normal.Y, v.Normal.Z));
            n = n.LengthSquared() > 1e-12f ? Vector3.Normalize(n) : Vector3.UnitY;
            normals[i] = n;

            var tDir = CoordinateMath.UeDirToUnity(new FVector(v.Tangent.X, v.Tangent.Y, v.Tangent.Z));
            tDir = tDir.LengthSquared() > 1e-12f ? Vector3.Normalize(tDir) : Vector3.UnitX;
            // UE stores binormal sign in TangentZ.W (v.Normal.W). Keep sign and handle DX->GL normal green in shader.
            float tanSign = v.Normal.W < 0f ? -1f : 1f;
            tangents[i] = new Vector4(tDir, tanSign);

            // UV0..UVN: flip V (1 - v) for Unity PNG convention, EXCEPT preserve raw [-1,+1] UV1 smooth outline normals!
            var uv0 = new Vector2(v.Uv.U, 1.0f - v.Uv.V);
            uvs[0][i] = uv0;
            uvMin = Vector2.Min(uvMin, uv0);
            uvMax = Vector2.Max(uvMax, uv0);
            for (int c = 1; c < uvChannels; c++)
            {
                var ex = lod.ExtraUvs[c - 1][i];
                uvs[c][i] = (c == 1 && uv1IsSmoothNormal)
                    ? new Vector2(ex.U, ex.V)
                    : new Vector2(ex.U, 1.0f - ex.V);
            }

            if (hasColors && colors != null)
            {
                var fc = lod.VertexColors![0].Colors[i];
                colors[i * 4 + 0] = fc.R;
                colors[i * 4 + 1] = fc.G;
                colors[i * 4 + 2] = fc.B;
                colors[i * 4 + 3] = fc.A;
            }

            // ponytail: GMDL v1 stores four influences; a wider layout requires a format revision.
            var influences = v.Influences;
            if (influences.Length > 4)
                influences = influences.OrderByDescending(x => x.Weight).Take(4).ToArray();
            float weight = influences.Sum(x => x.Weight);
            if (weight <= 0 || !float.IsFinite(weight)) throw new InvalidDataException("Invalid bone weights.");
            for (int k = 0; k < influences.Length; k++)
            {
                var influence = influences[k];
                if (influence.Bone >= worldUnity.Length) throw new InvalidDataException("Invalid bone index.");
                boneIndices[i * 4 + k] = influence.Bone;
                boneWeights[i * 4 + k] = influence.Weight / weight;
            }
        }

        // Build unified triangle index list from sections and check winding against vertex normals!
        var rawIndices = new List<uint>();
        var submeshes = new List<object>();
        foreach (var sec in lod.Sections)
        {
            int indexOffset = rawIndices.Count;
            int count = checked(sec.NumFaces * 3);
            for (int k = 0; k < count; k++)
                rawIndices.Add(lod.Indices[sec.FirstIndex + k]);

            int matIdx = slotToMatIndex[sec.MaterialIndex];
            submeshes.Add(new
            {
                indexOffset,
                indexCount = count,
                materialIndex = matIdx
            });
        }

        if (rawIndices.Count == 0 || rawIndices.Any(i => i >= vertCount))
            throw new InvalidDataException("Invalid triangle buffer.");
        var indices = rawIndices.ToArray();
        var (agreeRatio, trisChecked, inverted) = CheckAndFixWinding(positions, normals, indices);

        // Skinning rest-pose verification & vertex-to-bone proximity check
        float maxSkinErr = 0f;
        double sumVertBoneDist = 0.0;
        int distCount = 0;
        for (int i = 0; i < vertCount; i++)
        {
            var p = positions[i];
            var skinned = Vector3.Zero;
            for (int k = 0; k < 4; k++)
            {
                float w = boneWeights[i * 4 + k];
                if (w <= 0f) continue;
                int b = boneIndices[i * 4 + k];
                var pb = CoordinateMath.TransformPoint(bindPoseUnity[b], p);
                var pw = CoordinateMath.TransformPoint(worldUnity[b], pb);
                skinned += pw * w;
            }
            float err = Vector3.Distance(p, skinned);
            if (err > maxSkinErr) maxSkinErr = err;

            // Distance to primary influencing bone origin
            int primaryB = boneIndices[i * 4 + 0];
            if (primaryB < worldUnity.Length)
            {
                var bonePos = new Vector3(worldUnity[primaryB][3], worldUnity[primaryB][7], worldUnity[primaryB][11]);
                sumVertBoneDist += Vector3.Distance(p, bonePos);
                distCount++;
            }
        }

        // Collect LOD0 morph targets (blendshapes) - embedded + Kuro SplitMorphTargets companion asset!
        var morphs = new List<(string Name, List<(uint VertIdx, Vector3 DPos, Vector3 DNorm)> Deltas)>();
        var seenMorphNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void AppendMorphTarget(UMorphTarget mt)
        {
            if (!seenMorphNames.Add(mt.Name)) return;
            if (mt.MorphLODModels.Length == 0) return;
            var mLod = mt.MorphLODModels[0];
            if (mLod.Vertices == null || mLod.Vertices.Length == 0) return;

            var deltas = new List<(uint, Vector3, Vector3)>(mLod.Vertices.Length);
            foreach (var d in mLod.Vertices)
            {
                if (d.SourceIdx >= vertCount) continue;
                var dp = CoordinateMath.UePosToUnity(d.PositionDelta);
                var dn = CoordinateMath.UeDirToUnity(d.TangentZDelta);
                deltas.Add((d.SourceIdx, dp, dn));
            }
            if (deltas.Count > 0)
                morphs.Add((mt.Name, deltas));
        }

        if (dto.MorphTargets != null)
        {
            foreach (var mtIdx in dto.MorphTargets)
            {
                if (mtIdx.TryLoad<UMorphTarget>(out var mt))
                    AppendMorphTarget(mt);
            }
        }

        // Only the exact Kuro split morph companion for this export, never sibling models.
        var split = $"{meshVfsPath[..meshVfsPath.LastIndexOf('/')]}/MorphTargetAsset/{sm.Name}SplitMorphTargets.uasset";
        if (provider.Files.TryGetValue(split, out var companion) && companion.Path == split)
        {
            foreach (var mt in provider.LoadPackage(companion).GetExports().OfType<UMorphTarget>())
                AppendMorphTarget(mt);
        }

        // Write GMDL binary file
        var blendShapeEntries = WriteGmdlBinary(
            binAbs, vertCount, indices, uvChannels,
            positions, normals, tangents, uvs,
            colors, boneIndices, boneWeights, morphs);

        object? colorStats = hasColors && colors != null ? ComputeColorStats(colors, vertCount) : null;

        var verify = new VerificationMetrics(
            WindingAgreeRatio: agreeRatio,
            TrianglesChecked: trisChecked,
            WindingInverted: inverted,
            MaxRestPoseSkinError: maxSkinErr,
            MaxBindPoseIdentityError: maxBindIdentityErr,
            MaxBoneChainError: maxBoneChainErr,
            MeanVertexToBoneDistMeters: distCount > 0 ? (float)(sumVertBoneDist / distCount) : 0f,
            UvRangeMin: [uvMin.X, uvMin.Y],
            UvRangeMax: [uvMax.X, uvMax.Y],
            VertexColorChannelStats: colorStats);

        var entry = new
        {
            name = sm.Name,
            binFile = binRel,
            vertexCount = vertCount,
            indexCount = indices.Length,
            uvChannels,
            uv1Encoding = uv1IsSmoothNormal ? "tangent_smooth_normal_xy" : "texcoord_flipped_v",
            hasNormals = true,
            hasTangents = true,
            hasColors,
            hasSkin = true,
            rootBoneIndex = 0,
            submeshes,
            blendShapes = blendShapeEntries
        };

        return (entry, bMin, bMax, verify);
    }

    private static (float AgreeRatio, int CheckedCount, bool Inverted) CheckAndFixWinding(
        Vector3[] positions, Vector3[] normals, uint[] indices)
    {
        int agree = 0;
        int checkedTris = 0;
        for (int t = 0; t + 2 < indices.Length; t += 3)
        {
            uint i0 = indices[t], i1 = indices[t + 1], i2 = indices[t + 2];
            if (i0 >= positions.Length || i1 >= positions.Length || i2 >= positions.Length) continue;
            var e1 = positions[i1] - positions[i0];
            var e2 = positions[i2] - positions[i0];
            var faceN = Vector3.Cross(e1, e2);
            if (faceN.LengthSquared() < 1e-14f) continue;

            var avgN = normals[i0] + normals[i1] + normals[i2];
            if (avgN.LengthSquared() < 1e-12f) continue;

            checkedTris++;
            if (Vector3.Dot(faceN, avgN) > 0f)
                agree++;
        }

        if (checkedTris == 0) return (1f, 0, false);

        float ratio = (float)agree / checkedTris;
        if (ratio < 0.5f)
        {
            // Flip winding of every triangle
            for (int t = 0; t + 2 < indices.Length; t += 3)
                (indices[t + 1], indices[t + 2]) = (indices[t + 2], indices[t + 1]);
            return (1f - ratio, checkedTris, true);
        }
        return (ratio, checkedTris, false);
    }

    private static List<object> WriteGmdlBinary(
        string binAbs,
        int vertCount,
        uint[] indices,
        int uvChannels,
        Vector3[] positions,
        Vector3[] normals,
        Vector4[] tangents,
        Vector2[][] uvs,
        byte[]? colors,
        ushort[]? boneIndices,
        float[]? boneWeights,
        List<(string Name, List<(uint VertIdx, Vector3 DPos, Vector3 DNorm)> Deltas)> morphs)
    {
        uint flags = FlagNormals | FlagTangents;
        if (colors != null) flags |= FlagColors;
        if (boneIndices != null && boneWeights != null) flags |= FlagSkin4;

        var blendEntries = new List<object>();

        using var fs = new FileStream(binAbs, FileMode.CreateNew, FileAccess.Write);
        using var bw = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: false);

        // 32-byte header
        bw.Write((byte)'G');
        bw.Write((byte)'M');
        bw.Write((byte)'D');
        bw.Write((byte)'L');
        bw.Write(GmdlVersion);
        bw.Write((uint)vertCount);
        bw.Write((uint)indices.Length);
        bw.Write((uint)uvChannels);
        bw.Write(flags);
        bw.Write((uint)morphs.Count);
        bw.Write(0u); // reserved

        // positions
        for (int i = 0; i < vertCount; i++)
        {
            bw.Write(positions[i].X);
            bw.Write(positions[i].Y);
            bw.Write(positions[i].Z);
        }
        // normals
        for (int i = 0; i < vertCount; i++)
        {
            bw.Write(normals[i].X);
            bw.Write(normals[i].Y);
            bw.Write(normals[i].Z);
        }
        // tangents
        for (int i = 0; i < vertCount; i++)
        {
            bw.Write(tangents[i].X);
            bw.Write(tangents[i].Y);
            bw.Write(tangents[i].Z);
            bw.Write(tangents[i].W);
        }
        // uv0..N
        for (int c = 0; c < uvChannels; c++)
        {
            var ch = uvs[c];
            for (int i = 0; i < vertCount; i++)
            {
                bw.Write(ch[i].X);
                bw.Write(ch[i].Y);
            }
        }
        // colors RGBA8
        if (colors != null)
            bw.Write(colors);

        // boneIndices u16*4 & boneWeights f32*4
        if (boneIndices != null && boneWeights != null)
        {
            for (int i = 0; i < boneIndices.Length; i++)
                bw.Write(boneIndices[i]);
            for (int i = 0; i < boneWeights.Length; i++)
                bw.Write(boneWeights[i]);
        }

        // indices u32
        for (int i = 0; i < indices.Length; i++)
            bw.Write(indices[i]);

        // blendShapes
        foreach (var (name, deltas) in morphs)
        {
            var nameBytes = Encoding.UTF8.GetBytes(name);
            bw.Write((uint)nameBytes.Length);
            bw.Write(nameBytes);
            bw.Write((uint)deltas.Count);
            long deltaOffset = fs.Position;
            foreach (var (vIdx, dp, dn) in deltas)
            {
                bw.Write(vIdx);
                bw.Write(dp.X);
                bw.Write(dp.Y);
                bw.Write(dp.Z);
                bw.Write(dn.X);
                bw.Write(dn.Y);
                bw.Write(dn.Z);
            }
            blendEntries.Add(new
            {
                name,
                deltaOffset,
                deltaCount = deltas.Count
            });
        }

        return blendEntries;
    }

    private static object ComputeColorStats(byte[] rgba, int vertCount)
    {
        var min = new byte[] { 255, 255, 255, 255 };
        var max = new byte[] { 0, 0, 0, 0 };
        var sum = new double[4];
        for (int i = 0; i < vertCount; i++)
        {
            for (int c = 0; c < 4; c++)
            {
                byte v = rgba[i * 4 + c];
                if (v < min[c]) min[c] = v;
                if (v > max[c]) max[c] = v;
                sum[c] += v;
            }
        }
        double denom = Math.Max(1, vertCount) * 255.0;
        return new
        {
            r = new { min = min[0] / 255.0, max = max[0] / 255.0, mean = sum[0] / denom },
            g = new { min = min[1] / 255.0, max = max[1] / 255.0, mean = sum[1] / denom },
            b = new { min = min[2] / 255.0, max = max[2] / 255.0, mean = sum[2] / denom },
            a = new { min = min[3] / 255.0, max = max[3] / 255.0, mean = sum[3] / denom }
        };
    }

    private static int RegisterMaterial(
        UUnrealMaterial? mat,
        string slotName,
        List<Dictionary<string, object?>> materialsList,
        Dictionary<string, int> materialIndexByPath,
        Dictionary<string, ExtractedTextureInfo> extractedTextures,
        string outDir,
        ExportOptions exportOptions)
    {
        var key = mat?.GetPathName() ?? $"__null_{slotName}";
        if (materialIndexByPath.TryGetValue(key, out int existing))
            return existing;

        int index = materialsList.Count;
        materialIndexByPath[key] = index;

        var info = MaterialInspector.ExtractMaterialRecord(
            mat, index, slotName, extractedTextures, outDir, exportOptions);
        materialsList.Add(info);
        return index;
    }
}
