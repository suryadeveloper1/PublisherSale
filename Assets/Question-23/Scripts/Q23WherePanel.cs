using UnityEngine;

/// <summary>Section 2 - what belongs in each stage, and how to tell.</summary>
public class Q23WherePanel : LabPanel
{
    public override string TabName { get { return "What belongs where"; } }

    protected override void Build()
    {
        float cw = (W - 24f) / 2f;

        var v = LabUI.Card(Root, "V", "Vertex stage - once per point", 0, 0, cw, 424);
        LabUI.Box(v, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        Entry(v, cw, 0, LabTheme.Blue, "Put the point on screen",
              "The one job it cannot skip: object space to world to clip space. Every vertex shader does this.");
        Entry(v, cw, 1, LabTheme.Blue, "Move the mesh",
              "Grass bending, water swell, a flag, a jelly wobble. Cheap here, and impossible in the fragment stage.");
        Entry(v, cw, 2, LabTheme.Blue, "Prepare what the fragment needs",
              "UVs, world position, the vector to the camera. Computed at the corners, interpolated for free.");
        Entry(v, cw, 3, LabTheme.Blue, "Anything that changes smoothly",
              "A gradient down a wall, a fade by distance. If it can be interpolated, it belongs here.");

        var f = LabUI.Card(Root, "F", "Fragment stage - once per pixel", cw + 24f, 0, cw, 424);
        LabUI.Box(f, "acc", LabTheme.Red).At(0, 0, cw, 3);
        Entry(f, cw, 0, LabTheme.Red, "Sample textures",
              "Reading a texture is a memory fetch. On a mobile GPU this is usually the most expensive thing you do.");
        Entry(f, cw, 1, LabTheme.Red, "Lighting",
              "Per-pixel lighting is why things look round instead of faceted. It is also the bulk of the cost.");
        Entry(f, cw, 2, LabTheme.Red, "Alpha, fresnel, rim light",
              "Everything people mean when they say the look. All of it is per-pixel by nature.");
        Entry(f, cw, 3, LabTheme.Red, "Anything that must be sharp",
              "Interpolating loses detail. A hard edge or a crisp mask has to be decided here.");

        var q = LabUI.Card(Root, "Q", "The question that sorts any line of shader code", 0, 448, W, 332);
        LabUI.Label(q, "big",
            "<b>\"Would this value be wrong if I worked it out at the three corners and blended between them?\"</b>",
            24, LabTheme.Ink).At(28, LabUI.CardTop, W - 56, 40);

        float bw = (W - 56f - 24f) / 2f;
        var no = LabUI.Round(q, "N", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop + 52f, bw, 176);
        LabUI.Box(no.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(no.transform, "h", "No  ->  move it to the vertex stage", 20, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 28);
        LabUI.Label(no.transform, "b",
            "A distance fade, a wind sway, a simple gradient. Blending these across a triangle gives the same answer, " +
            "so you have just bought the same picture for a thousandth of the work.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, bw - 48, 104);

        var yes = LabUI.Round(q, "Y", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28 + bw + 24f, LabUI.CardTop + 52f, bw, 176);
        LabUI.Box(yes.transform, "acc", LabTheme.Red).At(0, 0, bw, 3);
        LabUI.Label(yes.transform, "h", "Yes  ->  it has to stay per-pixel", 20, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 28);
        LabUI.Label(yes.transform, "b",
            "A texture lookup, a specular highlight, a hard-edged mask. Blend these across a triangle and you get " +
            "smeared, wrong output - so pay for them, and pay attention to how many there are.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, bw - 48, 104);

        LabUI.Label(q, "f",
            "That is the whole method. It is also a much better interview answer than a list, because it is something " +
            "you can apply to a line of code you have never seen.",
            LabTheme.Body, LabTheme.InkMid).At(28, 268, W - 56, 46);
    }

    void Entry(Transform card, float cw, int i, Color c, string head, string body)
    {
        float y = LabUI.CardTop + i * 86f;
        LabUI.Box(card, "d", c).At(28, y + 4, 3, 56);
        LabUI.Label(card, "h", head, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, cw - 74, 24);
        LabUI.Label(card, "b", body, LabTheme.Small, LabTheme.InkMid).At(46, y + 26, cw - 74, 56);
    }
}
