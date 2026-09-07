using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the yield forms worth remembering, and the game-time trap.
/// </summary>
public class Q6YieldPanel : LabPanel
{
    public override string TabName { get { return "yield reference"; } }

    Q6Runner _game, _real;
    Image _gameFill, _realFill;
    Text  _gameStat, _realStat;
    LabChip _pauseChip;

    protected override void Build()
    {
        BuildTable();
        BuildClocks();
        BuildNotes();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "Table", "The yield forms you will actually use", 0, 0, W, 340);

        LabUI.Label(card, "h1", "WHAT YOU WRITE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 520, 20);
        LabUI.Label(card, "h2", "WHAT IT MEANS",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(600, LabUI.CardTop, 1164, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 100, LabTheme.Blue,   "yield return null",
            "Carry on next frame. This is the one you will write most often.");
        Row(card, 140, LabTheme.Amber,  "yield return new WaitForSeconds(2f)",
            "Wait 2 seconds of GAME time. At timeScale 0 this never finishes.");
        Row(card, 180, LabTheme.Green,  "yield return new WaitForSecondsRealtime(2f)",
            "Wait 2 seconds by the wall clock. This is the one for pause menus.");
        Row(card, 220, LabTheme.Violet, "yield return new WaitForFixedUpdate()",
            "Carry on at the next physics step.");
        Row(card, 260, LabTheme.Cyan,   "yield return StartCoroutine(Other())",
            "Wait until Other() has finished. This is how you chain a sequence.");
        Row(card, 300, LabTheme.Red,    "yield break",
            "Stop here. The coroutine is over.");
    }

    void Row(Transform card, float y, Color c, string write, string means)
    {
        LabUI.Box(card, "dot", c).At(28, y + 4, 4, 22);
        LabUI.Label(card, "w", write, 17, c,              TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 540, 26);
        LabUI.Label(card, "m", means, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(600, y, 1164, 26);
    }

    // =========================================================================
    void BuildClocks()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Clocks", "Game time or wall clock", 0, 364, cw, 416);
        LabUI.CardNote(card, "both bars are 6 seconds");

        _gameFill = Bar(card, cw, 90,  LabTheme.Amber, "WaitForSeconds", out _gameStat);
        _realFill = Bar(card, cw, 216, LabTheme.Green, "WaitForSecondsRealtime", out _realStat);

        _pauseChip = LabUI.Chip(card, "", 28, 336, cw - 56, 44, LabTheme.Violet, TogglePause, 16);

        var host = new GameObject("Clock Runners");
        host.transform.SetParent(Root, false);
        _game = host.AddComponent<Q6Runner>();
        _real = host.AddComponent<Q6Runner>();
    }

    Image Bar(Transform card, float cw, float y, Color c, string title, out Text stat)
    {
        LabUI.Label(card, "t", title, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, cw - 56, 24);
        LabUI.Round(card, "track", LabTheme.Surface2, 10).At(28, y + 30, cw - 56, 32);
        var fill = LabUI.Round(card, "fill", c, 10).At(28, y + 30, 0, 32);
        stat = LabUI.Label(card, "s", "", LabTheme.Small, LabTheme.InkMid).At(28, y + 70, cw - 56, 26);
        return fill;
    }

    void BuildNotes()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Notes", "Two things worth remembering", cw + 24f, 364, cw, 416);

        LabUI.Label(card, "gc",
            "<color=#FFB454><b>Do not build a new wait every loop.</b></color>\n" +
            "new WaitForSeconds(1f) allocates an object each time round. In a loop that is pure garbage for the " +
            "collector to clean up. Build it once and yield the same one - reusing it is completely safe.",
            LabTheme.Small, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 110);

        LabUI.Label(card, "code",
            "readonly WaitForSeconds wait = new WaitForSeconds(1f);\n\n" +
            "IEnumerator Blink()\n" +
            "{\n" +
            "    while (true)\n" +
            "    {\n" +
            "        Toggle();\n" +
            "        yield return wait;   <color=#4ADE80>// same object, every time</color>\n" +
            "    }\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(28, 186, cw - 56, 150);

        LabUI.Label(card, "iv",
            "<b>In an interview:</b>  \"A coroutine is not a thread - it is an IEnumerator that Unity steps forward " +
            "once per frame, all on the main thread. So heavy work inside one still drops the frame; for that you " +
            "want the Job System or async. Three things kill one quietly: disabling the object, destroying it, and " +
            "timeScale zero stalling WaitForSeconds - I use WaitForSecondsRealtime for anything that runs during a " +
            "pause, and I run respawn timers on a manager rather than on the object that just died.\"",
            LabTheme.Small, LabTheme.InkMid).At(28, 300, cw - 56, 100);
    }

    // =========================================================================
    void TogglePause()
    {
        Time.timeScale = Time.timeScale == 0f ? 1f : 0f;
        SetPauseText();
    }

    void SetPauseText()
    {
        _pauseChip.SetText(Time.timeScale == 0f ? "timeScale = 0   (paused)   -   press to resume"
                                                : "Pause the game   (Time.timeScale = 0)");
        _pauseChip.AsAction();
    }

    void Restart()
    {
        Time.timeScale = 1f;
        SetPauseText();
        _game.BeginWait(6f, false);
        _real.BeginWait(6f, true);
    }

    public override void OnShow() { Restart(); }

    public override void Tick()
    {
        float cw = (W - 24f) / 2f;
        float trackW = cw - 56f;

        ((RectTransform)_gameFill.transform).sizeDelta = new Vector2(trackW * _game.Progress, 32f);
        ((RectTransform)_realFill.transform).sizeDelta = new Vector2(trackW * _real.Progress, 32f);

        bool paused = Time.timeScale == 0f;

        _gameStat.text = _game.Progress >= 1f
            ? LabTheme.Tag(LabTheme.Green) + "done</color>"
            : paused ? LabTheme.Tag(LabTheme.Red) + "frozen - game time is not moving</color>"
                     : Mathf.RoundToInt(_game.Progress * 100f) + "%";

        _realStat.text = _real.Progress >= 1f
            ? LabTheme.Tag(LabTheme.Green) + "done</color>"
            : paused ? LabTheme.Tag(LabTheme.Green) + "still going - it does not care about timeScale</color>"
                     : Mathf.RoundToInt(_real.Progress * 100f) + "%";

        if (_game.Progress >= 1f && _real.Progress >= 1f) Restart();
    }
}
