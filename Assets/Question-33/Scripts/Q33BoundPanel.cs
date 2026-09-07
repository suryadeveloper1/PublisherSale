using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the model, and then this scene's own frame time with a real CPU
/// load you can add to it.
/// </summary>
public class Q33BoundPanel : LabPanel
{
    public override string TabName { get { return "Whoever is slower wins"; } }

    const float BarW = 820f;

    float _cpu = 38f, _gpu = 14f;
    int   _burn;
    double _sink;                      // stops the burn loop being optimised away

    Image _cpuBar, _gpuBar, _cpuWait, _gpuWait;
    Text  _cpuLabel, _gpuLabel, _frame, _verdict;
    Text  _liveMs, _liveFps, _burnLabel;
    float _smoothed;

    protected override void Build()
    {
        BuildModel();
        BuildLive();
        Refresh();
    }

    // ---- The model ---------------------------------------------------------
    void BuildModel()
    {
        var card = LabUI.Card(Root, "M", "A frame is as long as the slower of the two, and no shorter", 0, 0, W, 428);

        _cpuLabel = LabUI.Label(card, "ck", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 400, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 400, 22, 2f, 50f, _cpu, LabTheme.Blue,
                     v => { _cpu = v; Refresh(); });

        _gpuLabel = LabUI.Label(card, "gk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(460, LabUI.CardTop, 400, 18);
        LabUI.Slider(card, 460, LabUI.CardTop + 24f, 400, 22, 2f, 50f, _gpu, LabTheme.Amber,
                     v => { _gpu = v; Refresh(); });

        // CPU track
        LabUI.Label(card, "c1", "CPU", 20, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 76f, 90, 26);
        LabUI.Box(card, "ct", LabTheme.Surface2).At(120, LabUI.CardTop + 78f, BarW, 34);
        _cpuBar  = LabUI.Box(card, "cb", LabTheme.Blue).At(120, LabUI.CardTop + 78f, 10, 34);
        _cpuWait = LabUI.Box(card, "cw", LabTheme.Line).At(120, LabUI.CardTop + 78f, 0, 34);

        // GPU track
        LabUI.Label(card, "g1", "GPU", 20, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 130f, 90, 26);
        LabUI.Box(card, "gt", LabTheme.Surface2).At(120, LabUI.CardTop + 132f, BarW, 34);
        _gpuBar  = LabUI.Box(card, "gb", LabTheme.Amber).At(120, LabUI.CardTop + 132f, 10, 34);
        _gpuWait = LabUI.Box(card, "gw", LabTheme.Line).At(120, LabUI.CardTop + 132f, 0, 34);

        // budget marks
        Mark(card, 16.6f, "16.6 ms   60 FPS", LabTheme.Green);
        Mark(card, 33.3f, "33.3 ms   30 FPS", LabTheme.Amber);

        _frame = LabUI.Label(card, "f", "", 34, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 212f, 700, 44);
        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(28, LabUI.CardTop + 262f, 830, 90);

        LabUI.Label(card, "why",
            "<b>Why this is the first question, not a detail</b>\n\n" +
            "The two run in parallel. The frame ends when both are done, so the frame time is the larger of the two " +
            "and the smaller one spends the difference waiting.\n\n" +
            "Which means optimising the shorter side changes the frame time by <b>exactly zero</b>. Drag the shorter " +
            "slider down to 2 ms and watch the frame time not move.\n\n" +
            "People lose whole days to this. It is why the answer to \"the game is slow\" is never a fix - it is a " +
            "measurement.",
            LabTheme.Body, LabTheme.InkMid).At(900, LabUI.CardTop, W - 956, 340);
    }

    void Mark(Transform card, float ms, string label, Color c)
    {
        float x = 120f + BarW * (ms / 50f);
        LabUI.Box(card, "mk", c.A(0.5f)).At(x, LabUI.CardTop + 72f, 2, 100);
        LabUI.Label(card, "ml", label, LabTheme.Caption, c).At(x + 6, LabUI.CardTop + 176f, 200, 20);
    }

    // ---- This scene, actually measured ---------------------------------------
    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "And this scene, actually measured", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "mk", "FRAME TIME, SMOOTHED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 400, 18);
        _liveMs = LabUI.Label(card, "m", "-", 62, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 22f, 400, 76);

        LabUI.Label(card, "fk", "WHICH IS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(440, LabUI.CardTop, 300, 18);
        _liveFps = LabUI.Label(card, "fp", "-", 62, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(440, LabUI.CardTop + 22f, 300, 76);

        _burnLabel = LabUI.Label(card, "bk", "", LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 116f, 700, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 140f, 700, 22, 0f, 900000f, 0f, LabTheme.Red,
                     v => { _burn = Mathf.RoundToInt(v); Refresh(); });

        LabUI.Label(card, "b",
            "<b>That slider does real work.</b>  It runs an arithmetic loop in this panel's Update, so the number " +
            "above is not a simulation - it is this scene getting genuinely slower on the CPU while the GPU carries " +
            "on doing exactly what it was doing.\n\n" +
            "This is what CPU bound looks like from the inside: the frame time climbs, the picture is identical, and " +
            "nothing you change about shaders or textures will help at all.\n\n" +
            "<b>Talk in milliseconds, not FPS.</b>  60 FPS is a 16.6 ms budget and 30 FPS is 33 ms, so \"we lost 10 " +
            "FPS\" means nothing on its own - going 60 to 50 costs 3 ms, and 30 to 20 costs 17. Milliseconds add up. " +
            "FPS does not.",
            LabTheme.Body, LabTheme.InkMid).At(770, LabUI.CardTop, W - 826, 240);
    }

    public override void Tick()
    {
        // Real work, so the measured frame time really does move.
        double sum = 0.0;
        for (int i = 0; i < _burn; i++) sum += (i & 1023) * 0.5;
        _sink += sum;

        float ms = Time.unscaledDeltaTime * 1000f;
        _smoothed = _smoothed <= 0f ? ms : Mathf.Lerp(_smoothed, ms, 0.08f);

        _liveMs.text = _smoothed.ToString("0.0") + " ms";
        _liveFps.text = (1000f / Mathf.Max(0.01f, _smoothed)).ToString("0") + " FPS";
        _liveMs.color = _smoothed < 16.6f ? LabTheme.Green : _smoothed < 33.3f ? LabTheme.Amber : LabTheme.Red;
    }

    void Refresh()
    {
        _cpuLabel.text = "CPU   " + _cpu.ToString("0.0") + " ms";
        _gpuLabel.text = "GPU   " + _gpu.ToString("0.0") + " ms";
        _burnLabel.text = _burn == 0 ? "ADD SOME REAL CPU WORK   -   currently none"
                                     : "ADD SOME REAL CPU WORK   -   " + (_burn / 1000) + "K iterations per frame";

        float frame = Mathf.Max(_cpu, _gpu);
        float scale = BarW / 50f;

        _cpuBar.At(120, LabUI.CardTop + 78f, _cpu * scale, 34);
        _gpuBar.At(120, LabUI.CardTop + 132f, _gpu * scale, 34);

        _cpuWait.At(120 + _cpu * scale, LabUI.CardTop + 78f, Mathf.Max(0f, (frame - _cpu) * scale), 34);
        _gpuWait.At(120 + _gpu * scale, LabUI.CardTop + 132f, Mathf.Max(0f, (frame - _gpu) * scale), 34);

        _frame.text = "frame  " + frame.ToString("0.0") + " ms      ->      " +
                      (1000f / frame).ToString("0") + " FPS";

        bool cpuBound = _cpu > _gpu;
        float slack = Mathf.Abs(_cpu - _gpu);

        _verdict.text = slack < 2f
            ? LabTheme.Tag(LabTheme.Violet) + "<b>Balanced.</b></color>  Neither side is waiting much, which is the " +
              "awkward case: you have to shorten both to gain anything, and a fix on one side stops paying as soon " +
              "as it crosses the other."
            : cpuBound
            ? LabTheme.Tag(LabTheme.Blue) + "<b>CPU bound.</b></color>  The GPU finishes " + slack.ToString("0.0") +
              " ms early and waits. Look at scripts, physics, draw call count and GC - and ignore shaders entirely " +
              "until this flips."
            : LabTheme.Tag(LabTheme.Amber) + "<b>GPU bound.</b></color>  The CPU finishes " + slack.ToString("0.0") +
              " ms early and waits. Look at shaders, overdraw, transparency and resolution - and rewriting a script " +
              "will buy you nothing.";
    }
}
