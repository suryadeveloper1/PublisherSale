using UnityEngine;

/// <summary>Section 2 - what not to ask yet, and how to close.</summary>
public class Q100NotPanel : LabPanel
{
    public override string TabName { get { return "Not yet, and how to close"; } }

    protected override void Build()
    {
        BuildNot();
        BuildClose();
    }

    void BuildNot()
    {
        var card = LabUI.Card(Root, "N", "Four questions to save for later - not to skip", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "h1", "NOT NOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 420, 18);
        LabUI.Label(card, "h2", "WHEN INSTEAD", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(468, LabUI.CardTop, W - 524, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Red, "\"What does the salary look like?\"",
            "With HR or the recruiter, not in a technical round. You do need the answer - this is only about which conversation it belongs to.");
        Row(card, 174, LabTheme.Amber, "\"How much holiday is there?\"",
            "After an offer. Asking now signals that you are pricing the job before you know what it is.");
        Row(card, 236, LabTheme.Violet, "\"What does the company do?\"",
            "Before the interview, on their website. Asking it in the room says you did not spend ten minutes preparing.");
        Row(card, 298, LabTheme.Blue, "Anything answered on their front page",
            "Same. It is not that the question is bad - it is that you have spent one of your ten minutes on something you could have read.");

        LabUI.Label(card, "f",
            "<b>None of these are forbidden questions.</b>  All of them matter and all of them should be answered " +
            "before you accept anything. This is only about sequence - and getting the sequence right is itself a " +
            "small demonstration of judgement, which is what the whole ten minutes is for.",
            LabTheme.Body, LabTheme.InkMid).At(28, 372, W - 56, 50);
    }

    void Row(Transform card, float y, Color c, string not, string when)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 42);
        LabUI.Label(card, "n", not, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 420, 44);
        LabUI.Label(card, "w", when, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(468, y, W - 524, 50);
    }

    void BuildClose()
    {
        var card = LabUI.Card(Root, "C", "How to end it", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"Yes, two or three. <b>First - what is the biggest technical pain in the project right now?</b>  " +
            "Second - what does the build and QA process look like; is it CI, or does somebody make them by hand? " +
            "And third - if I joined, what should you have got from me in the first three months for you to say " +
            "hiring me was the right call?\"",
            22, LabTheme.Green).At(28, LabUI.CardTop, 1020, 160);

        LabUI.Label(card, "b",
            "<b>Three is the right number.</b>  One looks like politeness, five looks like an inspection, and three " +
            "is a conversation.\n\n" +
            "<b>And ask them in that order.</b>  The first is about the work, the second is about how the team " +
            "operates, and the third is about you - which leaves the interview ending on what you would contribute " +
            "rather than on what you wanted to know.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 172f, 1020, 120);

        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 250);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND WHY \"NO, ALL CLEAR\" LOSES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "It is the most common answer to this question, and it is a small defeat.\n\n" +
            "<b>It reads as either not interested or not curious</b>, and neither is what you meant.\n\n" +
            "The questions you ask are remembered about as well as the technical answers you gave - and unlike the " +
            "technical answers, these ones you can prepare completely.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 186);
    }
}
