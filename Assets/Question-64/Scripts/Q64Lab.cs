using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 64 - Shader Graph, HLSL and shader variants.</summary>
public class Q64Lab : LabScene
{
    protected override string Title    { get { return "Shader Graph writes HLSL. Every keyword doubles the build."; } }
    protected override string Subtitle { get { return "How to choose between them, what a shader variant is, and why a handful of keywords can double your build time"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 270f, 220f, 260f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q64VariantPanel());
        panels.Add(new Q64ChoosePanel());
        panels.Add(new Q64StructurePanel());
    }
}
