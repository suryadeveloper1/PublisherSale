using UnityEngine;

/// <summary>Section 2 - the first month, week by week.</summary>
public class Q98MonthPanel : LabPanel
{
    public override string TabName { get { return "The first month"; } }

    protected override void Build()
    {
        BuildWeeks();
        BuildRule();
    }

    void BuildWeeks()
    {
        var card = LabUI.Card(Root, "W", "Four weeks, and the order is the entire answer", 0, 0, W, 428);

        LabUI.Label(card, "h1", "WHEN", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 180, 18);
        LabUI.Label(card, "h2", "WHAT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(228, LabUI.CardTop, 560, 18);
        LabUI.Label(card, "h3", "WHY THAT, AND WHY THEN", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(808, LabUI.CardTop, W - 864, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Blue, "Week 1",
            "Build the feature with the code exactly as it is. Keep a notes file of everything that got in the way.",
            "Earn the right to have an opinion first. Nobody listens to the new person who spends day one lecturing about architecture - and the notes turn your opinion into evidence.");

        Row(card, 190, LabTheme.Green, "Week 2",
            "Ship the feature. Then clear a chunk of the warnings - 900 down to 100.",
            "Nine hundred warnings hide the real errors. It is safe, it is visible, and everybody benefits the same afternoon.");

        Row(card, 268, LabTheme.Amber, "Week 3",
            "Pick one thing that hurts every day - a forty-second compile, say - and fix it.",
            "Fixing the team's daily pain is what gives your later opinions weight. It also happens to be the highest-value hour in the month.");

        Row(card, 346, LabTheme.Violet, "Week 4",
            "Take one responsibility out of the GameManager - one you were going to touch anyway - and write tests for it.",
            "Refactoring happens alongside the work, never as a separate project. This is the first instalment, not the plan.");
    }

    void Row(Transform card, float y, Color c, string when, string what, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 58);
        LabUI.Label(card, "t", when, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 180, 30);
        LabUI.Label(card, "w", what, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(228, y, 560, 66);
        LabUI.Label(card, "y", why, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(808, y, W - 864, 66);
    }

    void BuildRule()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "G", "The rule that beats a refactor sprint", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Never ask for a refactor sprint.</b>  To a manager it is two weeks of work with nothing visible at " +
            "the end of it, so it is usually refused - and when it is granted it is often abandoned half-finished, " +
            "which is worse than not starting.\n\n" +
            "<b>Use the boy scout rule instead:</b>  whatever file I touch today, I leave slightly better than I " +
            "found it.\n\n" +
            "Over a year that changes more of the project than any sprint would have, and nobody ever had to ask " +
            "permission for it. It also cannot be cancelled, because it is not a project.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "B", "And how to break a 4000-line class", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>1.  Do not break it all.</b>  Pick one responsibility - save and load, say - and move that.\n\n" +
            "<b>2.  Let the old class keep calling it</b>, so the rest of the project does not notice anything " +
            "happened.\n\n" +
            "<b>3.  Write tests for it</b>, which is now possible because it is separate.\n\n" +
            "<b>4.  One responsibility per pull request.</b>  Extract five at once and the PR is not reviewable, " +
            "which means it is not reviewed, which means the bugs ship.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
