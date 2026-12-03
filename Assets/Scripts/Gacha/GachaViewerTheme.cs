using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Viewer-side styling shared by the gacha selector, replay HUD and results. Sprites, tints and
/// colours are the ones LiveScene's own playback UI (Canvas/Trigger/Bottom and its settings
/// Panel) is authored with, loaded from Resources so the live scene need not be open.
/// Missing sprites fall back to the caller's existing surface instead of failing.
/// </summary>
public static class GachaViewerTheme
{
    const string Root = "UI/Common/";
    // LiveScene Open/Close/seek-handle buttons.
    public const string ButtonSprite = Root + "utx_btn_menu_00";
    // LiveScene settings Panel backing.
    public const string PanelSprite = Root + "utx_frm_resourcebase_00_sl";
    // LiveScene seek Slider Background / Fill.
    public const string TrackSprite = Root + "utx_frm_emptybase_00_sl";
    public const string FillSprite = Root + "utx_btn_circle_m_00_sl #29";

    public static readonly Color ButtonText = new Color(0.28f, 0.22f, 0.16f, 1);   // Open/Close/handle labels
    public static readonly Color PanelText = new Color(0.19607843f, 0.19607843f, 0.19607843f, 1); // settings labels
    public static readonly Color PanelTint = new Color(1, 1, 1, 0.53f);           // settings Panel alpha

    public static ColorBlock Tints
    {
        get
        {
            var colors = ColorBlock.defaultColorBlock;
            colors.normalColor = Color.white;
            colors.highlightedColor = colors.selectedColor = new Color(0.9607843f, 0.9607843f, 0.9607843f, 1);
            colors.pressedColor = new Color(0.78431374f, 0.78431374f, 0.78431374f, 1);
            colors.disabledColor = new Color(0.78431374f, 0.78431374f, 0.78431374f, 0.5019608f);
            colors.colorMultiplier = 1;
            return colors;
        }
    }

    public static Sprite Load(string path) => Resources.Load<Sprite>(path);

    /// <summary>Applies a sliced theme sprite; keeps <paramref name="fallback"/> if the sprite is unavailable.</summary>
    public static bool Apply(Image image, string spritePath, float pixelsPerUnitMultiplier, Color color, Image fallback = null)
    {
        var sprite = Load(spritePath);
        if (sprite)
        {
            image.sprite = sprite;
            image.type = UnityEngine.UI.Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
            image.color = color;
            return true;
        }
        if (fallback)
        {
            image.sprite = fallback.sprite; image.type = fallback.type; image.color = fallback.color;
            image.material = fallback.material; image.pixelsPerUnitMultiplier = fallback.pixelsPerUnitMultiplier;
        }
        else image.color = color;
        return false;
    }

    public static void Panel(Image image, Image fallback = null) => Apply(image, PanelSprite, 1, PanelTint, fallback);

    public static void Button(Button button, Image target, Text label, Image fallback = null)
    {
        Apply(target, ButtonSprite, 3, Color.white, fallback);
        button.targetGraphic = target;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = Tints;
        if (label) label.color = ButtonText;
    }

    /// <summary>LiveScene seek bar: emptybase track, circle fill, menu-button handle.</summary>
    public static Slider Slider(RectTransform rect, float min, float max, Image fallback = null)
    {
        var hit = rect.gameObject.AddComponent<Image>(); hit.color = Color.clear;
        var background = Child("Background", rect);
        Anchor(background, new Vector2(0, 0.25f), new Vector2(1, 0.75f));
        var backgroundImage = background.gameObject.AddComponent<Image>();
        Apply(backgroundImage, TrackSprite, 1, Color.white, fallback);
        backgroundImage.raycastTarget = false;
        var fillArea = Child("Fill Area", rect);
        Anchor(fillArea, new Vector2(0, 0.25f), new Vector2(1, 0.75f));
        fillArea.offsetMin = new Vector2(5, 0); fillArea.offsetMax = new Vector2(-15, 0);
        var fill = Child("Fill", fillArea);
        fill.sizeDelta = new Vector2(10, 0);
        var fillImage = fill.gameObject.AddComponent<Image>();
        if (!Apply(fillImage, FillSprite, 7, Color.white)) fillImage.color = new Color(1, 1, 1, 0);
        fillImage.raycastTarget = false;
        var area = Child("Handle Slide Area", rect);
        Anchor(area, Vector2.zero, Vector2.one);
        area.offsetMin = new Vector2(10, 0); area.offsetMax = new Vector2(-10, 0);
        var handle = Child("Handle", area);
        handle.sizeDelta = new Vector2(24, 0);
        var handleImage = handle.gameObject.AddComponent<Image>();
        Apply(handleImage, ButtonSprite, 3, Color.white, fallback);
        var slider = rect.gameObject.AddComponent<Slider>();
        slider.fillRect = fill; slider.handleRect = handle; slider.targetGraphic = handleImage;
        slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
        slider.transition = Selectable.Transition.ColorTint; slider.colors = Tints;
        slider.minValue = min; slider.maxValue = max;
        return slider;
    }

    static RectTransform Child(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false); return (RectTransform)go.transform;
    }

    static void Anchor(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
