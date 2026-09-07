using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 56 - seeds and determinism.</summary>
public class Q56Lab : LabScene
{
    protected override string Title    { get { return "Same seed, same result - until something else touches Random"; } }
    protected override string Subtitle { get { return "Reproducing a player's procedural level on your own machine, and why Unity physics cannot be relied on to repeat"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 260f, 240f, 240f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q56SeedPanel());
        panels.Add(new Q56IsolatePanel());
        panels.Add(new Q56PhysicsPanel());
    }
}
