using UnityEngine;

/// <summary>Section 2 - how to say it, which is the half people get wrong.</summary>
public class Q93SayPanel : LabPanel
{
    public override string TabName { get { return "How to say it"; } }

    protected override void Build()
    {
        BuildRules();
        BuildExamples();
    }

    void BuildRules()
    {
        var card = LabUI.Card(Root, "R", "Four rules, and the third one is the one juniors need most", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 36f) / 4f;

        Rule(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue, "1", "Talk about the code",
             "\"This function is long\" - not \"you wrote a long function\". The distance is small and the difference in how it is received is not.");
        Rule(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Green, "2", "Give the reason",
             "\"Remove this\" achieves nothing. \"This allocates every frame and will spike on mobile\" is a comment somebody can act on and learn from.");
        Rule(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "3", "Separate must from prefer",
             "Mark each comment blocking or nit. A junior's biggest confusion in a review is not knowing which comments they actually have to act on.");
        Rule(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "4", "Say what is good",
             "One line - \"the pooling here is a nice idea\" - changes the tone of the whole review, and costs four seconds.");

        LabUI.Label(card, "f",
            "<b>None of this is softness.</b>  A review whose comments are not acted on has cost two people an hour " +
            "and improved nothing - so how it is written is part of whether it works, not a courtesy laid on top.\n\n" +
            "And the reverse is worth saying too: a review that is only praise is not a review. The rules above are " +
            "about making real criticism land, not about avoiding it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 246f, W - 56, 130);
    }

    void Rule(Transform card, float x, float cw, Color c, string n, string name, string body)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", n, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, 26, 26);
        LabUI.Label(box.transform, "t", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(50, 22, cw - 72, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 62, cw - 44, 152);
    }

    void BuildExamples()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "B", "The same comment, twice", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            LabTheme.Tag(LabTheme.Red) + "<b>\"Don't use GetComponent here.\"</b></color>\n\n" +
            "True, and it teaches nothing. The author now knows one more rule without knowing why, and will apply " +
            "it somewhere it does not belong.\n\n" +
            LabTheme.Tag(LabTheme.Green) + "<b>\"blocking: this runs every frame, and GetComponent walks the " +
            "component list each time. Cache it in Awake - on a phone this is the kind of thing that shows up as a " +
            "spike.\"</b></color>\n\n" +
            "Same instruction. One of them makes the next review shorter.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "P", "And the reviews you can avoid entirely", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "The best review is one nobody had to write. Three things remove about half the comments before anybody " +
            "opens a pull request:\n\n" +
            "<b>An .editorconfig and formatting rules.</b>  Nobody discusses tabs against spaces again, ever.\n\n" +
            "<b>A two-page coding standard.</b>  Two pages. A twenty-page one is not read and therefore does not " +
            "exist.\n\n" +
            "<b>Small pull requests.</b>  A 300-line PR gets a real review. A 3000-line PR gets \"LGTM\", which is " +
            "not a review at all - and everybody involved knows it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
