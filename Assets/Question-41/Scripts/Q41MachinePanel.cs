using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a real state machine, driven by real conditions, with Exit
/// switchable so the leftover-state bug can be produced on demand.
/// </summary>
public class Q41MachinePanel : LabPanel
{
    public override string TabName { get { return "Drive it yourself"; } }

    static readonly string[] Names = { "Patrol", "Chase", "Attack", "Dead" };

    GameObject _host;
    Q41Enemy   _enemy;

    readonly Image[] _box  = new Image[4];
    readonly Text[]  _name = new Text[4];
    LabChip _seeChip, _rangeChip, _aliveChip, _exitChip;
    Text _state, _bools, _speed, _log, _verdict;

    protected override void Build()
    {
        BuildGraph();
        BuildDrive();
    }

    void BuildGraph()
    {
        var card = LabUI.Card(Root, "G", "Four states, and every arrow is one condition", 0, 0, W, 300);
        LabUI.CardNote(card, "this diagram becomes the code, almost literally");

        Color[] cols = { LabTheme.Blue, LabTheme.Amber, LabTheme.Red, LabTheme.InkDim };
        string[] conds = { "sees the player", "in range", "" };

        float bw = 330f, gap = 90f;
        for (int i = 0; i < 3; i++)
        {
            float x = 28 + i * (bw + gap);
            var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, bw, 100);
            _box[i] = box;
            _name[i] = LabUI.Label(box.transform, "n", Names[i], 24, cols[i],
                                   TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

            if (i < 2)
            {
                LabUI.Box(card, "w", LabTheme.Line).At(x + bw + 12f, LabUI.CardTop + 42f, gap - 24f, 2);
                LabUI.Label(card, "c", conds[i], LabTheme.Caption, LabTheme.InkDim, TextAnchor.MiddleCenter)
                    .At(x + bw - 20f, LabUI.CardTop + 50f, gap + 40f, 20);
                LabUI.Box(card, "w2", LabTheme.Line).At(x + bw + 12f, LabUI.CardTop + 78f, gap - 24f, 2);
                LabUI.Label(card, "c2", i == 0 ? "lost it" : "out of range", LabTheme.Caption, LabTheme.InkDim,
                            TextAnchor.MiddleCenter).At(x + bw - 20f, LabUI.CardTop + 84f, gap + 40f, 20);
            }
        }

        var dead = LabUI.Round(card, "D", LabTheme.Surface2, LabUI.CardRadius)
            .At(28 + (bw + gap) * 2f + bw + gap - 60f, LabUI.CardTop, 260, 100);
        _box[3] = dead;
        _name[3] = LabUI.Label(dead.transform, "n", "Dead", 24, LabTheme.InkDim,
                               TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
        LabUI.Label(card, "dc", "health reaches zero  -  from anywhere", LabTheme.Caption, LabTheme.InkDim)
            .At(28 + (bw + gap) * 2f + bw + gap - 60f, LabUI.CardTop + 108f, 400, 20);

        LabUI.Label(card, "f",
            "Adding a fifth state - Flee, Stunned, Reload - means writing one class and one condition. It does not " +
            "mean touching any of the states that already work, which is the difference between this and a chain of " +
            "if-else that everybody is afraid to edit.",
            LabTheme.Body, LabTheme.InkMid).At(28, 240, W - 56, 46);
    }

    void BuildDrive()
    {
        var card = LabUI.Card(Root, "D", "The machine, running", 0, 324, W, 456);

        _seeChip   = LabUI.Chip(card, "canSee", 28,  LabUI.CardTop, 200, 46, LabTheme.Blue,
                                () => { if (_enemy != null) _enemy.CanSee = !_enemy.CanSee; Refresh(); }, 16);
        _rangeChip = LabUI.Chip(card, "inRange", 244, LabUI.CardTop, 200, 46, LabTheme.Amber,
                                () => { if (_enemy != null) _enemy.InRange = !_enemy.InRange; Refresh(); }, 16);
        _aliveChip = LabUI.Chip(card, "alive", 460, LabUI.CardTop, 200, 46, LabTheme.Green, Kill, 16);
        _exitChip  = LabUI.Chip(card, "run Exit()", 676, LabUI.CardTop, 220, 46, LabTheme.Violet,
                                () => { if (_enemy != null) _enemy.RunExit = !_enemy.RunExit; Refresh(); }, 16);

        LabUI.Label(card, "sk", "CURRENT STATE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 66f, 400, 18);
        _state = LabUI.Label(card, "s", "-", 46, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 88f, 400, 60);
        _speed = LabUI.Label(card, "sp", "", 20, LabTheme.InkDim, TextAnchor.UpperLeft).At(28, LabUI.CardTop + 152f, 400, 30);

        LabUI.Label(card, "bk", "ANIMATOR BOOLS, AS THEY ACTUALLY ARE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(460, LabUI.CardTop + 66f, 400, 18);
        _bools = LabUI.Label(card, "b", "", 19, LabTheme.Ink).At(460, LabUI.CardTop + 90f, 400, 160);

        LabUI.Label(card, "lk", "ENTER / EXIT LOG", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(900, LabUI.CardTop + 66f, 400, 18);
        _log = LabUI.Label(card, "l", "", 16, LabTheme.InkMid).At(900, LabUI.CardTop + 90f, 400, 240);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(1340, LabUI.CardTop + 66f, W - 1396, 300);
    }

    public override void OnShow()
    {
        if (_enemy != null) { Refresh(); return; }
        _host = new GameObject("Q41 Enemy");
        _host.transform.position = new Vector3(0f, 0f, 400f);
        _enemy = _host.AddComponent<Q41Enemy>();
        _enemy.SetState(new Q41Patrol());
        Refresh();
    }

    void Kill()
    {
        if (_enemy == null) return;
        _enemy.Alive = !_enemy.Alive;
        if (!_enemy.Alive) _enemy.SetState(new Q41Dead());
        else               _enemy.SetState(new Q41Patrol());
        Refresh();
    }

    public override void Tick()
    {
        if (_enemy == null) return;
        if (_enemy.Alive) _enemy.Tick();
        Refresh();
    }

    void Refresh()
    {
        if (_enemy == null || _state == null) return;

        _seeChip.SetSelected(_enemy.CanSee);
        _seeChip.SetText(_enemy.CanSee ? "canSee  true" : "canSee  false");
        _rangeChip.SetSelected(_enemy.InRange);
        _rangeChip.SetText(_enemy.InRange ? "inRange  true" : "inRange  false");
        _aliveChip.SetSelected(_enemy.Alive);
        _aliveChip.SetText(_enemy.Alive ? "alive" : "dead");
        _exitChip.SetSelected(_enemy.RunExit);
        _exitChip.SetText(_enemy.RunExit ? "Exit()  on" : "Exit()  SKIPPED");

        string cur = _enemy.Current != null ? _enemy.Current.Name : "-";
        _state.text = cur;

        Color[] cols = { LabTheme.Blue, LabTheme.Amber, LabTheme.Red, LabTheme.InkDim };
        for (int i = 0; i < 4; i++)
        {
            bool on = Names[i] == cur;
            _box[i].color = on ? cols[i].A(0.18f) : LabTheme.Surface2;
            _name[i].color = on ? cols[i] : cols[i].A(0.5f);
            if (Names[i] == cur) _state.color = cols[i];
        }

        _speed.text = "speed  " + _enemy.Speed.ToString("0.0") + "      trail  " + (_enemy.TrailOn ? "on" : "off");
        _bools.text = _enemy.BoolSummary();

        string log = "";
        for (int i = 0; i < _enemy.Log.Count; i++) log += _enemy.Log[i] + "\n";
        _log.text = log;

        int active = _enemy.ActiveBools();
        _verdict.text = _enemy.RunExit
            ? LabTheme.Tag(LabTheme.Green) + "<b>Exactly one bool is true.</b></color>\n\n" +
              "Each state turns on what it needs in Enter and turns it off again in Exit, so leaving a state cleans " +
              "up after itself automatically.\n\n" +
              "Now turn <b>Exit()</b> off and drive it round the loop a few times."
            : (active > 1
                ? LabTheme.Tag(LabTheme.Red) + "<b>" + active + " bools are true at once.</b></color>\n\n" +
                  "The enemy is running and attacking and walking, all at the same time, because nothing turned off " +
                  "what the last state turned on.\n\n" +
                  "This is exactly the bug an if-else chain produces, and it is the bug people spend afternoons on: " +
                  "the animation is wrong, the speed is wrong, an effect is still playing - and none of it is in the " +
                  "code that looks responsible.\n\n" +
                  "<b>Enter and Exit remove this whole class of bug structurally.</b>  Not by being careful - by " +
                  "there being nowhere for the cleanup to be forgotten."
                : LabTheme.Tag(LabTheme.Amber) + "<b>Exit is switched off.</b></color>\n\n" +
                  "Nothing looks wrong yet. Drive it through Patrol, Chase and Attack a couple of times and watch " +
                  "the bools accumulate.");
    }
}
