using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The estimate, as arithmetic rather than as a feeling. Every number here comes
/// from the sliders - the point being that a total nobody can guess is made of
/// parts that everybody can.
/// </summary>
public class Q99Estimate
{
    public class Part
    {
        public string Name;
        public float Days;
        public bool New;                       // never done this before
        public bool InScope = true;
    }

    public readonly List<Part> Parts = new List<Part>
    {
        new Part { Name = "Data model - definitions and stacks", Days = 0.5f },
        new Part { Name = "Add, remove, stack, split",           Days = 1.5f },
        new Part { Name = "UI grid and slot rendering",          Days = 1.5f },
        new Part { Name = "Drag and drop",                       Days = 1.5f, New = true },
        new Part { Name = "Save and load, with a version",       Days = 1f },
        new Part { Name = "Tooltips, icons, sound",              Days = 0.5f },
    };

    /// <summary>Bugs, review, tuning with the designer, edge cases, a QA round.</summary>
    public float EverythingElsePercent = 100f;

    public float CodingDays
    {
        get
        {
            float d = 0f;
            for (int i = 0; i < Parts.Count; i++) if (Parts[i].InScope) d += Parts[i].Days;
            return d;
        }
    }

    public float TotalDays
    {
        get { return CodingDays * (1f + EverythingElsePercent / 100f); }
    }

    /// <summary>A range, because a single number is a promise nobody can keep.</summary>
    public float Low  { get { return TotalDays * 0.85f; } }
    public float High { get { return TotalDays * 1.4f; } }

    public int UnknownParts
    {
        get
        {
            int n = 0;
            for (int i = 0; i < Parts.Count; i++) if (Parts[i].InScope && Parts[i].New) n++;
            return n;
        }
    }

    public float SpikeDays { get { return UnknownParts * 0.5f; } }
}
