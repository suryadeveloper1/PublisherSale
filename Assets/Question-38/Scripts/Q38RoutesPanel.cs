using UnityEngine;

/// <summary>Section 1 - the four ways an asset gets into a build, and who decides.</summary>
public class Q38RoutesPanel : LabPanel
{
    public override string TabName { get { return "Four ways in"; } }

    protected override void Build()
    {
        BuildKey();
        BuildTable();
    }

    void BuildKey()
    {
        var card = LabUI.Card(Root, "K", "One sentence decides the whole question", 0, 0, W, 196);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "<b>What ends up in the build is decided by who references it.</b>",
            28, LabTheme.Ink).At(28, LabUI.CardTop, 820, 40);

        LabUI.Label(card, "b",
            "An asset dragged into a scene or a prefab is referenced, so it ships. An asset nothing references does " +
            "not ship - Unity strips it.\n\n" +
            "Every one of the four routes below is a different answer to \"who is holding the reference, and when\".",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 48f, 820, 84);

        LabUI.Label(card, "q",
            "Which is why this question usually arrives attached to another one: <b>\"why is the build 900 MB?\"</b>  " +
            "The answer is almost always that something is holding a reference nobody meant to hold.",
            LabTheme.Body, LabTheme.InkMid).At(880, LabUI.CardTop, W - 936, 120);
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four routes, and what each one is for", 0, 220, W, 560);

        LabUI.Label(card, "h1", "ROUTE",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "HOW IT WORKS", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 560, 18);
        LabUI.Label(card, "h3", "THE ADVICE TODAY", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(928, LabUI.CardTop, W - 984, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green, "Direct reference",
            "Dragged into a prefab or a scene. It goes into the build and loads with whatever holds it.",
            "Completely fine, and the right default for anything small that is always needed. Nothing to configure.");

        Row(card, 218, LabTheme.Red, "A Resources/ folder",
            "Everything in any folder with that name goes into the build, whether it is used or not. Loaded by " +
            "string path at runtime.",
            "Do not use it in new code. It inflates the build with things nobody references, and it builds an index " +
            "at startup that you pay for on every launch.");

        Row(card, 328, LabTheme.Amber, "AssetBundles",
            "Separate packages built alongside the game and loaded at runtime, from disk or from a server.",
            "Powerful, and entirely manual: you own the dependency graph, the versioning and the caching. The older " +
            "way, and still what Addressables is built on underneath.");

        Row(card, 438, LabTheme.Cyan, "Addressables",
            "Every asset gets an address. Unity works out dependencies, loads asynchronously, and can fetch from a " +
            "remote server.",
            "The right answer today, and the one to name. Bundles without hand-managing bundles - and the same " +
            "system whether the content is local or downloaded.");
    }

    void Row(Transform card, float y, Color c, string name, string how, string advice)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 84);
        LabUI.Label(card, "n", name,   19, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 300, 28);
        LabUI.Label(card, "h", how,    16, LabTheme.Ink,    TextAnchor.UpperLeft).At(348, y, 560, 92);
        LabUI.Label(card, "a", advice, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(928, y, W - 984, 92);
    }
}
