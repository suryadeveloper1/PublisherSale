using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - give each system its own generator, and show that interference
/// then does nothing.
/// </summary>
public class Q56IsolatePanel : LabPanel
{
    public override string TabName { get { return "One generator each"; } }

    const int Count = 6;

    readonly int[] _levelRun = new int[Count];
    readonly int[] _levelRunAgain = new int[Count];
    bool _has;
    bool _interfere;

    LabChip _interfereChip;
    Text _rowA, _rowB, _verdict;

    protected override void Build()
    {
        BuildDemo();
        BuildWhy();
        Refresh();
    }

    void BuildDemo()
    {
        var card = LabUI.Card(Root, "D", "The same test, with a private generator", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#4ADE80>// each system gets its own - nobody disturbs anybody</color>\n" +
            "readonly System.Random rng = new System.Random(seed);\n" +
            "int rooms = rng.Next(5, 12);",
            18, LabTheme.InkMid).At(28, LabUI.CardTop, 820, 100);

        LabUI.Chip(card, "Generate twice", 28, LabUI.CardTop + 116f, 240, 46, LabTheme.Blue, Run).AsAction();
        _interfereChip = LabUI.Chip(card, "another system calls Random in between",
                                    284, LabUI.CardTop + 116f, 420, 46, LabTheme.Red,
                                    () => { _interfere = !_interfere; Refresh(); }, 15);

        LabUI.Label(card, "ak", "FIRST TIME", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 184f, 300, 18);
        _rowA = LabUI.Label(card, "a", "-", 30, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 206f, W - 56, 44);

        LabUI.Label(card, "bk", "SECOND TIME, SAME SEED", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 262f, 400, 18);
        _rowB = LabUI.Label(card, "b", "-", 30, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 284f, W - 56, 44);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(900, LabUI.CardTop, W - 956, 220);
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "W", "Two generators, two different jobs", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 176);
        LabUI.Box(a.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "UnityEngine.Random", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "One shared generator for the whole project, with convenient helpers - Random.insideUnitSphere, " +
            "Random.ColorHSV.\n\n" +
            "Perfect for things where it does not matter: a bit of scatter, a particle's lifetime, which idle " +
            "animation plays.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 116);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 176);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "System.Random, one per system", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "An instance you own, seeded by you, advanced only by you.\n\n" +
            "For anything that has to be reproducible: level generation, loot tables, enemy layouts, anything a " +
            "player might report a bug about.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 116);

        LabUI.Label(card, "f",
            "<b>The rule:</b> if you would ever want to reproduce it exactly, it needs its own generator. If it " +
            "genuinely does not matter, the global one is fine and more convenient.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Run()
    {
        var rngA = new System.Random(42);
        for (int i = 0; i < Count; i++) _levelRun[i] = rngA.Next(0, 1000);

        // Something else uses the global generator in between. It changes nothing here.
        if (_interfere) { float _ = Random.value; Random.InitState(Random.Range(0, 99999)); }

        var rngB = new System.Random(42);
        for (int i = 0; i < Count; i++) _levelRunAgain[i] = rngB.Next(0, 1000);

        _has = true;
        Refresh();
    }

    void Refresh()
    {
        _interfereChip.SetSelected(_interfere);
        _rowA.text = _has ? Join(_levelRun) : "-";
        _rowB.text = _has ? Join(_levelRunAgain) : "-";

        if (!_has)
        {
            _verdict.text = "Press Generate twice. Then turn the interference on and press it again.";
            return;
        }

        bool same = true;
        for (int i = 0; i < Count; i++) if (_levelRun[i] != _levelRunAgain[i]) same = false;
        _rowA.color = _rowB.color = same ? LabTheme.Green : LabTheme.Red;

        _verdict.text = same
            ? LabTheme.Tag(LabTheme.Green) + "<b>Identical, and it stays identical.</b></color>\n\n" +
              (_interfere
                ? "The global generator was disturbed in between - reseeded entirely, in fact - and this sequence " +
                  "did not move at all.\n\nThat is the whole reason to own your generator: nothing else in the " +
                  "project can reach it."
                : "Now turn on the interference and press Generate again. On the previous tab that broke " +
                  "everything. Here it will change nothing.")
            : LabTheme.Tag(LabTheme.Red) + "<b>Different - which should not happen here.</b></color>  A private " +
              "System.Random seeded with the same number is not reachable by anything else.";
    }

    static string Join(int[] a)
    {
        string s = "";
        for (int i = 0; i < a.Length; i++) s += (i > 0 ? "    " : "") + a[i].ToString("000");
        return s;
    }
}
