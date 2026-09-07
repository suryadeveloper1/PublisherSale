using System;

/// <summary>A plain static event, so double subscriptions really do double up.</summary>
public static class Q1Events
{
    public static event Action OnScoreChanged;

    public static int Handlers
    {
        get { return OnScoreChanged == null ? 0 : OnScoreChanged.GetInvocationList().Length; }
    }

    public static void Subscribe(Action a)   { OnScoreChanged += a; }
    public static void Unsubscribe(Action a) { OnScoreChanged -= a; }

    /// <summary>Fires once, and reports how many listeners actually ran.</summary>
    public static int Raise()
    {
        int n = Handlers;
        if (OnScoreChanged != null) OnScoreChanged();
        return n;
    }

    public static void Clear() { OnScoreChanged = null; }
}
