using UnityEngine;

/// <summary>Section 3 - what breaks a batch, what helps, and the property block.</summary>
public class Q20BreakPanel : LabPanel
{
    public override string TabName { get { return "What breaks it"; } }

    protected override void Build()
    {
        BuildLists();
        BuildBlock();
        BuildInterview();
    }

    void BuildLists()
    {
        var card = LabUI.Card(Root, "L", "What breaks a batch, and what saves one", 0, 0, W, 330);

        float cw = (W - 56f - 32f) / 2f;

        LabUI.Label(card, "h1", "THESE BREAK IT", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, cw, 20);
        LabUI.Label(card, "a",
            "A separate material instance - which is exactly what touching renderer.material at runtime gives you\n\n" +
            "A different shader, or the same shader with a different keyword on - a normal map enabled on one and " +
            "not the other\n\n" +
            "Negative scale, so a mirrored object\n\n" +
            "A different lightmap or a different light probe\n\n" +
            "A transparent object drawn in between, which forces the ordering",
            17, LabTheme.InkMid).At(28, 96, cw, 200);

        LabUI.Label(card, "h2", "THESE HELP", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28 + cw + 32f, LabUI.CardTop, cw, 20);
        LabUI.Label(card, "b",
            "A texture atlas - twenty textures on one sheet, so twenty objects share one material\n\n" +
            "Marking anything that does not move as Static\n\n" +
            "GPU Instancing on repeated things - trees, grass, rocks\n\n" +
            "MaterialPropertyBlock instead of a new material, when all you want is a different colour\n\n" +
            "Fewer distinct shaders across the whole project",
            17, LabTheme.InkMid).At(28 + cw + 32f, 96, cw, 200);
    }

    void BuildBlock()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "MPB", "Two hundred enemies, two hundred colours, one material", 0, 354, cw, 426);

        LabUI.Label(card, "b",
            "Reaching for renderer.material to change a colour creates a copy of that material for that renderer. " +
            "Do it to two hundred enemies and you have two hundred materials, and the batching you had is gone.\n\n" +
            "A <b>MaterialPropertyBlock</b> overrides a value for one renderer without creating anything. The " +
            "material stays shared, the batch survives, and each enemy still gets its own colour.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 160);

        LabUI.Label(card, "c",
            "private static readonly int ColorId = Shader.PropertyToID(\"_BaseColor\");\n" +
            "private MaterialPropertyBlock mpb;\n\n" +
            "void SetColor(Color c)\n" +
            "{\n" +
            "    if (mpb == null) mpb = new MaterialPropertyBlock();\n" +
            "    renderer.GetPropertyBlock(mpb);\n" +
            "    mpb.SetColor(ColorId, c);\n" +
            "    renderer.SetPropertyBlock(mpb);   <color=#4ADE80>// no new material, batch intact</color>\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(28, 240, cw - 56, 170);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", cw + 24f, 354, cw, 426);

        LabUI.Label(card, "t",
            "\"A draw call is the CPU telling the GPU to draw one mesh with one material. The bigger cost is the " +
            "SetPass call, because that is the GPU changing state.\n\n" +
            "Static batching welds static meshes with the same material together at build time. GPU instancing " +
            "sends many copies of one mesh in a single call. And the SRP Batcher in URP does not reduce draw calls " +
            "at all - it keeps material data on the GPU so SetPass gets cheaper, which is why lots of materials on " +
            "one shader is fine but lots of shaders is not.\n\n" +
            "In practice I use a texture atlas, mark static things Static, use MaterialPropertyBlock instead of a " +
            "material instance when I only need a different colour, and open the Frame Debugger to read why a " +
            "particular batch broke.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 290);

        LabUI.Hairline(card, 28, 372, cw - 56);
        LabUI.Label(card, "try",
            "<b>Six minutes to prove it:</b>  100 cubes on one material, then look at Batches in the Stats window. " +
            "Duplicate the material and put the copy on half of them - the batch count doubles. Then open the " +
            "Frame Debugger and read the reason Unity gives you.",
            LabTheme.Small, LabTheme.InkMid).At(28, 386, cw - 56, 60);
    }
}
