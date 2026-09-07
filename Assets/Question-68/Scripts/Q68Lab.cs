using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 68 - what post-processing costs, and what survives the cut.</summary>
public class Q68Lab : LabScene
{
    protected override string Title    { get { return "Four effects, half the frame rate. What stays?"; } }
    protected override string Subtitle { get { return "Not a yes-or-no list - a priced one, three quality tiers, and the single slider that beats all of it"; } }
    protected override Color Accent    { get { return LabTheme.Violet; } }
    protected override float[] TabWidths { get { return new[] { 320f, 240f, 310f }; } }

    Q68LivePanel _live;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _live = new Q68LivePanel();
        panels.Add(_live);
        panels.Add(new Q68CostPanel());
        panels.Add(new Q68TierPanel());
    }

    protected override void OnLabDisable()
    {
        if (_live != null) _live.Teardown();
    }
}
