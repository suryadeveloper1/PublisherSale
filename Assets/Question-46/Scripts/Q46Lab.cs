using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 46 - timeScale, pause, and slow motion.</summary>
public class Q46Lab : LabScene
{
    protected override string Title    { get { return "Unity runs two clocks, and only one of them is scaled"; } }
    protected override string Subtitle { get { return "What Time.timeScale = 0 stops, what it does not, and the slow-motion detail almost nobody mentions"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 260f, 300f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q46ClockPanel());
        panels.Add(new Q46StopsPanel());
        panels.Add(new Q46SlowMoPanel());
    }

    // This scene really does change global time settings, so it really does put them back.
    protected override void OnLabDisable()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }
}
