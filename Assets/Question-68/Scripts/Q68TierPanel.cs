using UnityEngine;

/// <summary>Section 3 - tiers, the Volume system, and how to say it.</summary>
public class Q68TierPanel : LabPanel
{
    public override string TabName { get { return "Tiers, volumes, and the answer"; } }

    protected override void Build()
    {
        BuildTiers();
        BuildAnswer();
    }

    void BuildTiers()
    {
        var card = LabUI.Card(Root, "T", "The real answer is not a list. It is three lists.", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float cw = 340f;
        Tier(card, 28, cw, LabTheme.Red, "LOW",
             "Tonemapping and colour grading only.\n\nRender Scale 0.7.\n\nNo bloom, no shadows past a short distance.");
        Tier(card, 28 + cw + 16f, cw, LabTheme.Amber, "MEDIUM",
             "Add vignette and bloom at low quality with the downscale raised.\n\nRender Scale 0.85.");
        Tier(card, 28 + (cw + 16f) * 2f, cw, LabTheme.Green, "HIGH",
             "Full bloom, SSAO, depth of field where it suits.\n\nRender Scale 1.0.");

        LabUI.Label(card, "b",
            "<b>Each tier is a Volume Profile and a URP Asset, not a pile of if-statements.</b>  The URP Asset " +
            "carries render scale, shadow distance and MSAA; the Volume Profile carries the effects. Swapping the " +
            "pair is one line.\n\n" +
            "Pick the starting tier from <b>SystemInfo.graphicsDeviceName</b> and the reported memory - and then " +
            "put the choice in the settings menu, because device detection is a guess and the player knows their " +
            "phone better than your table does.\n\n" +
            "<b>This is the part that separates a good answer from a correct one.</b>  Saying \"turn off motion " +
            "blur\" is correct. Saying \"three tiers, chosen by device, overridable by the player\" is what someone " +
            "who has shipped on mobile says.",
            LabTheme.Body, LabTheme.InkMid).At(28 + (cw + 16f) * 3f, LabUI.CardTop, W - 56 - (cw + 16f) * 3f, 300);
    }

    void Tier(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 300);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 24, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 32);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(24, 66, cw - 48, 218);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The Volume system, and the sentence that ends the answer", 0, 452, W, 328);

        float cw = 620f;
        LabUI.Label(card, "vh", "HOW VOLUMES WORK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, cw, 18);
        LabUI.Label(card, "v",
            "Post-processing lives on <b>Volumes</b> now, not on the camera. A Global volume covers the scene. A " +
            "Local volume has a collider, and walking into it <b>blends</b> its settings in over the Blend Distance.\n\n" +
            "That is how \"the colour goes cold as you enter the cave\" is built, with no code at all. Highest " +
            "Priority wins where they overlap.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 26f, cw, 170);

        var q = LabUI.Round(card, "Q", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop, W - 80f - cw - 24f, 208);
        float qw = W - 80f - cw - 24f;
        LabUI.Box(q.transform, "acc", LabTheme.Green).At(0, 0, qw, 3);
        LabUI.Label(q.transform, "k", "IN THE INTERVIEW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, qw - 48, 18);
        LabUI.Label(q.transform, "t",
            "\"I would not split the list into yes and no, I would split it by price. Colour grading and vignette " +
            "are nearly free and give the biggest part of the look, so they stay. Bloom stays, at low quality with " +
            "the downscale raised. Depth of field and motion blur come out of gameplay - both do heavy work on a " +
            "depth or velocity buffer, and on mobile that is the first thing to eat the frame. I would keep depth " +
            "of field for cutscenes and photo mode. Then I would build three quality tiers, each with its own " +
            "Volume Profile and URP Asset. And if we are GPU-bound I would try Render Scale 0.8 first, because on " +
            "its own it usually beats the whole post-processing list.\"",
            18, LabTheme.Green).At(24, 50, qw - 48, 148);

        LabUI.Label(card, "f",
            "<b>Five minutes to check it yourself:</b>  add a Global Volume with Bloom, note the frame rate, then " +
            "raise Bloom's Downscale and turn off High Quality Filtering - same look, less money. Then set Render " +
            "Scale to 0.8 and see which of the two moved the number more.",
            LabTheme.Body, LabTheme.InkDim).At(28, LabUI.CardTop + 208f, cw, 76);
    }
}
