using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - what a play session without a domain reload leaves behind. The
/// button stands in for pressing Play again, and the panel says so.
/// </summary>
public class Q60ReloadPanel : LabPanel
{
    public override string TabName { get { return "What survives"; } }

    int _sessions;
    int _damageHandled;
    Text _sessionLabel, _listeners, _score, _damage, _verdict;

    protected override void Build()
    {
        BuildDemo();
        BuildTable();
        Refresh();
    }

    void BuildDemo()
    {
        var card = LabUI.Card(Root, "D", "A play session that does not reload the domain", 0, 0, W, 452);
        LabUI.CardNote(card, "the button stands in for pressing Play - the statics are real");

        LabUI.Chip(card, "Enter play again  (no reload)", 28,  LabUI.CardTop, 320, 46, LabTheme.Red, EnterNoReload).AsAction();
        LabUI.Chip(card, "Enter play again  (with reload)", 364, LabUI.CardTop, 330, 46, LabTheme.Green, EnterWithReload).AsAction();
        LabUI.Chip(card, "Raise the score event", 710, LabUI.CardTop, 260, 46, LabTheme.Blue, RaiseIt).AsAction();

        float bw = (W - 56f - 36f) / 4f;
        _sessionLabel = Stat(card, 28 + (bw + 12f) * 0f, bw, "PLAY SESSIONS SO FAR", LabTheme.Ink);
        _listeners    = Stat(card, 28 + (bw + 12f) * 1f, bw, "LISTENERS ON THE STATIC EVENT", LabTheme.Red);
        _score        = Stat(card, 28 + (bw + 12f) * 2f, bw, "static int Score", LabTheme.Amber);
        _damage       = Stat(card, 28 + (bw + 12f) * 3f, bw, "TIMES THE HANDLER RAN", LabTheme.Violet);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 306, W - 56, 130);
    }

    Text Stat(Transform card, float x, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop + 66f, w, 176);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 24, w - 44, 36);
        return LabUI.Label(box.transform, "v", "0", 44, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 68, w - 44, 80);
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "What the setting actually changes", 0, 476, W, 304);

        LabUI.Label(card, "h1", "",                LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 420, 18);
        LabUI.Label(card, "h2", "DOMAIN RELOAD ON  (default)", LabTheme.Caption, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold).At(468, LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h3", "RELOAD OFF  (fast play mode)", LabTheme.Caption, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold).At(968, LabUI.CardTop, W - 1024, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, "Time to enter play mode",  "3 to 20 seconds",            "very nearly instant");
        Row(card, 156, "static fields",            "reset to their defaults",     "keep last session's values");
        Row(card, 204, "static event subscriptions", "cleared",                  "subscribed twice - damage doubles");
        Row(card, 252, "A singleton's Instance",   "starts at null",              "points at a destroyed object");
    }

    void Row(Transform card, float y, string what, string on, string off)
    {
        LabUI.Box(card, "d", LabTheme.Line).At(28, y + 2, 3, 30);
        LabUI.Label(card, "w", what, 18, LabTheme.Ink,    TextAnchor.UpperLeft).At(46,  y, 420, 30);
        LabUI.Label(card, "a", on,   16, LabTheme.Green,  TextAnchor.UpperLeft).At(468, y, 480, 30);
        LabUI.Label(card, "b", off,  16, LabTheme.Red,    TextAnchor.UpperLeft).At(968, y, W - 1024, 30);
    }

    void Handler(int score) { _damageHandled++; }

    void EnterNoReload()
    {
        // No reset - exactly what happens when the domain is not reloaded.
        _sessions++;
        Q60Statics.Subscribe(Handler);
        Refresh();
    }

    void EnterWithReload()
    {
        // What a domain reload does for you, and what ResetStatics does deliberately.
        Q60Statics.ManualReset();
        _damageHandled = 0;
        _sessions++;
        Q60Statics.Subscribe(Handler);
        Refresh();
    }

    void RaiseIt()
    {
        Q60Statics.Raise(Q60Statics.Score + 10);
        Refresh();
    }

    void Refresh()
    {
        _sessionLabel.text = _sessions.ToString();
        _listeners.text = Q60Statics.Listeners.ToString();
        _listeners.color = Q60Statics.Listeners > 1 ? LabTheme.Red : LabTheme.Green;
        _score.text = Q60Statics.Score.ToString();
        _damage.text = _damageHandled.ToString();

        int l = Q60Statics.Listeners;
        _verdict.text = _sessions == 0
            ? "Press <b>Enter play again (no reload)</b> three times, then <b>Raise the score event</b> once, and " +
              "read the last box.\n\nThen do the same with the green button."
          : l > 1
            ? LabTheme.Tag(LabTheme.Red) + "<b>" + l + " listeners on one event.</b></color>  The subscription from " +
              "each previous session is still there, because nothing cleared the static.\n\n" +
              "Raise the event once now: the handler runs " + l + " times. In a real game that is score counted " +
              (l == 2 ? "twice" : l + " times") + ", or damage applied " + l + " times, from a single hit - and " +
              "nothing in the console mentions it.\n\n" +
              "<b>Fast play mode did not create this bug.</b>  The code was already assuming somebody else would " +
              "clean up its statics. Domain reload was doing it, and a build does it by starting fresh - so the " +
              "assumption held right up until it did not."
            : LabTheme.Tag(LabTheme.Green) + "<b>One listener, and a score of " + Q60Statics.Score + ".</b></color>  " +
              "The statics were reset on entry, so this session starts exactly as the first one did.\n\n" +
              "That is what a domain reload buys you - and what RuntimeInitializeOnLoadMethod buys you whether the " +
              "domain reloads or not.";
    }
}
