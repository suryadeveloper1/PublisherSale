using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 88 - native plugins and platform code.</summary>
public class Q88Lab : LabScene
{
    protected override string Title    { get { return "One interface, three implementations, one decision"; } }
    protected override string Subtitle { get { return "How to reach native code on Android and iOS - and how to stop platform checks spreading through the project"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 300f, 290f, 300f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q88SwapPanel());
        panels.Add(new Q88PluginPanel());
        panels.Add(new Q88TrapPanel());
    }
}
