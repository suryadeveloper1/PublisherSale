using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 67 - render textures, culling masks and camera stacking.</summary>
public class Q67Lab : LabScene
{
    protected override string Title    { get { return "A minimap, a mirror and a gun that stays out of walls"; } }
    protected override string Subtitle { get { return "All three are a second camera - and knowing which knobs make a second camera affordable is the whole answer"; } }
    protected override Color Accent    { get { return LabTheme.Blue; } }
    protected override float[] TabWidths { get { return new[] { 330f, 250f, 230f }; } }

    Q67MapPanel _map;
    Q67ScreenPanel _screen;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _map = new Q67MapPanel();
        _screen = new Q67ScreenPanel();
        panels.Add(_map);
        panels.Add(new Q67JobsPanel());
        panels.Add(_screen);
    }

    // A RenderTexture is not the collector's problem either.
    protected override void OnLabDisable()
    {
        if (_map != null) _map.Teardown();
        if (_screen != null) _screen.Teardown();
    }
}
