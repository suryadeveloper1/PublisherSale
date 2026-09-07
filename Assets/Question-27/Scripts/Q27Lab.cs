using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 27 - the Animator: states, transitions, parameters, blend trees, layers.</summary>
public class Q27Lab : LabScene
{
    protected override string Title    { get { return "Your code sets parameters. The Animator decides."; } }
    protected override string Subtitle { get { return "States, transitions, parameters, blend trees and layers - and when a second layer with an avatar mask is the answer"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 250f, 280f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q27MachinePanel());
        panels.Add(new Q27BlendPanel());
        panels.Add(new Q27BugsPanel());
    }
}
