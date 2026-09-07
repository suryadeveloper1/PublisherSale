using UnityEngine;

/// <summary>Section 2 - the two settings, the ignore list, and the three mistakes.</summary>
public class Q50SetupPanel : LabPanel
{
    public override string TabName { get { return "Setup, and three mistakes"; } }

    protected override void Build()
    {
        BuildSettings();
        BuildMistakes();
    }

    void BuildSettings()
    {
        var card = LabUI.Card(Root, "S", "Two settings on day one, and one file", 0, 0, W, 396);

        float cw = (W - 56f - 24f) / 3f;

        var a = LabUI.Round(card, "A", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 268);
        LabUI.Box(a.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Visible Meta Files", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "p", "Project Settings  >  Editor  >  Version Control",
                    LabTheme.Caption, LabTheme.InkDim).At(24, 56, cw - 48, 40);
        LabUI.Label(a.transform, "b",
            "Makes the .meta files visible on disk so Git can see and commit them.\n\n" +
            "Without this, the identity of every asset in the project is untracked - and the first person to clone " +
            "the repository gets a project full of Missing references.",
            LabTheme.Body, LabTheme.InkMid).At(24, 100, cw - 48, 150);

        var b = LabUI.Round(card, "B", LabTheme.Blue.A(0.10f), LabUI.CardRadius).At(28 + cw + 12f, LabUI.CardTop, cw, 268);
        LabUI.Box(b.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Asset Serialization: Force Text", 21, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "p", "Project Settings  >  Editor  >  Asset Serialization",
                    LabTheme.Caption, LabTheme.InkDim).At(24, 56, cw - 48, 40);
        LabUI.Label(b.transform, "b",
            "Saves scenes and prefabs as YAML text instead of binary.\n\n" +
            "Without it, every scene change is an opaque binary blob: no diff, no merge, no way to tell what " +
            "somebody actually changed. This one is not optional on a team.",
            LabTheme.Body, LabTheme.InkMid).At(24, 100, cw - 48, 150);

        var c = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(28 + (cw + 12f) * 2f, LabUI.CardTop, cw, 268);
        LabUI.Box(c.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(c.transform, "n", ".gitignore", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(c.transform, "code",
            "/[Ll]ibrary/\n/[Tt]emp/\n/[Oo]bj/\n/[Bb]uild/\n/[Bb]uilds/\n/[Ll]ogs/\n/[Uu]serSettings/\n*.csproj\n*.sln",
            16, LabTheme.InkMid).At(24, 56, cw - 48, 172);
        LabUI.Label(c.transform, "f", "Library is the big one: gigabytes of cache, rebuilt on every machine.",
                    LabTheme.Caption, LabTheme.InkDim).At(24, 232, cw - 48, 30);

        LabUI.Label(card, "f",
            "Set both of those before the first commit. Turning Force Text on later works, but it rewrites every " +
            "scene and prefab in the project in one enormous commit that nobody can review.",
            LabTheme.Body, LabTheme.InkMid).At(28, 348, W - 56, 44);
    }

    void BuildMistakes()
    {
        var card = LabUI.Card(Root, "M", "Three mistakes that ruin a whole team's day", 0, 420, W, 360);

        float cw = (W - 56f - 24f) / 3f;

        Mistake(card, 28, cw, LabTheme.Red, "1", "Ignoring .meta files",
                "Somebody adds *.meta to .gitignore because \"they are generated\".",
                "Every reference in the project becomes Missing on every other machine. This is the single most " +
                "destructive Unity-and-Git mistake there is.");

        Mistake(card, 28 + cw + 12f, cw, LabTheme.Amber, "2", "Renaming from Explorer",
                "Moving or renaming an asset outside Unity.",
                "The .meta stays behind, Unity mints a new GUID for the moved file, and every reference to it " +
                "breaks. Always rename and move from inside the Project window.");

        Mistake(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "3", "Committing Library",
                "The cache folder ends up in the repository.",
                "Gigabytes of machine-specific cache. The repo becomes enormous, every clone is painful, and it " +
                "produces conflicts in files nobody wrote.");

        LabUI.Label(card, "f",
            "All three come from treating Unity's generated files as noise. Two of them are noise - Library and " +
            "Temp. The .meta files are the opposite: they are the only thing that makes a reference mean anything.",
            LabTheme.Body, LabTheme.InkMid).At(28, 306, W - 56, 44);
    }

    void Mistake(Transform card, float x, float cw, Color c, string num, string name, string what, string result)
    {
        var box = LabUI.Round(card, "M", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 208);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 26, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 30, 34);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(54, 22, cw - 76, 28);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Italic)
            .At(22, 62, cw - 44, 44);
        LabUI.Label(box.transform, "r", result, LabTheme.Small, LabTheme.InkMid).At(22, 112, cw - 44, 88);
    }
}
