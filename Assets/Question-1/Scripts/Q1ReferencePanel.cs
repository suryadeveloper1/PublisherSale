using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the one rule that falls out of the phase order, and a live
/// lookup that shows Awake finding nothing while Start finds the manager.
/// </summary>
public class Q1ReferencePanel : LabPanel
{
    public override string TabName { get { return "Mine, and theirs"; } }

    GameObject _batch;
    Q1Reader   _reader;
    Text       _awakeResult, _startResult, _verdict;
    int        _runs;

    protected override void Build()
    {
        BuildRule();
        BuildLive();
    }

    // ---- The rule --------------------------------------------------------
    void BuildRule()
    {
        float cw = (W - 24f) / 2f;

        var yes = LabUI.Card(Root, "Yes", "In Awake - your own things", 0, 0, cw, 300);
        LabUI.Box(yes, "acc", LabTheme.Green).At(0, 0, cw, 3);
        Item(yes, 0, LabTheme.Green, "GetComponent, cached",
             "rb = GetComponent<Rigidbody>();  it is on this object, so it already exists.");
        Item(yes, 1, LabTheme.Green, "Your own lists and arrays",
             "Nothing outside is involved, so nothing can be half-built.");
        Item(yes, 2, LabTheme.Green, "Instance = this",
             "Claim your own singleton slot early, so anyone asking in Start finds it.");

        var no = LabUI.Card(Root, "No", "In Awake - anybody else's things", cw + 24f, 0, cw, 300);
        LabUI.Box(no, "acc", LabTheme.Red).At(0, 0, cw, 3);
        Item(no, 0, LabTheme.Red, "Another object's Instance",
             "It may not have run its own Awake yet. You get null, or worse, sometimes not.");
        Item(no, 1, LabTheme.Red, "FindAnyObjectByType for a manager",
             "It finds the object, but the object has not set itself up.");
        Item(no, 2, LabTheme.Red, "Subscribing to someone else's event",
             "The event may not exist yet - and this belongs in OnEnable anyway.");
    }

    void Item(Transform card, int i, Color c, string head, string body)
    {
        float y = LabUI.CardTop + i * 74f;
        float w = ((RectTransform)card).sizeDelta.x;
        LabUI.Box(card, "d", c).At(28, y + 4, 3, 44);
        LabUI.Label(card, "h", head, 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(44, y, w - 72, 22);
        LabUI.Label(card, "b", body, LabTheme.Small, LabTheme.InkMid).At(44, y + 24, w - 72, 44);
    }

    // ---- The live lookup ------------------------------------------------------
    void BuildLive()
    {
        var card = LabUI.Card(Root, "Live", "Ask for the same manager twice, from two different phases", 0, 324, W, 456);

        LabUI.Label(card, "code",
            "<b>void Awake()</b>   { nullInAwake = Q1Manager.Instance == null; }\n" +
            "<b>void Start()</b>   { nullInStart = Q1Manager.Instance == null; }",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, W - 56, 52);
        LabUI.Label(card, "codeNote",
            "The reader object is created first, the manager second - the arrangement you get by accident all the time.",
            LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 56, W - 56, 22);

        LabUI.Chip(card, "Load reader, then manager", 28, 170, 270, 40, LabTheme.Blue, Run).AsAction();

        float bw = (W - 56f - 24f) / 2f;
        _awakeResult = Result(card, 28,            234, bw, "FROM Awake", "not run yet");
        _startResult = Result(card, 28 + bw + 24f, 234, bw, "FROM Start", "not run yet");

        _verdict = LabUI.Label(card, "v",
            "Press the button. Then press it again a few times - the Awake result is allowed to change, and that is " +
            "the point.",
            LabTheme.Body, LabTheme.InkDim).At(28, 372, W - 56, 66);
    }

    Text Result(Transform card, float x, float y, float w, string kicker, string initial)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 116);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        return LabUI.Label(box.transform, "v", initial, 26, LabTheme.InkDim,
                           TextAnchor.UpperLeft, FontStyle.Bold).At(20, 44, w - 40, 56);
    }

    void Run()
    {
        if (_batch != null) Object.Destroy(_batch);

        _batch = new GameObject("Q1 Reference Batch");
        _batch.SetActive(false);

        var readerGo = new GameObject("Reader");
        readerGo.transform.SetParent(_batch.transform, false);
        _reader = readerGo.AddComponent<Q1Reader>();

        var mgrGo = new GameObject("Manager");
        mgrGo.transform.SetParent(_batch.transform, false);
        mgrGo.AddComponent<Q1Manager>();

        _batch.SetActive(true);
        _runs++;
    }

    public override void Tick()
    {
        if (_reader == null || !_reader.Ran) return;

        _awakeResult.text  = _reader.NullInAwake ? "null" : "found it";
        _awakeResult.color = _reader.NullInAwake ? LabTheme.Red : LabTheme.Amber;

        _startResult.text  = _reader.NullInStart ? "null" : "found it";
        _startResult.color = _reader.NullInStart ? LabTheme.Red : LabTheme.Green;

        _verdict.text =
            (_reader.NullInAwake
                ? LabTheme.Tag(LabTheme.Red) + "<b>Awake got null.</b></color>  The manager had not claimed Instance yet."
                : LabTheme.Tag(LabTheme.Amber) + "<b>Awake got lucky this time.</b></color>  It ran after the manager - " +
                  "which is exactly the problem, because nothing guarantees that.") +
            "\n\nStart never has this trouble. Every Awake in the scene is finished before the first Start begins, so " +
            "by then the manager exists whatever order Unity chose. Run " + _runs + ".";
        _reader.Ran = false;   // one update per run is enough
    }
}
