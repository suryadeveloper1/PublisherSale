using UnityEngine;

/// <summary>Section 2 - the three side by side, and which to pick.</summary>
public class Q53ComparePanel : LabPanel
{
    public override string TabName { get { return "Which one, when"; } }

    protected override void Build()
    {
        BuildTable();
        BuildPick();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Six differences, and the first one is the important one", 0, 0, W, 452);

        LabUI.Label(card, "h1", "",                LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "COROUTINE",       LabTheme.Caption, LabTheme.Green,  TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 400, 18);
        LabUI.Label(card, "h3", "ASYNC / AWAIT",   LabTheme.Caption, LabTheme.Red,    TextAnchor.UpperLeft, FontStyle.Bold).At(768, LabUI.CardTop, 400, 18);
        LabUI.Label(card, "h4", "AWAITABLE  (UNITY 6)", LabTheme.Caption, LabTheme.Cyan, TextAnchor.UpperLeft, FontStyle.Bold).At(1188, LabUI.CardTop, W - 1244, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, "What stops it",
            "The object being disabled or destroyed",
            "Nothing. It keeps going.",
            "destroyCancellationToken, if you pass it");
        Row(card, 170, "Can it return a value",
            "No - a callback or a field",
            "Yes, Task<T>",
            "Yes, Awaitable<T>");
        Row(card, 232, "Allocation",
            "A little on every StartCoroutine",
            "Task is a class, so heap",
            "Pooled - close to zero");
        Row(card, 294, "Other threads",
            "No, always the main thread",
            "Yes, with Task.Run",
            "Yes, BackgroundThreadAsync()");
        Row(card, 356, "At timeScale 0",
            "WaitForSeconds stops",
            "Does not stop - it is on the real clock",
            "Both forms are provided");

        LabUI.Label(card, "f",
            "The first row is the whole risk. A coroutine is owned by a GameObject; an async method is owned by " +
            "nothing at all.",
            LabTheme.Body, LabTheme.InkMid).At(28, 414, W - 56, 30);
    }

    void Row(Transform card, float y, string what, string co, string async, string aw)
    {
        LabUI.Box(card, "d", LabTheme.Line).At(28, y + 2, 3, 42);
        LabUI.Label(card, "w", what,  17, LabTheme.Ink,    TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 300, 42);
        LabUI.Label(card, "a", co,    16, LabTheme.InkMid, TextAnchor.UpperLeft).At(348,  y, 400, 42);
        LabUI.Label(card, "b", async, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(768,  y, 400, 42);
        LabUI.Label(card, "c", aw,    16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1188, y, W - 1244, 42);
    }

    void BuildPick()
    {
        var card = LabUI.Card(Root, "P", "So the choice is about what the work belongs to", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 3f;

        Pick(card, 28, cw, LabTheme.Green, "Coroutine",
             "when the work is gameplay",
             new[] { "A fade, a wave spawn, a cooldown",
                     "The work should stop when the object does",
                     "It needs to spread across frames",
                     "It should pause with the game" });

        Pick(card, 28 + cw + 12f, cw, LabTheme.Red, "async / await",
             "when the work is outside the game",
             new[] { "A server call, a file read, a login",
                     "You need a value back",
                     "Several things at once, with WhenAll",
                     "And you owe it a CancellationToken" });

        Pick(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Cyan, "Awaitable",
             "when you are on Unity 6 and want both",
             new[] { "Cancels with the object, like a coroutine",
                     "Returns values, like a Task",
                     "Pooled, so allocation is near zero",
                     "And switching threads is one line" });
    }

    void Pick(Transform card, float x, float cw, Color c, string name, string when, string[] rows)
    {
        var box = LabUI.Round(card, "P", c.A(0.10f), LabUI.CardRadius).At(x, LabUI.CardTop, cw, 200);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 28);
        LabUI.Label(box.transform, "w", when, LabTheme.Small, LabTheme.Ink).At(24, 50, cw - 48, 24);
        for (int i = 0; i < rows.Length; i++)
        {
            float y = 82f + i * 28f;
            LabUI.Box(box.transform, "d", c).At(24, y + 5, 3, 14);
            LabUI.Label(box.transform, "r", rows[i], LabTheme.Small, LabTheme.InkMid).At(38, y, cw - 66, 24);
        }
    }
}
