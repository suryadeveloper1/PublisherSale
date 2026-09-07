using UnityEngine;

/// <summary>Section 2 - the method, which matters more than the tools.</summary>
public class Q92MethodPanel : LabPanel
{
    public override string TabName { get { return "The method"; } }

    protected override void Build()
    {
        BuildMethod();
        BuildCode();
    }

    void BuildMethod()
    {
        var card = LabUI.Card(Root, "M", "Four steps, and they work on bugs no tool can find", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 36f) / 4f;

        Step(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue, "1", "Reproduce it",
             "Until the bug happens on demand you are guessing, and every fix is a guess about a guess. Getting it to happen reliably is often most of the work - and it is work, not preamble.");
        Step(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Green, "2", "Halve it",
             "Turn off half the objects in the scene. Gone? It was in that half. Four or five rounds takes two hundred objects down to three - and it needs no understanding of the bug at all.");
        Step(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "3", "Change one thing",
             "Two fixes applied together and it works: which one did it? Now you have a working build and no knowledge, which is worse than it sounds.");
        Step(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "4", "Ask where else",
             "One mistake is usually in three places, written by the same person on the same afternoon. Fixing one and shipping is how the same bug is reported three more times.");

        LabUI.Label(card, "f",
            "<b>The tools find the easy bugs.</b>  Anything Debug.Log catches was never going to take long. The ones " +
            "that matter happen every fiftieth frame, or only on one device, or only after fifteen minutes - and " +
            "those are found by method rather than by tooling.\n\n" +
            "Which is why this is the half of the answer worth giving second, after the tools, and at greater " +
            "length: it is the part that generalises.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 246f, W - 56, 130);
    }

    void Step(Transform card, float x, float cw, Color c, string n, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", n, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, 26, 26);
        LabUI.Label(box.transform, "t", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(50, 22, cw - 72, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 62, cw - 44, 152);
    }

    void BuildCode()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "D", "Draw the answer instead of printing it", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(a, "code",
            "void Update()\n" +
            "{\n" +
            "    bool seen = CanSee(player);\n" +
            "    Debug.DrawLine(eye.position, player.position,\n" +
            "                   seen ? Color.green : Color.red);\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 130);
        LabUI.Label(a, "b",
            "Six lines, and \"why can the guard see through that wall\" answers itself in the Scene view - because " +
            "the question was always spatial and a printed vector never was.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 142f, cw - 56, 110);

        var b = LabUI.Card(Root, "B", "And stop on the frame instead of filling the console", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(b, "code",
            "if (hp < 0 && !isDead)\n" +
            "{\n" +
            "    Debug.LogError($\"hp {hp} but isDead is false\", this);\n" +
            "    Debug.Break();      <color=#FB7185>// editor pauses right here</color>\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 130);
        LabUI.Label(b, "b",
            "For a bug that happens every fiftieth frame this is worth more than any amount of logging: the frame " +
            "you wanted is now sitting still, and every object in the scene can be opened in the Inspector.\n\n" +
            "The context argument makes the console entry click straight to the object that logged it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 142f, cw - 56, 110);
    }
}
