using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 40 - C# events, UnityEvents and ScriptableObject channels.</summary>
public class Q40Lab : LabScene
{
    protected override string Title    { get { return "All three let the speaker stay ignorant of the listener"; } }
    protected override string Subtitle { get { return "C# event, UnityEvent and ScriptableObject event channel - what each one buys, what it costs, and when to use it"; } }
    protected override Color Accent    { get { return LabTheme.Violet; } }
    protected override float[] TabWidths { get { return new[] { 250f, 230f, 290f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q40ThreePanel());
        panels.Add(new Q40ChoosePanel());
        panels.Add(new Q40LeakPanel());
    }
}
