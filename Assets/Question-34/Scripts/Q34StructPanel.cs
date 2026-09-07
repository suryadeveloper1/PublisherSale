using UnityEngine;

/// <summary>Section 3 - where garbage comes from at all, and the setting that spreads the pain.</summary>
public class Q34StructPanel : LabPanel
{
    public override string TabName { get { return "Structs, boxing, and the setting"; } }

    protected override void Build()
    {
        BuildStructs();
        BuildIncremental();
        BuildTask();
    }

    void BuildStructs()
    {
        var card = LabUI.Card(Root, "S", "Where garbage comes from in the first place", 0, 0, W, 300);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "class  ->  the heap", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Every instance of a class lives on the managed heap, and the collector is responsible for it.\n\n" +
            "That is fine for things with a lifetime. It is not fine for something you create and discard sixty " +
            "times a second.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 130);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "struct  ->  not the collector's problem", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "Vector3, int, RaycastHit and friends live on the stack, or inline inside whatever contains them.\n\n" +
            "So a small type that only holds a little data is a reasonable thing to make a struct - the collector " +
            "never has to think about it.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 130);

        LabUI.Label(card, "f",
            "<b>And then the trap.</b>  Put a struct into an <b>object</b>, or into an interface, and it is copied " +
            "onto the heap to get there. That is boxing, and it turns the cheap thing back into garbage.",
            LabTheme.Body, LabTheme.InkMid).At(28, 252, W - 56, 44);
    }

    void BuildIncremental()
    {
        var card = LabUI.Card(Root, "I", "One setting that helps immediately, and is not the fix", 0, 324, W, 300);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "n", "Project Settings  >  Player  >  Use Incremental GC", 24, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 820, 34);

        LabUI.Label(card, "b",
            "The collector splits its work across several frames instead of doing it all at once. One 40 ms stall " +
            "becomes a handful of 1 to 2 ms slices, which is the difference between a visible hitch and something " +
            "nobody notices.\n\n" +
            "<b>It does not reduce allocation at all.</b>  It spreads the pain rather than removing it - so it is " +
            "worth turning on and it is never the answer to the question. Saying both halves of that is what makes " +
            "it a good thing to mention.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 44f, 820, 160);

        float bw = (W - 56f - 880f - 12f) / 2f;
        Bar(card, 880, bw, LabTheme.Red, "Without", new[] { 2f, 2f, 2f, 2f, 40f, 2f, 2f, 2f });
        Bar(card, 880 + bw + 12f, bw, LabTheme.Green, "With", new[] { 4f, 5f, 6f, 5f, 6f, 5f, 5f, 4f });

        LabUI.Label(card, "f",
            "Same total work, redistributed. The frame that used to stall no longer does; every frame is a little " +
            "fatter instead.",
            LabTheme.Small, LabTheme.InkDim).At(880, 244, W - 936, 40);
    }

    void Bar(Transform card, float x, float w, Color c, string label, float[] ms)
    {
        LabUI.Label(card, "k", label, LabTheme.Caption, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, LabUI.CardTop, w, 18);
        float bw = (w - (ms.Length - 1) * 4f) / ms.Length;
        for (int i = 0; i < ms.Length; i++)
        {
            float h = Mathf.Clamp(ms[i] / 40f * 140f, 4f, 140f);
            LabUI.Box(card, "b", c.A(0.8f)).At(x + i * (bw + 4f), LabUI.CardTop + 24f + (140f - h), bw, h);
        }
        LabUI.Box(card, "base", LabTheme.Line).At(x, LabUI.CardTop + 166f, w, 1);
    }

    void BuildTask()
    {
        var card = LabUI.Card(Root, "T", "Six minutes, and you will see the sawtooth", 0, 648, W, 132);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);
        LabUI.Label(card, "b",
            "Put one line in an Update: <b>someText.text = \"F: \" + Time.frameCount;</b>  Open the Profiler and " +
            "watch the GC Alloc column - a few bytes every frame, and after a while a GC.Collect spike. The memory " +
            "graph draws a sawtooth.\n\n" +
            "Now change it to <b>SetText</b> and read the same column: 0 B, and the sawtooth becomes a flat line.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, W - 56, 74);
    }
}
