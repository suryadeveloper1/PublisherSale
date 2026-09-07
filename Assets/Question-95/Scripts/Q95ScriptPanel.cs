using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the script, with the nine faults selectable so each one points at
/// its own line.
/// </summary>
public class Q95ScriptPanel : LabPanel
{
    public override string TabName { get { return "Find the nine"; } }

    int _selected = -1;
    readonly Text[] _lines = new Text[Q95Faults.Source.Length];
    readonly LabChip[] _chips = new LabChip[9];
    Text _why, _fix, _title, _kind;

    protected override void Build()
    {
        BuildCode();
        BuildList();
        BuildDetail();
        Refresh();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "EnemySpawner.cs", 0, 0, 820, 780);
        LabUI.CardNote(card, "nine things are wrong with it");

        for (int i = 0; i < Q95Faults.Source.Length; i++)
        {
            float y = 76 + i * 15.5f;
            LabUI.Label(card, "n", (i + 1).ToString(), 11, LabTheme.InkDim, TextAnchor.MiddleRight)
                .At(24, y, 26, 15);
            _lines[i] = LabUI.Label(card, "l", Q95Faults.Source[i], 12, LabTheme.InkMid, TextAnchor.UpperLeft)
                .At(58, y, 736, 15);
        }
    }

    void BuildList()
    {
        const float x = 844f, cw = 440f;
        var card = LabUI.Card(Root, "F", "Pick one", x, 0, cw, 780);

        for (int i = 0; i < Q95Faults.All.Length; i++)
        {
            int k = i;
            var f = Q95Faults.All[i];
            _chips[i] = LabUI.Chip(card, (i + 1) + "   " + f.Name, 24, 76 + i * 54f, cw - 48, 46,
                                   Q95Faults.Tint(f.Kind), () => { _selected = k; Refresh(); }, 14);
        }

        float bw = (cw - 48f - 20f) / 3f;
        Count(card, 24, bw, LabTheme.Red, Q95Faults.CountOf(Q95Faults.Kind.Crash), "CRASH");
        Count(card, 24 + bw + 10f, bw, LabTheme.Amber, Q95Faults.CountOf(Q95Faults.Kind.Perf), "SLOW");
        Count(card, 24 + (bw + 10f) * 2f, bw, LabTheme.Blue, Q95Faults.CountOf(Q95Faults.Kind.Design), "DESIGN");

        LabUI.Label(card, "o",
            "Say the crashes first, then the performance, then the design. That order shows you understand " +
            "severity before you have finished the list.",
            LabTheme.Small, LabTheme.InkDim).At(24, 648, cw - 48, 110);
    }

    void Count(Transform card, float x, float w, Color c, int n, string label)
    {
        var box = LabUI.Round(card, "N", c.A(0.12f), LabUI.ChipRadius).At(x, 576, w, 52);
        LabUI.Label(box.transform, "v", n.ToString(), 24, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(16, 6, w - 32, 26);
        LabUI.Label(box.transform, "k", label, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft)
            .At(16, 32, w - 32, 16);
    }

    void BuildDetail()
    {
        float x = 1308f, cw = W - x;
        var card = LabUI.Card(Root, "D", "Read it out loud, in three piles", x, 0, cw, 780);

        LabUI.Label(card, "b",
            "<b>Do not read it silently and say it looks fine, and do not recite a list.</b>\n\n" +
            "Read it out loud and sort what you find into three piles: things that will <b>crash</b>, things that " +
            "are <b>slow</b>, and things that are <b>design</b>.\n\n" +
            "That sorting is what separates you from the other candidates even if you miss one or two, because it " +
            "shows you know which of them would ruin the week.",
            LabTheme.Body, LabTheme.InkMid).At(28, 76, cw - 56, 200);

        LabUI.Hairline(card, 28, 296, cw - 56);

        _kind = LabUI.Label(card, "k", "", LabTheme.Caption, LabTheme.InkDim,
                            TextAnchor.UpperLeft, FontStyle.Bold).At(28, 320, cw - 56, 18);
        _title = LabUI.Label(card, "t", "", 22, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, 344, cw - 56, 60);
        _why = LabUI.Label(card, "w", "", LabTheme.Body, LabTheme.InkMid).At(28, 412, cw - 56, 160);
        _fix = LabUI.Label(card, "f", "", LabTheme.Body, LabTheme.Green).At(28, 580, cw - 56, 176);
    }

    void Refresh()
    {
        for (int i = 0; i < _chips.Length; i++) _chips[i].SetSelected(i == _selected);

        for (int i = 0; i < _lines.Length; i++)
        {
            _lines[i].color = LabTheme.InkMid;
            _lines[i].fontStyle = FontStyle.Normal;
        }

        if (_selected < 0)
        {
            _kind.text = "";
            _title.text = "";
            _why.text = "Pick a fault and the line it lives on lights up in the listing.";
            _fix.text = "";
            return;
        }

        var f = Q95Faults.All[_selected];
        int idx = Mathf.Clamp(f.Line - 1, 0, _lines.Length - 1);
        _lines[idx].color = Q95Faults.Tint(f.Kind);
        _lines[idx].fontStyle = FontStyle.Bold;

        _kind.text = f.Kind.ToString().ToUpperInvariant() + "   -   LINE " + f.Line;
        _title.text = f.Name;
        _title.color = Q95Faults.Tint(f.Kind);
        _why.text = f.Why;
        _fix.text = "<b>Fix.</b>  " + f.Fix;
    }
}
