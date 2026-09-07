using System.Collections.Generic;
using UnityEngine;

/// <summary>The state interface, exactly as it would be in a project.</summary>
public interface IQ41State
{
    string Name { get; }
    void Enter(Q41Enemy e);
    void Tick(Q41Enemy e);
    void Exit(Q41Enemy e);
}

/// <summary>
/// A real enemy with a real state machine. The animator bools and the agent
/// speed are stand-ins, but they are set and cleared for real - which is what
/// makes the missing-Exit bug visible.
/// </summary>
public class Q41Enemy : MonoBehaviour
{
    public readonly Dictionary<string, bool> AnimBools = new Dictionary<string, bool>();
    public float Speed;
    public bool  TrailOn;

    // what the world tells it
    public bool CanSee;
    public bool InRange;
    public bool Alive = true;

    // whether Exit is honoured - off, so the damage is visible
    public bool RunExit = true;

    public IQ41State Current;
    public readonly List<string> Log = new List<string>();

    public void SetState(IQ41State next)
    {
        if (Current != null)
        {
            if (RunExit) { Current.Exit(this); Log.Add("Exit  " + Current.Name); }
            else           Log.Add("Exit  " + Current.Name + "   (skipped)");
        }
        Current = next;
        Current.Enter(this);
        Log.Add("Enter " + Current.Name);
        while (Log.Count > 10) Log.RemoveAt(0);
    }

    public void Tick()
    {
        if (Current != null) Current.Tick(this);
    }

    public void SetBool(string key, bool v) { AnimBools[key] = v; }

    public int ActiveBools()
    {
        int n = 0;
        foreach (var kv in AnimBools) if (kv.Value) n++;
        return n;
    }

    public string BoolSummary()
    {
        var s = "";
        foreach (var kv in AnimBools)
            s += kv.Key + "  " + (kv.Value ? "true" : "false") + "\n";
        return s.Length == 0 ? "(none set yet)" : s;
    }
}

// ---------------------------------------------------------------------------
public class Q41Patrol : IQ41State
{
    public string Name { get { return "Patrol"; } }
    public void Enter(Q41Enemy e) { e.SetBool("Walk", true); e.Speed = 1.5f; }
    public void Tick(Q41Enemy e)  { if (e.CanSee) e.SetState(new Q41Chase()); }
    public void Exit(Q41Enemy e)  { e.SetBool("Walk", false); }
}

public class Q41Chase : IQ41State
{
    public string Name { get { return "Chase"; } }
    public void Enter(Q41Enemy e) { e.SetBool("Run", true); e.Speed = 4f; e.TrailOn = true; }
    public void Tick(Q41Enemy e)
    {
        if (e.InRange)  { e.SetState(new Q41Attack()); return; }
        if (!e.CanSee)  { e.SetState(new Q41Patrol()); }
    }
    public void Exit(Q41Enemy e)  { e.SetBool("Run", false); e.TrailOn = false; }
}

public class Q41Attack : IQ41State
{
    public string Name { get { return "Attack"; } }
    public void Enter(Q41Enemy e) { e.SetBool("Attack", true); e.Speed = 0f; }
    public void Tick(Q41Enemy e)  { if (!e.InRange) e.SetState(new Q41Chase()); }
    public void Exit(Q41Enemy e)  { e.SetBool("Attack", false); }
}

public class Q41Dead : IQ41State
{
    public string Name { get { return "Dead"; } }
    public void Enter(Q41Enemy e) { e.SetBool("Dead", true); e.Speed = 0f; e.TrailOn = false; }
    public void Tick(Q41Enemy e)  { }
    public void Exit(Q41Enemy e)  { e.SetBool("Dead", false); }
}
