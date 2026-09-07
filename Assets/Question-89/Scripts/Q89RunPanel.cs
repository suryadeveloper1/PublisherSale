using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - twelve real assertions, run here, in microseconds.</summary>
public class Q89RunPanel : LabPanel
{
    public override string TabName { get { return "Run them, here"; } }

    RectTransform _list;
    LabChip _breakChip;
    Text _count, _time, _verdict;

    protected override void Build()
    {
        BuildRunner();
        BuildWhy();
        Refresh();
    }

    void BuildRunner()
    {
        var card = LabUI.Card(Root, "R", "Twelve assertions against plain C# logic", 0, 0, W, 540);
        LabUI.CardNote(card, "really executed, and really timed");

        _breakChip = LabUI.Chip(card, "Break the damage formula", 28, 76, 320, 46, LabTheme.Red,
                                () => { Q89Combat.Broken = !Q89Combat.Broken; Refresh(); }, 17);
        LabUI.Chip(card, "Run again", 364, 76, 180, 46, LabTheme.Blue, Refresh, 17).AsAction();

        float bw = 250f;
        _count = Stat(card, 600, 76, bw, "RESULT", LabTheme.Green);
        _time  = Stat(card, 600 + bw + 12f, 76, bw, "TOTAL TIME", LabTheme.Cyan);

        _list = LabUI.NewRect(card, "L").At(28, 200, 1000, 320);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(1060, 200, W - 1116, 320);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 28, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    void Refresh()
    {
        _breakChip.SetSelected(Q89Combat.Broken);

        var cases = Q89Runner.RunAll();
        int failed = Q89Runner.Failures(cases);

        _count.text = failed == 0 ? cases.Count + " passed" : failed + " of " + cases.Count + " failed";
        _count.color = failed == 0 ? LabTheme.Green : LabTheme.Red;
        _time.text = Q89Runner.LastMicroseconds.ToString("0") + " us";

        Draw(cases);

        _verdict.text = failed == 0
            ? LabTheme.Tag(LabTheme.Green) + "<b>All twelve, in microseconds.</b></color>  Not one GameObject was " +
              "created and Play was never pressed - which is why an Edit Mode suite can hold hundreds of these and " +
              "still finish before you have let go of the mouse.\n\n" +
              "<b>Now press \"Break the damage formula\".</b>  It removes the floor that keeps damage at one, which " +
              "is exactly the sort of change a designer asks for on a Tuesday afternoon."
            : LabTheme.Tag(LabTheme.Red) + "<b>The suite caught it immediately.</b></color>  The change looks " +
              "harmless - one Max removed - and it silently lets armour make an attack heal the target.\n\n" +
              "<b>This is the real reason to write tests in a game.</b>  Not to prove the code is right, but so that " +
              "changing a formula takes five minutes instead of two days of manual play - and so that nobody is " +
              "afraid to touch it.";
    }

    void Draw(List<Q89Runner.Case> cases)
    {
        BeginPool();

        for (int i = 0; i < cases.Count; i++)
        {
            var c = cases[i];
            float y = i * 26f;

            var dot = PoolBox(_list);
            dot.color = c.Passed ? LabTheme.Green : LabTheme.Red;
            dot.raycastTarget = false;
            Place(dot.rectTransform, 0f, y + 7f, 10f, 10f);

            var name = PoolText(_list);
            name.text = c.Name;
            name.color = c.Passed ? LabTheme.InkMid : LabTheme.Red;
            name.fontSize = LabTheme.Small;
            name.fontStyle = FontStyle.Normal;
            name.alignment = TextAnchor.MiddleLeft;
            Place(name.rectTransform, 22f, y, 640f, 22f);

            var got = PoolText(_list);
            got.text = c.Passed ? c.Got : "got " + c.Got + ", wanted " + c.Expected;
            got.color = c.Passed ? LabTheme.InkDim : LabTheme.Amber;
            got.fontSize = LabTheme.Small;
            got.fontStyle = FontStyle.Normal;
            got.alignment = TextAnchor.MiddleLeft;
            Place(got.rectTransform, 680f, y, 320f, 22f);
        }

        EndPool();
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "W", "The reason to write them, which is not the reason people expect",
                              0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "b",
            "<b>Tests in a game are not written to prove the code is correct.</b>  They are written so you can " +
            "change things without being afraid.\n\n" +
            "When a designer says \"change the damage formula\" and there are twenty tests, that change takes five " +
            "minutes and you can believe the result. Without them the same change costs two days of manual play - " +
            "which is why nobody volunteers to touch the old system, and why it stays bad for years.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 1020, 120);

        var box = LabUI.Round(card, "S", LabTheme.Cyan.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 118);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND HOW TO START", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Not by testing the whole project. The next bug you get: write a failing test for it first, then fix it. " +
            "In a year you have a real suite, and every test in it has a real bug behind it.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, bw - 48, 62);
    }
}
