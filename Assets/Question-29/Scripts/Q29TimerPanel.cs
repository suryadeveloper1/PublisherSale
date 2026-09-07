using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a hard-coded timer against the frame the sword actually lands.
/// The drift is computed from the clip length and the animator speed, so you can
/// watch it break rather than take it on trust.
/// </summary>
public class Q29TimerPanel : LabPanel
{
    public override string TabName { get { return "Why a timer drifts"; } }

    const float TrackW = 900f;
    const float Timer  = 0.40f;      // the number somebody wrote down once

    float _clipLen = 1.0f;           // seconds, as authored
    float _speed   = 1.0f;           // animator speed multiplier
    float _hitAt   = 0.40f;          // fraction through the clip where the blade lands

    Image _hitMark, _timerMark, _errorBar;
    Text  _lenLabel, _speedLabel, _hitLabel, _error, _verdict;

    protected override void Build()
    {
        BuildClip();
        BuildControls();
        Refresh();
    }

    void BuildClip()
    {
        var card = LabUI.Card(Root, "C", "One attack clip, and two ideas about when the hit happens", 0, 0, W, 336);

        float y = LabUI.CardTop + 30f;

        LabUI.Label(card, "k", "THE ATTACK CLIP", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, TrackW, 18);
        LabUI.Box(card, "track", LabTheme.Surface2).At(28, y, TrackW, 56);

        // the three phases of a swing, drawn to scale
        Phase(card, 28,                    TrackW * 0.40f, y, "wind up",  LabTheme.InkDim);
        Phase(card, 28 + TrackW * 0.40f,   TrackW * 0.22f, y, "the hit",  LabTheme.Red);
        Phase(card, 28 + TrackW * 0.62f,   TrackW * 0.38f, y, "recovery", LabTheme.InkDim);

        _hitMark = LabUI.Box(card, "hit", LabTheme.Red).At(28, y - 14, 4, 84);
        LabUI.Label(card, "hitk", "Animation Event", LabTheme.Caption, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, y + 76, 200, 20);

        _timerMark = LabUI.Box(card, "tm", LabTheme.Amber).At(28, y - 14, 4, 84);
        LabUI.Label(card, "tmk", "WaitForSeconds(0.4f)", LabTheme.Caption, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, y + 100, 220, 20);

        LabUI.Label(card, "ek", "THE TIMER IS OFF BY", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 178f, 400, 18);
        _error = LabUI.Label(card, "e", "", 50, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 198f, 400, 62);
        LabUI.Box(card, "etr", LabTheme.Surface2).At(440, LabUI.CardTop + 210f, 480, 22);
        _errorBar = LabUI.Box(card, "eb", LabTheme.Red).At(440, LabUI.CardTop + 210f, 4, 22);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(960, LabUI.CardTop, W - 1016, 250);
    }

    void Phase(Transform card, float x, float w, float y, string label, Color c)
    {
        LabUI.Box(card, "p", c.A(0.18f)).At(x, y, w - 2f, 56);
        LabUI.Label(card, "pl", label, LabTheme.Caption, c, TextAnchor.MiddleCenter).At(x, y + 18, w, 20);
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "K", "Change anything about the clip and the timer is wrong", 0, 360, W, 420);

        _lenLabel = LabUI.Label(card, "lk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 640, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 640, 22, 0.4f, 2.5f, _clipLen, LabTheme.Blue,
                     v => { _clipLen = v; Refresh(); });

        _speedLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 62f, 640, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 86f, 640, 22, 0.4f, 2.5f, _speed, LabTheme.Amber,
                     v => { _speed = v; Refresh(); });

        _hitLabel = LabUI.Label(card, "hk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 124f, 640, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 148f, 640, 22, 0.1f, 0.9f, _hitAt, LabTheme.Red,
                     v => { _hitAt = v; Refresh(); });

        LabUI.Label(card, "why",
            "<b>Every one of those three sliders is something that changes without anyone telling you.</b>\n\n" +
            "The animator retimes the swing. A designer sets the animator's speed multiplier to 1.2 because combat " +
            "felt sluggish. A haste buff doubles it at runtime. The clip is replaced with a better one that has a " +
            "slightly different wind-up.\n\n" +
            "Each of those is a normal Tuesday, and each of them silently desynchronises every hard-coded timer in " +
            "the combat code. The bug that arrives is \"damage sometimes does not land\", and it takes hours to trace " +
            "because the code that is wrong did not change.\n\n" +
            "The Animation Event marker does not move, because it is not measured in seconds. It is a position " +
            "<b>inside the clip</b> - so it rides along with every one of those changes for free.",
            LabTheme.Body, LabTheme.InkMid).At(720, LabUI.CardTop, W - 776, 320);
    }

    void Refresh()
    {
        float actual = _clipLen / _speed * _hitAt;        // when the blade really lands, in seconds
        float err = Timer - actual;

        _lenLabel.text   = "CLIP LENGTH   " + _clipLen.ToString("0.00") + " s   as authored";
        _speedLabel.text = "ANIMATOR SPEED   " + _speed.ToString("0.00") + " x";
        _hitLabel.text   = "THE BLADE LANDS   " + (_hitAt * 100f).ToString("0") + "%  THROUGH THE CLIP" +
                           "   ->   " + actual.ToString("0.000") + " s";

        float y = LabUI.CardTop + 30f;
        _hitMark.At(28 + TrackW * _hitAt, y - 14, 4, 84);

        // the timer, drawn on the same scale as the (possibly retimed) clip
        float playLen = _clipLen / _speed;
        float timerFrac = Mathf.Clamp01(Timer / Mathf.Max(0.001f, playLen));
        _timerMark.At(28 + TrackW * timerFrac, y - 14, 4, 84);

        _error.text = (err >= 0f ? "+" : "") + (err * 1000f).ToString("0") + " ms";
        float mag = Mathf.Abs(err);
        _error.color = mag < 0.02f ? LabTheme.Green : mag < 0.10f ? LabTheme.Amber : LabTheme.Red;
        _errorBar.color = _error.color;
        _errorBar.At(440, LabUI.CardTop + 210f, Mathf.Max(4f, Mathf.Clamp01(mag / 0.6f) * 480f), 22);

        _verdict.text = mag < 0.02f
            ? LabTheme.Tag(LabTheme.Green) + "<b>Correct - for exactly this clip, at exactly this speed.</b></color>\n\n" +
              "This is the state everybody's combat code is in on the day it is written. Move any slider and watch " +
              "how little it takes."
            : (err > 0f
                ? LabTheme.Tag(LabTheme.Red) + "<b>The damage lands " + (mag * 1000f).ToString("0") +
                  " ms late.</b></color>  The blade has already passed through the enemy and the hit registers " +
                  "afterwards - so blocking at the right moment does not work, and the animation and the damage " +
                  "visibly disagree."
                : LabTheme.Tag(LabTheme.Red) + "<b>The damage lands " + (mag * 1000f).ToString("0") +
                  " ms early.</b></color>  The enemy takes damage before the sword reaches it. On a fast clip this " +
                  "reads as a hit connecting through thin air.") +
              "\n\nAnd nothing in the code changed. Somebody retimed a clip.";
    }
}
