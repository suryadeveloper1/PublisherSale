using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 62 - packages and dependencies.</summary>
public class Q62Lab : LabScene
{
    protected override string Title    { get { return "Keep other people's code out of Assets, and behind an interface"; } }
    protected override string Subtitle { get { return "Twenty plugins and an impossible upgrade - where dependencies live, how they get pinned, and the wrapper that saves the year"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 250f, 230f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q62ManifestPanel());
        panels.Add(new Q62WrapperPanel());
        panels.Add(new Q62UpgradePanel());
    }
}
