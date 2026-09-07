using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 23 - the vertex stage and the fragment stage.</summary>
public class Q23Lab : LabScene
{
    protected override string Title    { get { return "Eight corners, half a million pixels"; } }
    protected override string Subtitle { get { return "What runs in the vertex stage, what runs in the fragment stage, and why that gap decides the cost of a shader"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 250f, 250f, 220f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q23StagesPanel());
        panels.Add(new Q23WherePanel());
        panels.Add(new Q23CutPanel());
    }
}
