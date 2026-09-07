using UnityEngine;

/// <summary>Section 2 - three things called transparent that behave nothing alike.</summary>
public class Q24KindsPanel : LabPanel
{
    public override string TabName { get { return "Three kinds of see-through"; } }

    protected override void Build()
    {
        BuildKinds();
        BuildQueue();
    }

    void BuildKinds()
    {
        var card = LabUI.Card(Root, "K", "Three surface types, three different bills", 0, 0, W, 452);

        float cw = (W - 56f - 24f) / 3f;

        Kind(card, 28, cw, LabTheme.Red, "Alpha Blend", "real transparency",
             "Mixes with whatever is behind it. Glass, water, a curtain, a UI panel.",
             new[] { "Sorted by distance, so order can go wrong",
                     "No depth write, so full overdraw",
                     "The most expensive of the three, on both counts" },
             "Queue 3000");

        Kind(card, 28 + cw + 12f, cw, LabTheme.Green, "Alpha Clip", "cutout",
             "Each pixel is either fully there or fully gone. Leaves, chain-link, hair cards, grates.",
             new[] { "Writes depth, so it sorts like an opaque object",
                     "No blending, so no back-to-front problem",
                     "Cheap - but it can break early-Z on some mobile GPUs" },
             "Queue 2450");

        Kind(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "Additive", "light, not surface",
             "Adds its colour to what is behind. Fire, magic, glow, muzzle flash.",
             new[] { "Addition does not care about order, so sorting is a non-issue",
                     "Still no depth write, so overdraw is full",
                     "Cheap per pixel, ruinous when it covers the screen" },
             "Queue 3000");

        LabUI.Label(card, "f",
            "Which is why the single most useful move on a transparency problem is to ask whether it needs to be " +
            "blended at all. Leaves and fences almost never do - and the moment they become <b>Alpha Clip</b>, both " +
            "the sorting bug and most of the cost go away together.",
            LabTheme.Body, LabTheme.InkMid).At(28, 396, W - 56, 46);
    }

    void Kind(Transform card, float x, float cw, Color c, string name, string tag, string what, string[] facts, string queue)
    {
        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 314);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);

        LabUI.Label(box.transform, "n", name, 22, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 130, 28);
        LabUI.Label(box.transform, "q", queue, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperRight).At(22, 28, cw - 44, 18);
        LabUI.Label(box.transform, "t", tag, LabTheme.Caption, LabTheme.InkDim).At(22, 52, cw - 44, 18);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink).At(22, 78, cw - 44, 62);
        LabUI.Hairline(box.transform, 22, 148, cw - 44);

        for (int i = 0; i < facts.Length; i++)
        {
            float y = 162f + i * 50f;
            LabUI.Box(box.transform, "d", c).At(22, y + 4, 3, 18);
            LabUI.Label(box.transform, "f", facts[i], LabTheme.Small, LabTheme.InkMid).At(36, y, cw - 60, 46);
        }
    }

    void BuildQueue()
    {
        var card = LabUI.Card(Root, "Q", "Why the order goes wrong, and why it is not a bug", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Unity sorts transparent objects by <b>the distance to the object's centre</b>, not per pixel.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 780, 34);

        LabUI.Label(card, "b",
            "One number for the whole object. So two transparent objects that intersect, or a small one sitting " +
            "inside a large one, have no single correct answer - and as the camera moves the two centres swap over " +
            "and the whole object flips in front of the other.\n\n" +
            "It looks like a glitch. It is the arithmetic doing exactly what it says: <b>a per-object sort cannot " +
            "express a per-pixel truth.</b>\n\n" +
            "Saying that sentence in an interview is worth more than listing the fixes, because it explains why the " +
            "fixes are all workarounds.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 44f, 780, 190);

        var trap = LabUI.Round(card, "T", LabTheme.Amber.A(0.10f), LabUI.CardRadius)
            .At(844, LabUI.CardTop, W - 872, 214);
        LabUI.Box(trap.transform, "acc", LabTheme.Amber).At(0, 0, W - 872, 3);
        LabUI.Label(trap.transform, "k", "THE FOLLOW-UP QUESTION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 920, 18);
        LabUI.Label(trap.transform, "q", "\"So turn depth write on for transparents - problem solved?\"",
                    19, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 46, W - 920, 52);
        LabUI.Label(trap.transform, "a",
            "No - it trades the bug for a worse one. A transparent object that writes depth blocks whatever is behind " +
            "it, so you can no longer see through it, which was the entire point.\n\n" +
            "There is a real trick nearby: a two-pass shader where pass one writes depth only and pass two draws the " +
            "colour. It makes one object sort correctly against itself - transparent hair is the classic case - and " +
            "it costs twice.",
            LabTheme.Small, LabTheme.InkMid).At(24, 100, W - 920, 106);
    }
}
