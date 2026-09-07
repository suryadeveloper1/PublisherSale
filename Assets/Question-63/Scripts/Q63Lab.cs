using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 63 - editor and import speed.</summary>
public class Q63Lab : LabScene
{
    protected override string Title    { get { return "Editor speed is developer time, so treat it as performance"; } }
    protected override string Subtitle { get { return "Forty-five minutes to open and twenty seconds to save - what each of those actually is, and what fixes it"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 260f, 230f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q63SizePanel());
        panels.Add(new Q63FixPanel());
        panels.Add(new Q63CostPanel());
    }
}
