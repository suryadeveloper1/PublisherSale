using System.Collections.Generic;

/// <summary>Question 7 - prefab overrides, nested prefabs and variants.</summary>
public class Q7Lab : LabScene
{
    protected override string Title    { get { return "An instance only stores what you changed"; } }
    protected override string Subtitle { get { return "Prefab overrides, nested prefabs and variants - and when a variant is the right call"; } }
    protected override float[] TabWidths { get { return new[] { 180f, 250f, 230f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q7OverridePanel());
        panels.Add(new Q7NestedPanel());
        panels.Add(new Q7ChoosePanel());
    }
}
