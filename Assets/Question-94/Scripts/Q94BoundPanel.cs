using UnityEngine;

/// <summary>Section 2 - which side you are on, and what to do on each.</summary>
public class Q94BoundPanel : LabPanel
{
    public override string TabName { get { return "CPU or GPU"; } }

    protected override void Build()
    {
        BuildTest();
        BuildLists();
    }

    void BuildTest()
    {
        var card = LabUI.Card(Root, "T", "Five minutes, no Profiler, and it decides the whole day", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Run it on the device and halve the resolution - URP Render Scale to 0.5.",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 44);

        float cw = 490f;

        var a = LabUI.Round(card, "A", LabTheme.Violet.A(0.10f), LabUI.CardRadius)
            .At(28, LabUI.CardTop + 60f, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "The frame rate jumps", 21, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(a.transform, "b",
            "You are <b>GPU bound</b>. The work is per pixel, so fewer pixels is immediately fewer milliseconds.\n\n" +
            "Everything on the left-hand list below is now the right day's work.",
            LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 120);

        var b = LabUI.Round(card, "B", LabTheme.Blue.A(0.10f), LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop + 60f, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "It barely moves", 21, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(b.transform, "b",
            "You are <b>CPU bound</b>. The pixels were never the problem, and no amount of rendering settings will " +
            "help.\n\n" +
            "The right-hand list is the day, and the Profiler tells you which item.",
            LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 120);

        LabUI.Label(card, "n",
            "<b>One test, five minutes, and it does not need the Profiler open.</b>  It will not tell you which " +
            "function is slow - that is what the first hour is for - but it tells you which half of the problem " +
            "space to spend the day in, which is the more expensive thing to get wrong.\n\n" +
            "<b>And measure on the device, never in the editor.</b>  The editor has its own overheads: something " +
            "that reads as 3 ms there can be 0.3 on a phone, or the other way round, and both mistakes send you " +
            "somewhere useless.",
            LabTheme.Body, LabTheme.InkMid).At(28 + (cw + 24f) * 2f, LabUI.CardTop + 60f, W - 56 - (cw + 24f) * 2f, 220);

        LabUI.Label(card, "f",
            "<b>The other trap is blaming whatever is most visible.</b>  \"The particles look heavy\" - and the " +
            "Profiler says the real cost was a UI Canvas rebuilding every frame. Nobody has ever guessed this " +
            "correctly often enough to skip the measuring.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 276f, 1020, 90);
    }

    void BuildLists()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "G", "GPU bound - the list, in order", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Render Scale to 0.8.</b>  One field, about thirty-six per cent less work, and hard to see on a phone " +
            "screen.\n\n" +
            "<b>Shadow distance halved, cascades to one.</b>  Shadows are their own render pass.\n\n" +
            "<b>Bloom, depth of field and SSAO off; keep tonemapping.</b>  Most of the look for almost none of the " +
            "cost.\n\n" +
            "<b>Reduce transparent and particle screen area.</b>  Smaller particles beat fewer particles.\n\n" +
            "<b>Texture max size down, mipmaps on.</b>  Memory and bandwidth together.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "C", "CPU bound - the list, in order", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>Get GetComponent and Find out of Update.</b>  Cache them in Awake.\n\n" +
            "<b>Drive gameplay-frame allocations to zero.</b>  No new, no string building, no LINQ in the hot path.\n\n" +
            "<b>Time-slice the AI.</b>  Not every enemy has to think every frame.\n\n" +
            "<b>Pool instead of Instantiate and Destroy.</b>\n\n" +
            "<b>Physics: fixed timestep, the layer collision matrix, and the collider count.</b>  Often a large win " +
            "for a small change.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
