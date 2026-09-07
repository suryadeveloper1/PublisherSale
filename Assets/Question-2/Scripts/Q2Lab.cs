using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Question 2 - Update, FixedUpdate and LateUpdate.
///
/// The shell (canvas, heading, tabs, control bar) comes from LabScene. This
/// class only supplies the content and the Time controls along the bottom.
/// </summary>
public class Q2Lab : LabScene
{
    protected override string Title    { get { return "How many times does each one run per frame?"; } }
    protected override string Subtitle { get { return "The three callbacks Unity calls every frame, and what belongs in each one"; } }
    protected override float[] TabWidths { get { return new[] { 250f, 330f, 320f }; } }
    protected override float ControlBarHeight { get { return 80f; } }

    Q2FrameProbe _probe;
    Text _now;

    readonly List<LabChip> _fpsChips  = new List<LabChip>();
    readonly List<LabChip> _stepChips = new List<LabChip>();

    static readonly int[]    FpsValues  = { 10, 30, 60, 120, 200, -1 };
    static readonly string[] FpsLabels  = { "10", "30", "60", "120", "200", "Max" };
    static readonly float[]  StepValues = { 0.01f, 0.02f, 0.05f };
    static readonly string[] StepLabels = { "0.01 s - 100 Hz", "0.02 s - 50 Hz", "0.05 s - 20 Hz" };

    int   _spikeMs;
    int   _savedVSync;
    float _savedFixed;

    // =======================================================================
    protected override void OnLabAwake()
    {
        _savedVSync = QualitySettings.vSyncCount;
        _savedFixed = Time.fixedDeltaTime;
        QualitySettings.vSyncCount = 0;   // otherwise targetFrameRate is ignored

        _probe = GetComponent<Q2FrameProbe>();
        if (_probe == null) _probe = gameObject.AddComponent<Q2FrameProbe>();
    }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q2FrameLoopPanel());
        panels.Add(new Q2PhysicsPanel());
        panels.Add(new Q2CameraPanel());
    }

    protected override void OnLabDisable()
    {
        // Leave the editor exactly as we found it.
        QualitySettings.vSyncCount = _savedVSync;
        Time.fixedDeltaTime = _savedFixed;
        Time.timeScale = 1f;
        Application.targetFrameRate = -1;
    }

    // =======================================================================
    protected override void BuildControls(Transform t)
    {
        Caption(t, 28, "FRAME RATE");
        for (int i = 0; i < FpsValues.Length; i++)
        {
            int idx = i;
            _fpsChips.Add(LabUI.Chip(t, FpsLabels[i], 28 + i * 78, 36, 72, 36, LabTheme.Blue, () => SetFps(idx)));
        }

        Caption(t, 560, "PHYSICS STEP");
        for (int i = 0; i < StepValues.Length; i++)
        {
            int idx = i;
            _stepChips.Add(LabUI.Chip(t, StepLabels[i], 560 + i * 158, 36, 150, 36, LabTheme.Amber, () => SetStep(idx)));
        }

        Caption(t, 1090, "RIGHT NOW");
        _now = LabUI.Label(t, "Now", "", 17, LabTheme.InkMid, TextAnchor.MiddleLeft).At(1090, 36, 410, 36);

        LabUI.Chip(t, "Stall one frame - 250 ms", CW - 28f - 236f, 36, 236, 36, LabTheme.Red,
                   () => _spikeMs = 250, 16).AsAction();

        SetFps(2);    // 60
        SetStep(1);   // 0.02
    }

    void Caption(Transform parent, float x, string text)
    {
        LabUI.Label(parent, "cap", text, 12, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, 16, 400, 18);
    }

    void SetFps(int i)
    {
        Application.targetFrameRate = FpsValues[i];
        QualitySettings.vSyncCount = 0;
        for (int k = 0; k < _fpsChips.Count; k++) _fpsChips[k].SetSelected(k == i);
    }

    void SetStep(int i)
    {
        Time.fixedDeltaTime = StepValues[i];
        for (int k = 0; k < _stepChips.Count; k++) _stepChips[k].SetSelected(k == i);
    }

    // =======================================================================
    protected override void OnLabUpdate()
    {
        _now.text = string.Format("{0:0} FPS   -   {1:0} physics steps / second",
                                  _probe.Fps,
                                  Time.fixedDeltaTime > 0f ? 1f / Time.fixedDeltaTime : 0f);

        if (_spikeMs > 0)
        {
            // Block the frame on purpose so the physics catch-up becomes visible.
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.Elapsed.TotalMilliseconds < _spikeMs) { }
            _spikeMs = 0;
            _probe.MarkSpike = true;
        }
    }
}
