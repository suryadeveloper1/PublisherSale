using UnityEngine;

/// <summary>Section 2 - the process, which is what the question is really about.</summary>
public class Q87ProcessPanel : LabPanel
{
    public override string TabName { get { return "Data first, guesses later"; } }

    protected override void Build()
    {
        BuildSteps();
        BuildSymbols();
    }

    void BuildSteps()
    {
        var card = LabUI.Card(Root, "S", "Five steps, and the first one is not a theory", 0, 0, W, 428);

        LabUI.Label(card, "h1", "STEP", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(74, LabUI.CardTop, 340, 18);
        LabUI.Label(card, "h2", "WHAT TO ACTUALLY DO", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(434, LabUI.CardTop, W - 490, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 110, LabTheme.Red, "1", "Get the log",
            "Android: adb logcat -s Unity:V CRASH:V AndroidRuntime:V. The stack trace at the moment of the crash is in there. On iOS it is the Xcode device console, or the crash report in Organizer.");
        Row(card, 176, LabTheme.Amber, "2", "Send QA a Development Build",
            "Full stack traces, and the Profiler can attach to it. A release build gives you addresses and nothing else.");
        Row(card, 242, LabTheme.Blue, "3", "Read the clue in the report",
            "\"Fifteen minutes\" is a large clue. It is tied to time, not to an action - so something is accumulating rather than something being wrong.");
        Row(card, 308, LabTheme.Green, "4", "Watch memory on the device",
            "Attach the Profiler and play for fifteen minutes. A line that climbs and never comes back down is the answer, and it usually is.");
        Row(card, 374, LabTheme.Violet, "5", "And if it will not reproduce",
            "Add a crash reporter and collect patterns across players: device model, OS version, how long they had played. You cannot debug one report you cannot reproduce; you can debug two hundred.");
    }

    void Row(Transform card, float y, Color c, string n, string name, string body)
    {
        LabUI.Round(card, "n", c.A(0.18f), 12).At(28, y + 4, 30, 30);
        LabUI.Label(card, "i", n, 16, c, TextAnchor.MiddleCenter, FontStyle.Bold).At(28, y + 4, 30, 30);
        LabUI.Label(card, "t", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(74, y, 340, 48);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(434, y, W - 490, 56);
    }

    void BuildSymbols()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "Y", "And a habit that has to start before the crash", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "In a release build a crash stack trace is usually <b>addresses, not function names</b>. Turning them " +
            "back into names needs the symbols produced alongside that exact build - on Android, " +
            "<b>libil2cpp.so.sym</b> and the <b>symbols.zip</b>.\n\n" +
            "<b>So: keep the symbols for every release build.</b>  Not the last one - every one, matched to its " +
            "version number.\n\n" +
            "Without them, live crash reports from players are unreadable, and by the time you discover that, the " +
            "build they came from is three versions old.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "Q", "Five things to ask QA for", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>1.</b>  The exact device model and OS version.\n" +
            "<b>2.</b>  The build number - which means putting it on screen.\n" +
            "<b>3.</b>  What they were doing just before it happened.\n" +
            "<b>4.</b>  A video, if there is any chance of one.\n" +
            "<b>5.</b>  The logcat output, or the crash report file.\n\n" +
            "<b>A good bug report is half the fix.</b>  Writing that list down as a template and giving it to the " +
            "team is a small piece of work that behaves like a senior one - it changes every report that comes in " +
            "afterwards, not just this one.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
