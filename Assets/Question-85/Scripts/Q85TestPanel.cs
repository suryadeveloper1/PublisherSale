using UnityEngine;

/// <summary>Section 3 - how to catch these before a player does, and the answer.</summary>
public class Q85TestPanel : LabPanel
{
    public override string TabName { get { return "Testing, and the answer"; } }

    protected override void Build()
    {
        BuildTesting();
        BuildAnswer();
    }

    void BuildTesting()
    {
        var card = LabUI.Card(Root, "T", "Five minutes of testing catches half of these", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Add the aspect ratios to the Game view's resolution dropdown yourself, and look at every screen once.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 66);

        float cw = 220f;
        Ratio(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue,   "16:9",   "the old default");
        Ratio(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Green,  "19.5:9", "iPhone, and most modern phones");
        Ratio(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Cyan,   "20:9",   "taller Android");
        Ratio(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Amber,  "4:3",    "older tablets");
        Ratio(card, 28 + (cw + 12f) * 4f, cw, LabTheme.Violet, "landscape", "even in a portrait game - somebody will");

        LabUI.Label(card, "b",
            "<b>But the safe area does not show up in the Game view at all</b>, however many ratios you add - so the " +
            "notch bug survives every one of those checks.\n\n" +
            "<b>For that, install the Device Simulator package</b> and switch the Game view to Simulator. It draws " +
            "the actual cutout, and the actual rounded corners, on the actual device you pick.\n\n" +
            "That is the sentence worth having: aspect ratios in the Game view for layout, Device Simulator for " +
            "safe area, because they catch different bugs.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 224f, 1020, 160);

        var box = LabUI.Round(card, "F", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "FIVE MINUTES, END TO END", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Install Device Simulator from the Package Manager and switch the Game view to it. Pick an iPhone - the " +
            "notch appears, with your UI underneath it.\n\n" +
            "Put the fitter on a panel and move your UI inside that panel.\n\n" +
            "Everything shifts down on the notched device, and <b>nothing changes at all on every other phone</b> - " +
            "which is the property that makes it safe to apply everywhere.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void Ratio(Transform card, float x, float cw, Color c, string name, string note)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.ChipRadius).At(x, LabUI.CardTop + 78f, cw, 120);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 24, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 22, cw - 40, 32);
        LabUI.Label(box.transform, "t", note, LabTheme.Small, LabTheme.InkMid).At(20, 60, cw - 40, 48);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and separating the two problems is the first move", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>Those are two different problems.</b>  Everything being tiny on a tablet is a Canvas Scaler " +
            "setting - it will be on Constant Pixel Size, and it needs to be Scale With Screen Size with a " +
            "reference resolution and Match at 0.5, so it scales sensibly on both wide and tall screens.\n\n" +
            "The notch is something else entirely: part of the screen is physically not visible, and Unity gives you " +
            "<b>Screen.safeArea</b> for it. I make a safe-area panel whose anchors come from safeArea and put all " +
            "the UI inside it - one script that works for the whole game, and it updates on rotation too.\n\n" +
            "For testing I add several aspect ratios to the Game view, and I use the <b>Device Simulator</b> for the " +
            "notch, because the normal Game view does not show the safe area at all.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THE FIRST SENTENCE MATTERS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "The question deliberately puts two unrelated bugs in one sentence.\n\n" +
            "<b>Answering them as one problem is the trap</b> - there is no single setting that fixes both, and " +
            "trying to find one is how people end up with UI that is wrong on everything.\n\n" +
            "Saying \"those are two different problems\" first tells the interviewer you have separated them before " +
            "you have said anything technical at all.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
