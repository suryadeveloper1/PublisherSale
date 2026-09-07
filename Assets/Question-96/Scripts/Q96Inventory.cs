using System;
using UnityEngine;

/// <summary>
/// The template. In a project this is a ScriptableObject asset - one copy, shared
/// by everything, and the save file stores only its id.
/// </summary>
public class Q96ItemDefinition
{
    public string Id;
    public string Name;
    public int MaxStack = 99;
    public bool Equippable;
    public string Slot;                       // "weapon", "head", "chest"
    public Color Tint = Color.white;
}

/// <summary>
/// The instance. "Three potions", or "this particular sword, at 40 durability" -
/// player data, not asset data, and the distinction is the whole design.
/// </summary>
public class Q96ItemStack
{
    public Q96ItemDefinition Definition;
    public int Count;
    public int Durability = 100;
}

/// <summary>
/// The container. No MonoBehaviour anywhere - which is why it is testable, and
/// why the same class could run on a server.
/// </summary>
public class Q96Inventory
{
    public readonly Q96ItemStack[] Slots;
    public readonly string Name;

    /// <summary>The changed slot index - never the whole list.</summary>
    public event Action<int> OnSlotChanged;

    public int ChangeEvents;

    public Q96Inventory(string name, int size)
    {
        Name = name;
        Slots = new Q96ItemStack[size];
    }

    /// <summary>
    /// Returns whatever would not fit. Writing this as void is the most common
    /// mistake in an inventory system, because then the surplus vanishes.
    /// </summary>
    public int Add(Q96ItemDefinition def, int count)
    {
        // 1 - top up stacks of the same item that have room
        for (int i = 0; i < Slots.Length && count > 0; i++)
        {
            var s = Slots[i];
            if (s == null || s.Definition != def || s.Count >= def.MaxStack) continue;

            int take = Mathf.Min(def.MaxStack - s.Count, count);
            s.Count += take;
            count -= take;
            Changed(i);
        }

        // 2 - then take empty slots
        for (int i = 0; i < Slots.Length && count > 0; i++)
        {
            if (Slots[i] != null) continue;

            int take = Mathf.Min(def.MaxStack, count);
            Slots[i] = new Q96ItemStack { Definition = def, Count = take };
            count -= take;
            Changed(i);
        }

        // 3 - and hand back what did not fit
        return count;
    }

    /// <summary>Equipping is a move between containers, not a flag on an item.</summary>
    public bool MoveTo(int from, Q96Inventory other, int to)
    {
        if (from < 0 || from >= Slots.Length || Slots[from] == null) return false;
        if (to < 0 || to >= other.Slots.Length || other.Slots[to] != null) return false;

        other.Slots[to] = Slots[from];
        Slots[from] = null;

        Changed(from);
        other.Changed(to);
        return true;
    }

    public int Split(int slot)
    {
        var s = slot >= 0 && slot < Slots.Length ? Slots[slot] : null;
        if (s == null || s.Count < 2) return -1;

        int half = s.Count / 2;
        for (int i = 0; i < Slots.Length; i++)
        {
            if (Slots[i] != null) continue;
            s.Count -= half;
            Slots[i] = new Q96ItemStack { Definition = s.Definition, Count = half, Durability = s.Durability };
            Changed(slot);
            Changed(i);
            return i;
        }
        return -1;                                   // nowhere to put the other half
    }

    public void Clear()
    {
        for (int i = 0; i < Slots.Length; i++)
        {
            if (Slots[i] == null) continue;
            Slots[i] = null;
            Changed(i);
        }
        ChangeEvents = 0;
    }

    public int Used
    {
        get
        {
            int n = 0;
            for (int i = 0; i < Slots.Length; i++) if (Slots[i] != null) n++;
            return n;
        }
    }

    public int FirstFilled()
    {
        for (int i = 0; i < Slots.Length; i++) if (Slots[i] != null) return i;
        return -1;
    }

    void Changed(int slot)
    {
        ChangeEvents++;
        var h = OnSlotChanged;
        if (h != null) h(slot);
    }
}
