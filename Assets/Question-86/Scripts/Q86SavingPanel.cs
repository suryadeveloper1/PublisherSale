using UnityEngine;

/// <summary>Section 2 - where the space actually is, and in what order to take it.</summary>
public class Q86SavingPanel : LabPanel
{
    public override string TabName { get { return "Where the space is"; } }

    protected override void Build()
    {
        BuildTable();
        BuildOrder();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Five places, and the first one is most of it", 0, 0, W, 428);

        LabUI.Label(card, "h1", "WHERE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "HOW MUCH", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h3", "HOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(668, LabUI.CardTop, W - 724, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Green, "Texture compression", "40 to 60 per cent",
            "ASTC on both Android and iOS, and reduce Max Size. One 4K texture left uncompressed can be 60 MB on its own.");
        Row(card, 178, LabTheme.Blue, "Audio", "10 to 25 per cent",
            "Music to Vorbis at about 70 per cent quality and set to Streaming. Sound effects to mono - stereo buys nothing on a phone speaker.");
        Row(card, 244, LabTheme.Amber, "Unused assets", "sometimes 20 per cent or more",
            "Empty the Resources folder and move to Addressables. Everything in Resources ships whether it is used or not.");
        Row(card, 310, LabTheme.Violet, "Code stripping", "10 to 30 MB",
            "Managed Stripping Level to High, and remove packages the project does not use from the Package Manager.");
        Row(card, 376, LabTheme.Cyan, "Play Asset Delivery", "as much as you like",
            "Build an AAB and put large assets in on-demand packs - they are not downloaded at install time at all.");
    }

    void Row(Transform card, float y, Color c, string where, string much, string how)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 48);
        LabUI.Label(card, "w", where, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 48);
        LabUI.Label(card, "m", much, 17, LabTheme.Ink, TextAnchor.UpperLeft).At(348, y, 300, 48);
        LabUI.Label(card, "h", how, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(668, y, W - 724, 56);
    }

    void BuildOrder()
    {
        var card = LabUI.Card(Root, "O", "900 MB to 150 MB, in the order that actually works", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 60f) / 6f;
        Step(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue,   "1", "Read the report", "Top twenty assets. Often ten files are half the size.");
        Step(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Green,  "2", "Textures",        "Per-platform ASTC, lower Max Size.  900 to about 450.");
        Step(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Cyan,   "3", "Audio",           "Streaming music, Vorbis, mono SFX.  450 to about 380.");
        Step(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Amber,  "4", "Resources, packages", "Empty it, strip code, drop unused packages.  About 330.");
        Step(card, 28 + (cw + 12f) * 4f, cw, LabTheme.Violet, "5", "AAB, split by ABI", "Play sends each device only its own part.  About 200.");
        Step(card, 28 + (cw + 12f) * 5f, cw, LabTheme.Red,    "6", "Addressables, on demand", "Under 150 - and the rest arrives while they play.");

        LabUI.Label(card, "f",
            "<b>The last step has a cost the others do not.</b>  On-demand content means a CDN, version management, " +
            "and a \"the download failed\" screen that has to work on a bad connection. That is not an afternoon.\n\n" +
            "Which is why it goes last: <b>do everything that is a settings change first</b>. Saying it in that " +
            "order is what shows you have actually shipped something rather than read a list.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 190f, W - 56, 100);
    }

    void Step(Transform card, float x, float cw, Color c, string n, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 176);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", n, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 20, 26, 26);
        LabUI.Label(box.transform, "t", name, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, 20, cw - 66, 52);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(20, 82, cw - 40, 82);
    }
}
