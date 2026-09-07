using System.Collections.Generic;

/// <summary>Question 11 - the classic DontDestroyOnLoad bugs.</summary>
public class Q11Lab : LabScene
{
    protected override string Title    { get { return "The manager that quietly became two"; } }
    protected override string Subtitle { get { return "The three bugs DontDestroyOnLoad brings with it, and the arrangement that avoids all of them"; } }
    protected override float[] TabWidths { get { return new[] { 220f, 240f, 240f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q11DuplicatePanel());
        panels.Add(new Q11OtherBugsPanel());
        panels.Add(new Q11BootstrapPanel());
    }
}
