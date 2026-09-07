using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 80 - FSM, behaviour trees and utility AI.</summary>
public class Q80Lab : LabScene
{
    protected override string Title    { get { return "The problem is not the states. It is the transitions."; } }
    protected override string Subtitle { get { return "What a behaviour tree actually removes, when utility scoring fits better, and the separation that matters more than either"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 300f, 250f, 290f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q80ThreePanel());
        panels.Add(new Q80ChoosePanel());
        panels.Add(new Q80BoardPanel());
    }
}
