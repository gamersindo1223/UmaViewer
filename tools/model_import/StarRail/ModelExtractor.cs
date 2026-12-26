// Adapted from Star Rail extractor ModelExtractor.cs @ 56bd00b409b1275869388d22ef86272a48ca9cf6.
// Unified Model Package / GMDL v1. Never scan other roots or regenerate the shader map.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using AnimeStudio;
using Newtonsoft.Json;
using Matrix4x4 = AnimeStudio.Matrix4x4;
using Quaternion = AnimeStudio.Quaternion;
using Vector3 = AnimeStudio.Vector3;

namespace UmaViewer.Import.StarRail;

internal sealed record ShaderMapCache(uint[] MasterShaderBundleIds, Dictionary<long, string> ShaderNames);

internal static class ModelExtractor
{
    // AnimeStudio catches per-bundle failures. Keep a fixed diagnostic category, never its raw log.
    private sealed class ReaderLog : ILogger
    {
        public void Log(LoggerEvent loggerEvent, string message)
        {
            if (Program.ReaderError.Length != 0) return;
            foreach (string kind in new[] { "FileNotFoundException", "DllNotFoundException", "BadImageFormatException",
                "TypeInitializationException", "InvalidDataException", "EndOfStreamException", "MissingMethodException" })
            {
                if (!message.Contains(kind, StringComparison.Ordinal)) continue;
                Program.ReaderError = $"; reader={kind}";
                return;
            }
            Program.ReaderError = "; reader=load error";
        }
    }

    public static void Extract(CatalogEntry entry, SramIndex idx, ShaderMapCache map, string outDir, string tmpDir)
    {
        var sw = Stopwatch.StartNew();
        Program.Stage = "SR profile";
        Logger.Default = new ReaderLog();
        Logger.Flags = LoggerEvent.Error;
        var game = GameManager.GetGame("SR") ?? throw new InvalidDataException("Missing AnimeStudio SR profile.");
        Program.Stage = "dependency graph";
        var tmpFiles = new List<string>();
        int missing = 0;
        foreach (uint bid in idx.CollectTransitiveDependencies(entry.BundleId))
        {
            if (bid != entry.BundleId && map?.MasterShaderBundleIds?.Contains(bid) == true) continue;
            var b = idx.Bundles[bid];
            string tf = Path.Combine(tmpDir, $"b_{bid}.block");
            Program.Stage = bid == entry.BundleId ? "prefab block" : "dependency block";
            // As in the source extractor, non-model dependencies may not be installed.
            string block;
            try { block = idx.GetBlockPath(b.BlockIndex); }
            catch (FileNotFoundException) when (bid != entry.BundleId) { missing++; continue; }
            WriteSlice(block, b.Offset, b.Size, tf);
            tmpFiles.Add(tf);
        }

        if (missing != 0)
            Console.Error.WriteLine($"Skipped {missing} missing dependency bundles.");
        Program.Stage = "reader setup";
        TypeFlags.SetTypes(new Dictionary<ClassIDType, (bool, bool)> {
            { ClassIDType.Animator, (true, false) },
            { ClassIDType.AssetBundle, (true, false) },
            { ClassIDType.Avatar, (true, false) },
            { ClassIDType.GameObject, (true, false) },
            { ClassIDType.Material, (true, false) },
            { ClassIDType.Mesh, (true, false) },
            { ClassIDType.MeshFilter, (true, false) },
            { ClassIDType.MeshRenderer, (true, false) },
            { ClassIDType.RectTransform, (true, false) },
            { ClassIDType.SkinnedMeshRenderer, (true, false) },
            { ClassIDType.Texture2D, (true, false) },
            { ClassIDType.Transform, (true, false) },
            { ClassIDType.Shader, (false, false) },
        });

        var am = new AssetsManager { Game = game, Silent = false };
        try
        {
            Program.Stage = "bundle load";
            am.LoadFiles(tmpFiles.ToArray(), mergeSplitAssets: false);
            ExportUnifiedPackage(entry, am, map?.ShaderNames, outDir, sw);
        }
        finally
        {
            string previous = Program.Stage;
            Program.Stage = "reader cleanup";
            am.Clear();
            Program.Stage = previous;
        }
    }

    private static void ExportUnifiedPackage(
        CatalogEntry entry,
        AssetsManager am,
        Dictionary<long, string> shaderMap,
        string outDir,
        Stopwatch sw)
    {
        // CAB + PathID are authoritative. Some library versions omit AssetBundle objects.
        Program.Stage = $"CAB lookup ({am.assetsFileList.Count} loaded)";
        var source = am.assetsFileList.SingleOrDefault(af =>
            string.Equals(af.fileName, entry.CabFile, StringComparison.OrdinalIgnoreCase));
        if (source == null) throw new InvalidDataException();
        Program.Stage = "prefab path ID";
        if (!source.ObjectsDic.TryGetValue(entry.PathId, out var obj) || obj is not GameObject rootGo)
            throw new InvalidDataException();
        Program.Stage = "prefab container";
        var containers = source.Objects.OfType<AssetBundle>().Where(ab => ab.m_Container?.Count > 0);
        if (containers.Any() && !containers.Any(ab => ab.m_Container.Any(kv =>
                string.Equals(kv.Key, entry.Container, StringComparison.OrdinalIgnoreCase) &&
                kv.Value.asset.m_PathID == entry.PathId)))
            throw new InvalidDataException();
        ExportRoot(entry, rootGo, shaderMap, outDir, sw, "starrail");
    }

    internal static bool IsGameObjectActive(GameObject go)
    {
        if (go?.reader == null) return true;
        var r = go.reader;
        long saved = r.Position;
        try
        {
            r.Reset();
            int n = r.ReadInt32();
            for (int i = 0; i < n; i++)
            {
                if ((go.version[0] == 5 && go.version[1] < 5) || go.version[0] < 5)
                    r.ReadInt32();
                _ = new PPtr<Component>(r);
            }
            _ = r.ReadInt32(); // m_Layer
            _ = r.ReadAlignedString(); // m_Name
            if ((r.byteStart + r.byteSize) - r.Position >= 3)
            {
                _ = r.ReadUInt16(); // m_Tag
                return r.ReadByte() != 0; // m_IsActive
            }
            return true;
        }
        catch { return true; }
        finally { r.Position = saved; }
    }

    // AnimeStudio's Renderer constructor reads m_Enabled into a local and discards it.
    // Re-read the exact boolean from Component(PPtr<GameObject>) + m_Enabled so disabled
    // toggle meshes (e.g. Freminet's Helmet, Varesa's Mask, Alyosha's Hat_On) are skipped.
    private static bool IsRendererEnabled(Renderer renderer)
    {
        if (renderer == null) return false;
        var r = renderer.reader;
        if (r == null) return true;
        long saved = r.Position;
        try
        {
            r.Reset();
            _ = new PPtr<GameObject>(r);
            return r.ReadBoolean();
        }
        catch { return true; }
        finally { r.Position = saved; }
    }

    internal static bool IsSkippedGenshinRenderer(string gName, bool isSkinned)
    {
        if (!isSkinned)
            return gName.StartsWith("AO_Bip001", StringComparison.OrdinalIgnoreCase)
                || gName.StartsWith("Eff_", StringComparison.OrdinalIgnoreCase);
        return gName.Equals("EffectMesh", StringComparison.OrdinalIgnoreCase)
            || gName.Equals("HairEffectMesh", StringComparison.OrdinalIgnoreCase)
            || gName.EndsWith("_EffectMesh", StringComparison.OrdinalIgnoreCase)
            || gName.Equals("EyeStar", StringComparison.OrdinalIgnoreCase)
            || gName.StartsWith("SkillObj_", StringComparison.OrdinalIgnoreCase)
            || gName.StartsWith("PRIVATE_", StringComparison.OrdinalIgnoreCase)
            || gName.StartsWith("AvatarItem_", StringComparison.OrdinalIgnoreCase)
            || gName.StartsWith("Flycloak", StringComparison.OrdinalIgnoreCase)
            || gName.Contains("Vat", StringComparison.OrdinalIgnoreCase)
            || gName.Contains("_Weapon", StringComparison.OrdinalIgnoreCase)
            || gName.Equals("DummyRenderer", StringComparison.OrdinalIgnoreCase);
    }

    internal static void ExportRoot(CatalogEntry entry, GameObject rootGo, Dictionary<long, string> shaderMap,
        string outDir, Stopwatch sw, string game)
    {
        Program.Stage = "root transform";
        if (rootGo.m_Transform == null) throw new InvalidDataException();

        // Build complete bone hierarchy (every Transform in the prefab tree, DFS pre-order)
        var boneTransforms = new List<Transform>();
        var transformToBoneIdx = new Dictionary<Transform, int>();
        var boneParents = new List<int>();
        var boneWorldMatrices = new List<System.Numerics.Matrix4x4>();
        var boneActive = new List<bool>();

        void WalkBones(Transform t, int parentIdx, System.Numerics.Matrix4x4 parentWorld, bool parentActive)
        {
            if (t == null || transformToBoneIdx.ContainsKey(t)) return;
            int myIdx = boneTransforms.Count;
            transformToBoneIdx[t] = myIdx;
            boneTransforms.Add(t);
            boneParents.Add(parentIdx);
            bool active = parentActive;
            if (game == "genshin" && t.m_GameObject.TryGet(out var go))
                active = parentActive && IsGameObjectActive(go);
            boneActive.Add(active);

            var localMat = ComposeTRS(t.m_LocalPosition, t.m_LocalRotation, t.m_LocalScale);
            // Column-vector convention: World = ParentWorld * Local
            // System.Numerics uses row-vector multiplication (v * M), so M_row = Local_row * Parent_row
            var worldMat = localMat * parentWorld;
            boneWorldMatrices.Add(worldMat);

            if (t.m_Children != null)
            {
                foreach (var childPtr in t.m_Children)
                {
                    if (childPtr.TryGet(out var child))
                        WalkBones(child, myIdx, worldMat, active);
                }
            }
        }
        Program.Stage = "bone traversal";
        WalkBones(rootGo.m_Transform, -1, System.Numerics.Matrix4x4.Identity, true);

        // Only renderers under this prefab, never those of sibling prefabs or dependencies.
        Program.Stage = "prefab renderers";
        var renderItems = new List<(GameObject go, Transform tr, SkinnedMeshRenderer smr, MeshRenderer mr, Mesh mesh)>();
        for (int bi = 0; bi < boneTransforms.Count; bi++)
        {
            var t = boneTransforms[bi];
            if (game == "genshin" && !boneActive[bi]) continue;
            if (t.m_GameObject.TryGet(out var g))
            {
                string gName = g.Name ?? "";
                // ZZZ combat props and shadow/screen passes are not character skins (Alice_HairShadow has no UVs).
                if (game == "zzz" && (gName.Contains("_Weapon", StringComparison.OrdinalIgnoreCase) ||
                    gName.EndsWith("_HairShadow", StringComparison.OrdinalIgnoreCase) || gName.EndsWith("_PingMu", StringComparison.OrdinalIgnoreCase))) continue;
                // Filter out LOD1/LOD2/ShadowProxy/Collider helper nodes if LOD0 or main meshes exist
                bool isLowLod = gName.Contains("_LOD1", StringComparison.OrdinalIgnoreCase)
                             || gName.Contains("_LOD2", StringComparison.OrdinalIgnoreCase)
                             || gName.Contains("_LOD3", StringComparison.OrdinalIgnoreCase)
                             || gName.EndsWith("_Collider", StringComparison.OrdinalIgnoreCase)
                             || gName.Contains("ShadowProxy", StringComparison.OrdinalIgnoreCase);
                if (!isLowLod)
                {
                    if (g.m_SkinnedMeshRenderer != null && g.m_SkinnedMeshRenderer.m_Mesh.TryGet(out var smesh) && smesh.m_VertexCount > 0)
                    {
                        if (game == "genshin" && (!IsRendererEnabled(g.m_SkinnedMeshRenderer) || IsSkippedGenshinRenderer(gName, isSkinned: true))) continue;
                        renderItems.Add((g, t, g.m_SkinnedMeshRenderer, null, smesh));
                    }
                    else if (g.m_MeshFilter != null && g.m_MeshRenderer != null && g.m_MeshFilter.m_Mesh.TryGet(out var fmesh) && fmesh.m_VertexCount > 0)
                    {
                        if (game == "genshin" && (!IsRendererEnabled(g.m_MeshRenderer) || IsSkippedGenshinRenderer(gName, isSkinned: false))) continue;
                        renderItems.Add((g, t, null, g.m_MeshRenderer, fmesh));
                    }
                }
            }
        }
        if (renderItems.Count == 0)
            throw new InvalidDataException($"No renderable meshes under the selected prefab: {entry.Id}.");

        // Genshin prefabs often leave dual-state toggle meshes (e.g. Hat_On + Hat_Off) and burst-only
        // face coverings (Helmet on Freminet, Mask on Varesa) active/enabled simultaneously.
        if (game == "genshin" && renderItems.Count > 1)
        {
            var names = new HashSet<string>(renderItems.Select(x => x.go.Name ?? ""), StringComparer.OrdinalIgnoreCase);
            bool hasFace = names.Contains("Face") || names.Contains("Face_Eye");
            renderItems.RemoveAll(item =>
            {
                string n = item.go.Name ?? "";
                if (n.EndsWith("_On", StringComparison.OrdinalIgnoreCase) &&
                    names.Contains(n.Substring(0, n.Length - 3) + "_Off"))
                    return true;
                if (hasFace && (n.Equals("Helmet", StringComparison.OrdinalIgnoreCase) ||
                                n.Equals("Mask", StringComparison.OrdinalIgnoreCase)))
                    return true;
                return false;
            });
        }

        Program.Stage = "bind poses";
        // Ensure every bone referenced by any SkinnedMeshRenderer exists in boneTransforms
        foreach (var item in renderItems)
        {
            if (item.smr?.m_Bones == null) continue;
            foreach (var bp in item.smr.m_Bones)
            {
                if (bp.TryGet(out var bt) && !transformToBoneIdx.ContainsKey(bt))
                {
                    WalkBones(FindRoot(bt), -1, System.Numerics.Matrix4x4.Identity, true);
                }
            }
        }

        // Genshin prefabs attach AO_Bip001* ambient-occlusion capsules, HitObject* colliders, and unskinned
        // Eff_* VFX helpers with tiny non-unit scales (e.g. 0.03). Prune any unskinned helper subtree so
        // the exported skeleton retains only real rig joints and passes GmdlLoader scale validation.
        if (game == "genshin")
        {
            var required = new HashSet<int> { 0 };
            void MarkWithAncestors(Transform tr)
            {
                if (tr == null || !transformToBoneIdx.TryGetValue(tr, out int idx)) return;
                while (idx >= 0 && required.Add(idx)) idx = boneParents[idx];
            }
            foreach (var item in renderItems)
            {
                MarkWithAncestors(item.tr);
                if (item.smr?.m_RootBone != null && item.smr.m_RootBone.TryGet(out var rb)) MarkWithAncestors(rb);
                if (item.smr?.m_Bones != null)
                    foreach (var bp in item.smr.m_Bones)
                        if (bp.TryGet(out var bt)) MarkWithAncestors(bt);
            }
            var hasChild = new bool[boneTransforms.Count];
            for (int i = 1; i < boneTransforms.Count; i++)
                if (boneParents[i] >= 0) hasChild[boneParents[i]] = true;
            var drop = new bool[boneTransforms.Count];
            for (int i = 1; i < boneTransforms.Count; i++)
            {
                if (required.Contains(i)) continue;
                int p = boneParents[i];
                if (p >= 0 && drop[p]) { drop[i] = true; continue; }
                var tr = boneTransforms[i];
                string nm = tr.m_GameObject.TryGet(out var g) ? g.Name ?? "" : "";
                float lo = hasChild[i] ? 0.8f : 0.5f, hi = hasChild[i] ? 1.2f : 2f;
                bool badScale = Math.Abs(tr.m_LocalScale.X) < lo || Math.Abs(tr.m_LocalScale.X) > hi
                             || Math.Abs(tr.m_LocalScale.Y) < lo || Math.Abs(tr.m_LocalScale.Y) > hi
                             || Math.Abs(tr.m_LocalScale.Z) < lo || Math.Abs(tr.m_LocalScale.Z) > hi;
                bool helper = nm.StartsWith("AO_Bip001", StringComparison.OrdinalIgnoreCase)
                           || nm.StartsWith("HitObject", StringComparison.OrdinalIgnoreCase)
                           || nm.StartsWith("Eff_", StringComparison.OrdinalIgnoreCase)
                           || badScale;
                if (helper) drop[i] = true;
            }
            if (drop.Any(d => d))
            {
                var newTransforms = new List<Transform>();
                var newParents = new List<int>();
                var newWorlds = new List<System.Numerics.Matrix4x4>();
                var remap = new int[boneTransforms.Count];
                Array.Fill(remap, -1);
                for (int i = 0; i < boneTransforms.Count; i++)
                {
                    if (drop[i]) continue;
                    remap[i] = newTransforms.Count;
                    newTransforms.Add(boneTransforms[i]);
                    newParents.Add(boneParents[i] < 0 ? -1 : remap[boneParents[i]]);
                    newWorlds.Add(boneWorldMatrices[i]);
                }
                boneTransforms = newTransforms;
                boneParents = newParents;
                boneWorldMatrices = newWorlds;
                transformToBoneIdx.Clear();
                for (int i = 0; i < boneTransforms.Count; i++) transformToBoneIdx[boneTransforms[i]] = i;
            }
        }

        // Collect bindPoses per global bone index (preferring real Unity Mesh.m_BindPose!).
        // If a later mesh (e.g., Xiangling's Face/Brow) uses a different mesh-local space than an earlier
        // mesh sharing a bone (e.g., Body centered at Y=0), record meshToShared = meshBind * inv(sharedBind)
        // to transform that mesh's vertices/normals/tangents/blendshapes into the shared space, and convert
        // any bones newly introduced by that mesh (e.g., tooth bones) into the same shared space.
        var boneBindPoses = new float[boneTransforms.Count][];
        var meshToSharedByItem = new Dictionary<int, System.Numerics.Matrix4x4>();
        for (int itemIdx = 0; itemIdx < renderItems.Count; itemIdx++)
        {
            var item = renderItems[itemIdx];
            if (item.smr == null || item.smr.m_Bones == null || item.mesh.m_BindPose == null) continue;
            int cnt = Math.Min(item.smr.m_Bones.Count, item.mesh.m_BindPose.Length);
            var meshToShared = System.Numerics.Matrix4x4.Identity;
            var invMeshToShared = System.Numerics.Matrix4x4.Identity;
            bool hasMeshToShared = false;
            for (int j = 0; j < cnt; j++)
            {
                if (!item.smr.m_Bones[j].TryGet(out var bt) || !transformToBoneIdx.TryGetValue(bt, out int globalIdx))
                    continue;
                var sharedArr = boneBindPoses[globalIdx];
                if (sharedArr == null) continue;
                var meshRow = UnityRowMajor16ToNumericsRowVec(MatrixToRowMajor16(item.mesh.m_BindPose[j]));
                var sharedRow = UnityRowMajor16ToNumericsRowVec(sharedArr);
                if (!System.Numerics.Matrix4x4.Invert(sharedRow, out var invShared)) continue;
                var diff = meshRow * invShared;
                if (MaxAbsDiffFromIdentity(diff) > 1e-4f && System.Numerics.Matrix4x4.Invert(diff, out var invDiff))
                {
                    meshToShared = diff;
                    invMeshToShared = invDiff;
                    hasMeshToShared = true;
                    meshToSharedByItem[itemIdx] = meshToShared;
                }
                break;
            }
            for (int j = 0; j < cnt; j++)
            {
                if (item.smr.m_Bones[j].TryGet(out var bt) && transformToBoneIdx.TryGetValue(bt, out int globalIdx))
                {
                    if (boneBindPoses[globalIdx] == null)
                    {
                        if (hasMeshToShared)
                        {
                            var meshRow = UnityRowMajor16ToNumericsRowVec(MatrixToRowMajor16(item.mesh.m_BindPose[j]));
                            boneBindPoses[globalIdx] = NumericsRowVecToUnityRowMajor16(invMeshToShared * meshRow);
                        }
                        else
                        {
                            boneBindPoses[globalIdx] = MatrixToRowMajor16(item.mesh.m_BindPose[j]);
                        }
                    }
                }
            }
        }
        // Fill missing bindPoses with accurate inverse world matrix in Unity LH Y-up row-major format
        for (int i = 0; i < boneTransforms.Count; i++)
        {
            if (boneBindPoses[i] == null)
            {
                if (System.Numerics.Matrix4x4.Invert(boneWorldMatrices[i], out var invRow))
                    boneBindPoses[i] = NumericsRowVecToUnityRowMajor16(invRow);
                else
                    boneBindPoses[i] = new float[] { 1,0,0,0, 0,1,0,0, 0,0,1,0, 0,0,0,1 };
            }
        }

        Program.Stage = "package directories";
        var meshesDir = Path.Combine(outDir, "meshes");
        var texturesDir = Path.Combine(outDir, "textures");
        Directory.CreateDirectory(meshesDir);
        Directory.CreateDirectory(texturesDir);

        // Export materials & textures deduplicated
        var matKeyToIndex = new Dictionary<(SerializedFile, long), int>();
        var materialsOut = new List<object>();
        var texKeyToFile = new Dictionary<(SerializedFile, long), string>();

        int GetOrExportMaterial(Material mat)
        {
            if (mat == null)
            {
                var nullKey = ((SerializedFile)null, 0L);
                if (!matKeyToIndex.TryGetValue(nullKey, out int idx))
                {
                    idx = materialsOut.Count;
                    matKeyToIndex[nullKey] = idx;
                    materialsOut.Add(new
                    {
                        index = idx,
                        name = "DefaultMaterial",
                        gameShader = "Standard",
                        shaderClass = "prop_pbr_toon",
                        parentChain = new[] { "Standard" },
                        blendMode = "Opaque",
                        cullMode = "Back",
                        renderQueue = 2000,
                        keywords = Array.Empty<string>(),
                        floats = new Dictionary<string, float>(),
                        vectors = new Dictionary<string, float[]>(),
                        textures = new Dictionary<string, object>()
                    });
                }
                return idx;
            }

            var key = (mat.assetsFile, mat.m_PathID);
            if (matKeyToIndex.TryGetValue(key, out int existing))
                return existing;

            int newIdx = materialsOut.Count;
            matKeyToIndex[key] = newIdx;

            string gameShader = ResolveShaderName(mat, shaderMap);
            var (keywords, renderQueue, stringTags) = ReadMaterialExtras(mat);

            var floats = new Dictionary<string, float>();
            if (mat.m_SavedProperties?.m_Floats != null)
            {
                foreach (var kv in mat.m_SavedProperties.m_Floats)
                    floats[kv.Key] = SanitizeFloat(kv.Value);
            }
            if (mat.m_SavedProperties?.m_Ints != null)
            {
                foreach (var kv in mat.m_SavedProperties.m_Ints)
                    floats[kv.Key] = kv.Value;
            }

            var vectors = new Dictionary<string, float[]>();
            if (mat.m_SavedProperties?.m_Colors != null)
            {
                foreach (var kv in mat.m_SavedProperties.m_Colors)
                    vectors[kv.Key] = new[] { SanitizeFloat(kv.Value.R), SanitizeFloat(kv.Value.G), SanitizeFloat(kv.Value.B), SanitizeFloat(kv.Value.A) };
            }

            var textures = new Dictionary<string, object>();
            if (mat.m_SavedProperties?.m_TexEnvs != null)
            {
                foreach (var kv in mat.m_SavedProperties.m_TexEnvs)
                {
                    if (kv.Value.m_Texture.IsNull) continue;
                    if (!kv.Value.m_Texture.TryGet<Texture2D>(out var tex)) continue;

                    string relTexFile = ExportTexture2D(tex, texturesDir, texKeyToFile);

                    var (role, isSrgb) = ClassifyTextureSlot(kv.Key, tex.m_Name);
                    textures[kv.Key] = new
                    {
                        file = relTexFile,
                        srgb = isSrgb,
                        role = role,
                        scale = new[] { SanitizeFloat(kv.Value.m_Scale.X), SanitizeFloat(kv.Value.m_Scale.Y) },
                        offset = new[] { SanitizeFloat(kv.Value.m_Offset.X), SanitizeFloat(kv.Value.m_Offset.Y) }
                    };
                }
            }

            string shaderClass = ClassifyShader(gameShader, mat.m_Name);
            string blendMode = DetermineBlendMode(game, gameShader, shaderClass, floats, renderQueue, stringTags);
            string cullMode = DetermineCullMode(floats);

            materialsOut.Add(new
            {
                index = newIdx,
                name = mat.m_Name,
                gameShader = gameShader,
                shaderClass = shaderClass,
                parentChain = string.IsNullOrEmpty(gameShader) ? Array.Empty<string>() : new[] { gameShader },
                blendMode = blendMode,
                cullMode = cullMode,
                renderQueue = renderQueue,
                keywords = keywords,
                floats = floats,
                vectors = vectors,
                textures = textures
            });

            return newIdx;
        }

        Program.Stage = "mesh export";
        // Export meshes in GMDL v1 binary format & compute overall AABB bounds
        float minX = float.PositiveInfinity, minY = float.PositiveInfinity, minZ = float.PositiveInfinity;
        float maxX = float.NegativeInfinity, maxY = float.NegativeInfinity, maxZ = float.NegativeInfinity;

        var meshesMeta = new List<object>();
        int totalVerts = 0, totalTris = 0, totalBlendShapes = 0;

        for (int mi = 0; mi < renderItems.Count; mi++)
        {
            var item = renderItems[mi];
            var mesh = item.mesh;
            int vertCount = mesh.m_VertexCount;
            if (vertCount <= 0 || mesh.m_Vertices == null || mesh.m_Vertices.Length < vertCount * 3) continue;

            int rootBoneIdx = 0;
            if (item.smr?.m_RootBone != null && item.smr.m_RootBone.TryGet(out var rb) && transformToBoneIdx.TryGetValue(rb, out int rbi))
                rootBoneIdx = rbi;
            else if (item.tr != null && transformToBoneIdx.TryGetValue(item.tr, out int tri))
                rootBoneIdx = tri;

            // Build local SMR bone -> global skeleton bone remap table
            int[] localToGlobalBone = null;
            bool hasSkin = item.smr != null && mesh.m_Skin != null && mesh.m_Skin.Count >= vertCount && item.smr.m_Bones != null && item.smr.m_Bones.Count > 0;
            if (hasSkin)
            {
                localToGlobalBone = new int[item.smr.m_Bones.Count];
                for (int b = 0; b < item.smr.m_Bones.Count; b++)
                {
                    if (item.smr.m_Bones[b] != null && item.smr.m_Bones[b].TryGet(out var bt) && transformToBoneIdx.TryGetValue(bt, out int gi))
                        localToGlobalBone[b] = gi;
                    else
                        localToGlobalBone[b] = rootBoneIdx;
                }
            }

            // Collect UV channels (contiguous 0..N)
            var uvArrays = new List<float[]>();
            float[][] allUvs = { mesh.m_UV0, mesh.m_UV1, mesh.m_UV2, mesh.m_UV3, mesh.m_UV4, mesh.m_UV5, mesh.m_UV6, mesh.m_UV7 };
            for (int u = 0; u < allUvs.Length; u++)
            {
                if (allUvs[u] != null && allUvs[u].Length >= vertCount * 2)
                    uvArrays.Add(allUvs[u]);
                else
                    break;
            }

            bool hasNormals = mesh.m_Normals != null && mesh.m_Normals.Length >= vertCount * 3;
            bool hasTangents = mesh.m_Tangents != null && mesh.m_Tangents.Length >= vertCount * 4;
            bool hasColors = mesh.m_Colors != null && mesh.m_Colors.Length >= vertCount * 4;

            // Submeshes & indices
            var rendererMats = item.smr != null ? item.smr.m_Materials : item.mr.m_Materials;
            var indices = new List<uint>(mesh.m_Indices?.Count ?? 0);
            var submeshesMeta = new List<object>();

            uint runningSrcIdx = 0;
            int subCount = mesh.m_SubMeshes?.Count ?? 0;
            for (int si = 0; si < subCount; si++)
            {
                var sm = mesh.m_SubMeshes[si];
                int idxCnt = (int)sm.indexCount;
                if (idxCnt <= 0) continue;

                Material mat = null;
                if (rendererMats != null && si < rendererMats.Count && rendererMats[si] != null)
                    rendererMats[si].TryGet(out mat);
                int matIdx = GetOrExportMaterial(mat);

                int dstOffset = indices.Count;
                for (int k = 0; k < idxCnt && (int)(runningSrcIdx + k) < (mesh.m_Indices?.Count ?? 0); k++)
                {
                    uint vi = mesh.m_Indices[(int)(runningSrcIdx + k)];
                    if (vi >= (uint)vertCount) vi = 0;
                    indices.Add(vi);
                }
                runningSrcIdx += sm.indexCount;

                int actualCnt = indices.Count - dstOffset;
                if (actualCnt > 0)
                {
                    submeshesMeta.Add(new
                    {
                        indexOffset = dstOffset,
                        indexCount = actualCnt,
                        materialIndex = matIdx
                    });
                }
            }
            if (indices.Count == 0 && mesh.m_Indices != null && mesh.m_Indices.Count > 0)
            {
                foreach (uint vi in mesh.m_Indices)
                    indices.Add(vi < (uint)vertCount ? vi : 0);
                Material mat = null;
                if (rendererMats != null && rendererMats.Count > 0)
                    rendererMats[0].TryGet(out mat);
                submeshesMeta.Add(new { indexOffset = 0, indexCount = indices.Count, materialIndex = GetOrExportMaterial(mat) });
            }

            var meshToShared = System.Numerics.Matrix4x4.Identity;
            bool hasMeshToShared = hasSkin && meshToSharedByItem.TryGetValue(mi, out meshToShared);

            // Collect BlendShapes
            var blendShapeData = new List<(string name, List<(uint vidx, float dx, float dy, float dz, float dnx, float dny, float dnz)> deltas)>();
            if (mesh.m_Shapes?.channels != null && mesh.m_Shapes.shapes != null && mesh.m_Shapes.vertices != null)
            {
                foreach (var ch in mesh.m_Shapes.channels)
                {
                    if (ch.frameCount <= 0) continue;
                    // Use last frame (full weight = 100%)
                    int shapeIdx = ch.frameIndex + ch.frameCount - 1;
                    if (shapeIdx < 0 || shapeIdx >= mesh.m_Shapes.shapes.Count) continue;
                    var sh = mesh.m_Shapes.shapes[shapeIdx];
                    var deltas = new List<(uint, float, float, float, float, float, float)>((int)sh.vertexCount);
                    for (uint d = 0; d < sh.vertexCount; d++)
                    {
                        int vi = (int)(sh.firstVertex + d);
                        if (vi < 0 || vi >= mesh.m_Shapes.vertices.Count) break;
                        var bsv = mesh.m_Shapes.vertices[vi];
                        if (bsv.index >= (uint)vertCount) continue;
                        var dv = new System.Numerics.Vector3(SanitizeFloat(bsv.vertex.X), SanitizeFloat(bsv.vertex.Y), SanitizeFloat(bsv.vertex.Z));
                        var dn = sh.hasNormals
                            ? new System.Numerics.Vector3(SanitizeFloat(bsv.normal.X), SanitizeFloat(bsv.normal.Y), SanitizeFloat(bsv.normal.Z))
                            : System.Numerics.Vector3.Zero;
                        if (hasMeshToShared)
                        {
                            dv = System.Numerics.Vector3.TransformNormal(dv, meshToShared);
                            if (sh.hasNormals) dn = System.Numerics.Vector3.TransformNormal(dn, meshToShared);
                        }
                        deltas.Add((bsv.index, dv.X, dv.Y, dv.Z, dn.X, dn.Y, dn.Z));
                    }
                    blendShapeData.Add((ch.name ?? $"BlendShape_{blendShapeData.Count}", deltas));
                }
            }

            uint flags = 0;
            if (hasNormals) flags |= 1u << 0;
            if (hasTangents) flags |= 1u << 1;
            if (hasColors) flags |= 1u << 2;
            if (hasSkin) flags |= 1u << 3;

            string relBin = $"meshes/{meshesMeta.Count}.bin";
            string fullBin = Path.Combine(outDir, relBin);
            var blendShapesMeta = new List<object>();

            using (var fs = new FileStream(fullBin, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var bw = new BinaryWriter(fs, Encoding.UTF8))
            {
                // 32-byte header
                bw.Write((byte)'G'); bw.Write((byte)'M'); bw.Write((byte)'D'); bw.Write((byte)'L');
                bw.Write((uint)1);                       // ver = 1
                bw.Write((uint)vertCount);               // vertCount
                bw.Write((uint)indices.Count);           // idxCount
                bw.Write((uint)uvArrays.Count);          // uvChannels
                bw.Write(flags);                         // flags
                bw.Write((uint)blendShapeData.Count);    // blendShapeCount
                bw.Write((uint)0);                       // reserved

                // Positions (f32 * 3) + compute AABB in model space
                int posStride = mesh.m_Vertices.Length / vertCount;
                var staticWorld = (!hasSkin && rootBoneIdx >= 0 && rootBoneIdx < boneWorldMatrices.Count)
                    ? boneWorldMatrices[rootBoneIdx]
                    : System.Numerics.Matrix4x4.Identity;

                for (int v = 0; v < vertCount; v++)
                {
                    var vp = new System.Numerics.Vector3(
                        SanitizeFloat(mesh.m_Vertices[v * posStride + 0]),
                        SanitizeFloat(mesh.m_Vertices[v * posStride + 1]),
                        SanitizeFloat(mesh.m_Vertices[v * posStride + 2]));
                    if (hasMeshToShared) vp = System.Numerics.Vector3.Transform(vp, meshToShared);
                    bw.Write(vp.X); bw.Write(vp.Y); bw.Write(vp.Z);

                    var wp = hasSkin
                        ? vp
                        : System.Numerics.Vector3.Transform(vp, staticWorld);
                    if (wp.X < minX) minX = wp.X; if (wp.X > maxX) maxX = wp.X;
                    if (wp.Y < minY) minY = wp.Y; if (wp.Y > maxY) maxY = wp.Y;
                    if (wp.Z < minZ) minZ = wp.Z; if (wp.Z > maxZ) maxZ = wp.Z;
                }

                // Normals (f32 * 3)
                if (hasNormals)
                {
                    int nStride = mesh.m_Normals.Length / vertCount;
                    for (int v = 0; v < vertCount; v++)
                    {
                        var vn = new System.Numerics.Vector3(
                            SanitizeFloat(mesh.m_Normals[v * nStride + 0]),
                            SanitizeFloat(mesh.m_Normals[v * nStride + 1]),
                            SanitizeFloat(mesh.m_Normals[v * nStride + 2]));
                        if (hasMeshToShared)
                        {
                            vn = System.Numerics.Vector3.TransformNormal(vn, meshToShared);
                            float len = vn.Length();
                            if (len > 1e-6f) vn /= len;
                        }
                        bw.Write(vn.X); bw.Write(vn.Y); bw.Write(vn.Z);
                    }
                }

                // Tangents (f32 * 4)
                if (hasTangents)
                {
                    int tStride = mesh.m_Tangents.Length / vertCount;
                    for (int v = 0; v < vertCount; v++)
                    {
                        var vt = new System.Numerics.Vector3(
                            SanitizeFloat(mesh.m_Tangents[v * tStride + 0]),
                            SanitizeFloat(mesh.m_Tangents[v * tStride + 1]),
                            SanitizeFloat(mesh.m_Tangents[v * tStride + 2]));
                        if (hasMeshToShared)
                        {
                            vt = System.Numerics.Vector3.TransformNormal(vt, meshToShared);
                            float len = vt.Length();
                            if (len > 1e-6f) vt /= len;
                        }
                        bw.Write(vt.X); bw.Write(vt.Y); bw.Write(vt.Z);
                        bw.Write(tStride >= 4 ? SanitizeFloat(mesh.m_Tangents[v * tStride + 3]) : 1f);
                    }
                }

                // UVs (f32 * 2 per channel)
                for (int u = 0; u < uvArrays.Count; u++)
                {
                    var uv = uvArrays[u];
                    int uStride = uv.Length / vertCount;
                    for (int v = 0; v < vertCount; v++)
                    {
                        bw.Write(SanitizeFloat(uv[v * uStride + 0]));
                        bw.Write(SanitizeFloat(uv[v * uStride + 1]));
                    }
                }

                // Vertex Colors (u8 * 4)
                if (hasColors)
                {
                    int cStride = mesh.m_Colors.Length / vertCount;
                    for (int v = 0; v < vertCount; v++)
                    {
                        bw.Write(FloatToByte(mesh.m_Colors[v * cStride + 0]));
                        bw.Write(FloatToByte(mesh.m_Colors[v * cStride + 1]));
                        bw.Write(FloatToByte(mesh.m_Colors[v * cStride + 2]));
                        bw.Write(cStride >= 4 ? FloatToByte(mesh.m_Colors[v * cStride + 3]) : (byte)255);
                    }
                }

                // Skin (boneIndices u16*4, then boneWeights f32*4 normalized to 1.0)
                if (hasSkin)
                {
                    var remappedIndices = new ushort[vertCount * 4];
                    var normWeights = new float[vertCount * 4];
                    for (int v = 0; v < vertCount; v++)
                    {
                        var sk = mesh.m_Skin[v];
                        float w0 = Math.Max(0f, SanitizeFloat(sk.weight[0]));
                        float w1 = Math.Max(0f, SanitizeFloat(sk.weight[1]));
                        float w2 = Math.Max(0f, SanitizeFloat(sk.weight[2]));
                        float w3 = Math.Max(0f, SanitizeFloat(sk.weight[3]));
                        float sum = w0 + w1 + w2 + w3;
                        if (sum > 1e-6f)
                        {
                            float inv = 1f / sum;
                            w0 *= inv; w1 *= inv; w2 *= inv; w3 *= inv;
                        }
                        else
                        {
                            w0 = 1f; w1 = w2 = w3 = 0f;
                        }

                        int MapBone(int li) => (li >= 0 && li < localToGlobalBone.Length) ? localToGlobalBone[li] : rootBoneIdx;
                        remappedIndices[v * 4 + 0] = (ushort)Math.Clamp(MapBone(sk.boneIndex[0]), 0, ushort.MaxValue);
                        remappedIndices[v * 4 + 1] = (ushort)Math.Clamp(MapBone(sk.boneIndex[1]), 0, ushort.MaxValue);
                        remappedIndices[v * 4 + 2] = (ushort)Math.Clamp(MapBone(sk.boneIndex[2]), 0, ushort.MaxValue);
                        remappedIndices[v * 4 + 3] = (ushort)Math.Clamp(MapBone(sk.boneIndex[3]), 0, ushort.MaxValue);

                        normWeights[v * 4 + 0] = w0;
                        normWeights[v * 4 + 1] = w1;
                        normWeights[v * 4 + 2] = w2;
                        normWeights[v * 4 + 3] = w3;
                    }
                    for (int i = 0; i < remappedIndices.Length; i++) bw.Write(remappedIndices[i]);
                    for (int i = 0; i < normWeights.Length; i++) bw.Write(normWeights[i]);
                }

                // Indices (u32)
                for (int i = 0; i < indices.Count; i++) bw.Write(indices[i]);

                // Check the GMDL v1 fixed-width payload before emitting any sparse blend shapes.
                int stride = 12 + 8 * uvArrays.Count + (hasNormals ? 12 : 0) + (hasTangents ? 16 : 0)
                    + (hasColors ? 4 : 0) + (hasSkin ? 24 : 0);
                if (fs.Position != 32L + (long)vertCount * stride + 4L * indices.Count)
                    throw new InvalidDataException("GMDL vertex and index payload size mismatch.");

                // BlendShapes: u32 nameLen, utf8 name, u32 sparseCount, sparseCount * (u32 vertIdx, f32 dx, dy, dz, dnx, dny, dnz)
                foreach (var (bsName, deltas) in blendShapeData)
                {
                    long deltaOffset = fs.Position;
                    var nameBytes = Encoding.UTF8.GetBytes(bsName);
                    bw.Write((uint)nameBytes.Length);
                    bw.Write(nameBytes);
                    bw.Write((uint)deltas.Count);
                    foreach (var d in deltas)
                    {
                        bw.Write(d.vidx);
                        bw.Write(d.dx); bw.Write(d.dy); bw.Write(d.dz);
                        bw.Write(d.dnx); bw.Write(d.dny); bw.Write(d.dnz);
                    }
                    blendShapesMeta.Add(new
                    {
                        name = bsName,
                        deltaOffset = deltaOffset,
                        deltaCount = deltas.Count
                    });
                }
            }

            string meshDisplayName = !string.IsNullOrEmpty(item.go?.Name) ? item.go.Name : (mesh.m_Name ?? $"Mesh_{meshesMeta.Count}");
            meshesMeta.Add(new
            {
                name = meshDisplayName,
                binFile = relBin,
                vertexCount = vertCount,
                uvChannels = uvArrays.Count,
                hasNormals = hasNormals,
                hasTangents = hasTangents,
                hasColors = hasColors,
                hasSkin = hasSkin,
                rootBoneIndex = rootBoneIdx,
                submeshes = submeshesMeta,
                blendShapes = blendShapesMeta
            });

            totalVerts += vertCount;
            totalTris += indices.Count / 3;
            totalBlendShapes += blendShapeData.Count;
        }

        if (meshesMeta.Count == 0 || totalTris == 0 || float.IsInfinity(minX))
            throw new InvalidDataException($"No valid geometry for {entry.Id}.");

        Program.Stage = "package metadata";
        // Write skeleton.json
        var bonesOut = new List<object>(boneTransforms.Count);
        for (int i = 0; i < boneTransforms.Count; i++)
        {
            var t = boneTransforms[i];
            t.m_GameObject.TryGet(out var g);
            bonesOut.Add(new
            {
                index = i,
                name = g?.Name ?? $"Bone_{i}",
                parentIndex = boneParents[i],
                localPosition = new[] { SanitizeFloat(t.m_LocalPosition.X), SanitizeFloat(t.m_LocalPosition.Y), SanitizeFloat(t.m_LocalPosition.Z) },
                localRotation = new[] { SanitizeFloat(t.m_LocalRotation.X), SanitizeFloat(t.m_LocalRotation.Y), SanitizeFloat(t.m_LocalRotation.Z), SanitizeFloat(t.m_LocalRotation.W) },
                localScale = new[] { SanitizeFloat(t.m_LocalScale.X), SanitizeFloat(t.m_LocalScale.Y), SanitizeFloat(t.m_LocalScale.Z) },
                bindPose = boneBindPoses[i]
            });
        }
        WriteJson(outDir, "skeleton.json", new { bones = bonesOut });
        WriteJson(outDir, "materials.json", materialsOut);

        // Write model.json
        var modelDoc = new
        {
            formatVersion = 1,
            game,
            id = entry.Id,
            name = entry.Name,
            category = entry.Category,
            sourcePath = entry.Container,
            coordinateSystem = "unity_lh_yup_meters",
            boundsMin = new[] { minX, minY, minZ },
            boundsMax = new[] { maxX, maxY, maxZ },
            skeletonFile = "skeleton.json",
            materialsFile = "materials.json",
            meshes = meshesMeta
        };
        WriteJson(outDir, "model.json", modelDoc);

        sw.Stop();
        Console.WriteLine($"[Extract] Done in {sw.Elapsed.TotalSeconds:F2}s");
        Console.WriteLine($"  Meshes={meshesMeta.Count} Verts={totalVerts:N0} Tris={totalTris:N0} Bones={bonesOut.Count} BlendShapes={totalBlendShapes} Materials={materialsOut.Count} Textures={texKeyToFile.Count}");
    }

    private static void WriteJson(string outDir, string name, object data)
    {
        using var file = new FileStream(Path.Combine(outDir, name), FileMode.CreateNew, FileAccess.Write);
        using var writer = new StreamWriter(file);
        writer.Write(JsonConvert.SerializeObject(data, Formatting.Indented));
    }

    private static string ExportTexture2D(
        Texture2D tex,
        string texturesDir,
        Dictionary<(SerializedFile, long), string> texKeyToFile)
    {
        var key = (tex.assetsFile, tex.m_PathID);
        if (texKeyToFile.TryGetValue(key, out var existing))
            return existing;

        // Filenames are local ordinals, never paths or device names from assets.
        string fname = $"{texKeyToFile.Count}.png";
        Program.Stage = "texture decode";
        using var ms = tex.ConvertToStream(ImageFormat.Png, flip: true);
        if (ms == null || ms.Length == 0)
            throw new InvalidDataException($"Cannot decode {tex.m_Name} ({tex.m_TextureFormat}).");
        Program.Stage = "texture write";
        using var file = new FileStream(Path.Combine(texturesDir, fname), FileMode.CreateNew, FileAccess.Write);
        ms.WriteTo(file);
        Program.Stage = "mesh export";
        return texKeyToFile[key] = $"textures/{fname}";
    }

    private static string ResolveShaderName(Material mat, Dictionary<long, string> shaderMap)
    {
        if (mat.m_Shader.TryGet(out var sh) && !string.IsNullOrEmpty(sh.Name))
            return sh.Name;
        if (shaderMap != null && mat.m_Shader.m_PathID != 0 && shaderMap.TryGetValue(mat.m_Shader.m_PathID, out var mapped))
            return mapped;
        return $"UnknownShader(file={mat.m_Shader.m_FileID},pid={mat.m_Shader.m_PathID})";
    }

    private static (string[] keywords, int renderQueue, Dictionary<string, string> stringTags) ReadMaterialExtras(Material mat)
    {
        var keywords = Array.Empty<string>();
        int renderQueue = -1;
        var tags = new Dictionary<string, string>();
        try
        {
            var r = mat.reader;
            r.Reset();
            // NamedObject: m_Name
            r.ReadAlignedString();
            // m_Shader PPtr
            _ = new PPtr<Shader>(r);
            // Unity 2019.4 (5.0..2021.2): m_ShaderKeywords is space-separated aligned string
            string kwStr = r.ReadAlignedString();
            if (!string.IsNullOrWhiteSpace(kwStr))
                keywords = kwStr.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            _ = r.ReadUInt32(); // m_LightmapFlags
            _ = r.ReadBoolean(); // m_EnableInstancingVariants
            r.AlignStream();
            renderQueue = r.ReadInt32(); // m_CustomRenderQueue
            int tagCnt = r.ReadInt32();
            if (tagCnt >= 0 && tagCnt < 256)
            {
                for (int i = 0; i < tagCnt; i++)
                {
                    string k = r.ReadAlignedString();
                    string v = r.ReadAlignedString();
                    tags[k] = v;
                }
            }
        }
        catch { }
        return (keywords, renderQueue, tags);
    }

    private static string ClassifyShader(string gameShader, string matName)
    {
        var s = (gameShader ?? "").ToLowerInvariant();
        var m = (matName ?? "").ToLowerInvariant();
        if (s.Contains("stencil clear") || s.Contains("stencil mask") || s.Contains("facemask") || m.Contains("facemask") || m.Contains("face_mask")) return "character_stencil_mask";
        if (s.Contains("eyeshadow") || m.Contains("eyeshadow") || m.Contains("_pupil") || m.EndsWith("pupil")) return "character_eye";
        if (s.Contains("characterface") || m.Contains("_face") || m.EndsWith("face") || m.Contains("_brow") || m.EndsWith("brow")) return "character_face";
        if (s.Contains("characterhair") || m.Contains("_hair") || m.EndsWith("hair")) return "character_hair";
        if (s.Contains("transparent") || s.Contains("charactertransparent") || s.Contains("glass")) return "character_transparent";
        if (s.Contains("character") || s.Contains("avatar") || s.Contains("monster") || m.Contains("_body") || m.Contains("_dress") || m.Contains("_leather")) return "character_body";
        return "prop_pbr_toon";
    }

    private static string DetermineBlendMode(string game, string gameShader, string shaderClass, Dictionary<string, float> floats, int renderQueue, Dictionary<string, string> tags)
    {
        if (tags.TryGetValue("RenderType", out var rt) && !string.IsNullOrEmpty(rt))
        {
            if (rt.Contains("Transparent", StringComparison.OrdinalIgnoreCase)) return "Transparent";
            if (rt.Contains("Cutout", StringComparison.OrdinalIgnoreCase) || rt.Contains("AlphaTest", StringComparison.OrdinalIgnoreCase)) return "Cutout";
        }
        if (shaderClass == "character_transparent" || (gameShader ?? "").Contains("Transparent", StringComparison.OrdinalIgnoreCase))
            return "Transparent";
        if (renderQueue >= 2900) return "Transparent";
        if (renderQueue >= 2400 && renderQueue < 2900) return "Cutout";
        if (game == "genshin")
        {
            // Explicit SrcAlpha/OneMinusSrcAlpha materials (e.g. translucent ribbons/veils) stay transparent.
            if (floats.TryGetValue("_SrcBlendMode", out var sb) && floats.TryGetValue("_DstBlendMode", out var db) &&
                (int)MathF.Round(sb) == 5 && (int)MathF.Round(db) == 10)
                return "Transparent";
            // Genshin _MainTexAlphaUse: 0 = unused, 1 = AlphaTest, 2 = emission mask, 3 = blush mask.
            if (floats.TryGetValue("_MainTexAlphaUse", out var alphaUse))
                return (int)MathF.Round(alphaUse) == 1 ? "Cutout" : "Opaque";
        }
        if (floats.TryGetValue("_EnableAlphaCutoff", out var ac) && ac > 0.5f) return "Cutout";
        if (floats.TryGetValue("_Surface", out var surf) && surf > 0.5f) return "Transparent";
        return "Opaque";
    }

    private static string DetermineCullMode(Dictionary<string, float> floats)
    {
        if (floats.TryGetValue("_DrawBackFace", out var dbf) && dbf > 0.5f) return "Off";
        if (floats.TryGetValue("_CullMode", out var cm) || floats.TryGetValue("_Cull", out cm))
        {
            int c = (int)MathF.Round(cm);
            return c switch { 0 => "Off", 1 => "Front", _ => "Back" };
        }
        return "Back";
    }

    private static (string role, bool srgb) ClassifyTextureSlot(string slotName, string texName)
    {
        var sl = (slotName ?? "").ToLowerInvariant();
        var tn = (texName ?? "").ToLowerInvariant();
        if (sl == "_maintex" || sl == "_basemap" || sl.Contains("albedo") || sl.Contains("color") || tn.Contains("_color"))
            return ("albedo", true);
        if (sl.Contains("ramp") || tn.Contains("ramp"))
            return ("ramp", true);
        if (sl.Contains("lightmap") || tn.Contains("lightmap"))
            return ("lightmap", false);
        if (sl.Contains("facemap") || tn.Contains("facemap"))
            return ("facemap", false);
        if (sl.Contains("stocking") || tn.Contains("stocking"))
            return ("stocking", false);
        if (sl.Contains("normal") || sl.Contains("bump") || tn.Contains("_normal"))
            return ("normal", false);
        if (sl.Contains("matcap") || tn.Contains("matcap"))
            return ("matcap", true);
        if (sl.Contains("emission") || sl.Contains("emissive"))
            return ("emission", true);
        if (sl.Contains("mask") || sl.Contains("sdf") || sl.Contains("expression") || sl.Contains("metal"))
            return ("mask", false);
        return ("other", false);
    }

    private static Transform FindRoot(Transform t)
    {
        while (t != null && t.m_Father.TryGet(out var parent))
            t = parent;
        return t;
    }

    private static System.Numerics.Matrix4x4 ComposeTRS(Vector3 p, Quaternion q, Vector3 s)
    {
        var mq = System.Numerics.Matrix4x4.CreateFromQuaternion(new System.Numerics.Quaternion(q.X, q.Y, q.Z, q.W));
        var ms = System.Numerics.Matrix4x4.CreateScale(s.X, s.Y, s.Z);
        var mt = System.Numerics.Matrix4x4.CreateTranslation(p.X, p.Y, p.Z);
        // Row-vector convention: v' = v * S * R * T
        return ms * mq * mt;
    }

    private static float[] MatrixToRowMajor16(Matrix4x4 m)
    {
        // AnimeStudio Matrix4x4 stores columns in M0*, M1*, M2*, M3* (translation sits in M30, M31, M32).
        // Transpose to Unity Matrix4x4 row-major layout where translation sits in column 3 (indices 3, 7, 11).
        return new[]
        {
            SanitizeFloat(m.M00), SanitizeFloat(m.M10), SanitizeFloat(m.M20), SanitizeFloat(m.M30),
            SanitizeFloat(m.M01), SanitizeFloat(m.M11), SanitizeFloat(m.M21), SanitizeFloat(m.M31),
            SanitizeFloat(m.M02), SanitizeFloat(m.M12), SanitizeFloat(m.M22), SanitizeFloat(m.M32),
            SanitizeFloat(m.M03), SanitizeFloat(m.M13), SanitizeFloat(m.M23), SanitizeFloat(m.M33)
        };
    }

    private static float[] NumericsRowVecToUnityRowMajor16(System.Numerics.Matrix4x4 m)
    {
        // System.Numerics stores translation in M41, M42, M43 (row-vector convention = transpose of Unity column-vector matrix).
        // Transpose so translation sits in column 3 (indices 3, 7, 11) matching Unity Matrix4x4 row-major!
        return new[]
        {
            SanitizeFloat(m.M11), SanitizeFloat(m.M21), SanitizeFloat(m.M31), SanitizeFloat(m.M41),
            SanitizeFloat(m.M12), SanitizeFloat(m.M22), SanitizeFloat(m.M32), SanitizeFloat(m.M42),
            SanitizeFloat(m.M13), SanitizeFloat(m.M23), SanitizeFloat(m.M33), SanitizeFloat(m.M43),
            SanitizeFloat(m.M14), SanitizeFloat(m.M24), SanitizeFloat(m.M34), SanitizeFloat(m.M44)
        };
    }

    private static System.Numerics.Matrix4x4 UnityRowMajor16ToNumericsRowVec(float[] u) =>
        new System.Numerics.Matrix4x4(
            u[0], u[4], u[8],  u[12],
            u[1], u[5], u[9],  u[13],
            u[2], u[6], u[10], u[14],
            u[3], u[7], u[11], u[15]);

    private static float MaxAbsDiffFromIdentity(System.Numerics.Matrix4x4 m)
    {
        float d = 0f;
        float[] v = {
            m.M11 - 1f, m.M12, m.M13, m.M14,
            m.M21, m.M22 - 1f, m.M23, m.M24,
            m.M31, m.M32, m.M33 - 1f, m.M34,
            m.M41, m.M42, m.M43, m.M44 - 1f
        };
        for (int i = 0; i < v.Length; i++)
        {
            float a = MathF.Abs(v[i]);
            if (a > d) d = a;
        }
        return d;
    }

    private static float SanitizeFloat(float f) => (float.IsNaN(f) || float.IsInfinity(f)) ? 0f : f;

    private static byte FloatToByte(float f) => (byte)Math.Clamp((int)MathF.Round(SanitizeFloat(f) * 255f), 0, 255);

    private static void WriteSlice(string srcPath, uint off, uint sz, string dstPath)
    {
        using var fs = new FileStream(srcPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (sz == 0 || (long)off + sz > fs.Length)
            throw new InvalidDataException($"Invalid bundle slice in {srcPath}.");
        fs.Position = off;
        using var dst = new FileStream(dstPath, FileMode.CreateNew, FileAccess.Write);
        var buffer = new byte[81920];
        while (sz > 0)
        {
            int n = (int)Math.Min(sz, (uint)buffer.Length);
            fs.ReadExactly(buffer, 0, n);
            dst.Write(buffer, 0, n);
            sz -= (uint)n;
        }
    }
}
