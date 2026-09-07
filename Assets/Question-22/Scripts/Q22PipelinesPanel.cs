using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the three pipelines side by side, plus a live read of the one
/// this project is actually running.
/// </summary>
public class Q22PipelinesPanel : LabPanel
{
    public override string TabName { get { return "The three, side by side"; } }

    protected override void Build()
    {
        BuildCards();
        BuildLive();
    }

    void BuildCards()
    {
        float cw = (W - 48f) / 3f;

        Pipeline(0f, cw, LabTheme.InkDim, "Built-in", "the old default",
            "Every stage is fixed inside the engine. You cannot reach into the frame; you work around it.",
            new[] { "Old projects, and old tutorial code", "Nothing new is being added to it", "Surface shaders, no Shader Graph" });

        Pipeline(cw + 24f, cw, LabTheme.Green, "URP", "today's default",
            "Light, configurable, and the one most new work starts on. Scales from a phone to a console.",
            new[] { "Mobile, VR, 2D, most games", "Shader Graph and the SRP Batcher", "Renderer Features - your own pass" });

        Pipeline((cw + 24f) * 2f, cw, LabTheme.Violet, "HDRP", "photoreal, at a price",
            "Real-world lighting units, volumetrics, ray tracing. It assumes a machine with room to spare.",
            new[] { "PC and console only", "Does not run on mobile at all", "Heavy, and slow to learn" });
    }

    void Pipeline(float x, float cw, Color c, string name, string tag, string body, string[] bullets)
    {
        var card = LabUI.Card(Root, name, "", x, 0, cw, 440);
        LabUI.Box(card, "acc", c).At(0, 0, cw, 3);

        LabUI.Label(card, "n", name, 30, c, TextAnchor.UpperLeft, FontStyle.Bold).At(28, 30, cw - 56, 40);
        LabUI.Label(card, "t", tag, LabTheme.Small, LabTheme.InkDim).At(28, 72, cw - 56, 22);
        LabUI.Hairline(card, 28, 106, cw - 56);
        LabUI.Label(card, "b", body, LabTheme.Body, LabTheme.InkMid).At(28, 124, cw - 56, 116);

        for (int i = 0; i < bullets.Length; i++)
        {
            float y = 250f + i * 58f;
            LabUI.Box(card, "d", c).At(28, y + 6, 3, 20);
            LabUI.Label(card, "bl", bullets[i], LabTheme.Small, LabTheme.Ink).At(44, y, cw - 72, 50);
        }
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "Live", "And what is this project running right now?", 0, 464, W, 316);

        var rp = GraphicsSettings.currentRenderPipeline;
        string assetName = rp != null ? rp.GetType().Name : "none";
        bool srp = rp != null;
        bool urp = srp && assetName.Contains("Universal");
        bool hdrp = srp && assetName.Contains("HDRenderPipeline");

        Color c = urp ? LabTheme.Green : hdrp ? LabTheme.Violet : LabTheme.InkDim;
        string label = urp ? "URP" : hdrp ? "HDRP" : srp ? "a custom SRP" : "Built-in";

        var box = LabUI.Round(card, "B", c.A(0.12f), LabUI.CardRadius).At(28, LabUI.CardTop, 460, 190);
        LabUI.Box(box.transform, "acc", c).At(0, 0, 460, 3);
        LabUI.Label(box.transform, "k", "GraphicsSettings.currentRenderPipeline", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 26, 412, 18);
        LabUI.Label(box.transform, "v", label, 46, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 50, 412, 60);
        LabUI.Label(box.transform, "a", srp ? "asset type: " + assetName : "no pipeline asset assigned",
                    LabTheme.Small, LabTheme.InkMid).At(24, 118, 412, 50);

        LabUI.Label(card, "b",
            "That one line is worth knowing, because it is also how you find out why a shader is pink. A pink material " +
            "means exactly one thing: <b>the shader it asks for does not exist in this pipeline</b>. Almost always it is " +
            "a Built-in <b>Standard</b> shader that has arrived in a URP project.\n\n" +
            "Fix it with <b>Edit, Rendering, Materials, Convert Selected</b>, or set the shader to <b>URP/Lit</b> by hand.\n\n" +
            "And the part worth saying out loud in an interview: <b>changing pipeline mid-project is not a setting, it is " +
            "a project.</b> Every material, every custom shader and all of the lighting has to be redone. Which is why " +
            "the question is asked at all - it is a decision you make on day one, from the target device, not from what " +
            "looks modern.",
            LabTheme.Body, LabTheme.InkMid).At(516, LabUI.CardTop, W - 572, 224);
    }
}
