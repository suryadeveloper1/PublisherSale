using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - two clocks, both real. Drag timeScale to zero and watch exactly
/// one of them stop.
/// </summary>
public class Q46ClockPanel : LabPanel
{
    public override string TabName { get { return "Two clocks, both real"; } }

    const float TrackW = 620f;

    float _scaled, _unscaled;
    int   _fixedSteps;
    float _fixedWindow;
    int   _fixedPerSecond;
    int   _updateCalls;

    Image _scaledDot, _unscaledDot;
    Text  _tsLabel, _readout, _fixedLabel, _updateLabel, _verdict;
    LabChip _pauseChip;

    protected override void Build()
    {
        BuildControls();
        BuildTracks();
        Refresh();
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "C", "One slider, and two things that do not agree about it", 0, 0, W, 336);

        _tsLabel = LabUI.Label(card, "tk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 620, 24, 0f, 2f, 1f, LabTheme.Amber,
                     v => { Time.timeScale = v; Refresh(); });

        _pauseChip = LabUI.Chip(card, "Pause  (timeScale = 0)", 28, LabUI.CardTop + 66f, 280, 46, LabTheme.Red,
                                TogglePause, 16);
        LabUI.Chip(card, "Bullet time  (0.2)", 324, LabUI.CardTop + 66f, 230, 46, LabTheme.Violet,
                   () => { Time.timeScale = 0.2f; Refresh(); }).AsAction();
        LabUI.Chip(card, "Normal  (1.0)", 570, LabUI.CardTop + 66f, 190, 46, LabTheme.Green,
                   () => { Time.timeScale = 1f; Refresh(); }).AsAction();

        _readout = LabUI.Label(card, "r", "", 20, LabTheme.Ink).At(28, LabUI.CardTop + 130f, 740, 110);

        LabUI.Label(card, "b",
            "<b>Unity runs two clocks.</b>\n\n" +
            "The game clock is scaled by timeScale, and everything built on it stops with it: physics, " +
            "FixedUpdate, Time.deltaTime, WaitForSeconds, and the Animator on its default update mode.\n\n" +
            "The real clock is not scaled at all. Time.unscaledDeltaTime, input, the UI, and audio all keep " +
            "going - which is precisely why a pause menu works at all.\n\n" +
            "And <b>Update itself never stops.</b>  It runs every frame at timeScale 0; it just gets a deltaTime " +
            "of zero. Anything that moves by deltaTime therefore stops on its own, and anything that moves by a " +
            "fixed amount per frame does not.",
            LabTheme.Body, LabTheme.InkMid).At(820, LabUI.CardTop, W - 876, 250);
    }

    void BuildTracks()
    {
        var card = LabUI.Card(Root, "T", "Two markers, moving at the same speed - until they are not", 0, 360, W, 420);

        LabUI.Label(card, "s1", "MOVED BY  Time.deltaTime", LabTheme.Caption, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, TrackW, 18);
        LabUI.Box(card, "t1", LabTheme.Surface2).At(28, LabUI.CardTop + 24f, TrackW, 34);
        _scaledDot = LabUI.Round(card, "d1", LabTheme.Amber, 8).At(28, LabUI.CardTop + 24f, 34, 34);
        LabUI.Label(card, "n1", "gameplay: movement, timers, physics-driven things",
                    LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 64f, TrackW, 24);

        LabUI.Label(card, "s2", "MOVED BY  Time.unscaledDeltaTime", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 104f, TrackW, 18);
        LabUI.Box(card, "t2", LabTheme.Surface2).At(28, LabUI.CardTop + 128f, TrackW, 34);
        _unscaledDot = LabUI.Round(card, "d2", LabTheme.Green, 8).At(28, LabUI.CardTop + 128f, 34, 34);
        LabUI.Label(card, "n2", "the pause menu: fades, spinners, anything that must survive a pause",
                    LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 168f, TrackW, 24);

        float bw = (W - 56f - 700f - 12f) / 2f;
        LabUI.Label(card, "fk", "FIXEDUPDATE CALLS PER SECOND", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(700, LabUI.CardTop, bw, 18);
        _fixedLabel = LabUI.Label(card, "f", "-", 52, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700, LabUI.CardTop + 22f, bw, 66);

        LabUI.Label(card, "uk", "UPDATE CALLS SINCE THIS TAB OPENED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(700 + bw + 12f, LabUI.CardTop, bw, 18);
        _updateLabel = LabUI.Label(card, "u", "-", 52, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700 + bw + 12f, LabUI.CardTop + 22f, bw, 66);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop + 108f, W - 756, 230);
    }

    void TogglePause()
    {
        Time.timeScale = Time.timeScale > 0f ? 0f : 1f;
        Refresh();
    }

    public override void Tick()
    {
        _updateCalls++;

        _scaled   += Time.deltaTime * 140f;
        _unscaled += Time.unscaledDeltaTime * 140f;
        if (_scaled   > TrackW - 34f) _scaled = 0f;
        if (_unscaled > TrackW - 34f) _unscaled = 0f;

        _scaledDot.At(28 + _scaled, LabUI.CardTop + 24f, 34, 34);
        _unscaledDot.At(28 + _unscaled, LabUI.CardTop + 128f, 34, 34);

        _fixedWindow += Time.unscaledDeltaTime;
        if (_fixedWindow >= 1f)
        {
            _fixedPerSecond = _fixedSteps;
            _fixedSteps = 0;
            _fixedWindow = 0f;
        }

        Refresh();
    }

    public override void FixedTick() { _fixedSteps++; }

    void Refresh()
    {
        if (_tsLabel == null) return;

        float ts = Time.timeScale;
        _tsLabel.text = "Time.timeScale   " + ts.ToString("0.00");
        _pauseChip.SetSelected(ts <= 0.0001f);
        _pauseChip.SetText(ts <= 0.0001f ? "Paused  -  press to resume" : "Pause  (timeScale = 0)");

        _readout.text =
            "Time.deltaTime            " + Time.deltaTime.ToString("0.0000") + "  s\n" +
            "Time.unscaledDeltaTime    " + Time.unscaledDeltaTime.ToString("0.0000") + "  s\n" +
            "Time.fixedDeltaTime       " + Time.fixedDeltaTime.ToString("0.0000") + "  s";

        _fixedLabel.text = _fixedPerSecond.ToString();
        _fixedLabel.color = _fixedPerSecond == 0 ? LabTheme.Red : LabTheme.Amber;
        _updateLabel.text = _updateCalls.ToString();

        _verdict.text = ts <= 0.0001f
            ? LabTheme.Tag(LabTheme.Red) + "<b>Paused.</b></color>\n\n" +
              "The amber marker has stopped and the green one has not. FixedUpdate has fallen to zero calls a " +
              "second, so physics is completely still.\n\n" +
              "But look at the Update counter: it is still climbing. <b>Update never stopped.</b>  It is running " +
              "every frame with a deltaTime of zero, which is why input and UI still work - and why anything that " +
              "moves by a fixed amount per frame rather than by deltaTime will carry on moving through your pause."
            : ts < 0.99f
            ? LabTheme.Tag(LabTheme.Violet) + "<b>Slow motion at " + ts.ToString("0.00") + ".</b></color>\n\n" +
              "The amber marker is running at " + (ts * 100f).ToString("0") + "% of the green one, and FixedUpdate " +
              "has dropped to about " + _fixedPerSecond + " calls a second.\n\n" +
              "That last number is the trap. fixedDeltaTime did not change, so physics is now taking the same size " +
              "steps far less often - which is exactly what makes bullet time look juddery. The third tab has the " +
              "fix."
            : ts > 1.01f
            ? LabTheme.Tag(LabTheme.Amber) + "<b>Fast forward at " + ts.ToString("0.00") + ".</b></color>\n\n" +
              "FixedUpdate is now running about " + _fixedPerSecond + " times a second - more physics steps per " +
              "real second, and more CPU spent on them.\n\n" +
              "Push timeScale high enough and physics becomes the frame budget on its own."
            : LabTheme.Tag(LabTheme.Green) + "<b>Normal.</b></color>\n\n" +
              "Both markers move together and FixedUpdate is running at its configured rate.\n\n" +
              "Drag the slider to zero and watch which of the four numbers on this page change, and which do not.";
    }
}
