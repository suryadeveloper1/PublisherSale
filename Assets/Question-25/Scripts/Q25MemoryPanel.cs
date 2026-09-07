using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the arithmetic that decides texture memory, run live. File size
/// never appears in it, which is the point.
/// </summary>
public class Q25MemoryPanel : LabPanel
{
    public override string TabName { get { return "What memory is made of"; } }

    static readonly int[]    Sizes      = { 256, 512, 1024, 2048, 4096 };
    static readonly string[] FormatName = { "RGBA32", "BC7", "DXT5 / BC3", "DXT1 / BC1", "ASTC 4x4", "ASTC 6x6", "ASTC 8x8" };
    static readonly float[]  FormatBpp  = { 32f,      8f,    8f,           4f,           8f,          128f / 36f,  2f };
    static readonly string[] FormatNote =
    {
        "no compression at all",
        "PC and console, with alpha",
        "the older PC default",
        "PC, no alpha",
        "mobile, near-lossless",
        "mobile, the usual choice",
        "mobile, small and soft"
    };

    readonly LabChip[] _sizeChips = new LabChip[5];
    readonly LabChip[] _fmtChips  = new LabChip[7];
    LabChip _mipChip, _rwChip;

    int  _size = 3;      // 2048
    int  _fmt  = 0;      // RGBA32
    bool _mips = true;
    bool _rw;

    Text _mb, _formula, _versus, _verdict;
    Image _bar, _worstBar;

    protected override void Build()
    {
        BuildControls();
        BuildResult();
        Refresh();
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "C", "One texture, and everything that decides what it weighs", 0, 0, W, 348);

        LabUI.Label(card, "k1", "MAX SIZE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 300, 18);
        for (int i = 0; i < Sizes.Length; i++)
        {
            int k = i;
            _sizeChips[i] = LabUI.Chip(card, Sizes[i].ToString(), 28 + i * 116f, LabUI.CardTop + 24f, 104, 42,
                                       LabTheme.Blue, () => { _size = k; Refresh(); }, 16);
        }

        LabUI.Label(card, "k2", "COMPRESSION FORMAT", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 84f, 300, 18);
        for (int i = 0; i < FormatName.Length; i++)
        {
            int k = i;
            float x = 28 + (i % 4) * 172f;
            float y = LabUI.CardTop + 108f + (i / 4) * 76f;
            _fmtChips[i] = LabUI.Chip(card, FormatName[i], x, y, 160, 42,
                                      i == 0 ? LabTheme.Red : LabTheme.Green, () => { _fmt = k; Refresh(); }, 15);
            LabUI.Label(card, "fn", FormatNote[i], LabTheme.Caption, LabTheme.InkDim).At(x, y + 44f, 160, 26);
        }

        LabUI.Label(card, "k3", "AND TWO TICKBOXES", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(760, LabUI.CardTop + 84f, 400, 18);
        _mipChip = LabUI.Chip(card, "Generate Mip Maps", 760, LabUI.CardTop + 108f, 230, 42, LabTheme.Amber,
                              () => { _mips = !_mips; Refresh(); }, 15);
        LabUI.Label(card, "mn", "adds a third again - and stops distant shimmer", LabTheme.Caption, LabTheme.InkDim)
            .At(760, LabUI.CardTop + 152f, 230, 26);

        _rwChip = LabUI.Chip(card, "Read/Write Enabled", 1006, LabUI.CardTop + 108f, 230, 42, LabTheme.Red,
                             () => { _rw = !_rw; Refresh(); }, 15);
        LabUI.Label(card, "rn", "keeps a second copy on the CPU - doubles it", LabTheme.Caption, LabTheme.InkDim)
            .At(1006, LabUI.CardTop + 152f, 230, 26);

        LabUI.Label(card, "warn",
            "<b>The file on disk does not appear anywhere in this arithmetic.</b>\n\n" +
            "A 5 KB PNG and a 3 MB PNG of the same dimensions cost exactly the same in memory, because both are " +
            "unpacked to raw pixels before the GPU ever sees them. PNG compression is for the download, not for the " +
            "device.",
            LabTheme.Body, LabTheme.InkMid).At(1268, LabUI.CardTop, W - 1324, 240);
    }

    void BuildResult()
    {
        var card = LabUI.Card(Root, "R", "What that costs on the device", 0, 372, W, 408);

        LabUI.Label(card, "k", "IN MEMORY", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 400, 18);
        _mb = LabUI.Label(card, "mb", "", 68, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 22f, 460, 84);
        _formula = LabUI.Label(card, "f", "", 17, LabTheme.InkMid).At(28, LabUI.CardTop + 112f, 460, 56);

        LabUI.Label(card, "bk", "AGAINST THE SAME TEXTURE UNCOMPRESSED, WITH EVERYTHING ON",
                    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28, 258, 900, 18);
        LabUI.Box(card, "track", LabTheme.Surface2).At(28, 282, 900, 26);
        _worstBar = LabUI.Box(card, "worst", LabTheme.Red.A(0.30f)).At(28, 282, 900, 26);
        _bar      = LabUI.Box(card, "bar", LabTheme.Amber).At(28, 282, 10, 26);
        _versus   = LabUI.Label(card, "v", "", LabTheme.Small, LabTheme.InkDim).At(28, 316, 900, 26);

        _verdict = LabUI.Label(card, "vd", "", LabTheme.Body, LabTheme.InkMid)
            .At(960, LabUI.CardTop, W - 1016, 340);
    }

    void Refresh()
    {
        for (int i = 0; i < _sizeChips.Length; i++) _sizeChips[i].SetSelected(i == _size);
        for (int i = 0; i < _fmtChips.Length; i++)  _fmtChips[i].SetSelected(i == _fmt);
        _mipChip.SetSelected(_mips);
        _rwChip.SetSelected(_rw);

        int px = Sizes[_size];
        float bytes = px * (float)px * FormatBpp[_fmt] / 8f;
        if (_mips) bytes *= 4f / 3f;
        if (_rw)   bytes *= 2f;
        float mb = bytes / (1024f * 1024f);

        float worst = px * (float)px * 32f / 8f * (4f / 3f) * 2f / (1024f * 1024f);

        _mb.text  = mb < 1f ? (mb * 1024f).ToString("0") + " KB" : mb.ToString("0.0") + " MB";
        _mb.color = mb > 16f ? LabTheme.Red : mb > 4f ? LabTheme.Amber : LabTheme.Green;

        _formula.text =
            px + " x " + px + "  x  " + FormatBpp[_fmt].ToString("0.##") + " bits" +
            (_mips ? "  x  4/3 mips" : "") + (_rw ? "  x  2 for Read/Write" : "");

        float frac = Mathf.Clamp01(mb / worst);
        _bar.At(28, 282, Mathf.Max(8f, 900f * frac), 26);
        _worstBar.At(28, 282, 900, 26);
        _versus.text = "uncompressed, mips, Read/Write on, at this resolution:  " + worst.ToString("0.0") +
                       " MB   ->   you are at " + (frac * 100f).ToString("0") + "% of that";

        // The verdict names the single biggest lever still available.
        string next;
        if (_rw)
            next = "<b>Turn Read/Write off.</b> It is on for one reason - your code reads pixels back with GetPixels " +
                   "- and it doubles the cost of the texture to make that possible. It is on by accident far more " +
                   "often than on purpose.";
        else if (_fmt == 0)
            next = "<b>Compress it.</b> RGBA32 is four bytes a pixel and it is almost never what you want. ASTC 6x6 " +
                   "on mobile or BC7 on desktop takes this to a fraction of what it is now, and on most art nobody " +
                   "can see the difference.";
        else if (_size >= 3)
            next = "<b>Halve the resolution.</b> This is the biggest single lever there is: 2048 down to 1024 " +
                   "quarters the memory, because area goes with the square. Ask what size the thing is actually " +
                   "drawn at on screen - a background that occupies 200 pixels does not need 4096.";
        else if (_mips)
            next = "Sensible for a 3D texture. Mips cost a third more and pay it back twice: distant surfaces stop " +
                   "shimmering, and the GPU reads a smaller image so it is faster too. Turn them off for UI sprites " +
                   "and 2D, which are drawn at one size and never need them.";
        else
            next = "This is about as tight as it gets. From here the only remaining question is whether the texture " +
                   "needs to exist at all, or whether two materials could share one.";

        _verdict.text =
            "<b>The order to work in</b>\n\n" +
            "1.  Max Size  -  quarters the memory each halving\n" +
            "2.  Compression  -  four to sixteen times, in one setting\n" +
            "3.  Read/Write  -  a straight doubling, usually for nothing\n" +
            "4.  Mip Maps  -  a third, and worth it in 3D\n\n" +
            "<b>Right now:</b>  " + next;
    }
}
