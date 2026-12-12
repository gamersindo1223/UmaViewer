using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Gallery card cut-in browser: one authored reveal timeline, no gates, intro, result panel or
/// gacha BGM. It reuses <see cref="GachaReplaySession"/> through a CutInOnly request and keeps
/// only a small transport overlay on the viewer canvas so the 3D cut stays unobstructed.
/// </summary>
public sealed class CutInStage : MonoBehaviour
{
    static CutInStage active;
    public static CutInStage Active => active;

    UmaViewerUI ui;
    GachaReplayEntry entry;
    string standaloneAssetKey;
    string standaloneTitle;
    GachaReplaySession session;
    GachaUiVisibilityLease visibility;
    Coroutine loading;
    Font font;
    Text title, status, loopText;
    Button pause, restart, loop, stop;
    bool loopPlayback, closing;

    public GachaReplayEntry Entry => entry;
    public string StandaloneAssetKey => standaloneAssetKey;
    public GachaReplaySession Session => session;

    public static CutInStage Play(UmaViewerUI owner, GachaReplayEntry card, bool loop)
    {
        if (!owner) return null;
        if (!CutInPlayback.CanPlay(card)) return null;
        return Launch(owner, card, null, null, loop);
    }

    public static CutInStage PlayStandalone(UmaViewerUI owner, string assetKey, string displayTitle, bool loop)
    {
        if (!owner || string.IsNullOrWhiteSpace(assetKey)) return null;
        return Launch(owner, null, assetKey.Trim(), displayTitle, loop);
    }

    static CutInStage Launch(UmaViewerUI owner, GachaReplayEntry card, string assetKey, string displayTitle, bool loop)
    {
        if (active) active.Close();
        if (GachaReplaySession.Active != null) GachaReplaySession.Active.Stop();

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        var go = new GameObject(card != null ? "Card cut-in" : "Scenario cut-in", typeof(RectTransform));
        go.layer = canvas.gameObject.layer;
        go.transform.SetParent(canvas, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        go.transform.SetAsLastSibling();
        var stage = go.AddComponent<CutInStage>();
        stage.ui = owner;
        stage.entry = card;
        stage.standaloneAssetKey = assetKey;
        stage.standaloneTitle = displayTitle;
        stage.loopPlayback = loop;
        stage.Build();
        active = stage;
        stage.loading = stage.StartCoroutine(stage.LoadRoutine());
        return stage;
    }

    void Build()
    {
        var prefab = ui.UmaContainerLivePrefab ? ui.UmaContainerLivePrefab.GetComponent<UmaUIContainer>() : null;
        if (prefab && prefab.Text) font = prefab.Text.font;
        if (!font) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!font) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        var bar = Rect("Transport", transform);
        bar.anchorMin = new Vector2(0, 1);
        bar.anchorMax = new Vector2(0, 1);
        bar.pivot = new Vector2(0, 1);
        bar.sizeDelta = new Vector2(520, 142);
        bar.anchoredPosition = new Vector2(24, -24);
        var background = bar.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(background);

        title = Label("Title", bar, "", 16, TextAnchor.UpperLeft);
        title.rectTransform.anchorMin = new Vector2(0, 1);
        title.rectTransform.anchorMax = new Vector2(1, 1);
        title.rectTransform.pivot = new Vector2(0.5f, 1);
        title.rectTransform.offsetMin = new Vector2(14, -58);
        title.rectTransform.offsetMax = new Vector2(-14, -10);

        status = Label("Status", bar, "Loading card cut-in...", 12, TextAnchor.UpperLeft);
        status.rectTransform.anchorMin = new Vector2(0, 1);
        status.rectTransform.anchorMax = new Vector2(1, 1);
        status.rectTransform.pivot = new Vector2(0.5f, 1);
        status.rectTransform.offsetMin = new Vector2(14, -82);
        status.rectTransform.offsetMax = new Vector2(-14, -58);
        status.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 0.8f);

        pause = MakeButton("Pause", bar, "Pause", TogglePause);
        Place((RectTransform)pause.transform, 14, 14, 88, 34);
        restart = MakeButton("Replay", bar, "Replay", Restart);
        Place((RectTransform)restart.transform, 110, 14, 88, 34);
        loop = MakeButton("Loop", bar, "Loop off", ToggleLoop);
        Place((RectTransform)loop.transform, 206, 14, 104, 34);
        stop = MakeButton("Stop", bar, "Stop", () => Close());
        Place((RectTransform)stop.transform, 318, 14, 88, 34);

        if (entry != null)
        {
            string name = string.IsNullOrWhiteSpace(entry.TitleName) ? entry.DisplayName : entry.TitleName;
            string character = entry.Character?.GetName();
            title.text = (string.IsNullOrEmpty(name) ? "Card " + entry.CardId : name)
                + (string.IsNullOrEmpty(character) ? "" : "\n" + character);
        }
        else
        {
            title.text = string.IsNullOrWhiteSpace(standaloneTitle) ? standaloneAssetKey : standaloneTitle;
        }
        loopText = loop.GetComponentInChildren<Text>();
        RefreshLoopLabel();
    }

    IEnumerator LoadRoutine()
    {
        yield return null;
        var request = entry != null
            ? GachaPreviewRequest.SingleCutIn(entry)
            : GachaPreviewRequest.StandaloneCutIn(standaloneAssetKey);
        session = new GameObject(entry != null ? "Card cut-in session" : "Standalone cut-in session")
            .AddComponent<GachaReplaySession>();
        yield return session.LoadPreview(request);
        if (!session || session.IsReleased || !string.IsNullOrEmpty(session.Error))
        {
            string error = session ? session.Error : "The cut-in session was released.";
            if (status) status.text = "Cut-in failed: " + error;
            yield break;
        }
        try { visibility = new GachaUiVisibilityLease(transform.parent); }
        catch (Exception exception)
        {
            if (status) status.text = "Cut-in plays, but the viewer UI could not be hidden: " + exception.Message;
        }
    }

    void Update()
    {
        if (session == null || closing) return;
        if (session.IsReleased)
        {
            if (status) status.text = "Cut-in failed: "
                + (string.IsNullOrEmpty(session.Error) ? "the cut-in session was released." : session.Error);
            return;
        }
        if (!string.IsNullOrEmpty(session.Error))
        {
            if (status) status.text = "Cut-in failed: " + session.Error;
            return;
        }
        if (session.IsLoading)
        {
            if (status) status.text = string.IsNullOrEmpty(session.CurrentCutName)
                ? "Loading cut-in..."
                : session.CurrentCutName;
            return;
        }
        if (CutInPlayback.ShouldRestart(loopPlayback, session.IsComplete, session.HasPendingAudio))
            session.Restart();
        if (status)
            status.text = CutInPlayback.Status(false, null, session.IsComplete, session.HasPendingAudio,
                session.IsPaused, session.IsWaitingForVoice, session.IsWaiting)
                + string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    " \u00b7 {0:0.0} / {1:0.0} s", session.TimeSeconds, session.Duration)
                + (visibility == null ? " | showing viewer UI" : "");
        if (pause) pause.interactable = !session.IsLoading;
        if (restart) restart.interactable = !session.IsLoading;
    }

    void TogglePause()
    {
        if (session != null && !session.IsReleased) session.PlayPause();
    }

    void Restart()
    {
        if (session != null && !session.IsReleased) session.Restart();
    }

    void ToggleLoop()
    {
        loopPlayback = !loopPlayback;
        RefreshLoopLabel();
    }

    void RefreshLoopLabel()
    {
        if (loopText) loopText.text = loopPlayback ? "Loop on" : "Loop off";
    }

    public void Close()
    {
        if (closing) return;
        closing = true;
        Cleanup();
        Destroy(gameObject);
    }

    void Cleanup()
    {
        if (loading != null) StopCoroutine(loading);
        loading = null;
        if (session)
        {
            if (!session.IsReleased) session.Stop();
            Destroy(session.gameObject);
            session = null;
        }
        visibility?.Dispose();
        visibility = null;
        if (active == this) active = null;
    }

    void OnDestroy() { Cleanup(); }

    Button MakeButton(string name, Transform parent, string value, UnityAction clicked)
    {
        var rect = Rect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = Label("Label", rect, value, 13, TextAnchor.MiddleCenter);
        Stretch(label.rectTransform);
        GachaViewerTheme.Button(button, image, label);
        button.onClick.AddListener(clicked);
        return button;
    }

    Text Label(string name, Transform parent, string value, int size, TextAnchor anchor)
    {
        var rect = Rect(name, parent);
        var text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.text = value;
        text.color = GachaViewerTheme.PanelText;
        text.alignment = anchor;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.raycastTarget = false;
        return text;
    }

    static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
