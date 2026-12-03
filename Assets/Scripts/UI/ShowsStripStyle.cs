using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The live-scene browser (UI/Panels/Shows) is authored in the scene: a flat translucent strip
/// holding the Live/Gacha/Unload buttons, whose labels were 24 px and white on white. It read as
/// a custom widget next to the viewer's own menu buttons, so this restyles it once with the
/// shared theme and re-lays the buttons on a padded row. The authored buttons, their order and
/// their persistent click handlers are kept.
/// </summary>
public static class ShowsStripStyle
{
    const float SideInset = 18f;
    const float Gap = 8f;
    const float MaxButtonWidth = 140f;

    public static void Apply(Transform canvas)
    {
        if (!canvas) return;
        Transform strip = canvas.Find("UI/Panels/Shows/Panel");
        if (!strip) strip = canvas.Find("Panels/Shows/Panel");
        if (!strip) return;

        var background = strip.GetComponent<Image>();
        if (background) GachaViewerTheme.Panel(background);

        var buttons = strip.GetComponentsInChildren<Button>(true);
        if (buttons.Length == 0) return;

        // Sibling order is Unload, Live, Gacha; the authored x position carries the real order.
        System.Array.Sort(buttons, (a, b) =>
            ((RectTransform)a.transform).position.x.CompareTo(((RectTransform)b.transform).position.x));

        var stripRect = (RectTransform)strip;
        float usable = Mathf.Max(0f, stripRect.rect.width - SideInset * 2f);
        float width = Mathf.Min(MaxButtonWidth, (usable - Gap * (buttons.Length - 1)) / buttons.Length);

        for (int i = 0; i < buttons.Length; i++)
        {
            var button = buttons[i];
            var image = button.GetComponent<Image>();
            if (image) GachaViewerTheme.Button(button, image, null);

            var label = button.GetComponentInChildren<TMP_Text>(true);
            if (label)
            {
                label.fontSize = 14;
                label.enableAutoSizing = false;
                label.color = GachaViewerTheme.ButtonText;
                label.raycastTarget = false;
            }

            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 0.5f);
            rect.sizeDelta = new Vector2(width, -6f);
            rect.anchoredPosition = new Vector2(SideInset + i * (width + Gap), 0);
        }
    }
}
