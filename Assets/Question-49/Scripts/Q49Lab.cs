using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 49 - the mobile optimisation plan.</summary>
public class Q49Lab : LabScene
{
    protected override string Title    { get { return "Measure first, work only the side that is waiting"; } }
    protected override string Subtitle { get { return "A PC prototype at 60 FPS on a mid-range Android phone - the plan, the budget, and the heat"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 240f, 250f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q49PlanPanel());
        panels.Add(new Q49BudgetPanel());
        panels.Add(new Q49ThermalPanel());
    }
}
