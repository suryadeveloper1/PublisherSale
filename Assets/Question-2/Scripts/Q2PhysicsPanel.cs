using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tab 2 - why physics belongs in FixedUpdate.
///
/// Two blocks, the same force, the same drag, the same code. The only difference
/// is which callback calls AddForce. Change the frame rate and one of them
/// changes speed while the other does not move an inch from its number.
/// </summary>
public class Q2PhysicsPanel : Q2Panel
{
    public override string TabName { get { return "Physics in FixedUpdate"; } }

    const float TrackX  = 470f;
    const float TrackW  = 1040f;
    const float BlockW  = 34f;

    Q2Thruster _good, _bad;
    Text _goodSpeed, _badSpeed, _values;
    float _callsAvg = 1f;

    protected override void Build()
    {
        // ---- The two lanes ---------------------------------------------------
        var demo = LabUI.Card(Root, "Demo", "The same AddForce, two different callbacks", 0, 0, W, 396);
        LabUI.CardNote(demo, "thrust is on for both - the lane loops around");
        LabUI.Chip(demo, "Restart", W - LabUI.CardPad - 150f, 56f, 150f, 34f, LabTheme.Ink, Restart).AsAction();

        _goodSpeed = Lane(demo, 116f, LabTheme.Green, "AddForce in FixedUpdate",
            "void FixedUpdate() {\n    rb.AddForce(thrust);\n}");

        _badSpeed = Lane(demo, 252f, LabTheme.Red, "AddForce in Update",
            "void Update() {\n    rb.AddForce(thrust);      // runs at the player's FPS\n}");

        // ---- Live components --------------------------------------------------
        var host = new GameObject("Physics Demo");
        host.transform.SetParent(Root, false);

        _good = host.AddComponent<Q2Thruster>();
        _good.AddForceInUpdate = false;
        _good.TrackX = TrackX;
        _good.TrackLength = TrackW - BlockW;
        _good.LaneY = 126f;
        _good.Body = (RectTransform)LabUI.Round(demo, "BlockGood", LabTheme.Green, 8)
                                       .At(TrackX, 126f, BlockW, 56f).transform;

        _bad = host.AddComponent<Q2Thruster>();
        _bad.AddForceInUpdate = true;
        _bad.TrackX = TrackX;
        _bad.TrackLength = TrackW - BlockW;
        _bad.LaneY = 262f;
        _bad.Body = (RectTransform)LabUI.Round(demo, "BlockBad", LabTheme.Red, 8)
                                      .At(TrackX, 262f, BlockW, 56f).transform;

        // ---- Explanation -------------------------------------------------------
        var why = LabUI.Card(Root, "Why", "Why physics must live in FixedUpdate", 0, 420, W, 236);

        LabUI.Label(why, "Body",
            "Unity does not apply a force the moment you call AddForce. It adds it to an accumulator and applies " +
            "the total once, at the next physics step. So calling AddForce from <b>Update</b> applies it as many " +
            "times per step as the frame rate allows - four times at 200 FPS, once every five steps at 10 FPS.\n\n" +
            "Your Update rate is the player's hardware. <b>FixedUpdate</b> is the only clock the physics engine " +
            "agrees with, so every Rigidbody call belongs there: AddForce, velocity, MovePosition, MoveRotation.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 990f, 150f);

        LabUI.Label(why, "Keys",
            "Update calls per physics step\nSpeed with AddForce in FixedUpdate\nSpeed with AddForce in Update\nHow wrong the Update version is",
            LabTheme.Small, LabTheme.InkMid).At(1090f, LabUI.CardTop, 400f, 120f);

        _values = LabUI.Label(why, "Values", "", LabTheme.Small, LabTheme.Ink,
                             TextAnchor.UpperRight, FontStyle.Bold).At(1490f, LabUI.CardTop, 274f, 120f);
    }

    Text Lane(Transform card, float y, Color c, string title, string code)
    {
        LabUI.Label(card, "T", title, LabTheme.H1, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(LabUI.CardPad, y, 420f, 28f);
        LabUI.Label(card, "C", code, 14, LabTheme.Ink)
            .At(LabUI.CardPad, y + 34f, 430f, 60f);

        LabUI.Round(card, "Track", LabTheme.Surface2, 10).At(TrackX, y + 10f, TrackW, 56f);

        // Distance markers, otherwise constant motion is hard to read.
        for (int i = 1; i < 8; i++)
            LabUI.Box(card, "Mark", LabTheme.Line).At(TrackX + i * (TrackW / 8f), y + 10f, 1f, 56f);

        return LabUI.Label(card, "V", "", 20, c, TextAnchor.MiddleLeft, FontStyle.Bold)
            .At(TrackX + TrackW + 18f, y + 10f, 210f, 56f);
    }

    public override void OnShow() { Restart(); }

    void Restart()
    {
        if (_good != null) _good.ResetRun();
        if (_bad  != null) _bad.ResetRun();
        _callsAvg = 1f;
    }

    public override void FixedTick()
    {
        if (_bad == null) return;
        _callsAvg = Mathf.Lerp(_callsAvg, _bad.CallsPerStep, 0.04f);
    }

    public override void Tick()
    {
        if (_good == null) return;

        _goodSpeed.text = _good.Speed.ToString("0") + " u/s";
        _badSpeed.text  = _bad.Speed.ToString("0") + " u/s";

        float ratio = _good.Speed > 1f ? _bad.Speed / _good.Speed : 1f;
        string verdict = ratio > 1.15f ? LabTheme.Tag(LabTheme.Red) + ratio.ToString("0.0") + "x too fast</color>"
                       : ratio < 0.85f ? LabTheme.Tag(LabTheme.Red) + ratio.ToString("0.00") + "x too slow</color>"
                       : LabTheme.Tag(LabTheme.InkMid) + "close, for now</color>";

        _values.text = string.Format("{0:0.0}\n{1}{2:0} u/s</color>\n{3}{4:0} u/s</color>\n{5}",
            _callsAvg,
            LabTheme.Tag(LabTheme.Green), _good.Speed,
            LabTheme.Tag(LabTheme.Red),   _bad.Speed,
            verdict);
    }
}
