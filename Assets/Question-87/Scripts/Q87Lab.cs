using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 87 - debugging a crash you cannot reproduce.</summary>
public class Q87Lab : LabScene
{
    protected override string Title    { get { return "Get the log first. Guess afterwards."; } }
    protected override string Subtitle { get { return "\"After about fifteen minutes\" is a clue, not a mystery - and this question is entirely about process"; } }
    protected override Color Accent    { get { return LabTheme.Red; } }
    protected override float[] TabWidths { get { return new[] { 300f, 280f, 310f }; } }

    Q87ClimbPanel _climb;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _climb = new Q87ClimbPanel();
        panels.Add(_climb);
        panels.Add(new Q87ProcessPanel());
        panels.Add(new Q87ReportPanel());
    }

    // The demonstration leaks on purpose. It does not get to leak past the scene.
    protected override void OnLabDisable()
    {
        if (_climb != null) _climb.Teardown();
    }
}
