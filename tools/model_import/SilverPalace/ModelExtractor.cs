// Adapted from SilverPalace/tools/extractor/ModelExtractor.cs (SHA-256 354b1eaf189c9605b9b2f20d89664f473438ae351ba1d96b3e7f3430f6fb60a2).
// Selected skeletal parts only; retains the Unity-oriented GMDL v1 package and verification metrics.
using System.Numerics;
using System.Text;
using CUE4Parse.FileProvider;
using CUE4Parse.UE4.Assets.Exports;
using CUE4Parse.UE4.Assets.Exports.Animation;
using CUE4Parse.UE4.Assets.Exports.Material;
using CUE4Parse.UE4.Assets.Exports.SkeletalMesh;
using CUE4Parse.UE4.Assets.Exports.Texture;
using CUE4Parse.UE4.Assets.Objects;
using CUE4Parse.UE4.Objects.Core.Math;
using CUE4Parse.UE4.Objects.Meshes;
using CUE4Parse.UE4.Objects.UObject;
using CUE4Parse_Conversion.Dto;
using CUE4Parse_Conversion.Options;
using CUE4Parse_Conversion.Textures;
using Newtonsoft.Json;

namespace UmaViewer.Import.SilverPalace;

internal static class ModelExtractor
{
    private const uint GmdlMagic = 0x4C444D47; // "GMDL" little-endian
    private const uint GmdlVersion = 1;

    public static void Extract(DefaultFileProvider provider, CatalogEntry selected, USkeletalMesh[] parts, string outDir)
    {
        Directory.CreateDirectory(Path.Combine(outDir, "meshes"));
        var texturesDir = Directory.CreateDirectory(Path.Combine(outDir, "textures")).FullName;

        var exportOpts = new ExportOptions(
            naniteMeshFormat: ENaniteMeshFormat.NoNanite,
            meshQuality: EMeshQuality.Highest,
            textureFormat: ETextureFormat.Png,
            exportHdrTexturesAsHdr: false,
            exportMorphTargets: true,
            pngCompressionLevel: 3);

        var unifiedBones = new List<UnifiedBone>();
        var boneIndexByName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        Dictionary<long, string>? usmapShadingModels = null;
        if (provider.MappingsContainer?.MappingsForGame?.Enums != null &&
            provider.MappingsContainer.MappingsForGame.Enums.TryGetValue("EMaterialShadingModel", out var smEnum))
        {
            usmapShadingModels = smEnum;
        }

        foreach (var mesh in parts)
            MergeSkeleton(mesh.ReferenceSkeleton, unifiedBones, boneIndexByName);
        if (unifiedBones.Count == 0 || unifiedBones.Count > ushort.MaxValue + 1)
            throw new ImportError("Invalid skeleton for GMDL skin indices.");

        // Compute Unity local TRS + world matrices + inverse bind poses
        ComputeUnitySkeletonMatrices(unifiedBones);

        // Material & texture deduplication across all meshes
        var materialsOut = new List<Dictionary<string, object?>>();
        var matIndexByPath = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var exportedTextures = new Dictionary<string, TextureExportRecord>(StringComparer.OrdinalIgnoreCase);

        var meshesOut = new List<Dictionary<string, object?>>();
        var boundsMin = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var boundsMax = new Vector3(float.MinValue, float.MinValue, float.MinValue);

        int totalVerts = 0;
        int totalTris = 0;
        int totalBlendShapes = 0;
        double worstSkinErr = 0.0;
        long windingPosTotal = 0;
        long windingCountTotal = 0;
        long tangentDotPosTotal = 0;
        long tangentDotCountTotal = 0;

        for (int meshIdx = 0; meshIdx < parts.Length; meshIdx++)
        {
            var skMesh = parts[meshIdx];
            var binRelPath = $"meshes/{meshIdx}.bin";
            var binFullPath = Path.Combine(outDir, binRelPath);

            skMesh.PopulateMorphTargetVerticesData();
            using var dto = new SkeletalMeshDto(skMesh, exportOpts);
            if (dto.LODs.Count == 0)
                throw new ImportError($"Missing LOD for {skMesh.Name}.");

            var lod = dto.LODs[0];
            var partBoneRemap = BuildBoneRemap(skMesh.ReferenceSkeleton, boneIndexByName);

            var meshRecord = WriteSkeletalMeshBin(
                binFullPath, binRelPath, skMesh.Name, dto, lod,
                partBoneRemap, unifiedBones,
                materialsOut, matIndexByPath, exportedTextures, texturesDir, exportOpts, usmapShadingModels,
                ref boundsMin, ref boundsMax,
                out var vCount, out var tCount, out var bsCount,
                out var maxSkinErr, out var wPos, out var wCnt, out var tDotPos, out var tDotCnt);

            if (vCount == 0 || tCount == 0 || !double.IsFinite(maxSkinErr))
                throw new ImportError($"Invalid mesh for {skMesh.Name}.");

            meshesOut.Add(meshRecord);
            totalVerts += vCount;
            totalTris += tCount;
            totalBlendShapes += bsCount;
            worstSkinErr = Math.Max(worstSkinErr, maxSkinErr);
            windingPosTotal += wPos;
            windingCountTotal += wCnt;
            tangentDotPosTotal += tDotPos;
            tangentDotCountTotal += tDotCnt;
        }

        // Write skeleton.json
        var skeletonJson = new
        {
            bones = unifiedBones.Select(b => new
            {
                index = b.Index,
                name = b.Name,
                parentIndex = b.ParentIndex,
                localPosition = new[] { b.LocalPosition.X, b.LocalPosition.Y, b.LocalPosition.Z },
                localRotation = new[] { b.LocalRotation.X, b.LocalRotation.Y, b.LocalRotation.Z, b.LocalRotation.W },
                localScale = new[] { b.LocalScale.X, b.LocalScale.Y, b.LocalScale.Z },
                bindPose = MathConvert.ToFloatArray(b.BindPoseRowMajor)
            }).ToList()
        };
        WriteJson(outDir, "skeleton.json", skeletonJson);

        // Write materials.json
        var materialsJson = new { materials = materialsOut };
        WriteJson(outDir, "materials.json", materialsJson);

        double windingRatio = windingCountTotal > 0 ? (double)windingPosTotal / windingCountTotal : 1.0;
        double tangentRatio = tangentDotCountTotal > 0 ? (double)tangentDotPosTotal / tangentDotCountTotal : 1.0;

        // Write model.json
        var modelJson = new Dictionary<string, object?>
        {
            ["formatVersion"] = 1,
            ["game"] = "silverpalace",
            ["id"] = selected.Id,
            ["name"] = selected.Name,
            ["category"] = selected.Category,
            ["sourcePath"] = selected.ObjectPath,
            ["sourceParts"] = parts.Select(p => p.GetPathName()).ToList(),
            ["coordinateSystem"] = "unity_lh_yup_meters",
            ["boundsMin"] = new[] { boundsMin.X, boundsMin.Y, boundsMin.Z },
            ["boundsMax"] = new[] { boundsMax.X, boundsMax.Y, boundsMax.Z },
            ["skeletonFile"] = "skeleton.json",
            ["materialsFile"] = "materials.json",
            ["verification"] = new Dictionary<string, object>
            {
                ["totalVertices"] = totalVerts,
                ["totalTriangles"] = totalTris,
                ["totalBones"] = unifiedBones.Count,
                ["totalBlendShapes"] = totalBlendShapes,
                ["totalMaterials"] = materialsOut.Count,
                ["totalTextures"] = exportedTextures.Count,
                ["windingPositiveRatio"] = Math.Round(windingRatio, 6),
                ["tangentBitangentMatchRatio"] = Math.Round(tangentRatio, 6),
                ["restPoseSkinMaxError"] = worstSkinErr
            },
            ["meshes"] = meshesOut
        };
        WriteJson(outDir, "model.json", modelJson);

        Console.WriteLine($"[Extract] Extracted '{selected.Name}' -> {outDir}");
        Console.WriteLine($"  parts={parts.Length}, verts={totalVerts}, tris={totalTris}, bones={unifiedBones.Count}, blendShapes={totalBlendShapes}, mats={materialsOut.Count}, textures={exportedTextures.Count}");
        Console.WriteLine($"  checks: windingPositive={windingRatio:P2}, tangentBasisMatch={tangentRatio:P2}, restPoseSkinMaxErr={worstSkinErr:E3}");
    }

    private static void WriteJson(string directory, string name, object data)
    {
        using var file = new FileStream(Path.Combine(directory, name), FileMode.CreateNew, FileAccess.Write);
        using var writer = new StreamWriter(file);
        writer.Write(JsonConvert.SerializeObject(data, Formatting.Indented));
    }

    private sealed class UnifiedBone
    {
        public int Index;
        public string Name = "";
        public int ParentIndex;
        public FTransform UeLocal;
        public double[] UeWorldRowMajor = [];
        public Vector3 LocalPosition;
        public Quaternion LocalRotation;
        public Vector3 LocalScale;
        public double[] WorldUnityRowMajor = [];
        public double[] BindPoseRowMajor = [];
    }

    private static void MergeSkeleton(FReferenceSkeleton refSkel, List<UnifiedBone> unified, Dictionary<string, int> indexByName)
    {
        var infos = refSkel.FinalRefBoneInfo;
        var poses = refSkel.FinalRefBonePose;
        int count = Math.Min(infos.Length, poses.Length);

        for (int i = 0; i < count; i++)
        {
            var name = infos[i].Name.Text;
            if (indexByName.ContainsKey(name)) continue;

            int parentIdx = -1;
            if (infos[i].ParentIndex >= 0 && infos[i].ParentIndex < infos.Length)
            {
                var parentName = infos[infos[i].ParentIndex].Name.Text;
                if (indexByName.TryGetValue(parentName, out var mappedParent))
                    parentIdx = mappedParent;
            }

            int newIdx = unified.Count;
            indexByName[name] = newIdx;

            unified.Add(new UnifiedBone
            {
                Index = newIdx,
                Name = name,
                ParentIndex = parentIdx,
                UeLocal = poses[i]
            });
        }
    }

    private static int[] BuildBoneRemap(FReferenceSkeleton refSkel, Dictionary<string, int> unifiedIndexByName)
    {
        var infos = refSkel.FinalRefBoneInfo;
        var remap = new int[infos.Length];
        for (int i = 0; i < infos.Length; i++)
        {
            remap[i] = unifiedIndexByName.TryGetValue(infos[i].Name.Text, out var idx) ? idx : 0;
        }
        return remap;
    }

    private static void ComputeUnitySkeletonMatrices(List<UnifiedBone> bones)
    {
        var computed = new bool[bones.Count];
        void ComputeOne(int i)
        {
            if (computed[i]) return;
            var b = bones[i];
            if (b.ParentIndex >= 0 && b.ParentIndex < bones.Count && b.ParentIndex != i)
                ComputeOne(b.ParentIndex);

            b.LocalPosition = MathConvert.PosUeToUnity(b.UeLocal.Translation);
            b.LocalRotation = MathConvert.QuatUeToUnity(b.UeLocal.Rotation);
            b.LocalScale = MathConvert.ScaleUeToUnity(b.UeLocal.Scale3D);

            // Compose UE5 column-vector world matrices in exact double precision,
            // then conjugate P * M_ue_world * P^T (with cm->m) and invert for Unity bindPose.
            var ueLocalMat = MathConvert.BuildUeLocalMatrixColMajorAsRowMajor(b.UeLocal);
            if (b.ParentIndex >= 0 && b.ParentIndex < bones.Count && b.ParentIndex != i)
                b.UeWorldRowMajor = MathConvert.MatMul4x4(bones[b.ParentIndex].UeWorldRowMajor, ueLocalMat);
            else
                b.UeWorldRowMajor = ueLocalMat;

            b.WorldUnityRowMajor = MathConvert.ConjugateUeMatrixToUnityRowMajor(b.UeWorldRowMajor);
            b.BindPoseRowMajor = MathConvert.Invert4x4(b.WorldUnityRowMajor);
            computed[i] = true;
        }

        for (int i = 0; i < bones.Count; i++)
            ComputeOne(i);
    }

    private static Dictionary<string, object?> WriteSkeletalMeshBin(
        string binFullPath,
        string binRelPath,
        string meshName,
        SkeletalMeshDto dto,
        MeshLodDto<SkinnedMeshVertex> lod,
        int[] boneRemap,
        List<UnifiedBone> unifiedBones,
        List<Dictionary<string, object?>> materialsOut,
        Dictionary<string, int> matIndexByPath,
        Dictionary<string, TextureExportRecord> exportedTextures,
        string texturesDir,
        ExportOptions exportOpts,
        Dictionary<long, string>? usmapShadingModels,
        ref Vector3 boundsMin,
        ref Vector3 boundsMax,
        out int vertCount,
        out int triCount,
        out int blendShapeCount,
        out double maxSkinErr,
        out long windingPos,
        out long windingCnt,
        out long tangentDotPos,
        out long tangentDotCnt)
    {
        vertCount = lod.Vertices.Length;
        int uvChannels = 1 + lod.ExtraUvs.Length;
        bool hasColors = lod.VertexColors is { Length: > 0 } && lod.VertexColors[0].Colors.Length >= vertCount;
        bool hasSkin = unifiedBones.Count > 0;

        // Resolve materials for all sections
        var localToGlobalMat = new Dictionary<int, int>();
        var indicesList = new List<uint>();
        var submeshesOut = new List<Dictionary<string, object>>();

        for (int s = 0; s < lod.Sections.Length; s++)
        {
            var sec = lod.Sections[s];
            int localMatIdx = sec.MaterialIndex;
            if (!localToGlobalMat.TryGetValue(localMatIdx, out var globalMatIdx))
            {
                var matDto = dto.GetMaterial(sec);
                UUnrealMaterial? matObj = null;
                if (matDto?.Material != null && matDto.Value.Material.TryLoad<UUnrealMaterial>(out var loadedMat))
                    matObj = loadedMat;
                globalMatIdx = ExtractMaterial(matObj, matDto?.Name ?? $"Mat_{localMatIdx}",
                    materialsOut, matIndexByPath, exportedTextures, texturesDir, exportOpts, usmapShadingModels);
                localToGlobalMat[localMatIdx] = globalMatIdx;
            }

            int indexOffset = indicesList.Count;
            int indexCount = sec.NumFaces * 3;
            for (int f = 0; f < sec.NumFaces; f++)
            {
                uint i0 = lod.Indices[sec.FirstIndex + f * 3 + 0];
                uint i1 = lod.Indices[sec.FirstIndex + f * 3 + 1];
                uint i2 = lod.Indices[sec.FirstIndex + f * 3 + 2];
                indicesList.Add(i0);
                indicesList.Add(i1);
                indicesList.Add(i2);
            }

            submeshesOut.Add(new Dictionary<string, object>
            {
                ["indexOffset"] = indexOffset,
                ["indexCount"] = indexCount,
                ["materialIndex"] = globalMatIdx
            });
        }

        var positions = new Vector3[vertCount];
        var normals = new Vector3[vertCount];
        var tangents = new Vector4[vertCount];
        var uvs = new Vector2[uvChannels][];
        for (int ch = 0; ch < uvChannels; ch++) uvs[ch] = new Vector2[vertCount];

        for (int i = 0; i < vertCount; i++)
        {
            var v = lod.Vertices[i];
            var p = MathConvert.PosUeToUnity(v.Position);
            positions[i] = p;
            boundsMin = Vector3.Min(boundsMin, p);
            boundsMax = Vector3.Max(boundsMax, p);

            var n = MathConvert.DirUeToUnityNormalized((FVector)v.Normal);
            normals[i] = n;

            var t = MathConvert.DirUeToUnityNormalized((FVector)v.Tangent);
            float rawSign = lod.IsNanite && MathF.Abs(v.Tangent.W) > 0.01f ? v.Tangent.W : v.Normal.W;
            float sign = rawSign < 0f ? -1f : 1f;
            // Negate tangent.w for Unity V-flipped bitangent (+dP/dV_unity = -dP/dV_ue)
            tangents[i] = new Vector4(t.X, t.Y, t.Z, -sign);

            uvs[0][i] = new Vector2(v.Uv.U, 1.0f - v.Uv.V);
            for (int ch = 1; ch < uvChannels; ch++)
            {
                var euv = lod.ExtraUvs[ch - 1][i];
                uvs[ch][i] = new Vector2(euv.U, 1.0f - euv.V);
            }
        }

        // Check triangle winding and flip if inverted so front faces match outward normals
        var indicesArr = indicesList.ToArray();
        CheckAndFixWinding(positions, normals, indicesArr, out windingPos, out windingCnt);
        CheckTangentBasis(positions, normals, tangents, uvs[0], indicesArr, out tangentDotPos, out tangentDotCnt);
        triCount = indicesArr.Length / 3;

        // Skin weights (top-4 normalized)
        var boneIndices = new ushort[vertCount * 4];
        var boneWeights = new float[vertCount * 4];
        maxSkinErr = 0.0;

        if (hasSkin)
        {
            // Independently rebuild Unity bone world matrices from localPosition/localRotation/localScale
            // to check Unity hierarchy * bindPose against identity at rest.
            var rebuiltWorld = new double[unifiedBones.Count][];
            void BuildUnityWorld(int b)
            {
                if (rebuiltWorld[b] != null) return;
                var bone = unifiedBones[b];
                var localMat = MathConvert.BuildTrsRowMajor(bone.LocalPosition, bone.LocalRotation, bone.LocalScale);
                if (bone.ParentIndex >= 0 && bone.ParentIndex < unifiedBones.Count && bone.ParentIndex != b)
                {
                    BuildUnityWorld(bone.ParentIndex);
                    rebuiltWorld[b] = MathConvert.MatMul4x4(rebuiltWorld[bone.ParentIndex], localMat);
                }
                else
                {
                    rebuiltWorld[b] = localMat;
                }
            }
            for (int b = 0; b < unifiedBones.Count; b++) BuildUnityWorld(b);
            var skinMatrices = new double[unifiedBones.Count][];
            for (int b = 0; b < unifiedBones.Count; b++)
            {
                skinMatrices[b] = MathConvert.MatMul4x4(rebuiltWorld[b], unifiedBones[b].BindPoseRowMajor);
            }

            Span<(ushort bone, float w)> top4 = stackalloc (ushort, float)[4];
            for (int i = 0; i < vertCount; i++)
            {
                var infs = lod.Vertices[i].Influences;
                if (infs.Length == 0)
                {
                    boneIndices[i * 4 + 0] = 0;
                    boneWeights[i * 4 + 0] = 1.0f;
                }
                else
                {
                    // Take top-4 influences by weight, renormalize to sum == 1.0
                    top4.Clear();
                    int count = 0;
                    foreach (var inf in infs)
                    {
                        if (inf.Weight <= 0f) continue;
                        ushort mappedBone = inf.Bone < boneRemap.Length ? (ushort)boneRemap[inf.Bone] : (ushort)0;
                        if (count < 4)
                        {
                            top4[count++] = (mappedBone, inf.Weight);
                        }
                        else
                        {
                            int minIdx = 0;
                            for (int k = 1; k < 4; k++)
                                if (top4[k].w < top4[minIdx].w) minIdx = k;
                            if (inf.Weight > top4[minIdx].w)
                                top4[minIdx] = (mappedBone, inf.Weight);
                        }
                    }

                    float sum = 0f;
                    for (int k = 0; k < count; k++) sum += top4[k].w;
                    if (sum <= 1e-8f)
                    {
                        boneIndices[i * 4 + 0] = 0;
                        boneWeights[i * 4 + 0] = 1.0f;
                    }
                    else
                    {
                        for (int k = 0; k < count; k++)
                        {
                            boneIndices[i * 4 + k] = top4[k].bone;
                            boneWeights[i * 4 + k] = top4[k].w / sum;
                        }
                    }
                }

                // Rest-pose skinning self-check
                var p = positions[i];
                var skinned = Vector3.Zero;
                for (int k = 0; k < 4; k++)
                {
                    float w = boneWeights[i * 4 + k];
                    if (w <= 0f) continue;
                    int bIdx = boneIndices[i * 4 + k];
                    skinned += w * MathConvert.TransformPoint(skinMatrices[bIdx], p);
                }
                double err = Vector3.Distance(skinned, p);
                if (err > maxSkinErr) maxSkinErr = err;
            }
        }

        // Collect LOD0 morph targets -> sparse blendshapes
        var blendShapes = new List<(string Name, List<(uint VertIdx, Vector3 DPos, Vector3 DNorm)> Deltas)>();
        if (dto.MorphTargets is { Length: > 0 })
        {
            foreach (var mtIdx in dto.MorphTargets)
            {
                if (!mtIdx.TryLoad<UMorphTarget>(out var mt)) continue;
                if (mt.MorphLODModels == null || mt.MorphLODModels.Length == 0) continue;
                var morphLod = mt.MorphLODModels[0];
                if (morphLod?.Vertices == null || morphLod.Vertices.Length == 0) continue;

                var deltas = new List<(uint, Vector3, Vector3)>(morphLod.Vertices.Length);
                foreach (var d in morphLod.Vertices)
                {
                    if (d.SourceIdx >= (uint)vertCount) continue;
                    var dp = MathConvert.DeltaPosUeToUnity(d.PositionDelta);
                    var dn = MathConvert.DirUeToUnity(d.TangentZDelta);
                    if (dp.LengthSquared() < 1e-12f && dn.LengthSquared() < 1e-12f) continue;
                    deltas.Add((d.SourceIdx, dp, dn));
                }
                if (deltas.Count > 0)
                    blendShapes.Add((mt.Name, deltas));
            }
        }
        blendShapeCount = blendShapes.Count;

        // Write binary GMDL file
        uint flags = 1u | 2u | (hasColors ? 4u : 0u) | (hasSkin ? 8u : 0u);
        var blendShapeMeta = new List<Dictionary<string, object>>();

        using (var fs = new FileStream(binFullPath, FileMode.CreateNew, FileAccess.Write))
        using (var bw = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: false))
        {
            bw.Write(GmdlMagic);
            bw.Write(GmdlVersion);
            bw.Write((uint)vertCount);
            bw.Write((uint)indicesArr.Length);
            bw.Write((uint)uvChannels);
            bw.Write(flags);
            bw.Write((uint)blendShapeCount);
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
            for (int ch = 0; ch < uvChannels; ch++)
            {
                for (int i = 0; i < vertCount; i++)
                {
                    bw.Write(uvs[ch][i].X);
                    bw.Write(uvs[ch][i].Y);
                }
            }
            // colors (RGBA8)
            if (hasColors)
            {
                var cols = lod.VertexColors![0].Colors;
                for (int i = 0; i < vertCount; i++)
                {
                    var c = cols[i];
                    bw.Write(c.R);
                    bw.Write(c.G);
                    bw.Write(c.B);
                    bw.Write(c.A);
                }
            }
            // skin4
            if (hasSkin)
            {
                for (int i = 0; i < vertCount * 4; i++) bw.Write(boneIndices[i]);
                for (int i = 0; i < vertCount * 4; i++) bw.Write(boneWeights[i]);
            }
            // indices
            for (int i = 0; i < indicesArr.Length; i++) bw.Write(indicesArr[i]);

            // blendShapes
            foreach (var (bsName, deltas) in blendShapes)
            {
                var nameBytes = Encoding.UTF8.GetBytes(bsName);
                bw.Write((uint)nameBytes.Length);
                bw.Write(nameBytes);
                bw.Write((uint)deltas.Count);
                long deltaOffset = fs.Position;
                foreach (var (vIdx, dp, dn) in deltas)
                {
                    bw.Write(vIdx);
                    bw.Write(dp.X); bw.Write(dp.Y); bw.Write(dp.Z);
                    bw.Write(dn.X); bw.Write(dn.Y); bw.Write(dn.Z);
                }
                blendShapeMeta.Add(new Dictionary<string, object>
                {
                    ["name"] = bsName,
                    ["deltaOffset"] = deltaOffset,
                    ["deltaCount"] = deltas.Count
                });
            }
        }

        return new Dictionary<string, object?>
        {
            ["name"] = meshName,
            ["binFile"] = binRelPath,
            ["vertexCount"] = vertCount,
            ["indexCount"] = indicesArr.Length,
            ["uvChannels"] = uvChannels,
            ["hasNormals"] = true,
            ["hasTangents"] = true,
            ["hasColors"] = hasColors,
            ["hasSkin"] = hasSkin,
            ["rootBoneIndex"] = 0,
            ["submeshes"] = submeshesOut,
            ["blendShapes"] = blendShapeMeta
        };
    }

    private static void CheckAndFixWinding(Vector3[] positions, Vector3[] normals, uint[] indices, out long positive, out long total)
    {
        positive = 0;
        total = 0;
        for (int i = 0; i + 2 < indices.Length; i += 3)
        {
            uint i0 = indices[i], i1 = indices[i + 1], i2 = indices[i + 2];
            var e1 = positions[i1] - positions[i0];
            var e2 = positions[i2] - positions[i0];
            // In Unity LH: front-facing CW triangle has cross(e1, e2) pointing along outward normal
            var faceN = Vector3.Cross(e1, e2);
            if (faceN.LengthSquared() < 1e-14f) continue;
            var avgN = normals[i0] + normals[i1] + normals[i2];
            if (avgN.LengthSquared() < 1e-12f) continue;
            total++;
            if (Vector3.Dot(faceN, avgN) > 0f) positive++;
        }

        // If majority of triangles are wound opposite to vertex normals, flip (i1, i2)
        if (total > 0 && (double)positive / total < 0.5)
        {
            for (int i = 0; i + 2 < indices.Length; i += 3)
                (indices[i + 1], indices[i + 2]) = (indices[i + 2], indices[i + 1]);
            positive = total - positive;
        }
    }

    private static void CheckTangentBasis(Vector3[] positions, Vector3[] normals, Vector4[] tangents, Vector2[] uv0, uint[] indices, out long matched, out long total)
    {
        matched = 0;
        total = 0;
        for (int i = 0; i + 2 < indices.Length; i += 3)
        {
            uint i0 = indices[i], i1 = indices[i + 1], i2 = indices[i + 2];
            var dp1 = positions[i1] - positions[i0];
            var dp2 = positions[i2] - positions[i0];
            var duv1 = uv0[i1] - uv0[i0];
            var duv2 = uv0[i2] - uv0[i0];
            float det = duv1.X * duv2.Y - duv1.Y * duv2.X;
            if (MathF.Abs(det) < 1e-10f) continue;
            float invDet = 1.0f / det;
            var dPdV = (dp2 * duv1.X - dp1 * duv2.X) * invDet;
            if (dPdV.LengthSquared() < 1e-12f) continue;

            var n = normals[i0];
            var t = new Vector3(tangents[i0].X, tangents[i0].Y, tangents[i0].Z);
            var bitangent = Vector3.Cross(n, t) * tangents[i0].W;
            total++;
            if (Vector3.Dot(bitangent, dPdV) > 0f) matched++;
        }
    }

    private sealed class TextureExportRecord
    {
        public string RelFile = "";
        public bool Srgb;
        public int Width;
        public int Height;
        public string PixelFormat = "";
        public string CompressionSettings = "";
        public string ObjectPath = "";
    }

    private static int ExtractMaterial(
        UUnrealMaterial? material,
        string fallbackName,
        List<Dictionary<string, object?>> materialsOut,
        Dictionary<string, int> matIndexByPath,
        Dictionary<string, TextureExportRecord> exportedTextures,
        string texturesDir,
        ExportOptions exportOpts,
        Dictionary<long, string>? usmapShadingModels)
    {
        string key = material != null ? material.GetPathName() : fallbackName;
        if (matIndexByPath.TryGetValue(key, out var existingIdx))
            return existingIdx;

        int idx = materialsOut.Count;
        matIndexByPath[key] = idx;

        var parentChain = new List<string>();
        var chainObjs = new List<UMaterialInterface>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        UUnrealMaterial? cur = material;
        while (cur is UMaterialInterface mi)
        {
            var p = mi.GetPathName();
            if (!visited.Add(p)) break;
            parentChain.Add(p);
            chainObjs.Add(mi);
            if (mi is UMaterialInstance inst && inst.Parent?.TryLoad<UUnrealMaterial>(out var parent) == true)
                cur = parent;
            else
                break;
        }

        // Apply from root master material down to leaf instance so overrides win
        var floats = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
        var vectors = new Dictionary<string, float[]>(StringComparer.OrdinalIgnoreCase);
        var switches = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        var micTexObjects = new Dictionary<string, UTexture>(StringComparer.OrdinalIgnoreCase);
        var fallbackTexObjects = new Dictionary<string, UTexture>(StringComparer.OrdinalIgnoreCase);

        string blendMode = "BLEND_Opaque";
        string shadingModel = "MSM_DefaultLit";
        bool twoSided = false;
        float opacityMaskClipValue = 0.333f;

        for (int i = chainObjs.Count - 1; i >= 0; i--)
        {
            var mi = chainObjs[i];

            // Extract cached defaults / inherited scalar & vector params from master & parent chain
            var cp = new CMaterialParams2();
            try { mi.GetParams(cp, EMaterialDepth.TopLayerOnly); } catch { /* ignore partial cached data */ }

            foreach (var kv in cp.Scalars) floats[kv.Key] = kv.Value;
            foreach (var kv in cp.Colors) vectors[kv.Key] = [kv.Value.R, kv.Value.G, kv.Value.B, kv.Value.A];
            foreach (var kv in cp.Switches) switches[kv.Key] = kv.Value;
            foreach (var kv in cp.Textures)
            {
                if (kv.Key.StartsWith("PM_", StringComparison.OrdinalIgnoreCase)) continue;
                if (kv.Value.TryLoad<UTexture>(out var t))
                {
                    var tp = t.GetPathName();
                    if (!tp.Contains("/Temp_Resource/", StringComparison.OrdinalIgnoreCase) &&
                        !tp.Contains("/Engine/", StringComparison.OrdinalIgnoreCase) &&
                        !kv.Key.Equals(t.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        fallbackTexObjects[kv.Key] = t;
                    }
                }
            }

            if (mi is UMaterial rootMat)
            {
                blendMode = rootMat.BlendMode.ToString();
                twoSided = rootMat.TwoSided;
                opacityMaskClipValue = rootMat.OpacityMaskClipValue;
                if (rootMat.TryGetValue(out FStructFallback sms, "ShadingModels") &&
                    sms.TryGetValue(out uint field, "ShadingModelField"))
                    shadingModel = DecodeShadingModelField(field, usmapShadingModels);
                else if (rootMat.TryGetValue(out byte rawSm, "ShadingModel"))
                    shadingModel = ResolveShadingModelName(rawSm, usmapShadingModels);
                else if (rootMat.TryGetValue(out EMaterialShadingModel sm, "ShadingModel"))
                    shadingModel = ResolveShadingModelName((int)sm, usmapShadingModels);
            }

            if (mi is UMaterialInstance inst)
            {
                if (inst.BasePropertyOverrides != null)
                {
                    var ov = inst.BasePropertyOverrides;
                    if (ov.bOverride_BlendMode) blendMode = ov.BlendMode.ToString();
                    if (ov.bOverride_TwoSided) twoSided = ov.TwoSided;
                    if (ov.bOverride_OpacityMaskClipValue) opacityMaskClipValue = ov.OpacityMaskClipValue;
                    if (inst.TryGetValue(out FStructFallback rawOv, "BasePropertyOverrides") &&
                        rawOv.TryGetValue(out bool ovSm, "bOverride_ShadingModel") && ovSm)
                    {
                        shadingModel = ResolveShadingModelName((int)ov.ShadingModel, usmapShadingModels);
                    }
                }

                if (inst.StaticParameters?.StaticSwitchParameters != null)
                {
                    foreach (var sw in inst.StaticParameters.StaticSwitchParameters)
                    {
                        if (!string.IsNullOrEmpty(sw.Name))
                            switches[sw.Name] = sw.Value;
                    }
                }
            }

            if (mi is UMaterialInstanceConstant mic)
            {
                foreach (var sp in mic.ScalarParameterValues)
                    if (!string.IsNullOrEmpty(sp.Name)) floats[sp.Name] = sp.ParameterValue;

                foreach (var vp in mic.VectorParameterValues)
                    if (!string.IsNullOrEmpty(vp.Name) && vp.ParameterValue is { } col)
                        vectors[vp.Name] = [col.R, col.G, col.B, col.A];

                foreach (var tp in mic.TextureParameterValues)
                    if (!string.IsNullOrEmpty(tp.Name) && tp.ParameterValue?.TryLoad<UTexture>(out var tex) == true)
                        micTexObjects[tp.Name] = tex;
            }
        }

        // Prefer real artist-assigned MIC textures; include non-placeholder fallback textures (e.g. Ramp/Matcap) if slot missing
        var texObjects = new Dictionary<string, UTexture>(micTexObjects, StringComparer.OrdinalIgnoreCase);
        if (texObjects.Count == 0)
        {
            foreach (var kv in fallbackTexObjects)
                texObjects[kv.Key] = kv.Value;
        }
        else
        {
            foreach (var kv in fallbackTexObjects)
            {
                if (texObjects.ContainsKey(kv.Key)) continue;
                var lowerSlot = kv.Key.ToLowerInvariant();
                if (lowerSlot.Contains("ramp") || lowerSlot.Contains("lut") || lowerSlot.Contains("matcap") && !lowerSlot.Contains("drop"))
                    texObjects[kv.Key] = kv.Value;
            }
        }

        // Export referenced textures
        var texturesOut = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in texObjects)
        {
            var slotName = kv.Key;
            var tex = kv.Value;
            var rec = ExportTexture(tex, exportedTextures, texturesDir, exportOpts);
            if (rec == null) continue;
            texturesOut[slotName] = new Dictionary<string, object>
            {
                ["file"] = rec.RelFile,
                ["srgb"] = rec.Srgb,
                ["role"] = InferTextureRole(slotName, tex.Name, rec.CompressionSettings),
                ["width"] = rec.Width,
                ["height"] = rec.Height,
                ["pixelFormat"] = rec.PixelFormat,
                ["compressionSettings"] = rec.CompressionSettings,
                ["sourcePath"] = rec.ObjectPath
            };
        }

        string masterName = parentChain.Count > 0
            ? parentChain[^1].Split('.').Last()
            : fallbackName;
        string matName = material?.Name ?? fallbackName;

        string shaderClass = InferShaderClass(matName, parentChain, blendMode);
        // Original material metadata labels: games/silverpalace.yaml, shaders.target_unity_shaders.
        string gameShader = shaderClass switch
        {
            "character_body" => "SilverPalace/CharacterBody",
            "character_hair" => "SilverPalace/CharacterHair",
            "character_face" => "SilverPalace/CharacterFace",
            "character_eye" => "SilverPalace/CharacterEye",
            "character_transparent" => "SilverPalace/CharacterTransparent",
            _ => "SilverPalace/PropLit"
        };

        int renderQueue = blendMode switch
        {
            "BLEND_Masked" => 2450,
            "BLEND_Translucent" or "BLEND_Additive" or "BLEND_Modulate" or "BLEND_AlphaComposite" => 3000,
            _ => 2000
        };

        var keywords = switches.Where(kv => kv.Value).Select(kv => kv.Key).OrderBy(s => s).ToList();

        floats["_OpacityMaskClipValue"] = opacityMaskClipValue;

        materialsOut.Add(new Dictionary<string, object?>
        {
            ["index"] = idx,
            ["name"] = matName,
            ["sourcePath"] = key,
            ["masterMaterial"] = masterName,
            ["gameShader"] = gameShader,
            ["shaderClass"] = shaderClass,
            ["shadingModel"] = shadingModel,
            ["parentChain"] = parentChain,
            ["blendMode"] = blendMode,
            ["cullMode"] = twoSided ? "Off" : "Back",
            ["renderQueue"] = renderQueue,
            ["keywords"] = keywords,
            ["switches"] = switches,
            ["floats"] = floats,
            ["vectors"] = vectors,
            ["textures"] = texturesOut
        });

        return idx;
    }

    private static TextureExportRecord? ExportTexture(
        UTexture tex,
        Dictionary<string, TextureExportRecord> cache,
        string texturesDir,
        ExportOptions exportOpts)
    {
        var pathKey = tex.GetPathName();
        if (cache.TryGetValue(pathKey, out var existing))
            return existing;

        var decoded = tex.Decode(exportOpts);
        if (decoded == null)
        {
            Console.Error.WriteLine("Skipping unsupported texture format.");
            return null;
        }

        var pngBytes = decoded.Encode(exportOpts, out _);
        var fileName = $"{cache.Count}.png";
        using (var file = new FileStream(Path.Combine(texturesDir, fileName), FileMode.CreateNew, FileAccess.Write))
            file.Write(pngBytes);

        var rec = new TextureExportRecord
        {
            RelFile = $"textures/{fileName}",
            Srgb = tex.SRGB,
            Width = decoded.Width,
            Height = decoded.Height,
            PixelFormat = tex.PlatformData?.PixelFormat ?? decoded.PixelFormat.ToString(),
            CompressionSettings = tex.CompressionSettings.ToString(),
            ObjectPath = pathKey
        };
        cache[pathKey] = rec;
        return rec;
    }

    private static string ResolveShadingModelName(int value, Dictionary<long, string>? usmap)
    {
        if (usmap != null && usmap.TryGetValue(value, out var name))
            return name;
        return ((EMaterialShadingModel)value).ToString();
    }

    private static string DecodeShadingModelField(uint field, Dictionary<long, string>? usmap)
    {
        var names = new List<string>();
        for (int bit = 0; bit < 16; bit++)
        {
            if ((field & (1u << bit)) != 0)
            {
                names.Add(ResolveShadingModelName(bit, usmap));
            }
        }
        return names.Count > 0 ? string.Join('|', names) : "MSM_DefaultLit";
    }

    private static string InferShaderClass(string matName, List<string> parentChain, string blendMode)
    {
        var master = parentChain.Count > 0 ? parentChain[^1].Split('.').Last().ToLowerInvariant() : "";
        var joined = (matName + " " + master).ToLowerInvariant();
        if (master is "m_eye" or "m_eyematcap" or "m_irisring" ||
            joined.Contains("eye") || joined.Contains("cornea") || joined.Contains("iris") || joined.Contains("pupil"))
            return "character_eye";
        if (master is "m_newhair" or "m_ashleyhair" or "m_npchair_vat" ||
            master.StartsWith("m_hairfire", StringComparison.Ordinal) ||
            joined.Contains("hair") || joined.Contains("brow"))
            return "character_hair";
        if (master is "m_face" or "m_skin" or "m_pearllikeskin" or "m_npcfaceandhair" or "m_npcface_vat" or "m_npcskin_vat" ||
            joined.Contains("face") || joined.Contains("skin"))
            return "character_face";
        if (master is "m_character_characterglass" or "m_glass" or "m_newcharactercolloid" or "m_chatacter_fakeshadow" ||
            blendMode.Contains("Translucent", StringComparison.OrdinalIgnoreCase) ||
            blendMode.Contains("Additive", StringComparison.OrdinalIgnoreCase) ||
            blendMode.Contains("Modulate", StringComparison.OrdinalIgnoreCase))
            return "character_transparent";
        if (master is "m_characterpbr" or "m_pantyhose" or "m_crystalshoes" or "m_npcskinandpbr" ||
            master.Contains("character") || joined.Contains("body") || joined.Contains("cloth") || joined.Contains("hat"))
            return "character_body";
        return "prop_lit";
    }

    private static string InferTextureRole(string slotName, string texName, string compression)
    {
        var s = (slotName + " " + texName).ToLowerInvariant();
        if (compression.Contains("Normalmap", StringComparison.OrdinalIgnoreCase) || s.Contains("normal") || s.EndsWith("_n") || s.Contains("_n_"))
            return "normal";
        if (s.Contains("sdf") || s.Contains("faceshadow") || s.Contains("shadowmap"))
            return "sdf";
        if (s.Contains("ramp") || s.Contains("lut") || s.Contains("gradient"))
            return "ramp";
        if (s.Contains("lightmap") || s.Contains("_lm"))
            return "lightmap";
        if (s.Contains("orm") || s.Contains("rma") || s.Contains("mra") || s.Contains("arm") || s.Contains("rough") || s.Contains("metal") || s.Contains("_m"))
            return "orm";
        if (s.Contains("emiss"))
            return "emission";
        if (s.Contains("flow") || s.Contains("aniso") || s.Contains("tangent") || s.Contains("shift"))
            return "aniso";
        if (s.Contains("mask") || s.Contains("opacity") || s.Contains("alpha") || s.Contains("_id"))
            return "mask";
        if (s.Contains("basecolor") || s.Contains("albedo") || s.Contains("diffuse") || s.Contains("color") || s.Contains("_d") || s.Contains("_bc"))
            return "albedo";
        return "other";
    }
}
