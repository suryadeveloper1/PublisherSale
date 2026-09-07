using UnityEngine;

/// <summary>Section 3 - how to attempt the question, and the answer.</summary>
public class Q95SayPanel : LabPanel
{
    public override string TabName { get { return "How to attempt it"; } }

    protected override void Build()
    {
        BuildHow();
        BuildAnswer();
    }

    void BuildHow()
    {
        var card = LabUI.Card(Root, "H", "This is the most honest question in the set", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Memorising does not work here. Either you have read a lot of real code, or you have not.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 44);

        LabUI.Label(card, "b",
            "<b>Two ways to fail it, and both are common.</b>\n\n" +
            "Reading it silently and saying it looks reasonable - which tells the interviewer you cannot see any of " +
            "it. And reeling off every fault as a flat list, at speed, which tells them you cannot tell a crash from " +
            "a naming preference.\n\n" +
            "<b>What works: read it out loud, and sort as you go.</b>  \"This one will throw next frame. This one is " +
            "fine but it is in Update, so it is sixty times a second. This last one is just a preference.\"\n\n" +
            "That commentary is the answer. The list is only the evidence for it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 56f, 1020, 250);

        var box = LabUI.Round(card, "S", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND IF YOU RUN OUT OF THINGS TO SAY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Ask about the code rather than stopping.\n\n" +
            "\"How many enemies are alive at once?\"  \"Is this on mobile?\"  \"Does anything else subscribe to that " +
            "event?\"\n\n" +
            "<b>Those questions are part of the answer.</b>  A reviewer who asks them is doing the job properly, " +
            "and it is far better than filling the silence with something you are not sure about.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer, and it is delivered in three passes", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>I would split this into three.</b>  First the things that will break the game: the object is " +
            "destroyed but left in the list, so next frame it throws MissingReferenceException; the event is " +
            "invoked without a null check; and it subscribes in Start and never unsubscribes, which is a leak.\n\n" +
            "Then performance - and all of it is in Update, so it is sixty times a second: GameObject.Find, " +
            "GetComponent inside the loop, Vector3.Distance where sqrMagnitude would do, touching .material which " +
            "copies it per enemy and breaks batching, and a Debug.Log that allocates a string and boxes a Vector3.\n\n" +
            "Then the small one: CompareTag rather than reading .tag. <b>And above all of it, two design points</b> - " +
            "this class both spawns and decides attacks, and the distance check could be a trigger collider and " +
            "cost nothing at all.\"",
            18, LabTheme.Green).At(28, LabUI.CardTop, 1100, 260);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHAT IS BEING MEASURED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Not the count. Somebody who finds six faults and sorts them by severity does better than somebody who " +
            "finds nine and lists them flat.\n\n" +
            "<b>Because the job is not spotting faults - it is deciding what to do about them on a Thursday " +
            "afternoon with a release on Friday.</b>\n\n" +
            "Which is the same skill the triage question was asking about, from the other end.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
