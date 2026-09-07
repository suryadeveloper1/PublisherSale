using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 36 - what lookups cost, and what to use instead.</summary>
public class Q36Lab : LabScene
{
    protected override string Title    { get { return "The wider the search, the higher the bill"; } }
    protected override string Subtitle { get { return "What GetComponent, Find and FindAnyObjectByType actually cost - timed here - and the three routes that avoid all of them"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 250f, 280f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q36BenchPanel());
        panels.Add(new Q36ScopePanel());
        panels.Add(new Q36RoutesPanel());
    }
}
