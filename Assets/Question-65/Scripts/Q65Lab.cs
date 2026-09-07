using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 65 - opaque, cutout and blend on a mobile GPU.</summary>
public class Q65Lab : LabScene
{
    protected override string Title    { get { return "The difference is what the GPU is allowed to skip"; } }
    protected override string Subtitle { get { return "Opaque, Alpha Clip and Alpha Blend on a tile-based mobile GPU - and why cutout is not the cheap option"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 280f, 270f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q65ModePanel());
        panels.Add(new Q65TilePanel());
        panels.Add(new Q65TablePanel());
    }
}
