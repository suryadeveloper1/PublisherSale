using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - spawn the objects for real, run the same work three ways, and
/// measure the frame time each way.
/// </summary>
public class Q37CostPanel : LabPanel
{
    public override string TabName { get { return "Measure all three"; } }

    static readonly string[] ModeName = { "One Update each", "Manager ticks them", "Manager, every 4th frame" };

    GameObject _host;
    Q37Manager _manager;
    readonly List<Q37Ticker> _tickers = new List<Q37Ticker>();

    int   _count = 2000;
    int   _mode;
    float _smoothed;

    // recorded results, one per mode
    readonly float[] _recorded = { -1f, -1f, -1f };
    readonly int[]   _recordedAt = { 0, 0, 0 };

    readonly LabChip[] _modeChips = new LabChip[3];
    Text _countLabel, _live, _fps, _verdict;
    readonly Text[] _resultValue = new Text[3];
    readonly Image[] _resultBar = new Image[3];

    protected override void Build()
    {
        BuildControls();
        BuildResults();
        Refresh();
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "C", "The same work, arranged three ways", 0, 0, W, 336);
        LabUI.CardNote(card, "real GameObjects, real frame time");

        _countLabel = LabUI.Label(card, "ck", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 640, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 640, 24, 0f, 4000f, _count, LabTheme.Blue,
                     v => { _count = Mathf.RoundToInt(v / 100f) * 100; Rebuild(); });

        for (int i = 0; i < 3; i++)
        {
            int k = i;
            _modeChips[i] = LabUI.Chip(card, ModeName[i], 28 + i * 232f, LabUI.CardTop + 68f, 220, 46,
                                       i == 0 ? LabTheme.Red : i == 1 ? LabTheme.Green : LabTheme.Cyan,
                                       () => { _mode = k; Apply(); Refresh(); }, 15);
        }

        LabUI.Chip(card, "Record this mode", 28, LabUI.CardTop + 128f, 240, 46, LabTheme.Amber, Record).AsAction();

        LabUI.Label(card, "lk", "FRAME TIME NOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(724, LabUI.CardTop, 300, 18);
        _live = LabUI.Label(card, "l", "-", 60, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(724, LabUI.CardTop + 22f, 300, 74);
        _fps = LabUI.Label(card, "f", "", 22, LabTheme.InkDim, TextAnchor.UpperLeft).At(724, LabUI.CardTop + 100f, 300, 30);

        LabUI.Label(card, "b",
            "<b>The work inside is identical in all three.</b>  Each object adds a float to a counter and stops. " +
            "So whatever difference appears below is not the code - it is the cost of Unity crossing from the engine " +
            "into managed code, once per object per frame, plus the safety checks that come with each crossing.\n\n" +
            "Set the count to 4000 and switch between the first two modes. On a phone the gap is much wider.",
            LabTheme.Body, LabTheme.InkMid).At(1060, LabUI.CardTop, W - 1116, 200);
    }

    void BuildResults()
    {
        var card = LabUI.Card(Root, "R", "Recorded results", 0, 360, W, 420);

        for (int i = 0; i < 3; i++)
        {
            float y = LabUI.CardTop + i * 72f;
            Color c = i == 0 ? LabTheme.Red : i == 1 ? LabTheme.Green : LabTheme.Cyan;
            LabUI.Box(card, "d", c).At(28, y + 4, 3, 44);
            LabUI.Label(card, "n", ModeName[i], 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y + 6, 340, 26);
            _resultValue[i] = LabUI.Label(card, "v", "not recorded", 24, LabTheme.InkDim,
                                          TextAnchor.UpperLeft, FontStyle.Bold).At(400, y + 4, 260, 32);
            LabUI.Box(card, "tr", LabTheme.Surface2).At(680, y + 12, 620, 20);
            _resultBar[i] = LabUI.Box(card, "bar", c).At(680, y + 12, 4, 20);
        }

        _verdict = LabUI.Label(card, "v",
            "Record each mode at the same object count, then compare the three bars.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 232f, 1272, 110);

        LabUI.Label(card, "b",
            "<b>Two honest caveats</b>\n\n" +
            "This is a desktop editor, which is the most forgiving machine this test will ever run on. On a mid-range " +
            "phone the first mode is far worse than it looks here.\n\n" +
            "And frame time is noisy. Let it settle for a second before recording, and record each mode twice - if " +
            "the two readings disagree, the difference you are looking at is not real.",
            LabTheme.Body, LabTheme.InkMid).At(1340, LabUI.CardTop, W - 1396, 320);
    }

    public override void OnShow()
    {
        if (_host == null) Rebuild();
    }

    void Rebuild()
    {
        if (_host != null) Object.Destroy(_host);
        _tickers.Clear();

        _host = new GameObject("Q37 Host");
        _host.transform.position = new Vector3(0f, 0f, 400f);
        _manager = _host.AddComponent<Q37Manager>();

        for (int i = 0; i < _count; i++)
        {
            var go = new GameObject("T");
            go.transform.SetParent(_host.transform, false);
            var t = go.AddComponent<Q37Ticker>();
            _tickers.Add(t);
        }
        Apply();
        Refresh();
    }

    /// <summary>Switching mode is exactly this: whose Update is allowed to run.</summary>
    void Apply()
    {
        if (_manager == null) return;

        bool individual = _mode == 0;
        for (int i = 0; i < _tickers.Count; i++) _tickers[i].enabled = individual;

        _manager.All.Clear();
        if (!individual) _manager.All.AddRange(_tickers);
        _manager.Slice = _mode == 2 ? 4 : 1;
        _manager.enabled = !individual;
    }

    void Record()
    {
        _recorded[_mode] = _smoothed;
        _recordedAt[_mode] = _count;
        Refresh();
    }

    public override void Tick()
    {
        float ms = Time.unscaledDeltaTime * 1000f;
        _smoothed = _smoothed <= 0f ? ms : Mathf.Lerp(_smoothed, ms, 0.06f);

        _live.text = _smoothed.ToString("0.00") + " ms";
        _live.color = _smoothed < 16.6f ? LabTheme.Green : _smoothed < 33.3f ? LabTheme.Amber : LabTheme.Red;
        _fps.text = (1000f / Mathf.Max(0.01f, _smoothed)).ToString("0") + " FPS   -   " +
                    _tickers.Count + " objects";
    }

    void Refresh()
    {
        for (int i = 0; i < 3; i++) if (_modeChips[i] != null) _modeChips[i].SetSelected(i == _mode);
        _countLabel.text = _count + " OBJECTS";

        float worst = 0.01f;
        for (int i = 0; i < 3; i++) worst = Mathf.Max(worst, _recorded[i]);

        for (int i = 0; i < 3; i++)
        {
            float y = LabUI.CardTop + i * 72f;
            if (_recorded[i] < 0f)
            {
                _resultValue[i].text = "not recorded";
                _resultValue[i].color = LabTheme.InkDim;
                _resultBar[i].At(680, y + 12, 4, 20);
            }
            else
            {
                _resultValue[i].text = _recorded[i].ToString("0.00") + " ms   at " + _recordedAt[i];
                _resultValue[i].color = LabTheme.Ink;
                _resultBar[i].At(680, y + 12, Mathf.Max(4f, 620f * (_recorded[i] / worst)), 20);
            }
        }

        if (_recorded[0] > 0f && _recorded[1] > 0f && _recordedAt[0] == _recordedAt[1])
        {
            float saved = _recorded[0] - _recorded[1];
            _verdict.text = saved > 0.02f
                ? LabTheme.Tag(LabTheme.Green) + "<b>" + saved.ToString("0.00") + " ms a frame</b></color>, at " +
                  _recordedAt[0] + " objects, for identical work. That is " + (saved / Mathf.Max(0.001f, _recorded[0]) * 100f).ToString("0") +
                  "% of the frame, bought by moving the loop rather than changing anything inside it.\n\n" +
                  "The point is not that this is always worth doing. It is that the cost exists at all, and that it " +
                  "is per call rather than per line of your code."
                : "The two modes came out close on this machine. That happens on a desktop with a modern editor - " +
                  "raise the object count to 4000 and record again, or take the same test to a phone, where the " +
                  "per-call cost is much larger relative to everything else.";
        }
        else
        {
            _verdict.text = "Record each mode at the same object count, then compare the three bars.";
        }
    }
}
