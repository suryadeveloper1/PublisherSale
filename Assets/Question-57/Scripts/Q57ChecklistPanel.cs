using UnityEngine;

/// <summary>Section 1 - the checklist, cheapest check first.</summary>
public class Q57ChecklistPanel : LabPanel
{
    public override string TabName { get { return "The checklist"; } }

    protected override void Build()
    {
        BuildFirst();
        BuildList();
    }

    void BuildFirst()
    {
        var card = LabUI.Card(Root, "F", "Before the checklist: stop guessing", 0, 0, W, 196);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Tick <b>Development Build</b>, and read the log.",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 620, 36);

        LabUI.Label(card, "b",
            "It gives you a console on the device, a Profiler you can attach, and full stack traces. Debugging a " +
            "release build without it is guesswork.\n\n" +
            "The answer to \"it does not work in the build\" is almost always written in the log - and every hour " +
            "spent guessing is an hour spent not reading it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 44f, 620, 96);

        float cw = (W - 56f - 700f - 24f) / 2f;
        Where(card, 700,            cw, LabTheme.Blue,   "Android", "adb logcat -s Unity");
        Where(card, 700 + cw + 24f, cw, LabTheme.Violet, "Windows", "%USERPROFILE%\\AppData\\LocalLow\\<Company>\\<Game>\\Player.log");

        LabUI.Label(card, "n",
            "And on any platform, hook Application.logMessageReceived and show errors on screen. In a QA build " +
            "that one habit saves more time than everything else on this page.",
            LabTheme.Small, LabTheme.InkDim).At(700, LabUI.CardTop + 106f, W - 756, 60);
    }

    void Where(Transform card, float x, float cw, Color c, string name, string path)
    {
        var box = LabUI.Round(card, "W", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 90);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, cw - 40, 22);
        LabUI.Label(box.transform, "p", path, LabTheme.Caption, LabTheme.InkMid).At(20, 44, cw - 40, 40);
    }

    void BuildList()
    {
        var card = LabUI.Card(Root, "L", "Then work down it, cheapest check first", 0, 220, W, 560);

        LabUI.Label(card, "h1", "#",      LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 40,  18);
        LabUI.Label(card, "h2", "CAUSE",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(76,  LabUI.CardTop, 400, 18);
        LabUI.Label(card, "h3", "WHAT HAPPENS, AND THE FIX", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(496, LabUI.CardTop, W - 552, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 106, LabTheme.Red, "1", "The scene is not in the build",
            "Build Settings, and the tick is off. LoadScene(\"Level2\") fails. Three times in ten this is the answer, and it takes five seconds to check.");
        Row(card, 174, LabTheme.Amber, "2", "Code stripping removed it",
            "IL2CPP saw nothing calling that class and dropped it - but you were creating it by reflection or JSON. Fix with [Preserve] or link.xml.");
        Row(card, 242, LabTheme.Violet, "3", "Real logic inside #if UNITY_EDITOR",
            "That code is simply not in the build, so the variable is never set. Those blocks are for editor tooling, never for gameplay.");
        Row(card, 310, LabTheme.Blue, "4", "The wrong file path",
            "Application.dataPath is somewhere else in a build, and usually read-only. Saving needs persistentDataPath.");
        Row(card, 378, LabTheme.Cyan, "5", "Case-sensitive names",
            "The Windows editor treats Player.png and player.png as one file. Android and iOS do not. Resources paths and shader names break here.");
        Row(card, 446, LabTheme.Green, "6", "An editor-only API",
            "AssetDatabase, EditorPrefs and Handles do not exist in a build - this one fails at compile time, which is the kindest of the seven.");
        Row(card, 514, LabTheme.Red, "7", "A shader variant was stripped",
            "The editor compiles shaders on demand; a build only includes variants some material actually uses. Enabling a keyword from code needs Always Included Shaders.");
    }

    void Row(Transform card, float y, Color c, string num, string cause, string what)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 48);
        LabUI.Label(card, "n", num, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 40, 26);
        LabUI.Label(card, "c", cause, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(96, y, 400, 48);
        LabUI.Label(card, "w", what, 16, LabTheme.InkMid).At(496, y, W - 552, 52);
    }
}
