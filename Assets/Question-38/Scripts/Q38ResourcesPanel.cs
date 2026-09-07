using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - what a Resources folder actually costs, worked out on a slider.
/// The arithmetic is a model, and the panel says so.
/// </summary>
public class Q38ResourcesPanel : LabPanel
{
    public override string TabName { get { return "Why Resources hurts"; } }

    int   _assets = 400;
    float _usedPct = 35f;
    float _avgMb = 1.2f;

    Text _assetLabel, _usedLabel, _sizeLabel, _shipped, _wasted, _startup, _verdict;
    Image _usedBar, _wasteBar;

    protected override void Build()
    {
        BuildModel();
        BuildFix();
        Refresh();
    }

    void BuildModel()
    {
        var card = LabUI.Card(Root, "M", "Everything in the folder ships, used or not", 0, 0, W, 452);
        LabUI.CardNote(card, "a model, not a measurement - the shape is what matters");

        _assetLabel = LabUI.Label(card, "ak", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 620, 22, 20f, 1500f, _assets, LabTheme.Blue,
                     v => { _assets = Mathf.RoundToInt(v / 10f) * 10; Refresh(); });

        _usedLabel = LabUI.Label(card, "uk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 62f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 86f, 620, 22, 1f, 100f, _usedPct, LabTheme.Green,
                     v => { _usedPct = v; Refresh(); });

        _sizeLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 124f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 148f, 620, 22, 0.1f, 6f, _avgMb, LabTheme.Amber,
                     v => { _avgMb = v; Refresh(); });

        LabUI.Label(card, "bk", "OF THE BUILD, FROM THIS ONE FOLDER", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 194f, 620, 18);
        LabUI.Box(card, "tr", LabTheme.Surface2).At(28, LabUI.CardTop + 218f, 620, 32);
        _usedBar  = LabUI.Box(card, "ub", LabTheme.Green).At(28, LabUI.CardTop + 218f, 10, 32);
        _wasteBar = LabUI.Box(card, "wb", LabTheme.Red).At(28, LabUI.CardTop + 218f, 10, 32);

        _shipped = LabUI.Label(card, "sh", "", 40, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 264f, 400, 52);
        _wasted  = LabUI.Label(card, "wa", "", 40, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(448, LabUI.CardTop + 264f, 400, 52);
        LabUI.Label(card, "shk", "SHIPPED",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 246f, 400, 18);
        LabUI.Label(card, "wak", "OF IT, NEVER USED", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(448, LabUI.CardTop + 246f, 400, 18);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop, W - 756, 200);

        LabUI.Label(card, "startk", "AND AT STARTUP", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(700, LabUI.CardTop + 214f, W - 756, 18);
        _startup = LabUI.Label(card, "st", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop + 236f, W - 756, 130);
    }

    void BuildFix()
    {
        var card = LabUI.Card(Root, "F", "So what to do about the one you already have", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 3f;

        Fix(card, 28, cw, LabTheme.Green, "1", "Find out what is in there",
            "Search the project for folders named Resources - plural, because there is rarely just one, and imported " +
            "packages bring their own.\n\nMost teams are surprised by the answer.");

        Fix(card, 28 + cw + 12f, cw, LabTheme.Blue, "2", "Move the referenced ones out",
            "Anything a scene or prefab already points at does not need to be there at all. Direct references work " +
            "perfectly well and are stripped correctly when unused.");

        Fix(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Cyan, "3", "Address what is left",
            "Whatever genuinely has to be loaded by name at runtime becomes an Addressable. Same capability, and now " +
            "only what you actually mark gets built.");

        LabUI.Label(card, "f",
            "\"We are moving off Resources\" is a good sentence in an interview, because it is specific, it is what " +
            "the documentation itself recommends, and it says you have looked at your own build rather than assumed " +
            "it was fine.",
            LabTheme.Body, LabTheme.InkMid).At(28, 258, W - 56, 44);
    }

    void Fix(Transform card, float x, float cw, Color c, string num, string name, string body)
    {
        var box = LabUI.Round(card, "F", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 172);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 26, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 30, 34);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(54, 22, cw - 76, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 62, cw - 44, 100);
    }

    void Refresh()
    {
        float total = _assets * _avgMb;
        float used = total * (_usedPct / 100f);
        float waste = total - used;

        _assetLabel.text = _assets + " ASSETS IN THE FOLDER";
        _usedLabel.text  = Mathf.RoundToInt(_usedPct) + "% OF THEM ARE ACTUALLY LOADED BY THE GAME";
        _sizeLabel.text  = "AVERAGE " + _avgMb.ToString("0.0") + " MB EACH";

        float w = 620f;
        _usedBar.At(28, LabUI.CardTop + 218f, Mathf.Max(6f, w * (used / Mathf.Max(0.01f, total))), 32);
        _wasteBar.At(28 + w * (used / Mathf.Max(0.01f, total)), LabUI.CardTop + 218f,
                     Mathf.Max(2f, w * (waste / Mathf.Max(0.01f, total))), 32);

        _shipped.text = total.ToString("0") + " MB";
        _wasted.text  = waste.ToString("0") + " MB";

        _verdict.text =
            "Unity cannot tell which of these will ever be loaded, because the loading happens by <b>string</b> at " +
            "runtime. So it takes the only safe option and ships all of them.\n\n" +
            "That includes the test textures somebody dropped in six months ago, the three variants of a logo, and " +
            "the placeholder audio. None of it is referenced by anything. All of it is in the download.\n\n" +
            "<b>" + waste.ToString("0") + " MB</b> here is doing nothing except making the game slower to install.";

        // A rough startup figure: the index is built for every asset in the folder.
        float indexMs = _assets * 0.35f;
        _startup.text =
            "Unity also builds an index of the folder when the app launches, so it can resolve those string paths.\n\n" +
            "Roughly <b>" + indexMs.ToString("0") + " ms</b> at " + _assets + " assets, on a mid-range phone - paid " +
            "on every single launch, before the first frame, and it grows with the folder rather than with what you " +
            "use.";
    }
}
