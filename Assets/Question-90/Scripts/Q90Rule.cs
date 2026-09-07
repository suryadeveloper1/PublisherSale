using UnityEngine;

/// <summary>
/// The decision, with no Unity in it at all. This is the whole change the
/// question is asking for - and it is why the rule below can be checked without
/// a scene, a GameObject or a frame.
/// </summary>
public class Q90JumpRule
{
    public bool CanJump(bool grounded, float stamina, float cost)
    {
        return grounded && stamina >= cost;
    }
}

/// <summary>Input, behind an interface - so a test, a replay and an AI all fit.</summary>
public interface IQ90Input
{
    bool JumpPressed { get; }
    string Name { get; }
}

public class Q90FakeInput : IQ90Input
{
    public bool Pressed;
    public bool JumpPressed { get { return Pressed; } }
    public string Name { get { return "FakeInput  (a test, a replay, or an AI)"; } }
}

public class Q90RealInput : IQ90Input
{
    public bool JumpPressed { get { return false; } }      // the real one reads the Input System
    public string Name { get { return "PlayerInput  (the device)"; } }
}

/// <summary>
/// Randomness, injected. Two of these with the same seed produce the same
/// sequence, which is what makes a test that uses randomness worth having.
/// </summary>
public class Q90Rng
{
    readonly System.Random _rng;

    public Q90Rng(int seed) { _rng = new System.Random(seed); }

    public int Next(int max) { return _rng.Next(0, max); }

    public static string Sequence(int seed, int count)
    {
        var r = new Q90Rng(seed);
        var s = new System.Text.StringBuilder();
        for (int i = 0; i < count; i++)
        {
            if (i > 0) s.Append(", ");
            s.Append(r.Next(100));
        }
        return s.ToString();
    }
}

/// <summary>
/// Time, as a parameter rather than as a global. "Five seconds went by" becomes
/// one line in a test instead of a coroutine and a real wait.
/// </summary>
public class Q90Cooldown
{
    public float Remaining;

    public void Start(float seconds) { Remaining = seconds; }

    public void Advance(float deltaTime)
    {
        Remaining = Mathf.Max(0f, Remaining - deltaTime);
    }

    public bool Ready { get { return Remaining <= 0f; } }
}
