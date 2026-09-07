using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 22 - Built-in, URP and HDRP.</summary>
public class Q22Lab : LabScene
{
    protected override string Title    { get { return "Choose the pipeline from the device, not from the trend"; } }
    protected override string Subtitle { get { return "What Built-in, URP and HDRP actually differ on, how to decide in two questions, and why the choice belongs to day one"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 260f, 290f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q22PipelinesPanel());
        panels.Add(new Q22ChoosePanel());
        panels.Add(new Q22CostPanel());
    }
}
