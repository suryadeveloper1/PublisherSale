using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 85 - safe area and aspect ratio.</summary>
public class Q85Lab : LabScene
{
    protected override string Title    { get { return "Those are two different problems"; } }
    protected override string Subtitle { get { return "The Canvas Scaler decides how big things look; Screen.safeArea decides where they are allowed to be"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 290f, 300f, 270f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q85ScreenPanel());
        panels.Add(new Q85FixPanel());
        panels.Add(new Q85TestPanel());
    }
}
