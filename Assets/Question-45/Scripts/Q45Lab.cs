using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 45 - the new Input System.</summary>
public class Q45Lab : LabScene
{
    protected override string Title    { get { return "A layer between the device and your code"; } }
    protected override string Subtitle { get { return "Why Unity replaced the old Input Manager, what an Action actually is, and the two traps everybody hits"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 230f, 280f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q45ActionPanel());
        panels.Add(new Q45ComparePanel());
        panels.Add(new Q45TrapsPanel());
    }
}
