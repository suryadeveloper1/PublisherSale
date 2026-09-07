using System.Collections.Generic;

/// <summary>Question 12 - what Unity serializes and what it silently skips.</summary>
public class Q12Lab : LabScene
{
    protected override string Title    { get { return "The value that resets itself every time you press Play"; } }
    protected override string Subtitle { get { return "What Unity serializes, what it silently skips, and why a Dictionary never appears"; } }
    protected override float[] TabWidths { get { return new[] { 230f, 220f, 230f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q12FieldsPanel());
        panels.Add(new Q12DictionaryPanel());
        panels.Add(new Q12CustomPanel());
    }
}
