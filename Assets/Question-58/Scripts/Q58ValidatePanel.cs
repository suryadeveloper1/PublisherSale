using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a real component, with the real checks its OnValidate runs.
/// Move a value out of range and the warnings appear.
/// </summary>
public class Q58ValidatePanel : LabPanel
{
    public override string TabName { get { return "Validation, running"; } }

    GameObject _host;
    Q58EnemyConfig _cfg;
    GameObject _vfx;

    Text _speedLabel, _hpLabel, _rangeLabel, _problems, _verdict;
    LabChip _vfxChip;
    Image _rangeRing;

    protected override void Build()
    {
        BuildControls();
        BuildOutput();
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "C", "The component, and the values a designer would type", 0, 0, W, 452);
        LabUI.CardNote(card, "these are the real checks its OnValidate runs");

        _speedLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 560, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 560, 22, 0.5f, 12f, 3f, LabTheme.Blue,
                     v => { if (_cfg != null) { _cfg.speed = v; _cfg.Validate(); } Refresh(); });
        LabUI.Label(card, "sn", "[Range(0.5f, 12f)]  -  a slider, so an out-of-range number cannot be typed at all",
                    LabTheme.Caption, LabTheme.InkDim).At(28, LabUI.CardTop + 50f, 560, 20);

        _hpLabel = LabUI.Label(card, "hk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 82f, 560, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 106f, 560, 22, 0f, 200f, 30f, LabTheme.Green,
                     v => { if (_cfg != null) { _cfg.hp = Mathf.RoundToInt(v); _cfg.Validate(); } Refresh(); });
        LabUI.Label(card, "hn", "[Min(1)]  -  the Inspector will not accept less than one",
                    LabTheme.Caption, LabTheme.InkDim).At(28, LabUI.CardTop + 132f, 560, 20);

        _rangeLabel = LabUI.Label(card, "rk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 164f, 560, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 188f, 560, 22, 0f, 40f, 8f, LabTheme.Amber,
                     v => { if (_cfg != null) { _cfg.viewRange = v; _cfg.Validate(); } Refresh(); });

        _vfxChip = LabUI.Chip(card, "deathVfx assigned", 28, LabUI.CardTop + 226f, 260, 46, LabTheme.Violet,
                              ToggleVfx, 16);

        // the gizmo, drawn here so the point is visible without the Scene view
        var stage = LabUI.Round(card, "G", LabTheme.Bg, LabUI.CardRadius).At(640, LabUI.CardTop, 320, 320);
        LabUI.Label(stage.transform, "gk", "WHAT OnDrawGizmosSelected SHOWS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 16, 280, 18);
        LabUI.Round(stage.transform, "c", LabTheme.Cyan, 8).At(152, 152, 16, 16);
        _rangeRing = LabUI.Round(stage.transform, "r", LabTheme.Amber.A(0.18f), 60).At(80, 80, 160, 160);

        LabUI.Label(card, "b",
            "<b>Cheapest tool first.</b>\n\n" +
            "Nine mistakes in ten never happen if the field is a <b>[Range]</b> slider, because a wrong number " +
            "cannot be entered. <b>[Min]</b>, <b>[Tooltip]</b> and <b>[Header]</b> cost one line each and do most of " +
            "the rest.\n\n" +
            "Then <b>OnValidate</b>, which runs the moment a value changes and can say what is wrong in plain " +
            "English - before anybody presses Play.\n\n" +
            "And <b>Gizmos</b>, which are the highest-value two lines on this page: a designer who can see the view " +
            "range does not need to understand the number at all.",
            LabTheme.Body, LabTheme.InkMid).At(1000, LabUI.CardTop, W - 1056, 320);
    }

    void BuildOutput()
    {
        var card = LabUI.Card(Root, "O", "What OnValidate would put in the console", 0, 476, W, 304);

        _problems = LabUI.Label(card, "p", "", 19, LabTheme.Amber).At(28, LabUI.CardTop, 900, 160);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(968, LabUI.CardTop, W - 1024, 160);

        LabUI.Label(card, "code",
            "void OnValidate()\n" +
            "{\n" +
            "    if (deathVfx != null && !deathVfx.GetComponent<ParticleSystem>())\n" +
            "        Debug.LogError($\"{name}: deathVfx has no ParticleSystem\", this);   // <- context object\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop + 172f, 900, 100);

        LabUI.Label(card, "n",
            "<b>That second argument is the whole trick.</b>  Passing <b>this</b> to Debug.LogError makes the " +
            "console line clickable, and clicking it selects the offending object. On a project with two hundred " +
            "enemies that is the difference between a warning and a fix.",
            LabTheme.Body, LabTheme.InkMid).At(968, LabUI.CardTop + 172f, W - 1024, 100);
    }

    public override void OnShow()
    {
        if (_cfg != null) { Refresh(); return; }

        _host = new GameObject("Q58 Enemy");
        _host.transform.position = new Vector3(0f, 0f, 400f);
        _cfg = _host.AddComponent<Q58EnemyConfig>();
        _cfg.Validate();
        Refresh();
    }

    void ToggleVfx()
    {
        if (_cfg == null) return;
        if (_cfg.HasVfx)
        {
            if (_vfx != null) Object.Destroy(_vfx);
            _vfx = null;
            _cfg.SetVfx(null);
        }
        else
        {
            _vfx = new GameObject("DeathVfx");
            _vfx.transform.SetParent(_host.transform, false);
            _cfg.SetVfx(_vfx);
        }
        Refresh();
    }

    void Refresh()
    {
        if (_cfg == null || _speedLabel == null) return;

        _speedLabel.text = "SPEED   " + _cfg.speed.ToString("0.0") + "   m/s";
        _hpLabel.text = "HP   " + _cfg.hp;
        _rangeLabel.text = "VIEW RANGE   " + _cfg.viewRange.ToString("0.0") + "   m";

        _vfxChip.SetSelected(_cfg.HasVfx);
        _vfxChip.SetText(_cfg.HasVfx ? "deathVfx assigned" : "deathVfx is empty");

        float r = Mathf.Clamp(_cfg.viewRange / 40f * 150f, 12f, 150f);
        _rangeRing.At(160 - r, 160 - r, r * 2f, r * 2f);

        string list = "";
        for (int i = 0; i < _cfg.Problems.Count; i++) list += "-  " + _cfg.Problems[i] + "\n";
        _problems.text = _cfg.Problems.Count == 0 ? "No problems. This configuration is fine." : list;
        _problems.color = _cfg.Problems.Count == 0 ? LabTheme.Green : LabTheme.Amber;

        _verdict.text = _cfg.Problems.Count == 0
            ? LabTheme.Tag(LabTheme.Green) + "<b>Nothing to say.</b></color>\n\n" +
              "Which is what a designer should see almost all the time. Push the speed above 5, or the view range " +
              "below the speed, and watch what appears."
            : LabTheme.Tag(LabTheme.Amber) + "<b>" + _cfg.Problems.Count + " problem" +
              (_cfg.Problems.Count == 1 ? "" : "s") + ", found before anybody pressed Play.</b></color>\n\n" +
              "None of these is a crash. They are all configurations that are legal, compile fine, and produce an " +
              "enemy that behaves wrongly - the kind of bug that otherwise gets found in playtesting a week later.";
    }
}
