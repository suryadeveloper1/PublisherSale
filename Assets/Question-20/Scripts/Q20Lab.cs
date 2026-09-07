using System.Collections.Generic;

/// <summary>Question 20 - draw calls, SetPass calls and batching.</summary>
public class Q20Lab : LabScene
{
    protected override string Title    { get { return "The real cost is changing material, not drawing"; } }
    protected override string Subtitle { get { return "Draw calls, SetPass calls, and what static batching, instancing and the SRP Batcher each do"; } }
    protected override float[] TabWidths { get { return new[] { 240f, 240f, 230f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q20BatchPanel());
        panels.Add(new Q20TechniquesPanel());
        panels.Add(new Q20BreakPanel());
    }
}
