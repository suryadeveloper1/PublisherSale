using UnityEngine;

/// <summary>"Can do" - and nothing about what the thing is.</summary>
public interface IQ42Damageable
{
    string Label { get; }
    int    Health { get; }
    string LastReaction { get; }
    void   TakeDamage(int amount);
    void   ResetIt();
}

/// <summary>An enemy. Loses health, dies at zero.</summary>
public class Q42Enemy : MonoBehaviour, IQ42Damageable
{
    int _hp = 100;
    string _last = "-";

    public string Label { get { return "Enemy"; } }
    public int Health { get { return _hp; } }
    public string LastReaction { get { return _last; } }

    public void TakeDamage(int amount)
    {
        _hp = Mathf.Max(0, _hp - amount);
        _last = _hp == 0 ? "died, dropped loot" : "flinched, took " + amount;
    }

    public void ResetIt() { _hp = 100; _last = "-"; }
}

/// <summary>A barrel. Takes damage quietly, then explodes all at once.</summary>
public class Q42Barrel : MonoBehaviour, IQ42Damageable
{
    int _hp = 40;
    string _last = "-";

    public string Label { get { return "Explosive barrel"; } }
    public int Health { get { return _hp; } }
    public string LastReaction { get { return _last; } }

    public void TakeDamage(int amount)
    {
        _hp = Mathf.Max(0, _hp - amount);
        _last = _hp == 0 ? "EXPLODED, damaged everything nearby" : "dented";
    }

    public void ResetIt() { _hp = 40; _last = "-"; }
}

/// <summary>A pane of glass. One hit is enough, and health barely means anything.</summary>
public class Q42Glass : MonoBehaviour, IQ42Damageable
{
    int _hp = 1;
    string _last = "-";

    public string Label { get { return "Window"; } }
    public int Health { get { return _hp; } }
    public string LastReaction { get { return _last; } }

    public void TakeDamage(int amount)
    {
        _hp = 0;
        _last = "shattered, no matter how small the hit";
    }

    public void ResetIt() { _hp = 1; _last = "-"; }
}

/// <summary>A rock. Deliberately does not implement the interface.</summary>
public class Q42Rock : MonoBehaviour
{
}
