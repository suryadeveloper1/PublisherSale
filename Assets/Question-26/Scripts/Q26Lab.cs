using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 26 - Z-fighting, and the camera's near and far planes.</summary>
public class Q26Lab : LabScene
{
    protected override string Title    { get { return "Raising the near plane beats lowering the far plane"; } }
    protected override string Subtitle { get { return "Why two distant surfaces flicker, where the depth buffer spends its precision, and the fixes in the order that pays"; } }
    protected override Color Accent    { get { return LabTheme.Violet; } }
    protected override float[] TabWidths { get { return new[] { 280f, 240f, 300f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q26PrecisionPanel());
        panels.Add(new Q26FixPanel());
        panels.Add(new Q26CameraPanel());
    }
}
