using UnityEngine;

/// <summary>Section 3 - what teams actually do, and where build size hides.</summary>
public class Q48PracticePanel : LabPanel
{
    public override string TabName { get { return "What teams actually do"; } }

    protected override void Build()
    {
        BuildRhythm();
        BuildSize();
    }

    void BuildRhythm()
    {
        var card = LabUI.Card(Root, "R", "Mono every day, IL2CPP every week", 0, 0, W, 336);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Blue.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Day to day: Mono", 21, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Two-minute builds keep the loop tight, and for everything except stripping and AOT the behaviour is " +
            "the same.\n\n" +
            "Most of what you are testing on a device - input, touch, performance shape, memory pressure - shows up " +
            "perfectly well on a Mono build.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 130);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Once a week: a full IL2CPP release build", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "On a device, played through properly - not launched and closed.\n\n" +
            "This is the only place stripping and AOT failures appear, and finding them weekly turns them into " +
            "twenty-minute fixes instead of a crisis at submission.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 130);

        LabUI.Label(card, "f",
            "Saying that rhythm out loud is a good answer on its own, because it shows you have been on the wrong " +
            "end of it. Anybody can define AOT; describing the habit that catches its failures is different.",
            LabTheme.Body, LabTheme.InkMid).At(28, 286, W - 56, 44);
    }

    void BuildSize()
    {
        var card = LabUI.Card(Root, "S", "And where build size actually hides", 0, 360, W, 420);

        float cw = (W - 56f - 24f) / 3f;

        Place(card, 28, cw, LabTheme.Green, "1", "The Build Report",
              "Window, Analysis, Build Report - or the size breakdown Unity writes into the editor log at the end " +
              "of a build.",
              "Every asset by size, largest first. Start here, always.");

        Place(card, 28 + cw + 12f, cw, LabTheme.Blue, "2", "Player Settings",
              "Managed Stripping Level, and Strip Engine Code. These two decide how much of Unity itself ships " +
              "alongside your game.",
              "Worth checking; rarely the biggest number.");

        Place(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "3", "Texture settings",
              "Max Size and compression format, from question 25. In nine builds out of ten this is where the " +
              "megabytes are.",
              "Look here before touching anything clever.");

        LabUI.Label(card, "f",
            "<b>And one Android-specific answer worth having.</b>  Ship an <b>App Bundle</b> rather than an APK. " +
            "Google Play then sends each device only the textures and native libraries it can actually use, so the " +
            "download drops substantially without a single change to the project.",
            LabTheme.Body, LabTheme.InkMid).At(28, 340, W - 56, 60);
    }

    void Place(Transform card, float x, float cw, Color c, string num, string name, string body, string note)
    {
        var box = LabUI.Round(card, "P", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 232);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 26, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 30, 34);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(54, 22, cw - 76, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 62, cw - 44, 116);
        LabUI.Hairline(box.transform, 22, 186, cw - 44);
        LabUI.Label(box.transform, "no", note, LabTheme.Caption, LabTheme.InkDim).At(22, 194, cw - 44, 30);
    }
}
