using UnityEngine;

/// <summary>Section 2 - the fix, and the reframing that makes this a good answer.</summary>
public class Q60FixPanel : LabPanel
{
    public override string TabName { get { return "Reset them yourself"; } }

    protected override void Build()
    {
        BuildFix();
        BuildLesson();
    }

    void BuildFix()
    {
        var card = LabUI.Card(Root, "F", "One attribute, and the statics look after themselves", 0, 0, W, 396);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public static event Action<int> OnScoreChanged;\n" +
            "public static int Score;\n" +
            "\n" +
            "[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]\n" +
            "static void ResetStatics()\n" +
            "{\n" +
            "    OnScoreChanged = null;\n" +
            "    Score = 0;\n" +
            "}",
            18, LabTheme.InkMid).At(28, LabUI.CardTop, 860, 190);

        LabUI.Label(card, "n",
            "<b>SubsystemRegistration</b> runs before anything else, on every entry into play mode - whether or not " +
            "the domain was reloaded, and in a build as well. So the state is now guaranteed rather than assumed.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 202f, 860, 90);

        LabUI.Label(card, "b",
            "<b>And the other half of the fix costs nothing</b>\n\n" +
            "Subscribe in <b>OnEnable</b> and unsubscribe in <b>OnDisable</b> - the same matched pair as question " +
            "one, in yet another place.\n\n" +
            "A static event that is only ever added to will keep every subscriber alive for the whole session, " +
            "which is both a leak and a source of doubled behaviour. Getting the pair right removes the problem " +
            "for the same reasons it always does.",
            LabTheme.Body, LabTheme.InkMid).At(920, LabUI.CardTop, W - 976, 290);

        LabUI.Label(card, "f",
            "Turn the two options on one at a time: Scene Reload first, test, then Domain Reload. Turning both off " +
            "together and then spending the day hunting is how this setting gets a bad reputation.",
            LabTheme.Small, LabTheme.InkDim).At(28, 306, 860, 60);
    }

    void BuildLesson()
    {
        var card = LabUI.Card(Root, "L", "And the reframing that makes this a good answer", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Fast play mode did not create the bug. It revealed one that was already there.",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 900, 40);

        LabUI.Label(card, "b",
            "The code was relying on something outside itself to clear its state. In a build that happens to work, " +
            "because the app starts fresh every time - so the assumption is never tested.\n\n" +
            "But the same fault is there with domain reload on, and it shows up the moment a scene is loaded " +
            "additively twice: subscribe in OnEnable, never unsubscribe, and the second load doubles every handler.\n\n" +
            "<b>So treat fast play mode as a free test.</b>  If turning it on breaks the game, the game had a " +
            "state-ownership problem and now you know where.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 48f, 900, 210);

        var box = LabUI.Round(card, "T", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(968, LabUI.CardTop, W - 996, 250);
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, W - 996, 3);
        LabUI.Label(box.transform, "k", "FIVE MINUTES, TO SEE IT YOURSELF", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 1044, 18);
        LabUI.Label(box.transform, "b",
            "Put <b>public static int counter;</b> in a script and <b>counter++; Debug.Log(counter);</b> in Start.\n\n" +
            "Press Play twice. Both times it says 1.\n\n" +
            "Now Project Settings, Editor, Enter Play Mode Options, and turn off Reload Domain. Press Play twice " +
            "again: 1, then 2.\n\n" +
            "That is the entire question, in one field and two runs.",
            LabTheme.Small, LabTheme.InkMid).At(24, 50, W - 1044, 190);
    }
}
