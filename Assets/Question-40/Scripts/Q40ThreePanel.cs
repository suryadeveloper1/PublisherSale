using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Section 1 - all three mechanisms, running, plus a real timing comparison
/// between a C# event and a UnityEvent.
/// </summary>
public class Q40ThreePanel : LabPanel
{
    public override string TabName { get { return "All three, running"; } }

    const int Reps = 200000;

    // 1. a plain C# event
    event Action OnCsharp;
    int _csharpHeard;

    // 2. a real UnityEvent
    UnityEvent _unityEvent;
    int _unityHeard;

    // 3. a real ScriptableObject channel
    Q40Channel _channel;
    int _channelHeard;

    Text _csCount, _ueCount, _chCount, _csTime, _ueTime, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildBench();
        Refresh();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "The same idea, three ways - all three are real here", 0, 0, W, 452);
        LabUI.CardNote(card, "the speaker never learns who is listening");

        float cw = (W - 56f - 24f) / 3f;

        _csCount = One(card, 28, cw, LabTheme.Blue, "C# event",
            "public static event Action OnScoreChanged;\nOnScoreChanged?.Invoke();",
            "Wired in code with += and -=. Fastest, type-safe, and refactoring tools follow it.",
            () => { if (OnCsharp != null) OnCsharp(); Refresh(); });

        _ueCount = One(card, 28 + cw + 12f, cw, LabTheme.Amber, "UnityEvent",
            "[SerializeField] UnityEvent onDamaged;\nonDamaged.Invoke();",
            "Wired in the Inspector by dragging. A designer can change it without a programmer.",
            () => { if (_unityEvent != null) _unityEvent.Invoke(); Refresh(); });

        _chCount = One(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "SO event channel",
            "[SerializeField] VoidEventChannel died;\ndied.Raise();",
            "Wired through an asset. Neither side holds a reference to the other, or needs to be in the same scene.",
            () => { if (_channel != null) _channel.Raise(); Refresh(); });

        LabUI.Label(card, "f",
            "All three do exactly one thing: they let the thing that speaks stay ignorant of who is listening. A " +
            "player that dies should not have to know that the UI, the audio, the achievement system and analytics " +
            "all care. The only difference between them is <b>where the wiring lives</b>.",
            LabTheme.Body, LabTheme.InkMid).At(28, 396, W - 56, 46);
    }

    Text One(Transform card, float x, float cw, Color c, string name, string code, string body, UnityAction raise)
    {
        var box = LabUI.Round(card, "O", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 306);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "c", code, 14, LabTheme.Ink).At(24, 56, cw - 48, 52);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(24, 114, cw - 48, 78);
        LabUI.Chip(box.transform, "Raise it", 24, 200, 160, 42, c, raise, 16).AsAction();
        LabUI.Label(box.transform, "k", "HEARD BY THE LISTENER", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(200, 206, cw - 224, 18);
        return LabUI.Label(box.transform, "v", "0", 32, c, TextAnchor.UpperLeft, FontStyle.Bold).At(200, 226, cw - 224, 42);
    }

    void BuildBench()
    {
        var card = LabUI.Card(Root, "B", "And what the difference costs", 0, 476, W, 304);

        LabUI.Chip(card, "Time " + (Reps / 1000) + "K invokes of each", 28, LabUI.CardTop, 320, 46, LabTheme.Blue, RunBench).AsAction();

        float bw = (W - 56f - 700f - 12f) / 2f;
        _csTime = Timing(card, 700,            bw, "C# event", LabTheme.Blue);
        _ueTime = Timing(card, 700 + bw + 12f, bw, "UnityEvent", LabTheme.Amber);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 62f, 640, 180);
    }

    Text Timing(Transform card, float x, float w, string name, Color c)
    {
        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, w, 176);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, w - 44, 26);
        return LabUI.Label(box.transform, "v", "-", 40, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 60, w - 44, 90);
    }

    public override void OnShow()
    {
        if (_unityEvent != null) return;

        OnCsharp += () => _csharpHeard++;

        _unityEvent = new UnityEvent();
        _unityEvent.AddListener(() => _unityHeard++);

        // A real ScriptableObject, created at runtime rather than as a project asset.
        _channel = ScriptableObject.CreateInstance<Q40Channel>();
        _channel.name = "PlayerDied";
        _channel.OnRaised += () => _channelHeard++;

        Refresh();
    }

    void RunBench()
    {
        if (_unityEvent == null) OnShow();

        var sw = new Stopwatch();

        // warm up
        for (int i = 0; i < 1000; i++) { if (OnCsharp != null) OnCsharp(); }
        sw.Restart();
        for (int i = 0; i < Reps; i++) { if (OnCsharp != null) OnCsharp(); }
        sw.Stop();
        double cs = sw.Elapsed.TotalMilliseconds;

        for (int i = 0; i < 1000; i++) _unityEvent.Invoke();
        sw.Restart();
        for (int i = 0; i < Reps; i++) _unityEvent.Invoke();
        sw.Stop();
        double ue = sw.Elapsed.TotalMilliseconds;

        _csTime.text = cs.ToString("0.0") + " ms";
        _ueTime.text = ue.ToString("0.0") + " ms";

        double ratio = ue / Math.Max(0.0001, cs);
        _verdict.text =
            "<b>" + ratio.ToString("0.0") + " times</b> the cost, for " + (Reps / 1000) + " thousand invokes on this " +
            "machine.\n\n" +
            "Which is worth keeping in proportion: for a button press or a death event, the difference is " +
            "irrelevant. It only becomes a real number if something is raised every frame, per object.\n\n" +
            "The reason it costs more is the reason it is useful - a UnityEvent resolves its targets through " +
            "reflection so the Inspector can wire them. You are paying for the designer being able to change it " +
            "without you.";
        _csharpHeard += 0;
        Refresh();
    }

    void Refresh()
    {
        if (_csCount == null) return;
        _csCount.text = _csharpHeard.ToString();
        _ueCount.text = _unityHeard.ToString();
        _chCount.text = _channelHeard.ToString();
        if (_verdict != null && _verdict.text.Length == 0)
            _verdict.text = "Press the button. Both are real invocations of a real listener, timed with a Stopwatch.";
    }
}
