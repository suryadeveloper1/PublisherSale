using UnityEngine;

/// <summary>Section 3 - why scene merges hurt, and the honest answer: avoid them.</summary>
public class Q50MergePanel : LabPanel
{
    public override string TabName { get { return "Scene merges, and LFS"; } }

    protected override void Build()
    {
        BuildWhy();
        BuildAvoid();
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "W", "Why a scene merge nearly always ends badly", 0, 0, W, 268);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "A scene is YAML, but it is not YAML anyone was meant to read.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 820, 36);

        LabUI.Label(card, "b",
            "Every object is joined to every other by long numeric file IDs, and the file is ordered by the engine " +
            "rather than by anything meaningful. Two people editing different parts of a level produce changes that " +
            "land in the same region of the file and reference each other by number.\n\n" +
            "Merging that by hand is not difficult so much as <b>unverifiable</b> - it will usually produce a file " +
            "that opens, and a scene with something subtly wrong in it that nobody notices for a week.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 44f, 820, 150);

        var tool = LabUI.Round(card, "T", LabTheme.Cyan.A(0.10f), LabUI.CardRadius).At(880, LabUI.CardTop, W - 908, 158);
        LabUI.Box(tool.transform, "acc", LabTheme.Cyan).At(0, 0, W - 908, 3);
        LabUI.Label(tool.transform, "n", "UnityYAMLMerge", 20, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, W - 956, 26);
        LabUI.Label(tool.transform, "b",
            "Ships with Unity, in the Editor folder. Set it up as a Git merge driver and it merges scenes and " +
            "prefabs by understanding the YAML rather than by comparing lines.\n\n" +
            "It does not solve every conflict, but it clears the easy ones - and naming it says you have run a team " +
            "project rather than read about one.",
            LabTheme.Small, LabTheme.InkMid).At(24, 54, W - 956, 96);

        LabUI.Label(card, "f",
            "But the honest answer to this question is not a tool. It is that experienced teams <b>avoid</b> scene " +
            "merges rather than resolving them.",
            LabTheme.Body, LabTheme.InkMid).At(28, 216, 820, 44);
    }

    void BuildAvoid()
    {
        var card = LabUI.Card(Root, "A", "Three ways to avoid it, and they stack", 0, 292, W, 488);

        float cw = (W - 56f - 24f) / 3f;

        Way(card, 28, cw, LabTheme.Blue, "1", "Lock it",
            "\"Level_3 is mine today.\"",
            "The most practical fix, and the least technical one. Git LFS file locking, Plastic SCM, or a shared " +
            "sheet - all three work, because the problem is coordination rather than tooling.");

        Way(card, 28 + cw + 12f, cw, LabTheme.Green, "2", "Split it",
            "One big scene becomes four additive ones.",
            "Lighting, Level, Enemies, UI - each loaded additively. Two people now work in different files and there " +
            "is nothing to collide. This is the fix that keeps paying as the team grows.");

        Way(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "3", "Move it into prefabs",
            "Anything that changes often becomes a prefab.",
            "People then edit the prefab file, and the scene holds only a reference that rarely changes. Prefabs " +
            "also merge far more predictably than scenes do.");

        var lfs = LabUI.Round(card, "L", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop + 258f, W - 56, 172);
        LabUI.Box(lfs.transform, "acc", LabTheme.Amber).At(0, 0, W - 56, 3);
        LabUI.Label(lfs.transform, "n", "And Git LFS, for the binary assets", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, 700, 28);
        LabUI.Label(lfs.transform, "c",
            "git lfs track \"*.psd\" \"*.fbx\" \"*.wav\" \"*.png\"",
            18, LabTheme.Ink).At(24, 58, 700, 30);
        LabUI.Label(lfs.transform, "b",
            "Textures, audio, models and video are binary, so Git stores a complete copy of every version. A repo " +
            "with a year of art in it becomes tens of gigabytes, and every clone pays for all of it.\n\n" +
            "LFS keeps those files outside the repository and leaves a pointer behind. Set it up at the start of a " +
            "project - doing it later means rewriting history, which means everybody re-cloning.",
            LabTheme.Body, LabTheme.InkMid).At(760, 22, W - 840, 130);
    }

    void Way(Transform card, float x, float cw, Color c, string num, string name, string what, string body)
    {
        var box = LabUI.Round(card, "W", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 234);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 26, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 30, 34);
        LabUI.Label(box.transform, "h", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(54, 22, cw - 76, 28);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Italic)
            .At(22, 62, cw - 44, 40);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 108, cw - 44, 116);
    }
}
