using System.Collections.Generic;

/// <summary>Question 10 - scene loading modes and an honest loading bar.</summary>
public class Q10Lab : LabScene
{
    protected override string Title    { get { return "Single wipes, Additive stacks"; } }
    protected override string Subtitle { get { return "Scene loading modes, and how to show a loading bar that does not sit at 90 percent"; } }
    protected override float[] TabWidths { get { return new[] { 250f, 240f, 220f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q10ModePanel());
        panels.Add(new Q10LoadingPanel());
        panels.Add(new Q10AdditivePanel());
    }
}
