using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 31 - anchors, pivot and the Canvas Scaler.</summary>
public class Q31Lab : LabScene
{
    protected override string Title    { get { return "Position is decided last, after the anchor and the pivot"; } }
    protected override string Subtitle { get { return "Why a UI that looks perfect on a monitor breaks on a phone - anchors, pivot, Canvas Scaler and the safe area"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 240f, 230f, 300f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q31AnchorPanel());
        panels.Add(new Q31ScalerPanel());
        panels.Add(new Q31SafePanel());
    }
}
