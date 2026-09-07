using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a coroutine is not a thread.
///
/// The strip shows the real length of the last 70 frames. Frames where the
/// coroutine did a piece of work are highlighted. Run the heavy version and
/// those exact frames get taller - which could not happen on another thread.
/// </summary>
public class Q6ThreadPanel : LabPanel
{
    public override string TabName { get { return "Not a thread"; } }

    const int   Frames  = 70;
    const float StripY  = 148f, StripH = 190f;
    const float FullMs  = 34f;    // a bar this tall means a 34 ms frame

    readonly float[] _ms   = new float[Frames];
    readonly bool[]  _mark = new bool[Frames];
    int _head;

    RectTransform _strip;
    float _stripW;
    Q6Runner _runner;
    Text _status, _threads;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Strip", "One thread, one lane", 0, 0, W, 430);
        LabUI.CardNote(card, "bar height = how long that frame really took");

        LabUI.Chip(card, "Run 8 light steps", 28,  LabUI.CardTop, 240, 42, LabTheme.Blue,
                   () => _runner.BeginChunks(8, false), 16).AsAction();
        LabUI.Chip(card, "Run 8 heavy steps  (110 ms each)", 284, LabUI.CardTop, 380, 42, LabTheme.Red,
                   () => _runner.BeginChunks(8, true), 16).AsAction();

        _threads = LabUI.Label(card, "th", "", 17, LabTheme.InkMid, TextAnchor.MiddleLeft)
            .At(690, LabUI.CardTop, 1074, 42);

        var strip = LabUI.Box(card, "s", LabTheme.Bg).At(28, StripY, W - 56, StripH);
        strip.gameObject.AddComponent<RectMask2D>();
        _strip = (RectTransform)strip.transform;
        _stripW = W - 56f;

        // a reference line at 16.7 ms, i.e. 60 FPS
        float y = StripH - (16.7f / FullMs) * StripH;
        LabUI.Box(_strip, "ref", LabTheme.Line).At(0, y, _stripW, 1);
        LabUI.Label(_strip, "refl", "16.7 ms  (60 FPS)", 12, LabTheme.InkDim)
            .At(10, y + 4, 200, 18);

        _status = LabUI.Label(card, "st", "", 17, LabTheme.InkMid).At(28, 352, W - 56, 60);

        var host = new GameObject("Coroutine Runner");
        host.transform.SetParent(Root, false);
        _runner = host.AddComponent<Q6Runner>();

        BuildExplain();
    }

    void BuildExplain()
    {
        var card = LabUI.Card(Root, "Why", "What yield actually means", 0, 454, W, 326);

        LabUI.Label(card, "body",
            "A coroutine is an ordinary method that Unity is allowed to pause. <b>yield</b> means \"stop here, " +
            "remember where I was, and carry on from this exact line next frame\". Between those pauses the engine " +
            "gets the whole frame to itself, which is why your game does not freeze.\n\n" +
            "But every piece of the coroutine still runs on the <b>main thread</b>, inside a normal frame. Look at " +
            "the thread ids above - Update and the coroutine report the same one.\n\n" +
            "So a coroutine does not make anything faster. It spreads work out in time. Put heavy work inside one " +
            "and the frame it lands on drops exactly as hard as it would have anywhere else - the tall red bars " +
            "prove it. Real parallel work needs the Job System, or async for things that wait on the outside world.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 1000, 220);

        LabUI.Label(card, "code",
            "IEnumerator Fade()\n" +
            "{\n" +
            "    for (float t = 0; t < 1f; t += Time.deltaTime)\n" +
            "    {\n" +
            "        SetAlpha(t);\n" +
            "        yield return null;   <color=#97A6BE>// see you next frame</color>\n" +
            "    }\n" +
            "    SetAlpha(1f);\n" +
            "}\n\n" +
            "<color=#97A6BE>// Unity calls MoveNext() on this once per frame.\n" +
            "// That is the entire mechanism.</color>",
            LabTheme.Small, LabTheme.Ink).At(1060, LabUI.CardTop, 704, 220);
    }

    // =========================================================================
    public override void OnShow()
    {
        for (int i = 0; i < Frames; i++) { _ms[i] = 0f; _mark[i] = false; }
        _head = 0;
        if (_runner != null) _runner.StopIt();
    }

    public override void Tick()
    {
        _ms[_head]   = Time.unscaledDeltaTime * 1000f;
        _mark[_head] = _runner.LastChunkFrame == Time.frameCount ||
                       _runner.LastChunkFrame == Time.frameCount - 1;
        _head = (_head + 1) % Frames;

        Draw();

        int mainThread = System.Threading.Thread.CurrentThread.ManagedThreadId;
        bool measured = _runner.CoroutineThreadId != 0;
        _threads.text = string.Format(
            "Thread id inside Update: {0}<b>{1}</b></color>          Thread id inside the coroutine: {2}          {3}",
            LabTheme.Tag(LabTheme.Ink), mainThread,
            measured ? LabTheme.Tag(LabTheme.Ink) + "<b>" + _runner.CoroutineThreadId + "</b></color>"
                     : "<color=#97A6BE>not measured yet</color>",
            measured ? LabTheme.Tag(LabTheme.Green) + "<b>the same thread</b></color>" : "");

        _status.text = _runner.Running
            ? string.Format("Running step {0}{1}</color> of {2} - one per frame.", LabTheme.Tag(LabTheme.Amber),
                            _runner.ChunksDone, _runner.ChunkTotal)
            : _runner.ChunkTotal > 0
                ? "Finished. Every step ran on a different frame, and all of them on the main thread."
                : "<color=#97A6BE>Press one of the buttons. Then press the red one and watch the bars.</color>";
    }

    void Draw()
    {
        BeginPool();

        float slot = _stripW / Frames;
        for (int i = 0; i < Frames; i++)
        {
            int idx = (_head + i) % Frames;
            float ms = _ms[idx];
            if (ms <= 0f) continue;

            float h = Mathf.Clamp(ms / FullMs, 0.02f, 1f) * StripH;
            var b = PoolBox(_strip);
            b.color = _mark[idx] ? LabTheme.Amber : LabTheme.Blue.A(0.45f);
            b.At(i * slot, StripH - h, Mathf.Max(2f, slot - 3f), h);
        }

        EndPool();
    }
}
