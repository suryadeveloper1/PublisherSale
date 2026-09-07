using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 81 - vision cones and detection.</summary>
public class Q81Lab : LabScene
{
    protected override string Title    { get { return "Cheapest check first, expensive check last"; } }
    protected override string Subtitle { get { return "Distance, angle, raycast - the order is the answer, and three small details are what show you have written it"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 270f, 290f, 260f }; } }

    Q81VisionPanel _vision;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _vision = new Q81VisionPanel();
        panels.Add(_vision);
        panels.Add(new Q81CodePanel());
        panels.Add(new Q81AnswerPanel());
    }

    protected override void OnLabDisable()
    {
        if (_vision != null) _vision.Teardown();
    }
}
