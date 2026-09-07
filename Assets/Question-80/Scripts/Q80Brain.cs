using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The same situation, read by three real decision-makers. The blackboard is the
/// only thing they share - which is the point of the third tab.
/// </summary>
public class Q80Blackboard
{
    public float Health = 80f;          // per cent
    public float Distance = 12f;        // metres to the player
    public bool CanSeePlayer = true;
    public int Ammo = 6;
}

// ---------------------------------------------------------------------------
/// <summary>A finite state machine, with the transitions written out.</summary>
public class Q80Fsm
{
    public enum State { Patrol, Chase, Attack, Reload, Flee }

    public State Current = State.Patrol;
    public int TransitionsTaken;

    public State Tick(Q80Blackboard bb)
    {
        State was = Current;

        switch (Current)
        {
            case State.Patrol:
                if (bb.Health < 20f) Current = State.Flee;
                else if (bb.CanSeePlayer) Current = State.Chase;
                break;

            case State.Chase:
                if (bb.Health < 20f) Current = State.Flee;
                else if (!bb.CanSeePlayer) Current = State.Patrol;
                else if (bb.Ammo <= 0) Current = State.Reload;
                else if (bb.Distance < 6f) Current = State.Attack;
                break;

            case State.Attack:
                if (bb.Health < 20f) Current = State.Flee;
                else if (bb.Ammo <= 0) Current = State.Reload;
                else if (!bb.CanSeePlayer) Current = State.Patrol;
                else if (bb.Distance >= 6f) Current = State.Chase;
                break;

            case State.Reload:
                if (bb.Health < 20f) Current = State.Flee;
                else if (bb.Ammo > 0) Current = bb.CanSeePlayer ? State.Chase : State.Patrol;
                break;

            case State.Flee:
                if (bb.Health >= 20f) Current = bb.CanSeePlayer ? State.Chase : State.Patrol;
                break;
        }

        if (Current != was) TransitionsTaken++;
        return Current;
    }

    /// <summary>Every state can, in principle, need a transition to every other.</summary>
    public static int PossibleTransitions(int states)
    {
        return states * (states - 1);
    }
}

// ---------------------------------------------------------------------------
/// <summary>A behaviour tree: one selector, and no transitions anywhere.</summary>
public class Q80Tree
{
    public string LastBranch = "-";

    public string Tick(Q80Blackboard bb)
    {
        // A selector asks its children in order and takes the first that can run.
        if (bb.Health < 20f)          { LastBranch = "1  Flee"; return "Run away"; }

        if (bb.CanSeePlayer)                                  // branch 2 is a sequence
        {
            LastBranch = "2  Fight";
            if (bb.Ammo <= 0)         return "Reload";
            if (bb.Distance >= 6f)    return "Close the distance";
            return "Attack";
        }

        LastBranch = "3  Patrol";                             // the branch that always succeeds
        return "Patrol";
    }
}

// ---------------------------------------------------------------------------
/// <summary>Utility: score every option, do the highest.</summary>
public class Q80Utility
{
    public struct Option
    {
        public string Name;
        public float Score;
    }

    public readonly List<Option> Scores = new List<Option>();

    public string Tick(Q80Blackboard bb)
    {
        Scores.Clear();

        float hurt = 1f - Mathf.Clamp01(bb.Health / 100f);
        float near = 1f - Mathf.Clamp01(bb.Distance / 20f);
        float seen = bb.CanSeePlayer ? 1f : 0f;
        float dry  = bb.Ammo <= 0 ? 1f : 0f;

        Add("Run away",           hurt * hurt * 1.4f);
        Add("Attack",             seen * near * (1f - dry) * (0.4f + 0.6f * (1f - hurt)));
        Add("Close the distance", seen * (1f - near) * (1f - dry) * 0.8f);
        Add("Reload",             dry * (0.5f + 0.5f * (1f - near)));
        Add("Patrol",             0.15f);

        string best = "Patrol";
        float bestScore = -1f;
        for (int i = 0; i < Scores.Count; i++)
            if (Scores[i].Score > bestScore) { bestScore = Scores[i].Score; best = Scores[i].Name; }
        return best;
    }

    void Add(string name, float score)
    {
        Scores.Add(new Option { Name = name, Score = Mathf.Clamp01(score) });
    }
}
