using UnityEngine;

/// <summary>Section 3 - why physics is not deterministic, and the two honest ways round it.</summary>
public class Q56PhysicsPanel : LabPanel
{
    public override string TabName { get { return "Why physics is not"; } }

    protected override void Build()
    {
        BuildReasons();
        BuildRoutes();
    }

    void BuildReasons()
    {
        var card = LabUI.Card(Root, "R", "Three reasons, and none of them can be switched off", 0, 0, W, 372);

        float cw = (W - 56f - 24f) / 3f;

        Reason(card, 28, cw, LabTheme.Red, "Floating point",
               "a + b + c",
               "The last bit of a float sum can differ between CPUs, and between compilers on the same CPU. In " +
               "physics that difference does not stay small - each step feeds the next, so it grows until two runs " +
               "visibly diverge.");

        Reason(card, 28 + cw + 12f, cw, LabTheme.Amber, "Frame rate",
               "FixedUpdate runs 0, 1 or 3 times",
               "The step is fixed but the number of steps in a frame is not - so the order things happen in, " +
               "relative to Update, changes with the machine and with whatever else it is doing.");

        Reason(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "Threading",
               "the solver is parallel",
               "Physics work is spread across threads, and their completion order is not guaranteed to be the same " +
               "twice. Small differences in the order of accumulation are enough.");

        LabUI.Label(card, "f",
            "So \"can I make Unity physics deterministic?\" has an honest answer: <b>not reliably, and not across " +
            "machines.</b>  Deterministic physics is possible - it is what lockstep RTS games do - but it needs a " +
            "simulation built for it, usually with fixed-point arithmetic.",
            LabTheme.Body, LabTheme.InkMid).At(28, 306, W - 56, 56);
    }

    void Reason(Transform card, float x, float cw, Color c, string name, string sub, string body)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 214);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 28);
        LabUI.Label(box.transform, "s", sub, LabTheme.Small, LabTheme.Ink).At(22, 54, cw - 44, 24);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 86, cw - 44, 116);
    }

    void BuildRoutes()
    {
        var card = LabUI.Card(Root, "T", "So how do replays and multiplayer actually get built?", 0, 396, W, 384);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 244);
        LabUI.Box(a.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "1.  Record state, not input", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Every few frames, save everybody's position and rotation. On replay, play those back rather than " +
            "re-simulating.\n\n" +
            "<b>Works, always.</b>  It cannot diverge, because nothing is being recomputed.\n\n" +
            "<b>The cost:</b> the file is much larger, and you can only replay what you recorded - no changing the " +
            "camera angle afterwards.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        var b = LabUI.Round(card, "B", LabTheme.Blue.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 244);
        LabUI.Box(b.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "2.  Do not let physics decide anything", 21, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "Make the gameplay decisions with your own simple maths - fixed-point if it has to cross machines - " +
            "and use Rigidbody only for how it looks.\n\n" +
            "<b>Works, and is small.</b>  Input alone replays the whole match.\n\n" +
            "<b>The cost:</b> you are writing your own movement and collision. Which is exactly why competitive " +
            "games so often do.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        LabUI.Label(card, "f",
            "<b>Being able to say that Unity physics is not deterministic, and why, is the answer.</b>  Following it " +
            "with which of these two you would pick and what it costs is what makes it a senior one - because the " +
            "question is really about whether you know the limits of the tools you use.",
            LabTheme.Body, LabTheme.InkMid).At(28, 322, W - 56, 56);
    }
}
