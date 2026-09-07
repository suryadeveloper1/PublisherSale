using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 83 - stats, modifiers and stat drift.</summary>
public class Q83Lab : LabScene
{
    protected override string Title    { get { return "Never change the base value"; } }
    protected override string Subtitle { get { return "A modifier list, a fixed order, a source on every entry - and why the drift bug becomes impossible rather than unlikely"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 240f, 260f, 310f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q83DriftPanel());
        panels.Add(new Q83CodePanel());
        panels.Add(new Q83DataPanel());
    }
}
