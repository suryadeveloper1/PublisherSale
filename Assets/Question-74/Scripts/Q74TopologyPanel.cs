using UnityEngine;

/// <summary>Section 1 - three shapes, and the one question underneath all of them.</summary>
public class Q74TopologyPanel : LabPanel
{
    public override string TabName { get { return "Who has the truth"; } }

    protected override void Build()
    {
        BuildShapes();
        BuildChoice();
    }

    void BuildShapes()
    {
        var card = LabUI.Card(Root, "S", "The whole design rests on one question: where does the truth live?", 0, 0, W, 428);

        LabUI.Label(card, "big",
            "If it lives on the player's phone, they can lie about it. If it lives on a server, everything takes a " +
            "hundred milliseconds. Every piece of multiplayer engineering is managing that one trade.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, W - 56, 60);

        float cw = (W - 56f - 32f) / 3f;

        Shape(card, 28, cw, LabTheme.Green, "DEDICATED SERVER",
              "A machine nobody plays on holds the truth. Every client sends input to it and is told what happened.",
              "Safest by a distance, and cheating is hard.",
              "You are paying for servers, and for the operations work around them.");

        Shape(card, 28 + cw + 16f, cw, LabTheme.Amber, "HOST  (listen server)",
              "One of the players is also the server. No extra machine, and matchmaking is simple.",
              "Free, and by far the most practical thing for co-op.",
              "The host has zero ping and everyone else does not. That advantage never goes away.");

        Shape(card, 28 + (cw + 16f) * 2f, cw, LabTheme.Red, "PEER-TO-PEER",
              "Everyone talks to everyone, and nobody is in charge.",
              "Nothing, really - which is the point.",
              "No authority at all, so cheating and staying in sync are both unsolved. Avoid for anything competitive.");
    }

    void Shape(Transform card, float x, float cw, Color c, string name, string what, string good, string bad)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop + 74f, cw, 240);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink).At(24, 58, cw - 48, 62);
        LabUI.Label(box.transform, "g", "+  " + good, LabTheme.Small, LabTheme.Green).At(24, 126, cw - 48, 44);
        LabUI.Label(box.transform, "b", "-  " + bad, LabTheme.Small, LabTheme.InkDim).At(24, 174, cw - 48, 58);
    }

    void BuildChoice()
    {
        var card = LabUI.Card(Root, "C", "Which model for which game", 0, 452, W, 328);

        LabUI.Label(card, "h1", "YOUR GAME", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 56, 380, 18);
        LabUI.Label(card, "h2", "MODEL", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(428, 56, 300, 18);
        LabUI.Label(card, "h3", "WHY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(748, 56, W - 804, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 92,  LabTheme.Amber, "Two to four player co-op", "Host",
            "No server bill, simple matchmaking, and the cheating risk is low because they are friends.");
        Row(card, 144, LabTheme.Green, "Competitive shooter or MOBA", "Dedicated server",
            "Stopping cheats and giving everyone the same ping are only possible here.");
        Row(card, 196, LabTheme.Blue, "Turn-based or card game", "Dedicated, but a simple backend",
            "Nothing needs syncing every frame - each move just needs validating. No real-time engine required.");
        Row(card, 248, LabTheme.Violet, "Async - leaderboards, base raids", "A REST backend, and no more",
            "The two players are never online at the same time. Netcode would be answering a question nobody asked.");
    }

    void Row(Transform card, float y, Color c, string game, string model, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 34);
        LabUI.Label(card, "g", game, 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 380, 40);
        LabUI.Label(card, "m", model, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(428, y, 300, 40);
        LabUI.Label(card, "w", why, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(748, y, W - 804, 40);
    }
}
