using System.Collections.Generic;

/// <summary>Question 19 - physics performance on mobile.</summary>
public class Q19Lab : LabScene
{
    protected override string Title    { get { return "Physics is eating 8 ms a frame"; } }
    protected override string Subtitle { get { return "The five things to change, in the order a good answer puts them"; } }
    protected override float[] TabWidths { get { return new[] { 200f, 200f, 230f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q19BudgetPanel());
        panels.Add(new Q19MatrixPanel());
        panels.Add(new Q19InterviewPanel());
    }
}
