using UnityEngine;

/// <summary>Section 3 - reading the clue, and the answer.</summary>
public class Q97AnswerPanel : LabPanel
{
    public override string TabName { get { return "The clue, and the answer"; } }

    protected override void Build()
    {
        BuildClue();
        BuildAnswer();
    }

    void BuildClue()
    {
        var card = LabUI.Card(Root, "C", "The largest clue is inside the question", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "\"Your car is perfectly smooth.\"",
            32, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 50);

        LabUI.Label(card, "b",
            "<b>That single sentence removes most of the search space before you have looked at anything.</b>\n\n" +
            "The movement code is fine. The physics is fine. The frame rate is fine. Whatever is wrong is in how " +
            "state received from the network is being shown - and that is a much smaller problem than \"the game " +
            "is jerky\".\n\n" +
            "<b>Two symptoms, two separate faults.</b>  Jerky is a smoothing problem; jumping backwards is an " +
            "ordering problem. Fixing one does nothing for the other, and saying so early tells the interviewer you " +
            "are reading the report rather than pattern-matching on the word \"lag\".",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 62f, 1020, 250);

        var box = LabUI.Round(card, "N", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND THE ORDER TO CHECK IN", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "<b>Is there interpolation at all?</b>  If the position is set on arrival, that is the whole stutter and " +
            "nothing else needs investigating yet.\n\n" +
            "<b>Is there a tick number on the state?</b>  If not, that is the backwards jump.\n\n" +
            "<b>Is the remote car's Rigidbody kinematic?</b>  If not, two things are moving one transform - the " +
            "same fault as the NavMeshAgent question, wearing different clothes.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer, starting from the clue rather than from a list", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>The biggest clue is that my own car is smooth and everybody else's is not</b> - so the movement " +
            "and the physics are fine, and the problem is in displaying network state.\n\n" +
            "First I would check whether the remote cars are interpolated at all. If the position is set the moment " +
            "a packet arrives, then at twenty packets a second it will look like twenty frames a second. The right " +
            "shape is snapshots into a buffer and the renderer reading a moment deliberately in the past.\n\n" +
            "<b>Jumping backwards almost always means out-of-order packets</b> - so I send a tick number with every " +
            "state and drop anything older than the last one applied. I would also check the remote car's Rigidbody " +
            "is kinematic, or network position and physics will fight over the transform. And I would test with a " +
            "<b>network simulator at 150 ms and five per cent loss</b>, because on localhost this bug does not " +
            "exist.\"",
            18, LabTheme.Green).At(28, LabUI.CardTop, 1100, 260);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THIS ONE IS A GOOD QUESTION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "It is the interpolation question from earlier, asked as a bug report instead of as theory.\n\n" +
            "<b>Knowing the theory and recognising it in a complaint are different skills</b>, and only the second " +
            "one is useful on a Tuesday.\n\n" +
            "Which is why the answer should start by reading the report, not by explaining snapshot interpolation.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
