using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 57 - works in the Editor, breaks in the build.</summary>
public class Q57Lab : LabScene
{
    protected override string Title    { get { return "The Editor is more forgiving than the thing you ship"; } }
    protected override string Subtitle { get { return "The checklist for \"it works in the Editor but breaks in the build\", cheapest check first"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 220f, 260f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q57ChecklistPanel());
        panels.Add(new Q57LivePanel());
        panels.Add(new Q57StripPanel());
    }
}
