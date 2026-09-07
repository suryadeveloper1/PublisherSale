using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 69 - Particle System, VFX Graph, and what actually costs.</summary>
public class Q69Lab : LabScene
{
    protected override string Title    { get { return "A thousand small particles is cheaper than twenty big ones"; } }
    protected override string Subtitle { get { return "Shuriken against VFX Graph, and why \"reduce the particle count\" is the wrong first answer"; } }
    protected override Color Accent    { get { return LabTheme.Amber; } }
    protected override float[] TabWidths { get { return new[] { 300f, 270f, 250f }; } }

    Q69OverdrawPanel _over;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _over = new Q69OverdrawPanel();
        panels.Add(_over);
        panels.Add(new Q69ChoosePanel());
        panels.Add(new Q69AnswerPanel());
    }

    protected override void OnLabDisable()
    {
        if (_over != null) _over.Teardown();
    }
}
