using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the three bugs every project has, and the one-line optimisation
/// an interviewer notices immediately.
/// </summary>
public class Q27BugsPanel : LabPanel
{
    public override string TabName { get { return "Three bugs, one free win"; } }

    int _chars = 50, _params = 3, _fps = 60;
    Text _hashLabel, _hashCount, _hashNote;

    protected override void Build()
    {
        BuildBugs();
        BuildHash();
    }

    void BuildBugs()
    {
        var card = LabUI.Card(Root, "B", "Three bugs, and every project has at least one", 0, 0, W, 396);

        float cw = (W - 56f - 24f) / 3f;

        Bug(card, 28, cw, LabTheme.Red, "1", "Has Exit Time was left on",
            "\"The attack fires late\"",
            "Every transition has <b>Has Exit Time</b> ticked by default, which means it waits for the current clip to " +
            "finish before it will move. So the attack starts when the walk cycle reaches its end, not when the " +
            "player pressed the button.",
            "Untick it on anything that has to respond immediately. Leave it on where a clip must finish - a landing, " +
            "a recovery frame.");

        Bug(card, 28 + cw + 12f, cw, LabTheme.Amber, "2", "A trigger got stuck",
            "\"It jumped, ten seconds later\"",
            "A trigger stays set until some transition consumes it. If nothing was listening at the moment it was " +
            "set - wrong state, wrong layer, condition not met - it just waits. Then the state changes and it fires.",
            "ResetTrigger when you leave the relevant state, or use a bool you set and clear yourself. Bools cannot " +
            "queue up behind you.");

        Bug(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "3", "The layer weight is still 0",
            "\"The second layer does nothing\"",
            "A new layer's weight defaults to <b>0</b>, so the mask, the clip and the transitions can all be perfect " +
            "and the character will not move a finger. Nothing warns you.",
            "anim.SetLayerWeight(1, 1f) - and it is worth lerping it rather than snapping, so an aim pose fades in.");

        LabUI.Label(card, "f",
            "Naming these three unprompted is a strong signal in an interview, because all three are things you only " +
            "learn by losing an afternoon to them.",
            LabTheme.Body, LabTheme.InkMid).At(28, 344, W - 56, 44);
    }

    void Bug(Transform card, float x, float cw, Color c, string num, string name, string symptom, string what, string fix)
    {
        var box = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 258);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 30, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 34, 38);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(58, 22, cw - 80, 28);
        LabUI.Label(box.transform, "s", symptom, LabTheme.Small, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Italic)
            .At(22, 60, cw - 44, 24);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.InkMid).At(22, 88, cw - 44, 96);
        LabUI.Hairline(box.transform, 22, 190, cw - 44);
        LabUI.Label(box.transform, "fx", fix, LabTheme.Caption, LabTheme.InkDim).At(22, 200, cw - 44, 50);
    }

    // ---- StringToHash ---------------------------------------------------------
    void BuildHash()
    {
        var card = LabUI.Card(Root, "H", "The one-line optimisation that gets noticed", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#FB7185>// hashes the string, every call, every frame</color>\n" +
            "anim.SetFloat(\"Speed\", moveInput.magnitude);\n\n" +
            "<color=#4ADE80>// hashed once, at load</color>\n" +
            "static readonly int SpeedId = Animator.StringToHash(\"Speed\");\n" +
            "anim.SetFloat(SpeedId, moveInput.magnitude, 0.1f, Time.deltaTime);",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 740, 150);

        LabUI.Label(card, "damp",
            "That third and fourth argument is worth knowing too: it is damping. Unity eases the parameter towards the " +
            "value over that many seconds, so the blend tree glides instead of snapping - without you writing a Lerp.",
            LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 162f, 740, 60);

        // Live arithmetic
        _hashLabel = LabUI.Label(card, "hk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 232f, 740, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 256f, 340, 20, 1f, 200f, _chars, LabTheme.Blue,
                     v => { _chars = Mathf.RoundToInt(v); Refresh(); });
        LabUI.Slider(card, 400, LabUI.CardTop + 256f, 340, 20, 1f, 8f, _params, LabTheme.Amber,
                     v => { _params = Mathf.RoundToInt(v); Refresh(); });

        LabUI.Label(card, "hk2", "STRING HASHES PER SECOND", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(812, LabUI.CardTop, 400, 18);
        _hashCount = LabUI.Label(card, "hc", "", 62, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(812, LabUI.CardTop + 22f, 500, 76);
        _hashNote = LabUI.Label(card, "hn", "", LabTheme.Body, LabTheme.InkMid)
            .At(812, LabUI.CardTop + 106f, W - 868, 160);

        Refresh();
    }

    void Refresh()
    {
        long n = (long)_chars * _params * _fps;
        _hashLabel.text = _chars + " CHARACTERS   x   " + _params + " PARAMETERS EACH   x   " + _fps + " FPS";
        _hashCount.text = n >= 1000 ? (n / 1000f).ToString("0.#") + "K" : n.ToString();
        _hashCount.color = n > 5000 ? LabTheme.Red : n > 1000 ? LabTheme.Amber : LabTheme.Green;

        _hashNote.text =
            "Every one of those hashes a string that has not changed since you typed it.\n\n" +
            "It is not going to be the thing that ruins your frame - but it is free to remove, it takes one line, and " +
            "it is visible in a code sample at a glance. Which is precisely why it is worth doing: an interviewer " +
            "reading your movement script sees either a cached id or a string literal, and forms a view either way.";
    }
}
