using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 92 - debugging tools and method.</summary>
public class Q92Lab : LabScene
{
    protected override string Title    { get { return "The bug Debug.Log catches was always going to be easy"; } }
    protected override string Subtitle { get { return "The tools worth reaching for, what logging actually costs, and the method that finds the bugs no tool will"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 250f, 220f, 270f }; } }

    Q92ToolPanel _tools;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _tools = new Q92ToolPanel();
        panels.Add(_tools);
        panels.Add(new Q92MethodPanel());
        panels.Add(new Q92CostPanel());
    }

    protected override void OnLabDisable()
    {
        if (_tools != null) _tools.Teardown();
    }
}
