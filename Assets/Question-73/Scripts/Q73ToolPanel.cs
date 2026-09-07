using UnityEngine;

/// <summary>Section 3 - the tools that answer it in ten seconds, and how to say it.</summary>
public class Q73ToolPanel : LabPanel
{
    public override string TabName { get { return "The ten-second tools"; } }

    protected override void Build()
    {
        BuildTools();
        BuildAnswer();
    }

    void BuildTools()
    {
        var card = LabUI.Card(Root, "T", "The dropdown most people never open", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Scene view, top left, the <b>Draw Mode</b> dropdown. It answers several of these questions faster than " +
            "any amount of reasoning.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 66);

        float cw = 330f;
        Tool(card, 28, cw, LabTheme.Green, "Baked Lightmap",
             "Objects show a checker pattern where a lightmap is applied. No checker means no lightmap on that " +
             "object - which usually means Static was never ticked.");
        Tool(card, 28 + cw + 16f, cw, LabTheme.Amber, "Overdraw",
             "Every draw is additive, so the more times a pixel is written the whiter it gets. The particle and " +
             "transparency answer, in one look.");
        Tool(card, 28 + (cw + 16f) * 2f, cw, LabTheme.Violet, "Global Illumination",
             "Shows what the bake actually produced - direct, indirect, and the parts that never got any.");

        LabUI.Label(card, "b",
            "<b>Naming this dropdown in an interview does a surprising amount of work.</b>  It is not something you " +
            "read about; it is something you end up in when a build looks wrong and you have run out of guesses.\n\n" +
            "The other half is the <b>Frame Debugger</b>: step through the draws and read what actually ran. Between " +
            "the two, most \"it looks wrong\" reports resolve in a couple of minutes rather than an afternoon.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 250f, 1020, 120);

        var box = LabUI.Round(card, "E", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "FIVE MINUTES, AND YOU NEVER FORGET IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Make a small baked scene and build it without generating lighting first. The build is flat.\n\n" +
            "Now press <b>Generate Lighting</b>, wait for it, and build again. It is correct.\n\n" +
            "One experiment, and this question is answered for life - because you will have seen the exact " +
            "difference between what the editor is showing you and what the build actually contains.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void Tool(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop + 78f, cw, 160);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 60, cw - 44, 90);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "And the answer, which is really about the order", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"I work top down. First I check that lighting was actually generated and that this scene carries it, " +
            "because editor-only lighting is the most common cause by a distance - it looks right in the editor and " +
            "the build gets nothing.\n\n" +
            "Then settings: quality level, because the editor usually runs on the top one and a build defaults to " +
            "the middle, and each level can carry a different URP Asset. Then the environment lighting source, and " +
            "colour space - dropping from Linear to Gamma washes out the whole scene.\n\n" +
            "If it is still not found, the Frame Debugger, to see whether a material has fallen back to a shader I " +
            "did not write. And the Scene view's <b>Draw Mode, set to Baked Lightmap</b>, often answers it in ten " +
            "seconds before any of that.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 230);

        var box = LabUI.Round(card, "W", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 230);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Blue).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THIS QUESTION IS ASKED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Most lighting questions are theory. This one is not.\n\n" +
            "It is asked because the answer cannot be recited - the order comes from having shipped a build that " +
            "looked wrong and having worked out why.\n\n" +
            "Which is also why an ordered list beats a longer unordered one here.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 166);
    }
}
