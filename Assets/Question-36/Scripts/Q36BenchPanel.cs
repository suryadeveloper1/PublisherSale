using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - time the five lookups against each other, for real, on whatever
/// machine this is running on.
/// </summary>
public class Q36BenchPanel : LabPanel
{
    public override string TabName { get { return "Time them yourself"; } }

    const int Reps = 2000;

    class Bench
    {
        public string Name, Scope;
        public Color Colour;
        public Func<Q36BenchPanel, int> Run;
        public double Ms = -1.0;
        public Text Value;
        public Image Fill;
    }

    readonly List<Bench> _rows = new List<Bench>();
    GameObject _host;
    Rigidbody  _cached;
    Text _verdict, _note;
    int  _sink;

    protected override void Build()
    {
        BuildRows();
        BuildUI();
    }

    void BuildRows()
    {
        _rows.Add(new Bench {
            Name = "a cached field", Scope = "nothing is searched", Colour = LabTheme.Green,
            Run = p => { int n = 0; for (int i = 0; i < Reps; i++) if (p._cached != null) n++; return n; } });

        _rows.Add(new Bench {
            Name = "TryGetComponent<T>()", Scope = "this object's component list", Colour = LabTheme.Cyan,
            Run = p => { int n = 0; Rigidbody rb; for (int i = 0; i < Reps; i++) if (p._host.TryGetComponent(out rb)) n++; return n; } });

        _rows.Add(new Bench {
            Name = "GetComponent<T>()", Scope = "this object's component list", Colour = LabTheme.Blue,
            Run = p => { int n = 0; for (int i = 0; i < Reps; i++) if (p._host.GetComponent<Rigidbody>() != null) n++; return n; } });

        _rows.Add(new Bench {
            Name = "GetComponentInChildren<T>()", Scope = "the whole subtree", Colour = LabTheme.Amber,
            Run = p => { int n = 0; for (int i = 0; i < Reps; i++) if (p._host.GetComponentInChildren<BoxCollider>() != null) n++; return n; } });

        _rows.Add(new Bench {
            Name = "GameObject.Find(\"name\")", Scope = "every active object, by name", Colour = LabTheme.Red,
            Run = p => { int n = 0; for (int i = 0; i < Reps / 4; i++) if (GameObject.Find("Q36 Needle") != null) n++; return n; } });

        _rows.Add(new Bench {
            Name = "FindAnyObjectByType<T>()", Scope = "every object, by type", Colour = LabTheme.Red,
            Run = p => { int n = 0; for (int i = 0; i < Reps / 4; i++) if (UnityEngine.Object.FindAnyObjectByType<Q36Needle>() != null) n++; return n; } });
    }

    void BuildUI()
    {
        var card = LabUI.Card(Root, "B", "Six ways to reach the same component, timed", 0, 0, W, 500);
        LabUI.CardNote(card, Reps + " calls each  -  measured with Stopwatch");

        LabUI.Chip(card, "Run the benchmark", 28, LabUI.CardTop, 260, 46, LabTheme.Blue, RunAll).AsAction();
        _note = LabUI.Label(card, "n",
            "Two of these search nothing, two search one object, and two walk the whole scene. The gap between " +
            "them is the whole answer.",
            LabTheme.Small, LabTheme.InkDim).At(308, LabUI.CardTop + 10f, 700, 40);

        LabUI.Hairline(card, 28, LabUI.CardTop + 62f, W - 56);
        LabUI.Label(card, "h1", "CALL",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop + 74f, 420, 18);
        LabUI.Label(card, "h2", "WHAT IT SEARCHES", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(468, LabUI.CardTop + 74f, 380, 18);
        LabUI.Label(card, "h3", "TIME",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(868, LabUI.CardTop + 74f, 200, 18);
        LabUI.Label(card, "h4", "RELATIVE",   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1088, LabUI.CardTop + 74f, W - 1144, 18);

        for (int i = 0; i < _rows.Count; i++)
        {
            var r = _rows[i];
            float y = LabUI.CardTop + 100f + i * 54f;
            LabUI.Box(card, "d", r.Colour).At(28, y + 4, 3, 34);
            LabUI.Label(card, "n", r.Name, 18, r.Colour, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y + 6, 420, 24);
            LabUI.Label(card, "s", r.Scope, LabTheme.Small, LabTheme.InkMid).At(468, y + 8, 380, 24);
            r.Value = LabUI.Label(card, "v", "-", 19, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(868, y + 6, 200, 26);
            LabUI.Box(card, "tr", LabTheme.Surface2).At(1088, y + 12, W - 1144, 14);
            r.Fill = LabUI.Box(card, "fl", r.Colour).At(1088, y + 12, 4, 14);
        }

        var explain = LabUI.Card(Root, "E", "What the numbers say", 0, 524, W, 256);
        _verdict = LabUI.Label(explain, "v",
            "Press Run. The absolute figures will differ on your machine and are much worse on a phone - it is the " +
            "ratios between the rows that carry the point.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 140);

        LabUI.Label(explain, "b",
            "<b>And none of them belongs in Update.</b>\n\n" +
            "Not even GetComponent. It is genuinely cheap on its own - but cheap multiplied by five hundred objects " +
            "multiplied by sixty frames stops being cheap, and it is a cost that buys you nothing, because the " +
            "answer was the same last frame.\n\n" +
            "The two at the bottom are a different category. They walk the scene, so their cost grows with the size " +
            "of the game rather than with the object you are asking about.",
            LabTheme.Body, LabTheme.InkMid).At(968, LabUI.CardTop, W - 1024, 170);
    }

    public override void OnShow()
    {
        if (_host != null) return;

        _host = new GameObject("Q36 Needle");
        _host.transform.position = new Vector3(0f, 0f, 400f);
        var rb = _host.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        _cached = rb;
        _host.AddComponent<Q36Needle>();

        // a subtree, so GetComponentInChildren has something to walk
        Transform parent = _host.transform;
        for (int i = 0; i < 12; i++)
        {
            var child = new GameObject("Link " + i);
            child.transform.SetParent(parent, false);
            parent = child.transform;
        }
        parent.gameObject.AddComponent<BoxCollider>();
    }

    void RunAll()
    {
        if (_host == null) OnShow();

        var sw = new Stopwatch();
        for (int i = 0; i < _rows.Count; i++)
        {
            var r = _rows[i];
            _sink += r.Run(this);          // warm up, so JIT cost is not in the measurement
            sw.Restart();
            _sink += r.Run(this);
            sw.Stop();

            // Find rows do a quarter of the reps, so scale them back up.
            double factor = i >= 4 ? 4.0 : 1.0;
            r.Ms = sw.Elapsed.TotalMilliseconds * factor;
        }
        Draw();
    }

    void Draw()
    {
        double worst = 0.0001;
        for (int i = 0; i < _rows.Count; i++) worst = Math.Max(worst, _rows[i].Ms);

        double baseline = Math.Max(0.0001, _rows[0].Ms);
        float w = W - 1144f;

        for (int i = 0; i < _rows.Count; i++)
        {
            var r = _rows[i];
            float y = LabUI.CardTop + 100f + i * 54f;
            r.Value.text = r.Ms < 0 ? "-" : r.Ms.ToString("0.00") + " ms";
            r.Value.color = r.Colour;
            r.Fill.At(1088, y + 12, Mathf.Max(4f, (float)(w * (r.Ms / worst))), 14);
        }

        double findRatio = _rows[4].Ms / baseline;
        double getRatio  = _rows[2].Ms / baseline;

        _verdict.text =
            "On this machine, for " + Reps + " calls: <b>GetComponent is about " + getRatio.ToString("0") +
            " times</b> the cost of reading a cached field, and <b>GameObject.Find is about " +
            findRatio.ToString("0") + " times</b> it.\n\n" +
            "The ratios are what to remember; the absolute numbers are a desktop editor and will be considerably " +
            "worse on a phone. Note also that Find's cost depends on how many objects are in the scene - so it gets " +
            "slower as the game gets bigger, which is the opposite of what you want.";
    }
}
