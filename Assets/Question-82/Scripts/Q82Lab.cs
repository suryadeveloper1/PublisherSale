using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 82 - time slicing and AI budgets.</summary>
public class Q82Lab : LabScene
{
    protected override string Title    { get { return "Not every enemy has to think every frame"; } }
    protected override string Subtitle { get { return "Time slicing, AI level of detail and frame budgets - the same work, spread, and the delta-time trap inside all of it"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 300f, 290f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q82SlicePanel());
        panels.Add(new Q82CodePanel());
        panels.Add(new Q82AnswerPanel());
    }
}
