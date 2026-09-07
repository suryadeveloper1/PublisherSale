using UnityEngine;

/// <summary>Section 2 - the mobile-specific half, which is the part that surprises people.</summary>
public class Q65TilePanel : LabPanel
{
    public override string TabName { get { return "Why mobile is different"; } }

    protected override void Build()
    {
        BuildTile();
        BuildTrees();
    }

    void BuildTile()
    {
        var card = LabUI.Card(Root, "T", "A mobile GPU is not a small desktop GPU", 0, 0, W, 396);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Mobile GPUs are <b>tile-based</b>. The screen is cut into small tiles, and each one is worked out " +
            "entirely in fast on-chip memory before being written out once.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 820, 74);

        LabUI.Label(card, "b",
            "That design's biggest saving is <b>hidden surface removal</b>: within a tile, the hardware works out " +
            "which fragments will be covered and never shades them at all. It is more aggressive than a desktop " +
            "early-Z, and it is a large part of why phones can render what they do.\n\n" +
            "<b>And clip() turns it off.</b>  Once a pixel's survival depends on running the shader, the hardware " +
            "can no longer decide in advance - so the whole optimisation stops applying to that draw.\n\n" +
            "Which is the answer to the surprising half of this question: <b>cutout is not cheap on mobile.</b>  It " +
            "is cheaper than blending, and considerably more expensive than opaque.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 820, 200);

        var box = LabUI.Round(card, "B", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(880, LabUI.CardTop, W - 908, 236);
        LabUI.Box(box.transform, "acc", LabTheme.Red).At(0, 0, W - 908, 3);
        LabUI.Label(box.transform, "k", "SO A DENSE FOLIAGE SCENE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 956, 18);
        LabUI.Label(box.transform, "b",
            "goes GPU-bound on a phone faster than almost anything else - hundreds of overlapping cutout quads, " +
            "each one preventing the hardware from skipping the ones behind it.\n\n" +
            "It looks like a modest scene. It is one of the most expensive things you can build for mobile.",
            LabTheme.Small, LabTheme.InkMid).At(24, 50, W - 956, 170);

        LabUI.Label(card, "f",
            "Being able to say <b>tile-based</b> and <b>hidden surface removal</b> is what separates this answer " +
            "from a general one about transparency.",
            LabTheme.Body, LabTheme.InkMid).At(28, 306, 820, 66);
    }

    void BuildTrees()
    {
        var card = LabUI.Card(Root, "W", "So why are trees cutout anyway?", 0, 420, W, 360);

        float cw = (W - 56f - 24f) / 3f;

        Reason(card, 28, cw, LabTheme.Green, "The edge has to be sharp",
               "A leaf needs a hard silhouette. Alpha blending gives a soft one, and at a distance it turns the " +
               "canopy into grey mush.");

        Reason(card, 28 + cw + 12f, cw, LabTheme.Blue, "It writes depth, so it sorts",
               "Cutout foliage sorts like any opaque object. Blended foliage would need back-to-front ordering per " +
               "tree, and would still be wrong where branches overlap.");

        Reason(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "So it is a compromise",
               "Cheaper than blending, dearer than opaque, and the only one that gives a correct-looking canopy. " +
               "It is chosen knowingly rather than by default.");

        LabUI.Label(card, "f",
            "<b>And the practical mitigation is geometry, not shaders.</b>  Make the leaf card hug the leaf. Most " +
            "of a foliage scene's cost is the transparent corners of rectangular quads - and cutting a quad down to " +
            "a rough leaf shape can halve the shaded area without changing a single pixel of what is visible.",
            LabTheme.Body, LabTheme.InkMid).At(28, 288, W - 56, 66);
    }

    void Reason(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 190);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 52);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 82, cw - 44, 98);
    }
}
