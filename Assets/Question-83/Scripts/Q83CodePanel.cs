using UnityEngine;

/// <summary>Section 2 - the implementation, and the two decisions inside it.</summary>
public class Q83CodePanel : LabPanel
{
    public override string TabName { get { return "The list, and the order"; } }

    protected override void Build()
    {
        BuildCode();
        BuildDecisions();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "The base value is never touched", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public enum ModType { Flat, PercentAdd, PercentMult }\n" +
            "\n" +
            "public float Value()\n" +
            "{\n" +
            "    float v = baseValue, pct = 0f;\n" +
            "\n" +
            "    foreach (var m in mods)                    <color=#FFB454>// the order is fixed here</color>\n" +
            "    {\n" +
            "        if (m.type == ModType.Flat)             v   += m.amount;   <color=#97A6BE>// +10</color>\n" +
            "        else if (m.type == ModType.PercentAdd)  pct += m.amount;   <color=#97A6BE>// +20% +30% = +50%</color>\n" +
            "    }\n" +
            "    v *= 1f + pct;\n" +
            "\n" +
            "    foreach (var m in mods)                    <color=#A78BFA>// and multiply last</color>\n" +
            "        if (m.type == ModType.PercentMult) v *= m.amount;          <color=#97A6BE>// curse x0.5</color>\n" +
            "\n" +
            "    return v;\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 1000, 300);

        LabUI.Label(card, "b",
            "<b>Nothing here subtracts.</b>  A modifier is added to a list or taken out of it, and the answer is " +
            "rebuilt from the base every time. There is no state to get out of step, so the drift bug cannot happen " +
            "- not merely does not, cannot.\n\n" +
            "<b>And every modifier carries its source.</b>  \"potion_haste\" on each entry that potion added, so " +
            "when it ends <b>RemoveAllFrom(\"potion_haste\")</b> is one line and takes out however many there were.\n\n" +
            "That is the whole design. It is small, and it is the difference between a stat system that is fine at " +
            "eighty items and one that is quietly wrong.",
            LabTheme.Body, LabTheme.InkMid).At(1060, LabUI.CardTop, W - 1116, 300);
    }

    void BuildDecisions()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "O", "Decision one: fix the order and write it down", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Flat, then additive percent, then multiplicative.</b>\n\n" +
            "+10 and +20% and x0.5 give (100 + 10) x 1.2 x 0.5 = 66. Reorder the three and you get a different " +
            "number from the same three items.\n\n" +
            "<b>The point is not which order you choose - it is that it is chosen and documented.</b>  Without it a " +
            "designer cannot predict what a sword and a potion do together, and balance becomes trial and error " +
            "against a system nobody can reason about.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "S", "Decision two: keep the source", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "Every modifier records who added it.\n\n" +
            "<b>Then ending a buff is one call</b>, however many stats it touched and however many modifiers it " +
            "added to each. No counting, nothing to keep in step, and no possibility of removing the wrong one.\n\n" +
            "It also makes the system debuggable: you can print every modifier on a character with its owner, and " +
            "the answer to \"why is this number 66\" is a list rather than an investigation.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
