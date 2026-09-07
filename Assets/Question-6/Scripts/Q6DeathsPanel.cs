using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - three ways a coroutine stops without telling you.
///
/// Three real runners on three real GameObjects. Each bar is a live coroutine,
/// and each button does the thing that kills or stalls it.
/// </summary>
public class Q6DeathsPanel : LabPanel
{
    public override string TabName { get { return "Three silent deaths"; } }

    class Demo
    {
        public GameObject Host;
        public Q6Runner Runner;
        public Image Fill;
        public Text Status;
        public bool Killed;
    }

    readonly Demo[] _d = new Demo[3];

    protected override void Build()
    {
        float cw = (W - 48f) / 3f;   // 581.33

        _d[0] = Card(0, cw, LabTheme.Amber, "1.  The object gets disabled",
                     "SetActive(false) stops every coroutine on that object - and turning it back on does not restart them.",
                     "SetActive(false)", "Re-enable the object");

        _d[1] = Card(1, cw, LabTheme.Red, "2.  The object gets destroyed",
                     "A coroutine belongs to the MonoBehaviour, not to the scene. The object goes, the coroutine goes with it.",
                     "Destroy(host)", "Rebuild the object");

        _d[2] = Card(2, cw, LabTheme.Violet, "3.  timeScale hits zero",
                     "WaitForSeconds counts game time. Pause the game and it never finishes - it is not dead, it is stuck.",
                     "Time.timeScale = 0", "Time.timeScale = 1");

        BuildFix();
        RestartAll();
    }

    Demo Card(int i, float cw, Color c, string title, string body, string killLabel, string undoLabel)
    {
        float x = i * (cw + 24f);
        var card = LabUI.Card(Root, "D" + i, title, x, 0, cw, 470);

        LabUI.Label(card, "b", body, LabTheme.Small, LabTheme.InkMid)
            .At(28, LabUI.CardTop, cw - 56, 90);

        LabUI.Round(card, "track", LabTheme.Surface2, 10).At(28, 178, cw - 56, 34);
        var fill = LabUI.Round(card, "fill", c, 10).At(28, 178, 0, 34);

        var status = LabUI.Label(card, "s", "", 17, LabTheme.InkMid).At(28, 224, cw - 56, 50);

        int idx = i;
        LabUI.Chip(card, killLabel, 28, 288, cw - 56, 44, LabTheme.Red,  () => Kill(idx), 16).AsAction();
        LabUI.Chip(card, undoLabel, 28, 342, cw - 56, 44, LabTheme.Ink,  () => Undo(idx), 16).AsAction();
        LabUI.Chip(card, "Restart the bar", 28, 396, cw - 56, 44, LabTheme.Green, () => Restart(idx), 16).AsAction();

        var host = new GameObject("Runner " + (i + 1));
        host.transform.SetParent(Root, false);

        return new Demo { Host = host, Runner = host.AddComponent<Q6Runner>(), Fill = fill, Status = status };
    }

    void BuildFix()
    {
        var card = LabUI.Card(Root, "Fix", "The pattern that avoids all three", 0, 494, W, 286);

        LabUI.Label(card, "code1",
            "<color=#FB7185>// WRONG - this can never finish</color>\n" +
            "void Die()\n" +
            "{\n" +
            "    gameObject.SetActive(false);\n" +
            "    StartCoroutine(Respawn());   <color=#97A6BE>// object is off!</color>\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(LabUI.CardPad, LabUI.CardTop, 560, 160);

        LabUI.Label(card, "code2",
            "<color=#4ADE80>// RIGHT - a manager that is always active runs it</color>\n" +
            "void Die()\n" +
            "{\n" +
            "    gameObject.SetActive(false);\n" +
            "    Spawner.Instance.RespawnAfter(this, 3f);\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(620, LabUI.CardTop, 620, 160);

        LabUI.Label(card, "note",
            "<b>The rule:</b> if the work has to outlive the object, do not run it on that object.\n\n" +
            "And if it has to survive a pause - a pause-menu fade, for instance - run it on something that is never " +
            "disabled and use <b>WaitForSecondsRealtime</b> inside it.\n\n" +
            "<b>Stopping one on purpose:</b> keep the handle. StopCoroutine(\"Blink\") matches by string and does " +
            "nothing at all if you typo it.",
            LabTheme.Small, LabTheme.InkMid).At(1300, LabUI.CardTop, 464, 190);
    }

    // =========================================================================
    void Restart(int i)
    {
        var d = _d[i];
        d.Killed = false;

        if (d.Host == null)
        {
            d.Host = new GameObject("Runner " + (i + 1));
            d.Host.transform.SetParent(Root, false);
            d.Runner = d.Host.AddComponent<Q6Runner>();
        }

        d.Host.SetActive(true);
        if (i == 2) Time.timeScale = 1f;

        if (i == 2) d.Runner.BeginWait(6f, false);   // WaitForSeconds - game time
        else        d.Runner.BeginPerFrame(6f);      // yield return null
    }

    void RestartAll() { for (int i = 0; i < 3; i++) Restart(i); }

    void Kill(int i)
    {
        var d = _d[i];
        d.Killed = true;
        switch (i)
        {
            case 0: if (d.Host != null) d.Host.SetActive(false); break;
            case 1: if (d.Host != null) Object.Destroy(d.Host);  break;
            case 2: Time.timeScale = 0f;                          break;
        }
    }

    void Undo(int i)
    {
        switch (i)
        {
            case 0: if (_d[0].Host != null) _d[0].Host.SetActive(true); break;
            case 1: Restart(1); break;
            case 2: Time.timeScale = 1f; _d[2].Killed = false; break;
        }
    }

    public override void OnShow()
    {
        RestartAll();
    }

    public override void Tick()
    {
        for (int i = 0; i < 3; i++)
        {
            var d = _d[i];
            bool gone = d.Host == null;
            float p = gone ? LastProgress(i) : d.Runner.Progress;
            if (!gone) _last[i] = p;

            float cw = (W - 48f) / 3f;
            ((RectTransform)d.Fill.transform).sizeDelta = new Vector2((cw - 56f) * p, 34f);

            d.Status.text = Describe(i, gone, p);
        }
    }

    readonly float[] _last = new float[3];
    float LastProgress(int i) { return _last[i]; }

    string Describe(int i, bool gone, float p)
    {
        string pct = Mathf.RoundToInt(p * 100f) + "%";

        if (gone)
            return LabTheme.Tag(LabTheme.Red) + "Object destroyed.</color>  The coroutine went with it, frozen at " +
                   pct + ". Rebuilding starts a brand new one.";

        var d = _d[i];
        if (p >= 1f)
            return LabTheme.Tag(LabTheme.Green) + "Finished.</color>  Press restart and try killing it halfway.";

        if (i == 0 && !d.Host.activeSelf)
            return LabTheme.Tag(LabTheme.Red) + "Stopped at " + pct + ".</color>  Re-enable the object - the bar " +
                   "stays exactly where it is. It is gone, not paused.";

        if (i == 2 && Time.timeScale == 0f)
            return LabTheme.Tag(LabTheme.Violet) + "Stuck at " + pct + ".</color>  WaitForSeconds is counting game " +
                   "time, and game time has stopped. Set timeScale back to 1 and it carries on.";

        return "Running - " + pct;
    }
}
