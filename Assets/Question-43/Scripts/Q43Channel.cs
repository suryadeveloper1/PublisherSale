using System;
using UnityEngine;

/// <summary>The channel the coin raises and everyone else listens to.</summary>
[CreateAssetMenu(menuName = "Unity Interview Lab/Coin Collected Channel")]
public class Q43Channel : ScriptableObject
{
    public event Action<int> OnRaised;

    public int RaiseCount;

    public int Listeners { get { return OnRaised == null ? 0 : OnRaised.GetInvocationList().Length; } }

    public void Raise(int value)
    {
        RaiseCount++;
        if (OnRaised != null) OnRaised(value);
    }
}

/// <summary>
/// One system that cares about coins. Four of these exist and none of them knows
/// about the coin, or about each other.
/// </summary>
public class Q43Listener : MonoBehaviour
{
    public string Label = "System";
    public string Reaction = "-";
    public int    Heard;

    Q43Channel _channel;

    public void Listen(Q43Channel c, string label, string reaction)
    {
        _channel = c;
        Label = label;
        Reaction = reaction;
        _channel.OnRaised += OnCoin;
    }

    void OnCoin(int value) { Heard++; }

    void OnDisable()
    {
        if (_channel != null) _channel.OnRaised -= OnCoin;
    }
}
