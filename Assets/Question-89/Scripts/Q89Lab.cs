using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 89 - the Unity Test Framework, and what is worth testing.</summary>
public class Q89Lab : LabScene
{
    protected override string Title    { get { return "Test what is arithmetic. Play what is feel."; } }
    protected override string Subtitle { get { return "What is worth testing in a game, what is a waste of an afternoon, and the real reason to write any of them"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 240f, 240f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q89RunPanel());
        panels.Add(new Q89WhatPanel());
        panels.Add(new Q89SetupPanel());
    }

    // The break switch is static, so it does not survive the scene.
    protected override void OnLabDisable()
    {
        Q89Combat.Broken = false;
    }
}
