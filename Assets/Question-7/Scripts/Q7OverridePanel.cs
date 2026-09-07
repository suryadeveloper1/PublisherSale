using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - what an instance actually stores.
///
/// Three live columns: base prefab, variant, scene instance. Click any cell in
/// the right two columns to override it or hand it back to the parent. Change
/// the base and watch which values follow and which do not.
/// </summary>
public class Q7OverridePanel : LabPanel
{
    public override string TabName { get { return "Overrides"; } }

    const int Props = 4;
    const float ColW = 562f, ColGap = 24f;
    static readonly string[] PropName = { "health", "speed", "material", "position" };

    // base values, and what an override on each level would say
    readonly string[] _base   = { "100", "3", "Grey", "(0, 0, 0)" };
    readonly string[] _varVal = { "900", "9", "Gold", "(0, 0, 0)" };
    readonly string[] _insVal = { "450", "6", "Rusted", "(12, 0, 4)" };

    readonly bool[] _varOn = new bool[Props];
    readonly bool[] _insOn = new bool[Props];

    int _speedStep, _matStep;
    static readonly string[] Speeds = { "3", "5", "7" };
    static readonly string[] Mats   = { "Grey", "Blue", "Green" };

    readonly Image[,] _cell  = new Image[3, Props];
    readonly Text[,]  _val   = new Text[3, Props];
    readonly Text[,]  _tag   = new Text[3, Props];
    Text _story;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Chain", "Where each value actually lives", 0, 0, W, 470);
        LabUI.CardNote(card, "click any cell in the middle or right column");

        Column(card, 0, LabTheme.Blue,   "BASE PREFAB",    "Enemy",           "the mould");
        Column(card, 1, LabTheme.Violet, "VARIANT",        "Enemy_Boss",      "inherits from the base");
        Column(card, 2, LabTheme.Amber,  "SCENE INSTANCE", "Boss (Level 3)",  "inherits from the variant");

        // base column controls
        LabUI.Chip(card, "Change base speed", 28, 416, 260, 40, LabTheme.Blue, CycleSpeed, 15).AsAction();
        LabUI.Chip(card, "Change base material", 300, 416, 262, 40, LabTheme.Blue, CycleMat, 15).AsAction();
        LabUI.Chip(card, "Revert every override", 28 + (ColW + ColGap) * 2f, 416, ColW, 40, LabTheme.Ink, RevertAll, 15).AsAction();

        BuildStory();

        // a sensible starting state: a boss with more health and a gold skin,
        // dropped into a level at a particular spot
        _varOn[0] = true;
        _varOn[2] = true;
        _insOn[3] = true;
        Refresh();
    }

    void Column(Transform card, int col, Color c, string kind, string name, string sub)
    {
        float x = 28 + col * (ColW + ColGap);

        LabUI.Label(card, "k", kind, LabTheme.Caption, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x, LabUI.CardTop, ColW, 20);
        LabUI.Label(card, "n", name, 21, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(x, LabUI.CardTop + 20, ColW, 28);
        LabUI.Label(card, "s", sub, LabTheme.Caption, LabTheme.InkDim).At(x, LabUI.CardTop + 50, ColW, 20);

        for (int p = 0; p < Props; p++)
        {
            float y = 148 + p * 66;
            int cp = p, cc = col;

            if (col == 0)
            {
                _cell[col, p] = LabUI.Round(card, "cell", LabTheme.Surface2, 8).At(x, y, ColW, 58);
            }
            else
            {
                var chip = LabUI.Chip(card, "", x, y, ColW, 58, c, () => ToggleCell(cc, cp));
                chip.Label.gameObject.SetActive(false);
                _cell[col, p] = chip.Bg;
            }

            var host = _cell[col, p].transform;
            LabUI.Label(host, "pn", PropName[p], LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft).At(16, 9, 200, 18);
            _val[col, p] = LabUI.Label(host, "v", "", 20, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(16, 27, 300, 26);
            _tag[col, p] = LabUI.Label(host, "t", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.MiddleRight).At(ColW - 216, 0, 200, 58);
        }
    }

    void BuildStory()
    {
        var card = LabUI.Card(Root, "Story", "The one rule the whole prefab system runs on", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "An instance only stores the values you changed. Everything else is read live from its parent.\n\n" +
            "That is why <b>Change base speed</b> moves speed in all three columns, while health stays at 900 - " +
            "health is an override, so it stopped listening to the base a long time ago.\n\n" +
            "It also explains the thing that trips people up: fixing a value on the base prefab does nothing for " +
            "instances where someone already nudged that same field.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 190);

        _story = LabUI.Label(card, "live", "", LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 190);
    }

    // =========================================================================
    void ToggleCell(int col, int p)
    {
        if (col == 1) _varOn[p] = !_varOn[p];
        else          _insOn[p] = !_insOn[p];
        Refresh();
    }

    void CycleSpeed() { _speedStep = (_speedStep + 1) % Speeds.Length; _base[1] = Speeds[_speedStep]; Refresh(); }
    void CycleMat()   { _matStep   = (_matStep   + 1) % Mats.Length;   _base[2] = Mats[_matStep];     Refresh(); }

    void RevertAll()
    {
        for (int p = 0; p < Props; p++) { _varOn[p] = false; _insOn[p] = false; }
        Refresh();
    }

    string VariantValue(int p)  { return _varOn[p] ? _varVal[p] : _base[p]; }
    string InstanceValue(int p) { return _insOn[p] ? _insVal[p] : VariantValue(p); }

    void Refresh()
    {
        int overrides = 0;

        for (int p = 0; p < Props; p++)
        {
            Paint(0, p, _base[p], false, LabTheme.Blue, "stored here");
            Paint(1, p, VariantValue(p), _varOn[p], LabTheme.Violet, _varOn[p] ? "override" : "from base");
            Paint(2, p, InstanceValue(p), _insOn[p], LabTheme.Amber, _insOn[p] ? "override" : "from variant");

            if (_varOn[p]) overrides++;
            if (_insOn[p]) overrides++;
        }

        string follows = "", frozen = "";
        for (int p = 0; p < Props; p++)
        {
            bool inherits = !_varOn[p] && !_insOn[p];
            if (inherits) follows += (follows.Length > 0 ? ", " : "") + PropName[p];
            else          frozen  += (frozen.Length  > 0 ? ", " : "") + PropName[p];
        }

        _story.text =
            "<b>Stored on this instance chain: " + overrides + " override" + (overrides == 1 ? "" : "s") + "</b>\n\n" +
            LabTheme.Tag(LabTheme.Green) + "Still follows the base:</color>  " +
            (follows.Length > 0 ? follows : "nothing") + "\n\n" +
            LabTheme.Tag(LabTheme.Red) + "Frozen, ignores the base:</color>  " +
            (frozen.Length > 0 ? frozen : "nothing") + "\n\n" +
            "<color=#97A6BE>Bold value = stored here. Dim value = arriving live from the column on its left.</color>";
    }

    void Paint(int col, int p, string value, bool overridden, Color c, string tag)
    {
        _val[col, p].text  = value;
        _val[col, p].color = col == 0 || overridden ? LabTheme.Ink : LabTheme.InkDim;
        _val[col, p].fontStyle = col == 0 || overridden ? FontStyle.Bold : FontStyle.Normal;

        _tag[col, p].text  = tag;
        _tag[col, p].color = overridden ? c : LabTheme.InkDim;

        _cell[col, p].color = col == 0 ? LabTheme.Surface2
                            : overridden ? c.A(0.18f)
                            : LabTheme.Surface2.A(0.55f);
    }
}
