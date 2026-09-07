using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 96 - designing an inventory system.</summary>
public class Q96Lab : LabScene
{
    protected override string Title    { get { return "Ask four questions before you draw a single class"; } }
    protected override string Subtitle { get { return "Three layers, an event that carries a slot index, and an Add that returns what would not fit"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 270f, 260f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q96LivePanel());
        panels.Add(new Q96LayerPanel());
        panels.Add(new Q96SavePanel());
    }
}
