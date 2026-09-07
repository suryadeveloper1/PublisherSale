using UnityEngine;

/// <summary>Section 2 - the four complaints, and what each one actually is.</summary>
public class Q63FixPanel : LabPanel
{
    public override string TabName { get { return "Four complaints"; } }

    protected override void Build()
    {
        var card = LabUI.Card(Root, "F", "Four complaints, four different causes", 0, 0, W, 500);

        LabUI.Label(card, "h1", "THE COMPLAINT", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 380, 18);
        LabUI.Label(card, "h2", "WHAT IT ACTUALLY IS", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(428, LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h3", "THE FIX",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(928, LabUI.CardTop, W - 984, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Red, "First open takes 45 minutes",
            "Library is empty, so every texture, model and clip is being imported from scratch.",
            "Unity Accelerator - a shared import cache on the network. The team reuses each other's imports, and this becomes about five minutes.");

        Row(card, 208, LabTheme.Amber, "Saving a scene takes 20 seconds",
            "Thousands of objects in one scene file, all serialised on every save.",
            "Split it into additive scenes - lighting, environment, gameplay - or move the big parts into prefabs, which serialise separately.");

        Row(card, 308, LabTheme.Blue, "Every compile takes 40 seconds",
            "Everything is in Assembly-CSharp, so one line rebuilds the whole project.",
            "Assembly Definitions, and a separate assembly for editor code. That is question 59.");

        Row(card, 408, LabTheme.Green, "It recompiles on every file save",
            "Auto Refresh is on, so Unity reimports the moment anything changes on disk.",
            "Preferences, Asset Pipeline, Auto Refresh off - then Ctrl+R when you actually want it. Takes a day to get used to, and is worth it.");

        BuildSmall();
    }

    void Row(Transform card, float y, Color c, string complaint, string what, string fix)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 76);
        LabUI.Label(card, "n", complaint, 19, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 380, 52);
        LabUI.Label(card, "w", what,      16, LabTheme.Ink,    TextAnchor.UpperLeft).At(428, y, 480, 80);
        LabUI.Label(card, "f", fix,       16, LabTheme.InkMid, TextAnchor.UpperLeft).At(928, y, W - 984, 80);
    }

    void BuildSmall()
    {
        var card = LabUI.Card(Root, "S", "And five small things that add up to a lot", 0, 524, W, 256);

        float cw = (W - 56f - 48f) / 5f;
        Small(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Green,  "On an SSD",
              "And not inside OneDrive or Dropbox. A sync tool touching Library constantly will fight Unity for it all day.");
        Small(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Blue,   "Antivirus exclusion",
              "Exclude the Library folder. Unity touches thousands of files there and a scanner checks every one.");
        Small(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber,  "Clear the console",
              "Thousands of standing warnings genuinely slow the editor down, and they hide the message that matters.");
        Small(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "Lower default max size",
              "If texture import is slow, the platform default max size is doing more work than the art needs.");
        Small(card, 28 + (cw + 12f) * 4f, cw, LabTheme.Cyan,   "Post off in Scene view",
              "Scene view post-processing runs on every editor frame, for a picture nobody is looking at closely.");

        LabUI.Label(card, "f",
            "<b>The line worth having ready:</b> \"Editor speed is developer time. Ten people waiting half an hour " +
            "a day is twenty-five hours a week - so I treat it as a performance problem rather than an " +
            "inconvenience.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, 204, W - 56, 44);
    }

    void Small(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 124);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 20, cw - 40, 24);
        LabUI.Label(box.transform, "b", body, LabTheme.Caption, LabTheme.InkMid).At(20, 50, cw - 40, 66);
    }
}
