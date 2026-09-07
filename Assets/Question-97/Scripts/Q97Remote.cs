using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One remote car, rendered four different ways from the same packets. The wire
/// is simulated - latency, jitter and out-of-order delivery - but the buffering,
/// the interpolation and the sequence check are the real thing.
/// </summary>
public class Q97Remote
{
    public const float TickSeconds = 0.02f;          // 50 Hz
    public const float Limit = 6f;

    // ---- knobs -------------------------------------------------------------
    public int LatencyMs = 120;
    public int JitterMs = 60;
    public float OutOfOrderPercent = 20f;
    public int InterpMs = 100;
    public int SnapshotHz = 20;
    public bool RejectOld = true;

    // ---- what the panel draws ---------------------------------------------
    public int Tick;
    public float TruePos;                            // where the car really is
    public float SnapPos;                            // position set on arrival
    public float InterpPos;                          // buffered and interpolated
    public float ExtrapPos;                          // predicted ahead of the last packet
    public int Received, DroppedOld, BackwardJumps;

    struct Snap { public int Tick; public float Pos; public int At; }

    readonly List<Snap> _wire = new List<Snap>();
    readonly List<Snap> _buffer = new List<Snap>();
    int _lastAppliedTick = -1;
    float _lastPos, _lastVel;
    int _lastSnapTick;

    int OneWayTicks { get { return Mathf.Max(1, Mathf.RoundToInt(LatencyMs * 0.5f / (TickSeconds * 1000f))); } }
    int InterpTicks { get { return Mathf.Max(1, Mathf.RoundToInt(InterpMs / (TickSeconds * 1000f))); } }
    int SnapEvery   { get { return Mathf.Max(1, Mathf.RoundToInt(1f / (SnapshotHz * TickSeconds))); } }

    public void Reset()
    {
        Tick = 0;
        Received = DroppedOld = BackwardJumps = 0;
        _lastAppliedTick = -1;
        _wire.Clear(); _buffer.Clear();
        SnapPos = InterpPos = ExtrapPos = 0f;
    }

    static float Path(int tick)
    {
        // A lap: mostly smooth, with a sharp direction change that catches
        // extrapolation out - which is what a corner does in a racing game.
        return 5f * Mathf.Sin(tick * 0.02f) + 1.2f * Mathf.Sin(tick * 0.11f);
    }

    public void Advance()
    {
        TruePos = Path(Tick);

        // ---- the server sends a snapshot ----
        if (Tick % SnapEvery == 0)
        {
            int jitter = Mathf.RoundToInt(Random.Range(0f, JitterMs) / (TickSeconds * 1000f));
            bool late = Random.value * 100f < OutOfOrderPercent;
            int extra = late ? Mathf.Max(2, SnapEvery + 1) : 0;      // enough to overtake the next one
            _wire.Add(new Snap { Tick = Tick, Pos = TruePos, At = Tick + OneWayTicks + jitter + extra });
        }

        // ---- arrivals ----
        for (int i = _wire.Count - 1; i >= 0; i--)
        {
            if (_wire[i].At > Tick) continue;
            Arrive(_wire[i]);
            _wire.RemoveAt(i);
        }

        Render();
        Tick++;
    }

    void Arrive(Snap s)
    {
        Received++;

        // 1 - the naive renderer: set the position on arrival, whatever it is.
        float before = SnapPos;
        bool old = s.Tick <= _lastAppliedTick;

        if (old && RejectOld)
        {
            DroppedOld++;                                   // the sequence check earning its keep
        }
        else
        {
            if (old && Mathf.Abs(s.Pos - before) > 0.05f) BackwardJumps++;
            SnapPos = s.Pos;
            _lastAppliedTick = Mathf.Max(_lastAppliedTick, s.Tick);
        }

        // 2 - the buffered renderer keeps everything, in order, and reads it later.
        if (!old)
        {
            _buffer.Add(s);
            while (_buffer.Count > 60) _buffer.RemoveAt(0);

            if (_lastSnapTick > 0 && s.Tick > _lastSnapTick)
                _lastVel = (s.Pos - _lastPos) / ((s.Tick - _lastSnapTick) * TickSeconds);
            _lastPos = s.Pos;
            _lastSnapTick = s.Tick;
        }
    }

    void Render()
    {
        InterpPos = Interpolate(Tick - InterpTicks);

        // 3 - extrapolation: carry on from the newest packet at its last speed.
        float ahead = (Tick - _lastSnapTick) * TickSeconds;
        ExtrapPos = Mathf.Clamp(_lastPos + _lastVel * ahead, -Limit * 1.6f, Limit * 1.6f);
    }

    float Interpolate(int renderTick)
    {
        if (_buffer.Count == 0) return InterpPos;

        Snap before = _buffer[0], after = _buffer[_buffer.Count - 1];
        bool haveBefore = false, haveAfter = false;

        for (int i = 0; i < _buffer.Count; i++)
        {
            if (_buffer[i].Tick <= renderTick) { before = _buffer[i]; haveBefore = true; }
            else if (!haveAfter) { after = _buffer[i]; haveAfter = true; }
        }

        if (!haveBefore) return _buffer[0].Pos;
        if (!haveAfter) return before.Pos;

        float span = Mathf.Max(1, after.Tick - before.Tick);
        return Mathf.Lerp(before.Pos, after.Pos, Mathf.Clamp01((renderTick - before.Tick) / span));
    }

    public float ExtrapError { get { return Mathf.Abs(ExtrapPos - TruePos); } }
    public float InterpError { get { return Mathf.Abs(InterpPos - Path(Tick - InterpTicks)); } }
}
