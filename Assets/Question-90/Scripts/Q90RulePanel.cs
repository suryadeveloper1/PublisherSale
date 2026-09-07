using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the extracted rule, checked over its whole truth table without a
/// scene, plus the two other things that have to be injected.
/// </summary>
public class Q90RulePanel : LabPanel
{
    public override string TabName { get { return "A rule you can ask"; } }

    readonly Q90JumpRule _rule = new Q90JumpRule();
    readonly Q90FakeInput _input = new Q90FakeInput();
    readonly Q90Cooldown _cooldown = new Q90Cooldown();

    RectTransform _table;
    LabChip _pressChip;
    Text _staminaLabel, _costLabel, _now, _rng, _cool;
    float _stamina = 40f, _cost = 10f;

    protected override void Build()
    {
        BuildRule();
        BuildInject();
        Refresh();
    }

    void BuildRule()
    {
        var card = LabUI.Card(Root, "R", "One question, answered without loading anything", 0, 0, W, 540);
        LabUI.CardNote(card, "the real rule, evaluated live");

        LabUI.Label(card, "code",
            "public bool CanJump(bool grounded, float stamina, float cost)\n" +
            "    => grounded && stamina >= cost;",
            17, LabTheme.InkMid).At(28, 76, 640, 70);

        _staminaLabel = LabUI.Label(card, "sl", "", LabTheme.Caption, LabTheme.InkDim,
                                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 164, 640, 18);
        LabUI.Slider(card, 28, 188, 640, 22, 0f, 100f, _stamina, LabTheme.Green,
                     v => { _stamina = v; Refresh(); });

        _costLabel = LabUI.Label(card, "cl", "", LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(28, 226, 640, 18);
        LabUI.Slider(card, 28, 250, 640, 22, 0f, 60f, _cost, LabTheme.Amber,
                     v => { _cost = v; Refresh(); });

        _pressChip = LabUI.Chip(card, "Jump pressed", 28, 288, 260, 46, LabTheme.Blue,
                                () => { _input.Pressed = !_input.Pressed; Refresh(); }, 17);

        _now = LabUI.Label(card, "now", "", 24, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, 352, 640, 40);

        LabUI.Label(card, "n",
            "<b>Every combination below is checked by calling the real method</b>, with no GameObject, no Play mode " +
            "and no frame. That is the property being bought - and it is the same property that lets the same rule " +
            "run on a multiplayer server, where there are no GameObjects at all.\n\n" +
            "In the version where all of this lives inside a 300-line PlayerController, checking one of these rows " +
            "means loading a scene, finding the player, arranging the world and pressing Play.",
            LabTheme.Body, LabTheme.InkMid).At(28, 402, 640, 120);

        LabUI.Label(card, "tk", "THE WHOLE TRUTH TABLE, EVALUATED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(720, 76, 500, 18);
        _table = LabUI.NewRect(card, "T").At(720, 104, 560, 420);
    }

    void Refresh()
    {
        _pressChip.SetSelected(_input.Pressed);
        _staminaLabel.text = "STAMINA  " + Mathf.RoundToInt(_stamina);
        _costLabel.text = "JUMP COST  " + Mathf.RoundToInt(_cost);

        bool can = _rule.CanJump(true, _stamina, _cost);
        bool jumps = _input.JumpPressed && can;

        _now.text = jumps
            ? LabTheme.Tag(LabTheme.Green) + "jumps</color>"
            : !_input.JumpPressed
            ? LabTheme.Tag(LabTheme.InkDim) + "no input</color>"
            : LabTheme.Tag(LabTheme.Red) + "refused - not enough stamina</color>";

        Draw();
    }

    void Draw()
    {
        BeginPool();

        Header(0f, "GROUNDED", "STAMINA", "COST", "CANJUMP");

        float[] staminas = { 0f, 5f, 10f, 25f, _stamina };
        bool[] grounds = { true, false };

        int row = 0;
        for (int g = 0; g < grounds.Length; g++)
        for (int s = 0; s < staminas.Length; s++)
        {
            row++;
            bool result = _rule.CanJump(grounds[g], staminas[s], _cost);
            float y = row * 30f;

            Cell(0f,   y, 140f, grounds[g] ? "true" : "false", grounds[g] ? LabTheme.InkMid : LabTheme.InkDim);
            Cell(150f, y, 140f, Mathf.RoundToInt(staminas[s]).ToString(), LabTheme.InkMid);
            Cell(300f, y, 100f, Mathf.RoundToInt(_cost).ToString(), LabTheme.InkDim);
            Cell(410f, y, 140f, result ? "true" : "false", result ? LabTheme.Green : LabTheme.Red);
        }

        EndPool();
    }

    void Header(float y, string a, string b, string c, string d)
    {
        Cell(0f,   y, 140f, a, LabTheme.InkDim);
        Cell(150f, y, 140f, b, LabTheme.InkDim);
        Cell(300f, y, 100f, c, LabTheme.InkDim);
        Cell(410f, y, 140f, d, LabTheme.InkDim);
    }

    void Cell(float x, float y, float w, string text, Color c)
    {
        var t = PoolText(_table);
        t.text = text;
        t.color = c;
        t.fontSize = LabTheme.Small;
        t.fontStyle = FontStyle.Normal;
        t.alignment = TextAnchor.MiddleLeft;
        var rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, 24f);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }

    // ---- The three globals -------------------------------------------------
    void BuildInject()
    {
        var card = LabUI.Card(Root, "I", "And three globals that have to be handed in instead", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 118);
        LabUI.Label(a.transform, "n", "Input", 18, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(22, 14, cw - 44, 24);
        LabUI.Label(a.transform, "b", "currently  " + _input.Name +
                    "\n\nA replay and an AI-driven player fall out of the same interface for free.",
                    LabTheme.Small, LabTheme.InkMid).At(22, 42, cw - 44, 66);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 12f, LabUI.CardTop, cw, 118);
        LabUI.Label(b.transform, "n", "Time", 18, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(22, 14, cw - 44, 24);
        _cool = LabUI.Label(b.transform, "b", "", LabTheme.Small, LabTheme.InkMid).At(22, 42, cw - 44, 66);

        var c = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(28 + (cw + 12f) * 2f, LabUI.CardTop, cw, 118);
        LabUI.Label(c.transform, "n", "Randomness", 18, LabTheme.Violet, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(22, 14, cw - 44, 24);
        _rng = LabUI.Label(c.transform, "b", "", LabTheme.Small, LabTheme.InkMid).At(22, 42, cw - 44, 66);

        // Time: five seconds pass in one line rather than in five seconds.
        _cooldown.Start(3f);
        _cooldown.Advance(5f);
        _cool.text = "cooldown 3 s, then Advance(5f)\n\nRemaining " + _cooldown.Remaining.ToString("0.0") +
                     " s, Ready " + _cooldown.Ready + " - and no waiting happened.";

        string one = Q90Rng.Sequence(42, 5);
        string two = Q90Rng.Sequence(42, 5);
        _rng.text = "seed 42 twice\n\n" + one + "\n" + two +
                    (one == two ? "\nidentical - so a test can assert on it." : "\nnot identical.");
    }
}
