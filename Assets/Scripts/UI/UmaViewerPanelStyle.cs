using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Shared UI builder and styling matching the scene-authored UmaViewer tabs
/// (Characters, Animations, Facial, Shows, Sounds, Props, Scenes).
/// Reuses the existing UI/Common sprites (utx_btn_menu_01, utx_frm_listlabel_target_02_sl,
/// utx_frm_resourcebase_00_sl), UmaContainerPrefab rows, and the PageManager search field.
/// </summary>
public static class UmaViewerPanelStyle
{
    public const float TopBarHeight = 60f;
    public const float DefaultSidebarWidth = 300f;
    public const float PanelGap = 8f;

    // Exact sprites and colours authored in Version2.unity for Characters / Props / Scenes / Facial.
    public const string ActionButtonSprite = "UI/Common/utx_btn_menu_01";
    public const string TabButtonSprite = "UI/Common/utx_frm_listlabel_target_02_sl";
    public const string CardSurfaceSprite = GachaViewerTheme.PanelSprite;

    public static readonly Color StripSurfaceColor = new Color(1f, 1f, 1f, 0.39215687f);
    public static readonly Color DetailSurfaceColor = new Color(1f, 1f, 1f, 0.88f);
    public static readonly Color ActionButtonColor = new Color(0.9607844f, 0.9607844f, 0.9607844f, 1f);
    public static readonly Color ActiveTabColor = new Color(0.74f, 0.92f, 0.56f, 1f);
    public static readonly Color InactiveTabColor = Color.white;
    public static readonly Color TextPrimary = Color.black;
    public static readonly Color TextMuted = new Color(0.06f, 0.06f, 0.06f, 0.88f);
    public static readonly Color TextError = new Color(0.65f, 0.08f, 0.04f, 1f);
    public static readonly Color ScrollTint = new Color(0f, 0f, 0f, 0.08f);
    public static readonly Color RowSurface = new Color(1f, 1f, 1f, 0.82f);

    /// <summary>
    /// Displays or updates the shared UmaSceneController loading progress popup when active in Play mode.
    /// Safe no-op in headless/EditMode tests or when no scene controller is mounted.
    /// </summary>
    public static void ShowLoading(int current, int total, string message = null)
    {
        var controller = UmaSceneController.instance;
        if (!controller || !controller.isActiveAndEnabled) return;
        if (!controller.LoadingProgressPanel || !controller.LoadingProgressSlider || !controller.LoadingProgressText) return;
        int safeTotal = total > 0 ? total : 1;
        int safeCurrent = Mathf.Clamp(current, 0, safeTotal);
        controller.LoadingProgressChange(safeCurrent, safeTotal, message);
    }

    /// <summary>Hides the shared UmaSceneController loading progress popup if active.</summary>
    public static void HideLoading()
    {
        var controller = UmaSceneController.instance;
        if (!controller || !controller.isActiveAndEnabled) return;
        if (!controller.LoadingProgressPanel || !controller.LoadingProgressSlider || !controller.LoadingProgressText) return;
        controller.LoadingProgressChange(-1, -1);
    }

    public static float MeasureSettingsSidebar(UmaViewerUI ui)
    {
        if (ui && ui.canvasScaler)
        {
            var settings = ui.canvasScaler.transform.Find("UI/Panels/Settings") as RectTransform;
            if (settings && settings.rect.width > 0f) return settings.rect.width;
        }
        return DefaultSidebarWidth;
    }

    public static Font ResolveFont(UmaViewerUI ui)
    {
        if (ui)
        {
            var c = ui.UmaContainerPrefab ? ui.UmaContainerPrefab.GetComponent<UmaUIContainer>() : null;
            if (c && c.Text && c.Text.font) return c.Text.font;
            var live = ui.UmaContainerLivePrefab ? ui.UmaContainerLivePrefab.GetComponent<UmaUIContainer>() : null;
            if (live && live.Text && live.Text.font) return live.Text.font;
        }
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!font) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    /// <summary>Matches the authored left-edge list panels (Characters, Shows, Props, Scenes, Sounds).</summary>
    public static void ApplyListSurface(Image image)
    {
        if (!image) return;
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.color = StripSurfaceColor;
    }

    /// <summary>Readable translucent light card matching the authored settings/detail panels.</summary>
    public static void ApplyDetailSurface(Image image)
    {
        if (!image) return;
        GachaViewerTheme.Apply(image, CardSurfaceSprite, 1f, DetailSurfaceColor);
    }

    /// <summary>Matches Characters/Type/Button, Props/Panel/Button, Scenes/Panel/Button (utx_btn_menu_01, PPU 2).</summary>
    public static void StyleActionButton(Button button, Image image, Text label, TMP_Text tmpLabel = null)
    {
        if (image) GachaViewerTheme.Apply(image, ActionButtonSprite, 2f, ActionButtonColor);
        if (button)
        {
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            button.colors = GachaViewerTheme.Tints;
        }
        if (label)
        {
            label.color = TextPrimary;
            label.raycastTarget = false;
        }
        if (tmpLabel)
        {
            tmpLabel.color = TextPrimary;
            tmpLabel.raycastTarget = false;
        }
    }

    /// <summary>Matches Characters/Type/{Normal,Mini,Mob} & Animations/Type/{Normal,Mini,Pose} (utx_frm_listlabel_target_02_sl, PPU 2).</summary>
    public static void StyleTabButton(Button button, Image image, Text label, bool active, TMP_Text tmpLabel = null)
    {
        if (image) GachaViewerTheme.Apply(image, TabButtonSprite, 2f, active ? ActiveTabColor : InactiveTabColor);
        if (button)
        {
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            var colors = GachaViewerTheme.Tints;
            colors.normalColor = active ? ActiveTabColor : InactiveTabColor;
            colors.highlightedColor = active ? ActiveTabColor : new Color(0.94f, 0.94f, 0.94f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = active ? ActiveTabColor : new Color(0.85f, 0.85f, 0.85f, 0.6f);
            button.colors = colors;
        }
        if (label)
        {
            label.color = TextPrimary;
            label.raycastTarget = false;
        }
        if (tmpLabel)
        {
            tmpLabel.color = TextPrimary;
            tmpLabel.raycastTarget = false;
        }
    }

    public static void SetTabState(Button button, bool active)
    {
        if (!button) return;
        var image = button.GetComponent<Image>();
        var label = button.GetComponentInChildren<Text>(true);
        var tmp = button.GetComponentInChildren<TMP_Text>(true);
        StyleTabButton(button, image, label, active, tmp);
    }

    public static Button CreateActionButton(string name, Transform parent, string text, Font font, UnityAction onClick, int fontSize = 13)
    {
        var rect = CreateRect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = CreateLabel("Label", rect, text, font, fontSize, TextAnchor.MiddleCenter, TextPrimary);
        Stretch(label.rectTransform, 4, 2, 4, 2);
        StyleActionButton(button, image, label);
        if (onClick != null) button.onClick.AddListener(onClick);
        return button;
    }

    public static Button CreateTabButton(string name, Transform parent, string text, Font font, UnityAction onClick, bool active = false, int fontSize = 13)
    {
        var rect = CreateRect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = CreateLabel("Label", rect, text, font, fontSize, TextAnchor.MiddleCenter, TextPrimary);
        Stretch(label.rectTransform, 4, 2, 4, 2);
        StyleTabButton(button, image, label, active);
        if (onClick != null) button.onClick.AddListener(onClick);
        return button;
    }

    /// <summary>
    /// Clones the scene's authored PageManager search InputField when present, otherwise creates
    /// a matching light input with dark readable text.
    /// </summary>
    public static InputField CreateSearchInput(UmaViewerUI ui, Transform parent, string name, string placeholderText, Font font)
    {
        var template = ui && ui.MobCharactersPageCtrl ? ui.MobCharactersPageCtrl.SearchText : null;
        if (template)
        {
            var cloned = Object.Instantiate(template, parent);
            cloned.name = name;
            cloned.onValueChanged = new InputField.OnChangeEvent();
            cloned.onEndEdit = new InputField.EndEditEvent();
            cloned.onSubmit = new InputField.SubmitEvent();
            cloned.onValidateInput = null;
            cloned.SetTextWithoutNotify(string.Empty);
            cloned.interactable = true;
            cloned.readOnly = false;
            if (cloned.textComponent) cloned.textComponent.color = TextPrimary;
            if (cloned.placeholder is Text ph)
            {
                ph.text = placeholderText;
                ph.color = TextMuted;
            }
            cloned.gameObject.SetActive(true);
            return cloned;
        }

        var rect = CreateRect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(image, GachaViewerTheme.TrackSprite, 1f, new Color(1f, 1f, 1f, 0.92f));
        var input = rect.gameObject.AddComponent<InputField>();
        input.targetGraphic = image;
        var text = CreateLabel("Text", rect, string.Empty, font, 14, TextAnchor.MiddleLeft, TextPrimary);
        Stretch(text.rectTransform, 8, 2, 8, 2);
        input.textComponent = text;
        var placeholder = CreateLabel("Placeholder", rect, placeholderText, font, 13, TextAnchor.MiddleLeft, TextMuted);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        input.placeholder = placeholder;
        return input;
    }

    /// <summary>
    /// Creates a list row using the scene's UmaContainerPrefab when available so every tab shares
    /// the exact same row look-and-feel as Characters / Animations / Sounds / Props / Scenes.
    /// Falls back to a matching styled button row in synthetic/headless tests.
    /// </summary>
    public static GameObject CreateListRow(UmaViewerUI ui, Transform parent, string name, string title,
        string subtitle, Sprite icon, float height, Font font, UnityAction onClick, out Text primaryLabel)
    {
        string combined = string.IsNullOrEmpty(subtitle) ? title : title + "\n" + subtitle;
        if (ui && ui.UmaContainerPrefab)
        {
            var go = Object.Instantiate(ui.UmaContainerPrefab, parent);
            go.name = name;
            var container = go.GetComponent<UmaUIContainer>();
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = new Vector2(0f, height);
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;

            if (container)
            {
                container.Name = combined;
                if (container.Text)
                {
                    container.Text.fontSize = string.IsNullOrEmpty(subtitle) ? 14 : 13;
                    container.Text.color = TextPrimary;
                    container.Text.horizontalOverflow = HorizontalWrapMode.Wrap;
                    container.Text.verticalOverflow = VerticalWrapMode.Truncate;
                    container.Text.supportRichText = false;
                }
                if (container.TextMesh)
                {
                    container.TextMesh.fontSize = string.IsNullOrEmpty(subtitle) ? 14 : 13;
                    container.TextMesh.color = TextPrimary;
                    container.TextMesh.richText = false;
                }
                if (container.Image)
                {
                    container.Image.sprite = icon;
                    container.Image.enabled = icon != null;
                    container.Image.preserveAspect = true;
                }
                if (container.ToggleImage)
                {
                    container.ToggleImage.enabled = false;
                    container.ToggleImage.raycastTarget = false;
                }
                if (container.Button)
                {
                    container.Button.onClick = new Button.ButtonClickedEvent();
                    if (onClick != null) container.Button.onClick.AddListener(onClick);
                }
                primaryLabel = container.Text;
                return go;
            }
        }

        var fallback = CreateRect(name, parent);
        fallback.sizeDelta = new Vector2(0f, height);
        var element = fallback.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = height;
        element.minHeight = height;
        var bg = fallback.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(bg, ActionButtonSprite, 2f, RowSurface);
        var btn = fallback.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.transition = Selectable.Transition.ColorTint;
        btn.colors = GachaViewerTheme.Tints;
        if (onClick != null) btn.onClick.AddListener(onClick);

        float textLeft = 10f;
        if (icon != null)
        {
            var iconRect = CreateRect("Icon", fallback);
            iconRect.anchorMin = new Vector2(0, 0);
            iconRect.anchorMax = new Vector2(0, 1);
            iconRect.offsetMin = new Vector2(4, 4);
            iconRect.offsetMax = new Vector2(height - 4, -4);
            var img = iconRect.gameObject.AddComponent<Image>();
            img.sprite = icon;
            img.preserveAspect = true;
            img.raycastTarget = false;
            textLeft = height + 4f;
        }

        primaryLabel = CreateLabel("Title", fallback, combined, font, string.IsNullOrEmpty(subtitle) ? 14 : 13,
            TextAnchor.MiddleLeft, TextPrimary);
        Stretch(primaryLabel.rectTransform, textLeft, 2, 8, 2);
        primaryLabel.raycastTarget = false;
        return fallback.gameObject;
    }

    public static Text CreateLabel(string name, Transform parent, string text, Font font, int size, TextAnchor anchor, Color color)
    {
        var rect = CreateRect(name, parent);
        var label = rect.gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.text = text;
        label.color = color;
        label.alignment = anchor;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        return label;
    }

    public static RectTransform CreateRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        if (parent) go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    public static void Stretch(RectTransform rect, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    public static RectTransform CreateScrollView(string name, Transform parent, out ScrollRect scroll,
        float spacing = 4f, int padding = 4, bool controlChildHeight = false)
    {
        var scrollRect = CreateRect(name, parent);
        var viewport = CreateRect("Viewport", scrollRect);
        Stretch(viewport);
        viewport.gameObject.AddComponent<Image>().color = ScrollTint;
        viewport.gameObject.AddComponent<RectMask2D>();

        var content = CreateRect("Content", viewport);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;

        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = true;
        layout.childControlHeight = controlChildHeight;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = spacing;
        layout.padding = new RectOffset(padding, padding, padding, padding);

        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 28f;
        return content;
    }
}
