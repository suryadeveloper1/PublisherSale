using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 76 - interpolation and lag compensation.</summary>
public class Q76Lab : LabScene
{
    protected override string Title    { get { return "You are always shooting at somebody's past"; } }
    protected override string Subtitle { get { return "Interpolation, extrapolation and the server rewind - and the trade-off no shooter has ever escaped"; } }
    protected override Color Accent    { get { return LabTheme.Violet; } }
    protected override float[] TabWidths { get { return new[] { 250f, 290f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q76LivePanel());
        panels.Add(new Q76RewindPanel());
        panels.Add(new Q76AnswerPanel());
    }
}
