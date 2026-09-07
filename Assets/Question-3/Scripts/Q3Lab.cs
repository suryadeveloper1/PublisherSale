using System.Collections.Generic;

/// <summary>
/// Question 3 - composition instead of inheritance.
/// The shell comes from LabScene; this only lists the sections.
/// </summary>
public class Q3Lab : LabScene
{
    protected override string Title    { get { return "An object is whatever you attach to it"; } }
    protected override string Subtitle { get { return "GameObject, Component, Transform - and why a deep MonoBehaviour chain falls apart"; } }
    protected override float[] TabWidths { get { return new[] { 260f, 260f, 220f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q3BuilderPanel());
        panels.Add(new Q3TreeVsBoxPanel());
        panels.Add(new Q3TransformPanel());
    }
}
