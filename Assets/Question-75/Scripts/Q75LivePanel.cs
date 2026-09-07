using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - prediction and reconciliation running, with the latency and the
/// packet loss on sliders.
/// </summary>
public class Q75LivePanel : LabPanel
{
    public override string TabName { get { return "Watch it reconcile"; } }

    const float TrackW = 1100f;

    readonly Q75Net _net = new Q75Net();
    RectTransform _track;
    LabChip _predictChip;
    Text _latLabel, _lossLabel, _rtt, _corr, _resim, _right, _gap, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildThree();
        Push();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "One player, moving, with the server a hundred milliseconds away", 0, 0, W, 540);
        LabUI.CardNote(card, "a real prediction loop over a simulated wire");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, TrackW, 168);
        _track = LabUI.NewRect(frame.transform, "T").At(0, 0, TrackW, 168);

        Key(card, 28,   256, LabTheme.Green,  "what the player sees  (predicted)");
        Key(card, 388,  256, LabTheme.Blue,   "the server's truth");
        Key(card, 688,  256, LabTheme.Amber,  "the same client with prediction off");

        _latLabel = LabUI.Label(card, "ll", "", LabTheme.Caption, LabTheme.InkDim,
                                TextAnchor.UpperLeft, FontStyle.Bold).At(28, 296, 520, 18);
        LabUI.Slider(card, 28, 320, 520, 22, 0f, 400f, _net.LatencyMs, LabTheme.Blue,
                     v => { _net.LatencyMs = Mathf.RoundToInt(v); Push(); });

        _lossLabel = LabUI.Label(card, "pl", "", LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(28, 358, 520, 18);
        LabUI.Slider(card, 28, 382, 520, 22, 0f, 25f, _net.LossPercent, LabTheme.Red,
                     v => { _net.LossPercent = v; Push(); });

        _predictChip = LabUI.Chip(card, "Client-side prediction", 28, 420, 300, 44, LabTheme.Green, Toggle, 17);
        LabUI.Chip(card, "Reset", 344, 420, 140, 44, LabTheme.InkDim, () => { _net.Reset(); Push(); }, 17).AsAction();

        float bw = 240f;
        _rtt   = Stat(card, 600 + (bw + 12f) * 0f, 296, bw, "ROUND TRIP",       LabTheme.Blue);
        _corr  = Stat(card, 600 + (bw + 12f) * 1f, 296, bw, "CORRECTIONS",      LabTheme.Amber);
        _resim = Stat(card, 600 + (bw + 12f) * 2f, 296, bw, "TICKS RE-SIMULATED", LabTheme.Violet);
        _right = Stat(card, 600 + (bw + 12f) * 3f, 296, bw, "PREDICTION RIGHT", LabTheme.Green);
        _gap   = Stat(card, 600 + (bw + 12f) * 4f, 296, bw, "CLIENT-SERVER GAP", LabTheme.Cyan);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(600, 420, W - 656, 100);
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

    void Toggle()
    {
        _net.Predict = !_net.Predict;
        _net.Reset();
        Push();
    }

    void Push()
    {
        _predictChip.SetSelected(_net.Predict);
        _latLabel.text  = "ROUND TRIP LATENCY  " + _net.LatencyMs + " ms";
        _lossLabel.text = "PACKET LOSS  " + _net.LossPercent.ToString("0") + "%";

        _verdict.text = _net.Predict
            ? LabTheme.Tag(LabTheme.Green) + "<b>Green moves the moment the input happens.</b></color>  Blue is the " +
              "same movement, arriving late, because that is how long the truth takes to come back. Raise the " +
              "latency and green does not care - the felt lag is zero at any ping.\n\n" +
              "Now raise packet loss. Inputs go missing, so the server's answer stops matching what the client " +
              "guessed, and the corrections counter starts moving."
            : LabTheme.Tag(LabTheme.Amber) + "<b>Prediction off.</b></color>  The client now shows only what the " +
              "server has confirmed, so the marker moves a full round trip after the input. At 120 ms that is what " +
              "players describe as soggy movement; at 250 ms aiming is impossible.\n\n" +
              "Turn it back on and the same movement becomes immediate - with the authority unchanged.";
    }

    public override void FixedTick()
    {
        _net.Advance();

        _rtt.text   = _net.LatencyMs + " ms";
        _corr.text  = _net.Corrections.ToString();
        _resim.text = _net.ResimTicks.ToString();
        _right.text = _net.RightPercent.ToString("0") + "%";
        _right.color = _net.RightPercent > 95f ? LabTheme.Green : LabTheme.Amber;
        _gap.text   = _net.Gap.ToString("0.00");

        Draw();
    }

    void Draw()
    {
        BeginPool();

        const float pad = 40f;
        float span = TrackW - pad * 2f;

        Lane(60f,  "CLIENT", LabTheme.Green,  _net.ClientPos, pad, span);
        Lane(100f, "SERVER", LabTheme.Blue,   _net.ServerPos, pad, span);
        Lane(140f, "NO PREDICTION", LabTheme.Amber, _net.NoPredictPos, pad, span);

        EndPool();
    }

    void Lane(float y, string label, Color c, float pos, float pad, float span)
    {
        var line = PoolBox(_track);
        line.color = LabTheme.Surface2;
        line.raycastTarget = false;
        Place(line.rectTransform, pad, y, span, 2f);

        float x = pad + (pos + Q75Net.Limit) / (Q75Net.Limit * 2f) * span;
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
        Place(t.rectTransform, 8f, y - 10f, 200f, 20f);
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    // ---- The three words ---------------------------------------------------
    void BuildThree()
    {
        var card = LabUI.Card(Root, "T", "Three words, three different jobs", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Word(card, 28, cw, LabTheme.Green, "Prediction",
             "On your own player. Move the instant the input happens; do not wait for anybody.");
        Word(card, 28 + cw + 12f, cw, LabTheme.Violet, "Reconciliation",
             "When the truth arrives, correct the guess - then replay every input since that tick, in one frame.");
        Word(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Blue, "Interpolation",
             "On everyone else. No prediction for them: show them deliberately a little behind, and smooth between the updates you have.");
    }

    void Word(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "W", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 118);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 16, cw - 44, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 50, cw - 44, 58);
    }
}
