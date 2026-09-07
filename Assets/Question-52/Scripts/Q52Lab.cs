using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 52 - GC spikes and memory leaks.</summary>
public class Q52Lab : LabScene
{
    protected override string Title    { get { return "Prove it is the collector before you change anything"; } }
    protected override string Subtitle { get { return "A steady 60 FPS with a hitch every few seconds - how to show it is GC, and why a leak is a different problem entirely"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 230f, 250f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q52HeapPanel());
        panels.Add(new Q52ProvePanel());
        panels.Add(new Q52LeakPanel());
    }
}
