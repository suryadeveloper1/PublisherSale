using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - why subscribe and unsubscribe have to be a matched pair, measured,
/// plus the Instantiate case that breaks the tidy story.
/// </summary>
public class Q1PairsPanel : LabPanel
{
    public override string TabName { get { return "Pairs, and Instantiate"; } }

    class Row
    {
        public Q1Subscriber Sub;
        public Text Count, Verdict;
        public Color Accent;
    }

    readonly Row[] _rows = new Row[3];
    GameObject _host;
    Text _cycles, _fired;
    int  _cycleCount, _fireCount;

    protected override void Build()
    {
        BuildPairs();
        BuildInstantiate();
    }

    // ---- Matched pairs, measured ------------------------------------------
    void BuildPairs()
    {
        var card = LabUI.Card(Root, "Pairs", "Three pairings, one event, the same number of enable-disable cycles", 0, 0, W, 452);
        _cycles = LabUI.CardNote(card, "0 cycles");

        LabUI.Chip(card, "Disable, then enable",  28,  104, 216, 40, LabTheme.Amber, Cycle).AsAction();
        LabUI.Chip(card, "Fire the event once",   256, 104, 216, 40, LabTheme.Green, Fire).AsAction();
        LabUI.Chip(card, "Start over",            484, 104, 130, 40, LabTheme.InkDim, Reset).AsAction();
        _fired = LabUI.Label(card, "f", "Nothing fired yet.", LabTheme.Small, LabTheme.InkDim)
            .At(628, 114, W - 684, 24);

        LabUI.Hairline(card, 28, 166, W - 56);
        LabUI.Label(card, "h1", "SUBSCRIBE / UNSUBSCRIBE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  180, 380, 18);
        LabUI.Label(card, "h2", "TIMES CALLED",            LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(430, 180, 200, 18);
        LabUI.Label(card, "h3", "WHAT THAT MEANS",         LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(650, 180, W - 706, 18);

        MakeRow(card, 0, 206, LabTheme.Green,  "OnEnable  +  OnDisable",  Q1Subscriber.Pair.EnableDisable);
        MakeRow(card, 1, 286, LabTheme.Red,    "OnEnable  +  OnDestroy",  Q1Subscriber.Pair.EnableDestroy);
        MakeRow(card, 2, 366, LabTheme.Amber,  "Awake  +  OnDisable",     Q1Subscriber.Pair.AwakeDisable);

        Reset();
    }

    void MakeRow(Transform card, int i, float y, Color c, string label, Q1Subscriber.Pair mode)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 50);
        LabUI.Label(card, "n", label, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 380, 24);
        LabUI.Label(card, "sub",
                    mode == Q1Subscriber.Pair.EnableDisable ? "the matched pair"
                  : mode == Q1Subscriber.Pair.EnableDestroy ? "subscribes again on every enable"
                  : "unsubscribes once, and never comes back",
                    LabTheme.Small, LabTheme.InkDim).At(46, y + 26, 380, 22);

        var count   = LabUI.Label(card, "c", "0", 30, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(430, y, 200, 40);
        var verdict = LabUI.Label(card, "v", "", LabTheme.Small, LabTheme.InkMid).At(650, y + 2, W - 706, 50);

        _rows[i] = new Row { Count = count, Verdict = verdict, Accent = c };
        _rows[i].Sub = null;
        _rowModes[i] = mode;
    }

    readonly Q1Subscriber.Pair[] _rowModes = new Q1Subscriber.Pair[3];

    void Reset()
    {
        if (_host != null) Object.Destroy(_host);
        Q1Events.Clear();

        _host = new GameObject("Q1 Subscribers");
        for (int i = 0; i < _rows.Length; i++)
        {
            var go = new GameObject(_rowModes[i].ToString());
            go.transform.SetParent(_host.transform, false);
            var sub = go.AddComponent<Q1Subscriber>();
            sub.Mode = _rowModes[i];
            // The component was added while the object was already active, so its
            // Awake and OnEnable have both run by the time we get here.
            _rows[i].Sub = sub;
        }
        _cycleCount = 0;
        _fireCount = 0;
        Redraw();
        if (_fired != null) _fired.text = "Nothing fired yet.";
    }

    void Cycle()
    {
        if (_host == null) return;
        for (int i = 0; i < _rows.Length; i++)
        {
            var go = _rows[i].Sub.gameObject;
            go.SetActive(false);
            go.SetActive(true);
        }
        _cycleCount++;
        Redraw();
    }

    void Fire()
    {
        int listeners = Q1Events.Raise();
        _fireCount++;
        _fired.text = "Fired " + _fireCount + " time" + (_fireCount == 1 ? "" : "s") +
                      ".  Last one reached " + listeners + " listener" + (listeners == 1 ? "" : "s") + ".";
        Redraw();
    }

    void Redraw()
    {
        _cycles.text = _cycleCount + " enable-disable cycle" + (_cycleCount == 1 ? "" : "s");
        if (_fireCount == 0)
        {
            for (int i = 0; i < _rows.Length; i++)
            {
                _rows[i].Count.text = "-";
                _rows[i].Count.color = LabTheme.InkDim;
                _rows[i].Verdict.text = "Cycle a few times, then fire the event.";
            }
            return;
        }

        int expected = _fireCount;
        for (int i = 0; i < _rows.Length; i++)
        {
            int calls = _rows[i].Sub != null ? _rows[i].Sub.Calls : 0;
            _rows[i].Count.text  = calls.ToString();
            _rows[i].Count.color = calls == expected ? LabTheme.Green
                                 : calls == 0        ? LabTheme.Amber
                                                     : LabTheme.Red;

            _rows[i].Verdict.text =
                calls == expected
                    ? "Exactly once per event, however many times it was toggled."
                : calls == 0
                    ? "Silent. It came back enabled but never resubscribed - the bug nobody sees in the console."
                    : "Called " + calls + " times for " + expected + " event" + (expected == 1 ? "" : "s") +
                      ". One score change, several UI updates.";
        }
    }

    // ---- Instantiate ------------------------------------------------------------
    void BuildInstantiate()
    {
        var card = LabUI.Card(Root, "Inst", "Instantiate does not follow the tidy phase story", 0, 476, W, 304);

        LabUI.Label(card, "h1", "WHEN",              LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "AWAKE + ONENABLE",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(360, LabUI.CardTop, 420, 18);
        LabUI.Label(card, "h3", "START",             LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(820, LabUI.CardTop, W - 876, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        IRow(card, 106, LabTheme.Blue,   "Scene load",
             "Everybody's Awake, then everybody's OnEnable.",
             "After every Awake in the scene, before the first Update.");
        IRow(card, 162, LabTheme.Amber,  "Instantiate()",
             "On that very line, before Instantiate even returns.",
             "Later - just before the next Update.");
        IRow(card, 218, LabTheme.Violet, "Prefab was disabled",
             "Awake runs. OnEnable does not.",
             "Not until something enables it.");

        LabUI.Label(card, "note",
            "Which is why the value you set straight after <b>Instantiate</b> can be wiped: your line runs first, then " +
            "<b>Start</b> runs and overwrites it. Give the prefab its own <b>Init()</b> and call that - do not lean on Start.",
            LabTheme.Body, LabTheme.InkMid).At(28, 258, W - 56, 44);
    }

    void IRow(Transform card, float y, Color c, string when, string awake, string start)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 34);
        LabUI.Label(card, "a", when,  17, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 300, 36);
        LabUI.Label(card, "b", awake, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(360, y, 440, 36);
        LabUI.Label(card, "c", start, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(820, y, W - 876, 36);
    }
}
