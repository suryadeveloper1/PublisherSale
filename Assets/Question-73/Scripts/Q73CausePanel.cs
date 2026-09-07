using UnityEngine;

/// <summary>Section 2 - the six causes, spelled out.</summary>
public class Q73CausePanel : LabPanel
{
    public override string TabName { get { return "Six causes, in order"; } }

    protected override void Build()
    {
        BuildTable();
        BuildAuto();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "What to look at, and what you are looking for", 0, 0, W, 428);

        LabUI.Label(card, "h1", "CHECK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 340, 18);
        LabUI.Label(card, "h2", "WHAT YOU ARE LOOKING FOR", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(388, LabUI.CardTop, W - 444, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Red, "1  Was lighting baked?",
            "Lighting window. If lighting was only ever generated in the editor, none of it is in the build - which is exactly the reported symptom. Historically this was Auto Generate left ticked, and it is still the first thing to rule out.");

        Row(card, 168, LabTheme.Amber, "2  Is the scene in the build list?",
            "Lighting data travels with the scene. A scene added after the last bake carries stale data with it.");

        Row(card, 228, LabTheme.Blue, "3  Which quality level?",
            "The editor usually runs on the top level and a build often defaults to the middle one - different shadows, different URP Asset, different post-processing.");

        Row(card, 288, LabTheme.Cyan, "4  Environment lighting",
            "Lighting, Environment: is the source Skybox or Color? Without a bake, skybox ambient can resolve differently in a build.");

        Row(card, 348, LabTheme.Violet, "5  Colour space",
            "Linear or Gamma. Older mobile GPUs used to fall back to Gamma silently, and a Linear-authored project then looks washed out everywhere.");
    }

    void Row(Transform card, float y, Color c, string name, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 44);
        LabUI.Label(card, "n", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 340, 44);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(388, y, W - 444, 50);
    }

    void BuildAuto()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "S", "6  And only then, the shader", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "A shader can be stripped from a build because no material appeared to use it - and the material then " +
            "falls back to something else. Sometimes that is magenta, and obvious. Sometimes it is a plain grey " +
            "fallback, which looks like a lighting problem rather than a shader one.\n\n" +
            "<b>The Frame Debugger names it.</b>  Step to the draw and read which shader ran. The fix is Always " +
            "Included Shaders, or a Shader Variant Collection.\n\n" +
            "It is last on the list because it is the rarest of the six and the slowest to check - not because it " +
            "is unlikely enough to skip.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);

        var b = LabUI.Card(Root, "H", "And one that catches people at both ends", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>Bright lights and emissive materials with no tonemapping</b> blow out to white - the values clip and " +
            "the detail is simply gone.\n\n" +
            "<b>And the opposite:</b>  post-processing on in the editor but switched off in the build's quality " +
            "tier, so the same scene arrives flat. Colour grading is doing more of the look than people expect, and " +
            "its absence reads as \"washed out\".\n\n" +
            "So for any editor-versus-build report, ask the same two questions: <b>which Volume Profile, and which " +
            "URP Asset, is in play on each side?</b>",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);
    }
}
