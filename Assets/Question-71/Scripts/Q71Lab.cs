using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 71 - realtime, mixed, baked, and what probes do instead.</summary>
public class Q71Lab : LabScene
{
    protected override string Title    { get { return "Baked light is written down before the game runs"; } }
    protected override string Subtitle { get { return "Realtime, Mixed and Baked in one line - and why light probes are the half of this question that actually matters"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 290f, 200f, 290f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q71StatePanel());
        panels.Add(new Q71ModePanel());
        panels.Add(new Q71ProbePanel());
    }
}
