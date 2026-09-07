using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - spatial blend, and the two rolloff curves compared over distance.
/// </summary>
public class Q47SpatialPanel : LabPanel
{
    public override string TabName { get { return "3D sound"; } }

    float _blend = 1f;
    float _distance = 12f;
    float _min = 1f, _max = 50f;

    Text _blendLabel, _distLabel, _logValue, _linValue, _verdict;
    Image _logBar, _linBar;

    protected override void Build()
    {
        BuildBlend();
        BuildRolloff();
        Refresh();
    }

    void BuildBlend()
    {
        var card = LabUI.Card(Root, "B", "The single most common 3D audio bug", 0, 0, W, 300);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "\"The sound is not coming from the right direction.\"  <b>Spatial Blend is at 0.</b>",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 760, 40);

        LabUI.Label(card, "b",
            "It defaults to <b>0</b>, which means 2D: the clip plays at the same volume in both ears wherever the " +
            "listener is. That is correct for UI clicks and music, and completely wrong for a footstep.\n\n" +
            "Set it to <b>1</b> for anything that exists in the world. There is no third answer worth having - " +
            "values in between exist for blending a stereo music bed towards a position, which is a deliberate " +
            "effect rather than a setting to tune.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 48f, 760, 140);

        _blendLabel = LabUI.Label(card, "bk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 190f, 760, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 214f, 760, 22, 0f, 1f, _blend, LabTheme.Cyan,
                     v => { _blend = v; Refresh(); });

        LabUI.Label(card, "n",
            "<b>And the other half: Volume Rolloff.</b>\n\n" +
            "It decides how fast the sound fades with distance, between Min Distance - inside which it is at full " +
            "volume - and Max Distance, beyond which it is inaudible.\n\n" +
            "<b>Logarithmic</b> is the physically honest one and sounds natural. <b>Linear</b> is easier to reason " +
            "about and easier to keep out of a mix. <b>Custom</b> is a curve you draw, and it is what shipped games " +
            "usually end up with, because it lets you make a sound audible exactly as far as the design needs and no " +
            "further.",
            LabTheme.Body, LabTheme.InkMid).At(848, LabUI.CardTop, W - 904, 220);
    }

    void BuildRolloff()
    {
        var card = LabUI.Card(Root, "R", "The two curves, at a distance you choose", 0, 324, W, 456);

        _distLabel = LabUI.Label(card, "dk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 620, 24, 0.5f, 60f, _distance, LabTheme.Blue,
                     v => { _distance = v; Refresh(); });

        LabUI.Label(card, "mk", "MIN DISTANCE  1 m       MAX DISTANCE  50 m", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 62f, 620, 18);

        LabUI.Label(card, "lk", "LOGARITHMIC", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 106f, 620, 18);
        _logValue = LabUI.Label(card, "lv", "", 46, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 128f, 300, 58);
        LabUI.Box(card, "lt", LabTheme.Surface2).At(28, LabUI.CardTop + 192f, 620, 22);
        _logBar = LabUI.Box(card, "lb", LabTheme.Green).At(28, LabUI.CardTop + 192f, 10, 22);

        LabUI.Label(card, "nk", "LINEAR", LabTheme.Caption, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 232f, 620, 18);
        _linValue = LabUI.Label(card, "nv", "", 46, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 254f, 300, 58);
        LabUI.Box(card, "nt", LabTheme.Surface2).At(28, LabUI.CardTop + 318f, 620, 22);
        _linBar = LabUI.Box(card, "nb", LabTheme.Blue).At(28, LabUI.CardTop + 318f, 10, 22);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop + 106f, W - 756, 260);

        LabUI.Label(card, "p",
            "<b>One more thing worth pooling.</b>  Sounds that fire constantly - footsteps, impacts, bullet " +
            "casings - want a pool of AudioSources rather than an Instantiate per shot. It is question 35 again, and " +
            "audio is one of the places it matters most, because a single burst can ask for a dozen at once.",
            LabTheme.Body, LabTheme.InkMid).At(700, LabUI.CardTop, W - 756, 94);
    }

    void Refresh()
    {
        _blendLabel.text = "SPATIAL BLEND   " + _blend.ToString("0.00") +
                           (_blend < 0.05f ? "   -   2D, no direction at all" :
                            _blend > 0.95f ? "   -   fully 3D" : "   -   partly positioned");

        _distLabel.text = "LISTENER DISTANCE   " + _distance.ToString("0.0") + " m";

        float d = Mathf.Clamp(_distance, _min, _max);
        float log = _min / d;                                   // Unity's logarithmic shape
        float lin = Mathf.Clamp01(1f - (d - _min) / (_max - _min));

        // Spatial blend scales how much of the 3D attenuation applies at all.
        log = Mathf.Lerp(1f, log, _blend);
        lin = Mathf.Lerp(1f, lin, _blend);

        _logValue.text = (log * 100f).ToString("0") + "%";
        _linValue.text = (lin * 100f).ToString("0") + "%";
        _logBar.At(28, LabUI.CardTop + 192f, Mathf.Max(10f, 620f * log), 22);
        _linBar.At(28, LabUI.CardTop + 318f, Mathf.Max(10f, 620f * lin), 22);

        _verdict.text = _blend < 0.05f
            ? LabTheme.Tag(LabTheme.Red) + "<b>Spatial Blend is 0, so distance does nothing.</b></color>\n\n" +
              "Both curves read full volume at any distance, because the source is not being positioned at all. " +
              "This is what \"the sound does not fade\" looks like, and it is one checkbox away from being right."
            : "At " + _distance.ToString("0.0") + " m the logarithmic curve is at " + (log * 100f).ToString("0") +
              "% and the linear one at " + (lin * 100f).ToString("0") + "%.\n\n" +
              "Notice how quickly logarithmic drops early on - halve the distance and you roughly double the " +
              "volume, which is what real sound does. Linear fades evenly, which is less realistic and much easier " +
              "to keep out of the way of dialogue.\n\n" +
              "Push the distance slider from 1 to 10 and watch the gap between them open up. That gap is why " +
              "picking a curve is a mix decision rather than a technical one.";
    }
}
