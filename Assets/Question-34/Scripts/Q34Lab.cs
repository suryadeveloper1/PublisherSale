using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 34 - where GC allocation comes from.</summary>
public class Q34Lab : LabScene
{
    protected override string Title    { get { return "None of these lines look expensive. All of them leave litter."; } }
    protected override string Subtitle { get { return "The ordinary-looking C# in Update that quietly allocates - measured, line by line, on this machine"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 260f, 250f, 320f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q34AllocPanel());
        panels.Add(new Q34LinesPanel());
        panels.Add(new Q34StructPanel());
    }
}
