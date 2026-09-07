using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 73 - "fine in the Editor, flat in the build".</summary>
public class Q73Lab : LabScene
{
    protected override string Title    { get { return "Fine in the Editor, flat in the build"; } }
    protected override string Subtitle { get { return "The debugging list in the order that finds it fastest - bake, then settings, then material"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 250f, 260f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q73RunPanel());
        panels.Add(new Q73CausePanel());
        panels.Add(new Q73ToolPanel());
    }
}
