using UnityEngine;

/// <summary>Section 3 - why Exit is the real win, and where a state machine stops being enough.</summary>
public class Q41BeyondPanel : LabPanel
{
    public override string TabName { get { return "Exit, and what comes next"; } }

    protected override void Build()
    {
        BuildExit();
        BuildBeyond();
    }

    void BuildExit()
    {
        var card = LabUI.Card(Root, "E", "The part that is worth saying first", 0, 0, W, 336);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Most people say a state machine is tidier. The real win is <b>Exit</b>.",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 820, 40);

        LabUI.Label(card, "b",
            "The single most common bug in if-else AI is not a wrong decision. It is <b>forgetting to undo something " +
            "when the situation changes</b> - the run animation left on, the speed left at four, a trail effect " +
            "still playing, a collider left enabled.\n\n" +
            "Those are all cleanup, and cleanup is the thing people forget, because the code that turns something on " +
            "is nowhere near the code that stops needing it.\n\n" +
            "Enter and Exit put them next to each other. Not as a convention you have to remember - as the shape of " +
            "the interface. If a state turns something on in Enter, the place to turn it off is the method directly " +
            "below it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 48f, 820, 190);

        var box = LabUI.Round(card, "X", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(880, LabUI.CardTop, W - 908, 214);
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, W - 908, 3);
        LabUI.Label(box.transform, "k", "THE SENTENCE TO USE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 956, 18);
        LabUI.Label(box.transform, "q",
            "\"The biggest benefit is Exit, because the bugs I used to get were always about forgetting to undo " +
            "something - an animation bool left on, or a speed not reset. With Enter and Exit that class of bug " +
            "disappears structurally rather than by being careful.\"",
            19, LabTheme.Green).At(24, 50, W - 956, 150);
    }

    void BuildBeyond()
    {
        var card = LabUI.Card(Root, "B", "And where a state machine stops being enough", 0, 360, W, 420);

        float cw = (W - 56f - 24f) / 3f;

        Step(card, 28, cw, LabTheme.Green, "Finite state machine",
             "One state at a time, explicit transitions.",
             "Right up to roughly a dozen states. Beyond that the transition count grows faster than the states do " +
             "and the graph turns into a hairball.",
             "Patrol, Chase, Attack, Flee, Dead.");

        Step(card, 28 + cw + 12f, cw, LabTheme.Blue, "Behaviour tree",
             "A tree of conditions and actions, re-evaluated from the root.",
             "Composable, and easy for a designer to read and edit. Adding a behaviour is adding a branch rather " +
             "than rewiring every transition.",
             "Most modern shooter and stealth AI.");

        Step(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "Utility AI",
             "Every action scores itself; the highest score wins.",
             "No transitions at all - behaviour emerges from the scoring. Excellent for simulation and strategy, and " +
             "much harder to debug when it does something odd.",
             "The Sims, city builders, squad tactics.");

        LabUI.Label(card, "f",
            "Knowing when to move up this list is worth more than knowing all three, so the honest answer is: start " +
            "with a state machine, and move to a behaviour tree when adding a behaviour starts meaning editing five " +
            "other files.",
            LabTheme.Body, LabTheme.InkMid).At(28, 348, W - 56, 46);
    }

    void Step(Transform card, float x, float cw, Color c, string name, string what, string when, string eg)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 250);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink).At(24, 56, cw - 48, 46);
        LabUI.Label(box.transform, "y", when, LabTheme.Small, LabTheme.InkMid).At(24, 108, cw - 48, 96);
        LabUI.Hairline(box.transform, 24, 210, cw - 48);
        LabUI.Label(box.transform, "e", eg, LabTheme.Caption, LabTheme.InkDim).At(24, 218, cw - 48, 26);
    }
}
