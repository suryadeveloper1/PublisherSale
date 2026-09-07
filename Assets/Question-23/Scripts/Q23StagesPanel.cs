using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the two stages, and a live count of how many times each one runs
/// for a mesh you choose on a screen you choose.
/// </summary>
public class Q23StagesPanel : LabPanel
{
    public override string TabName { get { return "Two stages, two crowds"; } }

    static readonly string[] ScreenNames = { "Phone  1080 x 2340", "1080p  1920 x 1080", "1440p  2560 x 1440", "4K  3840 x 2160" };
    static readonly int[] ScreenPixels   = { 1080 * 2340,          1920 * 1080,          2560 * 1440,          3840 * 2160 };

    readonly LabChip[] _screenChips = new LabChip[4];
    int _screen = 1;
    float _verts = 2000f;
    float _coverage = 20f;

    Text _vertRuns, _fragRuns, _ratio, _vertLabel, _covLabel, _verdict;
    Image _vertBar, _fragBar;

    protected override void Build()
    {
        BuildFlow();
        BuildCalculator();
    }

    // ---- The flow ---------------------------------------------------------
    void BuildFlow()
    {
        var card = LabUI.Card(Root, "F", "One shader, two stages, and a rasteriser in between", 0, 0, W, 268);

        float bw = 380f, gap = 74f, x = 28f, y = LabUI.CardTop;

        Stage(card, x, y, bw, LabTheme.Blue, "VERTEX", "once per point",
              "Move the point into clip space, and work out anything the fragment stage will need.");
        Arrow(card, x + bw, y + 52f, gap);
        Stage(card, x + bw + gap, y, bw, LabTheme.InkDim, "RASTERISE", "the engine's job",
              "The triangle is cut into the pixels it actually covers, and the vertex outputs are blended across them.");
        Arrow(card, x + (bw + gap) * 2f - gap, y + 52f, gap);
        Stage(card, x + (bw + gap) * 2f, y, bw, LabTheme.Red, "FRAGMENT", "once per pixel",
              "Sample the textures, do the lighting, decide the colour that lands on screen.");

        LabUI.Label(card, "note",
            "A cube has eight corners. On screen it can cover half a million pixels. The gap between those two numbers " +
            "is the entire performance story of a shader.",
            LabTheme.Body, LabTheme.InkMid).At(28, 208, W - 56, 46);
    }

    void Stage(Transform card, float x, float y, float w, Color c, string name, string when, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, y, w, 122);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 20, w - 44, 26);
        LabUI.Label(box.transform, "w", when, LabTheme.Caption, LabTheme.InkDim).At(22, 46, w - 44, 18);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 68, w - 44, 46);
    }

    void Arrow(Transform card, float x, float y, float gap)
    {
        LabUI.Box(card, "a", LabTheme.Line).At(x + 14f, y, gap - 28f, 2);
    }

    // ---- The calculator ------------------------------------------------------
    void BuildCalculator()
    {
        var card = LabUI.Card(Root, "C", "Count them, for a mesh you choose on a screen you choose", 0, 292, W, 488);

        // screen
        LabUI.Label(card, "sk", "SCREEN", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 200, 18);
        for (int i = 0; i < ScreenNames.Length; i++)
        {
            int k = i;
            _screenChips[i] = LabUI.Chip(card, ScreenNames[i], 28 + i * 224f, LabUI.CardTop + 24f, 210, 42,
                                         LabTheme.Blue, () => { _screen = k; Refresh(); }, 15);
        }

        // sliders
        _vertLabel = LabUI.Label(card, "vk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 92f, 500, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 116f, 500, 20, 8f, 20000f, _verts, LabTheme.Blue,
                     v => { _verts = v; Refresh(); });

        _covLabel = LabUI.Label(card, "ck", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 152f, 500, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 176f, 500, 20, 1f, 100f, _coverage, LabTheme.Red,
                     v => { _coverage = v; Refresh(); });

        // results
        float rx = 580f, rw = (W - 56f - rx - 24f) / 2f;
        _vertRuns = Result(card, rx,             LabUI.CardTop + 24f, rw, "VERTEX STAGE RUNS", LabTheme.Blue, out _vertBar);
        _fragRuns = Result(card, rx + rw + 24f,  LabUI.CardTop + 24f, rw, "FRAGMENT STAGE RUNS", LabTheme.Red, out _fragBar);

        _ratio = LabUI.Label(card, "r", "", 30, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(rx, LabUI.CardTop + 206f, W - 56f - rx, 40);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(28, 372, W - 56, 92);

        Refresh();
    }

    Text Result(Transform card, float x, float y, float w, string kicker, Color c, out Image bar)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, y, w, 160);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 24, w - 44, 18);
        var t = LabUI.Label(box.transform, "v", "-", 40, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 50, w - 44, 52);
        LabUI.Box(box.transform, "track", LabTheme.Line).At(22, 120, w - 44, 10);
        bar = LabUI.Box(box.transform, "bar", c).At(22, 120, 10, 10);
        return t;
    }

    void Refresh()
    {
        for (int i = 0; i < _screenChips.Length; i++)
            if (_screenChips[i] != null) _screenChips[i].SetSelected(i == _screen);

        int verts = Mathf.RoundToInt(_verts);
        long frags = (long)(ScreenPixels[_screen] * (_coverage / 100f));

        _vertLabel.text = "MESH:  " + Pretty(verts) + " VERTICES";
        _covLabel.text  = "COVERS  " + Mathf.RoundToInt(_coverage) + "%  OF THE SCREEN";

        _vertRuns.text = Pretty(verts);
        _fragRuns.text = Pretty(frags);

        float w = ((RectTransform)_vertBar.transform.parent).sizeDelta.x - 44f;
        float share = frags <= 0 ? 0f : Mathf.Clamp01(verts / (float)frags);
        _vertBar.At(22, 120, Mathf.Max(6f, w * share), 10);
        _fragBar.At(22, 120, w, 10);

        long times = verts <= 0 ? 0 : frags / verts;
        _ratio.text = LabTheme.Tag(LabTheme.Amber) + Pretty(times) + " times more work</color>" +
                      LabTheme.Tag(LabTheme.InkDim) + "  in the fragment stage</color>";

        _verdict.text =
            "Which is why the advice is not \"write fast shaders\" but something much more specific: <b>anything that " +
            "can be worked out at the corners should be worked out at the corners.</b> A value that changes smoothly " +
            "across a triangle - a gradient, a fade by distance, a wind offset - can be computed " + Pretty(verts) +
            " times and interpolated for free, instead of " + Pretty(frags) + " times.\n\n" +
            "Drag the coverage slider to 100%. That is a full-screen effect, and it is why post-processing is priced " +
            "per pixel rather than per object.";
    }

    static string Pretty(long n)
    {
        if (n >= 1000000) return (n / 1000000f).ToString("0.#") + " M";
        if (n >= 1000)    return (n / 1000f).ToString("0.#") + " K";
        return n.ToString();
    }
}
