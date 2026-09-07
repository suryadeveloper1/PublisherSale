using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - "I changed it in code and nothing happened."
/// The serialized value in the asset beats the default in your script, always.
/// </summary>
public class Q8DefaultsPanel : LabPanel
{
    public override string TabName { get { return "The default trap"; } }

    static readonly float[] CodeDefaults = { 5f, 8f, 20f };
    int  _codeStep;
    bool _assetHasValue = true;
    const float AssetValue = 12f;

    Text _codeLine, _assetLine, _result, _verdict;
    Image _codeBox, _assetBox;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Trap", "Two places a value can live", 0, 0, W, 470);
        LabUI.CardNote(card, "only one of them wins");

        float cw = (W - 56f - 32f) / 2f;

        _codeBox = LabUI.Round(card, "cb", LabTheme.Surface2, 12).At(28, LabUI.CardTop, cw, 190);
        LabUI.Label(_codeBox.transform, "k", "YOUR SCRIPT", LabTheme.Caption, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 20);
        _codeLine = LabUI.Label(_codeBox.transform, "v", "", 19, LabTheme.Ink,
                                TextAnchor.UpperLeft, FontStyle.Bold).At(24, 52, cw - 48, 30);
        LabUI.Label(_codeBox.transform, "s",
            "This number is compiled into the class. It is what a brand new object starts with.",
            LabTheme.Small, LabTheme.InkDim).At(24, 96, cw - 48, 70);

        _assetBox = LabUI.Round(card, "ab", LabTheme.Surface2, 12).At(28 + cw + 32f, LabUI.CardTop, cw, 190);
        LabUI.Label(_assetBox.transform, "k", "THE PREFAB FILE ON DISK", LabTheme.Caption, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 20);
        _assetLine = LabUI.Label(_assetBox.transform, "v", "", 19, LabTheme.Ink,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(24, 52, cw - 48, 30);
        LabUI.Label(_assetBox.transform, "s",
            "Somebody typed a number into the Inspector once. Unity wrote it into the .prefab file and it has been there ever since.",
            LabTheme.Small, LabTheme.InkDim).At(24, 96, cw - 48, 70);

        LabUI.Chip(card, "Edit the default in the code", 28, 280, cw, 44, LabTheme.Blue, CycleCode, 16).AsAction();
        LabUI.Chip(card, "Reset the prefab field  (right-click > Revert)", 28 + cw + 32f, 280, cw, 44,
                   LabTheme.Amber, ToggleAsset, 16).AsAction();

        var res = LabUI.Round(card, "res", LabTheme.Surface2, 12).At(28, 344, W - 56, 106);
        LabUI.Label(res.transform, "rk", "WHAT THE OBJECT ACTUALLY RUNS WITH", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 16, 600, 20);
        _result = LabUI.Label(res.transform, "rv", "", 44, LabTheme.Ink,
                              TextAnchor.UpperLeft, FontStyle.Bold).At(24, 40, 300, 52);
        _verdict = LabUI.Label(res.transform, "rw", "", 17, LabTheme.InkMid,
                               TextAnchor.MiddleLeft).At(220, 16, W - 300, 76);

        BuildWhy();
        Refresh();
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "Why this catches everybody once", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "A serialized value lives in the asset, not in your code. When Unity loads a prefab it reads the stored " +
            "number and writes it straight over whatever your field initialiser said.\n\n" +
            "So \"I changed it in the script and it still uses the old number\" is not a bug. It means that field " +
            "already had a value saved in the prefab or the scene, and that value won - exactly as it is supposed to.\n\n" +
            "To actually move it: change it in the Inspector, or right-click the field and Revert so it starts " +
            "listening to the code default again. Objects created fresh with AddComponent have nothing stored, so " +
            "they do use the code default - which is why it sometimes looks like it works and sometimes does not.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "iv",
            "<b>In an interview:</b>  \"A field does not need to be public to show in the Inspector - " +
            "[SerializeField] private does the same job and keeps encapsulation. Public means any script can write " +
            "to it, which makes a wrong value very expensive to track down; if the outside only needs to read it I " +
            "expose a read-only property. I add Range, Tooltip and Header so a designer can work without me. And I " +
            "remember that the serialized value lives in the prefab or scene file, so changing the default in code " +
            "does not touch objects that already exist.\"",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void CycleCode()   { _codeStep = (_codeStep + 1) % CodeDefaults.Length; Refresh(); }
    void ToggleAsset() { _assetHasValue = !_assetHasValue; Refresh(); }

    public override void OnShow()
    {
        _codeStep = 0;
        _assetHasValue = true;
        Refresh();
    }

    void Refresh()
    {
        float code = CodeDefaults[_codeStep];
        float used = _assetHasValue ? AssetValue : code;

        _codeLine.text  = "private float speed = " + code.ToString("0") + "f;";
        _assetLine.text = _assetHasValue ? "speed: " + AssetValue.ToString("0")
                                         : "<color=#97A6BE>(nothing stored)</color>";

        _codeBox.color  = _assetHasValue ? LabTheme.Surface2 : LabTheme.Blue.A(0.14f);
        _assetBox.color = _assetHasValue ? LabTheme.Amber.A(0.14f) : LabTheme.Surface2;

        _result.text  = used.ToString("0");
        _result.color = _assetHasValue ? LabTheme.Amber : LabTheme.Blue;

        _verdict.text = _assetHasValue
            ? LabTheme.Tag(LabTheme.Amber) + "The prefab wins.</color>  Change the code default all you like - " +
              "this object already has a number saved, and the saved one is loaded over the top."
            : LabTheme.Tag(LabTheme.Blue) + "Nothing is stored, so the code default is used.</color>  " +
              "Now editing the script really does change it.";
    }
}
