using UnityEngine;

/// <summary>Section 3 - the five steps, and why the Editor's numbers are not the ones to trust.</summary>
public class Q33MethodPanel : LabPanel
{
    public override string TabName { get { return "How to measure"; } }

    protected override void Build()
    {
        BuildSteps();
        BuildEditor();
    }

    void BuildSteps()
    {
        var card = LabUI.Card(Root, "S", "Five steps, and step five is the one people skip", 0, 0, W, 452);

        Step(card, LabUI.CardTop, LabTheme.Green, "1", "Set the target, in milliseconds",
             "60 FPS is 16.6 ms. 30 FPS is 33 ms.",
             "Always talk in ms, never in FPS. FPS is non-linear, so \"we lost 10 FPS\" means nothing: 60 to 50 costs " +
             "3 ms and 30 to 20 costs 17 ms. Milliseconds add up and can be budgeted. FPS cannot.");

        Step(card, LabUI.CardTop + 86f, LabTheme.Blue, "2", "Development build, on the device",
             "Autoconnect Profiler, and attach to the real phone.",
             "Not the Editor, and not your desktop. The device is the only machine whose answer counts, and it is " +
             "usually a different answer.");

        Step(card, LabUI.CardTop + 172f, LabTheme.Amber, "3", "CPU or GPU first",
             "The resolution test, or Gfx.WaitForPresent.",
             "Before anything else. Half of all optimisation effort goes into the side that was already waiting, and " +
             "buys nothing at all.");

        Step(card, LabUI.CardTop + 258f, LabTheme.Violet, "4", "Sort by time, read the top three",
             "Hierarchy view, sorted by Time ms.",
             "Only the top three. Everything below them is noise, and looking at it is how an afternoon disappears " +
             "without a single millisecond being saved.");

        Step(card, LabUI.CardTop + 344f, LabTheme.Red, "5", "Change one thing, then measure again",
             "One change. Then re-measure.",
             "Change five things at once and you cannot tell which helped - and there is usually one among them that " +
             "made things worse and is being hidden by the others.");
    }

    void Step(Transform card, float y, Color c, string num, string name, string what, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 62);
        LabUI.Label(card, "n", num, 24, c.A(0.5f), TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 32, 30);
        LabUI.Label(card, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(82, y, 420, 26);
        LabUI.Label(card, "w", what, LabTheme.Small, LabTheme.Ink).At(82, y + 28, 420, 40);
        LabUI.Label(card, "y", why, 16, LabTheme.InkMid).At(534, y, W - 590, 68);
    }

    void BuildEditor()
    {
        var card = LabUI.Card(Root, "E", "Two things worth saying out loud", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 190);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "The Editor's numbers are not the game's", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Profiling in the Editor measures the Editor too - the scene view, the inspector, gizmos, the whole thing. " +
            "The numbers come out two or three times wrong, and not uniformly, so the ordering can be wrong as well.\n\n" +
            "<b>\"I profiled it on the device\"</b> is one sentence, and it puts you ahead of most candidates.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 122);

        var b = LabUI.Round(card, "B", LabTheme.Cyan.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 190);
        LabUI.Box(b.transform, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Name your own blocks", 21, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "code",
            "using (new ProfilerMarker(\"AI.PathFind\").Auto())\n" +
            "{\n" +
            "    // your system here\n" +
            "}",
            16, LabTheme.InkMid).At(24, 58, cw - 48, 80);
        LabUI.Label(b.transform, "b2",
            "\"AI.PathFind\" now appears as its own row in the Profiler. On a large project this saves hours, and " +
            "naming it says you have profiled something real.",
            LabTheme.Small, LabTheme.InkMid).At(24, 140, cw - 48, 44);

        LabUI.Label(card, "f",
            "Neither of these is a technique. They are both signals - and this question is largely about whether you " +
            "measure before you change things.",
            LabTheme.Body, LabTheme.InkMid).At(28, 268, W - 56, 40);
    }
}
