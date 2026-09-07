using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 55 - native memory and assets.</summary>
public class Q55Lab : LabScene
{
    protected override string Title    { get { return "Most of the memory is not C#, and the collector cannot reach it"; } }
    protected override string Subtitle { get { return "900 MB on device with a 40 MB heap - where the rest is, how to free it, and why the fix is import settings"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 260f, 220f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q55MemoryPanel());
        panels.Add(new Q55FreePanel());
        panels.Add(new Q55SettingsPanel());
    }
}
