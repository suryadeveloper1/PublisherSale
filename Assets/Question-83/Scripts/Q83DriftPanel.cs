using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - both implementations, side by side, with the same events applied
/// to each. One of them drifts.
/// </summary>
public class Q83DriftPanel : LabPanel
{
    public override string TabName { get { return "Watch it drift"; } }

    const string Sword = "sword_iron";
    const string Potion = "potion_haste";
    const string Curse = "curse_weakness";

    readonly Q83Stat _stat = new Q83Stat();
    readonly Q83Naive _naive = new Q83Naive();

    LabChip _swordChip, _potionChip, _curseChip, _loseChip;
    Text _good, _bad, _drift, _potionTimer, _mods, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildOrder();
        Refresh();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "The same three effects, applied to two implementations", 0, 0, W, 540);
        LabUI.CardNote(card, "both are real code, running here");

        _swordChip  = LabUI.Chip(card, "Sword  +10 flat",        28,  84, 300, 46, LabTheme.Blue,   ToggleSword, 17);
        _potionChip = LabUI.Chip(card, "Potion  +20% for 10 s",  28,  142, 300, 46, LabTheme.Green,  DrinkPotion, 17);
        _curseChip  = LabUI.Chip(card, "Curse  x0.5",            28,  200, 300, 46, LabTheme.Violet, ToggleCurse, 17);
        _loseChip   = LabUI.Chip(card, "Lose the next removal",  28,  258, 300, 46, LabTheme.Red,
                                 () => { _naive.LoseNextRemoval = !_naive.LoseNextRemoval; Refresh(); }, 17);
        LabUI.Chip(card, "Reset both", 28, 316, 180, 46, LabTheme.InkDim,
                   () => { _stat.Mods.Clear(); _naive.Reset(); Refresh(); }, 17).AsAction();

        _potionTimer = LabUI.Label(card, "pt", "", LabTheme.Small, LabTheme.InkDim).At(28, 374, 300, 30);

        // ---- the two results ----
        float bx = 380f, bw = 420f;

        var goodBox = LabUI.Round(card, "G", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(bx, 84, bw, 300);
        LabUI.Box(goodBox.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(goodBox.transform, "k", "MODIFIER LIST - REBUILT FROM BASE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        _good = LabUI.Label(goodBox.transform, "v", "", 56, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(24, 50, bw - 48, 70);
        _mods = LabUI.Label(goodBox.transform, "m", "", LabTheme.Small, LabTheme.InkMid).At(24, 128, bw - 48, 150);

        var badBox = LabUI.Round(card, "B", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(bx + bw + 24f, 84, bw, 300);
        LabUI.Box(badBox.transform, "acc", LabTheme.Red).At(0, 0, bw, 3);
        LabUI.Label(badBox.transform, "k", "ADD AND SUBTRACT ON ONE NUMBER", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        _bad = LabUI.Label(badBox.transform, "v", "", 56, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(24, 50, bw - 48, 70);
        LabUI.Label(badBox.transform, "c",
            "void Equip(Item i)   { attack += i.bonus; }\n" +
            "void Unequip(Item i) { attack -= i.bonus; }",
            15, LabTheme.InkMid).At(24, 128, bw - 48, 60);
        _drift = LabUI.Label(badBox.transform, "d", "", 20, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(24, 200, bw - 48, 70);

        _verdict = LabUI.Label(card, "v",
            "", LabTheme.Body, LabTheme.InkMid).At(380, 404, W - 436, 120);
    }

    void ToggleSword()
    {
        if (_stat.Has(Sword)) { _stat.RemoveAllFrom(Sword); _naive.Undo(10f, 1f); }
        else { _stat.Add(new Q83Mod { Type = Q83ModType.Flat, Amount = 10f, Source = Sword }); _naive.Apply(10f, 1f); }
        Refresh();
    }

    void ToggleCurse()
    {
        if (_stat.Has(Curse)) { _stat.RemoveAllFrom(Curse); _naive.Undo(0f, 0.5f); }
        else { _stat.Add(new Q83Mod { Type = Q83ModType.PercentMult, Amount = 0.5f, Source = Curse }); _naive.Apply(0f, 0.5f); }
        Refresh();
    }

    void DrinkPotion()
    {
        if (_stat.Has(Potion)) return;
        _stat.Add(new Q83Mod
        {
            Type = Q83ModType.PercentAdd, Amount = 0.2f, Source = Potion, Expires = Time.time + 10f,
        });
        _naive.Apply(0f, 1.2f);
        Refresh();
    }

    public override void Tick()
    {
        if (_stat.Expire(Time.time) > 0)
        {
            _naive.Undo(0f, 1.2f);                 // the same expiry, applied to the naive one
            Refresh();
        }

        if (_stat.Has(Potion))
        {
            float left = 0f;
            for (int i = 0; i < _stat.Mods.Count; i++)
                if (_stat.Mods[i].Source == Potion) left = _stat.Mods[i].Expires - Time.time;
            _potionTimer.text = "potion expires in " + Mathf.Max(0f, left).ToString("0.0") + " s";
        }
        else _potionTimer.text = "no potion active";
    }

    void Refresh()
    {
        _swordChip.SetSelected(_stat.Has(Sword));
        _potionChip.SetSelected(_stat.Has(Potion));
        _curseChip.SetSelected(_stat.Has(Curse));
        _loseChip.SetSelected(_naive.LoseNextRemoval);

        float good = _stat.Value;
        _good.text = good.ToString("0.0");
        _bad.text = _naive.Attack.ToString("0.0");

        float diff = _naive.Attack - good;
        bool drifted = Mathf.Abs(diff) > 0.05f;
        _drift.text = drifted ? (diff > 0f ? "+" : "") + diff.ToString("0.0") + " adrift, permanently" : "in step - for now";
        _drift.color = drifted ? LabTheme.Red : LabTheme.InkDim;

        var sb = new System.Text.StringBuilder();
        sb.Append("base 100\n");
        for (int i = 0; i < _stat.Mods.Count; i++)
        {
            var m = _stat.Mods[i];
            sb.Append(m.Type == Q83ModType.Flat ? "+" + m.Amount.ToString("0")
                    : m.Type == Q83ModType.PercentAdd ? "+" + (m.Amount * 100f).ToString("0") + "%"
                    : "x" + m.Amount.ToString("0.0"));
            sb.Append("   ").Append(m.Source).Append("\n");
        }
        sb.Append("\nrecalculated ").Append(_stat.Recalculations)
          .Append(" times, read ").Append(_stat.Reads).Append(" times");
        _mods.text = sb.ToString();

        _verdict.text = drifted
            ? LabTheme.Tag(LabTheme.Red) + "<b>And it will never come back.</b></color>  One missed removal and the " +
              "number is wrong for the rest of the session - through every save, every load and every subsequent " +
              "buff. The list on the left is unaffected, because it never subtracts anything: it throws the answer " +
              "away and builds it again from the base."
            : LabTheme.Tag(LabTheme.Green) + "<b>Both agree, for now.</b></color>  Press <b>Lose the next " +
              "removal</b> and then take something off - a death, a scene reload or two buffs expiring on the same " +
              "frame all do exactly that in a real game. The right-hand number will never be correct again, and the " +
              "bug will be noticed two weeks later.";
    }

    // ---- Order -------------------------------------------------------------
    void BuildOrder()
    {
        var card = LabUI.Card(Root, "O", "And the order is a decision, not a detail", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "b",
            "<b>Flat first, then all the additive percentages added together, then the multiplicative ones.</b>  " +
            "With +10, +20% and x0.5 that is (100 + 10) x 1.2 x 0.5 = 66.\n\n" +
            "Multiply first instead and the same three modifiers give a different answer - which is why the order " +
            "has to be fixed and written down somewhere a designer can read it. Otherwise nobody can predict what " +
            "two items will do together, and balancing becomes guesswork.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 1020, 110);

        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 118);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND KEEP THE SOURCE WITH EACH MODIFIER", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "\"potion_haste\" against every entry it added. When the buff ends, RemoveAllFrom takes them all out in " +
            "one call - no counting, and nothing to miss.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, bw - 48, 60);
    }
}
