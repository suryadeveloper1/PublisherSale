using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - the checklist, run against this project's own code.</summary>
public class Q93ScanPanel : LabPanel
{
    public override string TabName { get { return "Run the checklist"; } }

    protected override void Build()
    {
        BuildScan();
        BuildList();
    }

    void BuildScan()
    {
        var card = LabUI.Card(Root, "S", "A reviewer's first pass, over this project", 0, 0, W, 540);
        LabUI.CardNote(card, "a text scan, not a compiler");

        var r = Q93Review.Run();

        float bw = 260f;
        Stat(card, 28 + (bw + 12f) * 0f, 76, bw, "FILES READ", r.Files + (r.Capped ? "+" : ""), LabTheme.Blue);
        Stat(card, 28 + (bw + 12f) * 1f, 76, bw, "LINES", (r.Lines / 1000) + "K", LabTheme.InkMid);
        Stat(card, 28 + (bw + 12f) * 2f, 76, bw, "THINGS TO ASK ABOUT",
             Total(r).ToString(), Total(r) == 0 ? LabTheme.Green : LabTheme.Amber);
        Stat(card, 28 + (bw + 12f) * 3f, 76, bw, "DISTINCT RULES HIT", r.Counts.Count.ToString(), LabTheme.Violet);

        // ---- what it found ----
        LabUI.Label(card, "h1", "RULE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 206, 380, 18);
        LabUI.Label(card, "h2", "WHERE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(428, 206, 300, 18);
        LabUI.Label(card, "h3", "THE LINE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(748, 206, 620, 18);
        LabUI.Hairline(card, 28, 228, 1340);

        if (r.Findings.Count == 0)
        {
            LabUI.Label(card, "none",
                "Nothing matched. That is a real result rather than a compliment - these lab scripts are mostly " +
                "UI built in Awake, which is not where this checklist is aimed.",
                LabTheme.Body, LabTheme.InkDim).At(28, 244, 1340, 50);
        }

        for (int i = 0; i < r.Findings.Count; i++)
        {
            var f = r.Findings[i];
            float y = 244 + i * 28f;
            LabUI.Label(card, "r", f.Rule, 15, f.Tint, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 380, 24);
            LabUI.Label(card, "w", f.File + "  :  " + f.Line, 15, LabTheme.InkMid, TextAnchor.UpperLeft)
                .At(428, y, 300, 24);
            LabUI.Label(card, "t", f.Text, 14, LabTheme.InkDim, TextAnchor.UpperLeft).At(748, y, 620, 24);
        }

        LabUI.Label(card, "n",
            "<b>This is a text scan, and it says so.</b>  It cannot tell a cached GetComponent from a fresh one, and " +
            "it will miss things a compiler would catch - which is exactly the position a human reviewer is in on " +
            "a first read.\n\n" +
            "<b>Which is the point:</b>  a checklist does not replace judgement, it stops the obvious things " +
            "reaching the part of the review where judgement is needed.",
            LabTheme.Body, LabTheme.InkMid).At(28, 428, 1340, 100);

        // ---- counts on the right ----
        var box = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(1400, 76, W - 1428, 452);
        float cw = W - 1428;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "k", "BY RULE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 18);

        var keys = new List<KeyValuePair<string, int>>(r.Counts);
        keys.Sort((a, b) => b.Value.CompareTo(a.Value));
        for (int i = 0; i < keys.Count && i < 8; i++)
        {
            float y = 56 + i * 46f;
            LabUI.Label(box.transform, "n", keys[i].Key, 15, LabTheme.InkMid, TextAnchor.UpperLeft)
                .At(24, y, cw - 100, 40);
            LabUI.Label(box.transform, "v", keys[i].Value.ToString(), 20, LabTheme.Amber,
                        TextAnchor.UpperRight, FontStyle.Bold).At(cw - 72, y, 48, 26);
        }
    }

    static int Total(Q93Review.Result r)
    {
        int n = 0;
        foreach (var kv in r.Counts) n += kv.Value;
        return n;
    }

    void Stat(Transform card, float x, float y, float w, string kicker, string value, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        LabUI.Label(box.transform, "v", value, 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    void BuildList()
    {
        var card = LabUI.Card(Root, "L", "Six things to look for, and why each is a Unity question", 0, 564, W, 216);

        LabUI.Label(card, "h1", "WHAT TO LOOK AT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 44, 340, 18);
        LabUI.Label(card, "h2", "WHY IT IS DIFFERENT HERE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(388, 44, W - 444, 18);
        LabUI.Hairline(card, 28, 66, W - 56);

        Row(card, 76,  LabTheme.Red,    "The scene and prefab diff",
            "It is YAML, so nobody reads it. Ask what changed in the scene - an accidental transform or lighting change hides in there constantly.");
        Row(card, 99,  LabTheme.Amber,  "What is inside Update",
            "GetComponent, Find, new, string building, LINQ. Code that runs every frame does the most damage.");
        Row(card, 122, LabTheme.Violet, "Event pairing",
            "A += in OnEnable with no -= in OnDisable. The most common leak there is, and invisible in a diff.");
        Row(card, 145, LabTheme.Blue,   "Magic numbers",
            "if (dist < 4.5f) - what is that? A [SerializeField] instead, so a designer can change it without you.");
        Row(card, 168, LabTheme.Cyan,   "Null and order",
            "Was the reference taken in Awake or Start, and is anything used after being destroyed?");
        Row(card, 191, LabTheme.Green,  "Names",
            "The least glamorous and the most expensive. Manager2, temp, doStuff - all fine today, all costly in six months.");
    }

    void Row(Transform card, float y, Color c, string what, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 3, 3, 16);
        LabUI.Label(card, "w", what, 15, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 340, 22);
        LabUI.Label(card, "y", why, 14, LabTheme.InkMid, TextAnchor.UpperLeft).At(388, y, W - 444, 22);
    }
}
