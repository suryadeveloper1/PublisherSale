using System.Collections.Generic;

/// <summary>Question 16 - the raycast family and LayerMask.</summary>
public class Q16Lab : LabScene
{
    protected override string Title    { get { return "Four ways to ask what is out there"; } }
    protected override string Subtitle { get { return "Raycast, SphereCast, OverlapSphere and RaycastAll - and what a LayerMask really is"; } }
    protected override float[] TabWidths { get { return new[] { 220f, 240f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q16QueriesPanel());
        panels.Add(new Q16MaskPanel());
        panels.Add(new Q16TrapsPanel());
    }
}
