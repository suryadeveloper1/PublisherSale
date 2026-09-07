using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 78 - cheating, and what validation can and cannot reach.</summary>
public class Q78Lab : LabScene
{
    protected override string Title    { get { return "Read every client message as though it were a lie"; } }
    protected override string Subtitle { get { return "Which cheats validation stops completely, which it only narrows, and the one it cannot touch"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 250f, 240f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q78GuardPanel());
        panels.Add(new Q78RulePanel());
        panels.Add(new Q78NotPanel());
    }
}
