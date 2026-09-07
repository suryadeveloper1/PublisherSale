using UnityEngine;

/// <summary>Section 3 - why other players look jittery, and how to say all of it.</summary>
public class Q76AnswerPanel : LabPanel
{
    public override string TabName { get { return "Jitter, and the answer"; } }

    protected override void Build()
    {
        BuildJitter();
        BuildAnswer();
    }

    void BuildJitter()
    {
        var card = LabUI.Card(Root, "J", "Why other players look jittery without interpolation", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Updates arrive twenty times a second. The screen draws sixty. Something has to fill the other forty.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 40);

        LabUI.Label(card, "b",
            "<b>Snap straight to each update and the player teleports three times per rendered second</b> - small " +
            "jumps, but constant, and the eye reads it immediately as broken.\n\n" +
            "<b>And the packets do not arrive evenly.</b>  One is 40 ms late, the next two arrive together. Snapping " +
            "turns that jitter into visible stutter, which is worse than the delay it was avoiding.\n\n" +
            "So the client holds a small buffer - <b>about two network ticks</b> - and renders everyone at a moment " +
            "it already has data either side of. It blends between two known positions rather than guessing.\n\n" +
            "<b>The price is that everyone else is shown slightly in the past</b>, and that price is what makes lag " +
            "compensation necessary in the first place. The two questions are really one question.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 50f, 1020, 250);

        var box = LabUI.Round(card, "E", LabTheme.Amber.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND WHY NOT EXTRAPOLATE INSTEAD?", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "You can - carry on in the direction they were heading, and there is no delay at all.\n\n" +
            "It works until they turn. Then you have drawn them somewhere they never went, and the correction is a " +
            "visible snap backwards.\n\n" +
            "So extrapolation is a patch for one or two missing ticks, not a strategy. Interpolation is the " +
            "strategy, and every shipped game uses it.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and the clamp is the sentence that stands out", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"For other players I do not predict - I show them deliberately about two ticks behind and interpolate " +
            "between two known states, so late or missing packets do not show. The consequence is that I am always " +
            "seeing everyone in their past, so my shots land in the past too.\n\n" +
            "<b>Lag compensation</b> is the server keeping a short history of every player's position; when a shot " +
            "arrives it rewinds the hitboxes by half the shooter's round trip plus their interpolation delay, runs " +
            "the raycast, and restores. The trade is that a player who has reached cover can still be hit - but the " +
            "industry has settled on believing the shooter, because aiming correctly and being told you missed is " +
            "the worst feeling in a shooter. And <b>I clamp the rewind at 250 ms</b>, because otherwise it becomes " +
            "the cheat.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 240);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 240);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHAT THE INTERVIEWER IS LISTENING FOR", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Not the definition - that is in any article.\n\n" +
            "They are listening for whether you know it is a <b>trade</b> with a loser, and whether you can say who " +
            "the industry decided should lose and why.\n\n" +
            "The clamp is the second signal. It shows you have thought about what happens when a client lies about " +
            "its own latency.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 176);
    }
}
