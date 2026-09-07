using System.Collections.Generic;
using UnityEngine;

public enum Q83ModType { Flat, PercentAdd, PercentMult }

public struct Q83Mod
{
    public Q83ModType Type;
    public float Amount;
    public string Source;
    public float Expires;                        // Time.time, or 0 for "never"
}

/// <summary>
/// The version that cannot drift: the base value is never touched, and the
/// result is rebuilt from zero every time the list changes.
/// </summary>
public class Q83Stat
{
    public float BaseValue = 100f;
    public readonly List<Q83Mod> Mods = new List<Q83Mod>();

    public int Recalculations;                   // how often the sum was actually redone
    public int Reads;                            // how often anything asked for the value

    bool _dirty = true;
    float _cached;

    public float Value
    {
        get
        {
            Reads++;
            if (!_dirty) return _cached;
            _cached = Recalculate();
            _dirty = false;
            return _cached;
        }
    }

    public void Add(Q83Mod m)
    {
        Mods.Add(m);
        _dirty = true;
    }

    /// <summary>One call, however many modifiers that source added.</summary>
    public int RemoveAllFrom(string source)
    {
        int removed = Mods.RemoveAll(m => m.Source == source);
        if (removed > 0) _dirty = true;
        return removed;
    }

    public bool Has(string source)
    {
        return Mods.Exists(m => m.Source == source);
    }

    /// <summary>Expire anything whose time is up. Returns how many went.</summary>
    public int Expire(float now)
    {
        int removed = Mods.RemoveAll(m => m.Expires > 0f && now >= m.Expires);
        if (removed > 0) _dirty = true;
        return removed;
    }

    /// <summary>Flat, then additive percent, then multiplicative. Fixed, and written down.</summary>
    float Recalculate()
    {
        Recalculations++;

        float v = BaseValue, pct = 0f;
        for (int i = 0; i < Mods.Count; i++)
        {
            if (Mods[i].Type == Q83ModType.Flat) v += Mods[i].Amount;
            else if (Mods[i].Type == Q83ModType.PercentAdd) pct += Mods[i].Amount;
        }
        v *= 1f + pct;

        for (int i = 0; i < Mods.Count; i++)
            if (Mods[i].Type == Q83ModType.PercentMult) v *= Mods[i].Amount;

        return v;
    }

    /// <summary>The same modifiers in a different order - to show that order is a decision.</summary>
    public float ValueIfMultipliedFirst()
    {
        float v = BaseValue;
        for (int i = 0; i < Mods.Count; i++)
            if (Mods[i].Type == Q83ModType.PercentMult) v *= Mods[i].Amount;

        float pct = 0f;
        for (int i = 0; i < Mods.Count; i++)
            if (Mods[i].Type == Q83ModType.PercentAdd) pct += Mods[i].Amount;
        v *= 1f + pct;

        for (int i = 0; i < Mods.Count; i++)
            if (Mods[i].Type == Q83ModType.Flat) v += Mods[i].Amount;

        return v;
    }
}

// ---------------------------------------------------------------------------
/// <summary>
/// The version everybody writes first. It works perfectly until one removal is
/// missed - and then the number is wrong for the rest of the session.
/// </summary>
public class Q83Naive
{
    public float Attack = 100f;
    public bool LoseNextRemoval;
    public int MissedRemovals;

    public void Apply(float flat, float multiplier)
    {
        Attack += flat;
        Attack *= multiplier;
    }

    public void Undo(float flat, float multiplier)
    {
        if (LoseNextRemoval)
        {
            // A death, a scene reload, two buffs ending on the same frame - it
            // does not matter which. One missed call is enough.
            LoseNextRemoval = false;
            MissedRemovals++;
            return;
        }
        Attack /= multiplier;
        Attack -= flat;
    }

    public void Reset()
    {
        Attack = 100f;
        MissedRemovals = 0;
        LoseNextRemoval = false;
    }
}
