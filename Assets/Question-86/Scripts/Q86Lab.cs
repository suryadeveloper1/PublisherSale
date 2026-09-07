using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 86 - build size.</summary>
public class Q86Lab : LabScene
{
    protected override string Title    { get { return "Open the report before you change anything"; } }
    protected override string Subtitle { get { return "Where the space actually is, in what order to take it, and the three different sizes people mean by \"build size\""; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 280f, 260f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q86ReportPanel());
        panels.Add(new Q86SavingPanel());
        panels.Add(new Q86SizePanel());
    }
}
