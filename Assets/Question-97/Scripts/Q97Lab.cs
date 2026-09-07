using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 97 - remote players moving in jerks.</summary>
public class Q97Lab : LabScene
{
    protected override string Title    { get { return "Your car is smooth. That is the clue."; } }
    protected override string Subtitle { get { return "Two symptoms and two separate faults: jerky is a smoothing problem, jumping backwards is an ordering one"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 260f, 270f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q97LivePanel());
        panels.Add(new Q97CodePanel());
        panels.Add(new Q97AnswerPanel());
    }
}
