using UnityEngine;

/// <summary>Section 2 - the vocabulary, and what authoritative code looks like.</summary>
public class Q74WordsPanel : LabPanel
{
    public override string TabName { get { return "The words, and the code"; } }

    protected override void Build()
    {
        BuildWords();
        BuildCode();
    }

    void BuildWords()
    {
        var card = LabUI.Card(Root, "W", "Seven words, and knowing them is most of the interview", 0, 0, W, 428);

        LabUI.Label(card, "h1", "TERM", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 340, 18);
        LabUI.Label(card, "h2", "WHAT IT MEANS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(388, LabUI.CardTop, W - 444, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Blue, "NetworkObject",
            "A GameObject the network knows about. Each has a NetworkObjectId so every machine agrees which one it is.");
        Row(card, 154, LabTheme.Green, "IsOwner",
            "This object is mine - I am the one who sends its input. A player owns their own character.");
        Row(card, 200, LabTheme.Green, "IsServer / IsHost",
            "This code is running on the server. Host means server and client at the same time, on one machine.");
        Row(card, 246, LabTheme.Amber, "ServerRpc",
            "A message from a client to the server. \"This is my input.\"");
        Row(card, 292, LabTheme.Amber, "ClientRpc",
            "A message from the server to every client. \"This happened - show it.\"");
        Row(card, 338, LabTheme.Violet, "NetworkVariable<T>",
            "A value the server changes and every client receives automatically.");
        Row(card, 384, LabTheme.Red, "Spawn",
            "Instantiate is not enough. The server calls GetComponent<NetworkObject>().Spawn(), and only then does the object exist for everyone.");
    }

    void Row(Transform card, float y, Color c, string term, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 30);
        LabUI.Label(card, "t", term, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 340, 30);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(388, y, W - 444, 38);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And this is the whole idea, in about fifteen lines", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public class PlayerShoot : NetworkBehaviour\n" +
            "{\n" +
            "    void Update()\n" +
            "    {\n" +
            "        if (!IsOwner) return;                       <color=#97A6BE>// not my player, not my input</color>\n" +
            "        if (FirePressed()) ShootServerRpc(cam.position, cam.forward);\n" +
            "    }\n" +
            "\n" +
            "    [ServerRpc]\n" +
            "    void ShootServerRpc(Vector3 from, Vector3 dir)\n" +
            "    {\n" +
            "        if (ammo <= 0) return;                      <color=#4ADE80>// the SERVER decides, not the client</color>\n" +
            "        ammo--;\n" +
            "        if (Physics.Raycast(from, dir, out var hit, 100f, hitMask)\n" +
            "            && hit.collider.TryGetComponent(out Health h))\n" +
            "            h.TakeDamage(25);                       <color=#4ADE80>// health is a NetworkVariable</color>\n" +
            "\n" +
            "        MuzzleFlashClientRpc();                     <color=#97A6BE>// appearance only</color>\n" +
            "    }\n" +
            "}",
            15, LabTheme.InkMid).At(28, LabUI.CardTop, 1000, 250);

        LabUI.Label(card, "b",
            "<b>Read what the client is allowed to say.</b>  Not \"I killed him\" - only \"I fired, from here, in this " +
            "direction\".\n\n" +
            "Whether there was anything there, whether they had ammunition, and whether they could reach that far " +
            "are all decided on the server. Then the server tells everyone what happened.\n\n" +
            "<b>The client sends input; the server makes the truth.</b>  That one sentence is the spine of every " +
            "multiplayer game.",
            LabTheme.Body, LabTheme.InkMid).At(1060, LabUI.CardTop, W - 1116, 250);
    }
}
