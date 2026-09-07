using System.Collections.Generic;

/// <summary>Question 9 - ScriptableObject: what, why and where.</summary>
public class Q9Lab : LabScene
{
    protected override string Title    { get { return "Data that lives in the project, not in a scene"; } }
    protected override string Subtitle { get { return "What a ScriptableObject is, how it differs from a MonoBehaviour, and the problem it actually solves"; } }
    protected override float[] TabWidths { get { return new[] { 250f, 260f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q9CopiesPanel());
        panels.Add(new Q9BehaviourPanel());
        panels.Add(new Q9TrapPanel());
    }
}
