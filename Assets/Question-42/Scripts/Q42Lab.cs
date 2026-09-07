using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 42 - interface or abstract class.</summary>
public class Q42Lab : LabScene
{
    protected override string Title    { get { return "An abstract class says what it is. An interface says what it can do."; } }
    protected override string Subtitle { get { return "How to choose, with a Unity example - and the serialization catch that shows you have actually used one"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 270f, 220f, 220f }; } }

    protected override void AddPanels(List<LabPanel> panels)
    {
        panels.Add(new Q42ShootPanel());
        panels.Add(new Q42ChoosePanel());
        panels.Add(new Q42UnityPanel());
    }
}
