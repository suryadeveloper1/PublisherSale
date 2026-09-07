using System;
using UnityEngine;

/// <summary>
/// A perfectly ordinary set of statics - and the reset method that makes them
/// safe whether the domain reloads or not.
/// </summary>
public static class Q60Statics
{
    public static event Action<int> OnScoreChanged;
    public static int Score;
    public static int PlaySessions;

    public static int Listeners
    {
        get { return OnScoreChanged == null ? 0 : OnScoreChanged.GetInvocationList().Length; }
    }

    /// <summary>
    /// SubsystemRegistration runs before anything else, on every entry into play
    /// mode - whether or not the domain was reloaded. That is the whole fix.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        OnScoreChanged = null;
        Score = 0;
    }

    public static void Subscribe(Action<int> a)   { OnScoreChanged += a; }
    public static void Unsubscribe(Action<int> a) { OnScoreChanged -= a; }

    public static int Raise(int score)
    {
        Score = score;
        int n = Listeners;
        if (OnScoreChanged != null) OnScoreChanged(score);
        return n;
    }

    public static void ManualReset()
    {
        OnScoreChanged = null;
        Score = 0;
    }
}
