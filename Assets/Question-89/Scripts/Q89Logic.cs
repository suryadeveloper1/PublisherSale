using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The kind of code that is worth testing: plain C#, no GameObjects, no Unity
/// lifecycle. Every one of these runs in microseconds.
/// </summary>
public static class Q89Combat
{
    /// <summary>Flip this and the tests on the first tab go red, which is the point of them.</summary>
    public static bool Broken;

    public static int Damage(int attack, int armour)
    {
        int raw = attack - armour;
        return Broken ? raw : Mathf.Max(1, raw);      // armour never takes damage below one
    }
}

public class Q89Health
{
    public int Max;
    public int Current;

    public Q89Health(int max) { Max = max; Current = max; }

    public void Set(int value)
    {
        Current = Mathf.Clamp(value, 0, Max);
    }
}

/// <summary>A small inventory, with the four cases that always have bugs in them.</summary>
public class Q89Inventory
{
    public readonly List<int> Slots = new List<int>();
    public int Capacity = 3;
    public int StackSize = 10;

    public int Add(int id, int count)
    {
        // Top up existing stacks first, then take new slots, then refuse.
        for (int i = 0; i < Slots.Count && count > 0; i++)
        {
            if (Slots[i] / 100 != id) continue;
            int room = StackSize - Slots[i] % 100;
            int take = Mathf.Min(room, count);
            Slots[i] += take;
            count -= take;
        }

        while (count > 0 && Slots.Count < Capacity)
        {
            int take = Mathf.Min(StackSize, count);
            Slots.Add(id * 100 + take);
            count -= take;
        }

        return count;                                  // whatever would not fit
    }

    public int CountOf(int id)
    {
        int n = 0;
        for (int i = 0; i < Slots.Count; i++)
            if (Slots[i] / 100 == id) n += Slots[i] % 100;
        return n;
    }
}

/// <summary>Seeded generation - the same seed must always give the same result.</summary>
public static class Q89Generator
{
    public static int[] Room(int seed, int count)
    {
        var rng = new System.Random(seed);
        var result = new int[count];
        for (int i = 0; i < count; i++) result[i] = rng.Next(0, 100);
        return result;
    }
}
