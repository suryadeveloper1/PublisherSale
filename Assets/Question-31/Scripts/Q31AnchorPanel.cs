using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a real screen rect that changes shape, with real anchors on the
/// elements inside it. Nothing here is drawn by hand: Unity's own layout does
/// the reflowing, which is the point.
/// </summary>
public class Q31AnchorPanel : LabPanel
{
    public override string TabName { get { return "Anchors, for real"; } }

    static readonly string[] AspectName = { "Monitor  16:9", "Phone  20:9", "Tablet  4:3", "Ultrawide  21:9" };
    static readonly float[]  AspectW    = { 16f, 9f, 4f, 21f };
    static readonly float[]  AspectH    = { 9f, 20f, 3f, 9f };

    const float StageW = 940f, StageH = 460f;

    readonly LabChip[] _chips = new LabChip[4];
    int _aspect = 0;

    RectTransform _screen;
    Text _size;

    protected override void Build()
    {
        BuildStage();
        BuildNotes();
        Refresh();
    }

    void BuildStage()
    {
        var card = LabUI.Card(Root, "S", "One layout, four screens", 0, 0, W, 620);
        _size = LabUI.CardNote(card, "");

        for (int i = 0; i < AspectName.Length; i++)
        {
            int k = i;
            _chips[i] = LabUI.Chip(card, AspectName[i], 28 + i * 232f, LabUI.CardTop, 220, 44,
                                   LabTheme.Blue, () => { _aspect = k; Refresh(); }, 16);
        }

        // The stage the screen sits inside, centred.
        var stage = LabUI.Box(card, "Stage", LabTheme.Bg).At(28, LabUI.CardTop + 60f, StageW, StageH);

        _screen = LabUI.NewRect(stage.transform, "Screen");
        _screen.anchorMin = _screen.anchorMax = _screen.pivot = new Vector2(0.5f, 0.5f);
        var bg = _screen.gameObject.AddComponent<Image>();
        bg.color = LabTheme.Surface;
        bg.raycastTarget = false;

        BuildFakeUI(_screen);
    }

    /// <summary>The four elements, each anchored a different way. Real anchors.</summary>
    void BuildFakeUI(RectTransform screen)
    {
        // 1. Stretch across the top - a header bar.
        var top = LabUI.Round(screen, "TopBar", LabTheme.Blue.A(0.30f), LabUI.ChipRadius);
        var trt = (RectTransform)top.transform;
        trt.anchorMin = new Vector2(0f, 1f);
        trt.anchorMax = new Vector2(1f, 1f);
        trt.pivot     = new Vector2(0.5f, 1f);
        trt.offsetMin = new Vector2(12f, -56f);
        trt.offsetMax = new Vector2(-12f, -12f);
        LabUI.Label(top.transform, "t", "stretch  -  both edges held", 14, LabTheme.Blue, TextAnchor.MiddleCenter).Fill();

        // 2. Top right corner - a pause button.
        var pause = LabUI.Round(screen, "Pause", LabTheme.Amber.A(0.30f), LabUI.ChipRadius);
        var prt = (RectTransform)pause.transform;
        prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(1f, 1f);
        prt.sizeDelta = new Vector2(96f, 44f);
        prt.anchoredPosition = new Vector2(-16f, -68f);
        LabUI.Label(pause.transform, "t", "corner", 13, LabTheme.Amber, TextAnchor.MiddleCenter).Fill();

        // 3. Bottom left - a health bar with a left pivot.
        var health = LabUI.Round(screen, "Health", LabTheme.Green.A(0.30f), LabUI.ChipRadius);
        var hrt = (RectTransform)health.transform;
        hrt.anchorMin = hrt.anchorMax = new Vector2(0f, 0f);
        hrt.pivot     = new Vector2(0f, 0f);
        hrt.sizeDelta = new Vector2(200f, 34f);
        hrt.anchoredPosition = new Vector2(16f, 16f);
        LabUI.Label(health.transform, "t", "pivot 0  -  fills from the left", 12, LabTheme.Green, TextAnchor.MiddleCenter).Fill();

        // 4. Dead centre, anchored to the middle - the mistake.
        var centre = LabUI.Round(screen, "Centre", LabTheme.Red.A(0.30f), LabUI.ChipRadius);
        var crt = (RectTransform)centre.transform;
        crt.anchorMin = crt.anchorMax = crt.pivot = new Vector2(0.5f, 0.5f);
        crt.sizeDelta = new Vector2(300f, 60f);
        crt.anchoredPosition = new Vector2(0f, -30f);
        LabUI.Label(centre.transform, "t", "anchored to the centre, offset by hand", 13, LabTheme.Red, TextAnchor.MiddleCenter).Fill();

        // 5. A second one, anchored centre but pushed far right - the one that escapes.
        var stray = LabUI.Round(screen, "Stray", LabTheme.Red.A(0.30f), LabUI.ChipRadius);
        var srt = (RectTransform)stray.transform;
        srt.anchorMin = srt.anchorMax = srt.pivot = new Vector2(0.5f, 0.5f);
        srt.sizeDelta = new Vector2(150f, 44f);
        srt.anchoredPosition = new Vector2(400f, 60f);
        LabUI.Label(stray.transform, "t", "+400 from centre", 12, LabTheme.Red, TextAnchor.MiddleCenter).Fill();
    }

    void BuildNotes()
    {
        var card = LabUI.Card(Root, "N", "Position is the last thing to be decided, not the first", 0, 644, W, 136);

        float cw = (W - 56f - 36f) / 4f;
        Note(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue,  "Stretch anchor",
             "Both edges are held, so the element grows with the screen. Top bars, backgrounds, full-width panels.");
        Note(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Amber, "Corner anchor",
             "Glued to one corner and keeps its size. Pause buttons, coin counters, anything that must stay a fixed size.");
        Note(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Green, "Pivot",
             "The element's own origin. Set it to 0 on a health bar so scaling the width empties it from the left.");
        Note(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Red,   "Centre plus an offset",
             "The mistake. It looks fine at the resolution you designed at, and walks off the edge of anything narrower.");
    }

    void Note(Transform card, float x, float w, Color c, string name, string body)
    {
        LabUI.Box(card, "d", c).At(x, LabUI.CardTop, 3, 54);
        LabUI.Label(card, "n", name, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x + 14, LabUI.CardTop - 2, w - 14, 24);
        LabUI.Label(card, "b", body, LabTheme.Caption, LabTheme.InkMid).At(x + 14, LabUI.CardTop + 22, w - 14, 44);
    }

    void Refresh()
    {
        for (int i = 0; i < _chips.Length; i++) _chips[i].SetSelected(i == _aspect);

        float ar = AspectW[_aspect] / AspectH[_aspect];
        float w = StageW - 40f, h = w / ar;
        if (h > StageH - 40f) { h = StageH - 40f; w = h * ar; }

        _screen.sizeDelta = new Vector2(w, h);
        _screen.anchoredPosition = Vector2.zero;

        _size.text = AspectW[_aspect] + " : " + AspectH[_aspect] + "   -   " + Mathf.RoundToInt(w) + " x " + Mathf.RoundToInt(h) + " on screen here";
    }
}
