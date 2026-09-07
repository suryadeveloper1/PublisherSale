using UnityEngine;

/// <summary>Section 2 - the comparison, and the three-line decision.</summary>
public class Q40ChoosePanel : LabPanel
{
    public override string TabName { get { return "Which one, when"; } }

    protected override void Build()
    {
        BuildTable();
        BuildDecision();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "The same job, three different places to put the wiring", 0, 0, W, 372);

        LabUI.Label(card, "h1", "MECHANISM",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "WIRED WHERE",     LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(348,  LabUI.CardTop, 320, 18);
        LabUI.Label(card, "h3", "WHAT IT BUYS",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(688,  LabUI.CardTop, 520, 18);
        LabUI.Label(card, "h4", "WHAT IT COSTS",   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1228, LabUI.CardTop, W - 1284, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Blue, "C# event",
            "In code, with += and -=",
            "Fastest and type-safe. Refactoring tools follow it, and the compiler catches a wrong signature.",
            "A designer cannot touch it, and forgetting to unsubscribe leaks.");

        Row(card, 200, LabTheme.Amber, "UnityEvent",
            "In the Inspector, by dragging",
            "A designer can wire and rewire it with no programmer involved. Perfect for buttons.",
            "Slower - it resolves through reflection - and renaming the method breaks it silently.");

        Row(card, 292, LabTheme.Violet, "SO event channel",
            "Through a shared asset",
            "Neither side holds a reference to the other, and it works across scenes that never coexist.",
            "The most setup, and on a large project the flow becomes hard to trace.");
    }

    void Row(Transform card, float y, Color c, string name, string where, string buys, string costs)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 68);
        LabUI.Label(card, "n", name,  19, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 300, 26);
        LabUI.Label(card, "w", where, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(348,  y, 320, 72);
        LabUI.Label(card, "b", buys,  16, LabTheme.InkMid, TextAnchor.UpperLeft).At(688,  y, 520, 72);
        LabUI.Label(card, "c", costs, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1228, y, W - 1284, 72);
    }

    void BuildDecision()
    {
        var card = LabUI.Card(Root, "D", "The decision, in three lines", 0, 396, W, 384);

        float cw = (W - 56f - 24f) / 3f;

        Pick(card, 28, cw, LabTheme.Amber, "UnityEvent",
             "UI buttons, and anything a designer should be able to rewire.",
             "The Inspector is the point. If a designer will ever want to change what a button does without asking " +
             "you, this is the only one of the three that lets them.");

        Pick(card, 28 + cw + 12f, cw, LabTheme.Blue, "C# event",
             "Inside one system, or anywhere the rate matters.",
             "Code talking to code. Type-safe, fast, and the compiler tells you when a signature changes - which " +
             "neither of the other two will.");

        Pick(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "SO event channel",
             "Between systems that must not know each other exists.",
             "Especially across scenes. Both sides drag the same asset, and neither script ever mentions the other " +
             "- not even in a comment.");

        LabUI.Label(card, "f",
            "<b>And one small thing worth knowing.</b>  Use the <b>event</b> keyword, not a plain public Action " +
            "field. A field can be set to null or invoked from outside the class by anybody; <b>event</b> restricts " +
            "the outside world to += and -=. One word, and it makes the contract real.",
            LabTheme.Body, LabTheme.InkMid).At(28, 322, W - 56, 46);
    }

    void Pick(Transform card, float x, float cw, Color c, string name, string when, string why)
    {
        var box = LabUI.Round(card, "P", c.A(0.10f), LabUI.CardRadius).At(x, LabUI.CardTop, cw, 234);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 22, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(box.transform, "w", when, 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 58, cw - 48, 62);
        LabUI.Label(box.transform, "y", why, LabTheme.Body, LabTheme.InkMid).At(24, 128, cw - 48, 96);
    }
}
