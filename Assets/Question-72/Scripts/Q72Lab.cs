using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 72 - shadow acne, peter-panning and cascades.</summary>
public class Q72Lab : LabScene
{
    protected override string Title    { get { return "Both faults are two ends of the same slider"; } }
    protected override string Subtitle { get { return "Shadow acne, peter-panning, what cascades actually are, and why the biggest win is usually shadow distance"; } }
    protected override Color Accent    { get { return LabTheme.Violet; } }
    protected override float[] TabWidths { get { return new[] { 290f, 260f, 250f }; } }

    Q72BiasPanel _bias;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _bias = new Q72BiasPanel();
        panels.Add(_bias);
        panels.Add(new Q72CascadePanel());
        panels.Add(new Q72BlobPanel());
    }

    protected override void OnLabDisable()
    {
        if (_bias != null) _bias.Teardown();
    }
}
