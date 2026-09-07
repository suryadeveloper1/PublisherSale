using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 29 - animation events.</summary>
public class Q29Lab : LabScene
{
    protected override string Title    { get { return "Do not time the hit. Mark it inside the clip."; } }
    protected override string Subtitle { get { return "Why WaitForSeconds desynchronises combat, what an Animation Event is, and the two traps that make one fail silently"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 250f, 300f, 300f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q29TimerPanel());
        panels.Add(new Q29EventPanel());
        panels.Add(new Q29TrapsPanel());
    }
}
