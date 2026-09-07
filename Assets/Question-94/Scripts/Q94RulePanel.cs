using UnityEngine;

/// <summary>Section 3 - the rules of a day like this, and the answer.</summary>
public class Q94RulePanel : LabPanel
{
    public override string TabName { get { return "Rules, and the note"; } }

    protected override void Build()
    {
        BuildRules();
        BuildAnswer();
    }

    void BuildRules()
    {
        var card = LabUI.Card(Root, "R", "Four rules for a day with a deadline at the end of it", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        float cw = (W - 56f - 36f) / 4f;

        Rule(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue, "1", "Measure after every change",
             "Two fixes applied together and it is faster: which one did it, and is the other one making things worse? You now have a number and no knowledge.");
        Rule(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Red, "2", "No refactoring today",
             "Today is not the day to improve the architecture. Every structural change is a chance at a new bug, and there is no time left to find it.");
        Rule(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Green, "3", "One change per commit",
             "So that anything that breaks can be reverted on its own, at eleven at night, by somebody who is tired.");
        Rule(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "4", "No new code in the last two hours",
             "Build, test, document. A change made at hour seven has not been played enough to be trusted.");

        LabUI.Label(card, "f",
            "<b>These four are what separate a triage day from an optimisation session.</b>  On an ordinary day, " +
            "refactoring while you are in there is good practice. On this day it is how a build ships with a new " +
            "crash in it - and the frame rate will not matter at all then.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 246f, W - 56, 130);
    }

    void Rule(Transform card, float x, float cw, Color c, string n, string name, string body)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", n, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, 26, 26);
        LabUI.Label(box.transform, "t", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(50, 22, cw - 72, 52);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 84, cw - 44, 130);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The note at the end, and the answer", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        var box = LabUI.Round(card, "N", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, 500, 250);
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, 500, 3);
        LabUI.Label(box.transform, "k", "THREE LINES NOBODY REMEMBERS TO WRITE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 452, 18);
        LabUI.Label(box.transform, "b",
            "<b>1.</b>  What the frame rate is now, on which device, after ten minutes of play.\n\n" +
            "<b>2.</b>  What you changed - so that if something breaks, the team knows where to look.\n\n" +
            "<b>3.</b>  <b>What you did not do</b> - the larger items that need real time.\n\n" +
            "The third is the important one. It tells the producer what the next sprint is, and it tells everybody " +
            "that you made a decision rather than took a shortcut.",
            LabTheme.Body, LabTheme.InkMid).At(24, 56, 452, 180);

        LabUI.Label(card, "q",
            "\"<b>I would spend the first hour measuring</b>, on the device with a development build, to find out " +
            "whether we are CPU bound or GPU bound - the fixes are completely different and a day spent on the wrong " +
            "one is the whole day.\n\n" +
            "Then the cheapest, safest changes: render scale, shadow distance, cascade count, heavy post-processing. " +
            "In a GPU-bound case that is often thirty to forty per cent on its own. Then the <b>top three hotspots</b> " +
            "in the Profiler, because three things can be fixed properly in a day and thirty cannot. Each change in " +
            "its own commit, and measured again after each one.\n\n" +
            "At the end, a ten-minute thermal test rather than thirty seconds. <b>And if 60 is not reachable, I " +
            "would lock to 30, make that stable, and write down exactly what 60 would need</b> - a stable 30 is " +
            "better than an unreliable 60, and the publisher needs a build rather than a half-finished fix.\"",
            18, LabTheme.Green).At(560, LabUI.CardTop, W - 616, 260);
    }
}
