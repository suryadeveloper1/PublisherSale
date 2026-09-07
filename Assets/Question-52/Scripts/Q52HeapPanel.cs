using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the managed heap, sampled every frame and drawn. Turn the
/// allocation on and the sawtooth appears for real.
/// </summary>
public class Q52HeapPanel : LabPanel
{
    public override string TabName { get { return "Watch the heap"; } }

    const int Samples = 150;
    const float GraphW = 1180f, GraphH = 230f;

    readonly long[] _history = new long[Samples];
    int _head;
    bool _leaking;
    int _perFrameBytes = 20000;
    byte[] _sink;
    int _collections, _lastCollectionCount;

    Transform _graph;
    Text _current, _peak, _collectLabel, _rateLabel, _verdict;
    LabChip _leakChip;

    protected override void Build()
    {
        BuildGraph();
        BuildControls();
        Refresh();
    }

    void BuildGraph()
    {
        var card = LabUI.Card(Root, "G", "The managed heap, sampled every frame", 0, 0, W, 396);
        LabUI.CardNote(card, "GC.GetTotalMemory, read once per Update");

        var stage = LabUI.Round(card, "S", LabTheme.Bg, LabUI.CardRadius).At(28, LabUI.CardTop, GraphW, GraphH + 20f);
        _graph = LabUI.NewRect(stage.transform, "Bars").At(10, 10, GraphW - 20f, GraphH);

        LabUI.Label(card, "ck", "MANAGED HEAP NOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(1240, LabUI.CardTop, 400, 18);
        _current = LabUI.Label(card, "c", "-", 44, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(1240, LabUI.CardTop + 22f, 400, 58);

        LabUI.Label(card, "pk", "PEAK IN THIS WINDOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(1240, LabUI.CardTop + 92f, 400, 18);
        _peak = LabUI.Label(card, "p", "-", 30, LabTheme.InkMid, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(1240, LabUI.CardTop + 114f, 400, 42);

        LabUI.Label(card, "gk", "COLLECTIONS SINCE THIS TAB OPENED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(1240, LabUI.CardTop + 166f, 400, 18);
        _collectLabel = LabUI.Label(card, "g", "0", 30, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(1240, LabUI.CardTop + 188f, 400, 42);

        LabUI.Label(card, "x", "150 frames of history  -  oldest on the left", LabTheme.Caption, LabTheme.InkDim)
            .At(28, LabUI.CardTop + GraphH + 30f, 800, 20);
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "C", "Allocate a little, every frame", 0, 420, W, 360);

        _leakChip = LabUI.Chip(card, "allocate every frame", 28, LabUI.CardTop, 280, 46, LabTheme.Red,
                               () => { _leaking = !_leaking; Refresh(); }, 16);
        LabUI.Chip(card, "Collect now", 324, LabUI.CardTop, 180, 46, LabTheme.InkDim,
                   () => { GC.Collect(); Refresh(); }).AsAction();

        _rateLabel = LabUI.Label(card, "rk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 68f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 92f, 620, 22, 1000f, 200000f, _perFrameBytes, LabTheme.Amber,
                     v => { _perFrameBytes = Mathf.RoundToInt(v); Refresh(); });

        LabUI.Label(card, "code",
            "void Update()\n" +
            "{\n" +
            "    var arr = new byte[" + "20000" + "];   <color=#FB7185>// thrown away immediately</color>\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop + 138f, 620, 96);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop, W - 756, 280);
    }

    public override void Tick()
    {
        if (_leaking) _sink = new byte[_perFrameBytes];

        _history[_head] = GC.GetTotalMemory(false);
        _head = (_head + 1) % Samples;

        int c = GC.CollectionCount(0);
        if (c != _lastCollectionCount)
        {
            if (_lastCollectionCount != 0) _collections += c - _lastCollectionCount;
            _lastCollectionCount = c;
        }

        Draw();
    }

    void Draw()
    {
        long min = long.MaxValue, max = 0;
        for (int i = 0; i < Samples; i++)
        {
            if (_history[i] == 0) continue;
            if (_history[i] < min) min = _history[i];
            if (_history[i] > max) max = _history[i];
        }
        if (min == long.MaxValue) { min = 0; max = 1; }
        long span = Math.Max(1, max - min);

        float bw = (GraphW - 20f) / Samples;
        BeginPool();
        for (int i = 0; i < Samples; i++)
        {
            int idx = (_head + i) % Samples;
            if (_history[idx] == 0) continue;

            float t = (_history[idx] - min) / (float)span;
            float h = Mathf.Max(3f, t * (GraphH - 10f));
            var b = PoolBox(_graph);
            b.color = _leaking ? LabTheme.Red.A(0.85f) : LabTheme.Green.A(0.85f);
            b.At(i * bw, GraphH - h, Mathf.Max(2f, bw - 1f), h);
        }
        EndPool();

        long now = _history[(_head - 1 + Samples) % Samples];
        _current.text = Pretty(now);
        _current.color = _leaking ? LabTheme.Red : LabTheme.Green;
        _peak.text = Pretty(max);
        _collectLabel.text = _collections.ToString();
    }

    void Refresh()
    {
        _leakChip.SetSelected(_leaking);
        _leakChip.SetText(_leaking ? "allocating every frame" : "allocate every frame");
        _rateLabel.text = "BYTES PER FRAME   " + Pretty(_perFrameBytes);

        _verdict.text = _leaking
            ? LabTheme.Tag(LabTheme.Red) + "<b>That is the sawtooth.</b></color>\n\n" +
              "Every climb is allocation accumulating. Every straight drop is the collector running - and that " +
              "drop is a frame the player felt.\n\n" +
              "At " + Pretty(_perFrameBytes) + " a frame and 60 FPS that is " +
              Pretty((long)_perFrameBytes * 60) + " a second, from one line.\n\n" +
              "<b>And notice what the drops do not do:</b> the low point does not go back to where it started. " +
              "Unity's managed heap grows and does not shrink - the collector frees the memory for reuse, but it " +
              "stays with Unity rather than going back to the operating system.\n\n" +
              "Drag the rate down to a thousand bytes. Still a sawtooth, just a slower one - which is why 200 bytes " +
              "a frame is worth caring about."
            : LabTheme.Tag(LabTheme.Green) + "<b>Flat, or nearly.</b></color>\n\n" +
              "Nothing is being allocated on purpose, so the line only moves when something else in the scene " +
              "asks for memory.\n\n" +
              "Turn the switch on and watch the shape change within a couple of seconds. The graph is the same " +
              "shape you get in the Profiler's Memory tab, and recognising it is most of diagnosing this problem.";
    }

    static string Pretty(long b)
    {
        if (b >= 1048576) return (b / 1048576f).ToString("0.0") + " MB";
        if (b >= 1024)    return (b / 1024f).ToString("0.0") + " KB";
        return b + " B";
    }
}
