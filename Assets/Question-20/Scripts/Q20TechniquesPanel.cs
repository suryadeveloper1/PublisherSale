using UnityEngine;

/// <summary>Section 2 - the four techniques, and the SRP Batcher twist.</summary>
public class Q20TechniquesPanel : LabPanel
{
    public override string TabName { get { return "Four techniques"; } }

    protected override void Build()
    {
        BuildTable();
        BuildTwist();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four techniques, four different tricks", 0, 0, W, 430);

        LabUI.Label(card, "h1", "TECHNIQUE",     LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 340, 20);
        LabUI.Label(card, "h2", "WHAT IT DOES",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(400,  LabUI.CardTop, 660, 20);
        LabUI.Label(card, "h3", "WHAT IT NEEDS", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1100, LabUI.CardTop, 664, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 106, LabTheme.Blue, "Static Batching",
            "Welds several meshes into one big mesh at build time, so they go out together.",
            "Objects marked Static, same material. Costs extra memory for the combined mesh.");
        Row(card, 176, LabTheme.Amber, "Dynamic Batching",
            "Merges small meshes on the CPU, every frame.",
            "Under 900 vertex attributes. These days it often costs more than it saves - measure it.");
        Row(card, 246, LabTheme.Green, "GPU Instancing",
            "A thousand copies of one mesh in a single call, with per-copy position and colour.",
            "One mesh, one material, and Enable Instancing ticked on the material. Trees, grass, rocks.");
        Row(card, 316, LabTheme.Violet, "SRP Batcher  (URP and HDRP)",
            "Does not reduce draw calls. Keeps material data resident on the GPU so each draw does not resend it.",
            "Materials that share a shader. Different colours and values are fine - different shaders are not.");
    }

    void Row(Transform card, float y, Color c, string name, string what, string needs)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 40);
        LabUI.Label(card, "a", name,  18, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 350, 50);
        LabUI.Label(card, "b", what,  16, LabTheme.Ink,    TextAnchor.UpperLeft).At(400,  y, 680, 50);
        LabUI.Label(card, "c", needs, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1100, y, 664, 50);
    }

    void BuildTwist()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "Tw", "The SRP Batcher twist people get wrong", 0, 454, cw, 326);
        LabUI.Label(a, "b",
            "Turn the SRP Batcher on, open the Frame Debugger, and the draw call count does not go down. That is " +
            "where the confusion starts.\n\n" +
            "It is not trying to reduce draw calls. It keeps each material's data in GPU memory permanently, so " +
            "moving from one draw to the next does not mean the CPU resending the whole material. It cuts the " +
            "<b>SetPass</b> cost, which is the expensive half anyway.\n\n" +
            "The practical consequence for URP: <b>fifty materials in fifty different colours is fine. Fifty " +
            "different shaders is not.</b> Variety in values is cheap. Variety in shaders is not.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 230);

        var b = LabUI.Card(Root, "FD", "Let the Frame Debugger tell you", cw + 24f, 454, cw, 326);
        LabUI.Label(b, "b",
            "Window, Analysis, Frame Debugger, Enable.\n\n" +
            "The frame is now rebuilt one draw call at a time, and on every step Unity writes out, in plain " +
            "English, <b>\"Why this draw call can't be batched with the previous one\"</b>.\n\n" +
            "That one line answers more batching questions than any amount of theory, because it tells you about " +
            "your scene rather than about batching in general. Naming this tool in an interview lands well - it " +
            "says you have chased this down rather than only read about it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 230);
    }
}
