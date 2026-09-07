using UnityEngine;

/// <summary>Section 3 - which side of the switch, by what you are building.</summary>
public class Q28ChoosePanel : LabPanel
{
    public override string TabName { get { return "Choosing, by genre"; } }

    protected override void Build()
    {
        BuildTable();
        BuildTask();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "The same switch, decided by what you are making", 0, 0, W, 508);

        LabUI.Label(card, "h1", "WHAT YOU ARE BUILDING", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 340, 18);
        LabUI.Label(card, "h2", "ROOT MOTION",           LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(388,  LabUI.CardTop, 200, 18);
        LabUI.Label(card, "h3", "WHY",                   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(608,  LabUI.CardTop, W - 664, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green,  "Melee combat, souls-like", "ON",
            "Attacks have to land where they were drawn to land. A lunge that travels a scripted distance instead of the animated one will never feel right, and the feet will never match.");
        Row(card, 184, LabTheme.Green,  "Cutscenes and set pieces", "ON",
            "The animation is the authored truth. Anything the code adds is a chance to disagree with it.");
        Row(card, 260, LabTheme.Blue,   "Shooter, platformer", "OFF",
            "Movement is a system with acceleration, air control and knockback. It has to be a number you own, not a property of whichever clip happens to be playing.");
        Row(card, 336, LabTheme.Blue,   "Mobile and casual", "OFF",
            "In-place clips are smaller, simpler and cheaper, and the movement is usually trivial anyway.");
        Row(card, 412, LabTheme.Amber,  "Networked characters", "OFF, or OnAnimatorMove",
            "The server has to be able to state where a character is without replaying its animation. Authoritative movement and root motion pull in opposite directions.");
    }

    void Row(Transform card, float y, Color c, string what, string setting, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 52);
        LabUI.Label(card, "w", what,    18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 340, 24);
        LabUI.Label(card, "s", setting, 19, c,            TextAnchor.UpperLeft, FontStyle.Bold).At(388, y, 210, 26);
        LabUI.Label(card, "y", why,     16, LabTheme.InkMid).At(608, y, W - 664, 58);
    }

    void BuildTask()
    {
        var card = LabUI.Card(Root, "K", "Five minutes, and you will not forget it", 0, 532, W, 248);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 128);
        LabUI.Label(a.transform, "n", "1.  Root motion on, no movement code", 19, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 26);
        LabUI.Label(a.transform, "b",
            "Tick Apply Root Motion on a character with a walk clip and delete the movement script. Press Play. " +
            "It walks - and the feet are perfect, because nothing else is arguing with the clip.",
            LabTheme.Small, LabTheme.InkMid).At(24, 56, cw - 48, 64);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 128);
        LabUI.Label(b.transform, "n", "2.  Root motion off, speed 3 then 8", 19, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 26);
        LabUI.Label(b.transform, "b",
            "Untick it, put the movement script back, and raise the speed from 3 to 8 without touching the clip. " +
            "The skating that appears is foot sliding, and now you know exactly what causes it.",
            LabTheme.Small, LabTheme.InkMid).At(24, 56, cw - 48, 64);

        LabUI.Label(card, "f",
            "Doing both takes five minutes and gives you something specific to say - which is worth considerably more " +
            "in an interview than the definition.",
            LabTheme.Body, LabTheme.InkMid).At(28, 204, W - 56, 40);
    }
}
