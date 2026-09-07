using UnityEngine;

/// <summary>Section 3 - the Unity-specific rule, and the answer.</summary>
public class Q93RunItPanel : LabPanel
{
    public override string TabName { get { return "Did you run it?"; } }

    protected override void Build()
    {
        BuildRunIt();
        BuildAnswer();
    }

    void BuildRunIt()
    {
        var card = LabUI.Card(Root, "R", "Half the work in a Unity project is not in the diff", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "It is in the Inspector - and a diff of a scene or a prefab is YAML that nobody reads.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 44);

        LabUI.Label(card, "b",
            "So a good review of a Unity pull request always contains one question that a review of ordinary code " +
            "does not: <b>\"have you run this?\"</b>  And better, the reviewer runs it.\n\n" +
            "<b>Two ways to make that happen without asking every time:</b>\n\n" +
            "The reviewer checks the branch out and presses Play once. Two minutes, and it catches things that " +
            "reading will never find - a reference left unassigned, a prefab that lost an override, a value typed " +
            "into the wrong field.\n\n" +
            "Or make it a rule that every PR carries a short video or GIF. That costs the author a minute and saves " +
            "the reviewer the checkout - and it also makes the author watch their own change, which catches a " +
            "surprising amount on its own.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 56f, 1020, 260);

        var box = LabUI.Round(card, "Y", LabTheme.Amber.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND THE YAML DIFF ITSELF", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Do not try to read it line by line - it is not written for people.\n\n" +
            "<b>Ask the author what changed in the scene instead</b>, and compare that answer against the size of " +
            "the diff. A one-line description against four hundred changed lines is worth a second look.\n\n" +
            "That is usually where an accidental change hides: a camera nudged, a light's intensity, a transform " +
            "moved while looking at something else.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer, in two halves - what to look at, and how to say it",
                              0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>First I check that the pull request does what its title says, and nothing more</b> - in Unity " +
            "especially the scene and prefab diffs, because they are YAML and accidental changes hide in them.\n\n" +
            "Then I look inside Update: GetComponent, Find, allocations, string building - code that runs every " +
            "frame does the most damage. Then event pairing, magic numbers that should be SerializeFields, and " +
            "names.\n\n" +
            "<b>When I write the feedback I always give the reason rather than just the instruction</b>, and I mark " +
            "what is blocking separately from what is optional, because that is what confuses a junior most. And I " +
            "keep one Unity-specific rule: <b>every PR gets run</b> - either the reviewer checks it out, or the " +
            "author attaches a short video - because half the work here is in the Inspector, where a diff cannot " +
            "see it.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Blue).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THIS IS ASKED BEFORE A PROMOTION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Reviewing is where a senior spends a lot of their week, and it is the part that scales - your code " +
            "helps one project, your reviews change how five people write.\n\n" +
            "<b>Which is why the second half of the answer matters as much as the first.</b>  Finding the problem " +
            "is the easy part; getting it fixed without making somebody defensive is the job.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
