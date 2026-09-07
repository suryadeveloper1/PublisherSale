using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 25 - texture import settings and build size.</summary>
public class Q25Lab : LabScene
{
    protected override string Title    { get { return "Texture memory has nothing to do with the file size"; } }
    protected override string Subtitle { get { return "Which import settings to look at first on a 900 MB build, and exactly what each one is worth"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 280f, 250f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q25MemoryPanel());
        panels.Add(new Q25SettingsPanel());
        panels.Add(new Q25FindPanel());
    }
}
