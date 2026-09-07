using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 32 - the path a UI click takes.</summary>
public class Q32Lab : LabScene
{
    protected override string Title    { get { return "A click crosses five things, and any one can eat it"; } }
    protected override string Subtitle { get { return "How a click actually reaches a button, the checklist in the order that finds it fastest, and the tool that answers it in five seconds"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 220f, 260f, 300f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q32ChainPanel());
        panels.Add(new Q32ChecklistPanel());
        panels.Add(new Q32PointerPanel());
    }
}
