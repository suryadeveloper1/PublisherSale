using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Interpolation and lag compensation, implemented rather than described. The
/// wire is simulated - snapshots wait in a queue for a number of ticks - but the
/// interpolation buffer, the server-side position history and the rewind are
/// real, and every counter is what the code actually did.
/// </summary>
public class Q76Net
{
    public const float TickSeconds = 0.02f;         // 50 Hz
    public const int History = 512;
    public const float HitboxHalfWidth = 0.5f;

    // ---- knobs -------------------------------------------------------------
    public int LatencyMs = 140;
    public int InterpMs = 100;
    public int SnapshotHz = 20;
    public bool LagComp = true;

    // ---- what the panel draws ---------------------------------------------
    public int Tick;
    public float TruePos;                            // where the target is on the server, now
    public float SeenPos;                            // where the shooter sees it
    public float RewindPos;                          // where the server rewound to, last shot
    public float AimPos;                             // where the shooter aimed
    public int LastRewindMs;
    public bool HasShot;

    public int Shots, Resolved, HitsWithComp, HitsWithout;
    public int SnapshotsBuffered;

    struct Snap { public int Tick; public float Pos; public int At; }
    struct Shot { public int Tick; public float Aim; public int At; }

    readonly List<Snap> _wire = new List<Snap>();
    readonly List<Snap> _buffer = new List<Snap>();
    readonly List<Shot> _shots = new List<Shot>();
    readonly float[] _history = new float[History];

    int OneWayTicks { get { return Mathf.Max(1, Mathf.RoundToInt(LatencyMs * 0.5f / (TickSeconds * 1000f))); } }
    int InterpTicks { get { return Mathf.Max(1, Mathf.RoundToInt(InterpMs / (TickSeconds * 1000f))); } }
    int SnapEvery   { get { return Mathf.Max(1, Mathf.RoundToInt(1f / (SnapshotHz * TickSeconds))); } }

    public void Reset()
    {
        Tick = 0;
        Shots = Resolved = HitsWithComp = HitsWithout = 0;
        HasShot = false;
        _wire.Clear(); _buffer.Clear(); _shots.Clear();
        for (int i = 0; i < History; i++) _history[i] = 0f;
    }

    static float Path(int tick)
    {
        return 5f * Mathf.Sin(tick * 0.022f);
    }

    public void Advance()
    {
        // ---- the server's own truth, remembered per tick ----
        TruePos = Path(Tick);
        _history[Mod(Tick)] = TruePos;

        // ---- the server sends a snapshot, SnapshotHz times a second ----
        if (Tick % SnapEvery == 0)
            _wire.Add(new Snap { Tick = Tick, Pos = TruePos, At = Tick + OneWayTicks });

        for (int i = _wire.Count - 1; i >= 0; i--)
        {
            if (_wire[i].At > Tick) continue;
            _buffer.Add(_wire[i]);
            _wire.RemoveAt(i);
        }
        while (_buffer.Count > 40) _buffer.RemoveAt(0);
        SnapshotsBuffered = _buffer.Count;

        // ---- the client renders the target deliberately in the past ----
        SeenPos = Interpolate(Tick - InterpTicks);

        // ---- and fires at what it can see, twice a second ----
        if (Tick % 25 == 0)
        {
            Shots++;
            HasShot = true;
            AimPos = SeenPos;
            _shots.Add(new Shot { Tick = Tick, Aim = SeenPos, At = Tick + OneWayTicks });
        }

        Resolve();
        Tick++;
    }

    /// <summary>Two snapshots either side of the render tick, blended between them.</summary>
    float Interpolate(int renderTick)
    {
        if (_buffer.Count == 0) return SeenPos;

        Snap before = _buffer[0], after = _buffer[_buffer.Count - 1];
        bool haveBefore = false, haveAfter = false;

        for (int i = 0; i < _buffer.Count; i++)
        {
            if (_buffer[i].Tick <= renderTick) { before = _buffer[i]; haveBefore = true; }
            else if (!haveAfter) { after = _buffer[i]; haveAfter = true; }
        }

        if (!haveBefore) return _buffer[0].Pos;
        if (!haveAfter) return before.Pos;                 // nothing newer yet - hold, do not guess

        float span = Mathf.Max(1, after.Tick - before.Tick);
        float t = Mathf.Clamp01((renderTick - before.Tick) / span);
        return Mathf.Lerp(before.Pos, after.Pos, t);
    }

    /// <summary>The server decides, either at the moment the shot arrives or in the past.</summary>
    void Resolve()
    {
        for (int i = _shots.Count - 1; i >= 0; i--)
        {
            if (_shots[i].At > Tick) continue;
            float aim = _shots[i].Aim;
            Resolved++;

            // Without compensation the server checks against where the target is NOW.
            if (Mathf.Abs(aim - _history[Mod(Tick)]) <= HitboxHalfWidth) HitsWithout++;

            // With compensation it winds the clock back by half a round trip plus
            // the client's interpolation delay, and checks there instead.
            LastRewindMs = Mathf.Clamp(Mathf.RoundToInt(LatencyMs * 0.5f) + InterpMs, 0, 250);
            int back = Mathf.RoundToInt(LastRewindMs / (TickSeconds * 1000f));
            RewindPos = _history[Mod(Tick - back)];
            if (Mathf.Abs(aim - RewindPos) <= HitboxHalfWidth) HitsWithComp++;

            _shots.RemoveAt(i);
        }
    }

    static int Mod(int t)
    {
        int m = t % History;
        return m < 0 ? m + History : m;
    }

    public float CompPercent    { get { return Resolved == 0 ? 0f : 100f * HitsWithComp / Resolved; } }
    public float NoCompPercent  { get { return Resolved == 0 ? 0f : 100f * HitsWithout / Resolved; } }
}
