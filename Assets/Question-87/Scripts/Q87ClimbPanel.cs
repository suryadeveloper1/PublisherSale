using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - what "after about fifteen minutes" actually looks like, with the
/// three usual causes running at once.
/// </summary>
public class Q87ClimbPanel : LabPanel
{
    public override string TabName { get { return "What time-based looks like"; } }

    const int Samples = 200;
    const float GraphW = 1100f, GraphH = 230f;

    readonly Q87Leak _leak = new Q87Leak();
    readonly float[] _heap = new float[Samples];
    int _at;
    float _nextRound;

    LabChip _cleanChip;
    RectTransform _graph;
    Text _registry, _subs, _tex, _heapLabel, _minutes, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildSteps();
        _leak.Begin();
        Push();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "Three things that grow with time, all running", 0, 0, W, 540);
        LabUI.CardNote(card, "a real static list, real subscribers, real textures");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, GraphW, GraphH);
        _graph = LabUI.NewRect(frame.transform, "G").At(0, 0, GraphW, GraphH);

        _cleanChip = LabUI.Chip(card, "Clean up properly", 28, 328, 300, 46, LabTheme.Green,
                                () => { _leak.CleanUp = !_leak.CleanUp; _leak.Reset(); Push(); }, 17);
        LabUI.Chip(card, "Restart the run", 344, 328, 240, 46, LabTheme.InkDim,
                   () => { _leak.Begin(); Push(); }, 17).AsAction();

        float bw = 250f;
        _registry = Stat(card, 1160 + (bw + 12f) * 0f, 76, bw, "IN THE STATIC LIST", LabTheme.Red);
        _subs     = Stat(card, 1160 + (bw + 12f) * 1f, 76, bw, "EVENT SUBSCRIBERS", LabTheme.Amber);
        _tex      = Stat(card, 1160 + (bw + 12f) * 0f, 194, bw, "TEXTURES ALIVE",   LabTheme.Violet);
        _heapLabel = Stat(card, 1160 + (bw + 12f) * 1f, 194, bw, "HEAP SINCE START", LabTheme.Cyan);

        _minutes = LabUI.Label(card, "m", "", LabTheme.Small, LabTheme.InkDim).At(28, 384, 560, 24);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 414, W - 84, 110);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    void Push()
    {
        _cleanChip.SetSelected(_leak.CleanUp);

        _verdict.text = _leak.CleanUp
            ? LabTheme.Tag(LabTheme.Green) + "<b>Every round removes what it added.</b></color>  The three counters " +
              "stay flat and the heap line stops climbing - which is what a healthy fifteen-minute session looks " +
              "like on a device profiler.\n\n" +
              "Note how ordinary the tidy version is: a RemoveRange, a -=, and a Destroy. Nothing clever, and " +
              "forgetting any one of the three produces the same report."
            : LabTheme.Tag(LabTheme.Red) + "<b>Nothing is ever removed.</b></color>  Every round adds twenty entries " +
              "to a static list, one more event subscriber, and one more texture - and none of them ever go.\n\n" +
              "<b>This is the shape behind \"it crashes after about fifteen minutes\".</b>  There is no bad action to " +
              "reproduce; there is a line going up, and eventually the operating system stops the process.";
    }

    public override void Tick()
    {
        if (Time.unscaledTime >= _nextRound)
        {
            _nextRound = Time.unscaledTime + 0.25f;
            _leak.Round();
        }

        _heap[_at] = _leak.HeapGrowth / 1024f;                   // KB above the starting point
        _at = (_at + 1) % Samples;

        _registry.text = _leak.RegistryCount.ToString();
        _subs.text = _leak.Subscribers.ToString();
        _tex.text = _leak.TextureCount.ToString();
        _heapLabel.text = "+" + (_leak.HeapGrowth / 1024L) + " KB";
        _minutes.text = "running for " + _leak.Minutes.ToString("0.0") + " minutes,  " + _leak.Rounds + " rounds";

        Draw();
    }

    void Draw()
    {
        BeginPool();

        float max = 1f;
        for (int i = 0; i < Samples; i++) max = Mathf.Max(max, _heap[i]);

        const float top = 16f, bottom = GraphH - 16f;
        float lane = bottom - top;
        float colW = GraphW / Samples;

        for (int i = 0; i < Samples; i++)
        {
            int idx = (_at + i) % Samples;
            float h = Mathf.Max(1f, lane * (_heap[idx] / max));

            var bar = PoolBox(_graph);
            bar.color = _leak.CleanUp ? LabTheme.Green.A(0.75f) : LabTheme.Red.A(0.75f);
            bar.raycastTarget = false;
            Place(bar.rectTransform, i * colW, bottom - h, Mathf.Max(1f, colW - 0.5f), h);
        }

        var t = PoolText(_graph);
        t.text = "managed heap above the starting point  -  peak " + Mathf.RoundToInt(max) + " KB";
        t.color = LabTheme.InkDim;
        t.fontSize = LabTheme.Caption;
        t.fontStyle = FontStyle.Normal;
        t.alignment = TextAnchor.MiddleLeft;
        Place(t.rectTransform, 10f, 6f, 600f, 20f);

        EndPool();
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    public void Teardown()
    {
        _leak.Reset();
    }

    // ---- The three usual causes -------------------------------------------
    void BuildSteps()
    {
        var card = LabUI.Card(Root, "C", "\"After about fifteen minutes\" nearly always means one of three things",
                              0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Cause(card, 28, cw, LabTheme.Red, "A memory leak",
              "Managed heap or texture memory crosses the operating system's limit and the process is stopped. On mobile there is no warning first.");
        Cause(card, 28 + cw + 12f, cw, LabTheme.Amber, "A list nothing empties",
              "Every enemy adds itself to a static list on spawn and nothing removes it on death. The list is still there after every wave.");
        Cause(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "Subscribers piling up",
              "Every scene load adds handlers and nothing removes the old ones, so the same event fires more and more times.");

        LabUI.Label(card, "f",
            "<b>All three have the same test:</b>  attach the Profiler to the device and watch the memory line for " +
            "fifteen minutes. A crash tied to time is a crash tied to something growing.",
            LabTheme.Body, LabTheme.InkMid).At(28, 176, W - 56, 36);
    }

    void Cause(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 100);
        LabUI.Label(box.transform, "n", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 14, cw - 44, 26);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 44, cw - 44, 48);
    }
}
