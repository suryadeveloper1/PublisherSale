using UnityEngine;

/// <summary>Section 3 - where static state hides, and what to do about each kind.</summary>
public class Q60AuditPanel : LabPanel
{
    public override string TabName { get { return "Where statics hide"; } }

    protected override void Build()
    {
        BuildList();
        BuildRule();
    }

    void BuildList()
    {
        var card = LabUI.Card(Root, "L", "Five places static state lives, and only one of them looks static", 0, 0, W, 500);

        LabUI.Label(card, "h1", "WHERE",        LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 400, 18);
        LabUI.Label(card, "h2", "WHAT GOES WRONG", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(448, LabUI.CardTop, 520, 18);
        LabUI.Label(card, "h3", "WHAT TO DO",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(988, LabUI.CardTop, W - 1044, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Red, "static event",
            "Subscriptions from the last session are still attached, so handlers run several times over.",
            "Null it in a SubsystemRegistration reset, and always unsubscribe in OnDisable.");

        Row(card, 186, LabTheme.Amber, "static field or property",
            "Keeps last session's value, so anything counting up starts from wherever it left off.",
            "Assign the default in the same reset method, not in the field initialiser.");

        Row(card, 264, LabTheme.Violet, "A singleton's Instance",
            "Points at an object Unity destroyed - a fake null, so it fails at the first thing that touches it.",
            "Null it in OnDestroy, and in the reset method as well.");

        Row(card, 342, LabTheme.Blue, "static readonly collections",
            "The List or Dictionary object survives, and everything that was in it survives with it.",
            "Clear it in the reset. Note that readonly does not help - the reference is fixed, the contents are not.");

        Row(card, 420, LabTheme.Cyan, "A ScriptableObject's fields",
            "Not static, but the same shape: an asset holds its values between play sessions in the editor.",
            "Copy authored values into runtime state on start, rather than writing back into the asset.");
    }

    void Row(Transform card, float y, Color c, string where, string wrong, string todo)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 58);
        LabUI.Label(card, "w", where, 19, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 400, 28);
        LabUI.Label(card, "g", wrong, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(448, y, 520, 62);
        LabUI.Label(card, "t", todo,  16, LabTheme.InkMid, TextAnchor.UpperLeft).At(988, y, W - 1044, 62);
    }

    void BuildRule()
    {
        var card = LabUI.Card(Root, "R", "The rule underneath all five", 0, 524, W, 256);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "<b>If a piece of state outlives a play session, something has to own resetting it - and that something " +
            "should be the code that owns the state.</b>",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 900, 74);

        LabUI.Label(card, "b",
            "Not the editor, not the operating system, and not the fact that a build happens to start fresh. Those " +
            "are all conveniences that can be taken away - and fast play mode is exactly that happening.\n\n" +
            "Say it that way in an interview and the answer stops being about a checkbox.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 900, 100);

        LabUI.Label(card, "n",
            "<b>And the practical version</b>\n\n" +
            "Every class with static state gets one reset method with [RuntimeInitializeOnLoadMethod]. It is three " +
            "lines, it costs nothing at runtime, and it makes the class correct in the editor, in a build, and in a " +
            "test - which is three answers for the price of one.",
            LabTheme.Body, LabTheme.InkMid).At(968, LabUI.CardTop, W - 1024, 180);
    }
}
