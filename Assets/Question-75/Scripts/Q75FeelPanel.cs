using UnityEngine;

/// <summary>Section 3 - the details that separate a smooth game from a rubbery one.</summary>
public class Q75FeelPanel : LabPanel
{
    public override string TabName { get { return "Rubber-banding, and the answer"; } }

    protected override void Build()
    {
        BuildFeel();
        BuildAnswer();
    }

    void BuildFeel()
    {
        var card = LabUI.Card(Root, "F", "The small detail that decides whether it feels good", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Do not apply the correction in one jump.",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 40);

        LabUI.Label(card, "b",
            "When the difference is small - a few centimetres - <b>smooth it over a handful of frames</b> instead of " +
            "setting the position outright. The player will never notice it happened.\n\n" +
            "<b>Setting it directly is rubber-banding</b>, and it is the single thing players complain about most in " +
            "a laggy game. The correction was right; the presentation of it was not.\n\n" +
            "<b>Snap immediately only when the difference is large</b> - a teleport, a knockback, being hit by " +
            "something with real force. There, sliding smoothly to the new position would look worse than the snap, " +
            "because it would contradict what just happened.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 52f, 1020, 200);

        var box = LabUI.Round(card, "C", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 250);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND IT IS NOT CHEATING", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "What the client simulates for itself is not the truth. It is a guess that is almost always right, " +
            "because the same code is running on both sides.\n\n" +
            "The truth is still on the server, and when the guess is wrong the server wins - every time, without " +
            "negotiation.\n\n" +
            "<b>Prediction does not move authority. It hides the wait.</b>",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 186);

        LabUI.Label(card, "f",
            "That last sentence is the one to have ready, because the interviewer's next question is usually some " +
            "version of \"then what stops a modified client from just deciding it won?\"",
            LabTheme.Body, LabTheme.InkDim).At(28, 290, 1020, 60);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer, and it is worth saying the tick numbers out loud", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"The client does not wait for the server. It simulates the input the moment it happens - that is " +
            "<b>prediction</b> - and it keeps every input it sent, tagged with a tick number.\n\n" +
            "When the server's authoritative state comes back, the client compares it with the position it " +
            "remembered for that tick. If they match, it does nothing. If they differ, it moves to the server's " +
            "position and <b>replays every input since that tick, in one frame</b> - that is reconciliation.\n\n" +
            "So the player feels no lag and the truth is still the server's. I only predict things that need to " +
            "feel immediate - movement and aim - never damage or loot, because showing a kill and taking it back " +
            "feels worse than the lag. And prediction only works if the client and server run the same simulation " +
            "code, so I keep movement logic shared.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 240);

        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 240);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE CLASSROOM VERSION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "You are working through a problem and the teacher's answer is two minutes away.\n\n" +
            "You do not stop - you carry on, writing down every step.\n\n" +
            "When the answer arrives and it matches your step three, there is nothing to do. If it does not, you go " +
            "back to step three and redo four onwards - not the whole page.\n\n" +
            "That is reconciliation, exactly.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 176);
    }
}
