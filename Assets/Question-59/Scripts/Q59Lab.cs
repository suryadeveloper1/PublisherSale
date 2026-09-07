using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 59 - Assembly Definitions.</summary>
public class Q59Lab : LabScene
{
    protected override string Title    { get { return "Architecture rules the compiler will actually hold you to"; } }
    protected override string Subtitle { get { return "Why one changed line recompiles everything, what an asmdef fixes, and the benefit that is not compile time"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 250f, 220f, 210f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q59SplitPanel());
        panels.Add(new Q59ArchPanel());
        panels.Add(new Q59MistakesPanel());
    }
}
