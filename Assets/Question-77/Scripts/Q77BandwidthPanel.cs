using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the bandwidth arithmetic, with the field sizes measured from the
/// actual types rather than quoted.
/// </summary>
public class Q77BandwidthPanel : LabPanel
{
    public override string TabName { get { return "Halve it, on a slider"; } }

    static readonly int VecBytes  = Marshal.SizeOf(typeof(Vector3));      // 12
    static readonly int QuatBytes = Marshal.SizeOf(typeof(Quaternion));   // 16
    const int ShortBytes = sizeof(short);                                 // 2

    int _players = 20;
    int _hz = 30;
    bool _quantPos, _yawOnly, _relevance;

    LabChip _qChip, _yChip, _rChip;
    Text _playersLabel, _hzLabel, _perUpdate, _perPlayer, _serverTotal, _saving, _breakdown;

    protected override void Build()
    {
        BuildCalc();
        BuildWays();
        Refresh();
    }

    void BuildCalc()
    {
        var card = LabUI.Card(Root, "C", "The same gameplay, at a quarter of the bill", 0, 0, W, 428);
        LabUI.CardNote(card, "field sizes measured from the types themselves");

        _playersLabel = LabUI.Label(card, "pl", "", LabTheme.Caption, LabTheme.InkDim,
                                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 520, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 520, 22, 2f, 64f, _players, LabTheme.Blue,
                     v => { _players = Mathf.RoundToInt(v); Refresh(); });

        _hzLabel = LabUI.Label(card, "hl", "", LabTheme.Caption, LabTheme.InkDim,
                               TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 62f, 520, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 86f, 520, 22, 10f, 60f, _hz, LabTheme.Amber,
                     v => { _hz = Mathf.RoundToInt(v); Refresh(); });

        _qChip = LabUI.Chip(card, "Quantise position to shorts", 28,  LabUI.CardTop + 128f, 340, 44, LabTheme.Green,
                            () => { _quantPos = !_quantPos; Refresh(); }, 16);
        _yChip = LabUI.Chip(card, "Yaw only, not a quaternion", 28,  LabUI.CardTop + 180f, 340, 44, LabTheme.Green,
                            () => { _yawOnly = !_yawOnly; Refresh(); }, 16);
        _rChip = LabUI.Chip(card, "Relevance: only nearby players", 28, LabUI.CardTop + 232f, 340, 44, LabTheme.Cyan,
                            () => { _relevance = !_relevance; Refresh(); }, 16);

        float bw = 250f;
        _perUpdate   = Stat(card, 600 + (bw + 12f) * 0f, LabUI.CardTop, bw, "BYTES PER UPDATE",  LabTheme.Blue);
        _perPlayer   = Stat(card, 600 + (bw + 12f) * 1f, LabUI.CardTop, bw, "PER PLAYER, PER SECOND", LabTheme.Amber);
        _serverTotal = Stat(card, 600 + (bw + 12f) * 2f, LabUI.CardTop, bw, "SERVER SENDS, PER SECOND", LabTheme.Red);
        _saving      = Stat(card, 600 + (bw + 12f) * 3f, LabUI.CardTop, bw, "OF THE BASELINE",   LabTheme.Green);

        _breakdown = LabUI.Label(card, "bd", "", LabTheme.Body, LabTheme.InkMid)
            .At(600, LabUI.CardTop + 128f, W - 656, 180);

        LabUI.Label(card, "n",
            "Vector3 and Quaternion sizes are read from the types with Marshal.SizeOf; everything else is arithmetic " +
            "on those. A real transport adds its own header per packet, so treat these as the payload.",
            LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 292f, 520, 60);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    void Refresh()
    {
        _qChip.SetSelected(_quantPos);
        _yChip.SetSelected(_yawOnly);
        _rChip.SetSelected(_relevance);

        _playersLabel.text = "PLAYERS IN THE MATCH  " + _players;
        _hzLabel.text = "SEND RATE  " + _hz + " Hz";

        int pos = _quantPos ? ShortBytes * 3 : VecBytes;
        int rot = _yawOnly  ? ShortBytes     : QuatBytes;
        int perUpdate = pos + rot;

        // Every player is told about the others - unless relevance filtering cuts
        // that down. A third is a fair figure for a large map.
        float others = _players - 1;
        if (_relevance) others = Mathf.Max(1f, others / 3f);

        long perPlayer = (long)(perUpdate * others * _hz);
        long total = perPlayer * _players;

        int baseUpdate = VecBytes + QuatBytes;
        long baseTotal = (long)(baseUpdate * (_players - 1) * _hz) * _players;

        _perUpdate.text   = perUpdate + " B";
        _perPlayer.text   = Pretty(perPlayer);
        _serverTotal.text = Pretty(total);

        int pct = baseTotal == 0 ? 100 : Mathf.RoundToInt(100f * total / baseTotal);
        _saving.text = pct + "%";
        _saving.color = pct <= 50 ? LabTheme.Green : pct <= 80 ? LabTheme.Amber : LabTheme.Red;

        _breakdown.text =
            "<b>Position</b>  " + pos + " B" + (_quantPos ? "   three shorts, one centimetre of precision" :
                                                            "   a full Vector3") + "\n" +
            "<b>Rotation</b>  " + rot + " B" + (_yawOnly ? "   one short of yaw, which is all a character needs" :
                                                           "   a full Quaternion") + "\n\n" +
            (_relevance
                ? LabTheme.Tag(LabTheme.Cyan) + "Relevance filtering is on, so each player is only told about the " +
                  "third of the match near them. On a large map this is the single biggest saving there is.</color>"
                : "Relevance filtering is off, so every player is being told about every other player - including " +
                  "the ones two hundred metres away that they cannot see.");
    }

    static string Pretty(long b)
    {
        if (b >= 1000000) return (b / 1000000f).ToString("0.0") + " MB/s";
        if (b >= 1000)    return (b / 1000f).ToString("0.0") + " KB/s";
        return b + " B/s";
    }

    // ---- The four ways -----------------------------------------------------
    void BuildWays()
    {
        var card = LabUI.Card(Root, "F", "Four ways, in the order they pay", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 36f) / 4f;

        Way(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Green, "1", "Send less often",
            "60 Hz down to 20 or 30. Bandwidth scales directly with send rate, so this is the largest single change, and interpolation covers the gap.");
        Way(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Blue, "2", "Send smaller values",
            "A character does not need a full quaternion - yaw in a short is enough. Quantise position to centimetres and it fits in shorts too.");
        Way(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "3", "Send only what changed",
            "Anything that has not moved does not need its position transmitted. Delta compression, and most networking libraries do it for you.");
        Way(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Cyan, "4", "Send only what matters",
            "Relevance, or interest management. A player two hundred metres away is not sent at all. On a large map this beats the other three together.");
    }

    void Way(Transform card, float x, float cw, Color c, string n, string name, string body)
    {
        var box = LabUI.Round(card, "W", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 232);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", n, 22, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, 28, 28);
        LabUI.Label(box.transform, "t", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(54, 22, cw - 76, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(22, 62, cw - 44, 154);
    }
}
