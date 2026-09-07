using UnityEngine;

/// <summary>Section 1 - the chain, and the three ways it gets broken.</summary>
public class Q61ChainPanel : LabPanel
{
    public override string TabName { get { return "Why it breaks"; } }

    protected override void Build()
    {
        BuildChain();
        BuildCauses();
    }

    void BuildChain()
    {
        var card = LabUI.Card(Root, "C", "A prefab does not remember a script by name", 0, 0, W, 336);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float bw = 400f, gap = 90f;

        Node(card, 28, bw, LabTheme.Green, "Player.prefab",
             "\"I need the script with guid a91f4c...\"");
        Wire(card, 28 + bw, gap, "looks up");
        Node(card, 28 + bw + gap, bw, LabTheme.Cyan, "Player.cs.meta",
             "guid: a91f4c...    <- the identity");
        Wire(card, 28 + (bw + gap) * 2f - gap, gap, "describes");
        Node(card, 28 + (bw + gap) * 2f, bw, LabTheme.Blue, "Player.cs",
             "just the code - its name can change freely");

        LabUI.Label(card, "b",
            "<b>So renaming and moving are safe.</b>  Unity moves the .meta with the file, the GUID travels, and " +
            "every reference in the project still resolves.\n\n" +
            "<b>And losing the .meta is fatal.</b>  Without it, Unity mints a fresh GUID for the file. The prefab is " +
            "still asking for the old one, finds nothing, and shows <b>Missing (Mono Script)</b> - along with every " +
            "material, sprite and clip that was referenced the same way.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 130f, W - 56, 150);

        LabUI.Label(card, "f",
            "It is a roll number rather than a name: two pupils can share a name, so the register never uses one. " +
            "Lose the slip with the number on it and the school issues a new one - and the old marksheet is looking " +
            "for somebody who no longer exists.",
            LabTheme.Small, LabTheme.InkDim).At(28, 290, W - 56, 40);
    }

    void Node(Transform card, float x, float w, Color c, string name, string sub)
    {
        var box = LabUI.Round(card, "N", c.A(0.12f), LabUI.CardRadius).At(x, LabUI.CardTop, w, 100);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, w - 48, 28);
        LabUI.Label(box.transform, "s", sub, LabTheme.Small, LabTheme.InkMid).At(24, 56, w - 48, 34);
    }

    void Wire(Transform card, float x, float gap, string label)
    {
        LabUI.Box(card, "w", LabTheme.Line).At(x + 12f, LabUI.CardTop + 50f, gap - 24f, 2);
        LabUI.Label(card, "wl", label, LabTheme.Caption, LabTheme.InkDim, TextAnchor.MiddleCenter)
            .At(x - 20f, LabUI.CardTop + 56f, gap + 40f, 20);
    }

    void BuildCauses()
    {
        var card = LabUI.Card(Root, "M", "Three ways the .meta goes wrong, and all three are avoidable", 0, 360, W, 420);

        Cause(card, LabUI.CardTop, LabTheme.Red, "1", "It was put in .gitignore",
              "\"They are generated files, so we ignore them.\"",
              "Every developer's Unity then invents its own GUIDs, and the project breaks differently on every " +
              "machine. Unity's own recommended gitignore includes .meta files deliberately - this is the mistake " +
              "it exists to prevent.");

        Cause(card, LabUI.CardTop + 116f, LabTheme.Amber, "2", "The file was moved from Explorer",
              "Renamed, moved or deleted outside Unity.",
              "The .meta stays behind, or goes without its file. Unity then generates a new GUID for the moved " +
              "file. Always rename, move and delete from inside the Project window.");

        Cause(card, LabUI.CardTop + 232f, LabTheme.Violet, "3", "A merge took the wrong side",
              "A .meta conflict resolved with \"theirs\".",
              "The GUID changed, so every reference to that asset broke at once. On a .meta conflict, keep the " +
              "original GUID - the one both sides started from.");

        LabUI.Label(card, "f",
            "<b>All three have the same root:</b> treating the .meta file as noise rather than as the asset's " +
            "identity. It is the only place the GUID exists, and the GUID is the only thing any reference actually " +
            "points at.",
            LabTheme.Body, LabTheme.InkMid).At(28, 348, W - 56, 56);
    }

    void Cause(Transform card, float y, Color c, string num, string name, string what, string result)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 96);
        LabUI.Label(card, "n", num, 26, c.A(0.5f), TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 34, 34);
        LabUI.Label(card, "h", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(84, y + 2, 480, 28);
        LabUI.Label(card, "w", what, LabTheme.Small, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Italic)
            .At(84, y + 34, 480, 44);
        LabUI.Label(card, "r", result, 16, LabTheme.InkMid).At(600, y, W - 656, 100);
    }
}
