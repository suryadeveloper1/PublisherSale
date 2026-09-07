using UnityEngine;

/// <summary>
/// Section 3 - the last page. A hundred questions, and four things underneath
/// all of them.
/// </summary>
public class Q100EndPanel : LabPanel
{
    public override string TabName { get { return "The four things"; } }

    protected override void Build()
    {
        BuildFour();
        BuildNumbers();
    }

    void BuildFour()
    {
        var card = LabUI.Card(Root, "F", "A hundred questions, and every answer had the same four parts",
                              0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 36f) / 4f;

        Part(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue, "1", "What it is",
             "The plain definition, in your own words and in one sentence. If it takes three, you are still working it out while you speak.");
        Part(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Green, "2", "Why it is like that",
             "The mechanism underneath. This is the part that separates somebody who has read the manual from somebody who has used it - and it is what makes the rest of the answer believable.");
        Part(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "3", "An example from your own work",
             "One specific thing you did, with the actual numbers if you have them. It does not need to be impressive; it needs to be real.");
        Part(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "4", "And the trade-off",
             "What it costs, and when you would not do it. This is the one that most often ends the follow-up questions, because it answers the next one before it is asked.");

        LabUI.Label(card, "f",
            "<b>Nobody memorises a hundred answers.</b>  If you can produce those four things in your own words, " +
            "you can also handle the question that is not in any list - which is the one you will actually be " +
            "asked.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 246f, W - 56, 130);
    }

    void Part(Transform card, float x, float cw, Color c, string n, string name, string body)
    {
        var box = LabUI.Round(card, "P", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", n, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, 24, 26);
        LabUI.Label(box.transform, "t", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(48, 22, cw - 70, 52);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 84, cw - 44, 130);
    }

    void BuildNumbers()
    {
        var card = LabUI.Card(Root, "N", "Ten numbers, and one sentence for when you do not know", 0, 452, W, 328);

        float cw = 520f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 250);
        LabUI.Box(a.transform, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "k", "WORTH KNOWING WITHOUT LOOKING THEM UP", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 18);
        LabUI.Label(a.transform, "b",
            "<b>16.7 ms</b>  the frame budget at 60\n" +
            "<b>33 ms</b>  the frame budget at 30\n" +
            "<b>0.02 s</b>  the default fixed timestep\n" +
            "<b>0.9</b>  where LoadSceneAsync progress stops\n" +
            "<b>32</b>  the number of layers you get",
            17, LabTheme.InkMid).At(24, 56, cw - 48, 180);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop, cw, 250);
        LabUI.Box(b.transform, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "k", "AND FIVE MORE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 18);
        LabUI.Label(b.transform, "b",
            "<b>16 MB</b>  a 2048 square RGBA texture, uncompressed\n" +
            "<b>~100 ms</b>  the usual interpolation delay\n" +
            "<b>250 ms</b>  the cap on a lag-compensation rewind\n" +
            "<b>0.8</b>  the render scale that removes about 36% of GPU work\n" +
            "<b>28 bytes</b>  a full transform on the wire",
            17, LabTheme.InkMid).At(24, 56, cw - 48, 180);

        var q = LabUI.Round(card, "Q", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(28 + (cw + 24f) * 2f, LabUI.CardTop, W - 56 - (cw + 24f) * 2f, 250);
        float qw = W - 56 - (cw + 24f) * 2f;
        LabUI.Box(q.transform, "acc", LabTheme.Green).At(0, 0, qw, 3);
        LabUI.Label(q.transform, "k", "AND WHEN YOU DO NOT KNOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, qw - 48, 18);
        LabUI.Label(q.transform, "b",
            "\"I have not handled this exact case, but my understanding is that... and I would verify it by looking " +
            "at X in the Profiler, or building a small test scene.\"\n\n" +
            "<b>That sentence never costs you anything.</b>  It beats guessing and it beats silence, because it " +
            "shows the interviewer the thing they were actually trying to find out: what you do when the code does " +
            "not work and nobody knows why.",
            17, LabTheme.Green).At(24, 56, qw - 48, 180);
    }
}
