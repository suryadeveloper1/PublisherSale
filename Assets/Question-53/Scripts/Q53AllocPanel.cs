using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the coroutine allocation nobody notices, measured, and the three
/// small habits around it.
/// </summary>
public class Q53AllocPanel : LabPanel
{
    public override string TabName { get { return "The hidden allocation"; } }

    const int Reps = 20000;

    Text _fresh, _reused, _verdict;
    object _sink;

    protected override void Build()
    {
        BuildMeasure();
        BuildHabits();
    }

    void BuildMeasure()
    {
        var card = LabUI.Card(Root, "M", "Every  new WaitForSeconds  is a new object", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 190);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "k", "A NEW ONE EVERY TIME ROUND", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(a.transform, "c",
            "while (true)\n" +
            "{\n" +
            "    Spawn();\n" +
            "    yield return new WaitForSeconds(1f);\n" +
            "}",
            17, LabTheme.InkMid).At(24, 48, cw - 48, 130);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 190);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "k", "ONE, REUSED FOREVER", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(b.transform, "c",
            "var wait = new WaitForSeconds(1f);\n" +
            "while (true)\n" +
            "{\n" +
            "    Spawn();\n" +
            "    yield return wait;\n" +
            "}",
            17, LabTheme.InkMid).At(24, 48, cw - 48, 130);

        LabUI.Chip(card, "Create " + (Reps / 1000) + "K of each", 28, LabUI.CardTop + 210f, 260, 46,
                   LabTheme.Blue, Run).AsAction();

        float sw = (W - 56f - 320f - 12f) / 2f;
        _fresh  = Stat(card, 320,            sw, LabUI.CardTop + 200f, "A NEW ONE EACH TIME", LabTheme.Red);
        _reused = Stat(card, 320 + sw + 12f, sw, LabUI.CardTop + 200f, "THE SAME ONE, REUSED", LabTheme.Green);

        _verdict = LabUI.Label(card, "v",
            "A wave spawner that runs for a whole level does this thousands of times, and not one of those objects " +
            "does anything different from the last.",
            LabTheme.Body, LabTheme.InkMid).At(28, 386, W - 56, 56);
    }

    Text Stat(Transform card, float x, float w, float y, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, y, w, 156);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 22, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 36, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 50, w - 40, 90);
    }

    void Run()
    {
        Settle();
        long before = GC.GetTotalMemory(false);
        object last = null;
        for (int i = 0; i < Reps; i++) last = new WaitForSeconds(1f);
        long fresh = GC.GetTotalMemory(false) - before;
        _sink = last;

        Settle();
        before = GC.GetTotalMemory(false);
        var wait = new WaitForSeconds(1f);
        object held = null;
        for (int i = 0; i < Reps; i++) held = wait;
        long reused = GC.GetTotalMemory(false) - before;
        _sink = held;

        _fresh.text = Pretty(Math.Max(0, fresh));
        _reused.text = Pretty(Math.Max(0, reused));

        _verdict.text =
            "<b>" + Pretty(Math.Max(0, fresh)) + " against " + Pretty(Math.Max(0, reused)) + "</b>, for " +
            (Reps / 1000) + " thousand waits that all mean exactly the same thing.\n\n" +
            "It is small per object, which is why nobody notices - and it is a drip that never stops, which is why " +
            "it eventually shows up as a hitch.";
    }

    static void Settle()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    void BuildHabits()
    {
        var card = LabUI.Card(Root, "H", "And three small habits worth having", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 3f;

        Habit(card, 28, cw, LabTheme.Green, "yield return null is free",
              "It waits exactly one frame and allocates nothing at all. When you just need to spread work over " +
              "frames, this is the cheapest wait there is - cheaper than any WaitFor object.");

        Habit(card, 28 + cw + 12f, cw, LabTheme.Amber, "Do not start one by name",
              "StartCoroutine(\"MyRoutine\") uses reflection to find the method, so it is slower and it breaks " +
              "silently on a rename. Write StartCoroutine(MyRoutine()) instead.");

        Habit(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Blue, "Keep the handle to stop it",
              "StopCoroutine needs the same reference StartCoroutine returned. Store it in a field when you start " +
              "it, or you will have no way to stop that particular one later.");

        LabUI.Label(card, "f",
            "None of these is worth much on its own. Together they are the difference between coroutine code that " +
            "is quietly fine and coroutine code that shows up in a profile.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Habit(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "H", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 172);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 50);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 80, cw - 44, 82);
    }

    static string Pretty(long b)
    {
        if (b >= 1048576) return (b / 1048576f).ToString("0.0") + " MB";
        if (b >= 1024)    return (b / 1024f).ToString("0.0") + " KB";
        return b + " B";
    }
}
