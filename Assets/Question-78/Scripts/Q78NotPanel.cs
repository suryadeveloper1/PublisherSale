using UnityEngine;

/// <summary>Section 3 - what is not security, and how to give the honest answer.</summary>
public class Q78NotPanel : LabPanel
{
    public override string TabName { get { return "What is not security"; } }

    protected override void Build()
    {
        BuildNot();
        BuildAnswer();
    }

    void BuildNot()
    {
        var card = LabUI.Card(Root, "N", "Two things that feel like security and are not", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        float cw = 540f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 250);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Obfuscation and client anti-cheat", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(a.transform, "b",
            "It raises the cost of the first attempt and nothing else. The code is on their machine, being run by " +
            "them, and given enough interest somebody will read it.\n\n" +
            "Useful as a speed bump on a popular game. Never as the thing standing between a player and your " +
            "economy.",
            LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 170);

        var b = LabUI.Round(card, "B", LabTheme.Red.A(0.10f), LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop, cw, 250);
        LabUI.Box(b.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Encrypting the local save", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(b.transform, "b",
            "Fine for single player, where the only person you are protecting the file from is the player " +
            "themselves.\n\n" +
            "<b>Worthless the moment the server trusts that value.</b>  If the server reads a number the client " +
            "supplied, it does not matter how it was stored on the way. The server needs its own copy.",
            LabTheme.Body, LabTheme.InkMid).At(24, 62, cw - 48, 170);

        LabUI.Label(card, "f",
            "<b>Both mistakes have the same shape:</b>  they protect the message rather than checking the claim. " +
            "The only thing that works is the server keeping its own copy of the truth and refusing anything that " +
            "disagrees with it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 266f, 1120, 80);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1180, LabUI.CardTop, W - 1208, 330);
        float kw = W - 1208;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "AND REJECT RATHER THAN KICK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "A lag spike, a dropped packet or a clock that drifted can all look exactly like a speed hack for a " +
            "moment.\n\n" +
            "So refuse the move and correct the client - that costs a cheat everything and costs an honest player " +
            "nothing.\n\n" +
            "Kicking on a single failed check removes real players on bad connections, and they are the ones least " +
            "likely to come back.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 262);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and starting with the honest sentence is the point", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"I start from the assumption that <b>nothing on the client is safe</b>, because it is running on the " +
            "player's device. So every ServerRpc begins with three checks: is this object the sender's, is this " +
            "action allowed right now, and is the value in range.\n\n" +
            "<b>Teleporting and speed hacks can be stopped completely</b> - the server checks every tick that the " +
            "distance was possible in the time, and if it was not it refuses the position and sends back its own. " +
            "<b>Infinite coins too</b>, because the client only sends \"I touched this coin\" and the value lives on " +
            "the server. <b>An aimbot cannot</b> - the input looks legitimate, so it is found with statistics and " +
            "reports. And a <b>wallhack</b> I address by not sending the data: what should not be visible should " +
            "never reach the client.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 240);

        var box = LabUI.Round(card, "W", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 240);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THE HONESTY HELPS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "The question lists two cheats and asks which you can stop. Saying \"all of them\" is the wrong answer, " +
            "and saying \"none, really\" is worse.\n\n" +
            "<b>Sorting them - completely, largely, not at all - is the answer</b>, because it shows you know the " +
            "difference between a claim you can check and one you cannot.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 176);
    }
}
