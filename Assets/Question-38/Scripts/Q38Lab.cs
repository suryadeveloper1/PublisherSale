using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 38 - Resources, AssetBundles and Addressables.</summary>
public class Q38Lab : LabScene
{
    protected override string Title    { get { return "What ships is decided by who holds the reference"; } }
    protected override string Subtitle { get { return "Direct references, the Resources folder, AssetBundles and Addressables - and why a 900 MB build is usually one of them"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 200f, 250f, 290f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q38RoutesPanel());
        panels.Add(new Q38ResourcesPanel());
        panels.Add(new Q38AddressablePanel());
    }
}
