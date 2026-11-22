using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Temporarily hides only the viewer chrome, never its canvas, EventSystem or native overlays.</summary>
public sealed class GachaUiVisibilityLease : IDisposable
{
    readonly GameObject viewerRoot, hideUi;
    readonly bool viewerWasActive, hideWasActive;
    readonly EventSystem eventSystem;
    readonly GameObject selectedObject;
    readonly InputField focusedInput;
    readonly int selectionAnchor, selectionFocus;
    readonly List<(ScrollRect scroll, Vector2 position)> scrolls = new List<(ScrollRect, Vector2)>();
    public bool IsHeld { get; private set; }

    public GachaUiVisibilityLease(Transform canvasRoot)
    {
        if (!canvasRoot) throw new ArgumentNullException(nameof(canvasRoot));
        // Version2: Canvas/UI and its sibling "Hide UI α". Do not walk/hide all canvas children:
        // native gacha nameplates/comments and other independent overlays must remain untouched.
        var root = canvasRoot.Find("UI");
        if (!root) throw new InvalidOperationException("The viewer Canvas/UI root is missing.");
        viewerRoot = root.gameObject;
        var toggle = canvasRoot.Find("Hide UI α");
        hideUi = toggle ? toggle.gameObject : null;
        viewerWasActive = viewerRoot.activeSelf;
        hideWasActive = hideUi && hideUi.activeSelf;
        eventSystem = EventSystem.current;
        selectedObject = eventSystem ? eventSystem.currentSelectedGameObject : null;
        if (selectedObject)
        {
            var input = selectedObject.GetComponent<InputField>();
            if (input && input.isFocused)
            {
                focusedInput = input;
                selectionAnchor = input.selectionAnchorPosition;
                selectionFocus = input.selectionFocusPosition;
            }
        }
        foreach (var scroll in viewerRoot.GetComponentsInChildren<ScrollRect>(true))
            if (scroll.content) scrolls.Add((scroll, scroll.content.anchoredPosition));
        IsHeld = true;
        if (hideUi) hideUi.SetActive(false);
        viewerRoot.SetActive(false);
    }

    public void Dispose()
    {
        if (!IsHeld) return;
        IsHeld = false;
        // activeSelf snapshots preserve intentionally hidden panels/controls, even beneath an
        // inactive ancestor. No child visibility, CanvasGroup values or EventSystem enabled state is changed.
        if (viewerRoot) viewerRoot.SetActive(viewerWasActive);
        if (hideUi) hideUi.SetActive(hideWasActive);
        foreach (var saved in scrolls)
            if (saved.scroll && saved.scroll.content)
            {
                saved.scroll.StopMovement();
                saved.scroll.content.anchoredPosition = saved.position;
            }
        if (eventSystem && eventSystem.isActiveAndEnabled)
        {
            eventSystem.SetSelectedGameObject(selectedObject && selectedObject.activeInHierarchy ? selectedObject : null);
            if (focusedInput && focusedInput.isActiveAndEnabled && focusedInput.IsInteractable())
                GachaUiFocusRestore.Schedule(focusedInput, eventSystem, selectionAnchor, selectionFocus);
        }
    }
}

// InputField.ActivateInputField is deferred: its LateUpdate calls OnFocus/SelectAll. Restore
// only AFTER real activation, not during Dispose. This input-owned, reusable helper has no
// static subscriptions or coroutines to leak when the input/HUD is hidden, replaced or destroyed.
// The execution order is viewer UI scheduling, not an authored game timing value.
[AddComponentMenu("")]
[DisallowMultipleComponent]
[DefaultExecutionOrder(10000)]
public sealed class GachaUiFocusRestore : MonoBehaviour, IDeselectHandler, IPointerDownHandler
{
    InputField input;
    EventSystem events;
    string expectedText;
    int anchor, focus, requestedFrame;

    internal static void Schedule(InputField target, EventSystem eventSystem, int selectionAnchor, int selectionFocus)
    {
        var restore = target.GetComponent<GachaUiFocusRestore>() ?? target.gameObject.AddComponent<GachaUiFocusRestore>();
        restore.hideFlags = HideFlags.HideInInspector | HideFlags.DontSave;
        restore.input = target;
        restore.events = eventSystem;
        restore.expectedText = target.text;
        restore.anchor = selectionAnchor;
        restore.focus = selectionFocus;
        restore.requestedFrame = Time.frameCount;
        restore.enabled = true;
        target.ActivateInputField();
    }

    void LateUpdate()
    {
        if (!input || !input.isActiveAndEnabled || !input.IsInteractable()
            || !events || !events.isActiveAndEnabled || EventSystem.current != events
            || events.currentSelectedGameObject != input.gameObject || input.text != expectedText)
        { Cancel(); return; }
        if (!input.isFocused)
        {
            // Allow the activation's player frame, but never retain a rejected request forever.
            if (Time.frameCount != requestedFrame) Cancel();
            return;
        }
        var target = input;
        int savedAnchor = anchor, savedFocus = focus;
        Cancel();
        target.selectionAnchorPosition = savedAnchor;
        target.selectionFocusPosition = savedFocus;
        target.ForceLabelUpdate();
    }

    public void OnDeselect(BaseEventData eventData) => Cancel();
    public void OnPointerDown(PointerEventData eventData) => Cancel();
    void Cancel() { Clear(); enabled = false; }
    void Clear() { input = null; events = null; expectedText = null; }
    void OnDisable() { Clear(); enabled = false; }
    void OnDestroy() { Clear(); }
}
