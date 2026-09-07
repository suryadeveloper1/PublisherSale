using UnityEngine;

/// <summary>Section 2 - what each mechanism removes, and how to check it in five minutes.</summary>
public class Q70ToolsPanel : LabPanel
{
    public override string TabName { get { return "What each one removes"; } }

    protected override void Build()
    {
        BuildTable();
        BuildChecks();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Three answers to three different questions - so all three run together", 0, 0, W, 428);

        LabUI.Label(card, "h1", "MECHANISM", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "WHAT IT REMOVES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 500, 18);
        LabUI.Label(card, "h3", "WHAT IT COSTS YOU", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(868, LabUI.CardTop, W - 924, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Blue, "Frustum culling",
            "Anything outside the cone the camera can see.",
            "Nothing. Unity does it every frame, always. There is no switch to turn on.");

        Row(card, 208, LabTheme.Amber, "Occlusion culling",
            "Things inside the cone but hidden behind something solid.",
            "A bake, objects marked Occluder and Occludee Static, CPU time every frame, and data in the build.");

        Row(card, 304, LabTheme.Cyan, "LOD Group",
            "Detail on things far enough away that nobody can see it.",
            "Three meshes per object instead of one, and a per-object setup that has to be done by hand.");

        LabUI.Label(card, "f",
            "<b>They are not alternatives.</b>  Listing them as three features you could enable is the answer that " +
            "sounds rehearsed. Saying that each answers a different question - not visible, hidden, or too far to " +
            "matter - is the answer that sounds like experience.",
            LabTheme.Body, LabTheme.InkMid).At(28, 386, W - 56, 40);
    }

    void Row(Transform card, float y, Color c, string name, string removes, string cost)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 76);
        LabUI.Label(card, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 56);
        LabUI.Label(card, "r", removes, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(348, y, 500, 80);
        LabUI.Label(card, "c", cost,    16, LabTheme.InkMid, TextAnchor.UpperLeft).At(868, y, W - 924, 80);
    }

    void BuildChecks()
    {
        var card = LabUI.Card(Root, "C", "Check these three before changing anything", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Check(card, 28, cw, LabTheme.Blue, "Stats  ->  Tris",
              "Turn the camera and watch the number. If it moves, frustum culling is working.\n\n" +
              "If it never moves, everything is welded into one enormous combined mesh - and nothing can be culled " +
              "at all. That is a finding, not a detail.");

        Check(card, 28 + cw + 12f, cw, LabTheme.Violet, "Frame Debugger",
              "Step through the draws one at a time and watch what is drawn when.\n\n" +
              "This is where you find out that a shadow pass or a UI camera is quietly sending the whole scene a " +
              "second time.");

        Check(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "Shadow Distance",
              "Halve it in the URP Asset and look at Tris again.\n\n" +
              "Shadows are rendered in their own pass, so this one slider often gives more than everything else on " +
              "this page put together.");
    }

    void Check(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 152);
    }
}
