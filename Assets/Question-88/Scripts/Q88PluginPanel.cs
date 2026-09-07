using UnityEngine;

/// <summary>Section 2 - what a plugin actually is on each platform.</summary>
public class Q88PluginPanel : LabPanel
{
    public override string TabName { get { return "What a plugin actually is"; } }

    protected override void Build()
    {
        BuildTable();
        BuildCode();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Two platforms, one folder rule each", 0, 0, W, 428);

        LabUI.Label(card, "h1", "PLATFORM", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 260, 18);
        LabUI.Label(card, "h2", "WHAT YOU WRITE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(308, LabUI.CardTop, 560, 18);
        LabUI.Label(card, "h3", "WHERE IT GOES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(888, LabUI.CardTop, W - 944, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Green, "Android",
            "A .java or .kt file, or a prebuilt .aar. C# reaches it through AndroidJavaObject and AndroidJavaClass.",
            "Assets/Plugins/Android/");

        Row(card, 196, LabTheme.Blue, "iOS",
            "A .m or .mm file exposing extern \"C\" functions. C# declares them with [DllImport(\"__Internal\")].",
            "Assets/Plugins/iOS/");

        Row(card, 280, LabTheme.Amber, "Editor and anything else",
            "No native code at all - a fake implementation returning fixed values and writing a log line.",
            "Anywhere in your own code, behind the one #if.");

        LabUI.Label(card, "f",
            "<b>Note the third row is not a stub you tolerate - it is the one you use most.</b>  It is what runs " +
            "every time anybody on the team presses Play, which makes it the implementation the game is actually " +
            "developed against.",
            LabTheme.Body, LabTheme.InkMid).At(28, 370, W - 56, 50);
    }

    void Row(Transform card, float y, Color c, string plat, string what, string where)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 62);
        LabUI.Label(card, "p", plat, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 260, 62);
        LabUI.Label(card, "w", what, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(308, y, 560, 70);
        LabUI.Label(card, "r", where, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(888, y, W - 944, 70);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And the switch itself is nine lines, in one file", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public interface IDevice { float Battery(); void Share(string text); }\n" +
            "\n" +
            "public static class Device\n" +
            "{\n" +
            "    public static readonly IDevice I =\n" +
            "#if UNITY_EDITOR\n" +
            "        new FakeDevice();      <color=#4ADE80>// always 0.75, and a Debug.Log</color>\n" +
            "#elif UNITY_ANDROID\n" +
            "        new AndroidDevice();\n" +
            "#elif UNITY_IOS\n" +
            "        new IosDevice();\n" +
            "#else\n" +
            "        new FakeDevice();      <color=#FFB454>// a new platform still builds and runs</color>\n" +
            "#endif\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 980, 250);

        LabUI.Label(card, "b",
            "<b>The final else is doing real work.</b>  When somebody adds a platform - a console, a new store - the " +
            "project still compiles and still runs, with the fake in place, instead of failing to build at all.\n\n" +
            "<b>And note what is not here:</b>  no platform check anywhere else in the project. That is the property " +
            "worth describing, because it is what makes the code testable in the editor and what makes adding a " +
            "platform a small piece of work rather than a search-and-replace.",
            LabTheme.Body, LabTheme.InkMid).At(1040, LabUI.CardTop, W - 1096, 250);
    }
}
