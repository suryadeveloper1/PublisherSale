using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 95 - reviewing a script and finding what is wrong with it.</summary>
public class Q95Lab : LabScene
{
    protected override string Title    { get { return "Read it out loud, and sort as you go"; } }
    protected override string Subtitle { get { return "Nine faults in one script - and sorting them into crash, slow and design matters more than finding all nine"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 220f, 250f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q95ScriptPanel());
        panels.Add(new Q95TablePanel());
        panels.Add(new Q95SayPanel());
    }
}
