using UnityEngine;

/// <summary>
/// Section 3 - the pink material, and what a mid-project switch really costs.
/// </summary>
public class Q22CostPanel : LabPanel
{
    public override string TabName { get { return "Pink, and what it costs"; } }

    protected override void Build()
    {
        BuildPink();
        BuildCost();
        BuildFeature();
    }

    void BuildPink()
    {
        var card = LabUI.Card(Root, "P", "Everything went pink", 0, 0, W, 268);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Pink means one thing and only one thing:\n" +
            "<b>the shader this material asks for does not exist in this pipeline.</b>",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 780, 74);

        LabUI.Label(card, "b",
            "It is not a broken texture, a missing mesh or a lighting problem. Unity could not find the shader, so it " +
            "drew the error shader - and the error shader is magenta because magenta is the one colour no artist " +
            "chooses by accident.\n\n" +
            "In practice it is a Built-in <b>Standard</b> material that has arrived in a URP project, usually inside an " +
            "asset from the store.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 780, 140);

        float x = 848f, w = W - 876f;
        Fix(card, x, LabUI.CardTop, w, LabTheme.Green, "1  The bulk fix",
            "Edit, Rendering, Materials, Convert Selected Built-in Materials to URP.");
        Fix(card, x, LabUI.CardTop + 62f, w, LabTheme.Blue, "2  The one-off fix",
            "Set the material's shader to URP/Lit and reassign its textures.");
        Fix(card, x, LabUI.CardTop + 124f, w, LabTheme.Amber, "3  When neither works",
            "It is a custom shader. Nothing converts that for you - it has to be rewritten.");
    }

    void Fix(Transform card, float x, float y, float w, Color c, string head, string body)
    {
        LabUI.Box(card, "d", c).At(x, y + 2, 3, 44);
        LabUI.Label(card, "h", head, 17, c, UnityEngine.TextAnchor.UpperLeft, UnityEngine.FontStyle.Bold).At(x + 16, y, w - 16, 22);
        LabUI.Label(card, "b", body, LabTheme.Small, LabTheme.InkMid).At(x + 16, y + 24, w - 16, 40);
    }

    void BuildCost()
    {
        var card = LabUI.Card(Root, "C", "What switching pipeline mid-project actually costs", 0, 292, W, 268);

        float cw = (W - 56f - 36f) / 4f;
        Cost(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Amber,  "Every material",
             "The automatic converter handles the ordinary ones. The interesting ones are always the exceptions.");
        Cost(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Red,    "Every custom shader",
             "Rewritten by hand. Surface shaders do not exist in URP, so the port is not mechanical.");
        Cost(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "All of the lighting",
             "Intensities, colours and bakes are all pipeline-specific. The scene will look wrong and has to be relit.");
        Cost(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Blue,   "Post and camera work",
             "Volumes, stacking and any camera hacks written against Built-in behaviour.");

        LabUI.Label(card, "f",
            "None of that is dangerous. All of it is weeks. This is why the pipeline decision belongs to day one, and " +
            "why saying so is most of a good answer.",
            LabTheme.Body, LabTheme.InkMid).At(28, 212, W - 56, 44);
    }

    void Cost(Transform card, float x, float w, Color c, string head, string body)
    {
        var box = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.ChipRadius).At(x, LabUI.CardTop, w, 122);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "h", head, 18, c, UnityEngine.TextAnchor.UpperLeft, UnityEngine.FontStyle.Bold).At(20, 22, w - 40, 24);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(20, 50, w - 40, 66);
    }

    void BuildFeature()
    {
        var card = LabUI.Card(Root, "F", "The one URP feature worth naming out loud", 0, 584, W, 196);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "n", "Renderer Features", 26, LabTheme.Green,
                    UnityEngine.TextAnchor.UpperLeft, UnityEngine.FontStyle.Bold).At(28, LabUI.CardTop, 400, 34);
        LabUI.Label(card, "b",
            "A pass of your own, inserted at a chosen point in the frame. Outlines drawn after opaques. Enemies " +
            "rendered through walls on their own layer. A distortion pass before post.\n\n" +
            "On Built-in these needed a second camera, a replacement shader and a certain amount of luck. Naming this " +
            "shows you have used URP rather than only chosen it.",
            LabTheme.Body, LabTheme.InkMid).At(440, LabUI.CardTop, W - 496, 110);
    }
}
