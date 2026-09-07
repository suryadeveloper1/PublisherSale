using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 44 - building a save system.</summary>
public class Q44Lab : LabScene
{
    protected override string Title    { get { return "Gather it, turn it into JSON, write it carefully"; } }
    protected override string Subtitle { get { return "Why PlayerPrefs is not a save system, what JsonUtility silently drops, and the version field you cannot add later"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 240f, 260f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q44WritePanel());
        panels.Add(new Q44StoragePanel());
        panels.Add(new Q44LimitsPanel());
    }
}
