using System.Collections.Generic;

/// <summary>Question 8 - [SerializeField] private versus public.</summary>
public class Q8Lab : LabScene
{
    protected override string Title    { get { return "Public is not the price of an Inspector field"; } }
    protected override string Subtitle { get { return "[SerializeField] private versus public, the attributes worth adding, and the default that never applies"; } }
    protected override float[] TabWidths { get { return new[] { 240f, 270f, 230f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q8AccessPanel());
        panels.Add(new Q8AttributesPanel());
        panels.Add(new Q8DefaultsPanel());
    }
}
