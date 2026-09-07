using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the import settings, with the memory arithmetic on sliders.
/// </summary>
public class Q47ImportPanel : LabPanel
{
    public override string TabName { get { return "Import settings"; } }

    static readonly string[] ModeName = { "Decompress On Load", "Compressed In Memory", "Streaming" };

    int   _mode = 0;
    float _seconds = 120f;
    bool  _mono;

    readonly LabChip[] _modeChips = new LabChip[3];
    LabChip _monoChip;
    Text _lenLabel, _memory, _verdict;

    protected override void Build()
    {
        BuildTable();
        BuildCalc();
        Refresh();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four settings, and each one is a different trade", 0, 0, W, 396);

        LabUI.Label(card, "h1", "SETTING",   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 340, 18);
        LabUI.Label(card, "h2", "USE IT FOR", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(388, LabUI.CardTop, 420, 18);
        LabUI.Label(card, "h3", "THE TRADE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(828, LabUI.CardTop, W - 884, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Blue, "Decompress On Load",
            "Short effects: footsteps, clicks, impacts.",
            "Cheap on CPU, expensive in memory. Correct for anything short and frequent.");
        Row(card, 178, LabTheme.Amber, "Compressed In Memory",
            "Medium clips - a few seconds each.",
            "Less memory, a little CPU to decode on each play. The sensible middle.");
        Row(card, 248, LabTheme.Green, "Streaming",
            "Music, and long voice lines.",
            "The clip never fully enters memory - it plays from disk. Essential for music.");
        Row(card, 318, LabTheme.Violet, "Force To Mono",
            "Every 3D sound, without exception.",
            "Halves the memory, and a positioned sound gains nothing from being stereo anyway.");
    }

    void Row(Transform card, float y, Color c, string name, string forWhat, string trade)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 48);
        LabUI.Label(card, "n", name,    18, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 340, 26);
        LabUI.Label(card, "f", forWhat, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(388, y, 420, 52);
        LabUI.Label(card, "t", trade,   16, LabTheme.InkMid, TextAnchor.UpperLeft).At(828, y, W - 884, 52);
    }

    void BuildCalc()
    {
        var card = LabUI.Card(Root, "C", "What one clip costs in memory", 0, 420, W, 360);
        LabUI.CardNote(card, "44.1 kHz, 16-bit - the standard arithmetic");

        _lenLabel = LabUI.Label(card, "lk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 620, 22, 0.2f, 300f, _seconds, LabTheme.Blue,
                     v => { _seconds = v; Refresh(); });

        for (int i = 0; i < 3; i++)
        {
            int k = i;
            _modeChips[i] = LabUI.Chip(card, ModeName[i], 28 + i * 212f, LabUI.CardTop + 62f, 200, 46,
                                       LabTheme.Amber, () => { _mode = k; Refresh(); }, 14);
        }
        _monoChip = LabUI.Chip(card, "Force To Mono", 28, LabUI.CardTop + 120f, 200, 46, LabTheme.Violet,
                               () => { _mono = !_mono; Refresh(); }, 15);

        LabUI.Label(card, "mk", "IN MEMORY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(700, LabUI.CardTop, 400, 18);
        _memory = LabUI.Label(card, "m", "", 58, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700, LabUI.CardTop + 22f, 400, 72);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop + 104f, W - 756, 180);

        LabUI.Label(card, "f",
            "The arithmetic is 44,100 samples a second, two bytes each, times the channel count - so a three-minute " +
            "stereo track is about 31 MB uncompressed, which is why music is streamed and never anything else.",
            LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 190f, 620, 76);
    }

    void Refresh()
    {
        for (int i = 0; i < 3; i++) if (_modeChips[i] != null) _modeChips[i].SetSelected(i == _mode);
        _monoChip.SetSelected(_mono);

        int channels = _mono ? 1 : 2;
        float raw = 44100f * 2f * channels * _seconds;          // bytes, uncompressed PCM

        float bytes;
        if (_mode == 0)      bytes = raw;                        // decompressed in memory
        else if (_mode == 1) bytes = raw * 0.11f;                // roughly Vorbis at default quality
        else                 bytes = 200f * 1024f;               // a streaming buffer, near enough

        _lenLabel.text = "CLIP LENGTH   " + (_seconds < 60f ? _seconds.ToString("0.0") + " s"
                                                            : (_seconds / 60f).ToString("0.0") + " min");

        float mb = bytes / (1024f * 1024f);
        _memory.text = mb < 1f ? (bytes / 1024f).ToString("0") + " KB" : mb.ToString("0.0") + " MB";
        _memory.color = mb > 8f ? LabTheme.Red : mb > 1.5f ? LabTheme.Amber : LabTheme.Green;

        _verdict.text = _mode == 2
            ? LabTheme.Tag(LabTheme.Green) + "<b>Streaming, so length barely matters.</b></color>\n\n" +
              "Only a small buffer is held; the rest is read from disk as it plays. That is why a twenty-minute " +
              "soundtrack costs about the same as a two-minute one.\n\n" +
              "The cost is a file handle and some disk activity, which is fine for one or two music tracks and not " +
              "fine for fifty simultaneous footsteps."
            : _mode == 0
            ? (_seconds > 20f
                ? LabTheme.Tag(LabTheme.Red) + "<b>This is the mistake.</b></color>  Decompress On Load on a clip " +
                  "this long holds the whole thing in memory as raw samples. It is meant for effects measured in " +
                  "hundreds of milliseconds.\n\n" +
                  "Switch to Streaming and watch the number collapse."
                : LabTheme.Tag(LabTheme.Green) + "<b>Correct for a short effect.</b></color>  It costs memory and " +
                  "saves CPU, and at this length the memory is trivial.\n\n" +
                  "Turn on Force To Mono and watch it halve - which is free for anything positioned in 3D.")
            : LabTheme.Tag(LabTheme.Amber) + "<b>Compressed in memory.</b></color>  The clip stays encoded and is " +
              "decoded as it plays, so memory drops by roughly nine tenths and the CPU picks up a little work each " +
              "time it is triggered.\n\n" +
              "Sensible for medium-length clips that play often enough to want in memory but are too long to keep " +
              "raw.";
    }
}
