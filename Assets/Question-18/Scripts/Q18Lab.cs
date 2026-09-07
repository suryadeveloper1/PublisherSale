using System.Collections.Generic;

/// <summary>Question 18 - the four ForceModes.</summary>
public class Q18Lab : LabScene
{
    protected override string Title    { get { return "Same number, four completely different results"; } }
    protected override string Subtitle { get { return "What each ForceMode means, and why mass changes the answer for only two of them"; } }
    protected override float[] TabWidths { get { return new[] { 220f, 220f, 240f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q18MapPanel());
        panels.Add(new Q18MassPanel());
        panels.Add(new Q18WherePanel());
    }
}
