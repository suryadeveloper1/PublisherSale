using UnityEngine;

/// <summary>Section 2 - the three costs, and the practical rule they lead to.</summary>
public class Q39CostPanel : LabPanel
{
    public override string TabName { get { return "What it costs you"; } }

    protected override void Build()
    {
        BuildCosts();
        BuildRule();
    }

    void BuildCosts()
    {
        var card = LabUI.Card(Root, "C", "Three costs, and none of them show up on day one", 0, 0, W, 372);

        float cw = (W - 56f - 24f) / 3f;

        Cost(card, 28, cw, LabTheme.Red, "1", "The dependency is hidden",
             "Nothing in the class's signature says what it needs. The dependency is buried mid-method as " +
             "SomeManager.Instance.",
             "So you cannot tell what a class touches without reading all of it - and over a year the whole project " +
             "quietly grows into one lump where nothing can be moved.");

        Cost(card, 28 + cw + 12f, cw, LabTheme.Amber, "2", "Testing gets hard",
             "To test one class you have to stand up every manager it reaches for, in the right order.",
             "And substituting a fake becomes nearly impossible, because the class does not ask for the manager - it " +
             "goes and gets it.");

        Cost(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "3", "Order fights break out",
             "Somebody asks for .Instance in Awake and it has not been claimed yet.",
             "That is question one all over again, and every singleton you add multiplies the number of ways it can " +
             "happen.");

        LabUI.Label(card, "f",
            "The interviewer is not asking whether you can write one. They are checking that you know it is a trade " +
            "rather than a default - so the strongest answer names the cost before being asked for it.",
            LabTheme.Body, LabTheme.InkMid).At(28, 320, W - 56, 44);
    }

    void Cost(Transform card, float x, float cw, Color c, string num, string name, string what, string why)
    {
        var box = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 234);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 28, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 32, 36);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(56, 22, cw - 78, 28);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink).At(22, 62, cw - 44, 74);
        LabUI.Label(box.transform, "y", why, LabTheme.Small, LabTheme.InkMid).At(22, 142, cw - 44, 84);
    }

    void BuildRule()
    {
        var card = LabUI.Card(Root, "R", "The practical rule, which is the best thing to say out loud", 0, 396, W, 384);

        float cw = (W - 56f - 24f) / 2f;

        var yes = LabUI.Round(card, "Y", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 244);
        LabUI.Box(yes.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(yes.transform, "n", "Fine as a singleton", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(yes.transform, "b",
            "Things that genuinely are one, and exist for the whole game.\n\n" +
            "<b>AudioManager.</b>  <b>SaveSystem.</b>  <b>SceneLoader.</b>\n\n" +
            "There is never a second one, there is never zero of them, and no test wants a different version.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 170);

        var no = LabUI.Round(card, "N", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 244);
        LabUI.Box(no.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(no.transform, "n", "Painful as a singleton", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(no.transform, "b",
            "Gameplay things, because the chance of two - or of none - always arrives eventually.\n\n" +
            "<b>Player.</b>  <b>Inventory.</b>  <b>EnemySpawner.</b>\n\n" +
            "Then somebody adds two-player mode, or a menu scene with no player in it, and Player.Instance is " +
            "wrong in both directions at once.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 170);

        LabUI.Label(card, "f",
            "<b>The test:</b>  can you name a plausible future where there are two of these, or none? If you can, it " +
            "should not be a singleton - and \"two-player mode\" or \"the main menu\" is almost always that future.",
            LabTheme.Body, LabTheme.InkMid).At(28, 322, W - 56, 46);
    }
}
