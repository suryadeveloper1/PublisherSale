using UnityEngine;

/// <summary>Section 2 - state against event, which is the whole of the first half.</summary>
public class Q77StatePanel : LabPanel
{
    public override string TabName { get { return "State, or event"; } }

    protected override void Build()
    {
        BuildTable();
        BuildCode();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "A NetworkVariable is a condition. An RPC is something that happened.", 0, 0, W, 428);

        float col = (W - 56f - 360f - 24f) / 2f;
        LabUI.Label(card, "h2", "NETWORKVARIABLE", LabTheme.Caption, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(388, LabUI.CardTop, col, 18);
        LabUI.Label(card, "h3", "RPC", LabTheme.Caption, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(388 + col + 24f, LabUI.CardTop, col, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 110, col, "What it is",
            "A value that stays in sync on its own.",
            "A message that runs once.");

        Row(card, 172, col, "A player who joins late",
            "Gets the right value immediately.",
            "Gets nothing. The event has already been and gone.");

        Row(card, 250, col, "How often it goes",
            "Only when the value changes.",
            "One packet per call.");

        Row(card, 312, col, "Use it for",
            "Health, ammo, score, team, alive or dead, current weapon.",
            "Firing, an explosion, an emote, \"the match has started\".");

        Row(card, 380, col, "And the usual mistake",
            "Putting position in one. That is what NetworkTransform is for.",
            "Sending one every frame - sixty packets a second, per player.");
    }

    void Row(Transform card, float y, float col, string label, string a, string b)
    {
        LabUI.Label(card, "l", label, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 340, 44);
        LabUI.Label(card, "a", a, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(388, y, col, 60);
        LabUI.Label(card, "b", b, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(388 + col + 24f, y, col, 60);
    }

    void BuildCode()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "S", "State - written by the server, read by everyone", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(a, "code",
            "public NetworkVariable<int> Health = new(100,\n" +
            "    NetworkVariableReadPermission.Everyone,\n" +
            "    NetworkVariableWritePermission.Server);\n" +
            "\n" +
            "public override void OnNetworkSpawn()\n" +
            "{\n" +
            "    Health.OnValueChanged += (old, now) =>\n" +
            "        healthBar.fillAmount = now / 100f;\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 180);
        LabUI.Label(a, "b",
            "The write permission is the authority model expressed as a line of code: nobody but the server can " +
            "change this, no matter what a client sends.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 190f, cw - 56, 62);

        var b = LabUI.Card(Root, "E", "Event - once, for whoever is here", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "code",
            "[ClientRpc]\n" +
            "void ExplodeClientRpc(Vector3 pos)\n" +
            "{\n" +
            "    Instantiate(explosionVfx, pos, Quaternion.identity);\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 110);
        LabUI.Label(b, "b",
            "<b>Telling a late joiner about an explosion from thirty seconds ago would be strange</b>, which is " +
            "exactly why it is an RPC rather than a variable.\n\n" +
            "That is the test to apply: <b>would someone joining now need to know this?</b>  If yes, it is state. If " +
            "not, it is an event.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 122f, cw - 56, 130);
    }
}
