using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a real agent on a real navmesh, with the Rigidbody available to
/// fight it and the knockback done properly.
/// </summary>
public class Q79AgentPanel : LabPanel
{
    public override string TabName { get { return "Two owners, one transform"; } }

    Q79Rig _rig;
    RawImage _view;
    LabChip _dynChip, _frameChip;
    Text _onMesh, _status, _speed, _calls, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildTable();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "A navmesh built at runtime, and an agent walking on it", 0, 0, W, 540);
        LabUI.CardNote(card, "real geometry, really baked, really walked");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, 728, 408);
        _view = LabUI.NewRect(frame.transform, "View").At(4, 4, 720, 400).gameObject.AddComponent<RawImage>();

        float x = 796f, cw = W - 28f - x;

        _dynChip = LabUI.Chip(card, "Dynamic Rigidbody  (let them fight)", x, 76, 420, 44, LabTheme.Red,
                              () => { if (_rig != null) { _rig.Dynamic = !_rig.Dynamic; Push(); } }, 17);
        _frameChip = LabUI.Chip(card, "SetDestination every frame", x, 128, 420, 44, LabTheme.Amber,
                                () => { if (_rig != null) { _rig.EveryFrame = !_rig.EveryFrame; Push(); } }, 17);
        LabUI.Chip(card, "Knock it back", x + 436f, 76, 260, 44, LabTheme.Violet,
                   () => { if (_rig != null) _rig.Knockback(); }, 17).AsAction();

        float bw = (cw - 36f) / 4f;
        _onMesh = Stat(card, x + (bw + 12f) * 0f, 190, bw, "IS ON NAVMESH",     LabTheme.Green);
        _status = Stat(card, x + (bw + 12f) * 1f, 190, bw, "PATH STATUS",       LabTheme.Blue);
        _speed  = Stat(card, x + (bw + 12f) * 2f, 190, bw, "AGENT SPEED",       LabTheme.Cyan);
        _calls  = Stat(card, x + (bw + 12f) * 3f, 190, bw, "SETDESTINATION / S", LabTheme.Amber);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(x, 314, cw, 170);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 26, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    public override void OnShow()
    {
        if (_rig != null) return;
        _rig = Q79Rig.Build();
        _view.texture = _rig.RT;
        Push();
    }

    void Push()
    {
        if (_rig == null) return;
        _dynChip.SetSelected(_rig.Dynamic);
        _frameChip.SetSelected(_rig.EveryFrame);

        _verdict.text = _rig.Dynamic
            ? LabTheme.Tag(LabTheme.Red) + "<b>Two owners, one transform.</b></color>  The agent sets the position " +
              "directly, without going through physics, and the Rigidbody wants to set it too. The result is the " +
              "shuddering you can see - and it is the same cause behind an enemy that walks into a wall and one " +
              "that ignores a knockback entirely.\n\n" +
              "<b>The right default is a kinematic Rigidbody</b>: present so triggers and collision events still " +
              "arrive, but not driving anything. Turn this off and the movement goes clean immediately."
            : LabTheme.Tag(LabTheme.Green) + "<b>The agent drives, the Rigidbody watches.</b></color>  Kinematic " +
              "means it is there for trigger and collision events and nothing else, which is the correct setup for " +
              "about eighty per cent of enemies.\n\n" +
              "<b>Press Knock it back</b> and watch the handover: the agent is disabled, the body goes dynamic and " +
              "takes the force, and when it settles the code finds the nearest valid point with " +
              "<b>NavMesh.SamplePosition</b> and puts the agent back with <b>Warp</b> - never by setting " +
              "transform.position, which leaves the agent's internal path pointing at where it used to be.";
    }

    public override void Tick()
    {
        if (_rig == null) return;

        bool on = _rig.Agent.enabled && _rig.Agent.isOnNavMesh;
        _onMesh.text = _rig.Knocking ? "knocked" : on ? "true" : "false";
        _onMesh.color = _rig.Knocking ? LabTheme.Violet : on ? LabTheme.Green : LabTheme.Red;

        _status.text = _rig.Agent.enabled && _rig.Agent.isOnNavMesh
            ? _rig.Agent.pathStatus.ToString().Replace("Path", "")
            : "-";
        _speed.text = _rig.Agent.enabled ? _rig.Agent.velocity.magnitude.ToString("0.0") : "-";
        _calls.text = _rig.CallsPerSecond.ToString();
        _calls.color = _rig.CallsPerSecond > 20 ? LabTheme.Red : LabTheme.Green;
    }

    public void Teardown()
    {
        if (_rig == null) return;
        Object.Destroy(_rig.gameObject);
        _rig = null;
    }

    // ---- The four setups ---------------------------------------------------
    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four setups, and only two of them are ever right", 0, 564, W, 216);

        LabUI.Label(card, "h1", "SETUP", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 56, 320, 18);
        LabUI.Label(card, "h2", "WHAT HAPPENS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(368, 56, 560, 18);
        LabUI.Label(card, "h3", "WHEN", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(948, 56, W - 1004, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 90,  LabTheme.Green, "Agent only",
            "The agent sets the position. Physics has no effect - no knockback, no being pushed.",
            "Ordinary patrol and chase enemies.");
        Row(card, 122, LabTheme.Green, "Agent + kinematic Rigidbody",
            "The agent drives; the body exists so trigger and collision events arrive.",
            "The most common correct setup.");
        Row(card, 154, LabTheme.Red, "Agent + dynamic Rigidbody",
            "Both write the transform. Shuddering, jitter, and movement that looks broken.",
            "Never, unless one of them is switched off.");
        Row(card, 186, LabTheme.Violet, "Hand over deliberately",
            "Disable the agent, go dynamic, apply force, then SamplePosition and Warp back.",
            "Knockback: an explosion, a punch.");
    }

    void Row(Transform card, float y, Color c, string setup, string what, string when)
    {
        LabUI.Box(card, "d", c).At(28, y + 3, 3, 20);
        LabUI.Label(card, "s", setup, 16, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 320, 26);
        LabUI.Label(card, "w", what, 15, LabTheme.Ink,    TextAnchor.UpperLeft).At(368, y, 560, 26);
        LabUI.Label(card, "n", when, 15, LabTheme.InkMid, TextAnchor.UpperLeft).At(948, y, W - 1004, 26);
    }
}
