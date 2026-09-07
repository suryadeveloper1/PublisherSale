using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 43 - decoupling systems.</summary>
public class Q43Lab : LabScene
{
    protected override string Title    { get { return "The coin should not know the names of four managers"; } }
    protected override string Subtitle { get { return "Wiring score, UI, audio and achievements to one pickup - and where to stop, which is the half most people leave out"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 260f, 220f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q43WirePanel());
        panels.Add(new Q43ShapePanel());
        panels.Add(new Q43BalancePanel());
    }
}
