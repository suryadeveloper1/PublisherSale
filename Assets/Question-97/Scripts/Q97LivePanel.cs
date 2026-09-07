using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - the same packets, rendered four ways.</summary>
public class Q97LivePanel : LabPanel
{
    public override string TabName { get { return "Four ways to show it"; } }

    const float TrackW = 1100f;

    readonly Q97Remote _net = new Q97Remote();
    RectTransform _track;
    LabChip _seqChip;
    Text _latLabel, _oooLabel, _received, _dropped, _jumps, _errors, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildCauses();
        Push();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "One remote car, four renderers, the same packets", 0, 0, W, 540);
        LabUI.CardNote(card, "real buffering over a simulated wire");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, TrackW, 220);
        _track = LabUI.NewRect(frame.transform, "T").At(0, 0, TrackW, 220);

        _latLabel = LabUI.Label(card, "ll", "", LabTheme.Caption, LabTheme.InkDim,
                                TextAnchor.UpperLeft, FontStyle.Bold).At(28, 316, 520, 18);
        LabUI.Slider(card, 28, 340, 520, 22, 20f, 400f, _net.LatencyMs, LabTheme.Blue,
                     v => { _net.LatencyMs = Mathf.RoundToInt(v); Push(); });

        _oooLabel = LabUI.Label(card, "ol", "", LabTheme.Caption, LabTheme.InkDim,
                                TextAnchor.UpperLeft, FontStyle.Bold).At(28, 378, 520, 18);
        LabUI.Slider(card, 28, 402, 520, 22, 0f, 50f, _net.OutOfOrderPercent, LabTheme.Red,
                     v => { _net.OutOfOrderPercent = v; Push(); });

        _seqChip = LabUI.Chip(card, "Drop packets that arrive late", 28, 440, 340, 46, LabTheme.Green,
                              () => { _net.RejectOld = !_net.RejectOld; _net.Reset(); Push(); }, 17);
        LabUI.Chip(card, "Reset", 384, 440, 160, 46, LabTheme.InkDim,
                   () => { _net.Reset(); Push(); }, 17).AsAction();

        float bw = 240f;
        _received = Stat(card, 600 + (bw + 12f) * 0f, 316, bw, "SNAPSHOTS RECEIVED", LabTheme.Blue);
        _dropped  = Stat(card, 600 + (bw + 12f) * 1f, 316, bw, "LATE ONES DROPPED",  LabTheme.Green);
        _jumps    = Stat(card, 600 + (bw + 12f) * 2f, 316, bw, "BACKWARD JUMPS",     LabTheme.Red);
        _errors   = Stat(card, 600 + (bw + 12f) * 3f, 316, bw, "EXTRAPOLATION ERROR", LabTheme.Amber);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(600, 440, W - 656, 88);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 28, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    void Push()
    {
        _seqChip.SetSelected(_net.RejectOld);
        _latLabel.text = "ROUND TRIP LATENCY  " + _net.LatencyMs + " ms";
        _oooLabel.text = "PACKETS ARRIVING OUT OF ORDER  " + _net.OutOfOrderPercent.ToString("0") + "%";

        _verdict.text = _net.RejectOld
            ? LabTheme.Tag(LabTheme.Green) + "<b>Late packets are dropped, so nothing jumps backwards.</b></color>  " +
              "The buffered lane is still smooth, and the snap lane is still jerky - because dropping old packets " +
              "fixes the jumping and does nothing at all for the stutter. They are two separate faults."
            : LabTheme.Tag(LabTheme.Red) + "<b>No sequence check.</b></color>  A packet that arrives after a newer " +
              "one is applied anyway, and the car jumps back to where it used to be. That is the \"sometimes jumps " +
              "backwards\" half of the report, and it is one comparison to fix.";
    }

    public override void FixedTick()
    {
        _net.Advance();

        _received.text = _net.Received.ToString();
        _dropped.text = _net.DroppedOld.ToString();
        _jumps.text = _net.BackwardJumps.ToString();
        _jumps.color = _net.BackwardJumps > 0 ? LabTheme.Red : LabTheme.Green;
        _errors.text = _net.ExtrapError.ToString("0.00");
        _errors.color = _net.ExtrapError > 1f ? LabTheme.Red : LabTheme.Amber;

        Draw();
    }

    void Draw()
    {
        BeginPool();

        const float pad = 40f;
        float span = TrackW - pad * 2f;

        Lane(48f,  "THE TRUTH",              LabTheme.InkDim, _net.TruePos,   pad, span);
        Lane(96f,  "SET ON ARRIVAL",         LabTheme.Red,    _net.SnapPos,   pad, span);
        Lane(144f, "BUFFERED, INTERPOLATED", LabTheme.Green,  _net.InterpPos, pad, span);
        Lane(192f, "EXTRAPOLATED",           LabTheme.Amber,  _net.ExtrapPos, pad, span);

        EndPool();
    }

    void Lane(float y, string label, Color c, float pos, float pad, float span)
    {
        var line = PoolBox(_track);
        line.color = LabTheme.Surface2;
        line.raycastTarget = false;
        Place(line.rectTransform, pad, y, span, 2f);

        float x = pad + Mathf.Clamp01((pos + Q97Remote.Limit) / (Q97Remote.Limit * 2f)) * span;

        var dot = PoolBox(_track);
        dot.color = c;
        dot.raycastTarget = false;
        Place(dot.rectTransform, x - 8f, y - 8f, 18f, 18f);

        var t = PoolText(_track);
        t.text = label;
        t.color = c;
        t.fontSize = LabTheme.Caption;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleLeft;
        Place(t.rectTransform, 8f, y - 26f, 260f, 20f);
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    // ---- The five causes ---------------------------------------------------
    void BuildCauses()
    {
        var card = LabUI.Card(Root, "C", "Five things to look at, and the clue is in the question", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "h1", "POSSIBILITY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 44, 340, 18);
        LabUI.Label(card, "h2", "HOW TO CHECK IT, AND THE FIX", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(388, 44, W - 444, 18);
        LabUI.Hairline(card, 28, 66, W - 56);

        Row(card, 76,  LabTheme.Red,    "No interpolation at all",
            "The position is set the moment a packet arrives. At 20 packets a second that looks like 20 FPS.");
        Row(card, 99,  LabTheme.Amber,  "Applied in Update, not buffered",
            "Packets do not arrive on the frame rhythm. Interpolate against render time instead of applying on arrival.");
        Row(card, 122, LabTheme.Violet, "Jumping back = out of order",
            "UDP does not guarantee order. Send a tick number with every state and drop anything older than the last applied.");
        Row(card, 145, LabTheme.Blue,   "Extrapolating too far",
            "A late packet was guessed past, then the truth arrived. Clamp extrapolation to one or two ticks.");
        Row(card, 168, LabTheme.Cyan,   "A Rigidbody on the remote car",
            "Network position and physics both moving the same transform. Make the remote car's body kinematic.");

        LabUI.Label(card, "f",
            "<b>The clue is that your own car is smooth.</b>  Movement and physics are fine - the problem is entirely " +
            "in how received state is shown.",
            LabTheme.Small, LabTheme.InkDim).At(28, 194, W - 56, 20);
    }

    void Row(Transform card, float y, Color c, string what, string how)
    {
        LabUI.Box(card, "d", c).At(28, y + 3, 3, 16);
        LabUI.Label(card, "w", what, 15, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 340, 22);
        LabUI.Label(card, "h", how, 14, LabTheme.InkMid, TextAnchor.UpperLeft).At(388, y, W - 444, 22);
    }
}
