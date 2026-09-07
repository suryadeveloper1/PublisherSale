using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - the speed hack, and the check that stops it completely.</summary>
public class Q78GuardPanel : LabPanel
{
    public override string TabName { get { return "Stop the teleport"; } }

    const float TrackW = 1100f;

    readonly Q78Guard _guard = new Q78Guard();
    RectTransform _track;
    LabChip _snapChip;
    Text _multLabel, _accepted, _rejected, _allowed, _claimed, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildTable();
        Push();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "A client that moves too far, and a server that will not have it", 0, 0, W, 540);
        LabUI.CardNote(card, "the real check, running every tick");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, TrackW, 130);
        _track = LabUI.NewRect(frame.transform, "T").At(0, 0, TrackW, 130);

        Key(card, 28,  218, LabTheme.Red,   "what the client claims");
        Key(card, 388, 218, LabTheme.Green, "what the server accepts");

        _multLabel = LabUI.Label(card, "ml", "", LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(28, 258, 520, 18);
        LabUI.Slider(card, 28, 282, 520, 22, 1f, 6f, _guard.CheatMultiplier, LabTheme.Red,
                     v => { _guard.CheatMultiplier = v; Push(); });

        LabUI.Chip(card, "Teleport 4.5 metres", 28, 320, 280, 44, LabTheme.Red,
                   () => _guard.Teleport(), 17).AsAction();
        _snapChip = LabUI.Chip(card, "Server corrects the client", 324, 320, 300, 44, LabTheme.Green,
                               () => { _guard.SnapBack = !_guard.SnapBack; Push(); }, 17);
        LabUI.Chip(card, "Reset", 28, 376, 140, 44, LabTheme.InkDim,
                   () => { _guard.Reset(); Push(); }, 17).AsAction();

        float bw = 250f;
        _accepted = Stat(card, 700 + (bw + 12f) * 0f, 258, bw, "MOVES ACCEPTED", LabTheme.Green);
        _rejected = Stat(card, 700 + (bw + 12f) * 1f, 258, bw, "MOVES REJECTED", LabTheme.Red);
        _allowed  = Stat(card, 700 + (bw + 12f) * 2f, 258, bw, "ALLOWED PER TICK", LabTheme.Blue);
        _claimed  = Stat(card, 700 + (bw + 12f) * 3f, 258, bw, "LAST CLAIM",      LabTheme.Amber);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 430, W - 84, 96);
    }

    void Key(Transform card, float x, float y, Color c, string text)
    {
        LabUI.Round(card, "k", c, 4).At(x, y + 4, 12, 12);
        LabUI.Label(card, "t", text, LabTheme.Small, LabTheme.InkDim).At(x + 20f, y, 340, 22);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    void Push()
    {
        _snapChip.SetSelected(_guard.SnapBack);
        _multLabel.text = "CLIENT MOVES AT  " + _guard.CheatMultiplier.ToString("0.0") + "x  THE ALLOWED SPEED";

        _verdict.text = _guard.CheatMultiplier <= 1.1f
            ? LabTheme.Tag(LabTheme.Green) + "<b>An honest client.</b></color>  Every claim is inside what the " +
              "server thinks is possible, so nothing is rejected. Note the fifteen per cent of slack in the check - " +
              "it is there so a player on a bad connection is not punished for being unlucky."
            : LabTheme.Tag(LabTheme.Red) + "<b>A modified client.</b></color>  Every claim asks to have moved " +
              "further than the maximum speed allows in one tick, so the server refuses it and sends back the " +
              "position it is prepared to stand behind. The cheat has no effect at all - and the same single check " +
              "stops teleporting too.\n\n" +
              "<b>Reject, do not kick.</b>  A dropped packet or a lag spike can look like this for a moment, and " +
              "kicking on it would remove honest players.";
    }

    public override void FixedTick()
    {
        _guard.Advance();

        _accepted.text = _guard.Accepted.ToString();
        _rejected.text = _guard.Rejected + "  (" + _guard.RejectPercent.ToString("0") + "%)";
        _allowed.text  = _guard.LastAllowed.ToString("0.000") + " m";
        _claimed.text  = _guard.LastClaimed.ToString("0.000") + " m";
        _claimed.color = _guard.LastWasRejected ? LabTheme.Red : LabTheme.Green;

        Draw();
    }

    void Draw()
    {
        BeginPool();

        const float pad = 40f;
        float span = TrackW - pad * 2f;

        Lane(50f, "CLIENT SAYS",   LabTheme.Red,   _guard.ClientPos, pad, span);
        Lane(96f, "SERVER ACCEPTS", LabTheme.Green, _guard.ServerPos, pad, span);

        EndPool();
    }

    void Lane(float y, string label, Color c, float pos, float pad, float span)
    {
        var line = PoolBox(_track);
        line.color = LabTheme.Surface2;
        line.raycastTarget = false;
        Place(line.rectTransform, pad, y, span, 2f);

        float x = pad + (pos + Q78Guard.Limit) / (Q78Guard.Limit * 2f) * span;
        var dot = PoolBox(_track);
        dot.color = c;
        dot.raycastTarget = false;
        Place(dot.rectTransform, x - 7f, y - 7f, 16f, 16f);

        var t = PoolText(_track);
        t.text = label;
        t.color = c;
        t.fontSize = LabTheme.Caption;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleLeft;
        Place(t.rectTransform, 8f, y - 24f, 220f, 20f);
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    // ---- Four cheats -------------------------------------------------------
    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four cheats, and how much of each you can actually stop", 0, 564, W, 216);

        LabUI.Label(card, "h1", "CHEAT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 56, 300, 18);
        LabUI.Label(card, "h2", "HOW IT WORKS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, 56, 420, 18);
        LabUI.Label(card, "h3", "WHAT YOU CAN DO", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(788, 56, W - 844, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 90,  LabTheme.Green, "Speed hack, teleport", "The position in memory is edited directly.",
            "Stopped completely - the server checks each move was possible.");
        Row(card, 122, LabTheme.Green, "Infinite coins", "The client sends \"give me 999 coins\".",
            "Stopped completely - currency is decided on the server and the client only displays it.");
        Row(card, 154, LabTheme.Red, "Aimbot", "The screen is read and the mouse is moved by a program.",
            "Not completely. The input looks legitimate; statistics and reports find it.");
        Row(card, 186, LabTheme.Amber, "Wallhack, ESP", "The client already has data it should never have seen.",
            "Largely - do not send distant or hidden players at all.");
    }

    void Row(Transform card, float y, Color c, string cheat, string how, string can)
    {
        LabUI.Box(card, "d", c).At(28, y + 3, 3, 20);
        LabUI.Label(card, "c", cheat, 16, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 26);
        LabUI.Label(card, "h", how, 15, LabTheme.Ink,    TextAnchor.UpperLeft).At(348, y, 420, 26);
        LabUI.Label(card, "w", can, 15, LabTheme.InkMid, TextAnchor.UpperLeft).At(788, y, W - 844, 26);
    }
}
