using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the tools, with three of them actually used from the panel and
/// the cost of the fourth measured.
/// </summary>
public class Q92ToolPanel : LabPanel
{
    public override string TabName { get { return "The tools, used"; } }

    const int Calls = 100;

    Q92Draw _draw;
    Text _logMs, _plainMs, _bytes, _drawState;

    protected override void Build()
    {
        BuildLive();
        BuildTable();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "Three of them run from here, and one of them is measured", 0, 0, W, 540);
        LabUI.CardNote(card, "these buttons really do it");

        LabUI.Chip(card, "Debug.Log with a context object", 28, 76, 380, 46, LabTheme.Blue,
                   () => Debug.Log("Q92: this line has a context object - click it in the Console and Unity " +
                                   "selects the object that logged it.", _draw != null ? _draw.gameObject : null), 17)
            .AsAction();

        LabUI.Chip(card, "Debug.LogError, and then break", 28, 132, 380, 46, LabTheme.Red,
                   BreakNow, 17).AsAction();

        LabUI.Chip(card, "Measure what 100 logs cost", 28, 188, 380, 46, LabTheme.Amber,
                   Measure, 17).AsAction();

        float bw = 250f;
        _logMs   = Stat(card, 440 + (bw + 12f) * 0f, 76, bw, "100 DEBUG.LOG CALLS", LabTheme.Red);
        _plainMs = Stat(card, 440 + (bw + 12f) * 1f, 76, bw, "THE SAME STRINGS, NO LOG", LabTheme.Green);
        _bytes   = Stat(card, 440 + (bw + 12f) * 2f, 76, bw, "MANAGED BYTES", LabTheme.Cyan);

        _drawState = LabUI.Label(card, "d", "", 20, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(440, 200, W - 496, 34);

        LabUI.Label(card, "n",
            "<b>Debug.DrawLine is running right now.</b>  A real raycast is being cast at a real collider every " +
            "frame and the line is drawn green or red accordingly - <b>look in the Scene view</b>, with Gizmos on, " +
            "and it is there. That is the whole appeal of the tool: for anything spatial the answer arrives as a " +
            "picture rather than as three numbers you have to hold in your head.\n\n" +
            "<b>And the measurement above is the reason to be careful with Debug.Log.</b>  Every call builds a " +
            "string and collects a stack trace, and a Log left in Update can cost frames in a build. Set Stack Trace " +
            "to Errors only in Player Settings, and route your own logs through a helper marked " +
            "[Conditional(\"UNITY_EDITOR\")] so the call is not even compiled into a release build.\n\n" +
            "<b>Debug.Break()</b> pauses the editor on exactly the frame you care about - which beats a hundred log " +
            "lines, because the whole scene is then sitting in the Inspector waiting to be examined.",
            LabTheme.Body, LabTheme.InkMid).At(28, 260, W - 84, 260);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 28, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    void BreakNow()
    {
        Debug.LogError("Q92: this is the frame worth stopping on.", _draw != null ? _draw.gameObject : null);
        Debug.Break();
    }

    void Measure()
    {
        var sw = new System.Diagnostics.Stopwatch();
        long before = GC.GetTotalMemory(false);

        sw.Restart();
        for (int i = 0; i < Calls; i++)
            Debug.Log("Q92 measured log " + i + " of " + Calls);
        sw.Stop();
        double withLog = sw.Elapsed.TotalMilliseconds;

        long after = GC.GetTotalMemory(false);

        // The same strings, built and thrown away, without logging any of them.
        sw.Restart();
        int keep = 0;
        for (int i = 0; i < Calls; i++)
        {
            string s = "Q92 measured log " + i + " of " + Calls;
            keep += s.Length;
        }
        sw.Stop();

        _logMs.text = withLog.ToString("0.0") + " ms";
        _plainMs.text = sw.Elapsed.TotalMilliseconds.ToString("0.00") + " ms";
        _bytes.text = "+" + ((after - before) / 1024L) + " KB";

        if (keep < 0) Debug.Log(keep);              // keeps the loop from being optimised away
    }

    public override void OnShow()
    {
        if (_draw == null) _draw = Q92Draw.Build();
    }

    public override void Tick()
    {
        if (_draw == null) return;
        _drawState.text = _draw.Blocked
            ? LabTheme.Tag(LabTheme.Red) + "the line is red - the ray is blocked</color>"
            : LabTheme.Tag(LabTheme.Green) + "the line is green - clear line of sight</color>";
    }

    public void Teardown()
    {
        if (_draw == null) return;
        UnityEngine.Object.Destroy(_draw.gameObject);
        _draw = null;
    }

    // ---- The table ---------------------------------------------------------
    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Six tools, and the hidden strength of each", 0, 564, W, 216);

        LabUI.Label(card, "h1", "TOOL", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 44, 300, 18);
        LabUI.Label(card, "h2", "WHEN", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, 44, 400, 18);
        LabUI.Label(card, "h3", "THE PART PEOPLE MISS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(768, 44, W - 824, 18);
        LabUI.Hairline(card, 28, 66, W - 56);

        Row(card, 76,  LabTheme.Violet, "Breakpoint", "When you need the whole state at once",
            "A conditional breakpoint - stop only when hp < 0 - beats a hundred log lines.");
        Row(card, 99, LabTheme.Blue, "Debug.Log(msg, this)", "Every day",
            "The second argument makes the console entry clickable straight to the object.");
        Row(card, 122, LabTheme.Green, "Debug.DrawLine / DrawRay", "Raycasts, AI vision, direction",
            "Visible in the Scene view at runtime. A number you cannot picture becomes a line you can.");
        Row(card, 145, LabTheme.Cyan, "Frame Debugger", "Nothing draws, or the wrong thing does",
            "Step through the draws one at a time and see what was drawn when.");
        Row(card, 168, LabTheme.Amber, "Profiler, deep profile", "It is slow",
            "Deep profile shows every function - slowly - but it finds the real source.");
        Row(card, 191, LabTheme.Red, "Debug.Break()", "That exact frame",
            "Pauses the editor there, so the whole scene can be examined in the Inspector.");
    }

    void Row(Transform card, float y, Color c, string tool, string when, string miss)
    {
        LabUI.Box(card, "d", c).At(28, y + 3, 3, 16);
        LabUI.Label(card, "t", tool, 15, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 22);
        LabUI.Label(card, "w", when, 14, LabTheme.Ink,    TextAnchor.UpperLeft).At(348, y, 400, 22);
        LabUI.Label(card, "m", miss, 14, LabTheme.InkMid, TextAnchor.UpperLeft).At(768, y, W - 824, 22);
    }
}
