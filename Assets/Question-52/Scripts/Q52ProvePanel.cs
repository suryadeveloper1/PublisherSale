using UnityEngine;

/// <summary>Section 2 - proving it is the collector, and separating two different problems.</summary>
public class Q52ProvePanel : LabPanel
{
    public override string TabName { get { return "Prove it, then fix it"; } }

    protected override void Build()
    {
        BuildTools();
        BuildTwo();
    }

    void BuildTools()
    {
        var card = LabUI.Card(Root, "T", "Do not guess. The first job is a measurement.", 0, 0, W, 396);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "The commonest mistake on this question is saying \"probably GC\" and moving on. The answer that scores " +
            "is <b>how you would prove it</b>.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 860, 70);

        LabUI.Label(card, "h1", "WHERE",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop + 84f, 400, 18);
        LabUI.Label(card, "h2", "WHAT TO LOOK AT", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(448, LabUI.CardTop + 84f, 460, 18);
        LabUI.Label(card, "h3", "WHAT IT TELLS YOU", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(928, LabUI.CardTop + 84f, W - 984, 18);
        LabUI.Hairline(card, 28, LabUI.CardTop + 108f, W - 56);

        Row(card, LabUI.CardTop + 122f, LabTheme.Green, "Profiler, CPU",
            "Click the spike frame. Is GC.Collect in it?",
            "Whether this spike is the collector at all. First evidence, and often the last you need.");
        Row(card, LabUI.CardTop + 182f, LabTheme.Blue, "Profiler, Memory",
            "Is the GC Used line climbing steadily?",
            "Whether garbage is made every frame, or only occasionally.");
        Row(card, LabUI.CardTop + 242f, LabTheme.Amber, "Hierarchy view",
            "Sort by the GC Alloc column.",
            "Which function is allocating - by name. This is the one that finds the line.");

        LabUI.Label(card, "f",
            "Sorting by GC Alloc is the step that turns a vague complaint into a specific line of code, and it takes " +
            "about fifteen seconds.",
            LabTheme.Body, LabTheme.InkMid).At(28, 340, W - 56, 44);
    }

    void Row(Transform card, float y, Color c, string where, string what, string tells)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 40);
        LabUI.Label(card, "w", where, 18, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 400, 26);
        LabUI.Label(card, "a", what,  16, LabTheme.Ink,    TextAnchor.UpperLeft).At(448, y, 460, 46);
        LabUI.Label(card, "t", tells, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(928, y, W - 984, 46);
    }

    void BuildTwo()
    {
        var card = LabUI.Card(Root, "W", "And these are two different problems - do not merge them", 0, 420, W, 360);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "A GC spike", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "A little garbage every frame, the heap fills, and the collector eats one frame.\n\n" +
            "<b>Symptom:</b> a steady frame rate with a hitch every few seconds.\n\n" +
            "<b>Fix:</b> remove the allocation. Incremental GC softens it in the meantime.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 130);

        var b = LabUI.Round(card, "B", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "A memory leak", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "Old objects are still referenced by a list, a static field or an event, so they are never freed.\n\n" +
            "<b>Symptom:</b> memory climbs and never comes back down, even at the menu.\n\n" +
            "<b>Fix:</b> break the reference. Nothing about the collector will help.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 130);

        LabUI.Label(card, "f",
            "<b>The first costs frame rate. The second crashes the app.</b>  And the test that separates them takes " +
            "a minute: play, return to the menu, and look at the memory. If it did not come back down, it is not a " +
            "spike problem - it is a leak, and the fix is somewhere else entirely.",
            LabTheme.Body, LabTheme.InkMid).At(28, 288, W - 56, 62);
    }
}
