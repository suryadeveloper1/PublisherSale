using UnityEngine;

/// <summary>Section 2 - stripping, why it removes things you need, and the two fixes.</summary>
public class Q48StripPanel : LabPanel
{
    public override string TabName { get { return "Why it crashes in a build"; } }

    protected override void Build()
    {
        BuildCauses();
        BuildFixes();
    }

    void BuildCauses()
    {
        var card = LabUI.Card(Root, "C", "Two reasons, and both are invisible in the Editor", 0, 0, W, 372);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 244);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "1.  Code stripping", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "To keep the build small, Unity removes code nothing calls directly.\n\n" +
            "A class you only ever touch through reflection, or through JsonUtility.FromJson, looks exactly like " +
            "dead code to the stripper - because from its point of view, it is.\n\n" +
            "In the build you get a <b>TypeLoadException</b>, or a deserialised object with every field at its " +
            "default, and nothing in the Editor ever hinted at it.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        var b = LabUI.Round(card, "B", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 244);
        LabUI.Box(b.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "2.  The AOT limit", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "IL2CPP cannot generate code at runtime, so every version of a generic method has to exist before the " +
            "build ships.\n\n" +
            "A generic combination that never appears literally anywhere in the code - because it is only ever " +
            "produced through reflection - was never compiled, and cannot be created.\n\n" +
            "The error names a method you have never written, which makes it memorable in the wrong way.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        LabUI.Label(card, "f",
            "Both share the same shape as several other questions in this book: something works by name rather than " +
            "by reference, so no tool can see the connection - and it fails silently, in the place furthest from " +
            "where you would look.",
            LabTheme.Body, LabTheme.InkMid).At(28, 322, W - 56, 44);
    }

    void BuildFixes()
    {
        var card = LabUI.Card(Root, "F", "Two ways to tell the stripper it is wrong", 0, 396, W, 384);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "k", "1  THE ATTRIBUTE  -  ONE CLASS AT A TIME", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(a.transform, "c",
            "[UnityEngine.Scripting.Preserve]\n" +
            "public class QuestData\n" +
            "{\n" +
            "    public string id;\n" +
            "    public int reward;\n" +
            "}",
            17, LabTheme.InkMid).At(24, 46, cw - 48, 140);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "k", "2  LINK.XML  -  A WHOLE ASSEMBLY", LabTheme.Caption, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(b.transform, "c",
            "<!-- Assets/link.xml -->\n" +
            "<linker>\n" +
            "  <assembly fullname=\"MyGame.Data\"\n" +
            "            preserve=\"all\" />\n" +
            "</linker>",
            17, LabTheme.InkMid).At(24, 46, cw - 48, 140);

        LabUI.Label(card, "s",
            "<b>Managed Stripping Level</b>, in Player Settings: Disabled, Minimal, Low, Medium, High. Higher means " +
            "a smaller build and more chance that something reached only by name disappears.\n\n" +
            "The practical approach is <b>Medium</b>, and then playing the whole game on a device - because this " +
            "class of bug will never appear in the Editor, and a stripping failure found the day before submission " +
            "is an all-nighter.",
            LabTheme.Body, LabTheme.InkMid).At(28, 292, W - 56, 76);
    }
}
