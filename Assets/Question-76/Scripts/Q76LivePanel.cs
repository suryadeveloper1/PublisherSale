using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - you aim at the past, and the server has to go back there to check.
/// </summary>
public class Q76LivePanel : LabPanel
{
    public override string TabName { get { return "Aiming at the past"; } }

    const float TrackW = 1100f;

    readonly Q76Net _net = new Q76Net();
    RectTransform _track;
    Text _latLabel, _interpLabel, _rewind, _comp, _nocomp, _buffered, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildTable();
        Push();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "The target, where it is, and where you are shooting at it", 0, 0, W, 540);
        LabUI.CardNote(card, "a real interpolation buffer and a real rewind");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, TrackW, 178);
        _track = LabUI.NewRect(frame.transform, "T").At(0, 0, TrackW, 178);

        Key(card, 28,  266, LabTheme.Blue,   "where the target really is, now");
        Key(card, 360, 266, LabTheme.Green,  "where you see it  (interpolated, behind)");
        Key(card, 740, 266, LabTheme.Amber,  "where the server rewound to for your shot");

        _latLabel = LabUI.Label(card, "ll", "", LabTheme.Caption, LabTheme.InkDim,
                                TextAnchor.UpperLeft, FontStyle.Bold).At(28, 306, 520, 18);
        LabUI.Slider(card, 28, 330, 520, 22, 20f, 400f, _net.LatencyMs, LabTheme.Blue,
                     v => { _net.LatencyMs = Mathf.RoundToInt(v); _net.Reset(); Push(); });

        _interpLabel = LabUI.Label(card, "il", "", LabTheme.Caption, LabTheme.InkDim,
                                   TextAnchor.UpperLeft, FontStyle.Bold).At(28, 368, 520, 18);
        LabUI.Slider(card, 28, 392, 520, 22, 0f, 250f, _net.InterpMs, LabTheme.Green,
                     v => { _net.InterpMs = Mathf.RoundToInt(v); _net.Reset(); Push(); });

        LabUI.Chip(card, "Reset the counters", 28, 430, 260, 44, LabTheme.InkDim,
                   () => { _net.Reset(); Push(); }, 17).AsAction();

        float bw = 250f;
        _rewind   = Stat(card, 600 + (bw + 12f) * 0f, 306, bw, "SERVER REWINDS BY", LabTheme.Amber);
        _comp     = Stat(card, 600 + (bw + 12f) * 1f, 306, bw, "HITS, COMPENSATED", LabTheme.Green);
        _nocomp   = Stat(card, 600 + (bw + 12f) * 2f, 306, bw, "HITS, WITHOUT IT",  LabTheme.Red);
        _buffered = Stat(card, 600 + (bw + 12f) * 3f, 306, bw, "SNAPSHOTS BUFFERED", LabTheme.Cyan);

        _verdict = LabUI.Label(card, "v",
            "<b>The shooter aims perfectly, every time.</b>  The crosshair is exactly on the target as they see it - " +
            "so every miss below is caused by the network alone, not by aim.\n\n" +
            "Without compensation the server checks against where the target is <b>now</b>, and by then it has " +
            "moved. With compensation it winds the clock back by half a round trip plus the interpolation delay " +
            "and checks there instead. Raise the latency and watch the two numbers separate.",
            LabTheme.Body, LabTheme.InkMid).At(600, 430, W - 656, 96);
    }

    void Key(Transform card, float x, float y, Color c, string text)
    {
        LabUI.Round(card, "k", c, 4).At(x, y + 4, 12, 12);
        LabUI.Label(card, "t", text, LabTheme.Small, LabTheme.InkDim).At(x + 20f, y, 360, 22);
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
        _latLabel.text    = "ROUND TRIP LATENCY  " + _net.LatencyMs + " ms";
        _interpLabel.text = "INTERPOLATION DELAY  " + _net.InterpMs + " ms";
    }

    public override void FixedTick()
    {
        _net.Advance();

        _rewind.text   = _net.LastRewindMs + " ms";
        _comp.text     = _net.HitsWithComp + "  (" + _net.CompPercent.ToString("0") + "%)";
        _nocomp.text   = _net.HitsWithout + "  (" + _net.NoCompPercent.ToString("0") + "%)";
        _buffered.text = _net.SnapshotsBuffered.ToString();

        Draw();
    }

    void Draw()
    {
        BeginPool();

        const float pad = 40f;
        float span = TrackW - pad * 2f;

        Lane(60f,  "SERVER, NOW", LabTheme.Blue,  _net.TruePos,   pad, span);
        Lane(104f, "WHAT YOU SEE", LabTheme.Green, _net.SeenPos,  pad, span);
        Lane(148f, "REWOUND TO",  LabTheme.Amber, _net.RewindPos, pad, span);

        EndPool();
    }

    void Lane(float y, string label, Color c, float pos, float pad, float span)
    {
        var line = PoolBox(_track);
        line.color = LabTheme.Surface2;
        line.raycastTarget = false;
        Place(line.rectTransform, pad, y, span, 2f);

        float x = pad + (pos + 6f) / 12f * span;

        var box = PoolBox(_track);                       // the hitbox, to scale
        box.color = c.A(0.22f);
        box.raycastTarget = false;
        float half = Q76Net.HitboxHalfWidth / 12f * span;
        Place(box.rectTransform, x - half, y - 12f, half * 2f, 24f);

        var dot = PoolBox(_track);
        dot.color = c;
        dot.raycastTarget = false;
        Place(dot.rectTransform, x - 6f, y - 6f, 14f, 14f);

        var t = PoolText(_track);
        t.text = label;
        t.color = c;
        t.fontSize = LabTheme.Caption;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleLeft;
        Place(t.rectTransform, 8f, y - 26f, 220f, 20f);
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    // ---- The three techniques ---------------------------------------------
    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Three techniques, and what each one costs", 0, 564, W, 216);

        LabUI.Label(card, "h1", "TECHNIQUE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 56, 300, 18);
        LabUI.Label(card, "h2", "WHAT IT DOES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, 56, 620, 18);
        LabUI.Label(card, "h3", "AND WHAT IT COSTS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(988, 56, W - 1044, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 92, LabTheme.Green, "Interpolation",
            "Show other players deliberately about 100 ms behind, and blend between the updates you have.",
            "They look smooth, and slightly old. Every game does this.");
        Row(card, 142, LabTheme.Amber, "Extrapolation",
            "If a packet is late, guess where they were going and keep moving them.",
            "A sudden turn produces rubber-banding. Worth one or two ticks, no more.");
        Row(card, 192, LabTheme.Violet, "Lag compensation",
            "The server keeps a short history of every player's position and rewinds to the moment the shooter saw.",
            "Memory and CPU on the server - and the player behind cover sometimes dies anyway.");
    }

    void Row(Transform card, float y, Color c, string name, string what, string cost)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 34);
        LabUI.Label(card, "n", name, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 40);
        LabUI.Label(card, "w", what, 15, LabTheme.Ink,    TextAnchor.UpperLeft).At(348, y, 620, 44);
        LabUI.Label(card, "c", cost, 15, LabTheme.InkMid, TextAnchor.UpperLeft).At(988, y, W - 1044, 44);
    }
}
