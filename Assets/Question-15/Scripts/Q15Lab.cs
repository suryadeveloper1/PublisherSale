using System.Collections.Generic;

/// <summary>Question 15 - tunnelling and continuous collision detection.</summary>
public class Q15Lab : LabScene
{
    protected override string Title    { get { return "The bullet that went straight through the wall"; } }
    protected override string Subtitle { get { return "Why tunnelling happens in every physics engine, and the three ways out"; } }
    protected override float[] TabWidths { get { return new[] { 240f, 250f, 240f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q15TunnelPanel());
        panels.Add(new Q15RaycastBulletPanel());
        panels.Add(new Q15SummaryPanel());
    }
}
