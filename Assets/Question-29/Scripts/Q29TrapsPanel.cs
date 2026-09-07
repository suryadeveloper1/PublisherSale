using UnityEngine;

/// <summary>Section 3 - the two traps, and the tool for state entry and exit.</summary>
public class Q29TrapsPanel : LabPanel
{
    public override string TabName { get { return "Two traps, and one more tool"; } }

    protected override void Build()
    {
        BuildTraps();
        BuildSMB();
    }

    void BuildTraps()
    {
        var card = LabUI.Card(Root, "T", "Two traps, and both of them fail quietly", 0, 0, W, 336);

        float cw = (W - 56f - 24f) / 2f;

        Trap(card, 28, cw, LabTheme.Red, "Renaming the method",
             "The event stores a string. Rename OnHitFrame to OnSwordContact and the link is gone - the clip is still " +
             "looking for the old name.",
             "You get a console warning, once, buried among everything else that scrolls past on entering Play mode. " +
             "The symptom is that the attack does no damage, and nothing in the code looks wrong.",
             "So treat these method names as an interface. If you must rename one, search the clips - or better, " +
             "keep a single OnAnimationEvent(string id) entry point and switch inside it.");

        Trap(card, 28 + cw + 24f, cw, LabTheme.Amber, "The method is in the wrong place",
             "Unity only looks at components on the same GameObject as the Animator. Not on a parent, not on a child.",
             "This bites constantly, because the Animator usually sits on the visual child - the mesh with the " +
             "rig - while your gameplay scripts live on the root object.",
             "Either put a small relay component next to the Animator that forwards the call upwards, or move the " +
             "method. And the method must be public.");
    }

    void Trap(Transform card, float x, float cw, Color c, string name, string what, string why, string fix)
    {
        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 238);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink).At(24, 56, cw - 48, 48);
        LabUI.Label(box.transform, "y", why, LabTheme.Small, LabTheme.InkMid).At(24, 108, cw - 48, 66);
        LabUI.Hairline(box.transform, 24, 180, cw - 48);
        LabUI.Label(box.transform, "f", fix, LabTheme.Caption, LabTheme.InkDim).At(24, 190, cw - 48, 42);
    }

    void BuildSMB()
    {
        var card = LabUI.Card(Root, "S", "For entering and leaving a state, there is a better tool", 0, 360, W, 420);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "n", "StateMachineBehaviour", 26, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 460, 34);
        LabUI.Label(card, "b",
            "A script you attach to a <b>state</b> rather than to a GameObject. It gives you OnStateEnter, " +
            "OnStateUpdate and OnStateExit for that state specifically.\n\n" +
            "Which makes it the clean answer to a whole class of problems that people usually solve with flags:\n\n" +
            "<b>\"disable input while stunned\"</b>\n" +
            "<b>\"cannot be interrupted during this attack\"</b>\n" +
            "<b>\"start the footstep loop while running\"</b>\n\n" +
            "The condition lives on the state it belongs to, so it cannot get out of step with the state machine.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 42f, 460, 280);

        LabUI.Label(card, "code",
            "public class StunState : StateMachineBehaviour\n" +
            "{\n" +
            "    public override void OnStateEnter(Animator a, AnimatorStateInfo s, int layer)\n" +
            "    {\n" +
            "        a.GetComponent<PlayerInput>().enabled = false;\n" +
            "    }\n" +
            "\n" +
            "    public override void OnStateExit(Animator a, AnimatorStateInfo s, int layer)\n" +
            "    {\n" +
            "        a.GetComponent<PlayerInput>().enabled = true;\n" +
            "    }\n" +
            "}",
            16, LabTheme.InkMid).At(520, LabUI.CardTop, 780, 240);

        LabUI.Label(card, "when",
            "<b>Which of the two to reach for</b>\n\n" +
            "An <b>Animation Event</b> is for a moment inside a clip. The blade lands. The foot touches the ground. " +
            "The bullet leaves the barrel.\n\n" +
            "A <b>StateMachineBehaviour</b> is for a span of time. While stunned. While attacking. From the moment " +
            "this state begins until it ends.\n\n" +
            "Moments and spans. Nearly every animation-timing problem is one or the other, and saying which is which " +
            "reads as having built this before.",
            LabTheme.Body, LabTheme.InkMid).At(1332, LabUI.CardTop, W - 1388, 300);
    }
}
