using System.Collections.Generic;

/// <summary>Question 17 - the four ways to move a Rigidbody.</summary>
public class Q17Lab : LabScene
{
    protected override string Title    { get { return "Four ways to move a Rigidbody"; } }
    protected override string Subtitle { get { return "transform.position, MovePosition, velocity and AddForce - and what each one costs you"; } }
    protected override float[] TabWidths { get { return new[] { 200f, 250f, 220f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q17MoversPanel());
        panels.Add(new Q17VelocityPanel());
        panels.Add(new Q17SmoothPanel());
    }
}
