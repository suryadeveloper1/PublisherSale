using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - Assets against Library, measured on this machine. The scan is
/// capped so it cannot hang, and says so when it stops early.
/// </summary>
public class Q63SizePanel : LabPanel
{
    public override string TabName { get { return "Measure the Library"; } }

    Text _assets, _library, _ratio, _verdict;
    Image _assetsBar, _libraryBar;
    bool _partial;

    protected override void Build()
    {
        BuildScan();
        BuildTruths();
    }

    void BuildScan()
    {
        var card = LabUI.Card(Root, "S", "Where the project's weight actually is", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Chip(card, "Measure both folders", 28, LabUI.CardTop, 280, 46, LabTheme.Blue, Scan).AsAction();
        LabUI.Label(card, "n",
            "This walks the folders on disk, so it takes a moment on a large project. The scan stops after a few " +
            "seconds and says so rather than freezing.",
            LabTheme.Small, LabTheme.InkDim).At(324, LabUI.CardTop + 6f, 700, 44);

        LabUI.Label(card, "ak", "Assets/", LabTheme.Caption, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 76f, 400, 18);
        _assets = LabUI.Label(card, "a", "-", 44, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 98f, 400, 56);
        LabUI.Box(card, "at", LabTheme.Surface2).At(28, LabUI.CardTop + 160f, 900, 24);
        _assetsBar = LabUI.Box(card, "ab", LabTheme.Green).At(28, LabUI.CardTop + 160f, 10, 24);

        LabUI.Label(card, "lk", "Library/", LabTheme.Caption, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 200f, 400, 18);
        _library = LabUI.Label(card, "l", "-", 44, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 222f, 400, 56);
        LabUI.Box(card, "lt", LabTheme.Surface2).At(28, LabUI.CardTop + 284f, 900, 24);
        _libraryBar = LabUI.Box(card, "lb", LabTheme.Amber).At(28, LabUI.CardTop + 284f, 10, 24);

        _ratio = LabUI.Label(card, "r", "", 26, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 322f, 900, 40);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(968, LabUI.CardTop + 76f, W - 1024, 290);
    }

    void BuildTruths()
    {
        var card = LabUI.Card(Root, "T", "Three true things about that folder", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 3f;

        Truth(card, 28, cw, LabTheme.Green, "It never goes in git",
              "It is entirely derived from Assets and can be rebuilt from scratch on any machine - which is also " +
              "why it is safe to delete when something goes strange.");

        Truth(card, 28 + cw + 12f, cw, LabTheme.Blue, "Deleting it is a real fix",
              "Shaders behaving oddly, an asset that will not import, a stale reference - closing Unity and deleting " +
              "Library genuinely fixes these. It just costs the import time back.");

        Truth(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "Exclude it from antivirus",
              "Unity touches thousands of files in there constantly, and a scanner checking each one can cost " +
              "something like a third of the editor's speed.");

        LabUI.Label(card, "f",
            "<b>And the first-open problem is exactly this folder.</b>  Forty-five minutes on a new machine is " +
            "Unity building the whole of Library from scratch - every texture, model and clip re-imported into the " +
            "form the engine actually uses.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Truth(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 172);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 26);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 56, cw - 44, 106);
    }

    void Scan()
    {
        string assets = Application.dataPath;
        string library = Path.Combine(assets, "..", "Library");

        _partial = false;
        long a = Measure(assets);
        long l = Measure(library);

        _assets.text = Pretty(a);
        _library.text = Pretty(l) + (_partial ? "  (at least)" : "");

        long worst = Mathf.Max(1, (int)Mathf.Max(a / 1024, l / 1024)) * 1024L;
        _assetsBar.At(28, LabUI.CardTop + 160f, Mathf.Max(10f, 900f * (a / (float)worst)), 24);
        _libraryBar.At(28, LabUI.CardTop + 284f, Mathf.Max(10f, 900f * (l / (float)worst)), 24);

        float ratio = a <= 0 ? 0f : l / (float)a;
        _ratio.text = a <= 0 ? "" : "Library is " + ratio.ToString("0.0") + " times the size of Assets";

        _verdict.text =
            "<b>Everything in Library is derived.</b>  Unity imports every asset once and stores the result in the " +
            "form the engine actually uses - and that form is usually several times larger than the source.\n\n" +
            (_partial
                ? "<b>The scan stopped early</b>, so the Library figure is a floor rather than a total. That in " +
                  "itself tells you something: it is large enough that walking it takes real time.\n\n"
                : "") +
            "Which is why a new developer waits forty-five minutes on the first open: none of this exists yet, and " +
            "all of it has to be built.\n\n" +
            "<b>The fix is a shared cache.</b>  Unity Accelerator lets the team reuse each other's imports, and " +
            "forty-five minutes becomes about five. It is one service on one machine on the network, and it is the " +
            "highest-value thing on this whole page.";
    }

    long Measure(string dir)
    {
        long total = 0;
        try
        {
            if (!Directory.Exists(dir)) return 0;
            var sw = Stopwatch.StartNew();
            foreach (string f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
            {
                try { total += new FileInfo(f).Length; } catch { }
                if (sw.ElapsedMilliseconds > 2500) { _partial = true; break; }
            }
        }
        catch { }
        return total;
    }

    static string Pretty(long b)
    {
        if (b >= 1073741824) return (b / 1073741824f).ToString("0.00") + " GB";
        if (b >= 1048576)    return (b / 1048576f).ToString("0.0") + " MB";
        if (b >= 1024)       return (b / 1024f).ToString("0.0") + " KB";
        return b + " B";
    }
}
