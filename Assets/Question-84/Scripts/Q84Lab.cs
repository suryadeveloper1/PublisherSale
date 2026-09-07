using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 84 - thermal throttling and frame rate.</summary>
public class Q84Lab : LabScene
{
    protected override string Title    { get { return "The phone has no fan"; } }
    protected override string Subtitle { get { return "Thermal throttling, why a thirty-second test lies, and why a steady 30 beats a 45 that keeps sliding"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 250f, 310f, 280f }; } }

    Q84RatePanel _rate;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _rate = new Q84RatePanel();
        panels.Add(_rate);
        panels.Add(new Q84HeatPanel());
        panels.Add(new Q84AnswerPanel());
    }

    // This scene changes targetFrameRate and vSyncCount, so it puts them back.
    protected override void OnLabDisable()
    {
        if (_rate != null) _rate.Restore();
    }
}
