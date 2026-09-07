using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>
/// Small builders that create an interface from code.
/// Everything is anchored top-left, so a position is always (x from left, y from top)
/// inside a 1920 x 1080 reference canvas.
/// </summary>
public static class LabUI
{
    public const int   CardRadius = 14;
    public const int   ChipRadius = 8;
    public const float CardPad    = 28f;
    public const float CardTop    = 68f;   // where card content starts under the heading

    // ---- Layout -----------------------------------------------------------
    public static RectTransform NewRect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot     = new Vector2(0f, 1f);
        rt.anchoredPosition = Vector2.zero;
        return rt;
    }

    /// <summary>Place at (x, y) from the parent's top-left with size (w, h).</summary>
    public static T At<T>(this T c, float x, float y, float w, float h) where T : Component
    {
        var rt = (RectTransform)c.transform;
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return c;
    }

    public static T Fill<T>(this T c, float pad = 0f) where T : Component
    {
        var rt = (RectTransform)c.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot     = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(pad, pad);
        rt.offsetMax = new Vector2(-pad, -pad);
        return c;
    }

    /// <summary>Centre the pivot so the element can be rotated or scaled about its middle.</summary>
    public static T Pivoted<T>(this T c) where T : Component
    {
        var rt = (RectTransform)c.transform;
        var size = rt.sizeDelta;
        var pos  = rt.anchoredPosition;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(pos.x + size.x * 0.5f, pos.y - size.y * 0.5f);
        return c;
    }

    // ---- Primitives --------------------------------------------------------
    /// <summary>A flat rectangle. Use for hairlines, bars and thin marks.</summary>
    public static Image Box(Transform parent, string name, Color color)
    {
        var rt = NewRect(parent, name);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    /// <summary>A rectangle with soft corners.</summary>
    public static Image Round(Transform parent, string name, Color color, int radius)
    {
        var img = Box(parent, name, color);
        img.sprite = LabTheme.RoundedRect(radius);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        return img;
    }

    /// <summary>
    /// A centre-anchored box, positioned by an offset from the parent's middle
    /// (y counts upwards). Use it when the element needs to rotate or scale, or
    /// when it will be parented to something that does.
    /// </summary>
    public static Image Centered(Transform parent, string name, Color color, int radius,
                                 float x, float y, float w, float h)
    {
        var img = radius > 0 ? Round(parent, name, color, radius) : Box(parent, name, color);
        var rt = (RectTransform)img.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, y);
        return img;
    }

    public static Text Label(Transform parent, string name, string text, int size, Color color,
                             TextAnchor anchor = TextAnchor.UpperLeft, FontStyle style = FontStyle.Normal)
    {
        var rt = NewRect(parent, name);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = LabTheme.Font;
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = anchor;
        t.fontStyle = style;
        t.lineSpacing = 1.15f;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.supportRichText = true;
        return t;
    }

    // ---- Card ---------------------------------------------------------------
    public static RectTransform Card(Transform parent, string name, string title,
                                     float x, float y, float w, float h)
    {
        var bg = Round(parent, name, LabTheme.Surface, CardRadius).At(x, y, w, h);

        if (!string.IsNullOrEmpty(title))
            Label(bg.transform, "Title", title.ToUpperInvariant(), LabTheme.Caption, LabTheme.Ink,
                  TextAnchor.UpperLeft, FontStyle.Bold).At(CardPad, 26f, w - CardPad * 2f, 20f);

        return (RectTransform)bg.transform;
    }

    /// <summary>Right-aligned note on a card's heading line.</summary>
    public static Text CardNote(RectTransform card, string text)
    {
        float w = card.sizeDelta.x;
        return Label(card, "Note", text, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperRight)
            .At(CardPad, 26f, w - CardPad * 2f, 20f);
    }

    public static Image Hairline(Transform parent, float x, float y, float w)
    {
        return Box(parent, "Hairline", LabTheme.Line).At(x, y, w, 1f);
    }

    // ---- Buttons -------------------------------------------------------------
    public static LabChip Chip(Transform parent, string text, float x, float y, float w, float h,
                               Color accent, UnityAction onClick, int fontSize = 15)
    {
        var rt = NewRect(parent, "Chip " + text);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);

        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = LabTheme.RoundedRect(ChipRadius);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        img.raycastTarget = true;

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;   // we drive the colours ourselves
        if (onClick != null) btn.onClick.AddListener(onClick);

        var label = Label(rt, "Text", text, fontSize, LabTheme.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
        label.Fill();

        var chip = new LabChip { Root = rt, Bg = img, Label = label, Accent = accent };
        chip.SetSelected(false);
        return chip;
    }

    /// <summary>A text tab with an underline indicator.</summary>
    public static LabTab Tab(Transform parent, string text, float x, float y, float w, float h,
                             Color accent, UnityAction onClick)
    {
        var rt = NewRect(parent, "Tab " + text);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);

        var hit = rt.gameObject.AddComponent<Image>();
        hit.color = Color.clear;
        hit.raycastTarget = true;

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = hit;
        btn.transition = Selectable.Transition.None;
        if (onClick != null) btn.onClick.AddListener(onClick);

        var label = Label(rt, "Text", text, 20, LabTheme.InkDim, TextAnchor.MiddleLeft, FontStyle.Bold)
            .At(0f, 0f, w, h - 6f);

        var bar = Box(rt, "Bar", accent).At(0f, h - 3f, w, 3f);

        var tab = new LabTab { Root = rt, Label = label, Bar = bar, Accent = accent };
        tab.SetSelected(false);
        return tab;
    }

    /// <summary>A draggable slider, built the way the UI package expects.</summary>
    public static UnityEngine.UI.Slider Slider(Transform parent, float x, float y, float w, float h,
                                float min, float max, float value, Color accent,
                                UnityEngine.Events.UnityAction<float> onChange)
    {
        var root = NewRect(parent, "Slider");
        root.anchoredPosition = new Vector2(x, -y);
        root.sizeDelta = new Vector2(w, h);

        var bg = Round(root, "Background", LabTheme.Surface2, 6);
        bg.raycastTarget = true;   // so clicking the track works, not just dragging the handle
        bg.Fill();

        var fillArea = NewRect(root, "Fill Area");
        fillArea.anchorMin = Vector2.zero;
        fillArea.anchorMax = Vector2.one;
        fillArea.offsetMin = Vector2.zero;
        fillArea.offsetMax = Vector2.zero;

        var fill = Round(fillArea, "Fill", accent.A(0.55f), 6);
        var fillRT = (RectTransform)fill.transform;
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = new Vector2(0f, 1f);
        fillRT.offsetMin = Vector2.zero;
        fillRT.offsetMax = Vector2.zero;
        fillRT.sizeDelta = new Vector2(h, 0f);

        var handleArea = NewRect(root, "Handle Slide Area");
        handleArea.anchorMin = Vector2.zero;
        handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(h * 0.5f, 0f);
        handleArea.offsetMax = new Vector2(-h * 0.5f, 0f);

        var handle = Round(handleArea, "Handle", accent, 6);
        handle.raycastTarget = true;
        var handleRT = (RectTransform)handle.transform;
        handleRT.anchorMin = new Vector2(0f, 0f);
        handleRT.anchorMax = new Vector2(0f, 1f);
        handleRT.offsetMin = Vector2.zero;
        handleRT.offsetMax = Vector2.zero;
        handleRT.sizeDelta = new Vector2(h + 6f, 0f);

        var s = root.gameObject.AddComponent<UnityEngine.UI.Slider>();
        s.transition = Selectable.Transition.None;
        s.fillRect = fillRT;
        s.handleRect = handleRT;
        s.targetGraphic = handle;
        s.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
        s.minValue = min;
        s.maxValue = max;
        s.wholeNumbers = false;
        s.value = value;
        if (onChange != null) s.onValueChanged.AddListener(onChange);
        return s;
    }

    /// <summary>Shows a floating note while the pointer is over an element.</summary>
    public static void Tooltip(Component target, RectTransform tip)
    {
        tip.gameObject.SetActive(false);
        var trig = target.gameObject.AddComponent<EventTrigger>();

        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ => tip.gameObject.SetActive(true));
        trig.triggers.Add(enter);

        var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ => tip.gameObject.SetActive(false));
        trig.triggers.Add(exit);
    }

    /// <summary>Makes sure the scene has something that can dispatch UI clicks.</summary>
    public static void EnsureEventSystem(Transform parent)
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;

        var es = new GameObject("EventSystem", typeof(EventSystem));
        es.transform.SetParent(parent, false);
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }
}

/// <summary>A pill button that can look selected, or act as a plain action.</summary>
public class LabChip
{
    public RectTransform Root;
    public Image Bg;
    public Text Label;
    public Color Accent;

    public void SetSelected(bool on)
    {
        Bg.color    = on ? Accent.A(0.18f) : LabTheme.Surface2;
        Label.color = on ? Accent : LabTheme.InkDim;
    }

    /// <summary>Always-on styling for buttons that are not part of a group.</summary>
    public void AsAction()
    {
        Bg.color    = Accent.A(0.16f);
        Label.color = Accent;
    }

    public void SetText(string t) { Label.text = t; }
}

/// <summary>A tab header with an underline.</summary>
public class LabTab
{
    public RectTransform Root;
    public Text Label;
    public Image Bar;
    public Color Accent;

    public void SetSelected(bool on)
    {
        Label.color = on ? LabTheme.Ink : LabTheme.InkDim;
        Bar.color   = on ? Accent : LabTheme.Line;
    }
}
