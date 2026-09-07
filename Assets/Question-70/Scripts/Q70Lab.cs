using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 70 - frustum culling, occlusion culling and LOD.</summary>
public class Q70Lab : LabScene
{
    protected override string Title    { get { return "The fastest triangle is the one you never send"; } }
    protected override string Subtitle { get { return "Not visible, hidden, or too far to matter - three different questions, and all three run at once"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 260f, 290f, 270f }; } }

    Q70CullPanel _cull;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _cull = new Q70CullPanel();
        panels.Add(_cull);
        panels.Add(new Q70ToolsPanel());
        panels.Add(new Q70TrapsPanel());
    }

    protected override void OnLabDisable()
    {
        if (_cull != null) _cull.Teardown();
    }
}
