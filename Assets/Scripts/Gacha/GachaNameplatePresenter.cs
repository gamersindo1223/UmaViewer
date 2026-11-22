using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AnimateToUnity;
using UnityEngine;

/// <summary>Native local nameplate. The session supplies seconds since play_name; this class owns no session/UI state.</summary>
public sealed class GachaNameplatePresenter : IDisposable
{
    readonly Camera camera;
    readonly AnLocalAssets local;
    readonly Action<string> warn;
    readonly Func<bool> landscape;
    readonly Dictionary<int, AnManualPlayer> banners = new Dictionary<int, AnManualPlayer>();
    readonly Dictionary<int, Texture> nameTextures = new Dictionary<int, Texture>();
    readonly HashSet<string> warnings = new HashSet<string>(StringComparer.Ordinal);
    readonly HashSet<int> unavailable = new HashSet<int>();
    GachaReplayEntry current;
    AnManualPlayer active;
    AnNativeFontSettings fontSettings;
    AnNativeUiLayout layout;
    AnCameraOverlay output;
    readonly Dictionary<ParticleSystemRenderer, Mesh> particleMeshes = new Dictionary<ParticleSystemRenderer, Mesh>();
    Font font;
    bool fontAttempted, disposed;

    public GachaNameplatePresenter(Camera camera, IReadOnlyDictionary<string, UmaDatabaseEntry> assets, Action<string> warn,
        Func<bool> landscape)
    {
        this.camera = camera != null ? camera : throw new ArgumentNullException(nameof(camera));
        this.landscape = landscape ?? throw new ArgumentNullException(nameof(landscape));
        local = new AnLocalAssets(assets); this.warn = warn;
    }
    public bool IsVisible => active?.Root != null && active.Root.activeSelf;
    public float ElapsedSeconds => active?.ElapsedSeconds ?? 0;
    public IReadOnlyCollection<int> UnavailableCards => unavailable;

    // ResourcePath literals + GachaCutContext utility 0x3206590.
    public static string ActionPath(int rarity) => "uianimation/flashcombine/action/gacha/fa_gacha_chara_name"
        + (rarity >= 3 ? "02" : rarity == 2 ? "01" : "00") + "_00";
    // ResourcePath.GetGachaCharaNameTexture 0x52A5F40, stringliterals.json.
    public static string NameTexturePath(int charaId, int rarity) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
        "gacha/charaname/rarity_{1}/gacha_chrname_{0:D4}_{1:D2}", charaId, rarity);

    /// <summary>Prepare local banners. False means unavailable entries; warnings explain why. Never downloads.</summary>
    public bool Prepare(IEnumerable<GachaReplayEntry> entries)
    {
        ThrowIfDisposed();
        if (entries == null) throw new ArgumentNullException(nameof(entries));
        bool complete = true;
        foreach (var entry in entries.Where(e => e != null).GroupBy(e => e.CardId).Select(g => g.First()))
        {
            if (nameTextures.ContainsKey(entry.CardId)) continue;
            try
            {
                int variant = entry.Rarity >= 3 ? 2 : entry.Rarity == 2 ? 1 : 0;
                var texture = local.Resolve(NameTexturePath(entry.CharaId, entry.Rarity));
                var action = local.Resolve(ActionPath(entry.Rarity));
                local.Preflight(texture); local.Preflight(action);
                if (!banners.ContainsKey(variant)) banners.Add(variant, LoadBanner(action));
                nameTextures.Add(entry.CardId, local.Single<Texture2D>(texture));
                unavailable.Remove(entry.CardId);
            }
            catch (Exception error)
            {
                complete = false; unavailable.Add(entry.CardId);
                Warn("Native nameplate unavailable for card " + entry.CardId + ": " + error.Message);
            }
        }
        return complete;
    }

    AnManualPlayer LoadBanner(UmaDatabaseEntry actionEntry)
    {
        GameObject actionPrefab = local.Single<GameObject>(actionEntry);
        var action = actionPrefab.GetComponent<Gallop.FlashActionPlayer>();
        if (action == null) throw new InvalidDataException("FlashActionPlayer did not deserialize in " + actionEntry.Name);
        GameObject flashPrefab = action._flashPrefab;
        if (flashPrefab == null && !string.IsNullOrEmpty(action._flashPrefabPath))
            flashPrefab = local.Single<GameObject>(local.Resolve(action._flashPrefabPath));
        if (flashPrefab == null) throw new InvalidDataException("Action has no native Flash prefab.");
        var root = flashPrefab.GetComponentInChildren<AnRoot>(true);
        if (root == null) throw new InvalidDataException("AnRoot missing: original AnimateToUnity carriers must be compiled into Plugins.");
        PrepareFont(root);
        if (layout == null) layout = AnNativeUiLayout.ReadGachaNameplate(Config.Instance.MainPath);
        if (output == null) output = new AnCameraOverlay(camera, AnNativeUiCameraSettings.ReadInstalled(Config.Instance.MainPath, "GachaMainView"));
        AnManualPlayer player = null;
        try
        {
            player = new AnManualPlayer(root, output.ProjectionCamera, font, fontSettings, Warn);
            player.BindActions(action, path => local.Single<GameObject>(local.Resolve(path)));
            foreach (var renderer in player.Root.GetComponentsInChildren<Renderer>(true)) renderer.forceRenderingOff = true;
            return player;
        }
        catch { player?.Dispose(); throw; }
    }
    void PrepareFont(AnRoot root)
    {
        if (fontAttempted) return;
        fontAttempted = true;
        try
        {
            fontSettings = AnNativeFontSettings.ReadInstalled(Config.Instance.MainPath);
            var title = root._parameter?._motionParameterGroup?._motionParameterList?
                .SelectMany(m => m._textParamList ?? new List<AnTextParameter>()).FirstOrDefault();
            if (title == null) return;
            var face = fontSettings.Find(title._fontName);
            if (face == null) throw new InvalidDataException("Native font mapping unavailable for " + title._fontName);
            // Existing viewer resource is byte-identical to installed Fonts/Dynamic01 and indexed font/dynamic01.otf
            // (SHA256 bc858152a949bac6f429f21fc59351a9773aaec529d4736aa045a30b33f73782, Nov05 decode).
            // This is not an arbitrary OS/UI font fallback.
            var fontEntry = local.Resolve("font/" + Path.GetFileName(face.Path).ToLowerInvariant() + ".otf");
            if (!File.Exists(fontEntry.Path)) throw new FileNotFoundException("Native title OTF is not local.");
            if (!fontSettings.MatchesNativeFont(face, fontEntry.Path))
                throw new InvalidDataException("Indexed OTF differs from the installed native font; refusing a stale mapping.");
#if UNITY_EDITOR
            string viewerFontPath = Path.Combine(Application.dataPath, "TextMesh Pro/Resources/Fonts & Materials", Path.GetFileName(fontEntry.Name));
            if (!fontSettings.MatchesNativeFont(face, viewerFontPath))
                throw new InvalidDataException("Viewer font bytes differ from the installed native font; refusing a substitute.");
#endif
            font = Resources.Load<Font>("Fonts & Materials/" + Path.GetFileNameWithoutExtension(fontEntry.Name));
            if (font == null) throw new InvalidDataException("Existing native-font resource unavailable.");
            if (!font.fontNames.Any(n => n.IndexOf("RodinWanpaku", StringComparison.OrdinalIgnoreCase) >= 0))
                throw new InvalidDataException("Viewer font identity does not match native RodinWanpaku.");
        }
        catch (Exception error)
        {
            font = null; fontSettings = null; fontAttempted = false;
            throw new InvalidDataException("Required native title font could not be prepared.", error);
        }
    }

    /// <summary>Zero starts native label 'in', not asset time zero. Evaluate on presentation frames including WaitTap.</summary>
    public void Show(GachaReplayEntry entry, float elapsedSeconds)
    {
        ThrowIfDisposed();
        if (entry == null) { Hide(); return; }
        if (float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds) || elapsedSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
        if (!nameTextures.TryGetValue(entry.CardId, out var texture))
        {
            Hide(); Warn("Native banner not prepared for card " + entry.CardId + ". Call Prepare before Show."); return;
        }
        int variant = entry.Rarity >= 3 ? 2 : entry.Rarity == 2 ? 1 : 0;
        AnManualPlayer next = banners[variant];
        if (active != next) { active?.Hide(); active = next; }
        if (current != entry)
        {
            active.SetNameTexture(texture);
            // Setup 0x3211A90 -> CardInfo.GetName 0x32ED0F0 uses category 5 verbatim, no added brackets.
            active.SetTitle(entry.TitleName ?? ""); current = entry;
            if (string.IsNullOrEmpty(entry.TitleName)) Warn("Native card title missing (text_data category 5): " + entry.CardId);
        }
        // GachaFlashActionHolder.CreateAdd 0x3205C30 selects the authored UI parent.
        // Parent/canvas units are independent of the Flash root's portrait reference size.
        output.BeginFrame(active.ReferenceSize);
        active.SetParentLayout(layout.Evaluate(new Vector2(camera.pixelWidth, camera.pixelHeight), landscape()));
        active.SetTime(elapsedSeconds);
        foreach (var renderer in active.Root.GetComponentsInChildren<Renderer>(true))
        {
            if (!renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
            if (renderer is ParticleSystemRenderer particle)
            {
                if (!particleMeshes.TryGetValue(particle, out var mesh))
                    particleMeshes.Add(particle, mesh = new Mesh { name = "Owned native banner particle snapshot" });
                particle.BakeMesh(mesh, output.ProjectionCamera,
                    ParticleSystemBakeMeshOptions.BakePosition | ParticleSystemBakeMeshOptions.BakeRotationAndScale);
                output.Add(mesh, particle.sharedMaterial, Matrix4x4.identity, particle.sortingLayerID, particle.sortingOrder);
            }
            else output.Add(renderer);
        }
        output.Visible = true;
    }
    public void SetTime(float elapsedSeconds) { ThrowIfDisposed(); if (current != null) Show(current, elapsedSeconds); }
    public void Hide() { if (output != null) output.Visible = false; active?.Hide(); active = null; current = null; }
    void Warn(string message) { if (warnings.Add(message)) warn?.Invoke(message); }
    void ThrowIfDisposed() { if (disposed) throw new ObjectDisposedException(nameof(GachaNameplatePresenter)); }
    public void Dispose()
    {
        if (disposed) return;
        disposed = true; Hide();
        output?.Dispose();
        foreach (var banner in banners.Values) banner.Dispose();
        foreach (var mesh in particleMeshes.Values)
            if (Application.isPlaying) UnityEngine.Object.Destroy(mesh); else UnityEngine.Object.DestroyImmediate(mesh);
        particleMeshes.Clear(); banners.Clear(); nameTextures.Clear(); local.Dispose();
    }

}
