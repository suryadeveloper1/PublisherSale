using UnityEngine;

/// <summary>Section 3 - variant, or just another prefab?</summary>
public class Q7ChoosePanel : LabPanel
{
    public override string TabName { get { return "Variant or not"; } }

    protected override void Build()
    {
        BuildDecision();
        BuildExamples();
        BuildInterview();
    }

    void BuildDecision()
    {
        var card = LabUI.Card(Root, "Dec", "One question decides it", 0, 0, W, 330);

        LabUI.Label(card, "q",
            "\"Should this new thing keep receiving every future change I make to the base?\"",
            26, LabTheme.Ink, TextAnchor.MiddleCenter, FontStyle.Bold).At(28, LabUI.CardTop, W - 56, 60);

        float cw = (W - 56f - 32f) / 2f;

        Answer(card, 28, cw, LabTheme.Green, "YES  ->  make a Variant",
               "It is still the same thing, tuned. When the base gets a new sound, a new collider or a bug fix, " +
               "the variant gets it for free. You only ever store the handful of fields that differ.");

        Answer(card, 28 + cw + 32f, cw, LabTheme.Amber, "NO  ->  make a separate prefab",
               "It has gone its own way. Tying it to a base you no longer want to track just means surprise " +
               "changes arriving from somewhere else at the worst moment.");
    }

    void Answer(Transform card, float x, float cw, Color c, string title, string body)
    {
        LabUI.Round(card, "a", c.A(0.12f), 12).At(x, 150, cw, 152);
        LabUI.Label(card, "t", title, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x + 24, 172, cw - 48, 28);
        LabUI.Label(card, "b", body, 17, LabTheme.InkMid).At(x + 24, 208, cw - 48, 84);
    }

    void BuildExamples()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Ex", "How it plays out in a real project", 0, 354, cw, 426);

        Ex(card, cw, 68,  LabTheme.Green, "Enemy  ->  Boss, Elite, Armoured",
           "Same creature, different numbers and skin. Variants. Fix the walk animation once and all three fix.");
        Ex(card, cw, 152, LabTheme.Green, "Button  ->  PrimaryButton, DangerButton",
           "Same widget, different colours. Variants. Change the corner radius on the base and the set stays consistent.");
        Ex(card, cw, 236, LabTheme.Amber, "Enemy  and  TreasureChest",
           "Nothing in common beyond both being GameObjects. Separate prefabs.");
        Ex(card, cw, 320, LabTheme.Amber, "Enemy  ->  a boss with a whole new rig",
           "By the time you have replaced the model, the animator and the AI, the link is only in the way.");
    }

    void Ex(Transform card, float cw, float y, Color c, string title, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 22);
        LabUI.Label(card, "t", title, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, cw - 74, 26);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid).At(46, y + 28, cw - 74, 48);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", cw + 24f, 354, cw, 426);

        LabUI.Label(card, "t",
            "\"A prefab is the mould and what sits in the scene is an instance. The instance only stores the fields " +
            "it changed - an <b>override</b> - and reads everything else live from the prefab. So editing the prefab " +
            "updates every instance except the fields somebody already overrode.\n\n" +
            "A <b>nested prefab</b> still owns itself. Changes inside it go to its own asset; from the outer prefab " +
            "you can only override it, and that override is stored in the outer prefab. That is why Unity asks which " +
            "prefab to apply a change to.\n\n" +
            "A <b>variant</b> is for when the new thing should keep inheriting future changes - Boss, Elite, Armoured " +
            "are variants of Enemy. If it has gone its own way entirely, I make a separate prefab instead.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 320);
    }
}
