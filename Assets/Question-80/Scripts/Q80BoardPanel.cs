using UnityEngine;

/// <summary>Section 3 - the blackboard, the practical route, and the answer.</summary>
public class Q80BoardPanel : LabPanel
{
    public override string TabName { get { return "The part that matters most"; } }

    protected override void Build()
    {
        BuildBoard();
        BuildAnswer();
    }

    void BuildBoard()
    {
        var card = LabUI.Card(Root, "B", "Keep the AI's data separate from its decisions", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "One small class - usually called a <b>blackboard</b> - holding the answers: can I see the player, how " +
            "much health, where did I last see them.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 66);

        LabUI.Label(card, "b",
            "<b>Sensing writes to it. Deciding reads from it.</b>  Nothing else.\n\n" +
            "That one separation is worth more than the choice between the three patterns, because it is what lets " +
            "you change your mind later. Moving from a state machine to a behaviour tree becomes rewriting the " +
            "decision half, with the sensing half untouched - and the first tab is exactly that: one blackboard, " +
            "three readers.\n\n" +
            "<b>And the practical route is not \"write a behaviour tree framework\".</b>  Separate the data first. " +
            "Then count your behaviours: fewer than six, the state machine is fine. More than six with clear " +
            "priority, move to a tree - and look at Unity's own Behavior package or a known asset before writing " +
            "one. Saying you considered build against buy reads well, because it is what you would actually do.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 76f, 1020, 250);

        var box = LabUI.Round(card, "S", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND THE BEST AI IS USUALLY THE SIMPLEST", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "The player cannot see your behaviour tree. They can only see the behaviour.\n\n" +
            "An enemy that pauses for four tenths of a second before attacking, makes a noise, and flashes red " +
            "before it dies <b>looks intelligent</b> - even if the code behind it is three if-statements.\n\n" +
            "<b>The job of AI is not to be clever. It is to look clever.</b>  Saying that in an interview lands, " +
            "because it is the thing that separates people who have shipped AI from people who have read about it.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and the third paragraph is the one that stands out", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>The trouble with an FSM is not the states, it is the transitions</b> - at fourteen states every " +
            "new behaviour has to be wired into all the old ones, so things keep breaking.\n\n" +
            "A behaviour tree has no transitions at all: a selector asks from the top which branch can run right " +
            "now, so <b>adding a behaviour is adding a branch</b> and the existing ones are untouched. Utility AI " +
            "suits the case where priority is not fixed and every option's score depends on the situation - " +
            "survival games, sims.\n\n" +
            "<b>But the thing that makes the biggest difference in all three is keeping the AI's data separate from " +
            "its decisions</b> - a blackboard that sensing writes and deciding reads. And I start with the simplest " +
            "thing that works, because the player never sees the tree, only the behaviour.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 240);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 240);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE ONE-LINE VERSION OF EACH", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "<b>FSM</b> asks \"which state am I in?\"\n\n" +
            "<b>Behaviour tree</b> asks \"what is the highest thing I can do?\"\n\n" +
            "<b>Utility</b> asks \"what scores highest right now?\"\n\n" +
            "Three questions, and the difference between the three patterns is entirely contained in them.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 176);
    }
}
