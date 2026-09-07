using System.Collections.Generic;

/// <summary>Question 13 - static colliders, kinematic and dynamic bodies.</summary>
public class Q13Lab : LabScene
{
    protected override string Title    { get { return "Static, kinematic and dynamic"; } }
    protected override string Subtitle { get { return "What each setup means to the physics engine, and why moving a plain collider is so expensive"; } }
    protected override float[] TabWidths { get { return new[] { 220f, 230f, 230f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q13BodiesPanel());
        panels.Add(new Q13StaticTreePanel());
        panels.Add(new Q13MovePanel());
    }
}
