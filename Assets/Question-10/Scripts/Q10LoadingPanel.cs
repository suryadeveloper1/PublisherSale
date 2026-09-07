using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - a loading bar that does not lie.
///
/// The operation here is a stand-in for AsyncOperation, but it behaves exactly
/// like the real one: progress climbs in jumps, stops dead at 0.9, and only
/// finishes once allowSceneActivation is set.
/// </summary>
public class Q10LoadingPanel : LabPanel
{
    public override string TabName { get { return "The loading bar"; } }

    // ---- the stand-in operation -------------------------------------------
    float _progress;                // what op.progress would report
    bool  _allowActivation;
    bool  _isDone;
    bool  _running;
    float _chunkT;
    float _holdT;

    // ---- the two bars -------------------------------------------------------
    Image _rawFill, _goodFill;
    Text  _rawPct, _goodPct, _raw, _state;
    float _goodShown;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Bars", "The same operation, drawn two ways", 0, 0, W, 470);
        LabUI.CardNote(card, "progress really does stop at 0.9 - that part is not a simplification");

        LabUI.Chip(card, "Load Level_2", 28, LabUI.CardTop, 240, 46, LabTheme.Green, Begin, 16).AsAction();
        _state = LabUI.Label(card, "st", "", 17, LabTheme.InkMid, TextAnchor.MiddleLeft)
            .At(292, LabUI.CardTop, 1000, 46);

        _rawFill  = Bar(card, 140, LabTheme.Red,   "bar.value = op.progress",
                        "straight from the operation - jumpy, and it parks at 90% forever", out _rawPct);
        _goodFill = Bar(card, 268, LabTheme.Green, "bar.value = op.progress / 0.9f,  smoothed",
                        "the 0.9 is divided back out, and MoveTowards hides the jumps", out _goodPct);

        _raw = LabUI.Label(card, "raw", "", LabTheme.Small, LabTheme.InkDim).At(28, 400, W - 56, 50);

        BuildCode();
        ResetOp();
    }

    Image Bar(Transform card, float y, Color c, string title, string sub, out Text pct)
    {
        LabUI.Label(card, "t", title, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 900, 26);
        LabUI.Label(card, "s", sub, LabTheme.Caption, LabTheme.InkDim).At(28, y + 26, 900, 20);

        LabUI.Round(card, "track", LabTheme.Surface2, 12).At(28, y + 52, W - 260, 40);
        var fill = LabUI.Round(card, "fill", c, 12).At(28, y + 52, 0, 40);
        pct = LabUI.Label(card, "p", "0%", 26, c, TextAnchor.MiddleRight, FontStyle.Bold)
            .At(W - 220, y + 52, 190, 40);
        return fill;
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "Code", "Why 0.9, and what to write", 0, 494, W, 286);

        LabUI.Label(card, "code",
            "IEnumerator LoadLevel(string sceneName)\n" +
            "{\n" +
            "    var op = SceneManager.LoadSceneAsync(sceneName);\n" +
            "    op.allowSceneActivation = false;      <color=#97A6BE>// do not switch the moment it is ready</color>\n" +
            "\n" +
            "    while (op.progress < 0.9f)            <color=#97A6BE>// 0.9 is as high as it goes</color>\n" +
            "    {\n" +
            "        target = op.progress / 0.9f;      <color=#97A6BE>// so divide it back out to 0..1</color>\n" +
            "        bar.value = Mathf.MoveTowards(bar.value, target, Time.deltaTime);\n" +
            "        yield return null;\n" +
            "    }\n" +
            "    bar.value = 1f;\n" +
            "    yield return new WaitForSeconds(0.3f);   <color=#97A6BE>// let the player see 100%</color>\n" +
            "    op.allowSceneActivation = true;\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(LabUI.CardPad, LabUI.CardTop, 1000, 200);

        LabUI.Label(card, "why",
            "<b>Why it stops at 0.9</b>\n\n" +
            "While allowSceneActivation is false, progress caps at 0.9. The missing 10% is the activation itself - " +
            "waking the objects up and running their Awake - and that happens in a single frame. There is nothing " +
            "partial about it to report.\n\n" +
            "Bind a bar straight to progress and it sits at 90% on every single load, which players read as a hang.\n\n" +
            "<b>And smooth it.</b> The real load takes exactly as long, but a bar that creeps feels faster than one " +
            "that lurches. That is worth saying out loud in an interview.",
            LabTheme.Small, LabTheme.InkMid).At(1060, LabUI.CardTop, 704, 200);
    }

    // =========================================================================
    void Begin()
    {
        _progress = 0f;
        _allowActivation = false;
        _isDone = false;
        _running = true;
        _chunkT = 0f;
        _holdT = 0f;
        _goodShown = 0f;
    }

    void ResetOp()
    {
        _running = false;
        _isDone = false;
        _progress = 0f;
        _goodShown = 0f;
        _allowActivation = false;
    }

    public override void OnShow() { ResetOp(); }

    public override void Tick()
    {
        float dt = Time.deltaTime;

        if (_running && !_isDone)
        {
            if (!_allowActivation)
            {
                // Real loads report progress in lumps, as each batch of assets lands.
                _chunkT -= dt;
                if (_chunkT <= 0f)
                {
                    _chunkT = Random.Range(0.25f, 0.55f);
                    _progress = Mathf.Min(0.9f, _progress + Random.Range(0.06f, 0.17f));
                }

                // once the honest bar reads full, hold it, then allow the switch
                if (_goodShown >= 0.999f)
                {
                    _holdT += dt;
                    if (_holdT >= 0.3f) _allowActivation = true;
                }
            }
            else
            {
                _progress = Mathf.MoveTowards(_progress, 1f, dt * 3f);
                if (_progress >= 1f) { _isDone = true; _running = false; }
            }
        }

        float target = Mathf.Clamp01(_progress / 0.9f);
        _goodShown = Mathf.MoveTowards(_goodShown, target, dt * 0.85f);

        float trackW = W - 260f;
        ((RectTransform)_rawFill.transform).sizeDelta  = new Vector2(trackW * _progress, 40f);
        ((RectTransform)_goodFill.transform).sizeDelta = new Vector2(trackW * _goodShown, 40f);

        _rawPct.text  = Mathf.RoundToInt(_progress * 100f) + "%";
        _goodPct.text = Mathf.RoundToInt(_goodShown * 100f) + "%";

        _raw.text = string.Format(
            "op.progress = <b>{0:0.000}</b>          op.allowSceneActivation = <b>{1}</b>          op.isDone = <b>{2}</b>",
            _progress, _allowActivation, _isDone);

        if (_isDone)
            _state.text = LabTheme.Tag(LabTheme.Green) + "Level_2 is loaded and active.</color>  Run it again if you like.";
        else if (!_running)
            _state.text = "<color=#97A6BE>Press the button and watch the red bar stop at 90%.</color>";
        else if (_allowActivation)
            _state.text = LabTheme.Tag(LabTheme.Amber) + "allowSceneActivation = true</color>  -  the last 10% is the switch itself, and it lands in one frame.";
        else if (_progress >= 0.9f)
            _state.text = LabTheme.Tag(LabTheme.Red) + "op.progress is stuck at 0.900.</color>  It will not move again until activation is allowed.";
        else
            _state.text = "Loading...";
    }
}
