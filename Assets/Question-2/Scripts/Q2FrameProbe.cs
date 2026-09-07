using UnityEngine;

/// <summary>
/// The measuring instrument for the whole scene.
///
/// A Unity frame runs like this:
///     [FixedUpdate x N]  ->  [Update x 1]  ->  [LateUpdate x 1]  ->  Render
///
/// N is sometimes 0, sometimes 1, and after a stall it can be 5 or more.
/// This component counts those calls and records the real time of every frame
/// and every physics step so the timeline can draw them.
///
/// Execution order -10000 means its Update is the first Update of the frame.
/// </summary>
[DefaultExecutionOrder(-10000)]
public class Q2FrameProbe : MonoBehaviour
{
    public static Q2FrameProbe I { get; private set; }

    public struct FrameRec
    {
        public double Start;      // realtime when the frame began
        public double End;        // realtime when the frame ended
        public int    FixedCount; // how many times FixedUpdate ran inside it
        public bool   Spike;      // was this the frame we stalled on purpose?
        public double Length { get { return End - Start; } }
    }

    public const int MaxFrames = 400;
    public const int MaxTicks  = 900;

    readonly FrameRec[] _frames = new FrameRec[MaxFrames];
    int _frameHead, _frameCount;

    readonly double[] _ticks = new double[MaxTicks];   // realtime of each FixedUpdate
    int _tickHead, _tickCount;

    // ---- Values the interface reads ---------------------------------------
    public int  FixedThisFrame { get; private set; }   // 0, 1, 2, 3 ... changes every frame
    public long TotalFixed     { get; private set; }
    public long TotalUpdate    { get; private set; }
    public long TotalLate      { get; private set; }

    public float UpdateDeltaTime;      // Time.deltaTime seen inside Update
    public float FixedSeenDeltaTime;   // Time.deltaTime seen inside FixedUpdate
    public float Fps;                  // smoothed
    public bool  MarkSpike;

    int    _pendingFixed;
    double _frameStart;
    bool   _hasOpenFrame;

    public double Now { get { return Time.realtimeSinceStartupAsDouble; } }
    public int    FrameCount { get { return _frameCount; } }
    public int    TickCount  { get { return _tickCount; } }

    void Awake()
    {
        I = this;
        if (GetComponent<Q2FrameProbeEnd>() == null)
            gameObject.AddComponent<Q2FrameProbeEnd>();
    }

    void OnDestroy() { if (I == this) I = null; }

    // FixedUpdate runs at the start of the frame, before Update.
    void FixedUpdate()
    {
        _pendingFixed++;
        TotalFixed++;
        FixedSeenDeltaTime = Time.deltaTime;   // here this is automatically fixedDeltaTime
        PushTick(Now);
    }

    void Update()
    {
        TotalUpdate++;
        UpdateDeltaTime = Time.deltaTime;
        FixedThisFrame  = _pendingFixed;       // all of this frame's physics steps are done

        float instant = Time.unscaledDeltaTime > 0.00001f ? 1f / Time.unscaledDeltaTime : 0f;
        Fps = Mathf.Lerp(Fps <= 0f ? instant : Fps, instant, 0.08f);

        if (!_hasOpenFrame)
        {
            _frameStart = Now - Time.unscaledDeltaTime;
            _hasOpenFrame = true;
        }
    }

    /// <summary>Called by Q2FrameProbeEnd at the very end of the frame.</summary>
    public void CloseFrame()
    {
        TotalLate++;

        double now = Now;
        if (_hasOpenFrame)
        {
            PushFrame(new FrameRec
            {
                Start = _frameStart,
                End = now,
                FixedCount = _pendingFixed,
                Spike = MarkSpike
            });
        }

        _frameStart = now;
        _hasOpenFrame = true;
        _pendingFixed = 0;
        MarkSpike = false;
    }

    // ---- Ring buffers -------------------------------------------------------
    void PushFrame(FrameRec r)
    {
        _frames[_frameHead] = r;
        _frameHead = (_frameHead + 1) % MaxFrames;
        if (_frameCount < MaxFrames) _frameCount++;
    }

    void PushTick(double t)
    {
        _ticks[_tickHead] = t;
        _tickHead = (_tickHead + 1) % MaxTicks;
        if (_tickCount < MaxTicks) _tickCount++;
    }

    /// <summary>i = 0 is the oldest, i = FrameCount - 1 the newest.</summary>
    public FrameRec GetFrame(int i)
    {
        int start = (_frameHead - _frameCount + MaxFrames) % MaxFrames;
        return _frames[(start + i) % MaxFrames];
    }

    public double GetTick(int i)
    {
        int start = (_tickHead - _tickCount + MaxTicks) % MaxTicks;
        return _ticks[(start + i) % MaxTicks];
    }

    /// <summary>
    /// Over the last N frames, how many ran FixedUpdate 0 / 1 / 2 / 3+ times.
    /// This is the number that breaks the "once per frame" assumption.
    /// </summary>
    public void Distribution(int sample, int[] buckets)
    {
        for (int b = 0; b < buckets.Length; b++) buckets[b] = 0;
        int n = Mathf.Min(sample, _frameCount);
        for (int i = _frameCount - n; i < _frameCount; i++)
        {
            int c = GetFrame(i).FixedCount;
            buckets[Mathf.Clamp(c, 0, buckets.Length - 1)]++;
        }
    }

    public int SampleSize(int sample) { return Mathf.Min(sample, _frameCount); }
}

/// <summary>
/// Execution order +10000 makes this the last LateUpdate of the frame,
/// which is how we know when a frame actually ended.
/// </summary>
[DefaultExecutionOrder(10000)]
public class Q2FrameProbeEnd : MonoBehaviour
{
    Q2FrameProbe _probe;
    void Awake() { _probe = GetComponent<Q2FrameProbe>(); }
    void LateUpdate() { if (_probe != null) _probe.CloseFrame(); }
}
