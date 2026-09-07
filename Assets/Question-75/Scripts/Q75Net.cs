using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A real implementation of client-side prediction and reconciliation. The
/// transport is simulated - messages sit in a queue until enough ticks have
/// passed - but the algorithm, the input history and the re-simulation are the
/// real thing, and the counters below are what it actually did.
/// </summary>
public class Q75Net
{
    public const int Ring = 256;
    public const float TickSeconds = 0.02f;      // 50 Hz, which is what FixedUpdate runs at here
    public const float Speed = 4f;
    public const float Limit = 6f;

    // ---- knobs -------------------------------------------------------------
    public int LatencyMs = 120;
    public float LossPercent;
    public bool Predict = true;

    // ---- what the panel draws ---------------------------------------------
    public int Tick;
    public float ClientPos;                      // what the player sees, predicted
    public float ServerPos;                      // the authoritative truth
    public float NoPredictPos;                   // the same client with prediction off
    public int ServerTick;                       // last tick the server has processed

    public int Corrections, ResimTicks, AcksSeen, Dropped;
    public float Gap;

    struct Up   { public int Tick; public float Move; public int At; }
    struct Down { public int Tick; public float Pos;  public int At; }

    readonly List<Up> _up = new List<Up>();
    readonly List<Down> _down = new List<Down>();
    readonly float[] _inputs = new float[Ring];
    readonly float[] _states = new float[Ring];

    public int OneWayTicks
    {
        get { return Mathf.Max(1, Mathf.RoundToInt(LatencyMs * 0.5f / (TickSeconds * 1000f))); }
    }

    public void Reset()
    {
        Tick = 0; ServerTick = 0;
        ClientPos = ServerPos = NoPredictPos = 0f;
        Corrections = ResimTicks = AcksSeen = Dropped = 0;
        _up.Clear(); _down.Clear();
        for (int i = 0; i < Ring; i++) { _inputs[i] = 0f; _states[i] = 0f; }
    }

    static float Step(float pos, float move)
    {
        return Mathf.Clamp(pos + move * Speed * TickSeconds, -Limit, Limit);
    }

    /// <summary>Deterministic input, so both sides would compute the same thing.</summary>
    static float ReadInput(int tick)
    {
        return Mathf.Sin(tick * 0.035f) + 0.35f * Mathf.Sin(tick * 0.011f);
    }

    public void Advance()
    {
        float move = ReadInput(Tick);
        _inputs[Tick % Ring] = move;

        // 1 - predict: move now, without waiting for anyone
        if (Predict) ClientPos = Step(ClientPos, move);
        _states[Tick % Ring] = ClientPos;

        // 2 - send the input upstream, unless the network eats it
        if (Random.value * 100f >= LossPercent)
            _up.Add(new Up { Tick = Tick, Move = move, At = Tick + OneWayTicks });
        else
            Dropped++;

        DeliverUp();
        DeliverDown();

        Gap = Mathf.Abs(ClientPos - ServerPos);
        Tick++;
    }

    // The server applies whatever input has arrived, and answers with the truth.
    void DeliverUp()
    {
        for (int i = _up.Count - 1; i >= 0; i--)
        {
            if (_up[i].At > Tick) continue;
            ServerPos = Step(ServerPos, _up[i].Move);
            ServerTick = _up[i].Tick;
            _down.Add(new Down { Tick = _up[i].Tick, Pos = ServerPos, At = Tick + OneWayTicks });
            _up.RemoveAt(i);
        }
    }

    void DeliverDown()
    {
        for (int i = _down.Count - 1; i >= 0; i--)
        {
            if (_down[i].At > Tick) continue;
            Reconcile(_down[i].Tick, _down[i].Pos);
            _down.RemoveAt(i);
        }
    }

    void Reconcile(int ackTick, float ackPos)
    {
        AcksSeen++;

        // Without prediction there is nothing to reconcile: the client simply
        // shows whatever the server last said, which is the whole problem.
        NoPredictPos = ackPos;
        if (!Predict) { ClientPos = ackPos; return; }

        float remembered = _states[ackTick % Ring];
        if (Mathf.Abs(remembered - ackPos) < 0.0005f) return;      // the guess was right

        Corrections++;
        ClientPos = ackPos;
        for (int t = ackTick + 1; t < Tick; t++)                   // replay everything since
        {
            ClientPos = Step(ClientPos, _inputs[t % Ring]);
            _states[t % Ring] = ClientPos;
            ResimTicks++;
        }
    }

    public float RightPercent
    {
        get { return AcksSeen == 0 ? 100f : 100f * (AcksSeen - Corrections) / AcksSeen; }
    }
}
