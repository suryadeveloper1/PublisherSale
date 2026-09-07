using UnityEngine;

/// <summary>Section 2 - the thirty-second test, and the Profiler rows that say the same thing.</summary>
public class Q33TestPanel : LabPanel
{
    public override string TabName { get { return "The 30-second test"; } }

    protected override void Build()
    {
        BuildTest();
        BuildRows();
    }

    void BuildTest()
    {
        var card = LabUI.Card(Root, "T", "Halve the resolution, and measure again", 0, 0, W, 336);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#97A6BE>// either of these will do</color>\n" +
            "Screen.SetResolution(Screen.width / 2, Screen.height / 2, true);\n\n" +
            "<color=#97A6BE>// or, in URP, on the pipeline asset</color>\n" +
            "urpAsset.renderScale = 0.5f;",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 620, 130);

        LabUI.Label(card, "b",
            "Halving the resolution quarters the number of pixels the GPU has to shade, and changes almost nothing " +
            "about what the CPU does. So it is a clean, one-sided experiment.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 142f, 620, 74);

        float cw = (W - 56f - 700f - 24f) / 2f;

        Outcome(card, 700, cw, LabTheme.Amber, "FPS jumps",
                "You are GPU bound.",
                new[] { "Shader complexity", "Overdraw and transparency", "Texture resolution and sampling", "Render scale and post-processing" });

        Outcome(card, 700 + cw + 24f, cw, LabTheme.Blue, "Barely moves",
                "You are CPU bound.",
                new[] { "Scripts, and how many Updates there are", "Physics: bodies, colliders, queries", "Draw call and SetPass count", "GC allocation every frame" });

        LabUI.Label(card, "f",
            "It needs no tool, it works on any device, and it takes about thirty seconds. Saying it out loud in an " +
            "interview lands immediately, because it is the answer of somebody who has actually had to find this out " +
            "on a phone rather than read about it.",
            LabTheme.Body, LabTheme.InkMid).At(28, 268, W - 56, 46);
    }

    void Outcome(Transform card, float x, float cw, Color c, string what, string means, string[] look)
    {
        var box = LabUI.Round(card, "O", c.A(0.10f), LabUI.CardRadius).At(x, LabUI.CardTop, cw, 216);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "w", what, 22, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "m", means, 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 54, cw - 48, 24);
        for (int i = 0; i < look.Length; i++)
        {
            float y = 88f + i * 30f;
            LabUI.Box(box.transform, "d", c).At(24, y + 5, 3, 16);
            LabUI.Label(box.transform, "l", look[i], LabTheme.Small, LabTheme.InkMid).At(38, y, cw - 66, 26);
        }
    }

    void BuildRows()
    {
        var card = LabUI.Card(Root, "R", "And the Profiler rows that mean the same thing", 0, 360, W, 420);

        LabUI.Label(card, "h1", "ROW",     LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 520, 18);
        LabUI.Label(card, "h2", "WHAT IT MEANS", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(568, LabUI.CardTop, W - 624, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.InkDim, "PlayerLoop",
            "The whole CPU frame. Everything else is inside this, so it is where you start and immediately drill into.");
        Row(card, 168, LabTheme.Amber, "Gfx.WaitForPresent",
            "The CPU is waiting for the GPU. This is the direct signal for GPU bound - if this row is fat, stop looking at your scripts.");
        Row(card, 228, LabTheme.Amber, "Semaphore.WaitForSignal",
            "Usually the same thing wearing a different name: the main thread waiting for the render thread.");
        Row(card, 288, LabTheme.Red, "GC.Alloc  (the GC Alloc column)",
            "Bytes allocated in that frame. Sort by this column and the target for a normal gameplay frame is zero.");
        Row(card, 348, LabTheme.Cyan, "Canvas.SendWillRenderCanvases",
            "UI rebuilds. If this is significant, the answer is on the Canvas rebuild question rather than here.");
    }

    void Row(Transform card, float y, Color c, string name, string means)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 40);
        LabUI.Label(card, "n", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 520, 26);
        LabUI.Label(card, "m", means, 16, LabTheme.InkMid).At(568, y, W - 624, 46);
    }
}
