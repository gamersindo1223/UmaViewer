using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live;
using UnityEngine;
using UnityEngine.UI;
using static UmaViewerPanelStyle;

public sealed partial class CustomModelsPanel
{
    readonly Dictionary<string, Texture> portraits = new Dictionary<string, Texture>();
    UmaViewerExternal.Cgss.Catalog cgssIcons;
    readonly List<(UmaUIContainer row, OfflineSlot model, string path, bool cached)> pendingPortraits = new();
    const int PortraitSize = 128;

    System.Threading.CancellationTokenSource previewJob;
    float previewAfter;

    void QueuePortrait(UmaUIContainer row, OfflineSlot sample, string game)
    {
        string path = null;
        if (IsPackage(game))
        {
            string key = sample == null ? CharacterImport.ModelId(row.name.Substring("Import_".Length))
                : sample.model.Substring(("local_" + game + "_").Length);
            // Imported folders are already named by the catalog ID digest. Local samples may not be.
            if (key.Length != 24 || !key.All(Uri.IsHexDigit)) key = CharacterImport.ModelId(sample.model);
            // Older cutout previews treated packed material masks as opacity. Keep the ZZZ cache.
            path = Path.Combine(CharacterImport.Cache(game), game == "zzz" ? "portraits" : "portraits-v2", key + ".rgba");
        }
        pendingPortraits.Add((row, sample, path, path != null && (portraits.ContainsKey(path) || File.Exists(path))));
    }

    void LateUpdate()
    {
        if (!second || !second.gameObject.activeInHierarchy || !ui || ui.LiveTime) return;
        bool idle = characters.velocity.sqrMagnitude <= 1 && importing == null;
        int next = -1, background = -1;
        for (int i = 0; i < pendingPortraits.Count; i++)
        {
            var item = pendingPortraits[i];
            if (!item.row || !item.row.isActiveAndEnabled) continue;
            if (item.row.Text.canvasRenderer.cull)
            {
                if (background < 0 && !item.cached) background = i;
                continue;
            }
            if (item.cached && LoadPortrait(item.row, item.path))
            {
                pendingPortraits.RemoveAt(i--);
                continue;
            }
            if (next < 0 || pendingPortraits[next].model == null && item.model != null) next = i;
        }
        // Fill the rest of the open list while idle, without selecting or publishing any models.
        if (!idle) return;
        if (next < 0)
        {
            if (background < 0 || previewJob != null || Time.unscaledTime < previewAfter) return;
            next = background;
        }
        var pending = pendingPortraits[next];
        if (pending.model == null && (previewJob != null || Time.unscaledTime < previewAfter)) return;
        if (!pending.cached && pending.path != null && LoadPortrait(pending.row, pending.path))
        {
            pendingPortraits.RemoveAt(next);
            return;
        }
        if (pending.model == null && !CharacterImport.PreviewMemoryAvailable())
        {
            previewAfter = Time.unscaledTime + 2;
            return;
        }
        pendingPortraits.RemoveAt(next);
        if (pending.model != null) Portrait(pending.row, pending.model, pending.path);
        else
        {
            string id = pending.row.name.Substring("Import_".Length);
            var entry = catalogOnly[currentGame].Find(e => e.id == id);
            if (entry.id != null) PreviewPackage(pending.row, currentGame.ToLowerInvariant(), id, entry.catalog, pending.path);
        }
    }

    bool LoadPortrait(UmaUIContainer row, string path)
    {
        if (!portraits.TryGetValue(path, out var image))
        {
            byte[] bytes;
            try
            {
                var file = new FileInfo(path);
                if (!file.Exists || file.Length != PortraitSize * PortraitSize * 4 || (file.Attributes & FileAttributes.ReparsePoint) != 0) return false;
                bytes = File.ReadAllBytes(path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { return false; }
            if (!HasPixels(bytes)) return false;
            var saved = new Texture2D(PortraitSize, PortraitSize, TextureFormat.RGBA32, false);
            saved.LoadRawTextureData(bytes);
            saved.Apply(false, true);
            portraits[path] = image = saved;
        }
        var initials = row.transform.Find("Initials");
        if (initials) initials.gameObject.SetActive(false);
        ShowPortrait(row, image, false);
        return true;
    }

    static bool HasPixels(byte[] bytes)
    {
        if (bytes.Length != PortraitSize * PortraitSize * 4) return false;
        for (int i = 3; i < bytes.Length; i += 4) if (bytes[i] != 0) return true;
        return false;
    }

    void CachePortrait(UmaUIContainer row, string path, GameObject model, Vector3 rotation)
    {
        var target = RenderTexture.GetTemporary(PortraitSize, PortraitSize, 24, RenderTextureFormat.ARGB32);
        var previous = RenderTexture.active;
        var saved = new Texture2D(PortraitSize, PortraitSize, TextureFormat.RGBA32, false);
        byte[] pixels;
        try
        {
            DrawPreview(model, rotation, target);
            RenderTexture.active = target;
            saved.ReadPixels(new Rect(0, 0, PortraitSize, PortraitSize), 0, 0);
            pixels = saved.GetRawTextureData();
            if (!HasPixels(pixels)) throw new InvalidDataException("Empty character portrait.");
            saved.Apply(false, true);
        }
        catch { Destroy(saved); throw; }
        finally { RenderTexture.active = previous; RenderTexture.ReleaseTemporary(target); }
        portraits[path] = saved;
        LoadPortrait(row, path);
        if (File.Exists(path)) return;
        var parent = new DirectoryInfo(Path.GetDirectoryName(path));
        for (var dir = parent; dir != null; dir = dir.Parent)
            if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException("Linked portrait folder.");
        parent.Create();
        string temporary = path + "." + Guid.NewGuid().ToString("N");
        var stream = File.Open(temporary, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (stream) stream.Write(pixels, 0, pixels.Length);
            if (!File.Exists(path)) File.Move(temporary, path);
        }
        finally { File.Delete(temporary); }
    }

    async void PreviewPackage(UmaUIContainer row, string key, string id, string catalog, string path)
    {
        var request = previewJob = new System.Threading.CancellationTokenSource();
        string scratch = null;
        GameObject model = null;
        try
        {
            var tools = CharacterImport.Tools;
            string data = Config.Instance.external_game_datapath[key];
            scratch = Path.Combine(Path.GetDirectoryName(path), ".preview-" + Guid.NewGuid().ToString("N"));
            var folder = await System.Threading.Tasks.Task.Run(() => CharacterImport.Prepare(tools, scratch, key, data, catalog, id, request.Token, preview: true));
            request.Token.ThrowIfCancellationRequested();
            if (!this || !row || !ui || ui.LiveTime) return;
            model = ExternalGmdl.Load(folder, key);
            var profile = new OfflineSlot();
            ExternalModelLibrary.Map(profile, model.transform, key);
            CachePortrait(row, path, model, profile.rotation);
        }
        catch (OperationCanceledException)
        {
            // A manual selection can preempt an icon without rebuilding this list.
            if (this && isActiveAndEnabled && row && row.transform.parent == characters.content && row.name == "Import_" + id)
                pendingPortraits.Add((row, null, path, false));
        }
        catch (Exception error)
        {
            if (!request.IsCancellationRequested && row) Debug.LogWarning($"Preview [{key}] {row.Name}: {error.Message}");
        }
        finally
        {
            if (model) ExternalGmdl.Release(model);
            if (scratch != null && Directory.Exists(scratch))
            {
                try { Directory.Delete(scratch, true); }
                catch (Exception error) { Debug.LogWarning("Preview cleanup: " + error.Message); }
            }
            previewJob = null;
            request.Dispose();
        }
    }

    void Portrait(UmaUIContainer row, OfflineSlot sample, string path = null)
    {
        var source = Details(sample);
        bool icon = sample.loadLocal != null && IsCgss(source.tag);
        string key = icon ? "cgss:" + source.characterId : sample.model;
        bool release = sample.loadLocal != null && !templates.ContainsKey(sample.model);
        try
        {
            if (!portraits.TryGetValue(key, out var texture))
            {
                if (icon) texture = cgssIcons?.Portrait(source.characterId);
                if (!texture)
                {
                    var prefab = OfflineLiveVisual.LoadPrefab(sample);
                    OfflineLiveVisual.ValidatePrefab(prefab);
                    if (path != null)
                    {
                        CachePortrait(row, path, prefab, sample.rotation);
                        return;
                    }
                    var target = new RenderTexture(256, 256, 24);
                    try { DrawPreview(prefab, sample.rotation, target); }
                    catch { Destroy(target); throw; }
                    texture = target;
                }
                portraits[key] = texture;
            }
            ShowPortrait(row, texture, sample.loadLocal == null);
        }
        catch (Exception error) { Debug.LogWarning($"Preview [{source.tag}] {source.characterName}: {error.Message}"); }
        finally { if (release) ReleaseTemplate(sample); }
    }

    static void ShowPortrait(UmaUIContainer row, Texture texture, bool banner)
    {
        var portrait = CreateRect("Portrait", row.Image.transform.parent);
        var image = portrait.gameObject.AddComponent<RawImage>();
        image.raycastTarget = false;
        image.texture = texture;
        if (banner)
        {
            Stretch(portrait);
            image.color = row.Image.color;
            image.uvRect = new Rect(.26f, .80f, .48f, .105f);
        }
        else
        {
            Place(portrait, 6, 3, 52, 52);
            row.Text.rectTransform.offsetMin = new Vector2(61, 1);
        }
    }

    // Draw the textured bind pose directly. Live camera masks and shader passes are not active in the picker.
    internal static void DrawPreview(GameObject model, Vector3 rotation, RenderTexture target)
    {
        var parts = model.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && !r.forceRenderingOff && r.gameObject.activeSelf).ToArray();
        // Runtime templates sit under an inactive root. Their renderer bounds can be empty and the raw mesh may be Z-up.
        bool bake = !model.activeSelf || (model.transform.parent && !model.activeInHierarchy);
        var baked = bake ? new Mesh() : null;
        try
        {
            Draw(parts, rotation, target, baked);
        }
        finally { if (baked) Destroy(baked); }
    }

    static void Draw(Renderer[] parts, Vector3 rotation, RenderTexture target, Mesh baked)
    {
        Mesh Geometry(Renderer part)
        {
            if (part is not SkinnedMeshRenderer skin) return part.GetComponent<MeshFilter>()?.sharedMesh;
            if (!baked) return skin.sharedMesh;
            skin.BakeMesh(baked);
            return baked;
        }
        // Detached props (e.g. Yi Xuan's bird) can put the face outside a whole-rig crop.
        var face = baked ? parts.FirstOrDefault(p => p.name == "Face" || p.name.EndsWith("_Face", StringComparison.OrdinalIgnoreCase)
            || p.name.EndsWith("_Face01", StringComparison.OrdinalIgnoreCase)) : null;
        var box = parts[0].bounds;
        if (face)
        {
            box = GeometryUtility.CalculateBounds(Geometry(face).vertices, face.localToWorldMatrix);
            // Genshin Gen-2 rigs split lower face (Face) and upper face/eyes (Face_Eye); frame both together.
            var faceEye = parts.FirstOrDefault(p => p.name == "Face_Eye");
            if (faceEye) box.Encapsulate(GeometryUtility.CalculateBounds(Geometry(faceEye).vertices, faceEye.localToWorldMatrix));
        }
        else foreach (var part in parts)
        {
            if (!baked) { box.Encapsulate(part.bounds); continue; }
            var bounds = GeometryUtility.CalculateBounds(Geometry(part).vertices, part.localToWorldMatrix);
            if (part == parts[0]) box = bounds;
            else box.Encapsulate(bounds);
        }
        bool closeup = face;
        float size = Mathf.Max(box.extents.x, box.extents.y) * (closeup ? 2f : 1.08f);
        // WuWa has one integrated mesh. Match the head and shoulder span, not accessory bounds.
        if (baked && !closeup && parts.FirstOrDefault() is SkinnedMeshRenderer body)
        {
            var bones = body.bones;
            var head = Array.Find(bones, t => t && t.name == "Bip001Head");
            var left = Array.Find(bones, t => t && t.name == "Bip001LUpperArm");
            var right = Array.Find(bones, t => t && t.name == "Bip001RUpperArm");
            if (head && left && right && left.position != right.position)
            {
                size = Vector3.Distance(left.position, right.position) * .75f;
                box.center = head.position + Vector3.up * (size / 3);
                closeup = true;
            }
        }
        if (!(size > 0) || float.IsInfinity(size)) throw new ArgumentException("Invalid preview bounds.");
        float depth = box.extents.magnitude + 1;
        var shader = Shader.Find("Unlit/Transparent Cutout");
        if (!shader || !shader.isSupported) throw new InvalidOperationException("Missing cutout preview shader.");
        var surface = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        var previous = RenderTexture.active;
        GL.PushMatrix();
        try
        {
            RenderTexture.active = target;
            GL.Clear(true, true, Color.clear);
            // GL.LoadProjectionMatrix already converts depth for the graphics API. Converting twice reverses occlusion on D3D11.
            // Preserve the upper-body framing for cached rigs without a separate face mesh.
            GL.LoadProjectionMatrix(baked && !closeup
                ? Matrix4x4.Ortho(-.32f * size, .32f * size, .30f * size, .94f * size, -depth, depth)
                : Matrix4x4.Ortho(-size, size, -size, size, -depth, depth));
            GL.modelview = Matrix4x4.Scale(new Vector3(-1, 1, 1)) * Matrix4x4.Rotate(Quaternion.Euler(rotation)) * Matrix4x4.Translate(-box.center);
            foreach (var part in parts)
            {
                var mesh = Geometry(part);
                if (!mesh) continue;
                var materials = part.sharedMaterials;
                for (int i = 0; i < mesh.subMeshCount; i++)
                {
                    var source = materials[Mathf.Min(i, materials.Length - 1)];
                    if (source.HasProperty("_ColorMask") && source.GetFloat("_ColorMask") == 0) continue;
                    if (source.shader.name == "UmaViewer/Offline/GMDL" ||
                        source.shader.name == "UmaViewer/Offline/Genshin" ||
                        (source.HasProperty("_EyeHighlight") && source.GetFloat("_EyeHighlight") > 0))
                    {
                        if (source.SetPass(0)) Graphics.DrawMeshNow(mesh, part.transform.localToWorldMatrix, i);
                        continue;
                    }
                    surface.mainTexture = source.mainTexture;
                    surface.SetFloat("_Cutoff", source.HasProperty("_Cutoff") ? source.GetFloat("_Cutoff") : 0);
                    if (surface.SetPass(0)) Graphics.DrawMeshNow(mesh, part.transform.localToWorldMatrix, i);
                }
            }
        }
        finally
        {
            GL.PopMatrix();
            RenderTexture.active = previous;
            if (Application.isPlaying) UnityEngine.Object.Destroy(surface);
            else UnityEngine.Object.DestroyImmediate(surface);
        }
    }
}
