using System.Collections.Generic;

/// <summary>Question 5 - Destroy, DestroyImmediate, SetActive and enabled.</summary>
public class Q5Lab : LabScene
{
    protected override string Title    { get { return "Four ways to switch an object off"; } }
    protected override string Subtitle { get { return "enabled, SetActive, Destroy and DestroyImmediate - what each one really does, and when"; } }
    protected override float[] TabWidths { get { return new[] { 220f, 260f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q5SwitchesPanel());
        panels.Add(new Q5TimingPanel());
        panels.Add(new Q5PoolingPanel());
    }
}
