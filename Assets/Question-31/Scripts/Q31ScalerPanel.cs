using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the Canvas Scaler, with Unity's own scale-factor formula run live
/// against real device resolutions.
/// </summary>
public class Q31ScalerPanel : LabPanel
{
    public override string TabName { get { return "Canvas Scaler"; } }

    static readonly string[] DeviceName = { "Phone  1080 x 2400", "iPhone  1179 x 2556", "iPad  1620 x 2160", "Monitor  1920 x 1080", "Ultrawide  3440 x 1440" };
    static readonly float[]  DeviceW    = { 1080f, 1179f, 1620f, 1920f, 3440f };
    static readonly float[]  DeviceH    = { 2400f, 2556f, 2160f, 1080f, 1440f };

    const float RefW = 1920f, RefH = 1080f;

    readonly LabChip[] _chips = new LabChip[5];
    int _device = 0;
    float _match = 0.5f;

    Text _matchLabel, _scale, _effective, _verdict;
    Image _matchBar;

    protected override void Build()
    {
        BuildMode();
        BuildCalc();
        Refresh();
    }

    void BuildMode()
    {
        var card = LabUI.Card(Root, "M", "The three settings that answer most of \"it broke on a phone\"", 0, 0, W, 268);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;
        Setting(card, 28,                  cw, LabTheme.Green, "UI Scale Mode",
                "Scale With Screen Size",
                "The default is Constant Pixel Size, which means a 40-pixel button is 40 physical pixels on every " +
                "device - tiny on a dense phone screen. This one setting is most of the fix.");
        Setting(card, 28 + cw + 12f,       cw, LabTheme.Blue,  "Reference Resolution",
                "1920 x 1080",
                "The resolution you laid the UI out at. Everything is expressed relative to this, so it should match " +
                "what the designer actually worked in.");
        Setting(card, 28 + (cw + 12f) * 2, cw, LabTheme.Amber, "Match Width Or Height",
                "0.5",
                "0 follows the width only, 1 follows the height only. Phones vary wildly in aspect ratio, so 0.5 is " +
                "the safe middle - and it is worth understanding rather than copying.");
    }

    void Setting(Transform card, float x, float cw, Color c, string name, string value, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 168);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(22, 22, cw - 44, 18);
        LabUI.Label(box.transform, "v", value, 22, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 44, cw - 44, 30);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 82, cw - 44, 76);
    }

    void BuildCalc()
    {
        var card = LabUI.Card(Root, "C", "What that actually computes", 0, 292, W, 488);

        for (int i = 0; i < DeviceName.Length; i++)
        {
            int k = i;
            _chips[i] = LabUI.Chip(card, DeviceName[i], 28 + i * 224f, LabUI.CardTop, 212, 44,
                                   LabTheme.Blue, () => { _device = k; Refresh(); }, 15);
        }

        _matchLabel = LabUI.Label(card, "mk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 68f, 700, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 92f, 700, 24, 0f, 1f, _match, LabTheme.Amber,
                     v => { _match = v; Refresh(); });
        LabUI.Label(card, "m0", "0  -  width only", LabTheme.Caption, LabTheme.InkDim).At(28, LabUI.CardTop + 122f, 240, 18);
        LabUI.Label(card, "m1", "height only  -  1", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperRight)
            .At(488, LabUI.CardTop + 122f, 240, 18);

        LabUI.Label(card, "f",
            "scaleFactor  =  ( screenW / refW ) ^ (1 - match)   x   ( screenH / refH ) ^ match",
            18, LabTheme.Cyan).At(28, LabUI.CardTop + 158f, 700, 30);

        LabUI.Label(card, "sk", "SCALE FACTOR", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 204f, 340, 18);
        _scale = LabUI.Label(card, "s", "", 54, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 226f, 340, 66);

        LabUI.Label(card, "ek", "SO THE CANVAS BEHAVES AS IF IT WERE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(400, LabUI.CardTop + 204f, 400, 18);
        _effective = LabUI.Label(card, "e", "", 34, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(400, LabUI.CardTop + 228f, 400, 50);

        LabUI.Box(card, "mtr", LabTheme.Surface2).At(400, LabUI.CardTop + 288f, 328, 16);
        _matchBar = LabUI.Box(card, "mb", LabTheme.Amber).At(400, LabUI.CardTop + 288f, 8, 16);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(788, LabUI.CardTop + 60f, W - 844, 340);
    }

    void Refresh()
    {
        for (int i = 0; i < _chips.Length; i++) _chips[i].SetSelected(i == _device);

        float sw = DeviceW[_device], sh = DeviceH[_device];
        float scale = Mathf.Pow(sw / RefW, 1f - _match) * Mathf.Pow(sh / RefH, _match);

        _matchLabel.text = "MATCH   " + _match.ToString("0.00");
        _matchBar.At(400, LabUI.CardTop + 288f, Mathf.Max(8f, 328f * _match), 16);

        _scale.text = scale.ToString("0.000");
        _scale.color = scale > 0.85f && scale < 1.35f ? LabTheme.Green
                     : scale > 0.6f  && scale < 1.8f  ? LabTheme.Amber
                                                      : LabTheme.Red;

        float ew = sw / scale, eh = sh / scale;
        _effective.text = Mathf.RoundToInt(ew) + " x " + Mathf.RoundToInt(eh);

        // What the two extremes would give, so the trade-off is visible.
        float atZero = sw / RefW;
        float atOne  = sh / RefH;

        _verdict.text =
            "<b>What the slider is really choosing</b>\n\n" +
            "At match 0 the scale would be " + atZero.ToString("0.000") + " - the canvas follows the width, so " +
            "everything keeps its horizontal proportions and the extra or missing height simply appears at the top " +
            "and bottom.\n\n" +
            "At match 1 it would be " + atOne.ToString("0.000") + " - it follows the height instead.\n\n" +
            "On this device those two differ by " + (Mathf.Abs(atOne - atZero) * 100f).ToString("0") +
            "%. That gap is exactly the amount of trouble a wrong match value causes.\n\n" +
            (Mathf.Abs(atOne - atZero) > 0.6f
                ? LabTheme.Tag(LabTheme.Amber) + "<b>This is a tall screen, so the two ends disagree sharply.</b></color>  " +
                  "0.5 splits the difference, which is why it is the usual answer - but if your UI is anchored " +
                  "mainly to the sides, lean towards 0, and if it hangs off the top and bottom, lean towards 1."
                : LabTheme.Tag(LabTheme.Green) + "<b>Close to the reference shape, so the match hardly matters here.</b></color>  " +
                  "Which is precisely why testing only on your monitor tells you nothing - pick a tall phone above " +
                  "and drag the slider again.");
    }
}
