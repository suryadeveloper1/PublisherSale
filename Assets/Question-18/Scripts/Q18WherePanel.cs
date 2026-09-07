using UnityEngine;

/// <summary>Section 3 - where each mode belongs, and the follow-up question.</summary>
public class Q18WherePanel : LabPanel
{
    public override string TabName { get { return "Where to call it"; } }

    protected override void Build()
    {
        BuildFollowUp();
        BuildTable();
        BuildInterview();
    }

    void BuildFollowUp()
    {
        var card = LabUI.Card(Root, "F", "The follow-up you will get", 0, 0, W, 330);

        LabUI.Label(card, "q",
            "\"I wrote AddForce in Update and the object moves at a different speed on a different PC. Why?\"",
            24, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, W - 56, 40);

        LabUI.Label(card, "a",
            "<b>Force</b> and <b>Acceleration</b> are tied to time - they are meant to be applied on every physics " +
            "step. Call one from Update and it lands as many times per second as the frame rate allows, so a " +
            "144 FPS machine pushes nearly three times harder than a 50 FPS one. Both of them belong in " +
            "<b>FixedUpdate</b>.\n\n" +
            "<b>Impulse</b> and <b>VelocityChange</b> are one-shot. Applying one once, in response to an input, is " +
            "exactly right - and reading the input in Update and doing it on the next FixedUpdate is the safe " +
            "shape, which is Question 2 all over again.",
            LabTheme.Body, LabTheme.InkMid).At(28, 130, 900, 180);

        LabUI.Label(card, "c",
            "bool jumpQueued;\n\n" +
            "void Update()\n" +
            "{\n" +
            "    if (Input.GetKeyDown(KeyCode.Space)) jumpQueued = true;   <color=#97A6BE>// read here</color>\n" +
            "}\n\n" +
            "void FixedUpdate()\n" +
            "{\n" +
            "    if (jumpQueued) { rb.AddForce(Vector3.up * jump, ForceMode.Impulse); jumpQueued = false; }\n" +
            "    rb.AddForce(transform.forward * thrust);                  <color=#4ADE80>// Force belongs here</color>\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(960, 130, 804, 180);
    }

    void BuildTable()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "T", "The four, in one place", 0, 354, cw, 426);

        Item(card, cw, 68,  LabTheme.Blue,   "Force",
             "Mass counts, applied continuously. Engines, thrusters, wind. FixedUpdate, every step.");
        Item(card, cw, 152, LabTheme.Amber,  "Impulse",
             "Mass counts, one shot. Jumps, explosions, the kick of being shot. Once, when it happens.");
        Item(card, cw, 236, LabTheme.Violet, "Acceleration",
             "Mass ignored, applied continuously. Custom gravity, conveyor belts. FixedUpdate, every step.");
        Item(card, cw, 320, LabTheme.Green,  "VelocityChange",
             "Mass ignored, one shot. Dashes, bounce pads, anything that must feel identical every time.");
    }

    void Item(Transform card, float cw, float y, Color c, string title, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 22);
        LabUI.Label(card, "t", title, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, cw - 74, 26);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid).At(46, y + 28, cw - 74, 50);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", cw + 24f, 354, cw, 426);

        LabUI.Label(card, "t",
            "\"The four modes come down to two questions: does mass count, and is this one hit or a continuous " +
            "push.\n\n" +
            "<b>Force</b> counts mass and applies every step. <b>Impulse</b> counts mass but is a single hit. " +
            "<b>Acceleration</b> ignores mass and applies every step, like gravity. <b>VelocityChange</b> ignores " +
            "mass and is a single hit.\n\n" +
            "That is why the same number behaves so differently - Force divided by a 50 kg mass is almost nothing, " +
            "while VelocityChange gives the same result whatever it weighs. Jumps use Impulse or VelocityChange for " +
            "exactly that reason: the jump height should not change when someone retunes the player's mass.\n\n" +
            "And Force and Acceleration go in FixedUpdate, because they are time-based - calling them from Update " +
            "makes the result depend on frame rate.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 300);

        LabUI.Hairline(card, 28, 380, cw - 56);
        LabUI.Label(card, "an",
            "<b>The everyday version:</b>  Force is pushing a car by hand - a heavy car moves less. Impulse is one " +
            "hard kick - still depends on weight. Acceleration is gravity - a feather and a stone fall the same. " +
            "VelocityChange is writing a number on the speedometer - bicycle or truck, it now reads 10.",
            LabTheme.Small, LabTheme.InkMid).At(28, 394, cw - 56, 60);
    }
}
