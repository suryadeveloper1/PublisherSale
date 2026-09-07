using UnityEngine;

/// <summary>Section 3 - how to test it, and how to say it.</summary>
public class Q84AnswerPanel : LabPanel
{
    public override string TabName { get { return "Testing, and the answer"; } }

    protected override void Build()
    {
        BuildTesting();
        BuildAnswer();
    }

    void BuildTesting()
    {
        var card = LabUI.Card(Root, "T", "How to test for something that takes two minutes to appear", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        float cw = (W - 56f - 36f) / 4f;

        Rule(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Green, "Ten minutes, minimum",
             "Thirty seconds measures a cold phone. The number you care about is the one after the throttle, and it does not exist yet.");
        Rule(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Red, "Not while charging",
             "A charging phone heats differently and the result is wrong in ways that are hard to predict.");
        Rule(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Blue, "On the worst device you support",
             "The cheap phone throttles sooner and harder. It is the one that decides your settings.");
        Rule(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "And record the whole run",
             "The interesting part is the shape of the curve - where it steps down, and what it settles at.");

        LabUI.Label(card, "b",
            "<b>The reason this question is asked is that it cannot be answered from the editor.</b>  Nothing in the " +
            "profiler will show it, nothing in the scene changed, and the code is identical before and after. It is " +
            "a symptom you have to have seen on a device.\n\n" +
            "Which also means the first half of a good answer is <b>recognising it immediately</b> - \"nothing " +
            "changed in the scene\" plus \"after about two minutes\" is thermal throttling until proven otherwise.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 246f, W - 56, 140);
    }

    void Rule(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 56);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(24, 88, cw - 48, 128);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and naming it in the first sentence is most of it", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>That is almost certainly thermal throttling.</b>  A phone has no cooling, so after a few minutes " +
            "the operating system lowers the clock speed and the frame rate drops - even though nothing in the code " +
            "or the scene changed.\n\n" +
            "So I never test mobile performance for thirty seconds; I test for at least ten minutes, and not while " +
            "charging. The practical fix is to <b>stop chasing 60 and lock to 30</b> - a steady 30 feels better than " +
            "a 45 that keeps sliding - and to remember that <b>if VSync is on, targetFrameRate is ignored</b>.\n\n" +
            "After that I reduce GPU work, because that is where most of the heat comes from: render scale 0.8, less " +
            "post-processing, less overdraw. And I drop the frame rate to 20 on menus and pause screens, which is " +
            "free battery and free heat.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE CLASSROOM VERSION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "You sprint flat out. The first two minutes are superb.\n\n" +
            "Then you are out of breath, you drop to half speed, and you stay there for the rest of the run.\n\n" +
            "Had you chosen a slightly slower pace at the start, you would have held it the whole way.\n\n" +
            "<b>targetFrameRate = 30 is choosing the sensible pace at the start.</b>",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
