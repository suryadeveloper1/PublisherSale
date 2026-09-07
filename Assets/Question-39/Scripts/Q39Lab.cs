using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 39 - the singleton, and what it costs.</summary>
public class Q39Lab : LabScene
{
    protected override string Title    { get { return "Writing one is easy. Knowing the price is the answer."; } }
    protected override string Subtitle { get { return "A singleton done properly, the three costs it brings with it, and the three things to reach for first"; } }
    protected override Color Accent    { get { return LabTheme.Violet; } }
    protected override float[] TabWidths { get { return new[] { 230f, 250f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q39ProperPanel());
        panels.Add(new Q39CostPanel());
        panels.Add(new Q39InsteadPanel());
    }
}
