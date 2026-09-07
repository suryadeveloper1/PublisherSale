using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The shared shell every question scene sits in: canvas, heading, tabs,
/// a content area and an optional control bar along the bottom.
///
/// A question scene subclasses this. It never defines Awake, Update or
/// FixedUpdate itself - it uses the OnLab* hooks below.
/// </summary>
[DisallowMultipleComponent]
public abstract class LabScene : MonoBehaviour
{
    // ---- Page layout (1920 x 1080 reference) --------------------------------
    protected const float MX       = 64f;                 // side margin
    protected const float CW       = 1920f - MX * 2f;     // 1792
    const float TabsY    = 156f;
    const float ContentY = 224f;
    const float BarY     = 916f;

    protected readonly List<LabPanel> Panels = new List<LabPanel>();
    readonly List<LabTab> _tabs = new List<LabTab>();
    protected int ActiveIndex;

    // ---- What a subclass must provide ----------------------------------------
    protected abstract string Title { get; }
    protected abstract string Subtitle { get; }
    protected abstract void AddPanels(List<LabPanel> panels);

    /// <summary>Tab widths, one per panel.</summary>
    protected abstract float[] TabWidths { get; }

    /// <summary>Accent used by the tab underline.</summary>
    protected virtual Color Accent { get { return LabTheme.Amber; } }

    // ---- Optional hooks --------------------------------------------------------
    /// <summary>Height of the bottom control bar. Return 0 for no bar.</summary>
    protected virtual float ControlBarHeight { get { return 0f; } }
    protected virtual void BuildControls(Transform bar) { }

    protected virtual void OnLabAwake()   { }
    protected virtual void OnLabUpdate()  { }
    protected virtual void OnLabDisable() { }

    // =========================================================================
    void Awake()
    {
        var root = BuildCanvas();
        BuildHeader(root);

        OnLabAwake();
        AddPanels(Panels);
        BuildTabs(root);

        float barH = ControlBarHeight;
        float contentH = barH > 0f ? 656f : 780f;

        var host = LabUI.NewRect(root, "Content").At(MX, ContentY, CW, contentH);
        for (int i = 0; i < Panels.Count; i++)
        {
            Panels[i].Create(host, CW, contentH);
            Panels[i].SetVisible(false);
        }

        if (barH > 0f)
        {
            var bar = LabUI.Round(root, "Controls", LabTheme.Surface, LabUI.CardRadius)
                           .At(MX, BarY, CW, barH);
            BuildControls(bar.transform);
        }

        Select(0);
    }

    void OnDisable() { OnLabDisable(); }

    // =========================================================================
    RectTransform BuildCanvas()
    {
        var cgo = new GameObject("Canvas", typeof(RectTransform));
        cgo.transform.SetParent(transform, false);

        var canvas = cgo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = cgo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        cgo.AddComponent<GraphicRaycaster>();

        // A fixed 1920 x 1080 root keeps every position predictable.
        var root = LabUI.NewRect(cgo.transform, "Root");
        root.anchorMin = new Vector2(0.5f, 0.5f);
        root.anchorMax = new Vector2(0.5f, 0.5f);
        root.pivot     = new Vector2(0f, 1f);
        root.sizeDelta = new Vector2(1920f, 1080f);
        root.anchoredPosition = new Vector2(-960f, 540f);

        LabUI.Box(root, "Background", LabTheme.Bg).At(0, 0, 1920, 1080);
        LabUI.EnsureEventSystem(transform);

        return root;
    }

    void BuildHeader(Transform root)
    {
        LabUI.Label(root, "Title", Title, LabTheme.Display, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(MX, 54, CW, 50);

        LabUI.Label(root, "Sub", Subtitle, LabTheme.Body, LabTheme.InkDim)
            .At(MX, 104, CW, 26);
    }

    void BuildTabs(Transform root)
    {
        var widths = TabWidths;
        float x = MX;
        for (int i = 0; i < Panels.Count; i++)
        {
            int idx = i;
            float w = widths != null && i < widths.Length ? widths[i] : 260f;
            _tabs.Add(LabUI.Tab(root, Panels[i].TabName, x, TabsY, w, 44f, Accent, () => Select(idx)));
            x += w + 12f;
        }
    }

    protected void Select(int i)
    {
        ActiveIndex = i;
        for (int k = 0; k < Panels.Count; k++)
        {
            _tabs[k].SetSelected(k == i);
            Panels[k].SetVisible(k == i);
        }
    }

    // =========================================================================
    void Update()
    {
        if (Panels.Count > 0) Panels[ActiveIndex].Tick();
        OnLabUpdate();
    }

    void FixedUpdate()
    {
        if (Panels.Count > 0) Panels[ActiveIndex].FixedTick();
    }
}
