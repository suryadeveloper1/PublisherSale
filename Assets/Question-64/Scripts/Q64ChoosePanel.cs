using UnityEngine;

/// <summary>Section 2 - Shader Graph or HLSL, and the fact that settles it.</summary>
public class Q64ChoosePanel : LabPanel
{
    public override string TabName { get { return "Graph, or HLSL"; } }

    protected override void Build()
    {
        BuildFact();
        BuildTable();
    }

    void BuildFact()
    {
        var card = LabUI.Card(Root, "F", "The fact most people miss", 0, 0, W, 196);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "<b>Shader Graph generates HLSL.</b>  It is not a different technology - it is a visual front end for " +
            "the same thing.",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 900, 74);

        LabUI.Label(card, "b",
            "So the choice is not about capability or speed. It is about who is going to edit it, how it will be " +
            "reviewed, and whether you need control over the parts the graph hides.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 900, 66);

        LabUI.Label(card, "n",
            "You can see the generated code, too: right-click a Shader Graph asset and view the generated shader. " +
            "It is worth doing once - it makes the abstraction stop being mysterious.",
            LabTheme.Body, LabTheme.InkMid).At(968, LabUI.CardTop, W - 1024, 120);
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Five differences, and version control is the one people forget", 0, 220, W, 560);

        LabUI.Label(card, "h1", "",                LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "SHADER GRAPH",    LabTheme.Caption, LabTheme.Cyan,   TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 560, 18);
        LabUI.Label(card, "h3", "HAND-WRITTEN HLSL", LabTheme.Caption, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold).At(928, LabUI.CardTop, W - 984, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, "Who can edit it",
            "An artist. The preview updates as they drag, so iteration is immediate.",
            "A programmer, with a compile between every change.");
        Row(card, 186, "Where it is stronger",
            "Surface looks: dissolve, hologram, water, toon shading.",
            "Custom lighting, compute, and anywhere you want to count instructions.");
        Row(card, 264, "Version control",
            "A large JSON file. Diffing it is unpleasant and merging it is close to impossible.",
            "A text file. It diffs and merges like any other code.");
        Row(card, 342, "Pipelines",
            "URP and HDRP only.",
            "Anywhere, including Built-in.");
        Row(card, 420, "Speed",
            "Usually comparable - but a convenient node can add work you did not intend.",
            "Exactly what you wrote, and nothing else.");

        LabUI.Label(card, "f",
            "<b>The version control row decides more real projects than the others.</b>  Two artists cannot work on " +
            "the same graph at once in any comfortable way - so on a team, graphs want the same treatment as " +
            "scenes: one owner at a time, or split into sub-graphs.",
            LabTheme.Body, LabTheme.InkMid).At(28, 502, W - 56, 50);
    }

    void Row(Transform card, float y, string what, string graph, string hlsl)
    {
        LabUI.Box(card, "d", LabTheme.Line).At(28, y + 2, 3, 58);
        LabUI.Label(card, "w", what,  18, LabTheme.Ink,    TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 300, 58);
        LabUI.Label(card, "g", graph, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(348, y, 560, 58);
        LabUI.Label(card, "h", hlsl,  16, LabTheme.InkMid, TextAnchor.UpperLeft).At(928, y, W - 984, 58);
    }
}
