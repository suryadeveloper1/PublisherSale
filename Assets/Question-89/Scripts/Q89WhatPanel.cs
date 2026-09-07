using UnityEngine;

/// <summary>Section 2 - what is worth testing, and what is not.</summary>
public class Q89WhatPanel : LabPanel
{
    public override string TabName { get { return "Worth it, and not"; } }

    protected override void Build()
    {
        BuildLists();
        BuildModes();
    }

    void BuildLists()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "Y", "Worth testing", 0, 0, cw, 428);
        LabUI.Box(a, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Damage, XP and economy formulas.</b>  They are arithmetic, they change often, and they are wrong in " +
            "ways nobody notices for weeks.\n\n" +
            "<b>Save and load.</b>  Does an old save file still open in the new build? That one test is worth more " +
            "than any other in a live game.\n\n" +
            "<b>Inventory.</b>  Stacking, splitting, a full bag, a duplicate id. Four cases, and all four have had " +
            "bugs in every project ever written.\n\n" +
            "<b>Cooldowns and timers at the edges.</b>  Zero, negative, and absurdly large.\n\n" +
            "<b>Procedural generation.</b>  The same seed must give the same result - and if it does not, nothing " +
            "downstream can be trusted.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 300);

        var b = LabUI.Card(Root, "N", "And a waste of time", cw + 24f, 0, cw, 428);
        LabUI.Box(b, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>Whether the jump feels good.</b>  There is no assertion for that, and pretending there is wastes " +
            "everybody's afternoon.\n\n" +
            "<b>Animation blending, camera shake, how a particle looks.</b>  Same reason.\n\n" +
            "<b>UI layout.</b>  It changes every week, so the test breaks every week - and a test that is always red " +
            "teaches the team to ignore red.\n\n" +
            "<b>Unity's own API.</b>  Testing that AddForce moves a Rigidbody is testing Unity, which is Unity's " +
            "job.\n\n" +
            "<b>Anything still changing daily.</b>  Let it settle first. A test written against a design that is " +
            "still moving is just more to maintain.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 320);
    }

    void BuildModes()
    {
        var card = LabUI.Card(Root, "M", "Two kinds of test, and they are not interchangeable", 0, 452, W, 328);

        float col = (W - 56f - 300f - 24f) / 2f;
        LabUI.Label(card, "h2", "EDIT MODE", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, 56, col, 18);
        LabUI.Label(card, "h3", "PLAY MODE", LabTheme.Caption, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348 + col + 24f, 56, col, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 92, col, "Where it runs",
            "Straight in the editor, without pressing Play.",
            "Loads a real scene and runs in Play mode.");
        Row(card, 150, col, "Speed",
            "Milliseconds. Hundreds of tests in about two seconds.",
            "Slow - each one loads a scene.");
        Row(card, 208, col, "What to test",
            "Damage formulas, inventory logic, save and load, stat modifiers, path arithmetic.",
            "Coroutine behaviour, spawn flow, scene loading, \"the player fell and respawned\".");
        Row(card, 276, col, "How many",
            "Many. They are cheap.",
            "Five or ten essential flows, and no more.");
    }

    void Row(Transform card, float y, float col, string label, string a, string b)
    {
        LabUI.Label(card, "l", label, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 300, 44);
        LabUI.Label(card, "a", a, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(348, y, col, 56);
        LabUI.Label(card, "b", b, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(348 + col + 24f, y, col, 56);
    }
}
