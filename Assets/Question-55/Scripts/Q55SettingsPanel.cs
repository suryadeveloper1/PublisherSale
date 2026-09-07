using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the answer is import settings, not code, with the three-lever
/// arithmetic run live.
/// </summary>
public class Q55SettingsPanel : LabPanel
{
    public override string TabName { get { return "The answer is settings"; } }

    static readonly int[] Sizes = { 512, 1024, 2048, 4096 };
    static readonly string[] FormatName = { "RGBA32  (none)", "ASTC 6x6", "BC7" };
    static readonly float[]  FormatBpp  = { 32f, 128f / 36f, 8f };

    int _size = 2, _fmt = 0, _count = 40;
    bool _readWrite;

    readonly LabChip[] _sizeChips = new LabChip[4];
    readonly LabChip[] _fmtChips  = new LabChip[3];
    LabChip _rwChip;
    Text _countLabel, _perTexture, _total, _verdict;
    Image _bar;

    protected override void Build()
    {
        BuildCalc();
        BuildOther();
        Refresh();
    }

    void BuildCalc()
    {
        var card = LabUI.Card(Root, "C", "Three levers, and none of them is code", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "k1", "MAX SIZE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 400, 18);
        for (int i = 0; i < Sizes.Length; i++)
        {
            int k = i;
            _sizeChips[i] = LabUI.Chip(card, Sizes[i].ToString(), 28 + i * 116f, LabUI.CardTop + 24f, 104, 44,
                                       LabTheme.Green, () => { _size = k; Refresh(); }, 16);
        }

        LabUI.Label(card, "k2", "COMPRESSION", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 84f, 400, 18);
        for (int i = 0; i < FormatName.Length; i++)
        {
            int k = i;
            _fmtChips[i] = LabUI.Chip(card, FormatName[i], 28 + i * 176f, LabUI.CardTop + 108f, 164, 44,
                                      i == 0 ? LabTheme.Red : LabTheme.Blue, () => { _fmt = k; Refresh(); }, 15);
        }

        LabUI.Label(card, "k3", "AND THE TICKBOX", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 168f, 400, 18);
        _rwChip = LabUI.Chip(card, "Read/Write Enabled", 28, LabUI.CardTop + 192f, 260, 44, LabTheme.Red,
                             () => { _readWrite = !_readWrite; Refresh(); }, 15);

        _countLabel = LabUI.Label(card, "ck", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 252f, 500, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 276f, 500, 22, 5f, 200f, _count, LabTheme.Amber,
                     v => { _count = Mathf.RoundToInt(v); Refresh(); });

        LabUI.Label(card, "pk", "EACH TEXTURE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(600, LabUI.CardTop, 300, 18);
        _perTexture = LabUI.Label(card, "p", "", 40, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(600, LabUI.CardTop + 22f, 300, 54);

        LabUI.Label(card, "tk", "ALL OF THEM TOGETHER", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(600, LabUI.CardTop + 90f, 400, 18);
        _total = LabUI.Label(card, "t", "", 64, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(600, LabUI.CardTop + 112f, 400, 80);

        LabUI.Box(card, "tr", LabTheme.Surface2).At(600, LabUI.CardTop + 206f, 620, 24);
        _bar = LabUI.Box(card, "b", LabTheme.Amber).At(600, LabUI.CardTop + 206f, 10, 24);
        LabUI.Label(card, "sc", "against 1 GB", LabTheme.Caption, LabTheme.InkDim).At(600, LabUI.CardTop + 236f, 400, 20);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(1280, LabUI.CardTop, W - 1336, 340);
    }

    void BuildOther()
    {
        var card = LabUI.Card(Root, "O", "And two more places with the same shape of win", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 176);
        LabUI.Box(a.transform, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Audio", 20, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        LabUI.Label(a.transform, "b",
            "Decompress On Load opens the whole file into RAM - a three-minute music track can be 30 MB on its " +
            "own.\n\n" +
            "<b>Streaming</b> for music, <b>Decompress On Load</b> for short effects, <b>Compressed In Memory</b> " +
            "for everything in between.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 116);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 176);
        LabUI.Box(b.transform, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Meshes and animation", 20, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        LabUI.Label(b.transform, "b",
            "Read/Write off here too, and Mesh Compression on Medium. Optimize Mesh and Weld Vertices are safe on " +
            "characters.\n\n" +
            "On animation clips, Compression set to Optimal with Resample Curves can halve the memory.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 116);

        LabUI.Label(card, "f",
            "<b>What an interviewer is listening for:</b> that the answer to \"reduce memory\" is import settings " +
            "rather than code. Max Size, per-platform compression, and Read/Write off will take a 900 MB build to " +
            "something like 350 MB in a day, without a line being written.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Refresh()
    {
        for (int i = 0; i < _sizeChips.Length; i++) _sizeChips[i].SetSelected(i == _size);
        for (int i = 0; i < _fmtChips.Length; i++)  _fmtChips[i].SetSelected(i == _fmt);
        _rwChip.SetSelected(_readWrite);

        int px = Sizes[_size];
        float bytes = px * (float)px * FormatBpp[_fmt] / 8f * (4f / 3f);   // with mips
        if (_readWrite) bytes *= 2f;
        float mb = bytes / (1024f * 1024f);
        float totalMb = mb * _count;

        _countLabel.text = _count + " TEXTURES LIKE THIS IN THE GAME";
        _perTexture.text = mb < 1f ? (mb * 1024f).ToString("0") + " KB" : mb.ToString("0.0") + " MB";
        _total.text = totalMb >= 1024f ? (totalMb / 1024f).ToString("0.00") + " GB" : totalMb.ToString("0") + " MB";
        _total.color = totalMb > 500f ? LabTheme.Red : totalMb > 200f ? LabTheme.Amber : LabTheme.Green;
        _bar.color = _total.color;
        _bar.At(600, LabUI.CardTop + 206f, Mathf.Max(10f, 620f * Mathf.Clamp01(totalMb / 1024f)), 24);

        string next;
        if (_readWrite)
            next = "<b>Turn Read/Write off.</b>  It keeps a second copy in CPU memory alongside the GPU one - so a " +
                   "40 MB texture becomes 80 MB. It is needed only if code calls GetPixels, and in most projects it " +
                   "is on by accident. Checking the whole project once can halve your texture memory.";
        else if (_fmt == 0)
            next = "<b>Compress it.</b>  RGBA32 is four bytes a pixel with no compression at all. ASTC on mobile or " +
                   "BC7 on desktop cuts this by four to sixteen times, and on most art nobody can see it.";
        else if (_size >= 2)
            next = "<b>Halve the resolution.</b>  Area goes with the square, so 2048 to 1024 quarters the memory. " +
                   "Ask what size the thing is actually drawn at - a background occupying 200 pixels does not need " +
                   "4096.";
        else
            next = "About as tight as it gets by settings alone. From here the questions are which of these textures " +
                   "need to be loaded at the same time, and whether Addressables should be deciding that.";

        _verdict.text =
            "<b>The three levers, in order of what they are worth</b>\n\n" +
            "1.  Max Size  -  quarters the memory each halving\n" +
            "2.  Compression  -  four to sixteen times, one setting\n" +
            "3.  Read/Write  -  a straight doubling, usually for nothing\n\n" +
            "<b>Right now:</b>  " + next;
    }
}
