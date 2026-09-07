using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 30 - Canvas rebuild.</summary>
public class Q30Lab : LabScene
{
    protected override string Title    { get { return "One number changes, and the whole canvas is re-meshed"; } }
    protected override string Subtitle { get { return "What a Canvas rebuild is, the two kinds, and why splitting canvases fixes a HUD that costs milliseconds on mobile"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 260f, 250f, 240f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q30RebuildPanel());
        panels.Add(new Q30KindsPanel());
        panels.Add(new Q30FixPanel());
    }
}
