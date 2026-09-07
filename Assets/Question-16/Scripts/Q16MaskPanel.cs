using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - a LayerMask is 32 bits, and passing a layer number is a bug.
///
/// Tick layers on and off and watch the integer. Then look at what the number 8
/// actually selects when you pass it straight in.
/// </summary>
public class Q16MaskPanel : LabPanel
{
    public override string TabName { get { return "LayerMask bits"; } }

    const int Shown = 12;
    static readonly string[] Layers =
    {
        "Default", "TransparentFX", "Ignore Raycast", "(3)", "Water", "UI", "(6)", "(7)",
        "Ground", "Enemy", "Player", "Bullet",
    };

    readonly bool[] _on = new bool[Shown];
    readonly Image[] _bit = new Image[Shown];
    readonly Text[] _bitTxt = new Text[Shown];
    Text _value, _binary, _wrongText;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Bits", "A mask is 32 bits - one per layer", 0, 0, W, 430);
        LabUI.CardNote(card, "click a layer to include it");

        for (int i = 0; i < Shown; i++)
        {
            int idx = i;
            float x = 28 + (i % 6) * 290;
            float y = LabUI.CardTop + (i / 6) * 76;

            var chip = LabUI.Chip(card, "", x, y, 272, 64, LabTheme.Green, () => Toggle(idx));
            chip.Label.gameObject.SetActive(false);
            _bit[i] = chip.Bg;

            LabUI.Label(chip.Root, "n", "Layer " + i, LabTheme.Caption, LabTheme.InkDim,
                        TextAnchor.UpperLeft).At(16, 8, 240, 18);
            _bitTxt[i] = LabUI.Label(chip.Root, "l", Layers[i], 17, LabTheme.Ink,
                                     TextAnchor.UpperLeft, FontStyle.Bold).At(16, 26, 240, 24);
        }

        var box = LabUI.Round(card, "v", LabTheme.Surface2, 12).At(28, 236, W - 56, 90);
        LabUI.Label(box.transform, "k", "THE INT YOU ARE ACTUALLY PASSING", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 16, 600, 20);
        _value  = LabUI.Label(box.transform, "vv", "", 30, LabTheme.Ink,
                              TextAnchor.UpperLeft, FontStyle.Bold).At(24, 40, 400, 38);
        _binary = LabUI.Label(box.transform, "b", "", 20, LabTheme.Green,
                              TextAnchor.MiddleRight, FontStyle.Bold).At(500, 30, W - 580, 48);

        _wrongText = LabUI.Label(card, "w", "", LabTheme.Body, LabTheme.InkMid).At(28, 340, W - 56, 70);

        BuildHow();
        _on[8] = true;
        Refresh();
    }

    void BuildHow()
    {
        var card = LabUI.Card(Root, "How", "How to write one without getting it wrong", 0, 454, W, 326);

        LabUI.Label(card, "c",
            "<color=#FB7185>// WRONG - this is a layer number, not a mask</color>\n" +
            "Physics.Raycast(origin, dir, out hit, range, 8);\n" +
            "<color=#97A6BE>// 8 in binary is 1000, so this asks for layer 3. Not layer 8.</color>\n\n" +
            "<color=#4ADE80>// RIGHT - shift a bit into place</color>\n" +
            "Physics.Raycast(origin, dir, out hit, range, 1 << 8);\n\n" +
            "<color=#4ADE80>// RIGHT - by name</color>\n" +
            "int mask = LayerMask.GetMask(\"Ground\", \"Enemy\");\n\n" +
            "<color=#4ADE80>// BEST - let the Inspector do it</color>\n" +
            "[SerializeField] private LayerMask groundMask;\n" +
            "<color=#97A6BE>// a dropdown, no arithmetic, and a designer can change it</color>",
            LabTheme.Small, LabTheme.Ink).At(LabUI.CardPad, LabUI.CardTop, 900, 220);

        LabUI.Label(card, "b",
            "<b>Layer number and bit position are not the same thing.</b>\n\n" +
            "The mask parameter is a set of 32 switches. Layer 8 means \"switch number 8 is on\", which as a number " +
            "is 256, not 8.\n\n" +
            "Pass 8 and you have asked for switches 3 and nothing else - because 8 is binary 1000. Your raycast " +
            "then silently ignores the layer you meant and looks at one you have probably never used, which is " +
            "why the symptom is \"my raycast hits nothing\" rather than an error.\n\n" +
            "The Inspector field is the version worth defaulting to. It removes the arithmetic entirely.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 220);
    }

    // =========================================================================
    void Toggle(int i) { _on[i] = !_on[i]; Refresh(); }

    public override void OnShow()
    {
        for (int i = 0; i < Shown; i++) _on[i] = false;
        _on[8] = true;
        Refresh();
    }

    void Refresh()
    {
        int mask = 0;
        for (int i = 0; i < Shown; i++)
        {
            if (_on[i]) mask |= 1 << i;
            _bit[i].color   = _on[i] ? LabTheme.Green.A(0.18f) : LabTheme.Surface2;
            _bitTxt[i].color = _on[i] ? LabTheme.Green : LabTheme.Ink;
        }

        _value.text = mask.ToString();

        string bits = "";
        for (int i = Shown - 1; i >= 0; i--) bits += _on[i] ? "1" : "0";
        _binary.text = bits;

        // what the raw number would have selected if passed directly
        string wrongly = "";
        int single = -1;
        int count = 0;
        for (int i = 0; i < Shown; i++) if (_on[i]) { single = i; count++; }

        if (count == 1)
        {
            int layer = single;
            int asMask = 1 << layer;
            string sel = "";
            for (int i = 0; i < 12; i++) if ((layer & (1 << i)) != 0) sel += (sel.Length > 0 ? ", " : "") + i;
            if (sel.Length == 0) sel = "nothing at all";

            wrongly = "You want <b>layer " + layer + "</b>. The correct mask is <b>1 << " + layer + "</b>, which is " +
                      LabTheme.Tag(LabTheme.Green) + "<b>" + asMask + "</b></color>.\n" +
                      "Pass the number " + LabTheme.Tag(LabTheme.Red) + "<b>" + layer + "</b></color> directly and " +
                      "the raycast looks at layer " + LabTheme.Tag(LabTheme.Red) + sel + "</color> instead - and " +
                      "reports no hit, with no error.";
        }
        else if (count == 0)
        {
            wrongly = "<color=#97A6BE>No layers selected, so a mask of 0 - the raycast can never hit anything.</color>";
        }
        else
        {
            wrongly = "Several layers, so the mask is the bits ORed together: <b>" + mask + "</b>. In code that is " +
                      "LayerMask.GetMask(...) with the names, or the shifts ORed with |.";
        }
        _wrongText.text = wrongly;
    }
}
