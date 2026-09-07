using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the same seed twice, and then what one unrelated call does to it.
/// Real UnityEngine.Random, run here.
/// </summary>
public class Q56SeedPanel : LabPanel
{
    public override string TabName { get { return "Same seed, same level"; } }

    const int Count = 6;

    int _seed = 42;
    bool _interfere;

    readonly int[] _runA = new int[Count];
    readonly int[] _runB = new int[Count];
    bool _hasA, _hasB;

    LabChip _interfereChip;
    Text _seedLabel, _rowA, _rowB, _verdict;

    protected override void Build()
    {
        BuildRuns();
        BuildCode();
        Refresh();
    }

    void BuildRuns()
    {
        var card = LabUI.Card(Root, "R", "Generate the same level twice", 0, 0, W, 452);
        LabUI.CardNote(card, "real UnityEngine.Random, run on this machine");

        _seedLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 500, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 500, 22, 1f, 9999f, _seed, LabTheme.Blue,
                     v => { _seed = Mathf.RoundToInt(v); _hasA = _hasB = false; Refresh(); });

        LabUI.Chip(card, "Generate  (run A)", 560, LabUI.CardTop + 4f, 240, 46, LabTheme.Blue,  () => Run(true)).AsAction();
        LabUI.Chip(card, "Generate  (run B)", 816, LabUI.CardTop + 4f, 240, 46, LabTheme.Green, () => Run(false)).AsAction();

        _interfereChip = LabUI.Chip(card, "another system calls Random once",
                                    1072, LabUI.CardTop + 4f, 380, 46, LabTheme.Red,
                                    () => { _interfere = !_interfere; Refresh(); }, 15);

        LabUI.Label(card, "ak", "RUN A", LabTheme.Caption, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 80f, 200, 18);
        _rowA = LabUI.Label(card, "a", "-", 30, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 102f, W - 56, 44);

        LabUI.Label(card, "bk", "RUN B", LabTheme.Caption, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 158f, 200, 18);
        _rowB = LabUI.Label(card, "b", "-", 30, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 180f, W - 56, 44);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(28, LabUI.CardTop + 244f, W - 84, 130);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And the two lines that make a bug report reproducible", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "int seed = System.Environment.TickCount;\n" +
            "Debug.Log($\"Level seed: {seed}\");      <color=#4ADE80>// and into the save file too</color>\n" +
            "Random.InitState(seed);\n" +
            "GenerateLevel();",
            18, LabTheme.InkMid).At(28, LabUI.CardTop, 820, 130);

        LabUI.Label(card, "b",
            "<b>Determinism is one sentence:</b> the same seed and the same inputs always produce the same result.\n\n" +
            "Which turns a bug report from \"the level was broken\" into a number you can type in and see exactly " +
            "what the player saw. It is also the foundation of replays, and of making multiplayer cheap.\n\n" +
            "Log the seed and put it in the save file. It costs two lines and it is the difference between " +
            "reproducing a procedural bug in a minute and never reproducing it at all.",
            LabTheme.Body, LabTheme.InkMid).At(900, LabUI.CardTop, W - 956, 200);

        LabUI.Label(card, "f",
            "The exercise: press Generate twice with the switch off, then turn it on and press Generate again.",
            LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 148f, 820, 40);
    }

    void Run(bool isA)
    {
        Random.InitState(_seed);

        // This is the whole bug: something else, somewhere, using the same generator.
        if (_interfere) { float _ = Random.value; }

        var target = isA ? _runA : _runB;
        for (int i = 0; i < Count; i++) target[i] = Random.Range(0, 1000);

        if (isA) _hasA = true; else _hasB = true;
        Refresh();
    }

    void Refresh()
    {
        _seedLabel.text = "SEED   " + _seed;
        _interfereChip.SetSelected(_interfere);

        _rowA.text = _hasA ? Join(_runA) : "-";
        _rowB.text = _hasB ? Join(_runB) : "-";

        if (!_hasA || !_hasB)
        {
            _verdict.text = "Press <b>Generate (run A)</b> and then <b>Generate (run B)</b>, with the same seed.";
            _rowA.color = _rowB.color = LabTheme.Ink;
            return;
        }

        bool same = true;
        for (int i = 0; i < Count; i++) if (_runA[i] != _runB[i]) same = false;

        _rowA.color = _rowB.color = same ? LabTheme.Green : LabTheme.Red;

        _verdict.text = same
            ? LabTheme.Tag(LabTheme.Green) + "<b>Identical.</b></color>  Same seed, same sequence, same level - " +
              "every time, on any machine.\n\n" +
              "Now turn on <b>another system calls Random once</b> and press Generate again. Nothing about your " +
              "generator changed."
            : LabTheme.Tag(LabTheme.Red) + "<b>Different, with the same seed.</b></color>\n\n" +
              "One call to Random.value by something completely unrelated - a particle system, a UI animation, an " +
              "idle flourish - moved the shared generator on by one, and every number after it shifted.\n\n" +
              "<b>UnityEngine.Random is global.</b>  Anything in the project can advance it, so a level that " +
              "depends on it is only reproducible until somebody adds a sparkle. This is a genuinely hard bug to " +
              "find, because the code that broke it is nowhere near the code that failed.";
    }

    static string Join(int[] a)
    {
        string s = "";
        for (int i = 0; i < a.Length; i++) s += (i > 0 ? "    " : "") + a[i].ToString("000");
        return s;
    }
}
