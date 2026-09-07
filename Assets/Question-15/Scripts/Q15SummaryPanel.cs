using UnityEngine;

/// <summary>Section 3 - how to say it, and how to reproduce it in five minutes.</summary>
public class Q15SummaryPanel : LabPanel
{
    public override string TabName { get { return "Say it and test it"; } }

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", 0, 0, W, 330);

        LabUI.Label(card, "t",
            "\"Physics runs in fixed steps, so if an object covers more distance in one step than the collider is " +
            "thick, it is on one side at the end of one step and on the other side at the end of the next. It was " +
            "never overlapping when anybody looked. That is tunnelling, and every engine has it.\n\n" +
            "The quick fix is to set that Rigidbody's Collision Detection to Continuous, which sweeps the shape " +
            "along the path instead of sampling it. But it costs more, so it goes on the fast things only.\n\n" +
            "What I actually prefer for bullets is not to use a Rigidbody at all - move it in Update and raycast " +
            "from the previous position to the new one every frame. It is cheaper than continuous collision and it " +
            "cannot miss, because the ray covers the entire gap.\"",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 1100, 240);

        LabUI.Label(card, "n",
            "<b>The number to quote</b>\n\n" +
            "distance per step  =  speed x fixedDeltaTime\n\n" +
            "At 0.02 s, anything moving faster than 50 times the collider thickness will tunnel. A 0.3-unit wall " +
            "breaks at 15 units per second.\n\n" +
            "It is not bad luck. It is arithmetic.",
            LabTheme.Small, LabTheme.InkMid).At(1180, LabUI.CardTop, 584, 240);

        var t = LabUI.Card(Root, "Try", "Reproduce it in five minutes", 0, 354, W, 426);

        LabUI.Label(t, "b",
            "1.  Make a wall and set its scale Z to 0.05 - properly thin.\n\n" +
            "2.  Make a sphere with a Rigidbody and give it a shove on start:\n" +
            "        rb.AddForce(Vector3.forward * 3000f, ForceMode.Impulse);\n\n" +
            "3.  Press Play. It goes straight through.\n\n" +
            "4.  Now set that Rigidbody's Collision Detection to <b>Continuous</b> and press Play again. Same " +
            "speed, same wall, and this time it stops.\n\n" +
            "Two minutes of setup, and it is the clearest demonstration of a fixed timestep you will ever build. " +
            "Worth doing once so you can describe it from memory.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 320);

        LabUI.Label(t, "warn",
            "<b>Three things people get wrong about the fix</b>\n\n" +
            "<b>Continuous is not free.</b> Setting it on every Rigidbody in the scene is a common " +
            "over-correction and it shows up in the profiler straight away. It belongs on the handful of objects " +
            "that actually move fast.\n\n" +
            "<b>Continuous protects you against static geometry.</b> For two fast dynamic bodies hitting each " +
            "other you need Continuous Dynamic, which costs more again - and is usually a sign the design should " +
            "not be leaning on that collision at all.\n\n" +
            "<b>Dropping Fixed Timestep is the worst option</b> even though it looks like the simplest. It makes " +
            "every physics calculation in the whole game more expensive in order to fix one object.",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 320);
    }
}
