using UnityEngine;

/// <summary>Section 3 - the sentence that works, and why this question is technical.</summary>
public class Q99SayPanel : LabPanel
{
    public override string TabName { get { return "The sentence that works"; } }

    protected override void Build()
    {
        BuildSentence();
        BuildAnswer();
    }

    void BuildSentence()
    {
        var card = LabUI.Card(Root, "S", "One answer that neither refuses nor lies", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"Giving you a number right now would not be honest. Give me half an hour - I will break it into " +
            "parts and come back with a number for each one and a range. If you need something rough this second, " +
            "I would say about a week, on the condition that drag and drop and controller support are not in it.\"",
            26, LabTheme.Green).At(28, LabUI.CardTop, 1020, 160);

        LabUI.Label(card, "b",
            "<b>Read what that sentence does.</b>  It does not refuse. It does not invent a number. It gives the " +
            "person something they can use immediately, and it names the scope that the number depends on.\n\n" +
            "<b>And it offers half an hour</b>, which is a real and small commitment - not \"let me look into it\", " +
            "which is what people say when they mean no.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 172f, 1020, 160);

        var box = LabUI.Round(card, "W", LabTheme.Cyan.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "WHY THIS IS A TECHNICAL QUESTION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "It does not look like one, and it is often the most real question in the interview.\n\n" +
            "<b>Half of what you are worth to a team is whether your numbers can be planned around.</b>  A brilliant " +
            "engineer whose estimates are fiction is a scheduling problem; a good one whose estimates hold is what " +
            "a producer builds a quarter on.\n\n" +
            "And breaking a feature into parts is the same skill as breaking a system into classes - which is why " +
            "an interviewer learns something real from the answer.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The full answer, and the classroom version underneath it", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>I would not throw a number out, because it would not be honest.</b>  I would break it into parts - " +
            "data model, add and remove and stacking, the UI grid, drag and drop, save and load - and estimate each " +
            "one, because estimates of whole features are always wrong and estimates of parts are nearly right.\n\n" +
            "For anything that is new to me I would ask for a <b>half-day timeboxed spike</b> first and give a firm " +
            "number after it. And I would count more than the coding: bug fixing, review, tuning with the designer " +
            "and a QA round usually cost as much again.\n\n" +
            "<b>Then I would give a range with the condition attached</b> - four to six days, if drag and drop is " +
            "not in scope. I do not hide buffer inside the number; I say it out loud. And if it starts slipping, I " +
            "say so the day I notice, not the day it was due.\"",
            18, LabTheme.Green).At(28, LabUI.CardTop, 1100, 260);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE CLASSROOM VERSION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "\"How long to finish the whole textbook?\"  Nobody has ever answered that correctly.\n\n" +
            "\"How long for one chapter?\"  Two hours - and that answer is right.\n\n" +
            "Twelve chapters is twenty-four hours, plus revision and a test. <b>The whole is unguessable and the " +
            "parts are not</b>, and that single observation is the entire skill.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
