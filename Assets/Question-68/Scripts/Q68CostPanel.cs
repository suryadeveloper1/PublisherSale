using UnityEngine;

/// <summary>Section 2 - the list, priced, and the decision for each.</summary>
public class Q68CostPanel : LabPanel
{
    public override string TabName { get { return "Priced, one by one"; } }

    protected override void Build()
    {
        BuildTable();
        BuildWhy();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Do not split the list into yes and no. Split it by price.", 0, 0, W, 428);

        LabUI.Label(card, "h1", "EFFECT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "WHAT IT COSTS ON A PHONE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 520, 18);
        LabUI.Label(card, "h3", "THE DECISION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(888, LabUI.CardTop, W - 944, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green, "Colour grading",
            "Close to free. One pass, one lookup per pixel.",
            "Keep it. It is the largest single share of the look, for almost nothing.");

        Row(card, 174, LabTheme.Green, "Vignette",
            "Close to free. A darkening curve on the same pass.",
            "Keep it. Cheap, and it does a lot of the mood.");

        Row(card, 240, LabTheme.Amber, "Bloom",
            "Dear. The screen is scaled down and blurred several times over.",
            "Keep it, on low quality with the downscale raised. Nobody will see the difference.");

        Row(card, 306, LabTheme.Red, "Depth of Field",
            "Very dear. Needs the depth texture and then a wide blur.",
            "Off in gameplay. Save it for cutscenes and photo mode, where the frame budget is different.");

        Row(card, 372, LabTheme.Red, "Motion Blur",
            "Very dear, and it makes some people ill.",
            "Off on mobile. Small gain, steady stream of complaints.");
    }

    void Row(Transform card, float y, Color c, string name, string cost, string call)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 46);
        LabUI.Label(card, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 30);
        LabUI.Label(card, "c", cost, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(348, y, 520, 52);
        LabUI.Label(card, "a", call, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(888, y, W - 944, 52);
    }

    void BuildWhy()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "W", "Why the expensive ones are expensive", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>They read the whole screen again, more than once.</b>\n\n" +
            "Bloom scales the frame down, blurs it, scales it up and adds it back - several times over. Depth of " +
            "field needs a depth texture the pipeline may not otherwise produce, and then a large blur on top. " +
            "Motion blur needs velocity per pixel.\n\n" +
            "That is bandwidth, and bandwidth is the thing a phone has least of. It is also why these effects cost " +
            "roughly the same whether the scene is busy or empty - the bill is per pixel, not per object.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);

        var b = LabUI.Card(Root, "S", "And SSAO, which is usually the wrong answer", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "Screen-space ambient occlusion buys contact shadows - the small darkening where objects meet - and it " +
            "is expensive on a mid-range phone.\n\n" +
            "<b>Baked lighting gives you the same depth for nothing at runtime.</b>  If the geometry does not move, " +
            "the occlusion can be baked into the lightmap and it costs one texture read instead of a screen-space " +
            "pass.\n\n" +
            "Turning SSAO off and baking properly is one of the few changes that improves the frame rate and the " +
            "look at the same time.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);
    }
}
