using System.Collections.Generic;

/// <summary>
/// Question 4 - why new does not work on a MonoBehaviour, and what a fake null is.
/// The shell comes from LabScene; this only lists the sections.
/// </summary>
public class Q4Lab : LabScene
{
    protected override string Title    { get { return "Why a destroyed object is null, but not really null"; } }
    protected override string Subtitle { get { return "The C# half, the native half, and every null check that lies to you"; } }
    protected override float[] TabWidths { get { return new[] { 200f, 190f, 200f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q4HalvesPanel());
        panels.Add(new Q4FakeNullPanel());
        panels.Add(new Q4RulesPanel());
    }
}
