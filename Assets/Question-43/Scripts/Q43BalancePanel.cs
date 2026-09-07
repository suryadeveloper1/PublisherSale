using UnityEngine;

/// <summary>Section 3 - the other half of the answer, which most people leave out.</summary>
public class Q43BalancePanel : LabPanel
{
    public override string TabName { get { return "And do not overdo it"; } }

    protected override void Build()
    {
        BuildWarning();
        BuildRule();
    }

    void BuildWarning()
    {
        var card = LabUI.Card(Root, "W", "The failure mode on the other side", 0, 0, W, 336);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Put everything on an event channel and you get a codebase where <b>nobody can answer \"what calls this " +
            "function?\"</b>",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 820, 70);

        LabUI.Label(card, "b",
            "Find All References returns nothing, because nothing references it. The connection lives in an asset, " +
            "in the Inspector, invisible to every tool a programmer has.\n\n" +
            "On a small project that is fine. On a two-year project with sixty channels it is genuinely worse than " +
            "the coupling it replaced - because the coupling is still there, it has just become undiscoverable.\n\n" +
            "This is why the balanced answer scores better than the enthusiastic one. Anybody can say \"use events\". " +
            "Saying where you stop is the part that sounds like experience.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 78f, 820, 170);

        var box = LabUI.Round(card, "T", LabTheme.Cyan.A(0.10f), LabUI.CardRadius).At(880, LabUI.CardTop, W - 908, 214);
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, W - 908, 3);
        LabUI.Label(box.transform, "k", "IF YOU DO GO WIDE ON CHANNELS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 956, 18);
        LabUI.Label(box.transform, "b",
            "Keep them in one folder with a naming convention, so the set is at least enumerable.\n\n" +
            "Add a debug listener that logs every raise with a timestamp - it costs an afternoon and it is the only " +
            "way anybody will ever trace a flow.\n\n" +
            "And write down, somewhere findable, which systems listen to what.",
            LabTheme.Body, LabTheme.InkMid).At(24, 50, W - 956, 150);
    }

    void BuildRule()
    {
        var card = LabUI.Card(Root, "R", "The line to draw", 0, 360, W, 420);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 244);
        LabUI.Box(a.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Between systems  ->  an event", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Gameplay telling UI. Gameplay telling audio. Anything telling analytics.\n\n" +
            "These are separate concerns owned by separate people, they change at different rates, and the list of " +
            "who cares genuinely grows over time.\n\n" +
            "<b>Test:</b> could this reaction plausibly be removed from the game without the sender caring? Then it " +
            "belongs on an event.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        var b = LabUI.Round(card, "B", LabTheme.Blue.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 244);
        LabUI.Box(b.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Inside one system  ->  just call it", 21, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "A weapon telling its own magazine. A state machine telling its own animator. An inventory telling its " +
            "own slots.\n\n" +
            "These already know about each other, and always will. An event between them adds indirection and buys " +
            "nothing at all.\n\n" +
            "<b>Test:</b> if the answer to \"who listens\" is \"one specific thing, forever\", it is a method call.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        LabUI.Label(card, "f",
            "<b>The sentence worth having ready:</b>  \"I use an event channel where two separate systems meet, and " +
            "a direct method call inside a system - because otherwise tracing the flow later becomes very hard.\"  " +
            "It shows the judgement rather than the pattern, and judgement is what is actually being tested.",
            LabTheme.Body, LabTheme.InkMid).At(28, 330, W - 56, 66);
    }
}
