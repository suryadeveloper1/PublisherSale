using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 33 - CPU bound or GPU bound.</summary>
public class Q33Lab : LabScene
{
    protected override string Title    { get { return "Find out which one is waiting before you change anything"; } }
    protected override string Subtitle { get { return "25 FPS on a mid-range phone - how to tell whether it is the CPU or the GPU, and the thirty-second test that answers it"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 280f, 250f, 230f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q33BoundPanel());
        panels.Add(new Q33TestPanel());
        panels.Add(new Q33MethodPanel());
    }
}
