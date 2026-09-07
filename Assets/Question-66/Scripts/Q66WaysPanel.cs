using UnityEngine;

/// <summary>Section 2 - the four mechanisms, and which one a given situation wants.</summary>
public class Q66WaysPanel : LabPanel
{
    public override string TabName { get { return "Four ways, one decision"; } }

    protected override void Build()
    {
        BuildTable();
        BuildCode();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four mechanisms, and they are not alternatives to each other", 0, 0, W, 428);

        LabUI.Label(card, "h1", "MECHANISM", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "WHAT IT ACTUALLY DOES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 520, 18);
        LabUI.Label(card, "h3", "WHEN YOU REACH FOR IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(888, LabUI.CardTop, W - 944, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Blue, "SRP Batcher",
            "Keeps each material's constants resident on the GPU, so switching between materials that share a shader is cheap.",
            "On by default in URP. You get it for free, as long as the shader is SRP-compatible.");

        Row(card, 190, LabTheme.Green, "GPU Instancing",
            "One mesh and one material, thousands of copies in a single draw, each with its own per-instance data.",
            "The same mesh repeated a lot - crates, grass, a crowd.");

        Row(card, 272, LabTheme.Violet, "MaterialPropertyBlock",
            "Sends a per-renderer value into the draw without creating a material. This is the part that makes the colours different.",
            "Whenever a per-object colour or number is what broke batching in the first place.");

        Row(card, 354, LabTheme.Amber, "Static batching",
            "Welds meshes that never move into one large mesh at build time.",
            "Level geometry. Costs memory - the combined mesh is a second copy.");
    }

    void Row(Transform card, float y, Color c, string name, string what, string when)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 62);
        LabUI.Label(card, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 50);
        LabUI.Label(card, "w", what, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(348, y, 520, 66);
        LabUI.Label(card, "u", when, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(888, y, W - 944, 66);
    }

    void BuildCode()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "A", "The line that costs you the batch", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "code",
            "void SetColour(Color c)\n" +
            "{\n" +
            "    rend.material.color = c;   <color=#FB7185>// a copy, right here</color>\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 96);
        LabUI.Label(a, "b",
            "A thousand objects is a thousand materials and a thousand draws - and those copies are never collected " +
            "on their own, because a material a renderer created is an asset that no GameObject owns.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 108f, cw - 56, 90);
        LabUI.Label(a, "c",
            "It is also the reason instancing \"does not work\": the objects no longer share a material, so there is " +
            "nothing to instance.",
            LabTheme.Body, LabTheme.InkDim).At(28, LabUI.CardTop + 206f, cw - 56, 62);

        var b = LabUI.Card(Root, "B", "And the line that keeps it", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b, "code",
            "static MaterialPropertyBlock _mpb;\n" +
            "static readonly int Id = Shader.PropertyToID(\"_BaseColor\");\n" +
            "\n" +
            "void SetColour(Color c)\n" +
            "{\n" +
            "    if (_mpb == null) _mpb = new MaterialPropertyBlock();\n" +
            "    rend.GetPropertyBlock(_mpb);\n" +
            "    _mpb.SetColor(Id, c);\n" +
            "    rend.SetPropertyBlock(_mpb);\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 200);
        LabUI.Label(b, "b",
            "One block, reused, and <b>PropertyToID</b> resolved once - the string overloads hash the name on every " +
            "call. The material stays shared, so the batch survives.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 208f, cw - 56, 62);
    }
}
