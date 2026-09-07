using UnityEngine;

/// <summary>Section 3 - the two things that catch people, and the answer.</summary>
public class Q88TrapPanel : LabPanel
{
    public override string TabName { get { return "Threads, permissions, answer"; } }

    protected override void Build()
    {
        BuildTraps();
        BuildAnswer();
    }

    void BuildTraps()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "T", "Trap one: the thread", 0, 0, cw, 428);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>On Android, anything touching the UI has to run on the UI thread</b> - which means wrapping it in " +
            "runOnUiThread rather than calling it directly from wherever your C# happened to be.\n\n" +
            "<b>And the answer has to come back to Unity's main thread</b> before you touch a GameObject with it. " +
            "Coming back on the wrong thread does not throw a helpful exception; it crashes quietly, sometimes much " +
            "later, and the stack trace points somewhere unrelated.\n\n" +
            "This is the single most common reason a plugin \"works, but crashes sometimes\" - and it is why the " +
            "callback path deserves as much care as the call itself.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 300);

        var b = LabUI.Card(Root, "P", "Trap two: the permission, and the refusal", cw + 24f, 0, cw, 428);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "Camera, microphone and location are asked for at runtime on Android - " +
            "<b>Permission.RequestUserPermission</b> - and the user can say no.\n\n" +
            "<b>Build the interface for that no.</b>  Most projects build the happy path and then discover that a " +
            "refusal leaves the player on a screen with a button that silently does nothing.\n\n" +
            "They can also say \"never ask again\", which means your only remaining option is explaining how to " +
            "change it in the system settings. That is a screen somebody has to design, and it is always designed " +
            "late.\n\n" +
            "Mentioning the refusal path unprompted is a small thing that reads as having shipped to real users.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 320);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and the design half matters more than the plugin half",
                              0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>First I check whether Unity or a maintained package already does it</b> - for battery, " +
            "SystemInfo.batteryLevel exists, so that half needs no plugin at all.\n\n" +
            "For what genuinely is not there: on Android a Java or AAR plugin in Plugins/Android called through " +
            "AndroidJavaObject, and on iOS an extern \"C\" function in a .mm file under Plugins/iOS, declared with " +
            "DllImport __Internal.\n\n" +
            "<b>But the important part is the design.</b>  I do not scatter platform code through the game - I make " +
            "an interface with Android, iOS and Fake implementations, and the platform is decided in exactly one " +
            "place. That way the whole game still runs in the editor, it is testable, and a new platform is one new " +
            "class. And two details: on Android the UI work goes on the UI thread and the callback has to come back " +
            "to Unity's main thread, and any permission needs a UI for the user saying no.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHAT IS BEING TESTED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Not whether you can write a plugin. Plenty of people can copy one.\n\n" +
            "<b>Whether you can keep it from spreading.</b>  A project with platform checks scattered through it " +
            "cannot be tested in the editor and gets worse with every platform added.\n\n" +
            "One interface, three implementations, one decision - and the fake is the one everyone develops " +
            "against.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
