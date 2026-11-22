using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using AnimateToUnity;
using UnityEngine;

/// <summary>Local SSR comment presenter. Owns no cut, audio, account, or session state.</summary>
public sealed class GachaCommentOverlay : IDisposable
{
    // ResourcePath.GetGachaCharaCommentTexturePath / GetGachaCharaCommentUIAnimPath
    // 0x52A5CE0/0x52A5DD0; Flash name from GachaCutInR3_1 (dump.cs) and asset index.
    public const string FlashPath = "uianimation/flash/gacha/pf_fl_gacha_chara_comment00";
    public const string CompanionPath = "uianimation/uiunityanimation/gacha/gacha_chara_comment00/gacha_chara_comment00";
    public const string FlashName = "pf_fl_gacha_chara_comment00";
    public static string CommentTexturePath(int cardId) => string.Format(CultureInfo.InvariantCulture,
        "gacha/comment/gacha_comment_{0:D6}", cardId);

    readonly Camera camera;
    readonly AnLocalAssets local;
    readonly Action<string> warn;
    readonly Dictionary<int, Texture> textures = new Dictionary<int, Texture>();
    readonly HashSet<int> unavailable = new HashSet<int>();
    readonly HashSet<string> warnings = new HashSet<string>(StringComparer.Ordinal);
    readonly List<(MeshRenderer renderer, Mesh mesh, MaterialPropertyBlock block)> planes
        = new List<(MeshRenderer, Mesh, MaterialPropertyBlock)>();
    AnManualPlayer flash;
    AnCameraOverlay output;
    AnCompanionPlayer companion;
    GachaReplayEntry current;
    double companionInAt;
    float startedAt, evaluatedAt, exitAt = float.PositiveInfinity;
    bool disposed;
    public bool IsVisible => current != null && output != null && output.Visible;
    public bool HasPendingStart => current != null && evaluatedAt < startedAt;
    public bool IsExiting => current != null && evaluatedAt >= exitAt;
    public bool IsExitComplete => IsExiting && companion.IsOutComplete;
    public float ExitDuration => companion?.OutDuration ?? 0;
    public float ExitStartedAt => exitAt;
    public float CompanionNormalizedTime => companion?.NormalizedTime ?? 0;
    public string CurrentLabel => flash?.RootSample.Label?._name;
    public IReadOnlyCollection<int> UnavailableCards => unavailable;

    public GachaCommentOverlay(Camera camera, IReadOnlyDictionary<string, UmaDatabaseEntry> assets, Action<string> warn)
    {
        this.camera = camera != null ? camera : throw new ArgumentNullException(nameof(camera));
        local = new AnLocalAssets(assets); this.warn = warn;
    }
    /// <summary>Preflight/load local SSR data; missing data fails closed and never downloads.</summary>
    public bool Prepare(IEnumerable<GachaReplayEntry> entries)
    {
        ThrowIfDisposed();
        if (entries == null) throw new ArgumentNullException(nameof(entries));
        bool complete = true;
        foreach (var entry in entries.Where(e => e != null && e.Rarity >= 3).GroupBy(e => e.CardId).Select(g => g.First()))
        {
            if (textures.ContainsKey(entry.CardId)) continue;
            try
            {
                var texture = local.Resolve(CommentTexturePath(entry.CardId)); local.Preflight(texture);
                if (flash == null) Load();
                textures.Add(entry.CardId, local.Single<Texture2D>(texture)); unavailable.Remove(entry.CardId);
            }
            catch (Exception error)
            {
                complete = false; unavailable.Add(entry.CardId);
                Warn("Native SSR comment unavailable for card " + entry.CardId + ": " + error.Message);
            }
        }
        return complete;
    }
    void Load()
    {
        var flashEntry = local.Resolve(FlashPath); var companionEntry = local.Resolve(CompanionPath);
        local.Preflight(flashEntry); local.Preflight(companionEntry);
        var source = local.Single<GameObject>(flashEntry).GetComponentInChildren<AnRoot>(true);
        if (source == null) throw new InvalidDataException("Native comment AnRoot missing (Plugins assembly identity required).");
        AnCameraOverlay nextOutput = null; AnManualPlayer nextFlash = null; AnCompanionPlayer nextCompanion = null;
        try
        {
            var settings = AnNativeUiCameraSettings.ReadInstalled(Config.Instance.MainPath, "GachaMainView");
            nextOutput = new AnCameraOverlay(camera, settings);
            nextFlash = new AnManualPlayer(source, nextOutput.ProjectionCamera, null, null, Warn, "in00");
            foreach (string label in new[] { "in00", "in", "in_end", "out", "end" }) nextFlash.GetRootLabel(label);
            // GachaFlashCharaComment.Update 0x3210510 starts the companion when this
            // authored locator becomes active; NOT at the cut frame or at Flash asset zero.
            if (!nextFlash.TryFirstRootVisibleTime("loc_unity_effect", "in", out companionInAt))
                throw new InvalidDataException("Native comment companion locator never activates.");
            int canvasLayer = settings.CanvasSortingLayer;
            if (!SortingLayer.layers.Any(layer => layer.id == canvasLayer))
            {
                Warn("Native comment canvas sorting layer is unavailable; mapped to the Flash UI layer. Cross-layer composition remains unverified.");
                canvasLayer = SortingLayer.NameToID(nextFlash.SortingLayerName);
            }
            var companionPrefab = local.Single<GameObject>(companionEntry);
            var animator = companionPrefab.GetComponentInChildren<Animator>(true);
            // Native bundle ImageCommon/Image references and AnimationClip bindings must survive
            // deserialization. Missing MonoScripts may be omitted by GetComponents, not returned null.
            var board = animator != null ? animator.transform.Find("board_gradation") : null;
            var white = animator != null ? animator.transform.Find("Img_white") : null;
            if (board == null || board.GetComponent<Gallop.ImageCommon>() == null
                || white == null || white.GetComponent<UnityEngine.UI.Image>() == null)
                throw new InvalidDataException("Native comment Image/ImageCommon bindings did not deserialize.");
            nextCompanion = new AnCompanionPlayer(companionPrefab, nextOutput,
                "chara_comment_in", "chara_comment_out", canvasLayer, settings.CanvasSortingOrder);
            foreach (var renderer in nextFlash.Root.GetComponentsInChildren<MeshRenderer>(true))
            {
                renderer.forceRenderingOff = true;
                planes.Add((renderer, renderer.GetComponent<MeshFilter>().sharedMesh, new MaterialPropertyBlock()));
            }
            output = nextOutput; flash = nextFlash; companion = nextCompanion;
        }
        catch { planes.Clear(); nextCompanion?.Dispose(); nextFlash?.Dispose(); nextOutput?.Dispose(); throw; }
    }

    /// <summary>Call once at the real Flash 'in' key; the caller supplies its presentation-clock event time.</summary>
    public bool PlayIn(GachaReplayEntry entry, float presentationSeconds)
    {
        ThrowIfDisposed(); CheckTime(presentationSeconds);
        Hide();
        if (entry == null || entry.Rarity < 3) return false;
        if (flash == null || !textures.TryGetValue(entry.CardId, out var texture))
        { Warn("Native SSR comment not prepared for card " + entry.CardId + "."); return false; }
        // Setup 0x3210220 binds both normal/add comment planes via SetTexture keepSize=true.
        if (flash.BindTexture("dum_comment00", texture) == 0)
        { Warn("Native SSR comment placeholder missing; no substitute geometry used."); return false; }
        current = entry; startedAt = presentationSeconds; exitAt = float.PositiveInfinity;
        flash.Reset("in"); companion.Reset(); SetTime(presentationSeconds); return true;
    }
    /// <summary>Call when the real WaitVoiceEnd is active AND its voice finished; keep the cut held until IsExitComplete.</summary>
    public void PlayOut(float presentationSeconds)
    {
        ThrowIfDisposed(); CheckTime(presentationSeconds);
        if (current == null || !float.IsPositiveInfinity(exitAt)) return;
        if (presentationSeconds < startedAt) throw new ArgumentOutOfRangeException(nameof(presentationSeconds));
        exitAt = presentationSeconds;
        // GachaFlashCharaComment.PlayAnimOut 0x320FE40 changes the root label and
        // Animator state together. Flash ending first is NOT the native completion gate.
        flash.PlayLabel("out", presentationSeconds - startedAt);
        SetTime(presentationSeconds);
    }
    /// <summary>Advance on presentation frames, including WaitVoiceEnd. Pause by not advancing this clock.</summary>
    public void SetTime(float presentationSeconds)
    {
        ThrowIfDisposed(); CheckTime(presentationSeconds);
        if (current == null) return;
        evaluatedAt = presentationSeconds;
        // Cut-in keys use rounded frames and may arm a label before its exact frame time.
        // Keep the request alive until that time; Hide would consume the event permanently.
        if (presentationSeconds < startedAt)
        {
            if (output != null) output.Visible = false;
            companion?.Hide();
            return;
        }
        output.BeginFrame(flash.ReferenceSize);
        flash.SetTime(presentationSeconds - startedAt);
        foreach (var plane in planes) output.Add(plane.renderer, plane.mesh, plane.block);
        float effectStart = startedAt + (float)companionInAt;
        // An early explicit skip/voice-end still starts 'out' from its own event time.
        effectStart = Math.Min(effectStart, exitAt);
        if (presentationSeconds >= effectStart)
            companion.Sample(presentationSeconds - effectStart, exitAt - effectStart, flash.ReferenceSize);
        else companion.Hide();
        output.Visible = true;
    }
    public void Hide()
    {
        if (output != null) output.Visible = false;
        flash?.Hide(); companion?.Hide(); current = null; exitAt = float.PositiveInfinity;
    }
    void Warn(string message) { if (warnings.Add(message)) warn?.Invoke(message); }
    static void CheckTime(float seconds)
    { if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds)); }
    void ThrowIfDisposed() { if (disposed) throw new ObjectDisposedException(nameof(GachaCommentOverlay)); }
    public void Dispose()
    {
        if (disposed) return;
        disposed = true; Hide();
        // Stop drawing before destroying meshes or releasing shared native bundle leases.
        output?.Dispose(); companion?.Dispose(); flash?.Dispose();
        planes.Clear(); textures.Clear(); local.Dispose();
    }
}
