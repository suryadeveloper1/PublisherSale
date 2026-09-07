using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The same AI work, spread four different ways. The thinking is real work and
/// the milliseconds are a Stopwatch around it - only the "AI" is invented.
/// </summary>
public class Q82Director
{
    public enum Mode { EveryFrame, Buckets, Budget, LodByDistance }

    public class Enemy
    {
        public int Id;
        public float Distance;                   // metres from the player
        public Vector3 Position, Target;
        public int ThoughtsTaken;
        public float LastThink;

        /// <summary>Stand-in for the expensive half of an AI tick.</summary>
        public void ThinkStep(float dt)
        {
            // A target scan: a handful of candidates, scored. Small, but real -
            // and two hundred of these every frame is what the question is about.
            Vector3 best = Target;
            float bestScore = float.MinValue;
            for (int i = 0; i < 24; i++)
            {
                Vector3 candidate = new Vector3(
                    Mathf.Sin(Id * 0.7f + i), 0f, Mathf.Cos(Id * 0.3f + i * 1.7f)) * (4f + i);
                Vector3 to = candidate - Position;
                float score = Vector3.Dot(to.normalized, Vector3.forward) - to.magnitude * 0.05f;
                if (score > bestScore) { bestScore = score; best = candidate; }
            }
            Target = best;
            Position = Vector3.MoveTowards(Position, Target, dt * 2f);
            ThoughtsTaken++;
        }
    }

    public Mode Current = Mode.EveryFrame;
    public int Slices = 10;

    public readonly List<Enemy> All = new List<Enemy>();
    public int ThoughtsThisFrame;
    public double LastMs, AverageMs;

    readonly System.Diagnostics.Stopwatch _sw = new System.Diagnostics.Stopwatch();
    readonly double[] _history = new double[60];
    int _cursor, _frame, _historyAt;

    public void Populate(int count)
    {
        All.Clear();
        for (int i = 0; i < count; i++)
        {
            All.Add(new Enemy
            {
                Id = i,
                // A plausible spread: a few near the player, most further out.
                Distance = 3f + (i % 40) * 2.6f,
                Position = new Vector3(i % 20, 0f, i / 20),
            });
        }
        _cursor = 0;
        for (int i = 0; i < _history.Length; i++) _history[i] = 0d;
    }

    public void Advance(float dt)
    {
        _frame++;
        ThoughtsThisFrame = 0;

        _sw.Restart();
        switch (Current)
        {
            case Mode.EveryFrame:     RunEveryFrame(dt); break;
            case Mode.Buckets:        RunBuckets(dt);    break;
            case Mode.Budget:         RunBudget(dt);     break;
            case Mode.LodByDistance:  RunLod(dt);        break;
        }
        _sw.Stop();

        LastMs = _sw.Elapsed.TotalMilliseconds;
        _history[_historyAt] = LastMs;
        _historyAt = (_historyAt + 1) % _history.Length;

        double total = 0d;
        for (int i = 0; i < _history.Length; i++) total += _history[i];
        AverageMs = total / _history.Length;
    }

    void RunEveryFrame(float dt)
    {
        for (int i = 0; i < All.Count; i++) { All[i].ThinkStep(dt); ThoughtsThisFrame++; }
    }

    /// <summary>One bucket per frame. One line, and the cost divides by the slice count.</summary>
    void RunBuckets(float dt)
    {
        for (int i = 0; i < All.Count; i++)
        {
            if (All[i].Id % Slices != _frame % Slices) continue;
            All[i].ThinkStep(dt * Slices);            // this enemy has waited Slices frames
            ThoughtsThisFrame++;
        }
    }

    /// <summary>A cursor walking the list, doing a fixed share each frame.</summary>
    void RunBudget(float dt)
    {
        if (All.Count == 0) return;
        int budget = Mathf.Max(1, All.Count / Slices);
        for (int i = 0; i < budget; i++)
        {
            All[_cursor].ThinkStep(dt * Slices);
            _cursor = (_cursor + 1) % All.Count;
            ThoughtsThisFrame++;
        }
    }

    /// <summary>Near enemies every frame, middle every fifth, distant every thirtieth.</summary>
    void RunLod(float dt)
    {
        for (int i = 0; i < All.Count; i++)
        {
            var e = All[i];
            int every = e.Distance < 15f ? 1 : e.Distance < 45f ? 5 : 30;
            if (_frame % every != e.Id % every) continue;
            e.ThinkStep(dt * every);
            ThoughtsThisFrame++;
        }
    }

    public int Near { get { return Count(0f, 15f); } }
    public int Mid  { get { return Count(15f, 45f); } }
    public int Far  { get { return Count(45f, float.MaxValue); } }

    int Count(float lo, float hi)
    {
        int n = 0;
        for (int i = 0; i < All.Count; i++)
            if (All[i].Distance >= lo && All[i].Distance < hi) n++;
        return n;
    }
}
