using UnityEngine;

/// <summary>Section 3 - probes, which is the half of the question people miss.</summary>
public class Q71ProbePanel : LabPanel
{
    public override string TabName { get { return "What probes do instead"; } }

    protected override void Build()
    {
        BuildProbes();
        BuildAnswer();
    }

    void BuildProbes()
    {
        var card = LabUI.Card(Root, "P", "A lightmap only lands on things marked Static", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "So how does the player get baked light? They cannot - the lightmap has nowhere to put it.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 900, 40);

        LabUI.Label(card, "b",
            "<b>Light Probes are the answer.</b>  You place points around the scene, the bake fills those in too, " +
            "and anything that moves borrows its lighting from the probes nearest to it.\n\n" +
            "That is why a character goes properly dark on walking into a cave and bright on coming out - with no " +
            "realtime light involved anywhere.\n\n" +
            "<b>Where to put them:</b>  dense where the light changes - a doorway, a cave mouth, the edge of a large " +
            "shadow. Sparse across open ground where nothing changes. Probes cost almost nothing, but a hundred of " +
            "them in an empty field buys nothing either.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 50f, 900, 200);

        var bad = LabUI.Round(card, "B", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(960, LabUI.CardTop, 380, 250);
        LabUI.Box(bad.transform, "acc", LabTheme.Red).At(0, 0, 380, 3);
        LabUI.Label(bad.transform, "k", "LIGHTMAP ONLY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 332, 18);
        LabUI.Label(bad.transform, "b",
            "The static walls are lit beautifully.\n\n" +
            "The player standing between them is a black silhouette, because nothing has told them how much light " +
            "is at that spot.\n\n" +
            "This is the exact symptom, and it is the one people describe as \"the character looks pasted on\".",
            LabTheme.Small, LabTheme.InkMid).At(24, 52, 332, 180);

        var good = LabUI.Round(card, "G", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1368, LabUI.CardTop, W - 1396, 250);
        float gw = W - 1396;
        LabUI.Box(good.transform, "acc", LabTheme.Green).At(0, 0, gw, 3);
        LabUI.Label(good.transform, "k", "LIGHTMAP + LIGHT PROBES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, gw - 48, 18);
        LabUI.Label(good.transform, "b",
            "Same walls, same bake, same cost at runtime.\n\n" +
            "The player now reads the probes around them and is lit to match the room.\n\n" +
            "It is the same experiment twice with one object added, which is why it is worth doing yourself once.",
            LabTheme.Small, LabTheme.InkMid).At(24, 52, gw - 48, 180);

        LabUI.Label(card, "f",
            "<b>Seven minutes:</b>  a small room, walls marked Static, the light set to Baked, and bake it. The walls " +
            "light up and a non-static sphere in the middle stays black. Add a Light Probe Group, spread the probes " +
            "through the room, bake again - and the sphere is lit. One experiment, and the whole idea sticks.",
            LabTheme.Body, LabTheme.InkDim).At(28, 296, 900, 110);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "Reflection probes, the bake bill, and how to say it", 0, 452, W, 328);

        float cw = 500f;
        var refl = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 232);
        LabUI.Box(refl.transform, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(refl.transform, "n", "The third probe", 20, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(refl.transform, "b",
            "A Light Probe lends light. A <b>Reflection Probe</b> bakes the surroundings into a cubemap, and " +
            "everything shiny reads from it.\n\n" +
            "Without one, metal looks like plastic - which is most of what people mean when they say \"URP just does " +
            "not look good\". Three to six baked reflection probes in a scene is usually plenty.",
            LabTheme.Small, LabTheme.InkMid).At(24, 60, cw - 48, 160);

        var cost = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop, cw, 232);
        LabUI.Box(cost.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(cost.transform, "n", "Baking is free at runtime, not in the build", 20, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(cost.transform, "b",
            "A lightmap is a texture, and a large level can produce hundreds of megabytes of them.\n\n" +
            "<b>Lightmap Resolution</b> is the setting that matters: 40 texels per unit down to 20 quarters the " +
            "memory, and on a phone the difference is hard to see. Set small props to <b>Scale In Lightmap 0</b> and " +
            "let the probes light them instead.",
            LabTheme.Small, LabTheme.InkMid).At(24, 60, cw - 48, 160);

        var q = LabUI.Round(card, "Q", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(28 + (cw + 24f) * 2f, LabUI.CardTop, W - 56 - (cw + 24f) * 2f, 232);
        float qw = W - 56 - (cw + 24f) * 2f;
        LabUI.Box(q.transform, "acc", LabTheme.Green).At(0, 0, qw, 3);
        LabUI.Label(q.transform, "k", "IN THE INTERVIEW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, qw - 48, 18);
        LabUI.Label(q.transform, "t",
            "\"Baked light is written into a lightmap in advance, so it is nearly free at runtime - but it only " +
            "lands on Static meshes and it does not update if the light moves. Realtime recalculates every frame. " +
            "Mixed is baked on static geometry and realtime on things that move.\n\n" +
            "My mobile default is the environment fully baked, one mixed directional light, and <b>light probes for " +
            "characters</b> - because a lightmap cannot touch them, and probes are what make a character go dark in " +
            "a cave. Reflection probes for anything shiny. And I watch lightmap resolution, because it drives build " +
            "size and bake time together.\"",
            17, LabTheme.Green).At(24, 50, qw - 48, 172);
    }
}
