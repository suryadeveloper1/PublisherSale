using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the validation itself, as switchable conditions running through a
/// real check, so "the server decides" stops being an abstraction.
/// </summary>
public class Q74AuthorityPanel : LabPanel
{
    public override string TabName { get { return "The server decides"; } }

    bool _hasAmmo = true, _inRange = true, _enemyThere = true;
    LabChip _ammoChip, _rangeChip, _enemyChip;
    Text _claim, _decision, _clients;

    protected override void Build()
    {
        BuildCheck();
        BuildAnswer();
        Refresh();
    }

    void BuildCheck()
    {
        var card = LabUI.Card(Root, "C", "A client claims a kill. The server is not obliged to agree.", 0, 0, W, 428);

        _ammoChip  = LabUI.Chip(card, "Had ammunition",     28,  LabUI.CardTop, 250, 44, LabTheme.Green,
                                () => { _hasAmmo = !_hasAmmo; Refresh(); }, 17);
        _rangeChip = LabUI.Chip(card, "Within range",       290, LabUI.CardTop, 250, 44, LabTheme.Green,
                                () => { _inRange = !_inRange; Refresh(); }, 17);
        _enemyChip = LabUI.Chip(card, "Enemy actually there", 552, LabUI.CardTop, 280, 44, LabTheme.Green,
                                () => { _enemyThere = !_enemyThere; Refresh(); }, 17);

        LabUI.Label(card, "k1", "WHAT THE CLIENT IS ALLOWED TO SAY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 68f, 560, 18);
        _claim = LabUI.Label(card, "claim", "", 19, LabTheme.Blue, TextAnchor.UpperLeft).At(28, LabUI.CardTop + 92f, 560, 90);

        LabUI.Label(card, "k2", "WHAT THE SERVER WORKS OUT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(620, LabUI.CardTop + 68f, 560, 18);
        _decision = LabUI.Label(card, "dec", "", 19, LabTheme.Green, TextAnchor.UpperLeft).At(620, LabUI.CardTop + 92f, 560, 130);

        LabUI.Label(card, "k3", "AND WHAT EVERY CLIENT THEN SEES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(1240, LabUI.CardTop + 68f, W - 1296, 18);
        _clients = LabUI.Label(card, "cli", "", 18, LabTheme.InkMid, TextAnchor.UpperLeft)
            .At(1240, LabUI.CardTop + 92f, W - 1296, 160);

        LabUI.Label(card, "n",
            "<b>Notice that the claim never changes.</b>  Whatever the conditions are, the client sends exactly the " +
            "same message - a position and a direction. It has no way to assert a result, which is precisely why a " +
            "modified client cannot invent one.",
            LabTheme.Body, LabTheme.InkMid).At(28, 320, 1180, 90);
    }

    void Refresh()
    {
        _ammoChip.SetSelected(_hasAmmo);
        _rangeChip.SetSelected(_inRange);
        _enemyChip.SetSelected(_enemyThere);

        _claim.text = "ShootServerRpc(from: (12.4, 1.7, -3.1),\n                      dir: (0.0, 0.0, 1.0))\n\n" +
                      "and nothing else.";

        bool ok = _hasAmmo && _inRange && _enemyThere;
        string why =
            !_hasAmmo   ? "ammo is 0 on the server, so the shot never happens" :
            !_inRange   ? "the raycast runs out at 100 metres and finds nothing" :
            !_enemyThere ? "the raycast hits nothing with a Health component" :
                          "ammo spent, raycast hit, 25 damage applied to a NetworkVariable";

        _decision.text = (ok ? LabTheme.Tag(LabTheme.Green) + "<b>ACCEPTED</b></color>\n\n"
                             : LabTheme.Tag(LabTheme.Red) + "<b>REJECTED</b></color>\n\n") + why + ".";
        _decision.color = ok ? LabTheme.Green : LabTheme.Red;

        _clients.text = ok
            ? "Health drops on every machine, because the server changed a NetworkVariable and it replicates.\n\n" +
              "A muzzle flash plays everywhere via ClientRpc - appearance only, and it would have played anyway."
            : "Nothing changes. The shooter may briefly have seen their own muzzle flash, because that is local " +
              "and harmless.\n\n" +
              "No health moved anywhere, because the server never changed anything. The claim simply had no effect.";
    }

    void BuildAnswer()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "M", "The mistake that costs a rewrite", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Building the single-player game and adding multiplayer afterwards.</b>  It is nearly always a " +
            "rewrite rather than an addition.\n\n" +
            "The reason is concrete: single-player code writes <b>enemy.health -= 10</b> wherever it happens to be " +
            "convenient, and multiplayer needs every change to state to pass through one place that can be " +
            "replicated and validated.\n\n" +
            "So if multiplayer is even a distant plan, adopt one rule now: <b>gameplay state changes in one place, " +
            "and input and presentation stay separate from it.</b>  That costs nothing today and saves the rewrite.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "Q", "Say it in this order", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b, "q",
            "\"A dedicated server is the safest model because the truth lives in one place, at the cost of hosting. " +
            "A host - a listen server - makes one player the server, which is the practical answer for co-op, though " +
            "the host always has the advantage of zero ping. Peer-to-peer has no authority at all, so I avoid it for " +
            "anything competitive.\n\n" +
            "<b>Server authoritative in code means the client never sends a result, only its input</b> - not \"I " +
            "killed him\" but \"I fired in this direction\" - and ammunition, range and damage are all decided on the " +
            "server. On the client I play the things that only affect appearance immediately, so the game still " +
            "feels responsive.\"",
            18, LabTheme.Green).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
