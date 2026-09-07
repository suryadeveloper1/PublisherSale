using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the three places a ScriptableObject earns its keep, and the one
/// trap that catches nearly everybody.
/// </summary>
public class Q9TrapPanel : LabPanel
{
    public override string TabName { get { return "Uses and the trap"; } }

    bool _inEditor = true;
    int  _value = 100;
    bool _changedAtRuntime;

    LabChip _editorChip, _buildChip;
    Text _valueText, _verdict;

    protected override void Build()
    {
        BuildUses();
        BuildTrap();
        BuildInterview();
        Refresh();
    }

    void BuildUses()
    {
        var card = LabUI.Card(Root, "Uses", "Three places it genuinely shines", 0, 0, W, 300);

        float cw = (W - 56f - 48f) / 3f;
        Use(card, 28,                    cw, LabTheme.Blue,   "1.  Config data",
            "Weapon stats, enemy stats, level settings. The designer balances the game without opening a script, " +
            "and without waiting for you.");
        Use(card, 28 + cw + 24f,         cw, LabTheme.Amber,  "2.  A shared runtime value",
            "One asset holding the player's health. The UI reads it, the AI reads it, and neither needs a " +
            "singleton or a reference to the other.");
        Use(card, 28 + (cw + 24f) * 2f,  cw, LabTheme.Green,  "3.  An event channel",
            "A GameEvent asset. Anything can raise it, anything can listen, and the two sides never learn each " +
            "other's names.");
    }

    void Use(Transform card, float x, float cw, Color c, string title, string body)
    {
        LabUI.Box(card, "bar", c).At(x, LabUI.CardTop, 46, 4);
        LabUI.Label(card, "t", title, LabTheme.H1, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, LabUI.CardTop + 18, cw, 30);
        LabUI.Label(card, "b", body, 17, LabTheme.InkMid).At(x, LabUI.CardTop + 56, cw, 130);
    }

    void BuildTrap()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Trap", "The trap: this is not a save system", 0, 324, cw, 456);

        LabUI.Label(card, "l", "WHERE THE GAME IS RUNNING", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 400, 20);

        _editorChip = LabUI.Chip(card, "In the Editor", 28, 94, 250, 44, LabTheme.Amber, () => SetMode(true), 16);
        _buildChip  = LabUI.Chip(card, "In a build",    294, 94, 250, 44, LabTheme.Red,  () => SetMode(false), 16);

        var box = LabUI.Round(card, "v", LabTheme.Surface2, 12).At(28, 162, cw - 56, 130);
        LabUI.Label(box.transform, "k", "PlayerHealth.asset", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 18, 400, 20);
        _valueText = LabUI.Label(box.transform, "vv", "", 44, LabTheme.Ink,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(24, 44, 300, 54);

        LabUI.Chip(card, "Runtime: set health to 42", 28, 308, cw - 56, 44, LabTheme.Blue, ChangeAtRuntime, 16).AsAction();
        LabUI.Chip(card, "Stop, then run it again",   28, 360, cw - 56, 44, LabTheme.Ink,  Relaunch, 16).AsAction();

        _verdict = LabUI.Label(card, "vd", "", LabTheme.Small, LabTheme.InkMid).At(28, 412, cw - 56, 34);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", cw + 24f, 324, cw, 456);

        LabUI.Label(card, "t",
            "\"A ScriptableObject is an asset, not a scene object - no Transform, no Update, and one copy that " +
            "everything shares.\n\n" +
            "I use it for three things: config data like weapon and enemy stats so a designer can balance without " +
            "touching code; shared runtime values so the UI and gameplay do not have to be wired to a singleton; " +
            "and event channels so two systems can talk without holding a reference to each other.\n\n" +
            "The one thing I watch for is that editing a ScriptableObject in the editor writes into the asset and " +
            "sticks around, but in a build assets are read-only. So it is configuration, never player save data.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 250);

        LabUI.Hairline(card, 28, 336, cw - 56);
        LabUI.Label(card, "q",
            "<b>\"A static class would do the same job - why a ScriptableObject?\"</b>\n\n" +
            "It shows up in the Inspector, so a designer can change it. You can have many of them - Goblin stats " +
            "and Orc stats - where static gives you one. And you hand it over by dragging a reference, so it is " +
            "visible who depends on what; static quietly glues the whole project together.",
            LabTheme.Small, LabTheme.InkMid).At(28, 352, cw - 56, 90);
    }

    // =========================================================================
    void SetMode(bool editor)
    {
        _inEditor = editor;
        _value = 100;
        _changedAtRuntime = false;
        Refresh();
    }

    void ChangeAtRuntime()
    {
        _value = 42;
        _changedAtRuntime = true;
        Refresh();
    }

    void Relaunch()
    {
        // In the editor the change was written into the asset file and survives.
        // In a build the asset is read-only, so the change never left memory.
        if (!_inEditor) _value = 100;
        _changedAtRuntime = false;
        Refresh();
    }

    public override void OnShow() { SetMode(true); }

    void Refresh()
    {
        _editorChip.SetSelected(_inEditor);
        _buildChip.SetSelected(!_inEditor);

        _valueText.text = "maxHealth  =  " + _value;
        _valueText.color = _value == 100 ? LabTheme.Ink : LabTheme.Blue;

        if (_changedAtRuntime)
            _verdict.text = "Changed while running. Now press the second button.";
        else if (_inEditor && _value == 42)
            _verdict.text = LabTheme.Tag(LabTheme.Amber) +
                "Still 42.</color>  The editor wrote it into the asset file. This is what fools people into " +
                "thinking it is a save system.";
        else if (!_inEditor && _value == 100)
            _verdict.text = LabTheme.Tag(LabTheme.Red) +
                "Back to 100.</color>  In a build the asset is read-only, so the change vanished with the process. " +
                "Player data belongs in a file.";
        else
            _verdict.text = "<color=#97A6BE>Change it, then relaunch. Try it in both modes.</color>";
    }
}
