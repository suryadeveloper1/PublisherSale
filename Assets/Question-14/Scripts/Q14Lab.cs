using System.Collections.Generic;

/// <summary>Question 14 - the trigger that never fires.</summary>
public class Q14Lab : LabScene
{
    protected override string Title    { get { return "Two objects touch and nothing happens"; } }
    protected override string Subtitle { get { return "Everything to check when OnTriggerEnter never fires, in the order you should check it"; } }
    protected override float[] TabWidths { get { return new[] { 210f, 220f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q14MatrixPanel());
        panels.Add(new Q14ChecklistPanel());
        panels.Add(new Q14DataPanel());
    }
}
