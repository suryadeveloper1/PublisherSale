using UnityEngine;

/// <summary>Section 3 - the two mistakes, and a sensible starting layout.</summary>
public class Q59MistakesPanel : LabPanel
{
    public override string TabName { get { return "Two mistakes"; } }

    protected override void Build()
    {
        BuildMistakes();
        BuildLayout();
    }

    void BuildMistakes()
    {
        var card = LabUI.Card(Root, "M", "Two mistakes, and almost everybody makes at least one", 0, 0, W, 372);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 244);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "1.  Too many of them", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "An asmdef on every folder makes things <b>slower</b>, not faster. Each DLL has its own overhead, and " +
            "sixty of them is sixty lots of it.\n\n" +
            "There is also a human cost: every new reference between two parts of the project becomes a small " +
            "administrative task, and people start putting code in the wrong place to avoid it.\n\n" +
            "<b>Five to ten assemblies is right.</b>  Sixty is a different problem wearing the same clothes.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        var b = LabUI.Round(card, "B", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 244);
        LabUI.Box(b.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "2.  Forgetting the Editor one", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "The moment you add asmdefs, the Editor folder needs one too - with <b>includePlatforms</b> set to " +
            "<b>Editor</b>.\n\n" +
            "Without it, editor code ends up in a runtime assembly and the build fails with UnityEditor errors that " +
            "make no sense, because the code compiled perfectly yesterday.\n\n" +
            "It is the single most common first-day-with-asmdefs failure.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        LabUI.Label(card, "f",
            "Both mistakes come from the same instinct - treating asmdefs as a tidiness exercise rather than as a " +
            "small number of deliberate boundaries.",
            LabTheme.Body, LabTheme.InkMid).At(28, 322, W - 56, 44);
    }

    void BuildLayout()
    {
        var card = LabUI.Card(Root, "L", "A layout that works for most projects", 0, 396, W, 384);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 48f) / 5f;
        Asm(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue,   "Core", "Utilities, maths, data types. References nothing.");
        Asm(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Green,  "Data", "ScriptableObjects and save structures. References Core.");
        Asm(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber,  "Gameplay", "The game itself. References Core and Data.");
        Asm(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "UI", "Menus and HUD. References Core and Data - and not Gameplay.");
        Asm(card, 28 + (cw + 12f) * 4f, cw, LabTheme.Cyan,   "Editor", "Tools. Editor-only platform. References everything.");

        LabUI.Label(card, "b",
            "<b>Read the fourth one again.</b>  UI referencing Data but not Gameplay is a real decision: it means " +
            "the HUD reads state rather than reaching into the game to fetch it - which is question 43, made " +
            "structural.\n\n" +
            "That is the value of doing this exercise. Deciding what each assembly may reference forces you to " +
            "answer questions about your architecture that are otherwise easy to leave vague for two years.",
            LabTheme.Body, LabTheme.InkMid).At(28, 268, W - 56, 96);
    }

    void Asm(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 172);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 22, cw - 40, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(20, 58, cw - 40, 100);
    }
}
