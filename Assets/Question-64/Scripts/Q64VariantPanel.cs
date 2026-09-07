using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the variant explosion, worked out. Powers of two are easy to
/// underestimate until they are on a slider.
/// </summary>
public class Q64VariantPanel : LabPanel
{
    public override string TabName { get { return "The variant explosion"; } }

    int _keywords = 3;
    bool _shaderFeature;
    float _usedFraction = 0.25f;

    LabChip _modeChip;
    Text _kwLabel, _usedLabel, _count, _time, _size, _verdict;
    Image _bar;

    protected override void Build()
    {
        BuildCalc();
        BuildFix();
        Refresh();
    }

    void BuildCalc()
    {
        var card = LabUI.Card(Root, "C", "Every keyword doubles the number of shaders in your build", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "b",
            "A shader is one file, but the GPU cannot afford an <b>if</b> - so Unity compiles a separate shader for " +
            "every combination of keywords. Fog on and off. Shadows on and off. Normal map or not.\n\n" +
            "Three switches is eight shaders. Ten switches is a thousand and twenty-four, each compiled, shipped " +
            "and held in memory.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 620, 130);

        _kwLabel = LabUI.Label(card, "kk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 140f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 164f, 620, 24, 1f, 14f, _keywords, LabTheme.Red,
                     v => { _keywords = Mathf.RoundToInt(v); Refresh(); });

        _modeChip = LabUI.Chip(card, "shader_feature instead", 28, LabUI.CardTop + 204f, 300, 46, LabTheme.Green,
                               () => { _shaderFeature = !_shaderFeature; Refresh(); }, 16);

        _usedLabel = LabUI.Label(card, "uk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 262f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 286f, 620, 22, 0.02f, 1f, _usedFraction, LabTheme.Green,
                     v => { _usedFraction = v; Refresh(); });

        LabUI.Label(card, "ck", "SHADERS IN THE BUILD", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(700, LabUI.CardTop, 400, 18);
        _count = LabUI.Label(card, "c", "", 62, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700, LabUI.CardTop + 22f, 400, 76);

        LabUI.Box(card, "tr", LabTheme.Surface2).At(700, LabUI.CardTop + 104f, 620, 22);
        _bar = LabUI.Box(card, "b", LabTheme.Red).At(700, LabUI.CardTop + 104f, 10, 22);

        _time = LabUI.Label(card, "t", "", 22, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700, LabUI.CardTop + 140f, 620, 34);
        _size = LabUI.Label(card, "s", "", 22, LabTheme.Violet, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700, LabUI.CardTop + 176f, 620, 34);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop + 220f, W - 756, 160);
    }

    void BuildFix()
    {
        var card = LabUI.Card(Root, "F", "Three ways to keep it under control", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 3f;

        Fix(card, 28, cw, LabTheme.Green, "shader_feature, not multi_compile",
            "<b>multi_compile</b> ships every combination, because your code could switch a keyword at any moment.\n\n" +
            "<b>shader_feature</b> ships only the combinations some material actually has enabled - which is most " +
            "of them gone, for one word.");

        Fix(card, 28 + cw + 12f, cw, LabTheme.Blue, "URP shader stripping",
            "In the URP asset's settings, turn off the features you do not use - additional lights, lightmaps, " +
            "decals, and so on.\n\n" +
            "Each one you switch off halves a whole branch of the tree.");

        Fix(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "And warm them up",
            "The first time an effect appears, the shader compiles - and on mobile that is a visible stutter.\n\n" +
            "A <b>Shader Variant Collection</b> with WarmUp() on the loading screen moves that cost somewhere " +
            "nobody is watching.");

        LabUI.Label(card, "f",
            "That last one is worth having ready - very few candidates can explain the first-time-you-see-an-effect " +
            "hitch, and fewer still know it has a name and a fix.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Fix(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "F", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 172);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 20, cw - 44, 50);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 74, cw - 44, 88);
    }

    void Refresh()
    {
        _modeChip.SetSelected(_shaderFeature);
        _kwLabel.text = _keywords + " KEYWORDS IN THE SHADER";
        _usedLabel.text = "AND " + (_usedFraction * 100f).ToString("0") +
                          "% OF COMBINATIONS ACTUALLY USED BY SOME MATERIAL";

        double all = System.Math.Pow(2, _keywords);
        double shipped = _shaderFeature ? System.Math.Max(1, System.Math.Ceiling(all * _usedFraction)) : all;

        _count.text = Pretty(shipped);
        _count.color = shipped > 2000 ? LabTheme.Red : shipped > 200 ? LabTheme.Amber : LabTheme.Green;
        _bar.color = _count.color;
        _bar.At(700, LabUI.CardTop + 104f, Mathf.Max(10f, 620f * (float)Mathf.Clamp01((float)(shipped / 16384.0))), 22);

        // Rough per-variant figures, stated as a model.
        double seconds = shipped * 0.35;
        double kb = shipped * 22;

        _time.text = "about " + (seconds < 120 ? seconds.ToString("0") + " s" : (seconds / 60).ToString("0") + " min") +
                     " of the build, compiling them";
        _size.text = "and roughly " + (kb < 1024 ? kb.ToString("0") + " KB" : (kb / 1024).ToString("0") + " MB") +
                     " shipped";

        _verdict.text = _shaderFeature
            ? LabTheme.Tag(LabTheme.Green) + "<b>Only what is used.</b></color>\n\n" +
              "shader_feature lets Unity look at every material in the project, see which keyword combinations are " +
              "actually enabled, and ship those.\n\n" +
              "It cannot do that with multi_compile, because your code is allowed to turn a keyword on at any " +
              "moment - so every combination has to exist.\n\n" +
              "<b>The trade:</b> you cannot enable a shader_feature keyword from code unless some material already " +
              "uses it. That is the whole cost, and it is usually acceptable."
            : "All " + Pretty(all) + " combinations, whether anything uses them or not.\n\n" +
              (_keywords >= 10
                ? LabTheme.Tag(LabTheme.Red) + "<b>This is how a twenty-minute build becomes two hours.</b></color>  " +
                  "It is not the artist's fault and it is not one bad shader - it is a handful of keywords, each of " +
                  "which looked harmless."
                : "Drag the slider to ten and watch what happens. The numbers stop being intuitive somewhere around " +
                  "eight.") +
              "\n\nThe figures for time and size are a model, not a measurement - the doubling is the real part.";
    }

    static string Pretty(double n)
    {
        if (n >= 1000000) return (n / 1000000.0).ToString("0.#") + " M";
        if (n >= 1000)    return (n / 1000.0).ToString("0.#") + "K";
        return n.ToString("0");
    }
}
