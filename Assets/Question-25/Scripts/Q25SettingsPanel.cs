using UnityEngine;

/// <summary>Section 2 - the settings themselves, in the order they are worth touching.</summary>
public class Q25SettingsPanel : LabPanel
{
    public override string TabName { get { return "The settings, in order"; } }

    protected override void Build()
    {
        var card = LabUI.Card(Root, "S", "Five settings, biggest lever first", 0, 0, W, 500);

        LabUI.Label(card, "h1", "SETTING",        LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h2", "WHAT IT CHANGES", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(348,  LabUI.CardTop, 520, 18);
        LabUI.Label(card, "h3", "WHAT TO SET IT TO", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(892, LabUI.CardTop, 540, 18);
        LabUI.Label(card, "h4", "WORTH",          LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1456, LabUI.CardTop, W - 1512, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green,  "Max Size",
            "Caps the resolution. Everything larger is downscaled on import.",
            "Ask how big it is on screen. A 200-pixel prop does not need 2048. Halve it and look.",
            "4x per halving");
        Row(card, 184, LabTheme.Blue,   "Compression",
            "Picks the format the GPU stores it in. ASTC on mobile, BC7 or DXT on desktop.",
            "ASTC 6x6 for mobile, BC7 for PC. Check nothing has been left on None.",
            "4x to 16x");
        Row(card, 260, LabTheme.Red,    "Read/Write Enabled",
            "Keeps a second copy in CPU memory so scripts can read pixels.",
            "Off, unless you actually call GetPixels. It is on by accident far more often than on purpose.",
            "2x, for nothing");
        Row(card, 336, LabTheme.Amber,  "Generate Mip Maps",
            "Builds the smaller copies used when the surface is far away.",
            "On for 3D - a third more memory, no shimmer, and faster to sample. Off for UI and 2D sprites.",
            "1.33x, both ways");
        Row(card, 412, LabTheme.Violet, "Alpha channel",
            "Whether transparency data is stored at all.",
            "Drop it when the texture has none. Alpha formats are usually a tier heavier.",
            "up to 2x");

        BuildArithmetic();
    }

    void BuildArithmetic()
    {
        var card = LabUI.Card(Root, "A", "The one number worth memorising", 0, 524, W, 256);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "eq",
            "uncompressed RGBA  =  <b>width  x  height  x  4 bytes</b>",
            26, LabTheme.Cyan, TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 700, 36);

        LabUI.Label(card, "b",
            "So a 2048 x 2048 texture with no compression is <b>16 MB</b>, and about <b>21 MB</b> once mips are on. " +
            "Compressed it lands between 1 and 4 MB.\n\n" +
            "That gap is why one wrong tickbox matters so much: ten textures left on <b>None</b> is 150 MB, and it " +
            "will not look like anybody's mistake in the project window.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 46f, 700, 120);

        float cw = (W - 56f - 760f - 24f) / 2f;
        Example(card, 760,             cw, LabTheme.Red,   "2048  RGBA32  + mips", "21.3 MB", "one texture");
        Example(card, 760 + cw + 24f,  cw, LabTheme.Green, "1024  ASTC 6x6  + mips", "0.6 MB", "the same art, 35x lighter");
    }

    void Example(Transform card, float x, float w, Color c, string what, string size, string note)
    {
        var box = LabUI.Round(card, "E", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, w, 168);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "w", what, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 24, w - 44, 18);
        LabUI.Label(box.transform, "s", size, 40, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 48, w - 44, 52);
        LabUI.Label(box.transform, "n", note, LabTheme.Small, LabTheme.InkMid).At(22, 108, w - 44, 44);
    }

    void Row(Transform card, float y, Color c, string name, string what, string set, string worth)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 52);
        LabUI.Label(card, "n", name,  18, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 300, 24);
        LabUI.Label(card, "w", what,  16, LabTheme.Ink,    TextAnchor.UpperLeft).At(348,  y, 530, 56);
        LabUI.Label(card, "s", set,   16, LabTheme.InkMid, TextAnchor.UpperLeft).At(892,  y, 550, 56);
        LabUI.Label(card, "v", worth, 17, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(1456, y, W - 1512, 24);
    }
}
