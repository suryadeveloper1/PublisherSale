using UnityEngine;

/// <summary>Section 2 - the benefit that is not compile time, which is the better answer.</summary>
public class Q59ArchPanel : LabPanel
{
    public override string TabName { get { return "The bigger win"; } }

    protected override void Build()
    {
        BuildArch();
        BuildJson();
    }

    void BuildArch()
    {
        var card = LabUI.Card(Root, "A", "Compile time is the reason people start. It is not the reason they keep it.", 0, 0, W, 372);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "An asmdef states, in a file the compiler reads, which parts of your project are allowed to know about " +
            "which others.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 800, 74);

        LabUI.Label(card, "b",
            "Give <b>Gameplay</b> a reference to <b>Core</b>, and do not give <b>Core</b> a reference to " +
            "<b>Gameplay</b>. Now nobody can call from Core into Gameplay - not by accident, not in a hurry, not " +
            "at half past six on a Friday. It is a compile error.\n\n" +
            "That rule was probably already written down somewhere. The difference is that now it is enforced, " +
            "which is the only kind of architecture rule that survives a year.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 800, 150);

        float cw = (W - 56f - 860f - 24f) / 2f;
        Bonus(card, 860,            cw, LabTheme.Blue, "Circular dependencies fail immediately",
              "Unity refuses the reference rather than letting the two halves grow into each other over six months.");
        Bonus(card, 860 + cw + 24f, cw, LabTheme.Violet, "Platform filters",
              "An assembly can be Editor-only, or Android-only. Which is also the fix for UnityEditor code breaking a build.");

        LabUI.Label(card, "f",
            "<b>So the answer worth giving is the second one.</b>  \"It makes compiles faster\" is true and " +
            "ordinary. \"It puts my architecture rules in the compiler rather than in a document nobody reads\" is " +
            "the sentence that lands.",
            LabTheme.Body, LabTheme.InkMid).At(28, 306, W - 56, 56);
    }

    void Bonus(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 214);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 56);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 86, cw - 44, 110);
    }

    void BuildJson()
    {
        var card = LabUI.Card(Root, "J", "And an asmdef is a very small file", 0, 396, W, 384);

        LabUI.Label(card, "code",
            "// Assets/Scripts/Gameplay/Game.Gameplay.asmdef\n" +
            "{\n" +
            "    \"name\": \"Game.Gameplay\",\n" +
            "    \"references\": [ \"Game.Core\", \"Unity.InputSystem\" ],\n" +
            "    \"autoReferenced\": true\n" +
            "}\n" +
            "\n" +
            "// Assets/Scripts/Editor/Game.Editor.asmdef\n" +
            "{\n" +
            "    \"name\": \"Game.Editor\",\n" +
            "    \"references\": [ \"Game.Gameplay\", \"Game.Core\" ],\n" +
            "    \"includePlatforms\": [ \"Editor\" ]        // <- this line is the one people forget\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 880, 250);

        LabUI.Label(card, "b",
            "<b>The references list is the architecture.</b>  Gameplay can see Core. Core cannot see Gameplay, " +
            "because it does not list it - and that is now a fact the compiler will hold you to.\n\n" +
            "<b>And the Editor assembly.</b>  Anything using UnityEditor needs its own asmdef with " +
            "includePlatforms set to Editor. Miss it and the build fails with UnityEditor errors, which is the " +
            "same failure as cause six on question 57 - arriving this time from your own project layout.\n\n" +
            "<b>Five minutes to try it:</b> right-click a folder, Create, Assembly Definition. Now call a class in " +
            "it from another folder - it will not compile, because you have not granted the reference yet. Add it " +
            "in the Inspector and the error goes. You have just written your first enforced architecture rule.",
            LabTheme.Body, LabTheme.InkMid).At(940, LabUI.CardTop, W - 996, 290);
    }
}
