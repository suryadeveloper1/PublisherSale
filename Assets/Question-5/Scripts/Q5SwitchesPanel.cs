using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - four switches at four different depths, applied to a real object.
/// </summary>
public class Q5SwitchesPanel : LabPanel
{
    public override string TabName { get { return "Four switches"; } }

    const int Rows = 5;
    static readonly string[] Checks =
    {
        "Object still exists   (go == null)",
        "GameObject active",
        "Script enabled",
        "Update still running",
        "Child still visible",
    };

    RectTransform _stage;
    GameObject _go;
    Q5Subject _subject;
    Image _body, _child;

    readonly Text[] _value = new Text[Rows];
    readonly Image[] _rowBg = new Image[Rows];
    Text _log, _updates;

    int   _lastCount;
    float _sampleT;
    bool  _running;

    protected override void Build()
    {
        BuildStage();
        BuildSwitches();
        BuildStatus();
        BuildTable();
        Spawn();
    }

    void BuildStage()
    {
        var card = LabUI.Card(Root, "Stage", "The object", 0, 0, 560, 470);
        LabUI.CardNote(card, "a real GameObject");

        var stage = LabUI.Box(card, "Arena", LabTheme.Bg).At(28, LabUI.CardTop, 504, 268);
        stage.gameObject.AddComponent<RectMask2D>();
        _stage = (RectTransform)stage.transform;

        _updates = LabUI.Label(card, "u", "", 17, LabTheme.InkMid).At(28, 352, 504, 26);
        LabUI.Label(card, "h",
            "The white square is the object. The small blue one is its child - watch what happens to it.",
            LabTheme.Small, LabTheme.InkDim).At(28, 384, 504, 60);
    }

    void BuildSwitches()
    {
        var card = LabUI.Card(Root, "Switches", "The four switches", 584, 0, 560, 470);
        LabUI.CardNote(card, "shallow to deep");

        Switch(card, 0, LabTheme.Blue,   "script.enabled = false",
               "Stops this one component's Update. Nothing else changes.", () => { if (_subject != null) _subject.enabled = false; });
        Switch(card, 1, LabTheme.Amber,  "gameObject.SetActive(false)",
               "Whole object and every child off. OnDisable fires.", () => { if (_go != null) _go.SetActive(false); });
        Switch(card, 2, LabTheme.Red,    "Destroy(gameObject)",
               "Gone for good - but at the end of the frame, not on this line.", () => { if (_go != null) Object.Destroy(_go); });
        Switch(card, 3, LabTheme.Violet, "DestroyImmediate(gameObject)",
               "Gone on this very line. Editor tooling only, never in game code.", () => { if (_go != null) Object.DestroyImmediate(_go); });

        LabUI.Chip(card, "Rebuild the object", 28, LabUI.CardTop + 4 * 76 + 8, 504, 44, LabTheme.Green, Spawn, 16).AsAction();
    }

    void Switch(Transform card, int i, Color c, string title, string sub, UnityEngine.Events.UnityAction act)
    {
        float y = LabUI.CardTop + i * 76;
        var chip = LabUI.Chip(card, "", 28, y, 504, 66, c, act);
        chip.Label.gameObject.SetActive(false);
        chip.AsAction();
        LabUI.Label(chip.Root, "t", title, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(16, 10, 470, 24);
        LabUI.Label(chip.Root, "s", sub, 13, LabTheme.InkDim, TextAnchor.UpperLeft).At(16, 34, 470, 22);
    }

    void BuildStatus()
    {
        var card = LabUI.Card(Root, "Status", "What is true right now", 1168, 0, 624, 470);
        LabUI.CardNote(card, "live");

        for (int i = 0; i < Rows; i++)
        {
            float y = LabUI.CardTop + i * 42;
            _rowBg[i] = LabUI.Round(card, "r", LabTheme.Surface2.A(0.6f), 8).At(28, y, 568, 36);
            LabUI.Label(_rowBg[i].transform, "n", Checks[i], LabTheme.Small, LabTheme.InkMid,
                        TextAnchor.MiddleLeft).At(14, 0, 400, 36);
            _value[i] = LabUI.Label(_rowBg[i].transform, "v", "", 15, LabTheme.Ink,
                                    TextAnchor.MiddleRight, FontStyle.Bold).At(300, 0, 254, 36);
        }

        LabUI.Label(card, "lh", "LIFECYCLE EVENTS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 292, 568, 20);
        LabUI.Hairline(card, 28, 314, 568);
        _log = LabUI.Label(card, "l", "", 14, LabTheme.InkMid).At(28, 324, 568, 130);
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "Table", "The whole answer in one table", 0, 494, W, 286);

        LabUI.Label(card, "h1", "SWITCH",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 320, 20);
        LabUI.Label(card, "h2", "WHAT HAPPENS", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(380,  LabUI.CardTop, 520, 20);
        LabUI.Label(card, "h3", "WHEN",         LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(930,  LabUI.CardTop, 340, 20);
        LabUI.Label(card, "h4", "USE IT FOR",   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1300, LabUI.CardTop, 464, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 104, LabTheme.Blue,   "enabled = false",     "That one component stops updating",              "immediately",              "Pausing a script for a moment");
        Row(card, 148, LabTheme.Amber,  "SetActive(false)",    "Object and all children off, rendering too",     "immediately, OnDisable fires", "Pooling - hide it and reuse it later");
        Row(card, 192, LabTheme.Red,    "Destroy(obj)",        "Object gone for good",                          "end of the frame, not this line", "Something you will never need again");
        Row(card, 236, LabTheme.Violet, "DestroyImmediate()",  "Object gone on this very line",                 "immediately",              "Editor scripts only. Never in game code");
    }

    void Row(Transform card, float y, Color c, string a, string b, string cc, string d)
    {
        LabUI.Box(card, "dot", c).At(28, y + 4, 4, 22);
        LabUI.Label(card, "a", a,  17, c,              TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 330, 26);
        LabUI.Label(card, "b", b,  16, LabTheme.Ink,   TextAnchor.UpperLeft).At(380,  y, 540, 26);
        LabUI.Label(card, "c", cc, 16, LabTheme.InkMid,TextAnchor.UpperLeft).At(930,  y, 360, 26);
        LabUI.Label(card, "d", d,  16, LabTheme.InkMid,TextAnchor.UpperLeft).At(1300, y, 464, 26);
    }

    // =========================================================================
    void Spawn()
    {
        if (_go != null) Object.Destroy(_go);
        Q5Subject.ClearLog();

        _go = new GameObject("Enemy", typeof(RectTransform));
        var rt = (RectTransform)_go.transform;
        rt.SetParent(_stage, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(110f, 110f);
        rt.anchoredPosition = new Vector2(-40f, 0f);

        _body = _go.AddComponent<Image>();
        _body.sprite = LabTheme.RoundedRect(12);
        _body.type = Image.Type.Sliced;
        _body.pixelsPerUnitMultiplier = 1f;
        _body.color = LabTheme.Ink;
        _body.raycastTarget = false;

        LabUI.Label(rt, "n", "Enemy", 14, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        _child = LabUI.Centered(rt, "Weapon", LabTheme.Blue, 8, 108f, 0f, 68f, 68f);
        LabUI.Label(_child.transform, "cn", "child", 12, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        _subject = _go.AddComponent<Q5Subject>();
        _lastCount = Q5Subject.GlobalUpdateCalls;
        _sampleT = 0f;
        _running = true;
    }

    public override void OnShow() { Spawn(); }

    // =========================================================================
    public override void Tick()
    {
        // Is Update actually being called? Sample the counter over half a second.
        _sampleT += Time.unscaledDeltaTime;
        if (_sampleT >= 0.5f)
        {
            _running = Q5Subject.GlobalUpdateCalls > _lastCount;
            _lastCount = Q5Subject.GlobalUpdateCalls;
            _sampleT = 0f;
        }

        bool exists = _go != null;
        bool active = exists && _go.activeSelf;
        bool scriptOn = exists && _subject != null && _subject.enabled;
        bool childOn = _child != null && _child.gameObject.activeInHierarchy;

        Set(0, exists,   exists ? "yes" : "no  -  it is null now");
        Set(1, active,   !exists ? "-" : active ? "yes" : "no");
        Set(2, scriptOn, !exists ? "-" : scriptOn ? "yes" : "no");
        Set(3, _running && scriptOn && active, _running && exists ? "yes" : "no");
        Set(4, childOn,  !exists ? "-" : childOn ? "yes" : "no");

        _updates.text = exists && _subject != null
            ? "Update has run " + LabTheme.Tag(LabTheme.Ink) + "<b>" + _subject.UpdateCalls + "</b></color> times on this object"
            : LabTheme.Tag(LabTheme.Red) + "The object is gone. There is nothing left to count.</color>";

        _log.text = Q5Subject.Log.Count == 0 ? "(nothing yet)" : string.Join("\n", Q5Subject.Log.ToArray());
    }

    void Set(int i, bool good, string text)
    {
        _value[i].text = text;
        _value[i].color = good ? LabTheme.Green : LabTheme.Red;
        _rowBg[i].color = good ? LabTheme.Surface2.A(0.6f) : LabTheme.Red.A(0.10f);
    }
}
