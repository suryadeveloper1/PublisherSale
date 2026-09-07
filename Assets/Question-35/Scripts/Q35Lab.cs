using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 35 - object pooling.</summary>
public class Q35Lab : LabScene
{
    protected override string Title    { get { return "Do not make it, hide it. Do not kill it, take it back."; } }
    protected override string Subtitle { get { return "What pooling is, when it is worth the complexity, and the four mistakes that are in almost every first pool"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 250f, 250f, 220f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q35PoolPanel());
        panels.Add(new Q35WhenPanel());
        panels.Add(new Q35MistakesPanel());
    }
}
