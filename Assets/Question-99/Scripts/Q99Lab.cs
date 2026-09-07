using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 99 - giving an estimate.</summary>
public class Q99Lab : LabScene
{
    protected override string Title    { get { return "Whole features are unguessable. Parts are not."; } }
    protected override string Subtitle { get { return "Break it up, separate what is new, count everything that is not coding, and give a range with a condition"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 220f, 290f, 300f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q99BreakPanel());
        panels.Add(new Q99StepPanel());
        panels.Add(new Q99SayPanel());
    }
}
