using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 24 - transparency, overdraw and sorting.</summary>
public class Q24Lab : LabScene
{
    protected override string Title    { get { return "Opaque is allowed to skip work. Transparent is not"; } }
    protected override string Subtitle { get { return "Why transparency costs so much more, why the order goes wrong, and the three ways to take it back"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 240f, 290f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q24OverdrawPanel());
        panels.Add(new Q24KindsPanel());
        panels.Add(new Q24FixPanel());
    }
}
