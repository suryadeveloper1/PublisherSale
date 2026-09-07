using UnityEngine;

/// <summary>Section 3 - past the point where a GameObject per thing is affordable.</summary>
public class Q66CrowdPanel : LabPanel
{
    public override string TabName { get { return "When 100,000 is the number"; } }

    protected override void Build()
    {
        BuildCrowd();
        BuildAnswer();
    }

    void BuildCrowd()
    {
        var card = LabUI.Card(Root, "C", "A thousand crates is fine. A hundred thousand blades of grass is not.", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "At some count the <b>GameObject itself</b> is the cost, not the draw call. Each one carries a Transform, " +
            "a place in the hierarchy, a culling entry and its own memory - before anything is drawn at all.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 900, 74);

        LabUI.Label(card, "code",
            "<color=#5EEAD4>// One call, up to 1023 copies, and not a single GameObject</color>\n" +
            "Matrix4x4[] batch = new Matrix4x4[1023];   <color=#5EEAD4>// position, rotation, scale each</color>\n" +
            "\n" +
            "void Update()\n" +
            "{\n" +
            "    Graphics.DrawMeshInstanced(grassMesh, 0, grassMat, batch, batch.Length);\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop + 88f, 900, 150);

        LabUI.Label(card, "n",
            "<b>And one step further: Graphics.RenderMeshIndirect.</b>  The instance data lives on the GPU and stays " +
            "there, so the CPU sends nothing per frame - it just says draw. That is how real grass fields, crowds and " +
            "particle fields are done.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 250f, 900, 90);

        var box = LabUI.Round(card, "D", LabTheme.Cyan.A(0.10f), LabUI.CardRadius).At(960, LabUI.CardTop, W - 1016, 296);
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, W - 1016, 3);
        LabUI.Label(box.transform, "k", "THE WHOLE DECISION, IN FOUR LINES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 1064, 18);

        Line(box.transform, 56,  LabTheme.Amber,  "Never moves, all different",   "Static batching");
        Line(box.transform, 116, LabTheme.Green,  "Moves, all the same mesh",     "GPU Instancing");
        Line(box.transform, 176, LabTheme.Blue,   "Different materials, one shader", "SRP Batcher - already on");
        Line(box.transform, 236, LabTheme.Violet, "Too many to be GameObjects",   "DrawMeshInstanced / Indirect");
    }

    void Line(Transform parent, float y, Color c, string cond, string answer)
    {
        LabUI.Label(parent, "c", cond, 17, LabTheme.InkMid, TextAnchor.UpperLeft).At(24, y, 300, 26);
        LabUI.Label(parent, "a", answer, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, y + 26, 340, 26);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "Say it in this order, and the last sentence is the one that lands", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"First I make sure nothing is touching <b>renderer.material</b>, because that clones a material per " +
            "object - it leaks memory and it breaks batching at the same time. If I need a per-object colour I use a " +
            "<b>MaterialPropertyBlock</b>, which sends the value without creating a material. Then I tick <b>GPU " +
            "Instancing</b> on the material so one mesh and one material go out in a single draw. In URP the SRP " +
            "Batcher already does a lot of this as long as the shader is compatible. And if the count is high enough " +
            "that the GameObjects themselves are the cost - grass, a crowd - I do not create GameObjects at all, I " +
            "draw with <b>RenderMeshIndirect</b>. I confirm all of it in the Frame Debugger, because that is where " +
            "Unity states why a batch was broken.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1020, 200);

        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(1076, LabUI.CardTop, W - 1132, 200);
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, W - 1132, 3);
        LabUI.Label(box.transform, "k", "SEVEN MINUTES, ON YOUR OWN SCENE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 1180, 18);
        LabUI.Label(box.transform, "b",
            "200 cubes on one material. Read <b>Batches</b> in the Stats window - it is low.\n\n" +
            "Now set <b>.material.color</b> on each and press Play. It goes to 200.\n\n" +
            "Now do the same colours with a property block and tick GPU Instancing. It drops back, and the cubes are " +
            "still all different.",
            LabTheme.Small, LabTheme.InkMid).At(24, 52, W - 1180, 138);

        LabUI.Label(card, "f",
            "The first tab does exactly that experiment on real renderers, with the real batch count, so you can " +
            "watch the three numbers move together.",
            LabTheme.Body, LabTheme.InkDim).At(28, 276, W - 56, 40);
    }
}
