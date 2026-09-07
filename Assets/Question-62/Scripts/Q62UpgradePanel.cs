using UnityEngine;

/// <summary>Section 3 - how to actually do the upgrade once it has been put off.</summary>
public class Q62UpgradePanel : LabPanel
{
    public override string TabName { get { return "The upgrade itself"; } }

    protected override void Build()
    {
        BuildSteps();
        BuildNote();
    }

    void BuildSteps()
    {
        var card = LabUI.Card(Root, "S", "Five rules, and breaking any one of them costs a week", 0, 0, W, 500);

        Step(card, LabUI.CardTop, LabTheme.Green, "1", "A branch, never main",
             "Upgrades fail. A branch means the failure costs an afternoon rather than blocking everybody, and it " +
             "means you can compare against something that works.");

        Step(card, LabUI.CardTop + 84f, LabTheme.Blue, "2", "LTS versions only",
             "The intermediate releases are for trying things out. Production goes on LTS, and moves LTS to LTS - " +
             "which is also the only path Unity itself properly tests.");

        Step(card, LabUI.CardTop + 168f, LabTheme.Amber, "3", "One big change at a time",
             "The Unity version, or the render pipeline, or the input system. Not two. When something breaks you " +
             "want one candidate, not a combination.");

        Step(card, LabUI.CardTop + 252f, LabTheme.Red, "4", "Build afterwards, and run it",
             "Opening in the editor is not evidence. Stripping, AOT and shader variants only fail in a build - " +
             "which is question 48, arriving again.");

        Step(card, LabUI.CardTop + 336f, LabTheme.Violet, "5", "Commit packages-lock.json",
             "So everybody lands on exactly the versions you tested, rather than whatever their machine resolves " +
             "on the day they pull.");
    }

    void Step(Transform card, float y, Color c, string num, string name, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 62);
        LabUI.Label(card, "n", num, 26, c.A(0.5f), TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 34, 34);
        LabUI.Label(card, "h", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(84, y + 2, 460, 28);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid).At(576, y, W - 632, 68);
    }

    void BuildNote()
    {
        var card = LabUI.Card(Root, "N", "And the honest framing for an interview", 0, 524, W, 256);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "This question is not really about packages. It is about whether you treat the project's health as part " +
            "of the job.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 880, 74);

        LabUI.Label(card, "b",
            "\"Upgrading became impossible\" is never one bad decision. It is twenty small ones taken over two " +
            "years by people who each had a good reason at the time.\n\n" +
            "So the strongest answer is preventative rather than heroic: keep third-party code out of Assets where " +
            "possible, pin every version including git tags, wrap every SDK behind an interface, and upgrade often " +
            "enough that each step is small.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 880, 130);

        LabUI.Label(card, "n",
            "<b>Five minutes, on your own project</b>\n\n" +
            "Open Packages/manifest.json and check that every git URL has a #tag. Then check whether " +
            "packages-lock.json is actually tracked by git.\n\n" +
            "If it is being ignored, two people on your team are on different versions of something and neither of " +
            "them knows it yet.",
            LabTheme.Body, LabTheme.InkMid).At(940, LabUI.CardTop, W - 996, 190);
    }
}
