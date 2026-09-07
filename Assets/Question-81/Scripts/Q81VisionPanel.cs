using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - the three checks, running, with the counters they produced.</summary>
public class Q81VisionPanel : LabPanel
{
    public override string TabName { get { return "Cheapest check first"; } }

    Q81Rig _rig;
    RawImage _view;
    LabChip _rateChip;
    Text _rangeLabel, _fovLabel, _byRange, _byAngle, _rays, _avoided, _reason, _meter;
    Image _meterFill;
    float _meterW;

    protected override void Build()
    {
        BuildLive();
        BuildDetails();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "A guard, a wall, and a player walking past it", 0, 0, W, 540);
        LabUI.CardNote(card, "a real raycast against a real collider");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, 728, 408);
        _view = LabUI.NewRect(frame.transform, "View").At(4, 4, 720, 400).gameObject.AddComponent<RawImage>();

        float x = 796f, cw = W - 28f - x;

        _rangeLabel = LabUI.Label(card, "rl", "", LabTheme.Caption, LabTheme.InkDim,
                                  TextAnchor.UpperLeft, FontStyle.Bold).At(x, 80, 460, 18);
        LabUI.Slider(card, x, 104, 460, 22, 3f, 22f, 15f, LabTheme.Blue,
                     v => { if (_rig != null) { _rig.ViewRange = v; Push(); } });

        _fovLabel = LabUI.Label(card, "fl", "", LabTheme.Caption, LabTheme.InkDim,
                                TextAnchor.UpperLeft, FontStyle.Bold).At(x, 142, 460, 18);
        LabUI.Slider(card, x, 166, 460, 22, 15f, 200f, 90f, LabTheme.Cyan,
                     v => { if (_rig != null) { _rig.FovDegrees = v; Push(); } });

        _rateChip = LabUI.Chip(card, "Check every 0.2 s", x, 204, 260, 44, LabTheme.Green,
                               () => { if (_rig != null) { _rig.EveryFrame = !_rig.EveryFrame; Push(); } }, 17);
        LabUI.Chip(card, "Reset counters", x + 276f, 204, 220, 44, LabTheme.InkDim,
                   () => { if (_rig != null) _rig.ResetCounters(); }, 17).AsAction();

        float bw = (cw - 36f) / 4f;
        _byRange = Stat(card, x + (bw + 12f) * 0f, 264, bw, "STOPPED BY RANGE", LabTheme.Blue);
        _byAngle = Stat(card, x + (bw + 12f) * 1f, 264, bw, "STOPPED BY THE CONE", LabTheme.Cyan);
        _rays    = Stat(card, x + (bw + 12f) * 2f, 264, bw, "RAYCASTS RUN",     LabTheme.Red);
        _avoided = Stat(card, x + (bw + 12f) * 3f, 264, bw, "RAYCASTS AVOIDED", LabTheme.Green);

        LabUI.Label(card, "mk", "AWARENESS - THE VERSION REAL GAMES USE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(x, 388, cw, 18);
        _meterW = cw - 120f;
        LabUI.Round(card, "mb", LabTheme.Surface2, 6).At(x, 414, _meterW, 16);
        _meterFill = LabUI.Round(card, "mf", LabTheme.Amber, 6).At(x, 414, 2f, 16);
        _meter = LabUI.Label(card, "mv", "", 18, LabTheme.Amber, TextAnchor.MiddleRight, FontStyle.Bold)
            .At(x + cw - 110f, 408, 110, 26);

        _reason = LabUI.Label(card, "rs", "", LabTheme.Body, LabTheme.InkMid).At(x, 444, cw, 60);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 28, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    public override void OnShow()
    {
        if (_rig != null) return;
        _rig = Q81Rig.Build();
        _view.texture = _rig.RT;
        Push();
    }

    void Push()
    {
        if (_rig == null) return;
        _rateChip.SetSelected(!_rig.EveryFrame);
        _rangeLabel.text = "VIEW RANGE  " + _rig.ViewRange.ToString("0.0") + " m";
        _fovLabel.text = "FIELD OF VIEW  " + Mathf.RoundToInt(_rig.FovDegrees) + " degrees";
    }

    public override void Tick()
    {
        if (_rig == null) return;

        _byRange.text = _rig.RejectedByRange.ToString();
        _byAngle.text = _rig.RejectedByAngle.ToString();
        _rays.text    = _rig.RaycastsRun.ToString();
        _avoided.text = Mathf.RoundToInt(_rig.RaycastsAvoidedPercent) + "%";

        _meterFill.rectTransform.sizeDelta =
            new Vector2(Mathf.Max(2f, _meterW * _rig.Awareness), 16f);
        _meter.text = Mathf.RoundToInt(_rig.Awareness * 100f) + "%";

        _reason.text = _rig.CanSeeNow
            ? LabTheme.Tag(LabTheme.Green) + "<b>Visible.</b></color>  All three checks passed - in range, inside " +
              "the cone, and nothing between the eye and the target."
            : LabTheme.Tag(LabTheme.InkDim) + "<b>Not visible - " + _rig.LastReason + ".</b></color>  Whichever " +
              "check said no, the ones after it never ran. That is the entire point of the ordering.";
    }

    public void Teardown()
    {
        if (_rig == null) return;
        Object.Destroy(_rig.gameObject);
        _rig = null;
    }

    // ---- The details -------------------------------------------------------
    void BuildDetails()
    {
        var card = LabUI.Card(Root, "D", "Three small details that show you have written this before", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Detail(card, 28, cw, LabTheme.Blue, "sqrMagnitude, not magnitude",
               "The comparison works just as well squared, and it saves a square root on every enemy on every check. Small, and it is the first thing an interviewer notices.");
        Detail(card, 28 + cw + 12f, cw, LabTheme.Cyan, "Cast from the eye, not the feet",
               "A ray from ground level is blocked by the slightest slope. Put an empty transform at head height and cast from that.");
        Detail(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "Check what the ray hit",
               "\"Nothing was hit\" is not the same as \"the target was hit\". Compare the hit transform against the target - the player's own collider is on the way to their centre.");
    }

    void Detail(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "D", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 118);
        LabUI.Label(box.transform, "n", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 16, cw - 44, 26);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 46, cw - 44, 62);
    }
}
