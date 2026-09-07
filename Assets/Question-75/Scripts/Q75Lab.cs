using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 75 - client-side prediction and reconciliation.</summary>
public class Q75Lab : LabScene
{
    protected override string Title    { get { return "A hundred milliseconds away, and it still feels instant"; } }
    protected override string Subtitle { get { return "Client-side prediction, reconciliation and interpolation - three words doing three different jobs"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 250f, 260f, 310f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q75LivePanel());
        panels.Add(new Q75CodePanel());
        panels.Add(new Q75FeelPanel());
    }
}
