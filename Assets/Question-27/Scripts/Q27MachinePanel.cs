using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a working state machine with the same shape as an Animator.
/// You set parameters; the machine decides the state. Which is the whole point.
/// </summary>
public class Q27MachinePanel : LabPanel
{
    public override string TabName { get { return "It decides, not you"; } }

    enum St { Locomotion, Jump, Fall, Land }

    static readonly string[] StateName = { "Locomotion", "Jump", "Fall", "Land" };
    static readonly string[] StateNote =
    {
        "blend tree  -  idle, walk, run",
        "leaving the ground",
        "velocityY below zero",
        "exit time, then back"
    };

    St    _state = St.Locomotion;
    float _speed = 0f;
    float _velY  = 0f;
    bool  _grounded = true;
    bool  _jumpTrigger;
    float _inState;

    readonly Image[] _box  = new Image[4];
    readonly Text[]  _name = new Text[4];
    Text _speedLabel, _velLabel, _readout, _log;
    LabChip _groundChip;
    string _lastTransition = "-";

    protected override void Build()
    {
        BuildMachine();
        BuildParameters();
        BuildGlossary();
    }

    // ---- The machine -------------------------------------------------------
    void BuildMachine()
    {
        var card = LabUI.Card(Root, "M", "Base layer  -  the whole body", 0, 0, W, 268);
        LabUI.CardNote(card, "one state at a time, always");

        float bw = 300f, gap = 68f, x = 28f, y = LabUI.CardTop + 6f;
        Color[] cols = { LabTheme.Blue, LabTheme.Amber, LabTheme.Violet, LabTheme.Green };

        for (int i = 0; i < 4; i++)
        {
            float bx = x + i * (bw + gap);
            var box = LabUI.Round(card, "S" + i, LabTheme.Surface2, LabUI.CardRadius).At(bx, y, bw, 104);
            _box[i] = box;
            _name[i] = LabUI.Label(box.transform, "n", StateName[i], 22, cols[i],
                                   TextAnchor.UpperLeft, FontStyle.Bold).At(22, 20, bw - 44, 28);
            LabUI.Label(box.transform, "d", StateNote[i], LabTheme.Small, LabTheme.InkDim).At(22, 54, bw - 44, 36);

            if (i < 3)
            {
                LabUI.Box(card, "wire", LabTheme.Line).At(bx + bw + 10f, y + 52f, gap - 20f, 2);
                LabUI.Label(card, "cond",
                            i == 0 ? "Jump" : i == 1 ? "velY < 0" : "grounded",
                            LabTheme.Caption, LabTheme.InkDim, TextAnchor.MiddleCenter)
                    .At(bx + bw - 10f, y + 60f, gap + 20f, 20);
            }
        }

        LabUI.Box(card, "back", LabTheme.Line).At(28, y + 122f, W - 56, 2);
        LabUI.Label(card, "backc", "exit time  ->  back to Locomotion", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.MiddleCenter).At(28, y + 128f, W - 56, 20);
    }

    // ---- The parameters ------------------------------------------------------
    void BuildParameters()
    {
        var card = LabUI.Card(Root, "P", "Parameters  -  the only window between your code and the Animator", 0, 292, W, 268);

        _speedLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 460, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 26f, 460, 22, 0f, 6f, _speed, LabTheme.Blue,
                     v => { _speed = v; Refresh(); });

        _velLabel = LabUI.Label(card, "vk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 66f, 460, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 92f, 460, 22, -5f, 5f, _velY, LabTheme.Violet,
                     v => { _velY = v; Refresh(); });

        LabUI.Chip(card, "SetTrigger(\"Jump\")", 540, LabUI.CardTop + 20f, 250, 46, LabTheme.Amber,
                   () => { _jumpTrigger = true; _lastTransition = "trigger set - waiting for a transition to take it"; }).AsAction();
        _groundChip = LabUI.Chip(card, "grounded", 540, LabUI.CardTop + 78f, 250, 46, LabTheme.Green,
                                 () => { _grounded = !_grounded; Refresh(); });

        LabUI.Label(card, "note",
            "Notice what your code never does: it never plays a clip. It sets a float, a bool and a trigger, and the " +
            "Animator decides. That separation is the answer to this question - all the animation logic lives in one " +
            "place, and the code cannot get it wrong.",
            LabTheme.Body, LabTheme.InkMid).At(830, LabUI.CardTop, W - 886, 110);

        LabUI.Hairline(card, 830, LabUI.CardTop + 120f, W - 886);
        _readout = LabUI.Label(card, "r", "", 20, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(830, LabUI.CardTop + 132f, W - 886, 28);
        _log = LabUI.Label(card, "l", "", LabTheme.Small, LabTheme.InkDim).At(830, LabUI.CardTop + 162f, W - 886, 40);
    }

    void BuildGlossary()
    {
        var card = LabUI.Card(Root, "G", "The five words, and what each actually is", 0, 584, W, 196);

        float cw = (W - 56f - 48f) / 5f;
        Word(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue,   "State", "One clip, or one blend tree, playing now.");
        Word(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Amber,  "Transition", "A bridge between two states, with a condition, a duration and an exit time.");
        Word(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Green,  "Parameter", "The only window your code has: float, int, bool, trigger.");
        Word(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Cyan,   "Blend Tree", "Several clips mixed by one float. Idle at 0, walk at 3, run at 6.");
        Word(card, 28 + (cw + 12f) * 4f, cw, LabTheme.Violet, "Layer", "A second state machine running alongside, masked to certain bones.");
    }

    void Word(Transform card, float x, float w, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "W", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, w, 108);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "n", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 20, w - 40, 24);
        LabUI.Label(box.transform, "b", body, LabTheme.Caption, LabTheme.InkMid).At(20, 48, w - 40, 52);
    }

    // ---- The machine actually runs ---------------------------------------------
    public override void Tick()
    {
        _inState += Time.deltaTime;
        St before = _state;

        switch (_state)
        {
            case St.Locomotion:
                if (_jumpTrigger) { _jumpTrigger = false; Go(St.Jump, "Jump trigger consumed"); }
                break;
            case St.Jump:
                if (_velY < 0f) Go(St.Fall, "velocityY dropped below zero");
                break;
            case St.Fall:
                if (_grounded) Go(St.Land, "grounded became true");
                break;
            case St.Land:
                if (_inState > 0.6f) Go(St.Locomotion, "exit time reached");
                break;
        }

        if (before != _state) { /* transition recorded above */ }
        Refresh();
    }

    void Go(St next, string why)
    {
        _state = next;
        _inState = 0f;
        _lastTransition = why;
    }

    void Refresh()
    {
        if (_speedLabel == null) return;

        _speedLabel.text = "Speed   " + _speed.ToString("0.00") + "   (float)";
        _velLabel.text   = "velocityY   " + _velY.ToString("0.00") + "   (float)";
        _groundChip.SetSelected(_grounded);
        _groundChip.SetText(_grounded ? "grounded  =  true" : "grounded  =  false");

        Color[] cols = { LabTheme.Blue, LabTheme.Amber, LabTheme.Violet, LabTheme.Green };
        for (int i = 0; i < 4; i++)
        {
            bool on = (int)_state == i;
            _box[i].color = on ? cols[i].A(0.18f) : LabTheme.Surface2;
            _name[i].color = on ? cols[i] : cols[i].A(0.55f);
        }

        _readout.text = "state:  " + StateName[(int)_state] + "   (" + _inState.ToString("0.0") + "s)";
        _log.text = "last transition:  " + _lastTransition +
                    (_jumpTrigger ? "\ntrigger Jump is still set - nothing has taken it yet" : "");
    }
}
