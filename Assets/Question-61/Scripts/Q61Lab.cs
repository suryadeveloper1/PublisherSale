using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 61 - .meta files, GUIDs and missing scripts.</summary>
public class Q61Lab : LabScene
{
    protected override string Title    { get { return "A prefab remembers a number, not a name"; } }
    protected override string Subtitle { get { return "Why half the prefabs say Missing (Mono Script) after a merge, how to get them all back at once, and how to prevent it"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 200f, 230f, 200f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q61ChainPanel());
        panels.Add(new Q61ResolvePanel());
        panels.Add(new Q61PreventPanel());
    }
}
