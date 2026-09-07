using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - stop guessing and read the report. Here is this project's.</summary>
public class Q86ReportPanel : LabPanel
{
    public override string TabName { get { return "Read the report first"; } }

    protected override void Build()
    {
        BuildScan();
        BuildResources();
    }

    void BuildScan()
    {
        var card = LabUI.Card(Root, "S", "What is actually in this project, largest first", 0, 0, W, 540);
        LabUI.CardNote(card, "walked on disk, right now");

        var r = Q86Scan.Run();

        float bw = 260f;
        Stat(card, 28 + (bw + 12f) * 0f, 76, bw, "FILES SCANNED",
             r.Files + (r.Capped ? "+" : ""), LabTheme.Blue);
        Stat(card, 28 + (bw + 12f) * 1f, 76, bw, "TOTAL SOURCE SIZE", Q86Scan.Pretty(r.Total), LabTheme.Amber);
        Stat(card, 28 + (bw + 12f) * 2f, 76, bw, "IN A RESOURCES FOLDER",
             r.ResourcesFiles == 0 ? "none" : Q86Scan.Pretty(r.ResourcesBytes),
             r.ResourcesFiles == 0 ? LabTheme.Green : LabTheme.Red);
        Stat(card, 28 + (bw + 12f) * 3f, 76, bw, "BIGGEST SINGLE FILE",
             r.Biggest.Count > 0 ? Q86Scan.Pretty(r.Biggest[0].Bytes) : "-", LabTheme.Violet);

        // ---- the top files ----
        LabUI.Label(card, "h1", "LARGEST FILES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 206, 700, 18);
        LabUI.Label(card, "h2", "SIZE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(748, 206, 140, 18);
        LabUI.Hairline(card, 28, 228, 880);

        int shown = Mathf.Min(10, r.Biggest.Count);
        for (int i = 0; i < shown; i++)
        {
            var e = r.Biggest[i];
            float y = 242 + i * 28f;
            LabUI.Label(card, "p", Tail(e.Path, 72), 15,
                        e.InResources ? LabTheme.Red : LabTheme.InkMid, TextAnchor.UpperLeft).At(28, y, 700, 24);
            LabUI.Label(card, "s", Q86Scan.Pretty(e.Bytes), 15, LabTheme.Ink,
                        TextAnchor.UpperLeft, FontStyle.Bold).At(748, y, 140, 24);
        }

        // ---- by kind ----
        var kinds = new List<KeyValuePair<string, long>>(r.ByKind);
        kinds.Sort((a, b) => b.Value.CompareTo(a.Value));

        LabUI.Label(card, "h3", "BY KIND", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(948, 206, 400, 18);
        LabUI.Hairline(card, 948, 228, W - 976);

        float barW = W - 976f - 180f;
        for (int i = 0; i < kinds.Count && i < 8; i++)
        {
            float y = 242 + i * 32f;
            float frac = r.Total == 0 ? 0f : (float)kinds[i].Value / r.Total;

            LabUI.Label(card, "k", kinds[i].Key, 15, LabTheme.InkMid, TextAnchor.UpperLeft).At(948, y, 220, 24);
            LabUI.Round(card, "bg", LabTheme.Surface2, 4).At(1180, y + 6, barW, 12);
            LabUI.Round(card, "fg", Colour(i), 4).At(1180, y + 6, Mathf.Max(2f, barW * frac), 12);
            LabUI.Label(card, "v", Q86Scan.Pretty(kinds[i].Value), 14, LabTheme.InkDim,
                        TextAnchor.MiddleRight).At(W - 176f, y, 148, 24);
        }

        LabUI.Label(card, "n",
            "<b>These are source sizes on disk, not built sizes</b> - a PNG is recompressed for the target platform " +
            "and a WAV is re-encoded, so the numbers change in the build. What does not change is the ordering, and " +
            "the ordering is the whole point: in nearly every project a handful of files are half the total.\n\n" +
            "<b>In a real build the same list comes from the Editor log.</b>  Console menu, Open Editor Log, search " +
            "for <b>Build Report</b> - every asset by uncompressed size, largest first. Unity 6 also has the Build " +
            "Profiles window with the same data in a proper interface.",
            LabTheme.Body, LabTheme.InkMid).At(28, 424, 880, 100);
    }

    static Color Colour(int i)
    {
        switch (i % 6)
        {
            case 0: return LabTheme.Amber;
            case 1: return LabTheme.Blue;
            case 2: return LabTheme.Violet;
            case 3: return LabTheme.Cyan;
            case 4: return LabTheme.Green;
            default: return LabTheme.Red;
        }
    }

    void Stat(Transform card, float x, float y, float w, string kicker, string value, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        LabUI.Label(box.transform, "v", value, 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    static string Tail(string s, int n)
    {
        if (string.IsNullOrEmpty(s)) return "-";
        return s.Length <= n ? s : "..." + s.Substring(s.Length - (n - 3));
    }

    void BuildResources()
    {
        var card = LabUI.Card(Root, "R", "And the folder that catches everybody", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "b",
            "<b>Everything inside a Resources folder goes into the build</b>, used or not - because Unity cannot " +
            "know which names your code will ask for at runtime. The scan above counts it separately for exactly " +
            "that reason.\n\n" +
            "One team left test textures in there and shipped 120 MB of them in every build for two years. It is the " +
            "first place to look, it takes thirty seconds, and it is occasionally the entire answer.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 1020, 120);

        var box = LabUI.Round(card, "A", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 118);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND THE REPLACEMENT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Addressables. Assets are referenced by address and packed into groups you control - so unused ones are " +
            "not shipped, and some groups need not ship at install time at all.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, bw - 48, 60);
    }
}
