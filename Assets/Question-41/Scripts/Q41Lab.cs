using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 41 - restructuring AI as a state machine.</summary>
public class Q41Lab : LabScene
{
    protected override string Title    { get { return "Six flags is sixty-four combinations. One state is one."; } }
    protected override string Subtitle { get { return "Turning a 400-line if-else chain into a state machine - and why Enter and Exit are the part that actually pays"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 230f, 280f, 290f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q41MachinePanel());
        panels.Add(new Q41CodePanel());
        panels.Add(new Q41BeyondPanel());
    }
}
