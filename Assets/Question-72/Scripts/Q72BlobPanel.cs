using UnityEngine;

/// <summary>Section 3 - the cheapest shadow is the one you did not render.</summary>
public class Q72BlobPanel : LabPanel
{
    public override string TabName { get { return "The cheapest shadow"; } }

    protected override void Build()
    {
        BuildBlob();
        BuildAnswer();
    }

    void BuildBlob()
    {
        var card = LabUI.Card(Root, "B", "Most mobile games do not render a character shadow at all", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "There is a dark oval under the feet, and that is the whole thing. It costs one transparent quad, and " +
            "in most situations it reads just as well.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 66);

        LabUI.Label(card, "b",
            "<b>A blob shadow is not a compromise so much as a different answer.</b>  A real shadow needs a depth " +
            "pass from the light, a map large enough to be sharp, bias tuned to avoid two different artefacts, and " +
            "a cascade scheme to keep it usable at distance. A blob needs a texture and a quad.\n\n" +
            "So the rule most mobile projects settle on is: <b>realtime shadows on the few things that matter</b> - " +
            "the player, a boss - <b>and blobs on everything else</b>. Crowds, props, small enemies.\n\n" +
            "<b>And it composes with the rest.</b>  Blob shadows are unaffected by shadow distance, so nothing pops " +
            "when a character crosses forty metres. That alone solves the fourth symptom on the first tab.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 76f, 1020, 220);

        var box = LabUI.Round(card, "W", LabTheme.Amber.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "WHERE A BLOB IS NOT ENOUGH", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "When the shadow carries information the player needs.\n\n" +
            "A platformer where you judge a landing by the shadow. A stealth game where the shape tells you what is " +
            "around the corner. A game where the light itself is a mechanic.\n\n" +
            "Which is the same principle as everywhere else in this section: spend on the thing the player is " +
            "actually reading, and find a cheap answer for everything else.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);

        LabUI.Label(card, "f",
            "Worth saying out loud in an interview: it shows you think about the frame budget as something to " +
            "allocate rather than something to trim.",
            LabTheme.Body, LabTheme.InkDim).At(28, 358, 1020, 50);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "How to say it, in the order that shows you understand the mechanism", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"A shadow map is a depth picture taken from the light's point of view, and its resolution is limited. " +
            "<b>Acne</b> is what happens when that resolution is not enough and a surface reads as hidden from " +
            "itself - the fix is bias. But raise plain depth bias too far and the shadow slides off the object, " +
            "which is <b>peter-panning</b>; so I keep depth bias small and use <b>normal bias</b>, which pushes " +
            "along the surface's own facing instead.\n\n" +
            "<b>Cascades</b> mean several shadow maps by distance rather than one stretched across the level - near " +
            "sharp, far blurry - but each cascade is its own render pass, so on mobile I keep it to one or two. In " +
            "practice the biggest win is cutting shadow distance, and for a lot of objects I use a blob shadow " +
            "instead of a real one.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 220);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 220);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE ONE SENTENCE UNDER ALL OF IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Both faults are two ends of the same slider.\n\n" +
            "Anyone can name acne or peter-panning. Saying that fixing one causes the other, and that normal bias " +
            "is the way out, is what shows you have sat with the slider rather than read the glossary.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 156);

        LabUI.Label(card, "f",
            "The first tab is that slider, on a real light, with a real floor to show it on.",
            LabTheme.Body, LabTheme.InkDim).At(28, LabUI.CardTop + 232f, 1100, 40);
    }
}
