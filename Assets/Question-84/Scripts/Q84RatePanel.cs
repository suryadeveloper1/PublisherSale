using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the frame time, measured, with the two settings that decide it
/// on real switches. The vSync trap in the question can be reproduced here.
/// </summary>
public class Q84RatePanel : LabPanel
{
    public override string TabName { get { return "Lock it, and watch"; } }

    const int Samples = 240;
    const float GraphW = 1100f, GraphH = 220f;

    static readonly int[] Targets = { -1, 60, 30, 20 };
    static readonly string[] TargetName = { "Uncapped", "60 FPS", "30 FPS", "20 FPS" };

    readonly float[] _ms = new float[Samples];
    int _at;

    readonly LabChip[] _targetChips = new LabChip[4];
    LabChip _vsyncChip;
    RectTransform _graph;
    Text _avg, _fps, _target, _vsync, _verdict;

    int _origTarget, _origVSync;
    bool _captured;

    protected override void Build()
    {
        Capture();
        BuildLive();
        BuildDevice();
        Push();
    }

    void Capture()
    {
        if (_captured) return;
        _origTarget = Application.targetFrameRate;
        _origVSync = QualitySettings.vSyncCount;
        _captured = true;
    }

    /// <summary>Put the project's settings back exactly as they were.</summary>
    public void Restore()
    {
        if (!_captured) return;
        Application.targetFrameRate = _origTarget;
        QualitySettings.vSyncCount = _origVSync;
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "Frame time, measured here, over the last few seconds", 0, 0, W, 540);
        LabUI.CardNote(card, "your settings are restored when this scene stops");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, GraphW, GraphH);
        _graph = LabUI.NewRect(frame.transform, "G").At(0, 0, GraphW, GraphH);

        for (int i = 0; i < 4; i++)
        {
            int k = i;
            _targetChips[i] = LabUI.Chip(card, TargetName[i], 28 + i * 190f, 316, 178, 46,
                                         i == 2 ? LabTheme.Green : LabTheme.Blue,
                                         () => { Application.targetFrameRate = Targets[k]; Push(); }, 17);
        }
        _vsyncChip = LabUI.Chip(card, "VSync on", 28 + 4 * 190f, 316, 178, 46, LabTheme.Red,
                                () => { QualitySettings.vSyncCount = QualitySettings.vSyncCount > 0 ? 0 : 1; Push(); }, 17);

        float bw = 250f;
        _avg    = Stat(card, 1160 + (bw + 12f) * 0f, 76, bw, "AVERAGE FRAME MS",  LabTheme.Amber);
        _fps    = Stat(card, 1160 + (bw + 12f) * 1f, 76, bw, "THAT IS, IN FPS",   LabTheme.Green);
        _target = Stat(card, 1160 + (bw + 12f) * 0f, 194, bw, "TARGET FRAME RATE", LabTheme.Blue);
        _vsync  = Stat(card, 1160 + (bw + 12f) * 1f, 194, bw, "VSYNC COUNT",      LabTheme.Red);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 386, W - 84, 140);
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
        for (int i = 0; i < 4; i++) _targetChips[i].SetSelected(Application.targetFrameRate == Targets[i]);
        _vsyncChip.SetSelected(QualitySettings.vSyncCount > 0);

        _verdict.text = QualitySettings.vSyncCount > 0
            ? LabTheme.Tag(LabTheme.Red) + "<b>VSync is on, so targetFrameRate is being ignored.</b></color>  " +
              "Press the frame rate buttons and watch the measured number refuse to move. This is the trap in the " +
              "question: the lock is set, the code is right, and nothing happens - because VSync is deciding when " +
              "frames are presented and targetFrameRate never gets a say.\n\n" +
              "On mobile, VSync should be 0 and the frame rate should be set in code."
            : LabTheme.Tag(LabTheme.Green) + "<b>VSync off, so the target is respected.</b></color>  Set 30 and the " +
              "measured frame time settles near 33 milliseconds; set 20 and it settles near 50.\n\n" +
              "<b>That is the single largest fix for the problem in the question.</b>  A steady 30 feels better than " +
              "a 45 that keeps sliding between 60 and 35, because the eye reads change rather than absolute rate - " +
              "and the chip stays cool enough not to be throttled in the first place.";
    }

    public override void Tick()
    {
        _ms[_at] = Time.unscaledDeltaTime * 1000f;
        _at = (_at + 1) % Samples;

        float total = 0f;
        for (int i = 0; i < Samples; i++) total += _ms[i];
        float avg = total / Samples;

        _avg.text = avg.ToString("0.0");
        _fps.text = avg > 0.01f ? Mathf.RoundToInt(1000f / avg).ToString() : "-";
        _target.text = Application.targetFrameRate < 0 ? "uncapped" : Application.targetFrameRate.ToString();
        _vsync.text = QualitySettings.vSyncCount.ToString();
        _vsync.color = QualitySettings.vSyncCount > 0 ? LabTheme.Red : LabTheme.Green;

        Draw();
    }

    void Draw()
    {
        BeginPool();

        const float top = 20f, bottom = GraphH - 20f;
        float lane = (bottom - top);
        float colW = GraphW / Samples;

        // 33 ms - the thirty frames a second line
        var guide = PoolBox(_graph);
        guide.color = LabTheme.Green.A(0.35f);
        guide.raycastTarget = false;
        Place(guide.rectTransform, 0f, bottom - lane * (33f / 60f), GraphW, 1f);

        var g2 = PoolBox(_graph);
        g2.color = LabTheme.Blue.A(0.25f);
        g2.raycastTarget = false;
        Place(g2.rectTransform, 0f, bottom - lane * (16.7f / 60f), GraphW, 1f);

        for (int i = 0; i < Samples; i++)
        {
            int idx = (_at + i) % Samples;
            float ms = Mathf.Clamp(_ms[idx], 0f, 60f);
            float h = Mathf.Max(1f, lane * (ms / 60f));

            var bar = PoolBox(_graph);
            bar.color = ms > 40f ? LabTheme.Red : ms > 20f ? LabTheme.Amber : LabTheme.Green;
            bar.raycastTarget = false;
            Place(bar.rectTransform, i * colW, bottom - h, Mathf.Max(1f, colW - 0.5f), h);
        }

        var l1 = PoolText(_graph);
        l1.text = "33 ms  (30 fps)";
        l1.color = LabTheme.Green;
        l1.fontSize = LabTheme.Caption;
        l1.fontStyle = FontStyle.Normal;
        l1.alignment = TextAnchor.MiddleLeft;
        Place(l1.rectTransform, 8f, bottom - lane * (33f / 60f) - 18f, 200f, 18f);

        var l2 = PoolText(_graph);
        l2.text = "16.7 ms  (60 fps)";
        l2.color = LabTheme.Blue;
        l2.fontSize = LabTheme.Caption;
        l2.fontStyle = FontStyle.Normal;
        l2.alignment = TextAnchor.MiddleLeft;
        Place(l2.rectTransform, 8f, bottom - lane * (16.7f / 60f) - 18f, 200f, 18f);

        EndPool();
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    // ---- The device --------------------------------------------------------
    void BuildDevice()
    {
        var card = LabUI.Card(Root, "D", "And what this machine says about itself", 0, 564, W, 216);
        LabUI.CardNote(card, "read from SystemInfo");

        float cw = (W - 56f - 36f) / 4f;

        Fact(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue, "DEVICE",
             Trim(SystemInfo.deviceModel, 40));
        Fact(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Violet, "GPU",
             Trim(SystemInfo.graphicsDeviceName, 40));
        Fact(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Cyan, "SCREEN",
             Screen.width + " x " + Screen.height + ",  " +
             Screen.currentResolution.refreshRateRatio.value.ToString("0") + " Hz");
        Fact(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Amber, "BATTERY",
             SystemInfo.batteryLevel < 0f
                 ? "not reported - this is a desktop"
                 : Mathf.RoundToInt(SystemInfo.batteryLevel * 100f) + "%,  " + SystemInfo.batteryStatus);

        LabUI.Label(card, "n",
            "<b>A desktop will never throttle the way a phone does</b>, so the graph above will not step down here. " +
            "What it does show is that the target frame rate is real: set it and the measured frame time moves to " +
            "match, and turn VSync on and it stops mattering.",
            LabTheme.Body, LabTheme.InkMid).At(28, 170, W - 56, 40);
    }

    void Fact(Transform card, float x, float cw, Color c, string kicker, string value)
    {
        var box = LabUI.Round(card, "F", LabTheme.Surface2, LabUI.ChipRadius).At(x, LabUI.CardTop, cw, 92);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 16, cw - 36, 18);
        LabUI.Label(box.transform, "v", value, 16, c, TextAnchor.UpperLeft).At(18, 40, cw - 36, 44);
    }

    static string Trim(string s, int n)
    {
        if (string.IsNullOrEmpty(s)) return "-";
        return s.Length <= n ? s : s.Substring(0, n - 1) + "...";
    }
}
