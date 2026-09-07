using UnityEngine;

/// <summary>Section 2 - the two kinds of rebuild, and which change causes which.</summary>
public class Q30KindsPanel : LabPanel
{
    public override string TabName { get { return "Two rebuilds, not one"; } }

    protected override void Build()
    {
        BuildTwo();
        BuildTable();
    }

    void BuildTwo()
    {
        var card = LabUI.Card(Root, "T", "There are two rebuilds, and they cost differently", 0, 0, W, 300);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "L", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 210);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "1.  Layout rebuild", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Vertical and Horizontal Layout Groups, and Content Size Fitters, measure their children again and " +
            "decide where everything goes.\n\n" +
            "This is the expensive half, and it compounds: a layout group inside a layout group inside a fitter " +
            "re-measures the whole subtree, and the cost grows far faster than the element count.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 140);

        var b = LabUI.Round(card, "G", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 210);
        LabUI.Box(b.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "2.  Graphic rebuild, and batching", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "Every element's mesh is regenerated and merged into batches for the canvas.\n\n" +
            "Cheaper per element than layout, but it happens to the entire canvas, so on a large one it is the part " +
            "that shows up as a spike when a single number changes.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 140);

        LabUI.Label(card, "prof",
            "In the Profiler these are <b>Canvas.SendWillRenderCanvases</b> and <b>Canvas.BuildBatch</b>. Recognising " +
            "those two names is genuinely half the answer to this question - they are how you prove a UI problem " +
            "rather than suspect one.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "W", "Which change causes which rebuild", 0, 324, W, 456);

        LabUI.Label(card, "h1", "YOU CHANGED THIS",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 400, 18);
        LabUI.Label(card, "h2", "LAYOUT REBUILD",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(448,  LabUI.CardTop, 240, 18);
        LabUI.Label(card, "h3", "GRAPHIC REBUILD",   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(708,  LabUI.CardTop, 240, 18);
        LabUI.Label(card, "h4", "WHAT THAT MEANS FOR YOU", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(968, LabUI.CardTop, W - 1024, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, "A text's content", "only with a Size Fitter", true,
            "The common case. Write to it once per change, not once per frame.");
        Row(card, 174, "An image's colour or alpha", "no", true,
            "Cheap, and safe to animate - it never touches layout.");
        Row(card, 240, "A RectTransform's size or position", "yes", true,
            "The expensive one. Animating a position inside a layout group is the worst combination there is.");
        Row(card, 306, "A CanvasGroup's alpha", "no", false,
            "Neither. Which is exactly why fades belong here rather than in per-element colours.");
        Row(card, 372, "SetActive on an object", "yes", true,
            "Both, and on the way back too. Prefer a CanvasGroup, or disabling the Canvas component.");
    }

    void Row(Transform card, float y, string what, string layout, bool graphic, string means)
    {
        bool layoutYes = layout != "no";
        Color c = !layoutYes && !graphic ? LabTheme.Green : layoutYes ? LabTheme.Red : LabTheme.Amber;

        LabUI.Box(card, "d", c).At(28, y + 2, 3, 44);
        LabUI.Label(card, "w", what, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 400, 24);
        LabUI.Label(card, "l", layout, 17, layoutYes ? LabTheme.Red : LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(448, y, 250, 46);
        LabUI.Label(card, "g", graphic ? "yes" : "no", 17, graphic ? LabTheme.Amber : LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(708, y, 240, 24);
        LabUI.Label(card, "m", means, 16, LabTheme.InkMid).At(968, y, W - 1024, 48);
    }
}
