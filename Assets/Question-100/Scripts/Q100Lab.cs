using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 100 - the last question, and the end of the book.</summary>
public class Q100Lab : LabScene
{
    protected override string Title    { get { return "These ten minutes are the part where you interview them"; } }
    protected override string Subtitle { get { return "Six questions worth asking, four to save for later - and the four things that were underneath all hundred answers"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 250f, 310f, 240f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q100AskPanel());
        panels.Add(new Q100NotPanel());
        panels.Add(new Q100EndPanel());
    }
}
