using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 48 - Mono, IL2CPP and code stripping.</summary>
public class Q48Lab : LabScene
{
    protected override string Title    { get { return "IL2CPP compiles everything before it ships. That is the catch."; } }
    protected override string Subtitle { get { return "Mono against IL2CPP, and why code that works in the Editor can throw in a build - stripping, AOT, and the two fixes"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 200f, 290f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q48BackendPanel());
        panels.Add(new Q48StripPanel());
        panels.Add(new Q48PracticePanel());
    }
}
