using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 28 - root motion.</summary>
public class Q28Lab : LabScene
{
    protected override string Title    { get { return "Who moves the character - the animation, or your code?"; } }
    protected override string Subtitle { get { return "What root motion is, when to turn it on, and why the character sometimes slides or drifts with it enabled"; } }
    protected override Color Accent    { get { return LabTheme.Violet; } }
    protected override float[] TabWidths { get { return new[] { 290f, 220f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q28OwnerPanel());
        panels.Add(new Q28DriftPanel());
        panels.Add(new Q28ChoosePanel());
    }
}
