using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 60 - domain reload and static state.</summary>
public class Q60Lab : LabScene
{
    protected override string Title    { get { return "Fast play mode did not create the bug. It revealed one."; } }
    protected override string Subtitle { get { return "What a play session without a domain reload leaves behind, and why the fix belongs to the code that owns the state"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 220f, 250f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q60ReloadPanel());
        panels.Add(new Q60FixPanel());
        panels.Add(new Q60AuditPanel());
    }
}
