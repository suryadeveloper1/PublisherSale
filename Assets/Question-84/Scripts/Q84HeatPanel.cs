using UnityEngine;

/// <summary>Section 2 - what actually makes the heat, and the four fixes.</summary>
public class Q84HeatPanel : LabPanel
{
    public override string TabName { get { return "Where the heat comes from"; } }

    protected override void Build()
    {
        BuildHeat();
        BuildFixes();
    }

    void BuildHeat()
    {
        var card = LabUI.Card(Root, "H", "A phone has no fan. That is the entire answer.", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "The chip gets hot, the operating system lowers its clock speed, and the frame rate halves without a " +
            "single line of your code changing.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 66);

        LabUI.Label(card, "b",
            "<b>Which is why a thirty-second test never tells the truth on mobile.</b>  The first two minutes are " +
            "the phone running cold, and every measurement taken in them is optimistic.\n\n" +
            "<b>Test for at least ten minutes, and not while charging.</b>  A charging phone heats differently and " +
            "the result is misleading in both directions.\n\n" +
            "And the ordering of heat sources is not what most people expect. It is mostly the <b>GPU</b> - " +
            "overdraw, post-processing, resolution - then <b>screen brightness</b>, then the <b>network radio</b>, " +
            "and only then the CPU. So a battery complaint is usually a rendering answer rather than a gameplay one.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 76f, 1020, 230);

        var box = LabUI.Round(card, "S", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "A STEADY 30 BEATS A WOBBLING 45", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "The eye reads change, not absolute rate. A 45 that keeps sliding between 60 and 35 feels worse than a " +
            "30 that never moves.\n\n" +
            "Which is why nearly every professional mobile studio locks at 30 and builds a <b>33 millisecond " +
            "budget</b> around it.\n\n" +
            "<b>Only promise 60 if you can hold it for ten minutes.</b>  Promising it and losing it is worse than " +
            "never promising it - the player feels the drop, not the peak.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildFixes()
    {
        var card = LabUI.Card(Root, "F", "Four fixes, in the order they pay", 0, 452, W, 328);

        LabUI.Label(card, "h1", "WHAT TO DO", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 56, 340, 18);
        LabUI.Label(card, "h2", "HOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(388, 56, 460, 18);
        LabUI.Label(card, "h3", "WHY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(868, 56, W - 924, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 92, LabTheme.Green, "Lock to 30",
            "Application.targetFrameRate = 30;",
            "The single biggest fix. A steady 30 feels better than a 60 that decays to 35 - and the chip stays cool enough to keep it.");
        Row(card, 152, LabTheme.Red, "Turn VSync off",
            "QualitySettings.vSyncCount = 0;",
            "With VSync on, targetFrameRate is ignored entirely. This is the step people miss, and the reason the lock appears not to work.");
        Row(card, 212, LabTheme.Cyan, "Drop the rate in menus",
            "targetFrameRate = 20 on pause",
            "A menu does not need 60. It is free battery and free heat, and nobody has ever noticed.");
        Row(card, 272, LabTheme.Violet, "Cut GPU work",
            "URP Render Scale 0.8, less post-FX",
            "The GPU makes most of the heat, so this attacks the cause rather than the symptom.");
    }

    void Row(Transform card, float y, Color c, string what, string how, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 42);
        LabUI.Label(card, "w", what, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 340, 44);
        LabUI.Label(card, "h", how, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(388, y, 460, 50);
        LabUI.Label(card, "y", why, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(868, y, W - 924, 50);
    }
}
