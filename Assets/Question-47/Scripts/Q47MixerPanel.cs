using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the mixer structure, and the slider conversion that catches
/// almost everybody. The arithmetic is live.
/// </summary>
public class Q47MixerPanel : LabPanel
{
    public override string TabName { get { return "Mixer, and the slider"; } }

    float _slider = 0.5f;
    Text _sliderLabel, _correct, _naive, _verdict;
    Image _correctBar, _naiveBar;

    protected override void Build()
    {
        BuildStructure();
        BuildSlider();
        Refresh();
    }

    void BuildStructure()
    {
        var card = LabUI.Card(Root, "S", "One mixer, three groups, and every AudioSource pointed at one of them", 0, 0, W, 336);

        string[] groups = { "Music", "SFX", "Voice" };
        Color[] cols = { LabTheme.Violet, LabTheme.Amber, LabTheme.Cyan };

        float gw = 300f;
        for (int i = 0; i < 3; i++)
        {
            float x = 28 + i * (gw + 24f);
            var box = LabUI.Round(card, "G", cols[i].A(0.12f), LabUI.CardRadius).At(x, LabUI.CardTop, gw, 100);
            LabUI.Box(box.transform, "acc", cols[i]).At(0, 0, gw, 3);
            LabUI.Label(box.transform, "n", groups[i], 22, cols[i],
                        TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
            LabUI.Box(card, "w", LabTheme.Line).At(x + gw * 0.5f, LabUI.CardTop + 104f, 2, 40);
        }

        var master = LabUI.Round(card, "M", LabTheme.Green.A(0.14f), LabUI.CardRadius)
            .At(28, LabUI.CardTop + 148f, gw * 3f + 48f, 76);
        LabUI.Box(master.transform, "acc", LabTheme.Green).At(0, 0, gw * 3f + 48f, 3);
        LabUI.Label(master.transform, "n", "Master   -   one slider moves everything", 21, LabTheme.Green,
                    TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        LabUI.Label(card, "b",
            "<b>Every AudioSource's Output has to point at a group.</b>  Left on None, it bypasses the mixer " +
            "entirely - which is the actual reason a settings slider \"does not work\" on some sounds and works on " +
            "others.\n\n" +
            "Once the routing is right, a settings menu is three sliders on three exposed parameters, and " +
            "<b>Snapshots</b> give you ducking and muffling for free: one snapshot for normal, one for \"paused\" " +
            "with the music low-passed, and transition between them over half a second.",
            LabTheme.Body, LabTheme.InkMid).At(1024, LabUI.CardTop, W - 1080, 250);
    }

    void BuildSlider()
    {
        var card = LabUI.Card(Root, "V", "And the conversion nobody gets right first time", 0, 360, W, 420);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        _sliderLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 620, 24, 0f, 1f, _slider, LabTheme.Green,
                     v => { _slider = v; Refresh(); });

        LabUI.Label(card, "code",
            "mixer.SetFloat(\"MusicVol\", Mathf.Log10(v) * 20f);\n" +
            "<color=#FB7185>// and at v = 0, pass -80 - log10(0) is negative infinity</color>",
            17, LabTheme.InkMid).At(28, LabUI.CardTop + 66f, 620, 60);

        LabUI.Label(card, "ck", "WHAT THE MIXER SHOULD BE SET TO", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 140f, 620, 18);
        _correct = LabUI.Label(card, "c", "", 46, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 162f, 620, 60);
        LabUI.Box(card, "tr1", LabTheme.Surface2).At(28, LabUI.CardTop + 228f, 620, 20);
        _correctBar = LabUI.Box(card, "cb", LabTheme.Green).At(28, LabUI.CardTop + 228f, 10, 20);

        LabUI.Label(card, "nk", "AND WHAT PASSING THE SLIDER STRAIGHT IN GIVES", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(700, LabUI.CardTop + 140f, 620, 18);
        _naive = LabUI.Label(card, "n", "", 46, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700, LabUI.CardTop + 162f, 620, 60);
        LabUI.Box(card, "tr2", LabTheme.Surface2).At(700, LabUI.CardTop + 228f, 620, 20);
        _naiveBar = LabUI.Box(card, "nb", LabTheme.Red).At(700, LabUI.CardTop + 228f, 10, 20);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop, W - 756, 120);

        LabUI.Label(card, "why",
            "<b>Why a logarithm at all</b>\n\n" +
            "Loudness is perceived logarithmically, and the mixer works in decibels rather than in a 0 to 1 scale. " +
            "Pass the slider value in directly and 0.5 becomes 0.5 dB - which is almost no change at all, so the " +
            "slider appears to do nothing until the last few percent.\n\n" +
            "The conversion makes the slider feel linear to the person using it, which is the whole point of it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 268f, 1290, 120);
    }

    void Refresh()
    {
        _sliderLabel.text = "SETTINGS SLIDER   " + _slider.ToString("0.00") + "   (0 to 1)";

        float db = _slider <= 0.0001f ? -80f : Mathf.Log10(_slider) * 20f;
        _correct.text = db.ToString("0.0") + " dB";
        _naive.text = _slider.ToString("0.00") + " dB";

        // -80 dB is silence, 0 dB is unity - map that range onto the bars
        _correctBar.At(28, LabUI.CardTop + 228f, Mathf.Max(10f, 620f * Mathf.InverseLerp(-80f, 0f, db)), 20);
        _naiveBar.At(700, LabUI.CardTop + 228f, Mathf.Max(10f, 620f * Mathf.InverseLerp(-80f, 0f, _slider)), 20);

        _verdict.text = _slider <= 0.0001f
            ? LabTheme.Tag(LabTheme.Red) + "<b>And this is the one that crashes it.</b></color>  log10(0) is " +
              "negative infinity, and the mixer will not take it. Special-case zero and pass -80, which is silence."
            : "At " + _slider.ToString("0.00") + " the correct value is " + db.ToString("0.0") + " dB. The naive " +
              "version passes " + _slider.ToString("0.00") + " dB - which is within a decibel of full volume, so " +
              "the slider does nothing at all until it is nearly at the bottom.";
    }
}
