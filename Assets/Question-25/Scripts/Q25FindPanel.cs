using UnityEngine;

/// <summary>Section 3 - where to look before changing anything, and per-platform overrides.</summary>
public class Q25FindPanel : LabPanel
{
    public override string TabName { get { return "Where to look first"; } }

    protected override void Build()
    {
        BuildReport();
        BuildOverrides();
        BuildTask();
    }

    void BuildReport()
    {
        var card = LabUI.Card(Root, "R", "Do not start by opening textures at random", 0, 0, W, 300);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Make the build, then read the <b>Build Report</b> - or the size breakdown Unity writes into the editor " +
            "log at the end of every build.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 760, 66);

        LabUI.Label(card, "b",
            "It lists every asset by size, largest first. Almost every time, three or four textures account for half " +
            "the build - and one of them turns out to be a 4096 background that occupies about 200 pixels on screen.\n\n" +
            "Fixing those four is an afternoon. Auditing nine hundred textures is a fortnight, and it will find less.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 76f, 760, 130);

        float x = 828f, w = (W - 56f - 828f - 12f) / 2f;
        Where(card, x,             w, LabTheme.Blue,  "Build Report",
              "Window  >  Analysis  >  Build Report, after a build. Sorted by size, grouped by type.");
        Where(card, x + w + 12f,   w, LabTheme.Cyan,  "The Inspector footer",
              "Select any texture and read the very bottom line. Unity states the final format and the exact size " +
              "it will occupy - 2048x2048 ASTC 6x6, 2.7 MB.");

        LabUI.Label(card, "f",
            "That footer line is the whole of texture optimisation in one place: change a setting, press Apply, read " +
            "it again.",
            LabTheme.Small, LabTheme.InkDim).At(28, 244, 760, 40);
    }

    void Where(Transform card, float x, float w, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "W", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, w, 210);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 24, w - 44, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(22, 60, w - 44, 130);
    }

    void BuildOverrides()
    {
        var card = LabUI.Card(Root, "O", "One asset, two builds, two different bills", 0, 324, W, 288);

        LabUI.Label(card, "b",
            "Every texture's Inspector has platform tabs along the bottom - <b>Default</b>, then Android, iOS, " +
            "Windows and the rest. Each can override the max size and the format.\n\n" +
            "So the same source art ships at 2048 with BC7 on desktop and 1024 with ASTC on Android, and nobody has " +
            "to maintain two copies of the file.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 620, 140);

        float x = 688f, w = (W - 56f - 688f - 24f) / 2f;
        Platform(card, x,            w, LabTheme.Blue,  "PC  /  console",
                 new[] { "Max Size  2048", "Format  BC7", "Mip Maps  on", "Read/Write  off" });
        Platform(card, x + w + 24f,  w, LabTheme.Green, "Android  /  iOS",
                 new[] { "Max Size  1024", "Format  ASTC 6x6", "Mip Maps  on for 3D, off for UI", "Read/Write  off" });

        LabUI.Label(card, "f",
            "If you say only one thing about this in an interview, say that you set overrides rather than one global " +
            "compromise. It is the difference between having shipped on mobile and having read about it.",
            LabTheme.Small, LabTheme.InkDim).At(28, 208, 620, 60);
    }

    void Platform(Transform card, float x, float w, Color c, string name, string[] rows)
    {
        var box = LabUI.Round(card, "P", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, w, 198);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, w - 44, 26);
        for (int i = 0; i < rows.Length; i++)
            LabUI.Label(box.transform, "r", rows[i], LabTheme.Small, LabTheme.InkMid).At(22, 60f + i * 32f, w - 44, 28);
    }

    void BuildTask()
    {
        var card = LabUI.Card(Root, "T", "Five minutes, on your own project", 0, 636, W, 144);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);
        LabUI.Label(card, "b",
            "Pick your largest texture. Read the footer line at the very bottom of the Inspector and write the number " +
            "down. Set Max Size to half what it is, press Apply, and read the same line again.\n\n" +
            "Then look at the object in the game. Most of the time you cannot tell - and that one comparison teaches " +
            "the whole subject better than any table.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, W - 56, 76);
    }
}
