using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - why opaque gets to skip work and transparent does not, with a
/// real overdraw view: the layers below are genuinely stacked, so the picture
/// brightens the same way the Scene view's Overdraw mode does.
/// </summary>
public class Q24OverdrawPanel : LabPanel
{
    public override string TabName { get { return "Why it costs more"; } }

    const int MaxLayers = 8;

    readonly Image[] _layers = new Image[MaxLayers];
    int _count = 3;
    float _size = 60f;

    Text _layerLabel, _sizeLabel, _pixels, _verdict;

    protected override void Build()
    {
        BuildCompare();
        BuildOverdraw();
    }

    // ---- Opaque versus transparent ----------------------------------------
    void BuildCompare()
    {
        var card = LabUI.Card(Root, "C", "One of them is allowed to skip work", 0, 0, W, 336);

        float cw = (W - 56f - 24f) / 2f;

        var o = LabUI.Round(card, "O", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 240);
        LabUI.Box(o.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(o.transform, "h", "Opaque  -  front to back", 20, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        Strip(o.transform, 24, 62, cw - 48, new[] { "drawn", "skipped", "skipped" },
              new[] { LabTheme.Green, LabTheme.Line, LabTheme.Line });
        LabUI.Label(o.transform, "b",
            "The nearest surface writes its distance into the depth buffer. Everything behind it is rejected before " +
            "the fragment shader ever runs - that is early-Z, and it is why a crowded opaque scene costs less than " +
            "it looks like it should.",
            LabTheme.Body, LabTheme.InkMid).At(24, 128, cw - 48, 100);

        var t = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 240);
        LabUI.Box(t.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(t.transform, "h", "Transparent  -  back to front", 20, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        Strip(t.transform, 24, 62, cw - 48, new[] { "drawn", "drawn", "drawn" },
              new[] { LabTheme.Red, LabTheme.Red, LabTheme.Red });
        LabUI.Label(t.transform, "b",
            "Blending needs whatever is behind, so the far one has to be drawn first and nothing may write depth. " +
            "Every layer shades every pixel it covers. That repeat work is overdraw.",
            LabTheme.Body, LabTheme.InkMid).At(24, 128, cw - 48, 100);

        Row(card, 296, "Depth buffer", "written - so hidden pixels are rejected", "read, never written");
        Row(card, 316, "Sorted by", "material, so batching survives", "distance, so batching usually does not");
    }

    void Strip(Transform parent, float x, float y, float w, string[] labels, Color[] colours)
    {
        float bw = (w - 16f) / 3f;
        for (int i = 0; i < 3; i++)
        {
            var b = LabUI.Round(parent, "b", colours[i].A(0.22f), LabUI.ChipRadius).At(x + i * (bw + 8f), y, bw, 44);
            LabUI.Label(b.transform, "t", labels[i], 15, colours[i], TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
        }
    }

    void Row(Transform card, float y, string what, string opaque, string transparent)
    {
        float cw = (W - 56f - 24f) / 2f;
        LabUI.Label(card, "w", what, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 160, 18);
        LabUI.Label(card, "o", opaque, LabTheme.Caption, LabTheme.Green).At(196, y, cw - 168, 18);
        LabUI.Label(card, "t", transparent, LabTheme.Caption, LabTheme.Red).At(28 + cw + 24f, y, cw - 28, 18);
    }

    // ---- The overdraw view -------------------------------------------------
    void BuildOverdraw()
    {
        var card = LabUI.Card(Root, "O", "Overdraw, actually stacked", 0, 360, W, 420);
        LabUI.CardNote(card, "the whiter it gets, the more times that pixel was shaded");

        // The stack itself. These really are overlapping translucent quads.
        var stage = LabUI.Round(card, "Stage", LabTheme.Bg, LabUI.CardRadius).At(28, LabUI.CardTop, 620, 290);
        for (int i = 0; i < MaxLayers; i++)
        {
            var img = LabUI.Round(stage.transform, "L" + i, new Color(1f, 1f, 1f, 0.13f), LabUI.CardRadius);
            var rt = (RectTransform)img.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            _layers[i] = img;
        }

        _layerLabel = LabUI.Label(card, "lk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(680, LabUI.CardTop, 420, 18);
        LabUI.Slider(card, 680, LabUI.CardTop + 24f, 420, 20, 1f, MaxLayers, _count, LabTheme.Red,
                     v => { _count = Mathf.RoundToInt(v); Refresh(); });

        _sizeLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(680, LabUI.CardTop + 62f, 420, 18);
        LabUI.Slider(card, 680, LabUI.CardTop + 86f, 420, 20, 15f, 100f, _size, LabTheme.Amber,
                     v => { _size = v; Refresh(); });

        LabUI.Label(card, "pk", "PIXELS SHADED, AT 1080p", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(680, LabUI.CardTop + 128f, 420, 18);
        _pixels = LabUI.Label(card, "p", "", 44, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(680, LabUI.CardTop + 150f, 420, 56);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(680, LabUI.CardTop + 212f, W - 736, 130);

        Refresh();
    }

    void Refresh()
    {
        _layerLabel.text = _count + " TRANSPARENT LAYER" + (_count == 1 ? "" : "S");
        _sizeLabel.text  = "EACH COVERS  " + Mathf.RoundToInt(_size) + "%  OF THE SCREEN";

        for (int i = 0; i < MaxLayers; i++)
        {
            bool on = i < _count;
            _layers[i].gameObject.SetActive(on);
            if (!on) continue;
            var rt = (RectTransform)_layers[i].transform;
            float s = _size / 100f;
            rt.sizeDelta = new Vector2(600f * s, 270f * s);
            // a small stagger, so the overlap is visible rather than perfectly aligned
            float t = _count == 1 ? 0f : (i / (float)(_count - 1)) - 0.5f;
            rt.anchoredPosition = new Vector2(t * 90f, -t * 40f);
        }

        long screen = 1920L * 1080L;
        long shaded = (long)(screen * (_size / 100f) * _count);

        _pixels.text = Pretty(shaded);
        _pixels.color = shaded > screen * 2 ? LabTheme.Red : shaded > screen ? LabTheme.Amber : LabTheme.Green;

        float times = shaded / (float)screen;
        _verdict.text =
            "That is <b>" + times.ToString("0.0") + " screens</b> of shading for one screen of picture.\n\n" +
            (times >= 2f
                ? "On a mobile GPU this is the number that decides your frame rate. Fill rate - pixels per second - " +
                  "is the wall, and full-screen fog or a few large smoke particles reach it on their own.\n\n" +
                  "The two fixes are unglamorous and they work: make the particles smaller, and use fewer of them. " +
                  "The cost comes from area covered, not from the particle count."
                : "Comfortable. Notice that the count of objects barely matters - what matters is how much of the " +
                  "screen they cover, and how many of them stack on the same pixel.\n\n" +
                  "Push the layer slider up and watch the number rather than the picture.");
    }

    static string Pretty(long n)
    {
        if (n >= 1000000) return (n / 1000000f).ToString("0.#") + " M";
        if (n >= 1000)    return (n / 1000f).ToString("0.#") + " K";
        return n.ToString();
    }
}
