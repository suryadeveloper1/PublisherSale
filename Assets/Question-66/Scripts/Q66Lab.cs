using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 66 - instancing and property blocks.</summary>
public class Q66Lab : LabScene
{
    protected override string Title    { get { return "A thousand crates, a thousand colours, one draw call"; } }
    protected override string Subtitle { get { return "Why renderer.material costs you both the memory and the batch, and what to reach for instead"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 300f, 260f, 290f }; } }

    Q66BatchPanel _batch;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _batch = new Q66BatchPanel();
        panels.Add(_batch);
        panels.Add(new Q66WaysPanel());
        panels.Add(new Q66CrowdPanel());
    }

    // The experiment creates real renderers - and, deliberately, real material
    // copies. Take the renderers with us when the scene goes.
    protected override void OnLabDisable()
    {
        if (_batch != null) _batch.Teardown();
    }
}
