using UnityEngine;

/// <summary>Section 3 - what logging costs, and the answer.</summary>
public class Q92CostPanel : LabPanel
{
    public override string TabName { get { return "What logging costs"; } }

    protected override void Build()
    {
        BuildCost();
        BuildAnswer();
    }

    void BuildCost()
    {
        var card = LabUI.Card(Root, "C", "Debug.Log is not free, and a build is where you find out", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Every call builds a string and collects a stack trace. One left in Update can cost frames.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 44);

        LabUI.Label(card, "b",
            "<b>The string is the small half.</b>  Interpolating a message allocates, and that allocation is " +
            "garbage on the next collection - but the stack trace is the expensive part, because collecting it means " +
            "walking the call stack on every single call.\n\n" +
            "<b>Two settings, and one habit:</b>\n\n" +
            "In Player Settings, set <b>Stack Trace</b> to <b>Errors only</b> for the log types you do not need it " +
            "for. That alone removes most of the cost of a log-heavy build.\n\n" +
            "And route your own logging through a helper marked <b>[Conditional(\"UNITY_EDITOR\")]</b> - the " +
            "attribute means the call site is not compiled at all in a release build, so the arguments are never " +
            "even evaluated. That is stronger than an if-statement, which would still build the string.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 56f, 1020, 260);

        var box = LabUI.Round(card, "M", LabTheme.Cyan.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND THE FIRST TAB MEASURES IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "A hundred real Debug.Log calls, timed - and the same hundred strings built and thrown away without " +
            "logging any of them, timed the same way.\n\n" +
            "The difference between those two numbers is what logging costs, on this machine, in the editor.\n\n" +
            "<b>In a build it is different again</b>, and usually worse in the ways that matter - which is the " +
            "reason to make the release build not call it at all rather than to make it cheap.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - tools first, then the method, which is the real content",
                              0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>I use Debug.Log every day, but always with a context object</b>, so I can click the console entry " +
            "and land on the GameObject that logged it.\n\n" +
            "For a bug that only happens sometimes I use a <b>conditional breakpoint</b> - stop only when hp goes " +
            "negative - or <b>Debug.Break</b>, which pauses the editor on that exact frame so I can look through the " +
            "whole scene in the Inspector. For anything spatial, <b>Debug.DrawLine</b>, because AI vision and " +
            "raycasts are understood by looking rather than by reading numbers. Rendering bugs go to the Frame " +
            "Debugger, and slowness to the Profiler with deep profile.\n\n" +
            "<b>But the method matters more than the tools:</b>  reproduce it first, then halve the scene until the " +
            "cause is cornered, change one thing at a time, and after fixing it ask where else the same mistake " +
            "is.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THE QUESTION IS PHRASED \"BEYOND\"", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Everybody knows Debug.Log, so it cannot separate anybody.\n\n" +
            "<b>The bug that Log catches was always going to be easy.</b>  The interviewer is asking what you do " +
            "about the other kind - every fiftieth frame, or only on one device.\n\n" +
            "Which is why the method half of the answer is the half worth spending time on.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
