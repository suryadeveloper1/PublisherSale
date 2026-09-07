using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 6 - what a coroutine really is, and how one dies quietly.</summary>
public class Q6Lab : LabScene
{
    protected override string Title    { get { return "A coroutine is not a thread"; } }
    protected override string Subtitle { get { return "What yield really does, and the three ways a coroutine stops without telling you"; } }
    protected override float[] TabWidths { get { return new[] { 210f, 290f, 240f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q6ThreadPanel());
        panels.Add(new Q6DeathsPanel());
        panels.Add(new Q6YieldPanel());
    }

    protected override void OnLabDisable()
    {
        // Two of the sections pause the game on purpose. Never leave it paused.
        Time.timeScale = 1f;
    }
}
