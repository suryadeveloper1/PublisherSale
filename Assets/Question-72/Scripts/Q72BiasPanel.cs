using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the two artefacts, live. Both sliders drive a real light in a
/// real scene, so what appears on the view is the actual result.
/// </summary>
public class Q72BiasPanel : LabPanel
{
    public override string TabName { get { return "Two ends of one slider"; } }

    const float ViewW = 640f, ViewH = 380f;

    Q72Rig _rig;
    RawImage _view;
    Text _biasLabel, _normalLabel, _verdict;
    LabChip _hard, _soft, _off;

    float _bias = 0.05f, _normal = 0.4f;

    protected override void Build()
    {
        BuildLive();
        BuildTable();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "One light, one floor, and the slider that causes both problems", 0, 0, W, 540);
        LabUI.CardNote(card, "a real light in a real scene, rendered live");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, ViewW + 8f, ViewH + 8f);
        _view = LabUI.NewRect(frame.transform, "View").At(4, 4, ViewW, ViewH).gameObject.AddComponent<RawImage>();

        float x = 28f + ViewW + 40f;
        float cw = W - 28f - x;

        _biasLabel = LabUI.Label(card, "bl", "", LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(x, 84, cw, 18);
        LabUI.Slider(card, x, 108, cw, 22, 0f, 0.35f, _bias, LabTheme.Amber,
                     v => { _bias = v; Push(); });

        _normalLabel = LabUI.Label(card, "nl", "", LabTheme.Caption, LabTheme.InkDim,
                                   TextAnchor.UpperLeft, FontStyle.Bold).At(x, 146, cw, 18);
        LabUI.Slider(card, x, 170, cw, 22, 0f, 2f, _normal, LabTheme.Cyan,
                     v => { _normal = v; Push(); });

        _hard = LabUI.Chip(card, "Hard", x,          212, 130, 40, LabTheme.Green, () => Shadows(LightShadows.Hard), 16);
        _soft = LabUI.Chip(card, "Soft", x + 142f,   212, 130, 40, LabTheme.Blue,  () => Shadows(LightShadows.Soft), 16);
        _off  = LabUI.Chip(card, "None", x + 284f,   212, 130, 40, LabTheme.InkDim, () => Shadows(LightShadows.None), 16);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(x, 268, cw, 130);

        LabUI.Label(card, "n",
            "<b>Drag the top slider to zero.</b>  Stripes appear across the floor - the surface deciding it is in " +
            "its own shadow, because the depth picture the light took is not precise enough to say otherwise. That " +
            "is <b>shadow acne</b>.\n\n" +
            "<b>Now drag it to the far end.</b>  The stripes go, and the shadows detach and slide away from the " +
            "objects casting them. That is <b>peter-panning</b>, and it is the same slider.\n\n" +
            "The second slider is <b>Normal Bias</b>, which pushes along the surface's own facing rather than " +
            "towards the light - so it fixes acne with far less detaching. That is why the practical answer is a " +
            "small depth bias and normal bias doing the work.",
            LabTheme.Body, LabTheme.InkMid).At(x, 404, cw, 124);
    }

    public override void OnShow()
    {
        if (_rig != null) return;
        _rig = Q72Rig.Build();
        _view.texture = _rig.RT;
        Push();
        Shadows(LightShadows.Hard);
    }

    void Shadows(LightShadows s)
    {
        if (_rig == null) return;
        _rig.SetShadows(s);
        _hard.SetSelected(s == LightShadows.Hard);
        _soft.SetSelected(s == LightShadows.Soft);
        _off.SetSelected(s == LightShadows.None);
    }

    void Push()
    {
        _biasLabel.text   = "DEPTH BIAS  " + _bias.ToString("0.00");
        _normalLabel.text = "NORMAL BIAS  " + _normal.ToString("0.00");
        if (_rig != null) _rig.SetBias(_bias, _normal);

        _verdict.text =
            _bias < 0.02f && _normal < 0.2f
            ? LabTheme.Tag(LabTheme.Red) + "<b>Heading for acne.</b></color>  With almost no bias the floor tests " +
              "itself against a depth value that is not precise enough, decides it is behind itself, and shades " +
              "itself as though it were in shadow. Look along the floor towards the light."
            : _bias > 0.16f
            ? LabTheme.Tag(LabTheme.Amber) + "<b>Heading for peter-panning.</b></color>  The bias has pushed the " +
              "shadow so far back that it has come away from the object. The character now floats above their own " +
              "shadow - the classic symptom of over-correcting the first problem."
            : LabTheme.Tag(LabTheme.Green) + "<b>Somewhere sensible.</b></color>  Small depth bias, with normal " +
              "bias doing most of the work. That is the shape of the answer: normal bias moves along the surface's " +
              "own facing, so it removes acne without detaching the shadow.";
    }

    public void Teardown()
    {
        if (_rig == null) return;
        Object.Destroy(_rig.gameObject);
        _rig = null;
    }

    // ---- Four symptoms -----------------------------------------------------
    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four symptoms, and what each one actually is", 0, 564, W, 216);

        LabUI.Label(card, "h1", "SYMPTOM", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 56, 320, 18);
        LabUI.Label(card, "h2", "WHY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(368, 56, 620, 18);
        LabUI.Label(card, "h3", "FIX", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(1008, 56, W - 1064, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 90,  LabTheme.Red,    "Stripes on flat walls",
            "The depth picture is too coarse, so the surface reads as hidden from itself.",
            "Raise depth bias a little - and prefer normal bias.");
        Row(card, 122, LabTheme.Amber,  "Shadow slid off the object",
            "Depth bias raised too far, pushing the shadow away.",
            "Lower it, and let normal bias do the work.");
        Row(card, 154, LabTheme.Violet, "Distant shadows blocky",
            "One shadow map stretched across 150 metres.",
            "Cut shadow distance - biggest and cheapest fix.");
        Row(card, 186, LabTheme.Blue,   "Shadow vanishes suddenly",
            "The object crossed outside shadow distance.",
            "Raise the distance, or bake that shadow.");
    }

    void Row(Transform card, float y, Color c, string symptom, string why, string fix)
    {
        LabUI.Box(card, "d", c).At(28, y + 3, 3, 20);
        LabUI.Label(card, "s", symptom, 16, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 320, 26);
        LabUI.Label(card, "w", why, 15, LabTheme.Ink,    TextAnchor.UpperLeft).At(368, y, 620, 26);
        LabUI.Label(card, "f", fix, 15, LabTheme.InkMid, TextAnchor.UpperLeft).At(1008, y, W - 1064, 26);
    }
}
