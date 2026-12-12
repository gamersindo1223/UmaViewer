using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Gallop.StoryStill;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Renders 2D Spine story still prefabs (<c>story/still/*</c>) into a self-contained <see cref="Texture2D"/>
/// by decoding Spine 3.7/3.8 <c>.atlas</c> and binary <c>.skel</c> assets, evaluating the initial skin and
/// frame-0 animation pose (<c>base</c>, <c>chara</c>, <c>eye_idle</c>, <c>mouth_close</c>, etc.), and
/// compositing all slots into an offscreen <see cref="RenderTexture"/>.
/// </summary>
public static class StoryStillRenderer
{
    public const int DefaultMaxDimension = 1560;
    public const int ThumbnailMaxDimension = 520;

    sealed class AtlasPage
    {
        public string Name;
        public float Width;
        public float Height;
        public Texture2D Texture;
        public bool PremultipliedAlpha;
    }

    sealed class AtlasRegion
    {
        public string Name;
        public AtlasPage Page;
        public bool Rotate;
        public int X, Y;
        public int Width, Height;
        public int OriginalWidth, OriginalHeight;
        public int OffsetX, OffsetY;
    }

    sealed class BoneData
    {
        public string Name;
        public int Parent;
        public float Rotation;
        public float X, Y;
        public float ScaleX = 1f, ScaleY = 1f;
        public float ShearX, ShearY;
        public int TransformMode;
    }

    sealed class BonePose
    {
        public float X, Y, Rotation, ScaleX, ScaleY, ShearX, ShearY;
        public float A, B, WorldX;
        public float C, D, WorldY;
    }

    sealed class SlotData
    {
        public string Name;
        public int BoneIndex;
        public Color Color = Color.white;
        public string AttachmentName;
        public int BlendMode;
    }

    abstract class AttachmentData
    {
        public string Name;
        public string Path;
        public Color Color = Color.white;
    }

    sealed class RegionAttachmentData : AttachmentData
    {
        public float X, Y, Rotation, ScaleX = 1f, ScaleY = 1f, Width, Height;
    }

    sealed class MeshAttachmentData : AttachmentData
    {
        public int VertexCount;
        public float[] RegionUVs;
        public int[] Triangles;
        public bool Weighted;
        public float[] Vertices;
        public int[] Bones;
    }

    sealed class LinkedMeshRef
    {
        public MeshAttachmentData Mesh;
        public string SkinName;
        public int SlotIndex;
        public string ParentName;
    }

    sealed class SkinData
    {
        public string Name;
        public readonly Dictionary<(int slot, string name), AttachmentData> Attachments
            = new Dictionary<(int, string), AttachmentData>();
    }

    sealed class EventDef
    {
        public bool HasAudio;
    }

    sealed class AnimationFrameZero
    {
        public readonly Dictionary<int, string> SlotAttachments = new Dictionary<int, string>();
        public readonly Dictionary<int, Color> SlotColors = new Dictionary<int, Color>();
        public readonly Dictionary<int, float> BoneRotations = new Dictionary<int, float>();
        public readonly Dictionary<int, Vector2> BoneTranslations = new Dictionary<int, Vector2>();
        public readonly Dictionary<int, Vector2> BoneScales = new Dictionary<int, Vector2>();
        public List<(int slot, int offset)> DrawOrderOffsets;
    }

    sealed class ParsedSkeleton
    {
        public float Width;
        public float Height;
        public float Scale;
        public readonly List<BoneData> Bones = new List<BoneData>();
        public readonly List<SlotData> Slots = new List<SlotData>();
        public readonly Dictionary<string, SkinData> Skins = new Dictionary<string, SkinData>(StringComparer.Ordinal);
        public readonly Dictionary<string, AnimationFrameZero> Animations = new Dictionary<string, AnimationFrameZero>(StringComparer.Ordinal);
    }

    sealed class DrawCall
    {
        public Texture2D Texture;
        public int BlendMode;
        public bool PremultipliedAlpha;
        public Vector3[] Vertices;
        public Vector2[] UVs;
        public Color[] Colors;
        public int[] Triangles;
        public bool IsBaseLayer;
    }

    public static bool TryRenderPrefab(GameObject prefab, int maxDimension, out Texture2D output, out string error)
    {
        output = null;
        error = null;
        if (prefab == null)
        {
            error = "Null story still prefab.";
            return false;
        }

        try
        {
            var animations = CollectAnimations(prefab, out var baseSet);
            if (animations.Count == 0)
            {
                var spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>(true);
                if (spriteRenderer != null && spriteRenderer.sprite != null && spriteRenderer.sprite.texture != null)
                {
                    output = BlitTextureCopy(spriteRenderer.sprite.texture, maxDimension);
                    return output != null;
                }
                error = "Story still prefab contains no Spine SkeletonAnimation components.";
                return false;
            }

            var draws = new List<DrawCall>();
            Bounds baseBounds = default;
            bool hasBaseBounds = false;
            Bounds allBounds = default;
            bool hasAllBounds = false;
            float fallbackWidth = 0f, fallbackHeight = 0f;

            Matrix4x4 rootWorldToLocal = prefab.transform.worldToLocalMatrix;
            for (int i = 0; i < animations.Count; i++)
            {
                var anim = animations[i];
                if (anim == null || !IsActiveUnderRoot(anim.transform, prefab.transform) || anim.skeletonDataAsset == null)
                    continue;

                var dataAsset = anim.skeletonDataAsset;
                if (dataAsset.skeletonJSON == null || dataAsset.skeletonJSON.bytes == null || dataAsset.skeletonJSON.bytes.Length == 0)
                    continue;

                var regions = ParseAtlases(dataAsset.atlasAssets);
                if (regions.Count == 0) continue;

                float scale = dataAsset.scale > 0f ? dataAsset.scale : 0.01f;
                var skeleton = ParseBinarySkeleton(dataAsset.skeletonJSON.bytes, scale);
                if (skeleton.Width > 0f && skeleton.Height > 0f && fallbackWidth <= 0f)
                {
                    fallbackWidth = skeleton.Width * scale;
                    fallbackHeight = skeleton.Height * scale;
                }

                bool isBase = baseSet.Contains(anim) ||
                    (dataAsset.name != null && dataAsset.name.IndexOf("_base", StringComparison.OrdinalIgnoreCase) >= 0) ||
                    string.Equals(anim._animationName, "base", StringComparison.OrdinalIgnoreCase);

                Matrix4x4 localMatrix = rootWorldToLocal * anim.transform.localToWorldMatrix;
                BuildSkeletonDraws(skeleton, regions, anim, localMatrix, isBase, draws,
                    ref baseBounds, ref hasBaseBounds, ref allBounds, ref hasAllBounds);
            }

            if (draws.Count == 0 || !hasAllBounds)
            {
                error = "Story still produced no drawable Spine attachments.";
                return false;
            }

            Bounds viewBounds = hasBaseBounds ? baseBounds : allBounds;
            if (viewBounds.size.x < 1e-4f || viewBounds.size.y < 1e-4f)
            {
                float w = fallbackWidth > 0f ? fallbackWidth : 15.6f;
                float h = fallbackHeight > 0f ? fallbackHeight : 9.6f;
                viewBounds = new Bounds(viewBounds.center, new Vector3(w, h, 1f));
            }

            int limit = Mathf.Clamp(maxDimension, 64, 2048);
            float aspect = viewBounds.size.x / Mathf.Max(1e-4f, viewBounds.size.y);
            int targetW, targetH;
            if (aspect >= 1f)
            {
                targetW = limit;
                targetH = Mathf.Max(1, Mathf.RoundToInt(limit / aspect));
            }
            else
            {
                targetH = limit;
                targetW = Mathf.Max(1, Mathf.RoundToInt(limit * aspect));
            }

            output = RasterizeDraws(draws, viewBounds, targetW, targetH, prefab.name);
            if (output == null)
            {
                error = "Failed to rasterize story still shader pass.";
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            error = "Story still decode failed: " + ex.Message;
            return false;
        }
    }

    static List<SkeletonAnimation> CollectAnimations(GameObject prefab, out HashSet<SkeletonAnimation> baseSet)
    {
        baseSet = new HashSet<SkeletonAnimation>();
        var ordered = new List<SkeletonAnimation>();
        var seen = new HashSet<SkeletonAnimation>();
        var player = prefab.GetComponentInChildren<StoryStillPlayer>(true);
        if (player != null)
        {
            if (player.BaseSpineList != null)
                foreach (var c in player.BaseSpineList)
                    if (c != null && c.Skeleton != null) baseSet.Add(c.Skeleton);

            void AddControllers(IEnumerable<StoryStillSpineController> list)
            {
                if (list == null) return;
                foreach (var ctrl in list)
                    if (ctrl != null && ctrl.Skeleton != null && seen.Add(ctrl.Skeleton))
                        ordered.Add(ctrl.Skeleton);
            }

            AddControllers(player.SpineList);
            AddControllers(player.BaseSpineList);
            AddControllers(player.CharaSpineList);
            AddControllers(player.EyeSpineList);
            AddControllers(player.MouthSpineList);
            AddControllers(player.EtceteraSpineList);
        }

        foreach (var skel in prefab.GetComponentsInChildren<SkeletonAnimation>(true))
            if (skel != null && seen.Add(skel))
                ordered.Add(skel);

        return ordered;
    }

    static bool IsActiveUnderRoot(Transform node, Transform root)
    {
        // Uninstantiated AssetBundle prefab assets are not in a scene, so activeInHierarchy is false
        // even when every GameObject in the prefab has activeSelf == true.
        for (var current = node; current != null && current != root; current = current.parent)
        {
            if (!current.gameObject.activeSelf) return false;
        }
        return node != null;
    }

    static Dictionary<string, AtlasRegion> ParseAtlases(AtlasAssetBase[] atlasAssets)
    {
        var map = new Dictionary<string, AtlasRegion>(StringComparer.Ordinal);
        if (atlasAssets == null) return map;
        foreach (var baseAsset in atlasAssets)
        {
            var spineAtlas = baseAsset as SpineAtlasAsset;
            if (spineAtlas == null || spineAtlas.atlasFile == null || string.IsNullOrEmpty(spineAtlas.atlasFile.text))
                continue;
            ParseAtlasText(spineAtlas.atlasFile.text, spineAtlas.materials, map);
        }
        return map;
    }

    static void ParseAtlasText(string text, Material[] materials, Dictionary<string, AtlasRegion> output)
    {
        using var reader = new StringReader(text);
        AtlasPage currentPage = null;
        int pageIndex = 0;
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            string trimmed = line.Trim();
            if (trimmed.Length == 0)
            {
                currentPage = null;
                continue;
            }

            if (currentPage == null)
            {
                Texture2D tex = FindPageTexture(trimmed, pageIndex, materials, out bool isPmaPage);
                currentPage = new AtlasPage
                {
                    Name = trimmed,
                    Texture = tex,
                    Width = tex != null ? tex.width : 2048f,
                    Height = tex != null ? tex.height : 2048f,
                    PremultipliedAlpha = isPmaPage
                };
                pageIndex++;
                while ((line = reader.ReadLine()) != null)
                {
                    string header = line.Trim();
                    if (header.Length == 0) { currentPage = null; break; }
                    int colon = header.IndexOf(':');
                    if (colon < 0)
                    {
                        ReadRegionBlock(reader, header, currentPage, output);
                        break;
                    }
                    string key = header.Substring(0, colon).Trim();
                    string val = header.Substring(colon + 1).Trim();
                    if (string.Equals(key, "size", StringComparison.OrdinalIgnoreCase) && TryParsePair(val, out int pw, out int ph))
                    {
                        currentPage.Width = pw;
                        currentPage.Height = ph;
                    }
                }
            }
            else if (!trimmed.Contains(":"))
            {
                ReadRegionBlock(reader, trimmed, currentPage, output);
            }
        }
    }

    static void ReadRegionBlock(StringReader reader, string regionName, AtlasPage page, Dictionary<string, AtlasRegion> output)
    {
        var region = new AtlasRegion { Name = regionName, Page = page };
        while (true)
        {
            int peek = reader.Peek();
            if (peek < 0) break;
            char ch = (char)peek;
            if (ch != ' ' && ch != '\t') break;
            string propLine = reader.ReadLine();
            if (propLine == null) break;
            int colon = propLine.IndexOf(':');
            if (colon < 0) continue;
            string key = propLine.Substring(0, colon).Trim();
            string val = propLine.Substring(colon + 1).Trim();
            if (string.Equals(key, "rotate", StringComparison.OrdinalIgnoreCase))
                region.Rotate = string.Equals(val, "true", StringComparison.OrdinalIgnoreCase) || val == "90";
            else if (string.Equals(key, "xy", StringComparison.OrdinalIgnoreCase) && TryParsePair(val, out int rx, out int ry))
            { region.X = rx; region.Y = ry; }
            else if (string.Equals(key, "size", StringComparison.OrdinalIgnoreCase) && TryParsePair(val, out int sw, out int sh))
            { region.Width = sw; region.Height = sh; }
            else if (string.Equals(key, "orig", StringComparison.OrdinalIgnoreCase) && TryParsePair(val, out int ow, out int oh))
            { region.OriginalWidth = ow; region.OriginalHeight = oh; }
            else if (string.Equals(key, "offset", StringComparison.OrdinalIgnoreCase) && TryParsePair(val, out int ox, out int oy))
            { region.OffsetX = ox; region.OffsetY = oy; }
        }
        if (region.OriginalWidth == 0) region.OriginalWidth = region.Width;
        if (region.OriginalHeight == 0) region.OriginalHeight = region.Height;
        if (page.Texture != null && !output.ContainsKey(regionName))
            output[regionName] = region;
    }

    static Texture2D FindPageTexture(string pageFileName, int pageIndex, Material[] materials, out bool isPremultipliedAlpha)
    {
        isPremultipliedAlpha = false;
        if (materials == null || materials.Length == 0) return null;
        string stem = Path.GetFileNameWithoutExtension(pageFileName);
        foreach (var mat in materials)
        {
            if (mat == null) continue;
            var tex = (mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : mat.mainTexture) as Texture2D;
            if (tex != null && string.Equals(tex.name, stem, StringComparison.OrdinalIgnoreCase))
            {
                isPremultipliedAlpha = IsPremultipliedAtlasMaterial(mat);
                return tex;
            }
        }
        if (pageIndex >= 0 && pageIndex < materials.Length && materials[pageIndex] != null)
        {
            var mat = materials[pageIndex];
            var tex = (mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : mat.mainTexture) as Texture2D;
            if (tex != null)
            {
                isPremultipliedAlpha = IsPremultipliedAtlasMaterial(mat);
                return tex;
            }
        }
        foreach (var mat in materials)
        {
            if (mat == null) continue;
            var tex = (mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : mat.mainTexture) as Texture2D;
            if (tex != null)
            {
                isPremultipliedAlpha = IsPremultipliedAtlasMaterial(mat);
                return tex;
            }
        }
        return null;
    }

    static bool IsPremultipliedAtlasMaterial(Material mat)
    {
        if (mat == null || mat.shader == null) return false;
        // Gallop/2D/StoryStill/* uses straight-alpha atlas textures (non-zero RGB bleed at alpha=0).
        // Only genuine Spine PMA shaders (e.g. Spine/Skeleton) store premultiplied-alpha textures.
        string shaderName = mat.shader.name ?? string.Empty;
        return shaderName.StartsWith("Spine/", StringComparison.OrdinalIgnoreCase);
    }

    static bool TryParsePair(string value, out int a, out int b)
    {
        a = 0; b = 0;
        var parts = value.Split(',');
        return parts.Length >= 2
            && int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out a)
            && int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out b);
    }

    static void BuildSkeletonDraws(
        ParsedSkeleton skeleton,
        Dictionary<string, AtlasRegion> regions,
        SkeletonAnimation component,
        Matrix4x4 componentTransform,
        bool isBaseLayer,
        List<DrawCall> draws,
        ref Bounds baseBounds,
        ref bool hasBaseBounds,
        ref Bounds allBounds,
        ref bool hasAllBounds)
    {
        AnimationFrameZero anim = null;
        if (!string.IsNullOrEmpty(component._animationName))
            skeleton.Animations.TryGetValue(component._animationName, out anim);

        var poses = EvaluateWorldBones(skeleton.Bones, anim, component.initialFlipX, component.initialFlipY);
        SkinData activeSkin = null;
        if (!string.IsNullOrEmpty(component.initialSkinName))
            skeleton.Skins.TryGetValue(component.initialSkinName, out activeSkin);
        skeleton.Skins.TryGetValue("default", out var defaultSkin);

        int slotCount = skeleton.Slots.Count;
        var drawOrder = BuildDrawOrder(slotCount, anim?.DrawOrderOffsets);

        for (int orderIdx = 0; orderIdx < drawOrder.Length; orderIdx++)
        {
            int slotIndex = drawOrder[orderIdx];
            if (slotIndex < 0 || slotIndex >= slotCount) continue;
            var slot = skeleton.Slots[slotIndex];
            // StoryStillSkeletonModifierAsset.ApplyMaterials (0x48CF560 / 0x48D7240) strips all "mask*" slots.
            if (!string.IsNullOrEmpty(slot.Name) && slot.Name.StartsWith("mask", StringComparison.OrdinalIgnoreCase))
                continue;

            string attachmentName = slot.AttachmentName;
            if (anim != null && anim.SlotAttachments.TryGetValue(slotIndex, out string overrideAttachment))
                attachmentName = overrideAttachment;
            if (string.IsNullOrEmpty(attachmentName)) continue;

            Color slotColor = slot.Color;
            if (anim != null && anim.SlotColors.TryGetValue(slotIndex, out Color overrideColor))
                slotColor = overrideColor;
            if (slotColor.a <= 0.001f) continue;

            AttachmentData attachment = null;
            if (activeSkin != null) activeSkin.Attachments.TryGetValue((slotIndex, attachmentName), out attachment);
            if (attachment == null && defaultSkin != null) defaultSkin.Attachments.TryGetValue((slotIndex, attachmentName), out attachment);
            if (attachment == null) continue;

            string regionKey = string.IsNullOrEmpty(attachment.Path) ? attachment.Name : attachment.Path;
            if (!regions.TryGetValue(regionKey, out var region) || region.Page?.Texture == null)
                continue;
            // 1x1 blank placeholder regions in Uma face atlases (e.g. normal/ear1 when unused).
            if (region.Width <= 1 && region.Height <= 1 && region.OriginalWidth <= 1 && region.OriginalHeight <= 1)
                continue;

            Color tint = slotColor * attachment.Color;
            if (tint.a <= 0.001f) continue;

            Vector3[] verts;
            Vector2[] uvs;
            int[] tris;
            if (attachment is RegionAttachmentData regionAtt)
            {
                BuildRegionGeometry(regionAtt, region, poses[slot.BoneIndex], componentTransform, out verts, out uvs, out tris);
            }
            else if (attachment is MeshAttachmentData meshAtt)
            {
                BuildMeshGeometry(meshAtt, region, poses, slot.BoneIndex, componentTransform, out verts, out uvs, out tris);
            }
            else continue;

            if (verts == null || verts.Length == 0 || tris == null || tris.Length == 0) continue;

            bool isPma = region.Page.PremultipliedAlpha;
            Color finalColor = isPma
                ? new Color(tint.r * tint.a, tint.g * tint.a, tint.b * tint.a, tint.a)
                : tint;
            var colors = new Color[verts.Length];
            for (int c = 0; c < colors.Length; c++) colors[c] = finalColor;

            for (int v = 0; v < verts.Length; v++)
            {
                if (!hasAllBounds) { allBounds = new Bounds(verts[v], Vector3.zero); hasAllBounds = true; }
                else allBounds.Encapsulate(verts[v]);

                if (isBaseLayer)
                {
                    if (!hasBaseBounds) { baseBounds = new Bounds(verts[v], Vector3.zero); hasBaseBounds = true; }
                    else baseBounds.Encapsulate(verts[v]);
                }
            }

            draws.Add(new DrawCall
            {
                Texture = region.Page.Texture,
                BlendMode = slot.BlendMode,
                PremultipliedAlpha = isPma,
                Vertices = verts,
                UVs = uvs,
                Colors = colors,
                Triangles = tris,
                IsBaseLayer = isBaseLayer
            });
        }
    }

    static int[] BuildDrawOrder(int slotCount, List<(int slot, int offset)> offsets)
    {
        var order = new int[slotCount];
        for (int i = 0; i < slotCount; i++) order[i] = i;
        if (offsets == null || offsets.Count == 0) return order;

        for (int i = 0; i < slotCount; i++) order[i] = -1;
        var unchanged = new int[slotCount - offsets.Count];
        int originalIndex = 0, unchangedIndex = 0;
        foreach (var item in offsets)
        {
            while (originalIndex != item.slot && originalIndex < slotCount)
            {
                if (unchangedIndex < unchanged.Length) unchanged[unchangedIndex++] = originalIndex;
                originalIndex++;
            }
            int dest = originalIndex + item.offset;
            if (dest >= 0 && dest < slotCount) order[dest] = originalIndex;
            originalIndex++;
        }
        while (originalIndex < slotCount)
        {
            if (unchangedIndex < unchanged.Length) unchanged[unchangedIndex++] = originalIndex;
            originalIndex++;
        }
        for (int i = slotCount - 1; i >= 0; i--)
            if (order[i] == -1 && unchangedIndex > 0)
                order[i] = unchanged[--unchangedIndex];
        return order;
    }

    static BonePose[] EvaluateWorldBones(List<BoneData> bones, AnimationFrameZero anim, bool flipX, bool flipY)
    {
        var poses = new BonePose[bones.Count];
        float sxRoot = flipX ? -1f : 1f;
        float syRoot = flipY ? -1f : 1f;

        for (int i = 0; i < bones.Count; i++)
        {
            var b = bones[i];
            float x = b.X;
            float y = b.Y;
            float rot = b.Rotation;
            float sx = b.ScaleX;
            float sy = b.ScaleY;
            if (anim != null)
            {
                if (anim.BoneTranslations.TryGetValue(i, out Vector2 tr)) { x += tr.x; y += tr.y; }
                if (anim.BoneRotations.TryGetValue(i, out float dr)) rot += dr;
                if (anim.BoneScales.TryGetValue(i, out Vector2 sc)) { sx *= sc.x; sy *= sc.y; }
            }

            var pose = new BonePose { X = x, Y = y, Rotation = rot, ScaleX = sx, ScaleY = sy, ShearX = b.ShearX, ShearY = b.ShearY };
            float la = CosDeg(rot + b.ShearX) * sx;
            float lb = CosDeg(rot + 90f + b.ShearY) * sy;
            float lc = SinDeg(rot + b.ShearX) * sx;
            float ld = SinDeg(rot + 90f + b.ShearY) * sy;

            if (b.Parent < 0 || b.Parent >= i)
            {
                pose.A = la * sxRoot;
                pose.B = lb * sxRoot;
                pose.C = lc * syRoot;
                pose.D = ld * syRoot;
                pose.WorldX = x * sxRoot;
                pose.WorldY = y * syRoot;
            }
            else
            {
                var p = poses[b.Parent];
                pose.WorldX = p.A * x + p.B * y + p.WorldX;
                pose.WorldY = p.C * x + p.D * y + p.WorldY;
                pose.A = p.A * la + p.B * lc;
                pose.B = p.A * lb + p.B * ld;
                pose.C = p.C * la + p.D * lc;
                pose.D = p.C * lb + p.D * ld;
            }
            poses[i] = pose;
        }
        return poses;
    }

    static void BuildRegionGeometry(RegionAttachmentData att, AtlasRegion reg, BonePose bone, Matrix4x4 rootTransform,
        out Vector3[] verts, out Vector2[] uvs, out int[] tris)
    {
        // RegionAttachment.UpdateOffset (0x1EAA930).
        float localX2 = att.Width * 0.5f;
        float localY2 = att.Height * 0.5f;
        float localX = -localX2;
        float localY = -localY2;
        if (reg.OriginalWidth != 0 && reg.OriginalHeight != 0)
        {
            localX += (reg.OffsetX / (float)reg.OriginalWidth) * att.Width;
            localY += (reg.OffsetY / (float)reg.OriginalHeight) * att.Height;
            localX2 -= ((reg.OriginalWidth - reg.OffsetX - reg.Width) / (float)reg.OriginalWidth) * att.Width;
            localY2 -= ((reg.OriginalHeight - reg.OffsetY - reg.Height) / (float)reg.OriginalHeight) * att.Height;
        }
        localX *= att.ScaleX;
        localY *= att.ScaleY;
        localX2 *= att.ScaleX;
        localY2 *= att.ScaleY;

        float cos = CosDeg(att.Rotation);
        float sin = SinDeg(att.Rotation);
        float cX = localX * cos + att.X;
        float cY = localY * cos + att.Y;
        float cX2 = localX2 * cos + att.X;
        float cY2 = localY2 * cos + att.Y;
        float sX = localX * sin;
        float sY = localY * sin;
        float sX2 = localX2 * sin;
        float sY2 = localY2 * sin;

        // 0: BL, 1: TL, 2: TR, 3: BR
        var ox = new Vector2[4];
        ox[0] = new Vector2(cX - sY, cY + sX);
        ox[1] = new Vector2(cX - sY2, cY2 + sX);
        ox[2] = new Vector2(cX2 - sY2, cY2 + sX2);
        ox[3] = new Vector2(cX2 - sY, cY + sX2);

        verts = new Vector3[4];
        for (int i = 0; i < 4; i++)
        {
            float wx = ox[i].x * bone.A + ox[i].y * bone.B + bone.WorldX;
            float wy = ox[i].x * bone.C + ox[i].y * bone.D + bone.WorldY;
            verts[i] = rootTransform.MultiplyPoint3x4(new Vector3(wx, wy, 0f));
        }

        float texW = Mathf.Max(1f, reg.Page.Width);
        float texH = Mathf.Max(1f, reg.Page.Height);
        int packedW = reg.Rotate ? reg.Height : reg.Width;
        int packedH = reg.Rotate ? reg.Width : reg.Height;
        float uL = reg.X / texW;
        float uR = (reg.X + packedW) / texW;
        float vT = 1f - (reg.Y / texH);
        float vB = 1f - ((reg.Y + packedH) / texH);

        uvs = new Vector2[4];
        if (reg.Rotate)
        {
            uvs[0] = new Vector2(uR, vB);
            uvs[1] = new Vector2(uL, vB);
            uvs[2] = new Vector2(uL, vT);
            uvs[3] = new Vector2(uR, vT);
        }
        else
        {
            uvs[0] = new Vector2(uL, vB);
            uvs[1] = new Vector2(uL, vT);
            uvs[2] = new Vector2(uR, vT);
            uvs[3] = new Vector2(uR, vB);
        }

        tris = new[] { 0, 1, 2, 2, 3, 0 };
    }

    static void BuildMeshGeometry(MeshAttachmentData att, AtlasRegion reg, BonePose[] bones, int slotBoneIndex,
        Matrix4x4 rootTransform, out Vector3[] verts, out Vector2[] uvs, out int[] tris)
    {
        int vc = att.VertexCount;
        verts = new Vector3[vc];
        if (!att.Weighted)
        {
            var bone = bones[slotBoneIndex];
            for (int i = 0; i < vc; i++)
            {
                float vx = att.Vertices[i * 2];
                float vy = att.Vertices[i * 2 + 1];
                float wx = vx * bone.A + vy * bone.B + bone.WorldX;
                float wy = vx * bone.C + vy * bone.D + bone.WorldY;
                verts[i] = rootTransform.MultiplyPoint3x4(new Vector3(wx, wy, 0f));
            }
        }
        else
        {
            int bIdx = 0, wIdx = 0;
            for (int i = 0; i < vc; i++)
            {
                int boneCount = att.Bones[bIdx++];
                float wx = 0f, wy = 0f;
                for (int b = 0; b < boneCount; b++)
                {
                    var bone = bones[att.Bones[bIdx++]];
                    float vx = att.Vertices[wIdx];
                    float vy = att.Vertices[wIdx + 1];
                    float weight = att.Vertices[wIdx + 2];
                    wIdx += 3;
                    wx += (vx * bone.A + vy * bone.B + bone.WorldX) * weight;
                    wy += (vx * bone.C + vy * bone.D + bone.WorldY) * weight;
                }
                verts[i] = rootTransform.MultiplyPoint3x4(new Vector3(wx, wy, 0f));
            }
        }

        // MeshAttachment.UpdateUVs (0x1EA9580).
        float texW = Mathf.Max(1f, reg.Page.Width);
        float texH = Mathf.Max(1f, reg.Page.Height);
        int packedW = reg.Rotate ? reg.Height : reg.Width;
        int packedH = reg.Rotate ? reg.Width : reg.Height;
        float u = reg.X / texW;
        float v = reg.Y / texH;
        float u2 = (reg.X + packedW) / texW;
        float v2 = (reg.Y + packedH) / texH;

        uvs = new Vector2[vc];
        if (reg.Rotate)
        {
            float scaleW = reg.Width / Mathf.Max(1e-6f, v2 - v);
            float scaleH = reg.Height / Mathf.Max(1e-6f, u2 - u);
            float uOrigin = u - ((reg.OriginalHeight - reg.OffsetY - reg.Height) / scaleH);
            float vOrigin = v - ((reg.OriginalWidth - reg.OffsetX - reg.Width) / scaleW);
            float uSpan = reg.OriginalHeight / scaleH;
            float vSpan = reg.OriginalWidth / scaleW;
            for (int i = 0; i < vc; i++)
            {
                float ru = att.RegionUVs[i * 2];
                float rv = att.RegionUVs[i * 2 + 1];
                float outU = uOrigin + rv * uSpan;
                float outVSpine = vOrigin + vSpan - ru * vSpan;
                uvs[i] = new Vector2(outU, 1f - outVSpine);
            }
        }
        else
        {
            float scaleW = reg.Width / Mathf.Max(1e-6f, u2 - u);
            float scaleH = reg.Height / Mathf.Max(1e-6f, v2 - v);
            float uOrigin = u - (reg.OffsetX / scaleW);
            float vOrigin = v - ((reg.OriginalHeight - reg.OffsetY - reg.Height) / scaleH);
            float uSpan = reg.OriginalWidth / scaleW;
            float vSpan = reg.OriginalHeight / scaleH;
            for (int i = 0; i < vc; i++)
            {
                float ru = att.RegionUVs[i * 2];
                float rv = att.RegionUVs[i * 2 + 1];
                float outU = uOrigin + ru * uSpan;
                float outVSpine = vOrigin + rv * vSpan;
                uvs[i] = new Vector2(outU, 1f - outVSpine);
            }
        }

        tris = att.Triangles;
    }

    static Texture2D RasterizeDraws(List<DrawCall> draws, Bounds bounds, int width, int height, string name)
    {
        Shader shader = Resources.Load<Shader>("UI/StoryStillSpine")
            ?? Shader.Find("Hidden/UmaViewer/StoryStillSpine")
            ?? Shader.Find("Sprites/Default");
        if (shader == null) return null;

        var material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        var mesh = new Mesh { hideFlags = HideFlags.HideAndDontSave };
        var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
        var previousRt = RenderTexture.active;

        try
        {
            RenderTexture.active = rt;
            GL.PushMatrix();
            try
            {
                GL.Clear(true, true, new Color(0f, 0f, 0f, 0f));
                // renderIntoTexture: false keeps Y+ up in ReadPixels output across both D3D11 and OpenGL.
                GL.LoadProjectionMatrix(GL.GetGPUProjectionMatrix(
                    Matrix4x4.Ortho(bounds.min.x, bounds.max.x, bounds.min.y, bounds.max.y, -100f, 100f), false));
                GL.modelview = Matrix4x4.identity;

                for (int i = 0; i < draws.Count; i++)
                {
                    var d = draws[i];
                    ConfigureBlend(material, d.BlendMode, d.PremultipliedAlpha);
                    material.mainTexture = d.Texture;
                    if (!material.SetPass(0)) continue;

                    mesh.Clear();
                    mesh.vertices = d.Vertices;
                    mesh.uv = d.UVs;
                    mesh.colors = d.Colors;
                    mesh.triangles = d.Triangles;
                    Graphics.DrawMeshNow(mesh, Matrix4x4.identity);
                }
            }
            finally
            {
                GL.PopMatrix();
            }

            var result = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = name + "_Rendered",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            result.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
            result.Apply(false, false);
            return result;
        }
        finally
        {
            RenderTexture.active = previousRt;
            RenderTexture.ReleaseTemporary(rt);
            DestroyImmediateSafe(mesh);
            DestroyImmediateSafe(material);
        }
    }

    static void ConfigureBlend(Material mat, int spineBlendMode, bool pma)
    {
        if (mat.HasProperty("_PremultiplyInput"))
            mat.SetFloat("_PremultiplyInput", pma ? 0f : 1f);
        if (!mat.HasProperty("_SrcBlend") || !mat.HasProperty("_DstBlend")) return;
        // When _PremultiplyInput == 1, the fragment shader converts straight-alpha texels into
        // premultiplied RGBA, so all four Spine blend modes use exact premultiplied blend factors.
        BlendMode src, dst;
        switch (spineBlendMode)
        {
            case 1: // Additive
                src = BlendMode.One;
                dst = BlendMode.One;
                break;
            case 2: // Multiply
                src = BlendMode.DstColor;
                dst = BlendMode.OneMinusSrcAlpha;
                break;
            case 3: // Screen
                src = BlendMode.One;
                dst = BlendMode.OneMinusSrcColor;
                break;
            default: // Normal
                src = BlendMode.One;
                dst = BlendMode.OneMinusSrcAlpha;
                break;
        }
        mat.SetFloat("_SrcBlend", (float)src);
        mat.SetFloat("_DstBlend", (float)dst);
    }

    static Texture2D BlitTextureCopy(Texture2D source, int maxDimension)
    {
        if (source == null) return null;
        int limit = Mathf.Clamp(maxDimension, 64, 2048);
        float scale = Mathf.Min(1f, limit / (float)Mathf.Max(source.width, source.height));
        int w = Mathf.Max(1, Mathf.RoundToInt(source.width * scale));
        int h = Mathf.Max(1, Mathf.RoundToInt(source.height * scale));
        var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
        var prev = RenderTexture.active;
        try
        {
            Graphics.Blit(source, rt);
            RenderTexture.active = rt;
            var copy = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = source.name + "_Copy" };
            copy.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
            copy.Apply(false, false);
            return copy;
        }
        finally
        {
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
        }
    }

    static void DestroyImmediateSafe(UnityEngine.Object obj)
    {
        if (!obj) return;
        if (Application.isPlaying) UnityEngine.Object.Destroy(obj);
        else UnityEngine.Object.DestroyImmediate(obj);
    }

    static float CosDeg(float deg) => Mathf.Cos(deg * Mathf.Deg2Rad);
    static float SinDeg(float deg) => Mathf.Sin(deg * Mathf.Deg2Rad);

    // ===== Spine 3.7 / 3.8 Binary .skel Reader (SkeletonBinary 0x1EBC990 / 0x1EBA9D0 / 0x1EB6DD0) =====

    sealed class BinaryReaderState
    {
        readonly byte[] data;
        readonly float scale;
        int pos;
        public readonly List<LinkedMeshRef> LinkedMeshes = new List<LinkedMeshRef>();

        public BinaryReaderState(byte[] bytes, float scale)
        {
            data = bytes;
            this.scale = scale;
        }

        public byte ReadByte() => data[pos++];
        public sbyte ReadSByte() => unchecked((sbyte)data[pos++]);
        public bool ReadBoolean() => data[pos++] != 0;

        public int ReadInt()
        {
            int v = (data[pos] << 24) | (data[pos + 1] << 16) | (data[pos + 2] << 8) | data[pos + 3];
            pos += 4;
            return v;
        }

        public Color ReadColor()
        {
            float r = data[pos] / 255f;
            float g = data[pos + 1] / 255f;
            float b = data[pos + 2] / 255f;
            float a = data[pos + 3] / 255f;
            pos += 4;
            return new Color(r, g, b, a);
        }

        public float ReadFloat()
        {
            uint raw = ((uint)data[pos] << 24) | ((uint)data[pos + 1] << 16) | ((uint)data[pos + 2] << 8) | data[pos + 3];
            pos += 4;
            return BitConverter.Int32BitsToSingle(unchecked((int)raw));
        }

        public int ReadVarint(bool optimizePositive)
        {
            int b = data[pos++];
            int result = b & 0x7F;
            if ((b & 0x80) != 0)
            {
                b = data[pos++];
                result |= (b & 0x7F) << 7;
                if ((b & 0x80) != 0)
                {
                    b = data[pos++];
                    result |= (b & 0x7F) << 14;
                    if ((b & 0x80) != 0)
                    {
                        b = data[pos++];
                        result |= (b & 0x7F) << 21;
                        if ((b & 0x80) != 0)
                            result |= data[pos++] << 28;
                    }
                }
            }
            return optimizePositive ? result : ((int)((uint)result >> 1) ^ -(result & 1));
        }

        public string ReadString()
        {
            int count = ReadVarint(true);
            if (count == 0) return null;
            if (count == 1) return string.Empty;
            int byteCount = count - 1;
            string s = Encoding.UTF8.GetString(data, pos, byteCount);
            pos += byteCount;
            return s;
        }

        public float[] ReadFloatArray(int n, float multiplier)
        {
            var arr = new float[n];
            for (int i = 0; i < n; i++) arr[i] = ReadFloat() * multiplier;
            return arr;
        }

        public int[] ReadShortArray()
        {
            int n = ReadVarint(true);
            var arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                arr[i] = (data[pos] << 8) | data[pos + 1];
                pos += 2;
            }
            return arr;
        }

        public void ReadCurve()
        {
            byte type = ReadByte();
            if (type == 2) // CURVE_BEZIER
            {
                pos += 16;
            }
        }

        public void ReadVertices(int vertexCount, out bool weighted, out float[] vertices, out int[] bones)
        {
            weighted = ReadBoolean();
            if (!weighted)
            {
                vertices = ReadFloatArray(vertexCount * 2, scale);
                bones = null;
                return;
            }
            var wList = new List<float>(vertexCount * 6);
            var bList = new List<int>(vertexCount * 3);
            for (int i = 0; i < vertexCount; i++)
            {
                int boneCount = ReadVarint(true);
                bList.Add(boneCount);
                for (int b = 0; b < boneCount; b++)
                {
                    bList.Add(ReadVarint(true));
                    wList.Add(ReadFloat() * scale);
                    wList.Add(ReadFloat() * scale);
                    wList.Add(ReadFloat());
                }
            }
            vertices = wList.ToArray();
            bones = bList.ToArray();
        }

        public AttachmentData ReadAttachment(int slotIndex, string defaultName, bool nonessential)
        {
            string name = ReadString() ?? defaultName;
            byte type = ReadByte();
            switch (type)
            {
                case 0: // Region
                {
                    string path = ReadString() ?? name;
                    float rot = ReadFloat();
                    float x = ReadFloat() * scale;
                    float y = ReadFloat() * scale;
                    float sx = ReadFloat();
                    float sy = ReadFloat();
                    float w = ReadFloat() * scale;
                    float h = ReadFloat() * scale;
                    Color col = ReadColor();
                    return new RegionAttachmentData
                    {
                        Name = name, Path = path, Color = col,
                        Rotation = rot, X = x, Y = y, ScaleX = sx, ScaleY = sy, Width = w, Height = h
                    };
                }
                case 1: // BoundingBox
                {
                    int vc = ReadVarint(true);
                    ReadVertices(vc, out _, out _, out _);
                    if (nonessential) ReadInt();
                    return null;
                }
                case 2: // Mesh
                {
                    string path = ReadString() ?? name;
                    Color col = ReadColor();
                    int vc = ReadVarint(true);
                    float[] uvs = ReadFloatArray(vc * 2, 1f);
                    int[] tris = ReadShortArray();
                    ReadVertices(vc, out bool weighted, out float[] verts, out int[] bones);
                    ReadVarint(true); // hullLength
                    if (nonessential)
                    {
                        ReadShortArray();
                        ReadFloat();
                        ReadFloat();
                    }
                    return new MeshAttachmentData
                    {
                        Name = name, Path = path, Color = col,
                        VertexCount = vc, RegionUVs = uvs, Triangles = tris,
                        Weighted = weighted, Vertices = verts, Bones = bones
                    };
                }
                case 3: // LinkedMesh
                {
                    string path = ReadString() ?? name;
                    Color col = ReadColor();
                    string skin = ReadString();
                    string parent = ReadString();
                    ReadBoolean(); // inheritDeform
                    if (nonessential) { ReadFloat(); ReadFloat(); }
                    var mesh = new MeshAttachmentData { Name = name, Path = path, Color = col };
                    LinkedMeshes.Add(new LinkedMeshRef { Mesh = mesh, SkinName = skin, SlotIndex = slotIndex, ParentName = parent });
                    return mesh;
                }
                case 4: // Path
                {
                    ReadBoolean();
                    ReadBoolean();
                    int vc = ReadVarint(true);
                    ReadVertices(vc, out _, out _, out _);
                    int lenCount = vc / 3;
                    for (int i = 0; i < lenCount; i++) ReadFloat();
                    if (nonessential) ReadInt();
                    return null;
                }
                case 5: // Point
                {
                    ReadFloat(); ReadFloat(); ReadFloat();
                    if (nonessential) ReadInt();
                    return null;
                }
                case 6: // Clipping
                {
                    ReadVarint(true);
                    int vc = ReadVarint(true);
                    ReadVertices(vc, out _, out _, out _);
                    if (nonessential) ReadInt();
                    return null;
                }
                default:
                    throw new InvalidDataException("Unsupported Spine attachment type: " + type);
            }
        }

        public SkinData ReadSkin(string skinName, bool nonessential)
        {
            int slotCount = ReadVarint(true);
            if (slotCount == 0) return null;
            var skin = new SkinData { Name = skinName };
            for (int i = 0; i < slotCount; i++)
            {
                int slotIndex = ReadVarint(true);
                int attCount = ReadVarint(true);
                for (int a = 0; a < attCount; a++)
                {
                    string entryName = ReadString();
                    var att = ReadAttachment(slotIndex, entryName, nonessential);
                    if (att != null) skin.Attachments[(slotIndex, entryName)] = att;
                }
            }
            return skin;
        }

        public AnimationFrameZero ReadAnimation(List<EventDef> events)
        {
            var anim = new AnimationFrameZero();
            // Slot timelines
            int slotTimelineCount = ReadVarint(true);
            for (int i = 0; i < slotTimelineCount; i++)
            {
                int slotIndex = ReadVarint(true);
                int timelineCount = ReadVarint(true);
                for (int t = 0; t < timelineCount; t++)
                {
                    byte timelineType = ReadByte();
                    int frameCount = ReadVarint(true);
                    if (timelineType == 0) // SLOT_ATTACHMENT
                    {
                        for (int f = 0; f < frameCount; f++)
                        {
                            float time = ReadFloat();
                            string attName = ReadString();
                            if (f == 0 || time <= 0f) anim.SlotAttachments[slotIndex] = attName;
                        }
                    }
                    else if (timelineType == 1) // SLOT_COLOR
                    {
                        for (int f = 0; f < frameCount; f++)
                        {
                            float time = ReadFloat();
                            Color col = ReadColor();
                            if (f == 0 || time <= 0f) anim.SlotColors[slotIndex] = col;
                            if (f < frameCount - 1) ReadCurve();
                        }
                    }
                    else if (timelineType == 2) // SLOT_TWO_COLOR
                    {
                        for (int f = 0; f < frameCount; f++)
                        {
                            float time = ReadFloat();
                            Color col = ReadColor();
                            ReadInt();
                            if (f == 0 || time <= 0f) anim.SlotColors[slotIndex] = col;
                            if (f < frameCount - 1) ReadCurve();
                        }
                    }
                }
            }

            // Bone timelines
            int boneTimelineCount = ReadVarint(true);
            for (int i = 0; i < boneTimelineCount; i++)
            {
                int boneIndex = ReadVarint(true);
                int timelineCount = ReadVarint(true);
                for (int t = 0; t < timelineCount; t++)
                {
                    byte timelineType = ReadByte();
                    int frameCount = ReadVarint(true);
                    if (timelineType == 0) // BONE_ROTATE
                    {
                        for (int f = 0; f < frameCount; f++)
                        {
                            float time = ReadFloat();
                            float deg = ReadFloat();
                            if (f == 0 || time <= 0f) anim.BoneRotations[boneIndex] = deg;
                            if (f < frameCount - 1) ReadCurve();
                        }
                    }
                    else if (timelineType == 1 || timelineType == 2 || timelineType == 3) // TRANSLATE / SCALE / SHEAR
                    {
                        float mult = timelineType == 1 ? scale : 1f;
                        for (int f = 0; f < frameCount; f++)
                        {
                            float time = ReadFloat();
                            float x = ReadFloat() * mult;
                            float y = ReadFloat() * mult;
                            if (f == 0 || time <= 0f)
                            {
                                if (timelineType == 1) anim.BoneTranslations[boneIndex] = new Vector2(x, y);
                                else if (timelineType == 2) anim.BoneScales[boneIndex] = new Vector2(x, y);
                            }
                            if (f < frameCount - 1) ReadCurve();
                        }
                    }
                }
            }

            // IK timelines
            int ikCount = ReadVarint(true);
            for (int i = 0; i < ikCount; i++)
            {
                ReadVarint(true);
                int frameCount = ReadVarint(true);
                for (int f = 0; f < frameCount; f++)
                {
                    ReadFloat(); ReadFloat(); ReadSByte(); ReadBoolean(); ReadBoolean();
                    if (f < frameCount - 1) ReadCurve();
                }
            }

            // Transform constraint timelines
            int tcCount = ReadVarint(true);
            for (int i = 0; i < tcCount; i++)
            {
                ReadVarint(true);
                int frameCount = ReadVarint(true);
                for (int f = 0; f < frameCount; f++)
                {
                    ReadFloat(); ReadFloat(); ReadFloat(); ReadFloat(); ReadFloat();
                    if (f < frameCount - 1) ReadCurve();
                }
            }

            // Path constraint timelines
            int pathCount = ReadVarint(true);
            for (int i = 0; i < pathCount; i++)
            {
                ReadVarint(true);
                int timelineCount = ReadVarint(true);
                for (int t = 0; t < timelineCount; t++)
                {
                    sbyte timelineType = ReadSByte();
                    int frameCount = ReadVarint(true);
                    if (timelineType == 0 || timelineType == 1)
                    {
                        for (int f = 0; f < frameCount; f++)
                        {
                            ReadFloat(); ReadFloat();
                            if (f < frameCount - 1) ReadCurve();
                        }
                    }
                    else if (timelineType == 2)
                    {
                        for (int f = 0; f < frameCount; f++)
                        {
                            ReadFloat(); ReadFloat(); ReadFloat();
                            if (f < frameCount - 1) ReadCurve();
                        }
                    }
                }
            }

            // Deform timelines
            int deformCount = ReadVarint(true);
            for (int i = 0; i < deformCount; i++)
            {
                ReadVarint(true); // skin index
                int slotCount = ReadVarint(true);
                for (int s = 0; s < slotCount; s++)
                {
                    ReadVarint(true); // slot index
                    int attCount = ReadVarint(true);
                    for (int a = 0; a < attCount; a++)
                    {
                        ReadString();
                        int frameCount = ReadVarint(true);
                        for (int f = 0; f < frameCount; f++)
                        {
                            ReadFloat();
                            int end = ReadVarint(true);
                            if (end != 0)
                            {
                                ReadVarint(true); // start
                                for (int v = 0; v < end; v++) ReadFloat();
                            }
                            if (f < frameCount - 1) ReadCurve();
                        }
                    }
                }
            }

            // DrawOrder timeline
            int drawOrderCount = ReadVarint(true);
            for (int f = 0; f < drawOrderCount; f++)
            {
                float time = ReadFloat();
                int offsetCount = ReadVarint(true);
                var offsets = new List<(int slot, int offset)>(offsetCount);
                for (int o = 0; o < offsetCount; o++)
                    offsets.Add((ReadVarint(true), ReadVarint(true)));
                if (f == 0 || time <= 0f) anim.DrawOrderOffsets = offsets;
            }

            // Event timeline
            int eventFrameCount = ReadVarint(true);
            for (int f = 0; f < eventFrameCount; f++)
            {
                ReadFloat();
                int eventIndex = ReadVarint(true);
                ReadVarint(false);
                ReadFloat();
                if (ReadBoolean()) ReadString();
                if (eventIndex >= 0 && eventIndex < events.Count && events[eventIndex].HasAudio)
                {
                    ReadFloat();
                    ReadFloat();
                }
            }
            return anim;
        }
    }

    static ParsedSkeleton ParseBinarySkeleton(byte[] bytes, float scale)
    {
        var reader = new BinaryReaderState(bytes, scale);
        var skel = new ParsedSkeleton { Scale = scale };

        reader.ReadString(); // hash
        string version = reader.ReadString();
        skel.Width = reader.ReadFloat();
        skel.Height = reader.ReadFloat();
        bool nonessential = reader.ReadBoolean();
        bool isOldVersion = version != null && version.StartsWith("3.6", StringComparison.Ordinal);
        if (nonessential)
        {
            reader.ReadFloat(); // fps
            reader.ReadString(); // imagesPath
            if (!isOldVersion) reader.ReadString(); // audioPath
        }

        int boneCount = reader.ReadVarint(true);
        for (int i = 0; i < boneCount; i++)
        {
            string name = reader.ReadString();
            int parent = i == 0 ? -1 : reader.ReadVarint(true);
            float rot = reader.ReadFloat();
            float x = reader.ReadFloat() * scale;
            float y = reader.ReadFloat() * scale;
            float sx = reader.ReadFloat();
            float sy = reader.ReadFloat();
            float shx = reader.ReadFloat();
            float shy = reader.ReadFloat();
            reader.ReadFloat(); // length
            int transformMode = reader.ReadVarint(true);
            if (nonessential) reader.ReadInt();
            skel.Bones.Add(new BoneData
            {
                Name = name, Parent = parent, Rotation = rot, X = x, Y = y,
                ScaleX = sx, ScaleY = sy, ShearX = shx, ShearY = shy, TransformMode = transformMode
            });
        }

        int slotCount = reader.ReadVarint(true);
        for (int i = 0; i < slotCount; i++)
        {
            string name = reader.ReadString();
            int bone = reader.ReadVarint(true);
            Color color = reader.ReadColor();
            reader.ReadInt(); // darkColor
            string attachment = reader.ReadString();
            int blend = reader.ReadVarint(true);
            skel.Slots.Add(new SlotData
            {
                Name = name, BoneIndex = bone, Color = color, AttachmentName = attachment, BlendMode = blend
            });
        }

        int ikCount = reader.ReadVarint(true);
        for (int i = 0; i < ikCount; i++)
        {
            reader.ReadString();
            reader.ReadVarint(true);
            int bc = reader.ReadVarint(true);
            for (int b = 0; b < bc; b++) reader.ReadVarint(true);
            reader.ReadVarint(true);
            reader.ReadFloat();
            reader.ReadSByte();
            reader.ReadBoolean(); reader.ReadBoolean(); reader.ReadBoolean();
        }

        int tcCount = reader.ReadVarint(true);
        for (int i = 0; i < tcCount; i++)
        {
            reader.ReadString();
            reader.ReadVarint(true);
            int bc = reader.ReadVarint(true);
            for (int b = 0; b < bc; b++) reader.ReadVarint(true);
            reader.ReadVarint(true);
            reader.ReadBoolean(); reader.ReadBoolean();
            for (int f = 0; f < 10; f++) reader.ReadFloat();
        }

        int pathCount = reader.ReadVarint(true);
        for (int i = 0; i < pathCount; i++)
        {
            reader.ReadString();
            reader.ReadVarint(true);
            int bc = reader.ReadVarint(true);
            for (int b = 0; b < bc; b++) reader.ReadVarint(true);
            reader.ReadVarint(true);
            reader.ReadVarint(true); reader.ReadVarint(true); reader.ReadVarint(true);
            for (int f = 0; f < 5; f++) reader.ReadFloat();
        }

        var defaultSkin = reader.ReadSkin("default", nonessential);
        if (defaultSkin != null) skel.Skins["default"] = defaultSkin;

        int skinCount = reader.ReadVarint(true);
        for (int i = 0; i < skinCount; i++)
        {
            string skinName = reader.ReadString();
            var skin = reader.ReadSkin(skinName, nonessential);
            if (skin != null && !string.IsNullOrEmpty(skinName))
                skel.Skins[skinName] = skin;
        }

        // Resolve LinkedMesh attachments from their parent MeshAttachment.
        foreach (var linked in reader.LinkedMeshes)
        {
            string sourceSkinName = string.IsNullOrEmpty(linked.SkinName) ? "default" : linked.SkinName;
            if (!skel.Skins.TryGetValue(sourceSkinName, out var sourceSkin)) continue;
            if (!sourceSkin.Attachments.TryGetValue((linked.SlotIndex, linked.ParentName), out var parentAtt)) continue;
            if (parentAtt is MeshAttachmentData parentMesh)
            {
                linked.Mesh.VertexCount = parentMesh.VertexCount;
                linked.Mesh.RegionUVs = parentMesh.RegionUVs;
                linked.Mesh.Triangles = parentMesh.Triangles;
                linked.Mesh.Weighted = parentMesh.Weighted;
                linked.Mesh.Vertices = parentMesh.Vertices;
                linked.Mesh.Bones = parentMesh.Bones;
            }
        }

        var events = new List<EventDef>();
        int eventCount = reader.ReadVarint(true);
        for (int i = 0; i < eventCount; i++)
        {
            reader.ReadString();
            reader.ReadVarint(false);
            reader.ReadFloat();
            reader.ReadString();
            string audioPath = null;
            if (!isOldVersion)
            {
                audioPath = reader.ReadString();
                if (audioPath != null) { reader.ReadFloat(); reader.ReadFloat(); }
            }
            events.Add(new EventDef { HasAudio = audioPath != null });
        }

        int animCount = reader.ReadVarint(true);
        for (int i = 0; i < animCount; i++)
        {
            string animName = reader.ReadString();
            var anim = reader.ReadAnimation(events);
            if (!string.IsNullOrEmpty(animName))
                skel.Animations[animName] = anim;
        }

        return skel;
    }
}
