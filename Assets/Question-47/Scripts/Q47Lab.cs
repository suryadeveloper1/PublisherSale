using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 47 - setting up audio.</summary>
public class Q47Lab : LabScene
{
    protected override string Title    { get { return "Mixer groups, one logarithm, and four import settings"; } }
    protected override string Subtitle { get { return "How to set audio up so the settings menu works, 3D sound is positioned, and music does not sit in memory"; } }
    protected override Color Accent    { get { return LabTheme.Violet; } }
    protected override float[] TabWidths { get { return new[] { 270f, 200f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q47MixerPanel());
        panels.Add(new Q47SpatialPanel());
        panels.Add(new Q47ImportPanel());
    }
}
