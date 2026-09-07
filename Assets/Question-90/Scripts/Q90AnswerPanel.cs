using UnityEngine;

/// <summary>Section 3 - the one line, the migration, and the answer.</summary>
public class Q90AnswerPanel : LabPanel
{
    public override string TabName { get { return "Without a rewrite"; } }

    protected override void Build()
    {
        BuildLine();
        BuildAnswer();
    }

    void BuildLine()
    {
        var card = LabUI.Card(Root, "L", "One line that contains the whole answer", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Make the MonoBehaviour the <b>glue</b>, not the <b>brain</b>.",
            32, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 50);

        LabUI.Label(card, "b",
            "Its job is three steps and no more: <b>take the data out of Unity, ask a plain C# class what should " +
            "happen, and apply the result back to Unity.</b>\n\n" +
            "When the MonoBehaviour is thin, tests become possible without anybody having set out to make them " +
            "possible - and that is the tell that the design got better rather than that testing got bolted on.\n\n" +
            "<b>And the benefit runs well past testing.</b>  A rule with no Unity in it can also run on a " +
            "multiplayer server, where there are no GameObjects at all - which is the same requirement as the " +
            "prediction question, arrived at from a completely different direction.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 62f, 1020, 230);

        var box = LabUI.Round(card, "M", LabTheme.Cyan.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND YOU DO NOT REWRITE IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "The question says without rewriting the whole game, and that is the right instinct - a rewrite of a " +
            "300-line controller is a fortnight and a fresh set of bugs.\n\n" +
            "<b>Instead: whichever part you next have to touch, pull its decision out as you go.</b>  A month later " +
            "most of the class is glue and nobody scheduled anything.\n\n" +
            "Saying that plainly is worth as much as the technique, because it is the version that actually happens " +
            "on a real project.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and it starts by disagreeing with the premise", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>The problem is not the tests, it is the design.</b>  That class reads input, makes a decision, " +
            "drives physics and updates UI all in the same place - so checking one small rule needs a whole scene.\n\n" +
            "So the first thing I do is pull the decision out: <b>can this jump happen</b> becomes a function on a " +
            "plain C# class with no Unity API in it, and the MonoBehaviour stays as glue that gathers data, asks the " +
            "rule, and applies the result.\n\n" +
            "Alongside that I inject three things - <b>input, time and randomness</b> - because all three are global " +
            "and all three make a test unpredictable. And I would not rewrite: whichever part I next have to touch, " +
            "I pull its decision out then. The benefit goes past testing too - the same logic can run on a " +
            "multiplayer server where there are no GameObjects.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THE FIRST SENTENCE MATTERS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "The question is phrased as a testing problem, and answering it as one leads somewhere bad: mocks, a " +
            "test harness that loads scenes, and a suite nobody runs.\n\n" +
            "<b>Naming it as a design problem changes the whole answer</b> - and it is the honest diagnosis, which " +
            "is why it is also the useful one.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
