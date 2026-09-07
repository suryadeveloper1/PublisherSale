using UnityEngine;

/// <summary>Section 2 - the comparison, and the arithmetic that explains the pain.</summary>
public class Q80ChoosePanel : LabPanel
{
    public override string TabName { get { return "Why 14 states hurts"; } }

    protected override void Build()
    {
        BuildMath();
        BuildTable();
    }

    void BuildMath()
    {
        var card = LabUI.Card(Root, "M", "The problem is not the states. It is the transitions.", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        float bw = 300f;
        Big(card, 28 + (bw + 16f) * 0f, LabTheme.Green,  "3 states",  Q80Fsm.PossibleTransitions(3)  + " pairs", "comfortable");
        Big(card, 28 + (bw + 16f) * 1f, LabTheme.Amber,  "6 states",  Q80Fsm.PossibleTransitions(6)  + " pairs", "the usual limit");
        Big(card, 28 + (bw + 16f) * 2f, LabTheme.Red,    "14 states", Q80Fsm.PossibleTransitions(14) + " pairs", "every addition breaks two");

        LabUI.Label(card, "b",
            "<b>Those counts are n times n minus one, worked out on this page.</b>  Not every pair needs a real " +
            "transition - but every one of them is a question you have to have answered, and a new state means " +
            "asking it of every existing state at once.\n\n" +
            "<b>That is why the fourteenth behaviour breaks two old ones.</b>  It is not carelessness; it is the " +
            "shape of the pattern. And it is the reason a behaviour tree helps: <b>it has no transitions to break</b>, " +
            "only an order.\n\n" +
            "Which also tells you when not to move: at four or five states with clear rules, a state machine is " +
            "simpler to read, simpler to debug, and there is nothing to gain.",
            LabTheme.Body, LabTheme.InkMid).At(28 + (bw + 16f) * 3f, LabUI.CardTop, W - 56 - (bw + 16f) * 3f, 290);
    }

    void Big(Transform card, float x, Color c, string states, string pairs, string note)
    {
        var box = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, 300, 290);
        LabUI.Box(box.transform, "acc", c).At(0, 0, 300, 3);
        LabUI.Label(box.transform, "s", states, 22, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(24, 30, 252, 30);
        LabUI.Label(box.transform, "p", pairs, 54, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 76, 252, 70);
        LabUI.Label(box.transform, "n", note, LabTheme.Body, LabTheme.InkMid).At(24, 160, 252, 100);
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Three patterns, and what each one is actually good at", 0, 452, W, 328);

        float col = (W - 56f - 300f - 48f) / 3f;
        LabUI.Label(card, "h1", "FSM", LabTheme.Caption, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, 56, col, 18);
        LabUI.Label(card, "h2", "BEHAVIOUR TREE", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348 + col + 24f, 56, col, 18);
        LabUI.Label(card, "h3", "UTILITY AI", LabTheme.Caption, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348 + (col + 24f) * 2f, 56, col, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 92, col, "Adding a behaviour",
            "Wire a transition from every state that could lead to it.",
            "Add one branch. The others are not touched.",
            "Write one more scoring function.");

        Row(card, 158, col, "Best at",
            "Three to six states with clear rules - a door, a lift, a turret.",
            "Enemy AI, a boss, a companion - anywhere priority is clear.",
            "Agents where what matters most keeps changing.");

        Row(card, 224, col, "And the cost",
            "It falls apart as the states grow.",
            "Harder to debug - you have to find where the tree stopped.",
            "Tuning the numbers is a craft, and odd decisions are hard to explain.");
    }

    void Row(Transform card, float y, float col, string label, string a, string b, string c)
    {
        LabUI.Label(card, "l", label, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 300, 44);
        LabUI.Label(card, "a", a, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(348, y, col, 62);
        LabUI.Label(card, "b", b, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(348 + col + 24f, y, col, 62);
        LabUI.Label(card, "c", c, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(348 + (col + 24f) * 2f, y, col, 62);
    }
}
