using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 1 - Awake, OnEnable and Start.</summary>
public class Q1Lab : LabScene
{
    protected override string Title    { get { return "Unity runs the scene in phases, not object by object"; } }
    protected override string Subtitle { get { return "The order of Awake, OnEnable and Start - and why a reference to another object never belongs in Awake"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 230f, 220f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q1PhasesPanel());
        panels.Add(new Q1ReferencePanel());
        panels.Add(new Q1PairsPanel());
    }
}
