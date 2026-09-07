using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 77 - RPC, NetworkVariable and bandwidth.</summary>
public class Q77Lab : LabScene
{
    protected override string Title    { get { return "A NetworkVariable is a condition. An RPC is an event."; } }
    protected override string Subtitle { get { return "Which to use for what, and the four changes that halve the bandwidth bill without touching the gameplay"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 250f, 230f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q77BandwidthPanel());
        panels.Add(new Q77StatePanel());
        panels.Add(new Q77ChannelPanel());
    }
}
