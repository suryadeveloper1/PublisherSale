using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 74 - client, server, host, and what authority means in code.</summary>
public class Q74Lab : LabScene
{
    protected override string Title    { get { return "The client sends input. The server makes the truth."; } }
    protected override string Subtitle { get { return "Dedicated, host and peer-to-peer - and what \"server authoritative\" actually looks like in a method"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 250f, 280f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q74TopologyPanel());
        panels.Add(new Q74WordsPanel());
        panels.Add(new Q74AuthorityPanel());
    }
}
