using UnityEngine;

/// <summary>Section 3 - the three modes as a table, and where each belongs.</summary>
public class Q65TablePanel : LabPanel
{
    public override string TabName { get { return "Which one, for what"; } }

    protected override void Build()
    {
        BuildTable();
        BuildCheck();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Three modes, three quite different bills", 0, 0, W, 396);

        LabUI.Label(card, "h1", "MODE",     LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "WHAT THE GPU DOES", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h3", "COST",     LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(848, LabUI.CardTop, 280, 18);
        LabUI.Label(card, "h4", "USE IT FOR", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1148, LabUI.CardTop, W - 1204, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green, "Opaque",
            "Writes depth first, so hidden pixels are never shaded.",
            "Cheapest, by a long way",
            "Walls, ground, characters - about ninety per cent of a scene.");

        Row(card, 200, LabTheme.Amber, "Alpha Clip  (cutout)",
            "The shader decides per pixel, so early depth rejection stops working.",
            "In between - and genuinely expensive on mobile",
            "Leaves, chain-link, hair - anywhere the edge must be sharp.");

        Row(card, 292, LabTheme.Red, "Alpha Blend",
            "Reads what is behind and mixes with it. Writes no depth at all.",
            "Dearest: full overdraw, and a sorting problem",
            "Glass, smoke, UI, particles.");
    }

    void Row(Transform card, float y, Color c, string mode, string what, string cost, string use)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 72);
        LabUI.Label(card, "m", mode, 19, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 300, 50);
        LabUI.Label(card, "w", what, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(348,  y, 480, 72);
        LabUI.Label(card, "c", cost, 16, c,               TextAnchor.UpperLeft).At(848,  y, 280, 72);
        LabUI.Label(card, "u", use,  16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1148, y, W - 1204, 72);
    }

    void BuildCheck()
    {
        var card = LabUI.Card(Root, "C", "How to see it on your own scene, in five minutes", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Scene view, the draw-mode dropdown at the top left, <b>Overdraw</b>.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 820, 40);

        LabUI.Label(card, "b",
            "Everything renders as a faint additive layer, so the more times a pixel is shaded the whiter it gets. " +
            "Open your heaviest scene in it and the answer is immediate and specific.\n\n" +
            "Then start a smoke system and watch the white patch appear. Halve the particle size and look again - " +
            "the drop is larger than halving the particle count, because area goes with the square.\n\n" +
            "<b>And the same view answers the foliage question.</b>  A canopy that looks light in the normal view " +
            "is often solid white in Overdraw, and that is the whole explanation for a frame rate nobody could " +
            "account for.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 48f, 820, 200);

        var box = LabUI.Round(card, "S", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(880, LabUI.CardTop, W - 908, 236);
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, W - 908, 3);
        LabUI.Label(box.transform, "k", "THE ANSWER IN ONE SENTENCE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 956, 18);
        LabUI.Label(box.transform, "q",
            "\"Opaque is cheapest because the GPU can reject hidden pixels before shading them. Alpha clip moves " +
            "that decision into the shader, so on a tile-based mobile GPU it disables hidden surface removal. " +
            "Alpha blend has to read what is behind and writes no depth, so every layer shades every pixel.\"",
            19, LabTheme.Green).At(24, 52, W - 956, 170);

        LabUI.Label(card, "f",
            "Note what that sentence does not say: it never mentions transparency being \"slow\". It says what each " +
            "mode prevents the hardware from doing, which is the actual mechanism.",
            LabTheme.Body, LabTheme.InkMid).At(28, 288, 820, 60);
    }
}
