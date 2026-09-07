using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 53 - coroutines, async/await and Awaitable.</summary>
public class Q53Lab : LabScene
{
    protected override string Title    { get { return "A coroutine belongs to an object. An async method belongs to nothing."; } }
    protected override string Subtitle { get { return "Which to pick for what, and the one bug async brings into Unity - produced here on demand"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 250f, 230f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q53BugPanel());
        panels.Add(new Q53ComparePanel());
        panels.Add(new Q53AllocPanel());
    }
}
