using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - one box against several, with this project's own script count
/// read off disk and the compile time modelled from it.
/// </summary>
public class Q59SplitPanel : LabPanel
{
    public override string TabName { get { return "One box, or several"; } }

    int _scripts = -1;
    int _asmdefs = -1;
    int _split = 1;

    Text _counts, _splitLabel, _wholeTime, _splitTime, _verdict;
    Image _wholeBar, _splitBar;

    protected override void Build()
    {
        BuildPicture();
        BuildModel();
        Scan();
    }

    void BuildPicture()
    {
        var card = LabUI.Card(Root, "P", "By default, every script you write goes in one box", 0, 0, W, 300);

        var one = LabUI.Round(card, "O", LabTheme.Red.A(0.12f), LabUI.CardRadius).At(28, LabUI.CardTop, 700, 92);
        LabUI.Box(one.transform, "acc", LabTheme.Red).At(0, 0, 700, 3);
        LabUI.Label(one.transform, "n", "Assembly-CSharp.dll", 22, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 652, 28);
        LabUI.Label(one.transform, "s", "Gameplay  +  UI  +  AI  +  Tools  +  everything else",
                    LabTheme.Small, LabTheme.InkMid).At(24, 52, 652, 24);

        LabUI.Label(card, "arrow", "one line changes  ->  all of it compiles again", LabTheme.Caption, LabTheme.InkDim)
            .At(28, LabUI.CardTop + 100f, 700, 20);

        string[] boxes = { "Core", "Gameplay", "UI", "Tools" };
        float bw = (700f - 36f) / 4f;
        for (int i = 0; i < 4; i++)
        {
            var b = LabUI.Round(card, "B", LabTheme.Green.A(i == 2 ? 0.22f : 0.10f), LabUI.CardRadius)
                .At(28 + i * (bw + 12f), LabUI.CardTop + 130f, bw, 82);
            LabUI.Box(b.transform, "acc", i == 2 ? LabTheme.Green : LabTheme.Green.A(0.5f)).At(0, 0, bw, 3);
            LabUI.Label(b.transform, "n", boxes[i], 19, i == 2 ? LabTheme.Green : LabTheme.InkMid,
                        TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
        }
        LabUI.Label(card, "arrow2", "one line changes in UI  ->  only UI, and anything depending on it",
                    LabTheme.Caption, LabTheme.InkDim).At(28, LabUI.CardTop + 220f, 700, 20);

        LabUI.Label(card, "b",
            "<b>An Assembly Definition splits the project into separate DLLs.</b>  A change then recompiles its own " +
            "assembly and the ones that depend on it - and nothing else.\n\n" +
            "At two hundred scripts, nobody notices. At two thousand, it is the difference between three seconds " +
            "and forty, forty or fifty times a day.",
            LabTheme.Body, LabTheme.InkMid).At(768, LabUI.CardTop, W - 824, 200);
    }

    void BuildModel()
    {
        var card = LabUI.Card(Root, "M", "This project, and what splitting it would be worth", 0, 324, W, 456);
        LabUI.CardNote(card, "the script count is real - the seconds are a model");

        LabUI.Chip(card, "Count the scripts", 28, LabUI.CardTop, 240, 46, LabTheme.Blue, Scan).AsAction();
        _counts = LabUI.Label(card, "c", "", 20, LabTheme.Ink).At(292, LabUI.CardTop + 10f, 700, 30);

        _splitLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 68f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 92f, 620, 22, 1f, 12f, 1f, LabTheme.Green,
                     v => { _split = Mathf.RoundToInt(v); Refresh(); });

        LabUI.Label(card, "wk", "ONE ASSEMBLY", LabTheme.Caption, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 140f, 400, 18);
        _wholeTime = LabUI.Label(card, "w", "-", 44, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 162f, 400, 56);
        LabUI.Box(card, "wt", LabTheme.Surface2).At(28, LabUI.CardTop + 224f, 620, 22);
        _wholeBar = LabUI.Box(card, "wb", LabTheme.Red).At(28, LabUI.CardTop + 224f, 10, 22);

        LabUI.Label(card, "gk", "SPLIT, CHANGING ONE OF THEM", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 258f, 400, 18);
        _splitTime = LabUI.Label(card, "g", "-", 44, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 280f, 400, 56);
        LabUI.Box(card, "gt", LabTheme.Surface2).At(28, LabUI.CardTop + 342f, 620, 22);
        _splitBar = LabUI.Box(card, "gb", LabTheme.Green).At(28, LabUI.CardTop + 342f, 10, 22);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop + 68f, W - 756, 300);
    }

    void Scan()
    {
        try
        {
            _scripts = Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories).Length;
            _asmdefs = Directory.GetFiles(Application.dataPath, "*.asmdef", SearchOption.AllDirectories).Length;
        }
        catch
        {
            _scripts = -1;
            _asmdefs = -1;
        }
        Refresh();
    }

    void Refresh()
    {
        if (_counts == null) return;

        _counts.text = _scripts < 0
            ? "(could not read the Assets folder - this works in the Editor)"
            : _scripts + " C# files, and " + _asmdefs + " Assembly Definition" + (_asmdefs == 1 ? "" : "s") +
              " in this project";

        int n = Mathf.Max(1, _scripts);
        // A deliberately simple model: fixed overhead plus time per script.
        float whole = 1.2f + n * 0.020f;
        float part  = 1.2f + (n / (float)_split) * 0.020f;

        _splitLabel.text = _split == 1 ? "ONE ASSEMBLY  -  no split" : "SPLIT INTO " + _split + " ASSEMBLIES";
        _wholeTime.text = whole.ToString("0.0") + " s";
        _splitTime.text = part.ToString("0.0") + " s";

        _wholeBar.At(28, LabUI.CardTop + 224f, Mathf.Max(10f, 620f * Mathf.Clamp01(whole / 45f)), 22);
        _splitBar.At(28, LabUI.CardTop + 342f, Mathf.Max(10f, 620f * Mathf.Clamp01(part / 45f)), 22);

        _verdict.text =
            "<b>The script count is read off disk. The seconds are a model</b> - fixed overhead plus a little per " +
            "file - so treat the shape as the point rather than the numbers.\n\n" +
            (_split == 1
                ? "At one assembly, every change costs the whole project. Drag the slider and watch what a split " +
                  "would be worth."
                : "Split " + _split + " ways, a change in one of them costs roughly a " + _split + "th of the " +
                  "compile - because Unity rebuilds that assembly and whatever depends on it, and leaves the rest " +
                  "alone.\n\n" +
                  "Note that the saving flattens off. The fixed overhead does not divide, and each extra DLL adds " +
                  "a little of its own - which is exactly why five to ten assemblies is right and sixty is not.");
    }
}
