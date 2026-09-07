using UnityEngine;

/// <summary>Section 2 - the five steps, and what good CI does past building.</summary>
public class Q91StepPanel : LabPanel
{
    public override string TabName { get { return "Five steps, and past them"; } }

    protected override void Build()
    {
        BuildSteps();
        BuildBeyond();
    }

    void BuildSteps()
    {
        var card = LabUI.Card(Root, "S", "Five steps, and each one is useful on its own", 0, 0, W, 428);

        LabUI.Label(card, "h1", "STEP", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 320, 18);
        LabUI.Label(card, "h2", "WHAT TO DO", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(368, LabUI.CardTop, 560, 18);
        LabUI.Label(card, "h3", "WHAT IT BUYS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(948, LabUI.CardTop, W - 1004, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Blue, "1  Build script",
            "A static C# method that calls BuildPipeline.BuildPlayer.",
            "The build is now code rather than somebody's memory of the right settings.");
        Row(card, 178, LabTheme.Green, "2  Command line",
            "Unity.exe -batchmode -quit -executeMethod Build.Android",
            "No editor window and no person. Any machine can do it.");
        Row(card, 244, LabTheme.Cyan, "3  Move it to CI",
            "GitHub Actions, GitLab CI, Jenkins, or Unity Build Automation.",
            "Every push, automatically. Nobody has to remember, and nobody has to be available.");
        Row(card, 310, LabTheme.Violet, "4  Run the tests too",
            "-runTests -testPlatform EditMode",
            "Broken code is caught before the merge rather than after it.");
        Row(card, 376, LabTheme.Amber, "5  Cache",
            "Cache the Library folder between runs, or run a Unity Accelerator.",
            "A forty-five minute build becomes about eight.");
    }

    void Row(Transform card, float y, Color c, string step, string what, string buys)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 48);
        LabUI.Label(card, "s", step, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 320, 48);
        LabUI.Label(card, "w", what, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(368, y, 560, 54);
        LabUI.Label(card, "b", buys, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(948, y, W - 1004, 54);
    }

    void BuildBeyond()
    {
        var card = LabUI.Card(Root, "B", "And making the build is only half of what CI is for", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Job(card, 28, cw, LabTheme.Green, "It delivers the build",
            "Straight to TestFlight, or to a Play internal track, or as a link in Slack.\n\n" +
            "Nobody has to be asked, and QA is never waiting on one person being at their desk.");
        Job(card, 28 + cw + 12f, cw, LabTheme.Blue, "It stamps every build",
            "Version and commit hash embedded, and shown on screen.\n\n" +
            "Then a bug report says which build it was, and that turns \"cannot reproduce\" into \"that was fixed " +
            "two builds ago\".");
        Job(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "It archives the symbols",
            "Every release build's symbols kept, matched to its version.\n\n" +
            "Without them a live crash report is a list of addresses, and by the time anybody notices, the build is " +
            "three versions old.");

        LabUI.Label(card, "f",
            "<b>Those three are what separate \"we have CI\" from CI being useful.</b>  A pipeline that makes a " +
            "build nobody can find, from a commit nobody recorded, whose crashes nobody can read, has automated the " +
            "easy part and left the rest.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 214f, W - 56, 70);
    }

    void Job(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "J", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 200);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(24, 58, cw - 48, 128);
    }
}
