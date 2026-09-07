using UnityEngine;

/// <summary>Section 1 - the list, run against this project rather than described.</summary>
public class Q73RunPanel : LabPanel
{
    public override string TabName { get { return "Run the list, here"; } }

    protected override void Build()
    {
        BuildRows();
        BuildOrder();
    }

    void BuildRows()
    {
        var card = LabUI.Card(Root, "R", "Six checks, answered by this project", 0, 0, W, 540);
        LabUI.CardNote(card, "live readings, not a description");

        LabUI.Label(card, "h1", "CHECK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(74, 76, 420, 18);
        LabUI.Label(card, "h2", "READING", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(514, 76, 340, 18);
        LabUI.Label(card, "h3", "WHAT IT MEANS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(874, 76, W - 930, 18);
        LabUI.Hairline(card, 28, 100, W - 56);

        var rows = Q73Check.Run();
        for (int i = 0; i < rows.Length; i++)
        {
            var r = rows[i];
            float y = 116 + i * 68f;
            Color c = r.Verdict == Q73Check.Level.Good ? LabTheme.Green
                    : r.Verdict == Q73Check.Level.Bad ? LabTheme.Red
                    : r.Verdict == Q73Check.Level.Warn ? LabTheme.Amber
                    : LabTheme.Blue;

            LabUI.Round(card, "n", c.A(0.18f), 12).At(28, y + 4, 30, 30);
            LabUI.Label(card, "i", (i + 1).ToString(), 16, c, TextAnchor.MiddleCenter, FontStyle.Bold)
                .At(28, y + 4, 30, 30);

            LabUI.Label(card, "k", r.Name, 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(74, y, 420, 52);
            LabUI.Label(card, "v", r.Reading, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(514, y, 340, 52);
            LabUI.Label(card, "t", r.Note, LabTheme.Small, LabTheme.InkMid).At(874, y, W - 930, 56);
        }

        LabUI.Label(card, "f",
            "<b>The order is the answer, not the list.</b>  Bake first, then settings, then materials - because the " +
            "first two account for most of these reports and both take seconds to check, while the last one takes " +
            "a Frame Debugger session.",
            LabTheme.Body, LabTheme.InkMid).At(28, 496, W - 56, 40);
    }

    void BuildOrder()
    {
        var card = LabUI.Card(Root, "O", "Top to bottom: bake, then settings, then material", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Step(card, 28, cw, LabTheme.Green, "BAKE",
             "Was lighting generated, and does this scene carry it? Historically the answer was almost always Auto " +
             "Generate left on, which produced editor-only lighting that never reached the build.");
        Step(card, 28 + cw + 12f, cw, LabTheme.Amber, "SETTINGS",
             "Quality level, environment lighting source, colour space. The editor runs on one set of settings and " +
             "the build defaults to another, and nothing warns you.");
        Step(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Red, "MATERIAL",
             "Only now: has a shader been stripped and left a material on a fallback? This one is real, and it is " +
             "last because it is the rarest and the slowest to check.");
    }

    void Step(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 118);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 16, cw - 44, 26);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 46, cw - 44, 62);
    }
}
