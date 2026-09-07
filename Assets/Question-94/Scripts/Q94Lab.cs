using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 94 - one day of performance triage.</summary>
public class Q94Lab : LabScene
{
    protected override string Title    { get { return "Spend the first hour measuring"; } }
    protected override string Subtitle { get { return "One day, 20 FPS, and a publisher tomorrow - this question is about order, not about knowledge"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 230f, 210f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q94PlanPanel());
        panels.Add(new Q94BoundPanel());
        panels.Add(new Q94RulePanel());
    }
}
