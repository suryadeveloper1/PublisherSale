using UnityEngine;

/// <summary>
/// Subscribes and unsubscribes in whichever pair of callbacks it was told to
/// use, so the panel can show what a mismatched pair actually costs.
/// </summary>
public class Q1Subscriber : MonoBehaviour
{
    public enum Pair
    {
        EnableDisable,    // the correct one
        EnableDestroy,    // subscribes again on every enable
        AwakeDisable      // unsubscribes once and never comes back
    }

    public Pair Mode = Pair.EnableDisable;

    /// <summary>How many times this particular component has been called.</summary>
    public int Calls;

    void Handler() { Calls++; }

    void Awake()
    {
        if (Mode == Pair.AwakeDisable) Q1Events.Subscribe(Handler);
    }

    void OnEnable()
    {
        if (Mode == Pair.EnableDisable || Mode == Pair.EnableDestroy) Q1Events.Subscribe(Handler);
    }

    void OnDisable()
    {
        if (Mode == Pair.EnableDisable || Mode == Pair.AwakeDisable) Q1Events.Unsubscribe(Handler);
    }

    void OnDestroy()
    {
        if (Mode == Pair.EnableDestroy) Q1Events.Unsubscribe(Handler);
    }
}
