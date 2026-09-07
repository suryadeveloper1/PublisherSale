using UnityEngine;

/// <summary>Section 3 - saying it in the right order.</summary>
public class Q19InterviewPanel : LabPanel
{
    public override string TabName { get { return "Say it in order"; } }

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", 0, 0, W, 400);

        LabUI.Label(card, "t",
            "\"First I would open the Profiler and check whether the time is really in the simulation or in my own " +
            "collision callbacks - OnTriggerStay runs per pair per step and gets counted under Physics, so it is " +
            "often the actual culprit.\n\n" +
            "Then cheapest first. I clear out the Layer Collision Matrix, because bullets do not need to collide " +
            "with bullets and every tick I remove deletes thousands of pair checks for a minute of work.\n\n" +
            "Then I swap Mesh Colliders for boxes and capsules, since primitives are several times cheaper.\n\n" +
            "Then I check that nothing static has a Rigidbody, and - the one people miss - that nothing that moves " +
            "is missing one, because a moving collider with no Rigidbody rebuilds the static tree every step.\n\n" +
            "Then Fixed Timestep, because somebody has usually lowered it at some point and never put it back.\n\n" +
            "And last I check the bodies are actually falling asleep, rather than being nudged awake every frame.\"",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 1100, 310);

        LabUI.Label(card, "n",
            "<b>What the question is really testing</b>\n\n" +
            "Not whether you know five facts about physics. Whether you know which order to try them in.\n\n" +
            "A candidate who starts with \"I would rewrite the collision code\" has given a worse answer than one " +
            "who starts with \"I would open a settings screen and untick four boxes\" - even if both lists contain " +
            "the same items.\n\n" +
            "<b>Cheapest effort first, and measure before you touch anything.</b>",
            LabTheme.Small, LabTheme.InkMid).At(1180, LabUI.CardTop, 584, 310);

        var s = LabUI.Card(Root, "S", "Where the time actually goes", 0, 424, W, 356);

        Row(s, 68,  LabTheme.Blue,   "Physics.Processing",
            "The simulation itself - solving contacts and integrating bodies. If this is the large one, the fixes on the first tab are what you want.");
        Row(s, 132, LabTheme.Amber,  "Physics.UpdateBodies",
            "Moving transforms in and out of the engine. Large numbers here usually mean too many bodies awake, or too many being moved by script every step.");
        Row(s, 196, LabTheme.Red,    "Your own callbacks",
            "OnTriggerStay and OnCollisionStay run per overlapping pair per step. A GetComponent in there is 50 lookups a second per pair, and it is reported under Physics.");
        Row(s, 260, LabTheme.Green,  "Nothing much at all",
            "Also a real answer. Sometimes physics is fine and the frame is being eaten somewhere else entirely - which is exactly why you measure first.");
    }

    void Row(Transform card, float y, Color c, string title, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 26);
        LabUI.Label(card, "t", title, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 420, 26);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(490, y, W - 520, 50);
    }
}
