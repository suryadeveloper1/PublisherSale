using UnityEngine;

/// <summary>Section 2 - the three modes, and the three modes inside Mixed.</summary>
public class Q71ModePanel : LabPanel
{
    public override string TabName { get { return "Three modes"; } }

    protected override void Build()
    {
        BuildTable();
        BuildMixed();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "One line apart: baked light is written down in advance", 0, 0, W, 428);

        LabUI.Label(card, "h1", "MODE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 260, 18);
        LabUI.Label(card, "h2", "WHAT HAPPENS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(308, LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h3", "WHAT IT COSTS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(808, LabUI.CardTop, 380, 18);
        LabUI.Label(card, "h4", "AND ON THINGS THAT MOVE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(1208, LabUI.CardTop, W - 1264, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Red, "Realtime",
            "Worked out fresh every frame - the light and the shadow both.",
            "The most expensive thing in the list",
            "Full effect. Move the light and everything follows.");

        Row(card, 208, LabTheme.Green, "Baked",
            "The light is written into a lightmap texture before the game ever runs.",
            "Close to free at runtime - but bake time and memory",
            "Nothing at all. A baked light does not exist for anything that moves.");

        Row(card, 304, LabTheme.Amber, "Mixed",
            "Baked onto static geometry, realtime onto anything that moves.",
            "In between - one realtime light's worth",
            "Yes, including a shadow cast by the character.");

        LabUI.Label(card, "f",
            "<b>And the whole mobile lighting plan falls out of that first line.</b>  If baked light is written down " +
            "in advance, then anything that moves needs another answer - which is the next tab, and the real point " +
            "of this question.",
            LabTheme.Body, LabTheme.InkMid).At(28, 386, W - 56, 40);
    }

    void Row(Transform card, float y, Color c, string name, string what, string cost, string moving)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 76);
        LabUI.Label(card, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 260, 30);
        LabUI.Label(card, "w", what, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(308,  y, 480, 80);
        LabUI.Label(card, "c", cost, 16, c,               TextAnchor.UpperLeft).At(808,  y, 380, 80);
        LabUI.Label(card, "m", moving, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1208, y, W - 1264, 80);
    }

    void BuildMixed()
    {
        var card = LabUI.Card(Root, "M", "And inside Mixed there are three more", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        float cw = 380f;
        Mode(card, 28, cw, LabTheme.Blue, "Baked Indirect",
             "Shadows realtime, bounce light baked.\n\nThe most common choice, and the default people end up with.");
        Mode(card, 28 + cw + 16f, cw, LabTheme.Green, "Shadowmask",
             "Distant shadows baked as well, near ones realtime.\n\nThe best of the three for mobile, and the one worth naming.");
        Mode(card, 28 + (cw + 16f) * 2f, cw, LabTheme.Amber, "Subtractive",
             "The cheapest, and the least attractive.\n\nA single shadow colour, and no realtime bounce at all.");

        LabUI.Label(card, "b",
            "<b>Saying \"Shadowmask\" out loud is worth a surprising amount.</b>\n\n" +
            "It is in Lighting Settings under Lighting Mode, it is the setting a mobile project usually lands on, " +
            "and it is not something anyone picks up from a tutorial - you find it while trying to make a real " +
            "level hold its frame rate.\n\n" +
            "Which is exactly why it reads as having shipped something rather than having read about it.",
            LabTheme.Body, LabTheme.InkMid).At(28 + (cw + 16f) * 3f, LabUI.CardTop, W - 56 - (cw + 16f) * 3f, 232);
    }

    void Mode(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "M", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 232);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 30);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(24, 64, cw - 48, 152);
    }
}
