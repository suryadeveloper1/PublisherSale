using UnityEngine;

/// <summary>Section 2 - the four places to put it, and why PlayerPrefs is not one of them.</summary>
public class Q44StoragePanel : LabPanel
{
    public override string TabName { get { return "Four places, one right"; } }

    protected override void Build()
    {
        BuildTable();
        BuildPaths();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four storage options, and what each is actually for", 0, 0, W, 452);

        LabUI.Label(card, "h1", "OPTION",     LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "BUILT FOR",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h3", "WHY NOT",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(848, LabUI.CardTop, W - 904, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Amber, "PlayerPrefs",
            "Small settings. Volume, quality level, which level you last played.",
            "Plain text in the registry or a plist. No structure at all, trivially edited by the player, and slow " +
            "once there is any volume of it. It was never meant to be a save system.");

        Row(card, 196, LabTheme.Green, "A JSON file",
            "The actual save. Inventory, progress, stats, position.",
            "Nothing much - this is the normal answer and it is enough for most games. Being readable is a genuine " +
            "advantage when debugging a player's broken save.");

        Row(card, 284, LabTheme.Blue, "Binary or custom",
            "Very large saves, or when you want to make casual cheating harder.",
            "Painful to debug, and versioning becomes a real piece of work. Worth it only when you can say which of " +
            "those two problems you are solving.");

        Row(card, 372, LabTheme.Violet, "Cloud save",
            "One progression across several devices.",
            "Conflict resolution is a whole separate project. Two devices, both played offline - which one wins, " +
            "and who tells the player?");
    }

    void Row(Transform card, float y, Color c, string name, string forWhat, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 64);
        LabUI.Label(card, "n", name,    19, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 300, 26);
        LabUI.Label(card, "f", forWhat, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(348, y, 480, 72);
        LabUI.Label(card, "w", why,     16, LabTheme.InkMid, TextAnchor.UpperLeft).At(848, y, W - 904, 72);
    }

    void BuildPaths()
    {
        var card = LabUI.Card(Root, "P", "And only one path is writable everywhere", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Path(card, 28, cw, LabTheme.Green, "Application.persistentDataPath",
             "Writable on every platform, and it survives an app update. This is the only correct answer for save " +
             "data.",
             true);
        Path(card, 28 + cw + 12f, cw, LabTheme.Red, "Application.dataPath",
             "Where the game itself is installed. Read-only on mobile, and on desktop it is inside the app folder - " +
             "wiped by an update.",
             false);
        Path(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Red, "streamingAssetsPath",
             "For files shipped with the game and read at runtime. Read-only on most platforms, and on Android it is " +
             "inside a compressed archive.",
             false);

        LabUI.Label(card, "f",
            "It is worth knowing the actual folder on each platform, because that is where you will go looking when " +
            "somebody's save misbehaves: <b>AppData/LocalLow</b> on Windows, <b>~/Library/Application Support</b> on " +
            "macOS, and the app's own sandbox on iOS and Android.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Path(Transform card, float x, float cw, Color c, string name, string body, bool good)
    {
        var box = LabUI.Round(card, "P", c.A(0.10f), LabUI.CardRadius).At(x, LabUI.CardTop, cw, 160);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 26);
        LabUI.Label(box.transform, "t", good ? "use this" : "not for saves", LabTheme.Caption, LabTheme.InkDim)
            .At(22, 50, cw - 44, 18);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 74, cw - 44, 76);
    }
}
