using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 98 - joining an old project.</summary>
public class Q98Lab : LabScene
{
    protected override string Title    { get { return "Ship the feature first. Clean what you walk past."; } }
    protected override string Subtitle { get { return "Three years of code, nine hundred warnings, and a feature due in two weeks - this question asks whether you are sensible or brave"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 290f, 240f, 290f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q98ShapePanel());
        panels.Add(new Q98MonthPanel());
        panels.Add(new Q98WarnPanel());
    }
}
