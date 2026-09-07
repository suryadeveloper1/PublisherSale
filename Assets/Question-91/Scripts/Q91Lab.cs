using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 91 - CI and automated builds.</summary>
public class Q91Lab : LabScene
{
    protected override string Title    { get { return "Take the build off somebody's laptop"; } }
    protected override string Subtitle { get { return "One person making every build is a risk rather than an inconvenience - and the fix starts with a static method"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 230f, 300f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q91BuildPanel());
        panels.Add(new Q91StepPanel());
        panels.Add(new Q91RiskPanel());
    }
}
