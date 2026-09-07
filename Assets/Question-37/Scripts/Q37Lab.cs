using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 37 - the cost of a thousand empty Updates.</summary>
public class Q37Lab : LabScene
{
    protected override string Title    { get { return "The cost is not your code. It is getting to your code."; } }
    protected override string Subtitle { get { return "Why two thousand almost-empty Updates are slow, the Update Manager pattern, and the time slicing it makes possible"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 250f, 250f, 300f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q37CostPanel());
        panels.Add(new Q37PatternPanel());
        panels.Add(new Q37SlicePanel());
    }
}
