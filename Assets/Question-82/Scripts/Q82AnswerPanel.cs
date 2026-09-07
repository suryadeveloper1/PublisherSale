using UnityEngine;

/// <summary>Section 3 - the framing, and the answer.</summary>
public class Q82AnswerPanel : LabPanel
{
    public override string TabName { get { return "The question behind it"; } }

    protected override void Build()
    {
        BuildFrame();
        BuildAnswer();
    }

    void BuildFrame()
    {
        var card = LabUI.Card(Root, "F", "The answer is one question, asked before any code", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "\"Does every enemy actually need to think every frame?\"  The answer is almost always no.",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 80);

        LabUI.Label(card, "b",
            "The player cannot perceive two hundred decisions in a sixtieth of a second. What they perceive is that " +
            "everything is moving and reacting - and that survives an enemy deciding a third of a second later than " +
            "it could have.\n\n" +
            "<b>So the work is not made cheaper. It is spread.</b>  Nine milliseconds of thinking becomes about one, " +
            "and nothing about the AI itself changed - which is exactly what the question asks for, since it says " +
            "you cannot make the AI cheaper.\n\n" +
            "<b>That reframing is the answer.</b>  Reaching straight for jobs or Burst is answering a different " +
            "question, and it is a great deal more work for a smaller result.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 92f, 1020, 230);

        var box = LabUI.Round(card, "N", LabTheme.Cyan.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND IT COMPOSES WITH EVERYTHING ELSE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Slicing sits on top of the vision-check ordering from Q81, the throttled SetDestination from Q79, and " +
            "the update manager from Q37.\n\n" +
            "None of them is clever on its own. Together they are the difference between two hundred enemies being " +
            "impossible and being ordinary.\n\n" +
            "<b>Which is worth saying:</b>  performance work is rarely one large idea. It is four small ones that " +
            "each cost an afternoon.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer, with the delta-time detail at the end", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>First I would ask whether every enemy needs to think every frame</b>, and the answer is nearly " +
            "always no. So I remove the per-enemy Update and add a manager that walks the list with a cursor, " +
            "processing a share of it each frame. That takes nine milliseconds down to about one, and the AI itself " +
            "is unchanged.\n\n" +
            "On top of that I use <b>level of detail for AI</b> - enemies near the player think every frame, distant " +
            "ones every thirtieth. And an important detail: <b>I only slice the thinking, not the movement or the " +
            "animation</b>, which have to stay smooth every frame.\n\n" +
            "The thing to be careful about is <b>delta time</b> - for a function that runs every tenth frame, ten " +
            "frames have passed, so cooldowns and timers go wrong unless you track the elapsed time yourself or " +
            "pass the scaled delta in.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 240);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 240);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE ONE-LINE VERSION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "<b>Thinking may be late. Appearing may not.</b>\n\n" +
            "Everything on this page follows from that sentence - what to slice, what to leave alone, and why " +
            "level of detail for AI works at all.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 176);
    }
}
