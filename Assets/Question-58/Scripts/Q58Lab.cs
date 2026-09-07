using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 58 - editor tools and validation.</summary>
public class Q58Lab : LabScene
{
    protected override string Title    { get { return "Make the mistake impossible, with the cheapest tool that will"; } }
    protected override string Subtitle { get { return "Attributes, OnValidate, property drawers and custom editors - in the order they are worth reaching for"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 250f, 250f, 280f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q58ValidatePanel());
        panels.Add(new Q58LadderPanel());
        panels.Add(new Q58EditorPanel());
    }
}
