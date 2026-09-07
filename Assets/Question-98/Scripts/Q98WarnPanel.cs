using UnityEngine;

/// <summary>Section 3 - warnings, and the answer.</summary>
public class Q98WarnPanel : LabPanel
{
    public override string TabName { get { return "Warnings, and the answer"; } }

    protected override void Build()
    {
        BuildWarn();
        BuildAnswer();
    }

    void BuildWarn()
    {
        var card = LabUI.Card(Root, "W", "Nine hundred warnings, and not all of them are equal", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Card(card, 28, cw, LabTheme.Red, "Fix these first",
             "The ones that can be hiding a real bug: <b>unreachable code</b>, <b>a variable assigned but never " +
             "used</b>, <b>an obsolete API</b>.\n\n" +
             "Each of those is somebody's half-finished intention, and at least one of them is a live bug that " +
             "nobody has noticed because it is sitting in a list of nine hundred.");

        Card(card, 28 + cw + 12f, cw, LabTheme.Amber, "Never just silence them",
             "<b>#pragma warning disable</b> to make a number go down is hiding the problem rather than removing " +
             "it - and it hides it from the next person too, who will assume somebody looked.\n\n" +
             "If a warning is genuinely wrong, disable it narrowly and write why.");

        Card(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Green, "Then hold the line",
             "Once it is clear, make it a team rule: <b>no merge with a new warning</b>.\n\n" +
             "Without that the pile is back within three months, and the second cleanup is much harder to get " +
             "agreement for than the first - because it has already been done once.");

        LabUI.Label(card, "f",
            "<b>Why warnings are the right second move:</b>  it is safe, it is visible to everybody, it needs no " +
            "architectural agreement, and it makes the console useful again on the same afternoon. There are not " +
            "many pieces of work with all four properties.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 246f, W - 56, 130);
    }

    void Card(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 152);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and the first sentence is the whole test", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>I would not start refactoring on day one.</b>  I would deliver the two-week feature on time using " +
            "the code as it is, and keep a list of everything that got in my way - so that later my opinion is " +
            "evidence rather than an impression.\n\n" +
            "After the feature I would take the safest, most visible job: clearing the warnings, because you cannot " +
            "see a real error in a list of nine hundred. Then something that hurts the team every day - a " +
            "forty-second compile, for instance - because that is what gives later suggestions weight.\n\n" +
            "<b>I would not break the GameManager up in one go.</b>  Whenever a feature takes me near part of it, " +
            "I take that one responsibility out into its own class and write tests for it. And <b>I never ask for a " +
            "refactor sprint</b> - it has nothing visible to show for it, so it gets refused or abandoned. The boy " +
            "scout rule changes more in a year than a sprint would.\"",
            18, LabTheme.Green).At(28, LabUI.CardTop, 1100, 260);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "SENSIBLE, OR BRAVE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "That is the whole question. Both answers sound confident, and only one of them has worked.\n\n" +
            "<b>The brave answer costs a month and the trust of a team</b> that watched somebody rewrite code they " +
            "did not understand instead of shipping.\n\n" +
            "The sensible one ships the feature, fixes the console, halves the compile, and has quietly started on " +
            "the GameManager by week four - with everybody's agreement, because they saw it happen.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
