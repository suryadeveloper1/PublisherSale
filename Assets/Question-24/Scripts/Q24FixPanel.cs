using UnityEngine;

/// <summary>Section 3 - the three ways to take control of the order, and the mobile bill.</summary>
public class Q24FixPanel : LabPanel
{
    public override string TabName { get { return "Taking back the order"; } }

    protected override void Build()
    {
        BuildFixes();
        BuildMobile();
    }

    void BuildFixes()
    {
        var card = LabUI.Card(Root, "F", "Three ways to decide the order yourself", 0, 0, W, 372);

        float cw = (W - 56f - 24f) / 3f;

        Fix(card, 28, cw, LabTheme.Blue, "1", "Render Queue",
            "Set the queue number on the material - 3000 becomes 3010. Higher draws later, which means on top.",
            "Blunt but absolute. Good for a fixed relationship you already know: the windscreen is always in front " +
            "of the dashboard glass.",
            "Material  >  Advanced  >  Render Queue");

        Fix(card, 28 + cw + 12f, cw, LabTheme.Violet, "2", "Sorting Group",
            "Put one component on a character and every transparent piece inside it sorts as a single unit.",
            "This is the one that fixes real characters. Without it a cape, a visor and a glow can each sort " +
            "independently and pass through one another.",
            "Add Component  >  Sorting Group");

        Fix(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Green, "3", "Stop being transparent",
            "Leaves, fences, grates and hair usually want Alpha Clip, not Alpha Blend.",
            "The best fix of the three, because it does not manage the problem - it removes it. Cutout writes depth, " +
            "so it sorts like everything else and costs like everything else.",
            "Material  >  Surface Type  >  Opaque, Alpha Clipping on");

        LabUI.Label(card, "f",
            "Reach for them in that order backwards: try three first. Managing a sort order by hand is something you " +
            "should have to justify.",
            LabTheme.Body, LabTheme.InkMid).At(28, 318, W - 56, 44);
    }

    void Fix(Transform card, float x, float cw, Color c, string num, string name, string what, string when, string where)
    {
        var box = LabUI.Round(card, "F", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 234);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 32, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 36, 40);
        LabUI.Label(box.transform, "h", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(58, 24, cw - 80, 28);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink).At(22, 68, cw - 44, 56);
        LabUI.Label(box.transform, "b", when, LabTheme.Small, LabTheme.InkMid).At(22, 126, cw - 44, 68);
        LabUI.Hairline(box.transform, 22, 200, cw - 44);
        LabUI.Label(box.transform, "p", where, LabTheme.Caption, LabTheme.InkDim).At(22, 208, cw - 44, 20);
    }

    void BuildMobile()
    {
        var card = LabUI.Card(Root, "M", "On mobile this is the frame rate question, not a detail", 0, 396, W, 384);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "A mobile GPU is limited by <b>fill rate</b> - how many pixels a second it can shade. Two or three " +
            "full-screen transparent layers take 60 FPS to 30 on their own, with no other change to the scene.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 840, 74);

        LabUI.Label(card, "b",
            "The usual culprits are the same every time: full-screen fog, a smoke system with large particles, and a " +
            "UI that stacks several translucent panels over the whole screen.\n\n" +
            "And the fix is counterintuitive until you have seen the numbers. <b>The cost is not the number of " +
            "particles - it is the screen area they cover.</b> Halving the size of every particle in a system saves " +
            "far more than halving how many there are, because area goes with the square.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 840, 180);

        var tool = LabUI.Round(card, "T", LabTheme.Cyan.A(0.10f), LabUI.CardRadius).At(900, LabUI.CardTop, W - 928, 250);
        LabUI.Box(tool.transform, "acc", LabTheme.Cyan).At(0, 0, W - 928, 3);
        LabUI.Label(tool.transform, "k", "SEE IT IN FIVE SECONDS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 976, 18);
        LabUI.Label(tool.transform, "h", "Scene view  >  Overdraw", 21, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 46, W - 976, 30);
        LabUI.Label(tool.transform, "b",
            "The draw-mode dropdown at the top left of the Scene view. Everything renders as a faint additive layer, " +
            "so the more times a pixel is shaded the whiter it gets.\n\n" +
            "Open your heaviest scene in it, then start a large smoke system. The white patch that appears is your " +
            "frame budget.\n\n" +
            "Halve the particle size and look again.",
            LabTheme.Small, LabTheme.InkMid).At(24, 84, W - 976, 150);

        LabUI.Label(card, "task",
            "Worth doing once on your own project: the result is usually a surprise, and it is always a specific " +
            "object rather than a general problem.",
            LabTheme.Small, LabTheme.InkDim).At(28, 288, 840, 40);
    }
}
