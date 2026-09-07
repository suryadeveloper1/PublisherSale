using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - break it up, and the number appears on its own.</summary>
public class Q99BreakPanel : LabPanel
{
    public override string TabName { get { return "Break it up"; } }

    readonly Q99Estimate _est = new Q99Estimate();
    readonly Text[] _partLabels = new Text[6];
    readonly LabChip[] _newChips = new LabChip[6];
    readonly LabChip[] _scopeChips = new LabChip[6];
    Text _elseLabel, _coding, _total, _range, _spike, _verdict;

    protected override void Build()
    {
        BuildParts();
        BuildOutput();
        Refresh();
    }

    void BuildParts()
    {
        var card = LabUI.Card(Root, "P", "Nobody can estimate an inventory system. Everybody can estimate these.",
                              0, 0, W, 540);
        LabUI.CardNote(card, "move them - the total follows");

        for (int i = 0; i < _est.Parts.Count; i++)
        {
            int k = i;
            var part = _est.Parts[i];
            float y = 84 + i * 70f;

            _partLabels[i] = LabUI.Label(card, "n", "", LabTheme.Caption, LabTheme.InkDim,
                                         TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 560, 18);
            LabUI.Slider(card, 28, y + 24f, 560, 20, 0f, 5f, part.Days, LabTheme.Blue,
                         v => { _est.Parts[k].Days = Mathf.Round(v * 4f) / 4f; Refresh(); });

            _scopeChips[i] = LabUI.Chip(card, "in scope", 616, y, 150, 40, LabTheme.Green,
                                        () => { _est.Parts[k].InScope = !_est.Parts[k].InScope; Refresh(); }, 14);
            _newChips[i] = LabUI.Chip(card, "new to me", 780, y, 160, 40, LabTheme.Amber,
                                      () => { _est.Parts[k].New = !_est.Parts[k].New; Refresh(); }, 14);
        }

        _elseLabel = LabUI.Label(card, "el", "", LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(28, 504, 560, 18);
        LabUI.Slider(card, 616, 508, 324, 20, 0f, 200f, _est.EverythingElsePercent, LabTheme.Violet,
                     v => { _est.EverythingElsePercent = Mathf.Round(v / 5f) * 5f; Refresh(); });

        // ---- outputs on the right ----
        float x = 990f, bw = (W - 28f - x - 24f) / 3f;
        _coding = Stat(card, x + (bw + 12f) * 0f, 84, bw, "CODING DAYS",     LabTheme.Blue);
        _total  = Stat(card, x + (bw + 12f) * 1f, 84, bw, "WITH EVERYTHING", LabTheme.Amber);
        _spike  = Stat(card, x + (bw + 12f) * 2f, 84, bw, "SPIKE FIRST",     LabTheme.Violet);

        LabUI.Label(card, "rk", "WHAT YOU ACTUALLY SAY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(x, 214, W - 28f - x, 18);
        _range = LabUI.Label(card, "r", "", 28, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, 240, W - 28f - x, 80);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(x, 330, W - 28f - x, 190);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 28, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    void Refresh()
    {
        for (int i = 0; i < _est.Parts.Count; i++)
        {
            var p = _est.Parts[i];
            _partLabels[i].text = p.Name.ToUpperInvariant() + "   -   " + p.Days.ToString("0.##") + " DAYS";
            _partLabels[i].color = p.InScope ? LabTheme.InkDim : LabTheme.Line;
            _scopeChips[i].SetSelected(p.InScope);
            _newChips[i].SetSelected(p.New);
        }

        _elseLabel.text = "BUGS, REVIEW, TUNING, EDGE CASES, QA   -   " +
                          _est.EverythingElsePercent.ToString("0") + "% ON TOP";

        _coding.text = _est.CodingDays.ToString("0.##") + " d";
        _total.text = _est.TotalDays.ToString("0.#") + " d";
        _spike.text = _est.UnknownParts == 0 ? "none" : _est.SpikeDays.ToString("0.#") + " d";
        _spike.color = _est.UnknownParts == 0 ? LabTheme.InkDim : LabTheme.Violet;

        _range.text = _est.Low.ToString("0.#") + " to " + _est.High.ToString("0.#") + " days";

        _verdict.text = _est.UnknownParts > 0
            ? LabTheme.Tag(LabTheme.Violet) + "<b>" + _est.UnknownParts + " part" +
              (_est.UnknownParts == 1 ? " is" : "s are") + " new to you.</b></color>  Do not put a number on those " +
              "yet - ask for a <b>timeboxed spike</b> of about half a day each, and give a firm number afterwards. " +
              "That is not hedging; it is the difference between an estimate and a guess.\n\n" +
              "<b>And say the condition out loud with the range:</b>  \"four to six days, assuming drag and drop is " +
              "not in this scope.\"  The condition is what protects both of you later."
            : LabTheme.Tag(LabTheme.Green) + "<b>Everything here is something you have done before.</b></color>  " +
              "This is when a range is safe to give - and it is still a range, because the parts you are confident " +
              "about are the ones that surprise you.\n\n" +
              "<b>Note how much of the total is not coding.</b>  Bug fixing, review, tuning with the designer, edge " +
              "cases and a QA round routinely cost as much again as the code did - and an estimate that leaves them " +
              "out is wrong before anybody starts.";
    }

    void BuildOutput()
    {
        var card = LabUI.Card(Root, "O", "Two numbers, and only one of them is useful", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 120);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "\"Two days.\"", 19, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 16, cw - 48, 26);
        LabUI.Label(a.transform, "b",
            "A number produced without breaking anything down. It fails immediately, and it fails again a fortnight " +
            "later when it turns out to be wrong - and the second failure is the expensive one.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, cw - 48, 62);

        var b = LabUI.Round(card, "B", LabTheme.Amber.A(0.10f), LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop, cw, 120);
        LabUI.Box(b.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "\"I cannot say.\"", 19, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 16, cw - 48, 26);
        LabUI.Label(b.transform, "b",
            "Refusing outright fails too. The person asking has to plan something, and \"I cannot say\" leaves them " +
            "with nothing at all - so they will make a number up instead, and it will be yours to deliver.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, cw - 48, 62);
    }
}
