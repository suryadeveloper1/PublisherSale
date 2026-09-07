using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - depth precision, computed. Drag the near and far planes and read
/// how far apart two surfaces have to be before the depth buffer can tell them
/// apart at a given distance.
/// </summary>
public class Q26PrecisionPanel : LabPanel
{
    public override string TabName { get { return "Where the precision goes"; } }

    static readonly float[] Distances = { 10f, 50f, 100f, 500f };

    float _near = 0.01f;
    float _far  = 1000f;
    int   _bits = 24;
    int   _at   = 2;                 // 100 m

    readonly LabChip[] _atChips = new LabChip[4];
    LabChip _bitChip;
    Text _nearLabel, _farLabel, _gap, _ratio, _verdict, _bandLabel;
    Image _bandFill;

    protected override void Build()
    {
        BuildControls();
        BuildResult();
        Refresh();
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "C", "Two camera numbers decide the whole thing", 0, 0, W, 336);

        _nearLabel = LabUI.Label(card, "nk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 560, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 26f, 560, 22, 0.01f, 1f, _near, LabTheme.Green,
                     v => { _near = v; Refresh(); });

        _farLabel = LabUI.Label(card, "fk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 68f, 560, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 94f, 560, 22, 50f, 5000f, _far, LabTheme.Amber,
                     v => { _far = v; Refresh(); });

        LabUI.Label(card, "ak", "MEASURE THE GAP AT", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 140f, 560, 18);
        for (int i = 0; i < Distances.Length; i++)
        {
            int k = i;
            _atChips[i] = LabUI.Chip(card, Distances[i] + " m", 28 + i * 144f, LabUI.CardTop + 164f, 132, 42,
                                     LabTheme.Blue, () => { _at = k; Refresh(); }, 16);
        }

        _bitChip = LabUI.Chip(card, "16-bit depth buffer", 640, LabUI.CardTop + 164f, 230, 42, LabTheme.Red,
                              () => { _bits = _bits == 24 ? 16 : 24; Refresh(); }, 15);

        LabUI.Label(card, "b",
            "<b>Depth is not stored linearly.</b>  The projection matrix squeezes the whole visible range into one " +
            "number between 0 and 1, and it spends that number unevenly - almost all of it close to the camera.\n\n" +
            "How unevenly is set by a single ratio: <b>far divided by near</b>. Which is why raising the near plane " +
            "is such an outsized fix, and why lowering the far plane - the thing people reach for first - barely " +
            "moves anything at all.\n\n" +
            "Try it: halve the far plane and watch the number below. Then raise the near plane a little.",
            LabTheme.Body, LabTheme.InkMid).At(920, LabUI.CardTop, W - 976, 240);
    }

    void BuildResult()
    {
        var card = LabUI.Card(Root, "R", "The smallest gap the depth buffer can still resolve", 0, 360, W, 420);

        LabUI.Label(card, "gk", "TWO SURFACES CLOSER THAN THIS WILL FLICKER", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 620, 18);
        _gap = LabUI.Label(card, "g", "", 68, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 22f, 620, 84);

        _ratio = LabUI.Label(card, "r", "", 20, LabTheme.InkMid).At(28, LabUI.CardTop + 112f, 620, 56);

        _bandLabel = LabUI.Label(card, "bk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, 254, 900, 18);
        LabUI.Box(card, "track", LabTheme.Surface2).At(28, 278, 900, 26);
        _bandFill = LabUI.Box(card, "fill", LabTheme.Green).At(28, 278, 10, 26);
        LabUI.Label(card, "bs", "near plane", LabTheme.Caption, LabTheme.InkDim).At(28, 308, 300, 18);
        LabUI.Label(card, "be", "far plane", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperRight).At(628, 308, 300, 18);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(960, LabUI.CardTop, W - 1016, 340);
    }

    void Refresh()
    {
        for (int i = 0; i < _atChips.Length; i++) _atChips[i].SetSelected(i == _at);
        _bitChip.SetSelected(_bits == 16);
        _bitChip.SetText(_bits == 16 ? "16-bit depth buffer" : "24-bit depth buffer");

        float n = _near, f = _far, z = Distances[_at];
        _nearLabel.text = "NEAR PLANE   " + n.ToString("0.00") + " m";
        _farLabel.text  = "FAR PLANE   " + f.ToString("0") + " m";

        // d(z) = f/(f-n) * (1 - n/z), so dd/dz = f*n / ((f-n) * z^2).
        // One step of the buffer therefore covers this much distance at z:
        float steps = Mathf.Pow(2f, _bits) - 1f;
        float gap = (f - n) * z * z / (f * n * steps);

        _gap.text = gap < 0.01f ? (gap * 1000f).ToString("0.0") + " mm"
                  : gap < 1f    ? (gap * 100f).ToString("0.0") + " cm"
                                : gap.ToString("0.00") + " m";
        _gap.color = gap > 0.05f ? LabTheme.Red : gap > 0.005f ? LabTheme.Amber : LabTheme.Green;

        _ratio.text = "at " + z + " m, with far / near = " + (f / n).ToString("0") +
                      "\nand a " + _bits + "-bit depth buffer";

        // Where does the first half of the depth range run out?
        // d(z) = 0.5  ->  z = 2fn / (f + n)
        float half = 2f * f * n / (f + n);
        _bandLabel.text = "HALF OF THE ENTIRE DEPTH RANGE IS USED UP BY  " + half.ToString("0.00") + " m";
        float frac = Mathf.Clamp01(Mathf.Log10(half / n) / Mathf.Max(0.001f, Mathf.Log10(f / n)));
        _bandFill.At(28, 278, Mathf.Max(8f, 900f * frac), 26);
        _bandFill.color = frac < 0.25f ? LabTheme.Red : frac < 0.5f ? LabTheme.Amber : LabTheme.Green;

        // Compare the two moves the interviewer is really asking about.
        float gapIfNearRaised = (f - 0.3f) * z * z / (f * 0.3f * steps);
        float gapIfFarHalved  = (f * 0.5f - n) * z * z / (f * 0.5f * n * steps);

        _verdict.text =
            "<b>The two moves, side by side</b>\n\n" +
            LabTheme.Tag(LabTheme.Green) + "Raise near to 0.30 m</color>   ->   " + Fmt(gapIfNearRaised) + "\n" +
            LabTheme.Tag(LabTheme.Amber) + "Halve the far plane</color>   ->   " + Fmt(gapIfFarHalved) + "\n\n" +
            "Both from the same starting point. Raising the near plane is worth an order of magnitude; halving the " +
            "far plane is worth almost nothing, because near sits in the denominator and far very nearly cancels " +
            "itself out.\n\n" +
            LabTheme.Tag(LabTheme.InkDim) +
            "One honest caveat: on most platforms Unity uses a reversed floating-point depth buffer, which spreads " +
            "precision far better than this fixed-point arithmetic suggests. The absolute numbers here are the " +
            "textbook case. The ratio, and which lever moves it, are the same either way.</color>";
    }

    static string Fmt(float m)
    {
        if (m < 0.01f) return (m * 1000f).ToString("0.0") + " mm";
        if (m < 1f)    return (m * 100f).ToString("0.0") + " cm";
        return m.ToString("0.00") + " m";
    }
}
