using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the frame budget as a thing you spend, with the thermal margin
/// worked out. The arithmetic is live; the starting figures are a model.
/// </summary>
public class Q49BudgetPanel : LabPanel
{
    public override string TabName { get { return "Spend the budget"; } }

    static readonly string[] Names = { "Scripts", "Physics", "Rendering (CPU)", "UI", "GPU" };
    static readonly Color[]  Cols  = new Color[5];

    readonly float[] _ms = { 4.5f, 2.0f, 3.5f, 1.5f, 12.0f };
    readonly Text[]  _label = new Text[5];
    readonly Image[] _bar   = new Image[5];

    float _throttle = 0f;                 // percent the clocks drop by once it heats up
    Text _cpuTotal, _frame, _throttleLabel, _verdict;

    protected override void Build()
    {
        Cols[0] = LabTheme.Blue; Cols[1] = LabTheme.Violet; Cols[2] = LabTheme.Cyan;
        Cols[3] = LabTheme.Green; Cols[4] = LabTheme.Amber;

        BuildSliders();
        BuildResult();
        Refresh();
    }

    void BuildSliders()
    {
        var card = LabUI.Card(Root, "S", "16.6 ms is the whole budget. Everything below spends part of it.", 0, 0, W, 452);
        LabUI.CardNote(card, "starting figures are a model - the arithmetic is not");

        for (int i = 0; i < 5; i++)
        {
            int k = i;
            float y = LabUI.CardTop + i * 66f;
            _label[i] = LabUI.Label(card, "l", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(28, y, 300, 18);
            LabUI.Slider(card, 28, y + 22f, 300, 20, 0f, 20f, _ms[i], Cols[i],
                         v => { _ms[k] = v; Refresh(); });

            LabUI.Box(card, "tr", LabTheme.Surface2).At(360, y + 20f, 700, 24);
            _bar[i] = LabUI.Box(card, "b", Cols[i]).At(360, y + 20f, 10, 24);
        }

        // the 16.6 ms mark, on the same scale as the bars
        LabUI.Box(card, "mk", LabTheme.Red.A(0.7f)).At(360 + 700f * (16.6f / 20f), LabUI.CardTop - 6f, 2, 340);
        LabUI.Label(card, "mkl", "16.6 ms", LabTheme.Caption, LabTheme.Red)
            .At(360 + 700f * (16.6f / 20f) + 8f, LabUI.CardTop - 8f, 120, 20);

        LabUI.Label(card, "b",
            "<b>CPU and GPU are separate budgets</b>, spent in parallel - which is question 33 again. The first four " +
            "rows add up on the CPU. The fifth is the GPU, on its own.\n\n" +
            "So the frame is as long as the larger of the two, and reducing the smaller one does nothing at all.\n\n" +
            "Drag the sliders until you can see which side you would actually be working on.",
            LabTheme.Body, LabTheme.InkMid).At(1100, LabUI.CardTop, W - 1156, 260);
    }

    void BuildResult()
    {
        var card = LabUI.Card(Root, "R", "And then the phone gets warm", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        _throttleLabel = LabUI.Label(card, "tk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 560, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 560, 22, 0f, 40f, _throttle, LabTheme.Red,
                     v => { _throttle = v; Refresh(); });

        float bw = (W - 56f - 620f - 12f) / 2f;

        LabUI.Label(card, "ck", "CPU TOTAL", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(620, LabUI.CardTop, bw, 18);
        _cpuTotal = LabUI.Label(card, "c", "", 44, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(620, LabUI.CardTop + 22f, bw, 58);

        LabUI.Label(card, "fk", "FRAME, AFTER THROTTLING", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(620 + bw + 12f, LabUI.CardTop, bw, 18);
        _frame = LabUI.Label(card, "f", "", 44, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(620 + bw + 12f, LabUI.CardTop + 22f, bw, 58);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(28, LabUI.CardTop + 92f, W - 84, 130);
    }

    void Refresh()
    {
        float cpu = 0f;
        for (int i = 0; i < 4; i++) cpu += _ms[i];
        float gpu = _ms[4];

        for (int i = 0; i < 5; i++)
        {
            _label[i].text = Names[i].ToUpperInvariant() + "   " + _ms[i].ToString("0.0") + " ms";
            float y = LabUI.CardTop + i * 66f;
            _bar[i].At(360, y + 20f, Mathf.Max(10f, 700f * Mathf.Clamp01(_ms[i] / 20f)), 24);
        }

        float cold = Mathf.Max(cpu, gpu);
        float factor = 1f / Mathf.Max(0.4f, 1f - _throttle / 100f);
        float hot = cold * factor;

        _throttleLabel.text = "AFTER TEN MINUTES, CLOCKS DROP BY   " + _throttle.ToString("0") + "%";
        _cpuTotal.text = cpu.ToString("0.0") + " ms";
        _cpuTotal.color = cpu > gpu ? LabTheme.Red : LabTheme.Blue;
        _frame.text = hot.ToString("0.0") + " ms";
        _frame.color = hot <= 16.6f ? LabTheme.Green : hot <= 33.3f ? LabTheme.Amber : LabTheme.Red;

        string bound = cpu > gpu + 0.5f ? "CPU bound" : gpu > cpu + 0.5f ? "GPU bound" : "balanced";

        _verdict.text =
            "Cold, the frame is <b>" + cold.ToString("0.0") + " ms</b> and you are <b>" + bound + "</b>. Warm, it is " +
            "<b>" + hot.ToString("0.0") + " ms</b>, which is " + (hot <= 16.6f ? "still inside 60 FPS" :
            hot <= 33.3f ? "30 FPS territory" : "below 30 FPS") + ".\n\n" +
            (hot > 16.6f && cold <= 16.6f
                ? LabTheme.Tag(LabTheme.Red) + "<b>And this is the mobile-only trap.</b></color>  It hit 60 in the " +
                  "first two minutes and does not hold it. A thirty-second test would have passed. This is why " +
                  "mobile testing means ten minutes of actual play, and why filling the budget to 16.6 is the wrong " +
                  "target - aim for 13 to 14 and keep the difference as thermal headroom."
                : hot <= 16.6f && _throttle > 15f
                ? LabTheme.Tag(LabTheme.Green) + "<b>Holds up warm.</b></color>  That is the state to ship in: it " +
                  "still fits after the clocks drop, so the frame rate players see in minute ten is the one you " +
                  "measured."
                : "Move the throttle slider up. A mid-range phone loses somewhere between 15 and 30 percent of its " +
                  "clocks after a few minutes of sustained load, and that is not a fault - it is the design.");
    }
}
