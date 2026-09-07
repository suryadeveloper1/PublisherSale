using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 51 - struct against class.</summary>
public class Q51Lab : LabScene
{
    protected override string Title    { get { return "A struct is copied. A class shares an address."; } }
    protected override string Subtitle { get { return "Why Vector3 is a struct and Transform is a class, the compile error it causes, and the two costs a struct hides"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 230f, 290f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q51CopyPanel());
        panels.Add(new Q51ErrorPanel());
        panels.Add(new Q51BoxingPanel());
    }
}
