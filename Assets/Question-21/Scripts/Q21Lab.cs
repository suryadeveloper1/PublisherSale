using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 21 - material versus sharedMaterial.</summary>
public class Q21Lab : LabScene
{
    protected override string Title    { get { return "Reading .material is what allocates, not writing to it"; } }
    protected override string Subtitle { get { return "renderer.material versus renderer.sharedMaterial, the copy nobody collects, and the property block that avoids all of it"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 320f, 240f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q21CopyPanel());
        panels.Add(new Q21LeakPanel());
        panels.Add(new Q21RightWayPanel());
    }
}
