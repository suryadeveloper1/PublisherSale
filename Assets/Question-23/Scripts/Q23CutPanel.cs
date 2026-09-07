using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the three cuts that actually work, with the channel-packing one
/// worked out live.
/// </summary>
public class Q23CutPanel : LabPanel
{
    public override string TabName { get { return "Three real cuts"; } }

    int _masks = 3;
    bool _packed;
    Text _samples, _saving, _packLabel;
    LabChip _packChip;

    protected override void Build()
    {
        BuildThree();
        BuildPacking();
    }

    void BuildThree()
    {
        var card = LabUI.Card(Root, "T", "Three cuts, in the order they pay", 0, 0, W, 336);

        float cw = (W - 56f - 24f) / 3f;
        Cut(card, 28,                  cw, LabTheme.Blue, "1", "Move work to the vertex stage",
            "The biggest single win, and free: the picture does not change. Anything that interpolates cleanly gets " +
            "computed a couple of thousand times instead of a couple of million.",
            "A distance fade computed per vertex looks identical to one computed per pixel.");
        Cut(card, 28 + cw + 12f,       cw, LabTheme.Amber, "2", "Count your texture samples",
            "Each sample is a trip to memory, and on a mobile GPU memory bandwidth is the wall you hit first - long " +
            "before you run out of arithmetic.",
            "Three greyscale masks in three textures is three samples. In one texture it is one.");
        Cut(card, 28 + (cw + 12f) * 2, cw, LabTheme.Red, "3", "Avoid branches and loops",
            "A GPU runs many pixels in lockstep. When they disagree about an if, it runs both sides and throws one " +
            "away - so the branch costs the sum, not the cheaper half.",
            "step() and lerp() are usually cheaper than the if they replace.");
    }

    void Cut(Transform card, float x, float cw, Color c, string num, string head, string body, string example)
    {
        var box = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 34, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 40, 42);
        LabUI.Label(box.transform, "h", head, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(62, 24, cw - 84, 30);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 74, cw - 44, 106);
        LabUI.Hairline(box.transform, 22, 182, cw - 44);
        LabUI.Label(box.transform, "e", example, LabTheme.Caption, LabTheme.InkDim).At(22, 192, cw - 44, 32);
    }

    // ---- Packing, worked out --------------------------------------------------
    void BuildPacking()
    {
        var card = LabUI.Card(Root, "P", "Channel packing, worked out", 0, 360, W, 420);

        LabUI.Label(card, "b",
            "A greyscale mask only needs one channel, but a texture has four. So three separate masks - metallic, " +
            "roughness, occlusion - can live in the R, G and B of one texture, and cost one sample instead of three.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 660, 74);

        _packLabel = LabUI.Label(card, "mk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 88f, 500, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 112f, 500, 20, 1f, 8f, _masks, LabTheme.Amber,
                     v => { _masks = Mathf.RoundToInt(v); Refresh(); });

        _packChip = LabUI.Chip(card, "Pack them into RGBA", 28, LabUI.CardTop + 152f, 250, 42, LabTheme.Green, TogglePack, 16);

        _samples = LabUI.Label(card, "s", "", 44, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(560, LabUI.CardTop + 88f, 320, 56);
        LabUI.Label(card, "sk", "TEXTURE SAMPLES PER PIXEL", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(560, LabUI.CardTop + 66f, 320, 18);

        _saving = LabUI.Label(card, "sv", "", LabTheme.Body, LabTheme.InkMid)
            .At(560, LabUI.CardTop + 150f, W - 616, 100);

        LabUI.Hairline(card, 28, 336, W - 56);
        LabUI.Label(card, "code",
            "<color=#97A6BE>// three textures, three trips to memory</color>\n" +
            "float m = tex2D(_Metal, uv).r;   float r = tex2D(_Rough, uv).r;   float o = tex2D(_AO, uv).r;\n\n" +
            "<color=#4ADE80>// one texture, one trip</color>\n" +
            "float3 mro = tex2D(_MRO, uv).rgb;   <color=#97A6BE>// m = mro.r, r = mro.g, o = mro.b</color>",
            16, LabTheme.InkMid).At(28, 352, W - 56, 60);

        Refresh();
    }

    void TogglePack()
    {
        _packed = !_packed;
        Refresh();
    }

    void Refresh()
    {
        _packChip.SetSelected(_packed);
        _packLabel.text = _masks + " GREYSCALE MASK" + (_masks == 1 ? "" : "S") + " ON THIS MATERIAL";

        int packed = Mathf.CeilToInt(_masks / 4f);
        int n = _packed ? packed : _masks;

        _samples.text  = n.ToString();
        _samples.color = _packed ? LabTheme.Green : LabTheme.Red;

        if (!_packed)
        {
            _saving.text = "One texture each, so one sample each. At 1080p that is " +
                           Pretty((long)_masks * 1920 * 1080) + " memory fetches for this material alone, every frame " +
                           "it fills the screen.";
        }
        else
        {
            int saved = _masks - packed;
            _saving.text = saved <= 0
                ? "One mask fits in one channel either way, so packing buys nothing here. Packing pays from two masks up."
                : LabTheme.Tag(LabTheme.Green) + "<b>" + saved + " fewer sample" + (saved == 1 ? "" : "s") +
                  " per pixel.</b></color>  " + _masks + " masks into " + packed + " texture" + (packed == 1 ? "" : "s") +
                  " - the same data, the same look, " + Pretty((long)saved * 1920 * 1080) +
                  " fetches a frame that no longer happen.";
        }
    }

    static string Pretty(long n)
    {
        if (n >= 1000000) return (n / 1000000f).ToString("0.#") + " million";
        if (n >= 1000)    return (n / 1000f).ToString("0.#") + "K";
        return n.ToString();
    }
}
