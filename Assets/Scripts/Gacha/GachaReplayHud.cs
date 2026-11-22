using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Independent transport for panel-launched replays. Recorder sessions never bind this HUD.</summary>
public sealed class GachaReplayHud : MonoBehaviour
{
    UmaViewerUI ui;
    GachaUiVisibilityLease visibility;
    Action<GachaReplaySession, bool> returned;
    RectTransform bar, buttonRow, timingRow;
    Vector2 layoutSize;
    Text status, pauseText, timeText, speedText;
    Button pause, next, skip, restart;
    Slider timeSlider, speedSlider;
    bool refreshingControls;
    bool replacementPending, closing, pointerInside;
    float hideAt;
    Vector3 lastMousePosition;
    string actionError = "";
    public GachaReplaySession Session { get; private set; }

    // Same viewer behavior as LiveViewerUI.Awake/OnMouse/FixedUpdate, not native cut timings.
    const float InitialHideDelay = 1.5f, LeaveHideDelay = 2.5f, SlideRate = 5f;

    public static GachaReplayHud Create(UmaViewerUI owner, Action<GachaReplaySession, bool> onReturned)
    {
        if (!owner || !owner.canvasScaler) throw new InvalidOperationException("A viewer canvas is required for replay controls.");
        var go = new GameObject("Gacha replay HUD", typeof(RectTransform));
        go.layer = owner.canvasScaler.gameObject.layer;
        go.transform.SetParent(owner.canvasScaler.transform, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var hud = go.AddComponent<GachaReplayHud>();
        hud.ui = owner; hud.returned = onReturned;
        hud.Build();
        return hud;
    }

    public static bool CanBind(GachaReplaySession session)
        => session && !session.IsReleased && !session.IsLoading && GachaReplaySession.Active == session
            && string.IsNullOrEmpty(session.Error);

    public bool TryBind(GachaReplaySession session)
    {
        // A failed candidate must not replace the current HUD or overwrite its original UI snapshot.
        if (!CanBind(session)) return false;
        if (visibility == null || !visibility.IsHeld) visibility = new GachaUiVisibilityLease(transform.parent);
        Session = session;
        replacementPending = false;
        actionError = "";
        pointerInside = false;
        bar.gameObject.SetActive(true);
        bar.anchoredPosition = Vector2.zero;
        lastMousePosition = Input.mousePosition;
        hideAt = Time.unscaledTime + InitialHideDelay;
        Refresh();
        return true;
    }

    public void SetReplacementPending(bool pending) { replacementPending = pending; }

    void Update()
    {
        UpdateLayout();
        if (!Session)
        {
            if (visibility != null) ReturnToViewer(false);
            return;
        }
        // A candidate can suspend the prior session while loading. Keep both its lease and HUD
        // until the panel commits the replacement or reports failure.
        if (replacementPending) { Refresh(); return; }
        if (Session.IsReleased || GachaReplaySession.Active != Session)
        { ReturnToViewer(false); return; }
        if (!string.IsNullOrEmpty(Session.Error))
        { ReturnToViewer(true); return; }
        if (ShouldReturn(Session.IsComplete, Session.HasPendingAudio))
        { ReturnToViewer(true); return; }
        if (Input.mousePosition != lastMousePosition || Input.anyKeyDown)
        {
            lastMousePosition = Input.mousePosition;
            hideAt = Time.unscaledTime + LeaveHideDelay;
        }
        // Waits always expose Continue (including voice/presentation gating). A transparent HUD
        // root has no Graphic: it must not intercept native taps across the rest of the screen.
        bool show = pointerInside || Session.IsWaiting || Session.IsPaused || Time.unscaledTime < hideAt;
        float y = show ? 0 : -bar.rect.height * bar.localScale.y;
        bar.anchoredPosition = Vector2.Lerp(bar.anchoredPosition, new Vector2(0, y), Time.unscaledDeltaTime * SlideRate);
        Refresh();
    }

    public static bool ShouldReturn(bool complete, bool hasPendingAudio) => complete && !hasPendingAudio;

    public void ReturnToViewer(bool stopSession = true)
    {
        if (closing || (Session == null && visibility == null)) return;
        closing = true;
        var session = Session;
        Session = null;
        replacementPending = false;
        var lease = visibility;
        visibility = null;
        if (bar) bar.gameObject.SetActive(false);
        try { returned?.Invoke(session, stopSession); }
        finally { lease?.Dispose(); closing = false; }
    }

    void OnDisable() { if (visibility != null) ReturnToViewer(true); }
    void OnDestroy() { if (visibility != null) ReturnToViewer(true); }

    void Refresh()
    {
        var session = Session;
        if (!session || !bar) return;
        bool ready = !replacementPending && CanBind(session);
        pause.interactable = ready && (!session.IsComplete || session.HasPendingAudio);
        pauseText.text = session.IsPaused ? "Resume" : "Pause";
        next.interactable = ready && session.IsWaiting && !session.IsWaitingForVoice && !session.IsWaitingForPresentation;
        skip.interactable = ready && session.CanSkip;
        restart.interactable = ready;
        float duration = session.Duration, seconds = session.TimeSeconds, speed = session.Speed;
        if (float.IsNaN(duration) || float.IsInfinity(duration) || duration < 0) duration = 0;
        if (float.IsNaN(seconds) || float.IsInfinity(seconds)) seconds = 0;
        if (float.IsNaN(speed) || float.IsInfinity(speed) || speed <= 0) speed = 1;
        refreshingControls = true;
        try
        {
            timeSlider.interactable = ready && duration > 0;
            timeSlider.maxValue = Mathf.Max(duration, 0.001f);
            timeSlider.SetValueWithoutNotify(Mathf.Clamp(seconds, 0, duration));
            speedSlider.interactable = ready;
            speedSlider.SetValueWithoutNotify(speed);
        }
        finally { refreshingControls = false; }
        timeText.text = $"{seconds:0.00} / {duration:0.00} s";
        speedText.text = $"Speed {speed:0.00}x";
        string state = replacementPending ? "Loading replacement..." : session.IsWaitingForPresentation ? "Finishing comment animation"
            : session.IsWaitingForVoice ? "Waiting for voice" : session.IsWaiting ? "Continue to the next reveal"
            : session.IsPaused ? "Paused" : session.IsComplete ? "Finishing audio" : "Playing";
        var entry = session.Entry;
        status.text = actionError.Length > 0 ? actionError : state + (entry == null ? "" : $" | {session.ResultIndex + 1}/{session.Request?.DrawCount ?? 1}: "
            + (entry.Character?.GetName() ?? entry.DisplayName) + " / " + (entry.TitleName ?? entry.DisplayName));
    }

    void Act(Action<GachaReplaySession> action)
    {
        if (replacementPending || !CanBind(Session)) return;
        try { action(Session); actionError = ""; }
        catch (Exception e) { actionError = e.Message; Debug.LogException(e); }
        hideAt = Time.unscaledTime + LeaveHideDelay;
        Refresh();
    }

    void Build()
    {
        // Typography/cards and opaque sliced backing are read from existing viewer UI, not a
        // new palette or a copied native authored value. Dimensions below are viewer layout.
        var template = ui.UmaContainerLivePrefab.GetComponent<UmaUIContainer>();
        var surface = ui.LiveSelectPannel.GetComponent<Image>();
        bar = Rect("Transport", transform);
        bar.anchorMin = Vector2.zero; bar.anchorMax = new Vector2(1, 0);
        bar.pivot = new Vector2(0.5f, 0);
        bar.sizeDelta = new Vector2(0, 100);
        Surface(bar, surface);
        // Two rows: transport + state above, seek/time + speed below. Nothing needed for
        // playback remains on the hidden panel, and native overlays keep the rest of the view.
        var row = buttonRow = Rect("Buttons", bar);
        row.anchorMin = new Vector2(0, 0.5f); row.anchorMax = new Vector2(0.56f, 1);
        row.offsetMin = new Vector2(12, 4); row.offsetMax = new Vector2(-4, -8);
        var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 8; layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = true;
        status = Label("Status", bar, template.Text);
        status.alignment = TextAnchor.MiddleLeft;
        status.rectTransform.anchorMin = new Vector2(0.56f, 0.5f); status.rectTransform.anchorMax = Vector2.one;
        status.rectTransform.offsetMin = new Vector2(8, 4); status.rectTransform.offsetMax = new Vector2(-12, -8);
        pause = Button("Pause", row, template, surface, () => Act(s => s.PlayPause()));
        pauseText = pause.GetComponentInChildren<Text>();
        next = Button("Continue", row, template, surface, () => Act(s => s.Continue()));
        skip = Button("Skip", row, template, surface, () => Act(s => s.Skip()));
        restart = Button("Restart", row, template, surface, () => Act(s => s.Restart()));
        Button("Back", row, template, surface, () => ReturnToViewer(true));
        var timing = timingRow = Rect("Timing", bar);
        timing.anchorMin = Vector2.zero; timing.anchorMax = new Vector2(1, 0.5f);
        timing.offsetMin = new Vector2(12, 8); timing.offsetMax = new Vector2(-12, -4);
        timeText = Label("Time", timing, template.Text);
        timeText.alignment = TextAnchor.MiddleLeft;
        Place(timeText.rectTransform, 0, 0.18f);
        timeSlider = Slider("Seek", timing, surface, template.Text.color, 0, 1);
        Place((RectTransform)timeSlider.transform, 0.18f, 0.65f);
        timeSlider.onValueChanged.AddListener(seconds =>
        {
            if (!refreshingControls) Act(s => { if (s.Duration > 0) s.Seek(seconds); });
        });
        speedText = Label("Speed", timing, template.Text);
        Place(speedText.rectTransform, 0.66f, 0.8f);
        // Viewer control limits match GachaReplayPanel, not authored cut timing/rates.
        speedSlider = Slider("Playback speed", timing, surface, template.Text.color, 0.25f, 2f);
        Place((RectTransform)speedSlider.transform, 0.81f, 1);
        speedSlider.onValueChanged.AddListener(speed => { if (!refreshingControls) Act(s => s.SetSpeed(speed)); });
        var events = bar.gameObject.AddComponent<EventTrigger>();
        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ => pointerInside = true);
        var leave = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        leave.callback.AddListener(_ => { pointerInside = false; hideAt = Time.unscaledTime + LeaveHideDelay; });
        events.triggers.Add(enter); events.triggers.Add(leave);
        UpdateLayout();
        bar.gameObject.SetActive(false);
    }

    void UpdateLayout()
    {
        if (!bar) return;
        Vector2 size = ((RectTransform)transform).rect.size;
        if (size.x <= 0 || size.y <= 0 || size == layoutSize) return;
        layoutSize = size;
        bool portrait = size.y > size.x;
        // Viewer-only responsive dimensions: retain the original landscape transport exactly.
        // Portrait uses a 540-unit HUD design width, countering the parent canvas's width fit
        // ONLY on this bar. No shared CanvasScaler, native banner or other overlay is modified.
        float scale = portrait ? size.x / 540f : 1f;
        bar.localScale = Vector3.one * scale;
        bar.sizeDelta = new Vector2(size.x / scale - size.x, portrait ? 172 : 100);
        if (portrait)
        {
            SetRect(status.rectTransform, Vector2.zero, Vector2.one, new Vector2(12, 136), new Vector2(-12, -8));
            SetRect(buttonRow, Vector2.zero, Vector2.one, new Vector2(12, 88), new Vector2(-12, -40));
            SetRect(timingRow, Vector2.zero, Vector2.one, new Vector2(12, 8), new Vector2(-12, -88));
            SetRect(timeText.rectTransform, new Vector2(0, 0.5f), new Vector2(0.30f, 1), Vector2.zero, Vector2.zero);
            SetRect((RectTransform)timeSlider.transform, new Vector2(0.32f, 0.5f), Vector2.one, Vector2.zero, Vector2.zero);
            SetRect(speedText.rectTransform, Vector2.zero, new Vector2(0.30f, 0.5f), Vector2.zero, Vector2.zero);
            SetRect((RectTransform)speedSlider.transform, new Vector2(0.32f, 0), new Vector2(1, 0.5f), Vector2.zero, Vector2.zero);
        }
        else
        {
            SetRect(buttonRow, new Vector2(0, 0.5f), new Vector2(0.56f, 1), new Vector2(12, 4), new Vector2(-4, -8));
            SetRect(status.rectTransform, new Vector2(0.56f, 0.5f), Vector2.one, new Vector2(8, 4), new Vector2(-12, -8));
            SetRect(timingRow, Vector2.zero, new Vector2(1, 0.5f), new Vector2(12, 8), new Vector2(-12, -4));
            Place(timeText.rectTransform, 0, 0.18f);
            Place((RectTransform)timeSlider.transform, 0.18f, 0.65f);
            Place(speedText.rectTransform, 0.66f, 0.8f);
            Place((RectTransform)speedSlider.transform, 0.81f, 1);
        }
    }

    static void SetRect(RectTransform rect, Vector2 min, Vector2 max, Vector2 insetMin, Vector2 insetMax)
    {
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = insetMin; rect.offsetMax = insetMax;
    }

    static void Place(RectTransform rect, float left, float right)
    {
        rect.anchorMin = new Vector2(left, 0); rect.anchorMax = new Vector2(right, 1);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
    Slider Slider(string name, Transform parent, Image surface, Color handleColor, float min, float max)
    {
        var rect = Rect(name, parent);
        var hitArea = rect.gameObject.AddComponent<Image>(); hitArea.color = Color.clear;
        var track = Rect("Track", rect); Place(track, 0, 1);
        track.offsetMin = new Vector2(0, 14); track.offsetMax = new Vector2(0, -14);
        Surface(track, surface).raycastTarget = false;
        var area = Rect("Handle area", rect); Place(area, 0, 1);
        area.offsetMin = new Vector2(8, 4); area.offsetMax = new Vector2(-8, -4);
        var handle = Rect("Handle", area); handle.sizeDelta = new Vector2(14, 0);
        var image = handle.gameObject.AddComponent<Image>(); image.color = handleColor;
        var slider = rect.gameObject.AddComponent<Slider>();
        slider.minValue = min; slider.maxValue = max; slider.handleRect = handle; slider.targetGraphic = image;
        slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
        return slider;
    }
    RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.layer = gameObject.layer;
        go.transform.SetParent(parent, false); return (RectTransform)go.transform;
    }
    static Image Surface(RectTransform rect, Image source)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = source.sprite; image.type = source.type; image.color = source.color;
        image.material = source.material; image.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
        return image;
    }
    Text Label(string name, Transform parent, Text source)
    {
        var label = Rect(name, parent).gameObject.AddComponent<Text>();
        label.font = source.font; label.fontStyle = source.fontStyle; label.color = source.color;
        label.fontSize = 16; label.supportRichText = false; label.raycastTarget = false;
        label.alignment = TextAnchor.MiddleCenter; label.horizontalOverflow = HorizontalWrapMode.Wrap;
        return label;
    }
    Button Button(string name, Transform parent, UmaUIContainer source, Image surface, UnityEngine.Events.UnityAction action)
    {
        var rect = Rect(name, parent);
        var image = Surface(rect, surface);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image; button.colors = source.Button.colors; button.transition = source.Button.transition;
        button.spriteState = source.Button.spriteState;
        var label = Label("Label", rect, source.Text); label.text = name;
        label.rectTransform.anchorMin = Vector2.zero; label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        button.onClick.AddListener(action);
        return button;
    }
}
