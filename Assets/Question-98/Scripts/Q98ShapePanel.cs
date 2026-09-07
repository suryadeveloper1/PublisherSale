using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - what a project actually looks like, measured on this one.</summary>
public class Q98ShapePanel : LabPanel
{
    public override string TabName { get { return "The shape of a project"; } }

    protected override void Build()
    {
        BuildScan();
        BuildFraming();
    }

    void BuildScan()
    {
        var card = LabUI.Card(Root, "S", "This project, by file size", 0, 0, W, 540);
        LabUI.CardNote(card, "walked on disk, right now");

        var r = Q98Scan.Run();

        float bw = 260f;
        Stat(card, 28 + (bw + 12f) * 0f, 76, bw, "C# FILES", r.Files + (r.Capped ? "+" : ""), LabTheme.Blue);
        Stat(card, 28 + (bw + 12f) * 1f, 76, bw, "TOTAL LINES", (r.Lines / 1000) + "K", LabTheme.InkMid);
        Stat(card, 28 + (bw + 12f) * 2f, 76, bw, "MEDIAN FILE", r.Median + " lines", LabTheme.Green);
        Stat(card, 28 + (bw + 12f) * 3f, 76, bw, "OVER 300 LINES", r.Over300.ToString(),
             r.Over300 > 0 ? LabTheme.Amber : LabTheme.Green);
        Stat(card, 28 + (bw + 12f) * 4f, 76, bw, "OVER 600 LINES", r.Over600.ToString(),
             r.Over600 > 0 ? LabTheme.Red : LabTheme.Green);

        // ---- the biggest ----
        LabUI.Label(card, "h1", "LARGEST FILES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 206, 460, 18);
        LabUI.Label(card, "h2", "LINES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(508, 206, 120, 18);
        LabUI.Hairline(card, 28, 228, 600);

        float maxLines = r.Biggest.Count > 0 ? r.Biggest[0].Lines : 1;
        for (int i = 0; i < r.Biggest.Count; i++)
        {
            float y = 244 + i * 34f;
            var e = r.Biggest[i];
            LabUI.Label(card, "n", e.Name, 15, LabTheme.InkMid, TextAnchor.UpperLeft).At(28, y, 460, 26);
            LabUI.Label(card, "v", e.Lines.ToString(), 15, LabTheme.Ink,
                        TextAnchor.UpperLeft, FontStyle.Bold).At(508, y, 120, 26);
            LabUI.Round(card, "bg", LabTheme.Surface2, 4).At(640, y + 8, 300, 10);
            LabUI.Round(card, "fg", e.Lines > 600 ? LabTheme.Red : e.Lines > 300 ? LabTheme.Amber : LabTheme.Green, 4)
                .At(640, y + 8, Mathf.Max(3f, 300f * e.Lines / maxLines), 10);
        }

        LabUI.Label(card, "n",
            "<b>A four-thousand-line GameManager is not a story - it is what happens to any file that nobody was " +
            "ever given permission to split.</b>  Every one of those lines was added by somebody reasonable, in a " +
            "hurry, who could see that the alternative was a conversation.\n\n" +
            "<b>Which is why the answer to this question is never \"I would refactor it\".</b>  Somebody already " +
            "knew it should be refactored; that was not the missing ingredient.",
            LabTheme.Body, LabTheme.InkMid).At(1000, 206, W - 1056, 200);

        LabUI.Label(card, "f",
            "The numbers above are this project's, so they are small - it is a set of self-contained lab scenes " +
            "rather than three years of a shipping game. The shape is the point: a long tail of small files and a " +
            "few that are much larger than the rest.",
            LabTheme.Small, LabTheme.InkDim).At(28, 456, W - 56, 70);
    }

    void Stat(Transform card, float x, float y, float w, string kicker, string value, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        LabUI.Label(box.transform, "v", value, 28, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    void BuildFraming()
    {
        var card = LabUI.Card(Root, "F", "What is actually being asked", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 120);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "The worst answer", 19, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 16, cw - 48, 26);
        LabUI.Label(a.transform, "b",
            "\"I would refactor it.\"  It says you would arrive at a three-year-old project and spend your first " +
            "month rewriting code you do not understand yet, while a feature is due in two weeks.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, cw - 48, 62);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop, cw, 120);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "The best answer", 19, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 16, cw - 48, 26);
        LabUI.Label(b.transform, "b",
            "\"I would ship the feature first, and clean up what I walk past on the way.\"  It is not timidity - it " +
            "is the only version of this that actually works, and the next tab is why.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, cw - 48, 62);
    }
}
