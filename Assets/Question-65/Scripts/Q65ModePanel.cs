using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the three modes, and what each one lets the GPU skip.
/// </summary>
public class Q65ModePanel : LabPanel
{
    public override string TabName { get { return "What the GPU may skip"; } }

    static readonly string[] ModeName = { "Opaque", "Alpha Clip", "Alpha Blend" };

    int _mode;
    int _layers = 4;
    float _coverage = 60f;

    readonly LabChip[] _chips = new LabChip[3];
    readonly Image[] _cells = new Image[4];
    readonly Text[] _cellLabels = new Text[4];
    Text _layerLabel, _covLabel, _work, _verdict;

    protected override void Build()
    {
        BuildModes();
        BuildCost();
        Refresh();
    }

    void BuildModes()
    {
        var card = LabUI.Card(Root, "M", "Four layers of the same object, stacked over one pixel", 0, 0, W, 396);

        for (int i = 0; i < 3; i++)
        {
            int k = i;
            _chips[i] = LabUI.Chip(card, ModeName[i], 28 + i * 232f, LabUI.CardTop, 220, 46,
                                   i == 0 ? LabTheme.Green : i == 1 ? LabTheme.Amber : LabTheme.Red,
                                   () => { _mode = k; Refresh(); }, 17);
        }

        float cw = 240f;
        for (int i = 0; i < 4; i++)
        {
            var box = LabUI.Round(card, "C" + i, LabTheme.Surface2, LabUI.CardRadius)
                .At(28 + i * (cw + 16f), LabUI.CardTop + 70f, cw, 130);
            _cells[i] = box;
            LabUI.Label(box.transform, "d", "layer " + (i + 1) + (i == 0 ? "  (nearest)" : ""),
                        LabTheme.Caption, LabTheme.InkDim).At(20, 18, cw - 40, 20);
            _cellLabels[i] = LabUI.Label(box.transform, "t", "", 20, LabTheme.Ink,
                                         TextAnchor.UpperLeft, FontStyle.Bold).At(20, 48, cw - 40, 60);
        }

        LabUI.Label(card, "b",
            "<b>The whole difference is whether the GPU can know in advance that a pixel will be hidden.</b>\n\n" +
            "Opaque writes depth first, so the three layers behind never run a fragment shader at all.\n\n" +
            "Alpha Clip decides inside the shader, so the shader has to run before anything can be skipped - which " +
            "means the early depth test cannot do its job.\n\n" +
            "Alpha Blend has to read what is behind, so nothing can be skipped and nothing writes depth. Every " +
            "layer shades every pixel.",
            LabTheme.Body, LabTheme.InkMid).At(1060, LabUI.CardTop, W - 1116, 300);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 288, 1000, 96);
    }

    void BuildCost()
    {
        var card = LabUI.Card(Root, "C", "And what that costs, in pixels shaded", 0, 420, W, 360);

        _layerLabel = LabUI.Label(card, "lk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 620, 22, 1f, 10f, _layers, LabTheme.Blue,
                     v => { _layers = Mathf.RoundToInt(v); Refresh(); });

        _covLabel = LabUI.Label(card, "ck", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 62f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 86f, 620, 22, 5f, 100f, _coverage, LabTheme.Amber,
                     v => { _coverage = v; Refresh(); });

        LabUI.Label(card, "wk", "PIXELS SHADED, AT 1080p", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(700, LabUI.CardTop, 400, 18);
        _work = LabUI.Label(card, "w", "", 58, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700, LabUI.CardTop + 22f, 400, 72);

        LabUI.Label(card, "n",
            "<b>The two fixes that actually work on mobile, and neither is clever.</b>\n\n" +
            "<b>Make the quad smaller.</b>  A leaf card that hugs the leaf rather than being a generous square is " +
            "the single biggest saving in a foliage scene - most of the cost is the empty corners.\n\n" +
            "<b>Reduce screen area.</b>  Full-screen smoke is the most expensive effect in any mobile game. Smaller " +
            "particles beat fewer particles, because area goes with the square.\n\n" +
            "And in UI: an Image at alpha 0 is still being drawn. Disable the component, not just the alpha.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 130f, 640, 190);

        LabUI.Label(card, "s",
            "<b>And the sorting problem, since it always comes up next.</b>\n\n" +
            "Opaque draws front to back so depth can save work. Transparent has to draw back to front, or the " +
            "blending is wrong.\n\n" +
            "And that sort is <b>per object</b>, using the distance to its centre - not per pixel. So two " +
            "transparent objects intersecting have no correct order, and the whole thing flips as the camera " +
            "moves.\n\n" +
            "There is no clean fix. In practice you split the mesh, or set a Sorting Order by hand - which is " +
            "managing the symptom, and worth saying so.",
            LabTheme.Body, LabTheme.InkMid).At(700, LabUI.CardTop + 110f, W - 756, 220);
    }

    void Refresh()
    {
        for (int i = 0; i < 3; i++) _chips[i].SetSelected(i == _mode);

        Color c = _mode == 0 ? LabTheme.Green : _mode == 1 ? LabTheme.Amber : LabTheme.Red;

        for (int i = 0; i < 4; i++)
        {
            bool shaded = _mode != 0 || i == 0;
            _cells[i].color = shaded ? c.A(0.16f) : LabTheme.Surface2;
            _cellLabels[i].text = shaded ? "shader runs" : "skipped";
            _cellLabels[i].color = shaded ? c : LabTheme.InkDim;
        }

        _layerLabel.text = _layers + " LAYERS OVER THE SAME PIXELS";
        _covLabel.text = "EACH COVERING " + Mathf.RoundToInt(_coverage) + "% OF THE SCREEN";

        long screen = 1920L * 1080L;
        float per = _coverage / 100f;
        long shaded2 = _mode == 0
            ? (long)(screen * per)                       // depth rejects everything behind
            : (long)(screen * per * _layers);

        _work.text = Pretty(shaded2);
        _work.color = shaded2 > screen * 3 ? LabTheme.Red : shaded2 > screen ? LabTheme.Amber : LabTheme.Green;

        _verdict.text = _mode == 0
            ? LabTheme.Tag(LabTheme.Green) + "<b>Three of the four are skipped entirely.</b></color>  The nearest " +
              "surface writes its depth, and everything behind it is rejected before its fragment shader runs. " +
              "This is why a crowded opaque scene costs far less than it looks like it should."
            : _mode == 1
            ? LabTheme.Tag(LabTheme.Amber) + "<b>All four run, because the shader is what decides.</b></color>  " +
              "clip() happens inside the fragment shader, so the shader has to execute before the GPU can know " +
              "whether the pixel survives. The early depth test has nothing to work with."
            : LabTheme.Tag(LabTheme.Red) + "<b>All four run, and none of them writes depth.</b></color>  Blending " +
              "needs whatever is behind, so nothing can be rejected and nothing can be recorded. Every layer shades " +
              "every pixel it covers - which is overdraw, and on mobile it is the frame rate.";
    }

    static string Pretty(long n)
    {
        if (n >= 1000000) return (n / 1000000f).ToString("0.#") + " M";
        if (n >= 1000)    return (n / 1000f).ToString("0.#") + "K";
        return n.ToString();
    }
}
