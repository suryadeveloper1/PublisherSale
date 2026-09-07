using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 93 - code review in a Unity project.</summary>
public class Q93Lab : LabScene
{
    protected override string Title    { get { return "What to look at, and how to say it"; } }
    protected override string Subtitle { get { return "The Unity-specific checklist, the four rules that make feedback land, and the one question a Unity review always contains"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 260f, 230f, 240f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q93ScanPanel());
        panels.Add(new Q93SayPanel());
        panels.Add(new Q93RunItPanel());
    }
}
