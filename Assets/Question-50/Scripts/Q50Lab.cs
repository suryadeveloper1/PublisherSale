using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 50 - Git with a Unity project.</summary>
public class Q50Lab : LabScene
{
    protected override string Title    { get { return "Every reference is a GUID, and the GUID lives in the .meta"; } }
    protected override string Subtitle { get { return "What .meta files are, what belongs in .gitignore, and why experienced teams avoid scene merges rather than resolving them"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 250f, 280f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q50GuidPanel());
        panels.Add(new Q50SetupPanel());
        panels.Add(new Q50MergePanel());
    }
}
