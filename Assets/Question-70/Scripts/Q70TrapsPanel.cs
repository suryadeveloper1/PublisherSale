using UnityEngine;

/// <summary>Section 3 - where each one stops paying, and the one nobody mentions.</summary>
public class Q70TrapsPanel : LabPanel
{
    public override string TabName { get { return "Where it stops paying"; } }

    protected override void Build()
    {
        BuildTraps();
        BuildFourth();
    }

    void BuildTraps()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "O", "Occlusion culling is not a free win", 0, 0, cw, 428);
        LabUI.Box(a, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "It is superb indoors and in dense cities, where walls hide a great deal.\n\n" +
            "In open country or on a hillside it hides very little, and it still costs CPU every frame checking " +
            "visibility data. The bake also goes into the build, and on a large level that can be a hundred " +
            "megabytes.\n\n" +
            "<b>So the honest sentence is: occlusion culling trades CPU for GPU.</b>  Look in the Profiler first and " +
            "find out which of the two you are actually short of. If you are CPU-bound, this makes things worse.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        LabUI.Label(a, "f",
            "That one sentence is worth more than reciting the whole feature list, because it is the part that " +
            "only shows up once you have shipped something.",
            LabTheme.Body, LabTheme.InkDim).At(28, LabUI.CardTop + 250f, cw - 56, 76);

        var b = LabUI.Card(Root, "L", "And the LOD mistake almost everyone makes", cw + 24f, 0, cw, 428);
        LabUI.Box(b, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>Levels that are too close together.</b>  LOD0 at 10,000 triangles and LOD1 at 9,000 achieves " +
            "nothing at all. The steps have to be steep - roughly halving each time: <b>10k, 4k, 1.5k</b>.\n\n" +
            "<b>No Culled band at the end.</b>  Without it, a rock three hundred metres away is still being drawn. " +
            "The last band should remove the object entirely.\n\n" +
            "<b>A LOD Group on everything.</b>  The group has its own per-frame cost. It belongs on things that are " +
            "heavy, or that appear many times over - not on every prop in the level.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 300);
    }

    void BuildFourth()
    {
        var card = LabUI.Card(Root, "F", "The fourth one, which almost nobody mentions", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#4ADE80>// per-layer far distances, one array, set once</color>\n" +
            "float[] d = new float[32];\n" +
            "d[LayerMask.NameToLayer(\"Grass\")]     = 25f;\n" +
            "d[LayerMask.NameToLayer(\"Props\")]     = 60f;\n" +
            "d[LayerMask.NameToLayer(\"Buildings\")] = 500f;\n" +
            "cam.layerCullDistances = d;",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 700, 150);

        LabUI.Label(card, "b",
            "<b>Small things disappear completely rather than getting simpler.</b>  On mobile that is often worth " +
            "more than LOD, and it is one array set once at startup.\n\n" +
            "Pair it with a shorter shadow distance and you have the two cheapest wins available, both of them a " +
            "single value.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 162f, 700, 120);

        var q = LabUI.Round(card, "Q", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(760, LabUI.CardTop, W - 816, 250);
        float qw = W - 816;
        LabUI.Box(q.transform, "acc", LabTheme.Green).At(0, 0, qw, 3);
        LabUI.Label(q.transform, "k", "IN THE INTERVIEW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, qw - 48, 18);
        LabUI.Label(q.transform, "t",
            "\"All three answer different questions. Frustum culling Unity does itself, every frame - anything " +
            "outside the camera's cone is never submitted. Occlusion culling removes what is in front of you but " +
            "hidden behind a wall; it has to be baked, and it pays best indoors or in a dense city - in open " +
            "country it costs CPU and saves little. LOD reduces detail at distance, but only if each level is " +
            "roughly half the last and there is a Culled band at the end. I check the Profiler first to see whether " +
            "we are CPU-bound or GPU-bound, because occlusion culling trades one for the other. And on mobile my " +
            "first two moves are usually shadow distance and per-layer cull distances - cheapest to do, biggest " +
            "return.\"",
            18, LabTheme.Green).At(24, 50, qw - 48, 190);
    }
}
