using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 90 - making game code testable.</summary>
public class Q90Lab : LabScene
{
    protected override string Title    { get { return "Make the MonoBehaviour the glue, not the brain"; } }
    protected override string Subtitle { get { return "The problem is not the tests, it is the design - and the fix is done piece by piece, not as a rewrite"; } }
    protected override Color Accent    { get { return LabTheme.Green; } }
    protected override float[] TabWidths { get { return new[] { 260f, 220f, 250f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q90RulePanel());
        panels.Add(new Q90SplitPanel());
        panels.Add(new Q90AnswerPanel());
    }
}
