using UnityEngine;

/// <summary>Section 3 - reliable against unreliable, and how to say the whole thing.</summary>
public class Q77ChannelPanel : LabPanel
{
    public override string TabName { get { return "Reliable, and the answer"; } }

    protected override void Build()
    {
        BuildChannels();
        BuildAnswer();
    }

    void BuildChannels()
    {
        var card = LabUI.Card(Root, "C", "Not everything should be sent reliably", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Reliable means a lost packet is sent again - and everything behind it may wait while that happens.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 40);

        float cw = 500f;

        var un = LabUI.Round(card, "U", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(28, LabUI.CardTop + 56f, cw, 230);
        LabUI.Box(un.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(un.transform, "n", "Unreliable", 22, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(24, 22, cw - 48, 30);
        LabUI.Label(un.transform, "b",
            "Position and rotation updates.\n\n" +
            "If one is lost, so what - another arrives in fifty milliseconds with newer information. Resending the " +
            "old one would be worse than useless, because by the time it arrived it would already be wrong.",
            LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 152);

        var rel = LabUI.Round(card, "R", LabTheme.Blue.A(0.10f), LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop + 56f, cw, 230);
        LabUI.Box(rel.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(rel.transform, "n", "Reliable", 22, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(24, 22, cw - 48, 30);
        LabUI.Label(rel.transform, "b",
            "\"The match is over.\"  \"You picked up the sword.\"  \"You have been kicked.\"\n\n" +
            "These happen once and there is no later message that supersedes them, so losing one leaves the two " +
            "machines permanently disagreeing.",
            LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 152);

        LabUI.Label(card, "f",
            "<b>Sending everything reliably is the mistake</b>, and it produces a very specific symptom: the game is " +
            "smooth, then a packet is lost, and everything jerks at once as the queue catches up. It looks like a " +
            "performance problem and it is a channel choice.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 300f, 1020, 80);

        var box = LabUI.Round(card, "N", LabTheme.Surface2, LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 330);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "ONE NUMBER WORTH CARRYING", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "<b>A full transform is about 28 bytes</b> - twelve for the position, sixteen for the rotation.\n\n" +
            "At 30 Hz with twenty players, that is roughly 16 KB per second <b>per player</b>, and the server has to " +
            "send it to all of them.\n\n" +
            "Which is why quantising and relevance filtering cut the bill in half rather than trimming it - and why " +
            "the first tab lets you move those numbers yourself.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 262);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer, and the ordering is the substance", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"I use a <b>NetworkVariable for state and an RPC for events</b>. Health, ammo, score and team are " +
            "state, and the advantage is that a player joining halfway through gets the right value immediately - " +
            "which an RPC can never give them. Explosions, emotes and \"the match has started\" are one-off events, " +
            "so those are RPCs. For position I use neither directly - that is NetworkTransform's job.\n\n" +
            "To cut bandwidth I start with <b>send rate</b>, because bandwidth scales directly with it. Then " +
            "<b>quantise</b> - yaw in a short rather than a full quaternion, position to centimetres. Then send only " +
            "what changed. And the biggest saving is <b>relevance filtering</b>: stop sending distant players at " +
            "all. Position always goes on the unreliable channel, or one lost packet holds up everything behind it.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 240);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 240);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE TEST THAT DECIDES IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "<b>Would somebody joining right now need to know this?</b>\n\n" +
            "Health: yes - it is a condition that persists. State.\n\n" +
            "An explosion thirty seconds ago: no. Event.\n\n" +
            "One question, and it settles every case you will meet.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 176);
    }
}
