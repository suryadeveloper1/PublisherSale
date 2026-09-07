using UnityEngine;

/// <summary>Section 3 - the build stamp, generated live, and the answer.</summary>
public class Q87ReportPanel : LabPanel
{
    public override string TabName { get { return "The build stamp, and the answer"; } }

    protected override void Build()
    {
        BuildStamp();
        BuildAnswer();
    }

    void BuildStamp()
    {
        var card = LabUI.Card(Root, "S", "Put this on screen in every QA build", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);
        LabUI.CardNote(card, "generated from this session");

        var box = LabUI.Round(card, "B", LabTheme.Bg, LabUI.CardRadius).At(28, LabUI.CardTop, 700, 250);
        LabUI.Label(box.transform, "k", "WHAT A BUILD STAMP CONTAINS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 652, 18);

        string guid = Application.buildGUID;
        LabUI.Label(box.transform, "v",
            "version    " + Application.version + "\n" +
            "unity      " + Application.unityVersion + "\n" +
            "build      " + (string.IsNullOrEmpty(guid) ? "(editor - no build GUID)" : guid.Substring(0, 12)) + "\n" +
            "platform   " + Application.platform + "\n" +
            "device     " + Trim(SystemInfo.deviceModel, 44) + "\n" +
            "os         " + Trim(SystemInfo.operatingSystem, 44) + "\n" +
            "gpu        " + Trim(SystemInfo.graphicsDeviceName, 44) + "\n" +
            "memory     " + SystemInfo.systemMemorySize + " MB",
            16, LabTheme.Ink, TextAnchor.UpperLeft).At(24, 56, 652, 180);

        LabUI.Label(card, "b",
            "<b>Every one of those lines is read from Unity, right now</b> - which is the point: it costs one small " +
            "script and it turns a vague report into a specific one.\n\n" +
            "Put it in a corner of the screen in every development build, and ask QA to include it in a screenshot. " +
            "Half the back-and-forth on a crash report is establishing which build and which device, and this " +
            "removes all of it.\n\n" +
            "<b>And hook Application.logMessageReceived</b> to show errors on screen in a QA build. A tester who can " +
            "see the exception writes a far better report than one who only saw the game stop.",
            LabTheme.Body, LabTheme.InkMid).At(760, LabUI.CardTop, W - 816, 250);

        LabUI.Label(card, "f",
            "In the editor there is no build GUID, so that line says so rather than showing something misleading.",
            LabTheme.Small, LabTheme.InkDim).At(28, 350, 700, 40);
    }

    static string Trim(string s, int n)
    {
        if (string.IsNullOrEmpty(s)) return "-";
        return s.Length <= n ? s : s.Substring(0, n - 1) + "...";
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and this question is entirely about process", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>First I would get data rather than guess</b> - the logcat output from the tester's device, or the " +
            "Xcode crash report on iOS, and I would give them a Development Build so the stack trace is complete.\n\n" +
            "Then I would read the clue. <b>\"After fifteen minutes\" almost always means something is " +
            "accumulating</b> rather than a particular action being wrong - so I would attach the Profiler to the " +
            "device and watch the memory line for fifteen minutes. Most cases like this turn out to be a leak: a " +
            "static list that is never emptied, or event subscribers piling up on every scene load.\n\n" +
            "If I still could not reproduce it, I would add a crash reporter and look for patterns across players - " +
            "device model, OS version, how long they played. And <b>I keep the symbols for every release build</b>, " +
            "because otherwise a live crash report is just addresses.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY IT IS ASKED THIS WAY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "There is no correct technical answer, because there is not enough information to have one.\n\n" +
            "<b>The question is whether you reach for data or for a theory.</b>  Candidates who start guessing - " +
            "\"maybe it is the garbage collector\" - have told the interviewer how they will behave on the day " +
            "something is actually broken.\n\n" +
            "Start with \"I would get the log\", and the rest of the answer is much easier to give.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
