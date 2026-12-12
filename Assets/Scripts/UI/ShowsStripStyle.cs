using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Styles the scene-authored Shows strip (UI/Panels/Shows/Panel: Live, Gacha, Unload) to match
/// the rest of the authored UmaViewer sub-tab bars (Characters/Type, Facial/Type, Animations/Type,
/// Props/Panel, Scenes/Panel): translucent white strip flush under TopBar, utx_frm_listlabel_target_02_sl
/// for the Live/Gacha mode tabs, and utx_btn_menu_01 for the Unload action button.
/// </summary>
public static class ShowsStripStyle
{
    const float SideInset = 4f;
    const float Gap = 4f;

    public static void Apply(Transform canvas)
    {
        if (!canvas) return;
        Transform strip = canvas.Find("UI/Panels/Shows/Panel");
        if (!strip) strip = canvas.Find("Panels/Shows/Panel");
        if (!strip) return;

        var background = strip.GetComponent<Image>();
        if (background) UmaViewerPanelStyle.ApplyListSurface(background);

        var buttons = strip.GetComponentsInChildren<Button>(true);
        if (buttons.Length == 0) return;

        // Sibling order in Version2.unity is Gacha, Live, Unload; preserve authored left-to-right order (Live, Gacha, Unload).
        System.Array.Sort(buttons, (a, b) =>
            ((RectTransform)a.transform).anchoredPosition.x.CompareTo(((RectTransform)b.transform).anchoredPosition.x));

        var stripRect = (RectTransform)strip;
        float stripWidth = stripRect.rect.width > 0f ? stripRect.rect.width : stripRect.sizeDelta.x;
        if (stripWidth <= 0f) stripWidth = 400f;
        float usable = Mathf.Max(0f, stripWidth - SideInset * 2f);
        float width = (usable - Gap * (buttons.Length - 1)) / buttons.Length;

        Button liveBtn = null, gachaBtn = null;
        for (int i = 0; i < buttons.Length; i++)
        {
            var button = buttons[i];
            var image = button.GetComponent<Image>();
            var label = button.GetComponentInChildren<TMP_Text>(true);
            var legacyLabel = button.GetComponentInChildren<Text>(true);
            if (label)
            {
                label.fontSize = 14;
                label.enableAutoSizing = false;
                label.alignment = TextAlignmentOptions.Center;
            }
            if (legacyLabel)
            {
                legacyLabel.fontSize = 14;
                legacyLabel.alignment = TextAnchor.MiddleCenter;
            }

            bool isAction = string.Equals(button.name, "Unload", System.StringComparison.OrdinalIgnoreCase);
            if (isAction)
            {
                UmaViewerPanelStyle.StyleActionButton(button, image, legacyLabel, label);
            }
            else
            {
                bool isLive = string.Equals(button.name, "Live", System.StringComparison.OrdinalIgnoreCase);
                if (isLive) liveBtn = button;
                else if (string.Equals(button.name, "Gacha", System.StringComparison.OrdinalIgnoreCase)) gachaBtn = button;
                UmaViewerPanelStyle.StyleTabButton(button, image, legacyLabel, isLive, label);
            }

            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 0.5f);
            rect.sizeDelta = new Vector2(width, -4f);
            rect.anchoredPosition = new Vector2(SideInset + i * (width + Gap), 0);
        }

        if (liveBtn && gachaBtn)
        {
            liveBtn.onClick.AddListener(() =>
            {
                UmaViewerPanelStyle.SetTabState(liveBtn, true);
                UmaViewerPanelStyle.SetTabState(gachaBtn, false);
            });
            gachaBtn.onClick.AddListener(() =>
            {
                UmaViewerPanelStyle.SetTabState(liveBtn, false);
                UmaViewerPanelStyle.SetTabState(gachaBtn, true);
            });
        }
    }
}
