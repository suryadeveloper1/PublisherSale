using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - one situation, three real decision-makers, side by side.
/// </summary>
public class Q80ThreePanel : LabPanel
{
    public override string TabName { get { return "Three brains, one situation"; } }

    readonly Q80Blackboard _bb = new Q80Blackboard();
    readonly Q80Fsm _fsm = new Q80Fsm();
    readonly Q80Tree _tree = new Q80Tree();
    readonly Q80Utility _util = new Q80Utility();

    LabChip _seeChip, _ammoChip;
    Text _hpLabel, _distLabel;
    Text _fsmState, _fsmCount, _btAction, _btBranch, _utilAction;
    RectTransform _bars;

    protected override void Build()
    {
        BuildInputs();
        BuildBrains();
        Refresh();
    }

    void BuildInputs()
    {
        var card = LabUI.Card(Root, "I", "The situation - one blackboard, shared by all three", 0, 0, W, 236);
        LabUI.CardNote(card, "sensing writes here, deciding reads it");

        _hpLabel = LabUI.Label(card, "hl", "", LabTheme.Caption, LabTheme.InkDim,
                               TextAnchor.UpperLeft, FontStyle.Bold).At(28, 76, 480, 18);
        LabUI.Slider(card, 28, 100, 480, 22, 0f, 100f, _bb.Health, LabTheme.Green,
                     v => { _bb.Health = v; Refresh(); });

        _distLabel = LabUI.Label(card, "dl", "", LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(28, 142, 480, 18);
        LabUI.Slider(card, 28, 166, 480, 22, 0f, 20f, _bb.Distance, LabTheme.Blue,
                     v => { _bb.Distance = v; Refresh(); });

        _seeChip = LabUI.Chip(card, "Can see the player", 560, 76, 280, 44, LabTheme.Cyan,
                              () => { _bb.CanSeePlayer = !_bb.CanSeePlayer; Refresh(); }, 17);
        _ammoChip = LabUI.Chip(card, "Has ammunition", 560, 132, 280, 44, LabTheme.Amber,
                               () => { _bb.Ammo = _bb.Ammo > 0 ? 0 : 6; Refresh(); }, 17);

        LabUI.Label(card, "n",
            "<b>Nothing below owns this data.</b>  The three decision-makers read the same four values and each " +
            "reaches its own conclusion - which is exactly why you can move from one to another without rewriting " +
            "the sensing half of your AI.",
            LabTheme.Body, LabTheme.InkMid).At(880, 76, W - 936, 120);
    }

    void BuildBrains()
    {
        float cw = (W - 24f) / 3f - 16f;

        // ---- FSM ----
        var a = LabUI.Card(Root, "F", "Finite state machine", 0, 260, cw, 520);
        LabUI.Box(a, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a, "q", "\"Which state am I in?\"", 19, LabTheme.Amber, TextAnchor.UpperLeft)
            .At(28, LabUI.CardTop, cw - 56, 30);
        _fsmState = LabUI.Label(a, "s", "", 38, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 40f, cw - 56, 50);
        _fsmCount = LabUI.Label(a, "c", "", LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 96f, cw - 56, 24);
        LabUI.Label(a, "b",
            "Five states here, and every one of them needs a transition written to every other that can follow it. " +
            "The states are easy; the transitions are the work.\n\n" +
            "<b>At fourteen states there are 182 possible pairs.</b>  A new behaviour has to be wired into all the " +
            "old ones, which is exactly why each addition breaks two things that used to work.\n\n" +
            "It is still the right tool for three to six states with clear rules - a door, a lift, a turret. The " +
            "problem is not the pattern, it is using it past the size it was good at.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 130f, cw - 56, 320);

        // ---- BT ----
        var b = LabUI.Card(Root, "B", "Behaviour tree", cw + 24f, 260, cw, 520);
        LabUI.Box(b, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b, "q", "\"What is the highest thing I can do?\"", 19, LabTheme.Green, TextAnchor.UpperLeft)
            .At(28, LabUI.CardTop, cw - 56, 30);
        _btAction = LabUI.Label(b, "s", "", 38, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 40f, cw - 56, 50);
        _btBranch = LabUI.Label(b, "c", "", LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 96f, cw - 56, 24);
        LabUI.Label(b, "b",
            "A selector asks its branches from the top and takes the first one that can run: <b>flee if hurt, fight " +
            "if the player is visible, otherwise patrol</b>.\n\n" +
            "<b>There are no transitions at all - only priority.</b>  Adding a behaviour is adding a branch, and the " +
            "existing branches are not touched. That single property is the whole reason to move.\n\n" +
            "The cost is debugging: when it does something odd you have to work out where in the tree it stopped, " +
            "and that is harder to see than a state name.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 130f, cw - 56, 320);

        // ---- Utility ----
        var c = LabUI.Card(Root, "U", "Utility", (cw + 24f) * 2f, 260, cw, 520);
        LabUI.Box(c, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(c, "q", "\"What scores highest right now?\"", 19, LabTheme.Violet, TextAnchor.UpperLeft)
            .At(28, LabUI.CardTop, cw - 56, 30);
        _utilAction = LabUI.Label(c, "s", "", 38, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 40f, cw - 56, 50);

        _bars = LabUI.NewRect(c, "Bars").At(28, LabUI.CardTop + 106f, cw - 56, 190);

        LabUI.Label(c, "b",
            "Every option is scored by its own function and the highest wins - so priority is not fixed, it emerges " +
            "from the numbers.\n\n" +
            "<b>Best where \"most important right now\" genuinely changes moment to moment</b> - a survival game, a " +
            "sim. The cost is that tuning the numbers is a craft, and a badly weighted function produces an AI that " +
            "makes decisions nobody can explain.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 310f, cw - 56, 150);
    }

    void Refresh()
    {
        _seeChip.SetSelected(_bb.CanSeePlayer);
        _ammoChip.SetSelected(_bb.Ammo > 0);
        _hpLabel.text = "HEALTH  " + Mathf.RoundToInt(_bb.Health) + "%";
        _distLabel.text = "DISTANCE TO PLAYER  " + _bb.Distance.ToString("0.0") + " m";

        var state = _fsm.Tick(_bb);
        _fsmState.text = state.ToString();
        _fsmCount.text = _fsm.TransitionsTaken + " transitions taken so far  -  182 possible at 14 states";

        _btAction.text = _tree.Tick(_bb);
        _btBranch.text = "selector took branch " + _tree.LastBranch;

        _utilAction.text = _util.Tick(_bb);
        DrawBars();
    }

    void DrawBars()
    {
        BeginPool();

        float w = _bars.sizeDelta.x;
        for (int i = 0; i < _util.Scores.Count; i++)
        {
            var o = _util.Scores[i];
            float y = i * 36f;

            var t = PoolText(_bars);
            t.text = o.Name;
            t.color = LabTheme.InkMid;
            t.fontSize = LabTheme.Small;
            t.fontStyle = FontStyle.Normal;
            t.alignment = TextAnchor.MiddleLeft;
            Place(t.rectTransform, 0f, y, 190f, 22f);

            var back = PoolBox(_bars);
            back.color = LabTheme.Surface2;
            back.raycastTarget = false;
            Place(back.rectTransform, 196f, y + 5f, w - 250f, 12f);

            var fill = PoolBox(_bars);
            fill.color = o.Score > 0.5f ? LabTheme.Violet : LabTheme.Violet.A(0.45f);
            fill.raycastTarget = false;
            Place(fill.rectTransform, 196f, y + 5f, Mathf.Max(2f, (w - 250f) * o.Score), 12f);

            var v = PoolText(_bars);
            v.text = o.Score.ToString("0.00");
            v.color = LabTheme.InkDim;
            v.fontSize = LabTheme.Caption;
            v.fontStyle = FontStyle.Normal;
            v.alignment = TextAnchor.MiddleRight;
            Place(v.rectTransform, w - 50f, y, 50f, 22f);
        }

        EndPool();
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }
}
