using UnityEngine;

/// <summary>Section 2 - the three things being asked for, and what each one actually needs.</summary>
public class Q67JobsPanel : LabPanel
{
    public override string TabName { get { return "Three jobs, one idea"; } }

    protected override void Build()
    {
        BuildTable();
        BuildCode();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "All three are a second camera - set up three different ways", 0, 0, W, 428);

        LabUI.Label(card, "h1", "WHAT THEY ASKED FOR", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 320, 18);
        LabUI.Label(card, "h2", "HOW IT IS BUILT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(368, LabUI.CardTop, 520, 18);
        LabUI.Label(card, "h3", "AND THE PART PEOPLE MISS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(908, LabUI.CardTop, W - 964, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Blue, "Minimap",
            "An orthographic camera looking straight down, rendering to a RenderTexture, shown on a UI RawImage.",
            "Narrow the culling mask to a minimap layer. Rendering the whole city a second time is the mistake.");

        Row(card, 212, LabTheme.Cyan, "Rear-view mirror",
            "A camera facing backwards, into a RenderTexture, used as the material on a quad.",
            "Keep it small - 256 by 128 is plenty - and clear depth only. Full resolution here is double the GPU.");

        Row(card, 312, LabTheme.Violet, "A weapon that never clips",
            "Two cameras stacked: a Base camera for the world, an Overlay camera for the weapon alone.",
            "The Overlay has its own near clip plane, so the gun is drawn in its own little space and can never poke through a wall.");
    }

    void Row(Transform card, float y, Color c, string name, string how, string miss)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 76);
        LabUI.Label(card, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 56);
        LabUI.Label(card, "h", how,  16, LabTheme.Ink,    TextAnchor.UpperLeft).At(368, y, 520, 84);
        LabUI.Label(card, "m", miss, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(908, y, W - 964, 84);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And the minimap itself is about five lines", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Blue).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "[SerializeField] Camera mapCam;      <color=#58B6FF>// Projection: Orthographic</color>\n" +
            "[SerializeField] Transform player;\n" +
            "\n" +
            "void LateUpdate()                    <color=#58B6FF>// after the player has moved</color>\n" +
            "{\n" +
            "    Vector3 p = player.position;\n" +
            "    mapCam.transform.position = new Vector3(p.x, p.y + 40f, p.z);\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 180);

        LabUI.Label(card, "b",
            "<b>LateUpdate, not Update.</b>  Put it in Update and the map follows a position the player has already " +
            "left, so it lags by exactly one frame - visible as a shimmer nobody can quite name.\n\n" +
            "The camera's <b>Target Texture</b> is the RenderTexture asset; the RawImage's <b>Texture</b> is the same " +
            "asset. That is the whole connection - there is no code between them.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, W - 1016, 180);

        LabUI.Label(card, "f",
            "Same shape for the mirror: point the camera backwards and put the RenderTexture on a quad's material " +
            "instead of a RawImage.",
            LabTheme.Body, LabTheme.InkDim).At(28, 268, W - 56, 44);
    }
}
