using UnityEngine;

/// <summary>Section 3 - the three alternatives, and the static-class follow-up.</summary>
public class Q39InsteadPanel : LabPanel
{
    public override string TabName { get { return "Three alternatives"; } }

    protected override void Build()
    {
        BuildThree();
        BuildFollowUp();
    }

    void BuildThree()
    {
        var card = LabUI.Card(Root, "T", "Three things to reach for first", 0, 0, W, 396);

        float cw = (W - 56f - 24f) / 3f;

        Alt(card, 28, cw, LabTheme.Green, "1", "An Inspector reference",
            "[SerializeField] AudioManager audio;",
            "Covers about nine cases in ten. The dependency is visible in the Inspector, costs nothing at runtime, " +
            "and a test can hand the object a different one.",
            "Downside: it has to exist in the scene, so it does not cross scene loads.");

        Alt(card, 28 + cw + 12f, cw, LabTheme.Blue, "2", "A ScriptableObject",
            "[SerializeField] AudioChannel channel;",
            "Shared data or an event channel as an asset. It gives you the reach of a global while still being a " +
            "reference you can see - and you can make a second one for a test.",
            "Downside: asset state can persist in the editor between play sessions.");

        Alt(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "3", "A bootstrap that injects",
            "audio.Init(save, scenes);",
            "One object created first builds the managers and hands each one what it needs. Dependency injection, " +
            "without a library and without a framework.",
            "Downside: the game must start from bootstrap, which is a habit to build.");

        LabUI.Label(card, "f",
            "None of these is more advanced than a singleton. They are all just ways of making the dependency " +
            "visible - which is the entire thing a singleton gives up.",
            LabTheme.Body, LabTheme.InkMid).At(28, 342, W - 56, 44);
    }

    void Alt(Transform card, float x, float cw, Color c, string num, string name, string code, string why, string down)
    {
        var box = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 258);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 28, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 32, 36);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(56, 22, cw - 78, 28);
        LabUI.Label(box.transform, "c", code, 15, LabTheme.Ink).At(22, 62, cw - 44, 28);
        LabUI.Label(box.transform, "w", why, LabTheme.Small, LabTheme.InkMid).At(22, 96, cw - 44, 106);
        LabUI.Hairline(box.transform, 22, 208, cw - 44);
        LabUI.Label(box.transform, "d", down, LabTheme.Caption, LabTheme.InkDim).At(22, 216, cw - 44, 36);
    }

    void BuildFollowUp()
    {
        var card = LabUI.Card(Root, "F", "The follow-up that always comes", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "q", "\"What is the difference between a static class and a MonoBehaviour singleton?\"",
                    24, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 900, 36);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop + 48f, cw, 176);
        LabUI.Box(a.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "static class", 20, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        LabUI.Label(a.transform, "b",
            "No Inspector, no coroutines, no Update, no lifecycle at all. Its state simply sits there across scene " +
            "loads and, in the editor, across play sessions.\n\n" +
            "<b>Right for:</b> pure calculation and utilities. Maths helpers, extension methods, formatting.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 112);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop + 48f, cw, 176);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "MonoBehaviour singleton", 20, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        LabUI.Label(b.transform, "b",
            "A real GameObject, so it has an Inspector you can set values in, can run coroutines, and gets Awake, " +
            "Update and OnDestroy.\n\n" +
            "<b>Right for:</b> anything that needs Unity's lifecycle. Audio, saving, scene loading.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 112);

        LabUI.Label(card, "task",
            "<b>Five minutes on your own project.</b>  Search for <b>.Instance</b> across the whole solution. The " +
            "number of hits is the number of places your code is stuck to itself. Pick the easiest one and turn it " +
            "into a [SerializeField] - the difference starts being visible from there.",
            LabTheme.Body, LabTheme.InkMid).At(28, 274, W - 56, 66);
    }
}
