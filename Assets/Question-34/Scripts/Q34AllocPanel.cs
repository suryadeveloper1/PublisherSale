using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - run each pattern ten thousand times and read how much the managed
/// heap actually grew. These are measurements, not estimates.
/// </summary>
public class Q34AllocPanel : LabPanel
{
    public override string TabName { get { return "Measure it yourself"; } }

    const int Iterations = 10000;

    class Case
    {
        public string Name, Code, Note;
        public Color Colour;
        public Action<Q34AllocPanel> Run;
        public bool Clean;
    }

    // things the loops touch, kept alive so nothing is optimised away
    int _score = 1234;
    string _sink;
    int _isink;
    GameObject _probe;
    Rigidbody _rb;
    readonly Dictionary<string, int> _stats = new Dictionary<string, int>();
    readonly List<int> _list = new List<int>();
    readonly RaycastHit[] _hits = new RaycastHit[8];

    readonly List<Case> _cases = new List<Case>();
    readonly List<LabChip> _chips = new List<LabChip>();
    int _selected;

    Text _code, _bytes, _perCall, _note, _verdict, _frameCost;
    Image _bar;

    protected override void Build()
    {
        BuildCases();
        BuildUI();
        Select(0);
    }

    void BuildCases()
    {
        _cases.Add(new Case {
            Name = "string +", Colour = LabTheme.Red,
            Code = "text = \"Score: \" + score;",
            Note = "Every concatenation builds a brand new string object. Strings are immutable, so there is no " +
                   "version of this that reuses the last one.",
            Run = p => { for (int i = 0; i < Iterations; i++) p._sink = "Score: " + p._score; } });

        _cases.Add(new Case {
            Name = "ToString()", Colour = LabTheme.Red,
            Code = "text = score.ToString();",
            Note = "Same thing without the plus sign. Turning a number into text has to produce a string, and that " +
                   "string is garbage the moment the next frame overwrites it.",
            Run = p => { for (int i = 0; i < Iterations; i++) p._sink = p._score.ToString(); } });

        _cases.Add(new Case {
            Name = ".tag ==", Colour = LabTheme.Red,
            Code = "if (obj.tag == \"Enemy\") ...",
            Note = "Reading the tag property allocates a managed string every single time. CompareTag does the " +
                   "comparison on the engine side and allocates nothing.",
            Run = p => { for (int i = 0; i < Iterations; i++) if (p._probe.tag == "Enemy") p._isink++; } });

        _cases.Add(new Case {
            Name = "foreach Dictionary", Colour = LabTheme.Amber,
            Code = "foreach (var kv in dict) ...",
            Note = "Iterating a Dictionary through an interface boxes its enumerator onto the heap. A List walked " +
                   "with a plain for loop does not.",
            Run = p => {
                for (int i = 0; i < 200; i++)
                {
                    IEnumerable<KeyValuePair<string, int>> e = p._stats;
                    foreach (var kv in e) p._isink += kv.Value;
                }
            } });

        _cases.Add(new Case {
            Name = "boxing an int", Colour = LabTheme.Amber,
            Code = "object o = someInt;",
            Note = "A struct put into an object or an interface is copied onto the heap. This is where 'structs do " +
                   "not allocate' stops being true.",
            Run = p => { object o = null; for (int i = 0; i < Iterations; i++) { o = i; } p._isink += o == null ? 0 : 1; } });

        _cases.Add(new Case {
            Name = "new WaitForSeconds", Colour = LabTheme.Amber,
            Code = "yield return new WaitForSeconds(1f);",
            Note = "Inside a loop this makes a new object on every pass. Create one and yield the same instance " +
                   "every time instead.",
            Run = p => { object o = null; for (int i = 0; i < Iterations; i++) o = new WaitForSeconds(1f); p._isink += o == null ? 0 : 1; } });

        _cases.Add(new Case {
            Name = "CompareTag", Colour = LabTheme.Green, Clean = true,
            Code = "if (obj.CompareTag(\"Enemy\")) ...",
            Note = "The same question, asked in a way that does not build a string to answer it.",
            Run = p => { for (int i = 0; i < Iterations; i++) if (p._probe.CompareTag("Enemy")) p._isink++; } });

        _cases.Add(new Case {
            Name = "cached component", Colour = LabTheme.Green, Clean = true,
            Code = "rb.linearVelocity = v;   // cached in Awake",
            Note = "GetComponent does not allocate, but it does search. Cached once, the field access costs nothing " +
                   "at all - and this is the version that shows up as zero.",
            Run = p => { for (int i = 0; i < Iterations; i++) if (p._rb != null) p._isink++; } });

        _cases.Add(new Case {
            Name = "for over a List", Colour = LabTheme.Green, Clean = true,
            Code = "for (int i = 0; i < list.Count; i++) ...",
            Note = "No enumerator, no boxing, no interface. The same loop that allocated above, written the other way.",
            Run = p => {
                for (int k = 0; k < 200; k++)
                    for (int i = 0; i < p._list.Count; i++) p._isink += p._list[i];
            } });

        _cases.Add(new Case {
            Name = "RaycastNonAlloc", Colour = LabTheme.Green, Clean = true,
            Code = "Physics.RaycastNonAlloc(ray, hits, 50f);",
            Note = "RaycastAll returns a fresh array every call. The NonAlloc form fills a buffer you already own.",
            Run = p => {
                var ray = new Ray(new Vector3(0f, 500f, 0f), Vector3.down);
                for (int i = 0; i < 500; i++) p._isink += Physics.RaycastNonAlloc(ray, p._hits, 50f);
            } });
    }

    void BuildUI()
    {
        var card = LabUI.Card(Root, "C", "Pick a line, run it ten thousand times, read the heap", 0, 0, W, 452);
        LabUI.CardNote(card, "measured with GC.GetTotalMemory");

        for (int i = 0; i < _cases.Count; i++)
        {
            int k = i;
            float x = 28 + (i % 5) * 236f;
            float y = LabUI.CardTop + (i / 5) * 58f;
            var chip = LabUI.Chip(card, _cases[i].Name, x, y, 224, 46, _cases[i].Colour, () => Select(k), 15);
            _chips.Add(chip);
        }

        _code = LabUI.Label(card, "code", "", 19, LabTheme.Ink).At(28, LabUI.CardTop + 132f, 780, 34);

        LabUI.Chip(card, "Run it", 28, LabUI.CardTop + 178f, 160, 46, LabTheme.Blue, RunSelected).AsAction();

        LabUI.Label(card, "bk", "MANAGED HEAP GREW BY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(212, LabUI.CardTop + 172f, 400, 18);
        _bytes = LabUI.Label(card, "b", "-", 46, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(212, LabUI.CardTop + 192f, 400, 58);

        LabUI.Label(card, "pk", "PER CALL", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(628, LabUI.CardTop + 172f, 300, 18);
        _perCall = LabUI.Label(card, "p", "-", 46, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(628, LabUI.CardTop + 192f, 300, 58);

        LabUI.Box(card, "tr", LabTheme.Surface2).At(28, LabUI.CardTop + 262f, 900, 18);
        _bar = LabUI.Box(card, "bar", LabTheme.Red).At(28, LabUI.CardTop + 262f, 4, 18);

        _frameCost = LabUI.Label(card, "fc", "", LabTheme.Body, LabTheme.InkMid)
            .At(28, LabUI.CardTop + 292f, 900, 60);

        _note = LabUI.Label(card, "n", "", LabTheme.Body, LabTheme.InkMid)
            .At(968, LabUI.CardTop + 132f, W - 1024, 220);

        var explain = LabUI.Card(Root, "E", "What the number means", 0, 476, W, 304);
        _verdict = LabUI.Label(explain, "v",
            "Press Run on any of the red or amber ones, then on any of the green ones. The green ones should read " +
            "0 B, or close to it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 100);

        LabUI.Label(explain, "b",
            "<b>Why hitching is the symptom</b>\n\n" +
            "None of these lines is slow. The cost is that each one leaves a small object behind, and when the heap " +
            "fills up the collector runs and the game stops for a frame.\n\n" +
            "So the pattern is: perfectly smooth, perfectly smooth, a hitch. Every few seconds, forever - and it " +
            "gets worse the longer someone plays, which is exactly the kind of bug that never reproduces in a " +
            "two-minute test.\n\n" +
            "<b>The number to aim for</b>\n\n" +
            "In the Profiler's Hierarchy view, sort by the <b>GC Alloc</b> column. In a normal gameplay frame the " +
            "target is <b>0 B</b>. Allocating while a level loads or a menu opens is completely fine - the problem " +
            "is only allocation that happens every frame.",
            LabTheme.Body, LabTheme.InkMid).At(968, LabUI.CardTop, W - 1024, 220);
    }

    public override void OnShow()
    {
        if (_probe != null) return;
        _probe = new GameObject("Q34 Probe");
        _probe.transform.position = new Vector3(0f, 0f, 400f);
        _rb = _probe.AddComponent<Rigidbody>();
        _rb.isKinematic = true;
        for (int i = 0; i < 24; i++) { _stats["k" + i] = i; _list.Add(i); }
    }

    void Select(int i)
    {
        _selected = i;
        for (int k = 0; k < _chips.Count; k++) _chips[k].SetSelected(k == i);
        _code.text = _cases[i].Code;
        _note.text = _cases[i].Note;
        _bytes.text = "-";
        _perCall.text = "-";
        _bytes.color = LabTheme.InkDim;
        _perCall.color = LabTheme.InkDim;
        _bar.At(28, LabUI.CardTop + 262f, 4, 18);
        _frameCost.text = "";
    }

    void RunSelected()
    {
        var c = _cases[_selected];

        // Settle first, so the reading is about this loop and nothing else.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long before = GC.GetTotalMemory(false);
        c.Run(this);
        long after = GC.GetTotalMemory(false);

        long delta = Mathf.Max(0, (int)(after - before));
        float per = delta / (float)Iterations;

        _bytes.text = Pretty(delta);
        _bytes.color = delta > 100000 ? LabTheme.Red : delta > 1000 ? LabTheme.Amber : LabTheme.Green;
        _perCall.text = per < 1f ? "0 B" : per.ToString("0.#") + " B";
        _perCall.color = _bytes.color;

        _bar.color = _bytes.color;
        _bar.At(28, LabUI.CardTop + 262f, Mathf.Max(4f, 900f * Mathf.Clamp01(delta / 400000f)), 18);

        // What one such call per frame would cost over a minute at 60 FPS.
        float perMinute = per * 60f * 60f;
        _frameCost.text = per < 1f
            ? LabTheme.Tag(LabTheme.Green) + "<b>Nothing measurable.</b></color>  Run this one every frame forever " +
              "and the collector has no reason to wake up."
            : "One of these per frame at 60 FPS is <b>" + Pretty((long)perMinute) + " a minute</b>, from a single " +
              "line. A HUD with six labels doing this is six times that - and none of it is visible in a code review.";

        _verdict.text = c.Clean
            ? LabTheme.Tag(LabTheme.Green) + "<b>This is the version that reads 0 B.</b></color>\n\n" +
              "Same behaviour, same result on screen. The only difference is that it does not ask the heap for " +
              "anything, so there is nothing for the collector to come back for later."
            : LabTheme.Tag(c.Colour) + "<b>" + Pretty(delta) + " from a line that looks completely ordinary.</b></color>\n\n" +
              "That is the whole difficulty with this question: none of these lines look expensive, none of them are " +
              "slow, and none of them will be flagged by anything. They just leave litter behind.";
    }

    static string Pretty(long b)
    {
        if (b >= 1048576) return (b / 1048576f).ToString("0.0") + " MB";
        if (b >= 1024)    return (b / 1024f).ToString("0.0") + " KB";
        return b + " B";
    }
}
