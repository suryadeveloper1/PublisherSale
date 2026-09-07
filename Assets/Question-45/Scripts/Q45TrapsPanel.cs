using UnityEngine;

/// <summary>Section 3 - the two traps, and the feature worth naming.</summary>
public class Q45TrapsPanel : LabPanel
{
    public override string TabName { get { return "Two traps, one feature"; } }

    protected override void Build()
    {
        BuildTraps();
        BuildFeature();
    }

    void BuildTraps()
    {
        var card = LabUI.Card(Root, "T", "Two traps, and everybody hits at least one", 0, 0, W, 372);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 244);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "1.  Both systems, or the wrong one", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "<b>Project Settings, Player, Active Input Handling.</b>\n\n" +
            "Set to Input System Package only, any leftover Input.GetKey throws at runtime - and it is a hard " +
            "exception, not a warning.\n\n" +
            "Set to Both, old code keeps working and you pay for two systems running, which is a real cost on " +
            "mobile.\n\n" +
            "This is the first thing to check when input mysteriously does nothing in a project somebody else set up.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        var b = LabUI.Round(card, "B", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 244);
        LabUI.Box(b.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "2.  Send Messages matches by name", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "An action called <b>Fire</b> looks for a method called <b>OnFire</b>. Rename the action and the method " +
            "is simply never called again.\n\n" +
            "No error. No warning. The button just stops doing anything.\n\n" +
            "Which is why the generated C# class is better on a large project: renaming an action there produces a " +
            "compile error, which is exactly what you want.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 172);

        LabUI.Label(card, "f",
            "Both traps share a shape you will recognise from the animation events question: a connection made by " +
            "string, checked by nothing, that breaks silently when somebody renames one end of it.",
            LabTheme.Body, LabTheme.InkMid).At(28, 322, W - 56, 44);
    }

    void BuildFeature()
    {
        var card = LabUI.Card(Root, "F", "And the feature that lands immediately in an interview", 0, 396, W, 384);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "n", "Interactions and Processors", 26, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 520, 34);

        LabUI.Label(card, "b",
            "Want tap to shoot and hold to aim, on the same button? Add a <b>Tap</b> interaction and a <b>Hold</b> " +
            "interaction to the binding. Not one line of code.\n\n" +
            "Stick deadzone, inverted axis, scaling, clamping - all <b>Processors</b>, set in the editor on the " +
            "binding.\n\n" +
            "On the old system every one of those was hand-written, in every project, slightly differently. Naming " +
            "these two shows you have used the new system rather than migrated away from the old one.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 44f, 820, 190);

        float cw = (W - 56f - 880f - 12f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(880, LabUI.CardTop, cw, 244);
        LabUI.Box(a.transform, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Interactions", 19, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 26);
        Bullets(a.transform, cw, LabTheme.Violet, new[] {
            "Tap  -  pressed and released quickly",
            "Hold  -  held past a threshold",
            "SlowTap, MultiTap, Press",
            "Each fires started, performed and canceled" });

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(880 + cw + 12f, LabUI.CardTop, cw, 244);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Processors", 19, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 26);
        Bullets(b.transform, cw, LabTheme.Green, new[] {
            "Stick Deadzone  -  ignore drift",
            "Invert  -  the option every shooter needs",
            "Scale and Clamp",
            "Normalize, for diagonal movement" });

        LabUI.Label(card, "task",
            "<b>Eight minutes.</b>  Make an Input Actions asset, give Move a WASD composite and a gamepad left " +
            "stick binding, add a PlayerInput component and write OnMove. Both devices now work, and you have not " +
            "written a single if.",
            LabTheme.Small, LabTheme.InkDim).At(28, 288, 820, 66);
    }

    void Bullets(Transform parent, float cw, Color c, string[] rows)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            float y = 60f + i * 42f;
            LabUI.Box(parent, "d", c).At(22, y + 6, 3, 18);
            LabUI.Label(parent, "r", rows[i], LabTheme.Small, LabTheme.InkMid).At(36, y, cw - 60, 38);
        }
    }
}
