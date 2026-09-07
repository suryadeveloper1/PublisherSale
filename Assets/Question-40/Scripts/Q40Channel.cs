using System;
using UnityEngine;

/// <summary>
/// A ScriptableObject event channel - the whole thing. Both sides reference the
/// asset; neither references the other.
/// </summary>
[CreateAssetMenu(menuName = "Unity Interview Lab/Void Event Channel")]
public class Q40Channel : ScriptableObject
{
    public event Action OnRaised;

    public int RaiseCount;

    public int Listeners
    {
        get { return OnRaised == null ? 0 : OnRaised.GetInvocationList().Length; }
    }

    public void Raise()
    {
        RaiseCount++;
        if (OnRaised != null) OnRaised();
    }

    public void ClearListeners() { OnRaised = null; }
}
