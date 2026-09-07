using UnityEngine;

/// <summary>Section 2 - the one rule, and the three questions at the top of every RPC.</summary>
public class Q78RulePanel : LabPanel
{
    public override string TabName { get { return "Read it as a lie"; } }

    protected override void Build()
    {
        BuildRule();
        BuildCode();
    }

    void BuildRule()
    {
        var card = LabUI.Card(Root, "R", "One rule, and everything else follows from it", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Read every message from a client as though it were a lie - because it is running on their computer, " +
            "and nothing there is yours.",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 80);

        LabUI.Label(card, "b",
            "<b>The client never sends a result.</b>  Not \"I did 40 damage\" but \"I fired\". Not \"I got the coin\" " +
            "but \"I touched this coin\" - and then the server checks that the coin was there, that the player was " +
            "near enough, and that nobody had already taken it.\n\n" +
            "<b>The value never travels either.</b>  How much a coin is worth is on the server. If that number can " +
            "arrive in a message, it can arrive as anything.\n\n" +
            "This is the same idea as Q74's authority, stated from the other end: authority is what you design, and " +
            "validation is what enforces it on every single message.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 92f, 1020, 200);

        var box = LabUI.Round(card, "Q", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "THREE QUESTIONS AT THE TOP OF EVERY SERVERRPC", LabTheme.Caption,
                    LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 36);

        Q(box.transform, 74,  bw, "1", "Is this object the sender's?");
        Q(box.transform, 140, bw, "2", "Is this action allowed right now?");
        Q(box.transform, 206, bw, "3", "Is the value in range?");

        LabUI.Label(box.transform, "f",
            "Three lines, at the top of every one. It is boring, and it is the entire defence.",
            LabTheme.Small, LabTheme.InkDim).At(24, 262, bw - 48, 40);
    }

    void Q(Transform parent, float y, float bw, string n, string text)
    {
        LabUI.Label(parent, "n", n, 22, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold).At(24, y, 28, 30);
        LabUI.Label(parent, "t", text, 18, LabTheme.Ink, TextAnchor.UpperLeft).At(56, y, bw - 80, 56);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And here is what that looks like - three guards and a value the client never sent", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "[ServerRpc]\n" +
            "void PickupServerRpc(ulong coinId, ServerRpcParams p = default)\n" +
            "{\n" +
            "    var sender = p.Receive.SenderClientId;\n" +
            "\n" +
            "    if (!coins.TryGetValue(coinId, out var coin)) return;      <color=#4ADE80>// 1  does it exist?</color>\n" +
            "    if (coin.taken) return;                                    <color=#4ADE80>// 2  already taken?</color>\n" +
            "    if ((PosOf(sender) - coin.pos).sqrMagnitude > 4f) return;  <color=#4ADE80>// 3  within two metres?</color>\n" +
            "\n" +
            "    coin.taken = true;\n" +
            "    AddCoins(sender, coin.value);      <color=#97A6BE>// the value came from the server, not the message</color>\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 1060, 220);

        LabUI.Label(card, "b",
            "<b>Note what the client was allowed to send: an id.</b>  Not an amount, not a position, not a result - " +
            "just which coin it thinks it touched.\n\n" +
            "Everything else is looked up. That is why an infinite-coin cheat is not merely difficult here, it is " +
            "meaningless: there is no field in the message that could carry it.",
            LabTheme.Body, LabTheme.InkMid).At(1120, LabUI.CardTop, W - 1176, 220);
    }
}
