using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.UI;

/// <summary>
/// Section 1 - where the memory actually is, read live, with real textures you
/// can create and destroy to watch the native side move.
/// </summary>
public class Q55MemoryPanel : LabPanel
{
    public override string TabName { get { return "Where it actually is"; } }

    readonly List<Texture2D> _made = new List<Texture2D>();
    int _size = 1024;

    Text _total, _mono, _native, _madeLabel, _sizeLabel, _verdict;
    Image _monoBar, _nativeBar;

    protected override void Build()
    {
        BuildReadout();
        BuildMaker();
    }

    void BuildReadout()
    {
        var card = LabUI.Card(Root, "R", "This process, right now", 0, 0, W, 396);
        LabUI.CardNote(card, "UnityEngine.Profiling.Profiler, read every frame");

        float bw = (W - 56f - 24f) / 3f;
        _total  = Stat(card, 28,                 bw, "TOTAL ALLOCATED", LabTheme.Ink);
        _mono   = Stat(card, 28 + bw + 12f,      bw, "MANAGED HEAP  (what GC sees)", LabTheme.Green);
        _native = Stat(card, 28 + (bw + 12f) * 2, bw, "EVERYTHING ELSE  (native)", LabTheme.Red);

        LabUI.Label(card, "pk", "THE SAME NUMBERS, AS A PROPORTION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 186f, W - 56, 18);
        LabUI.Box(card, "tr", LabTheme.Surface2).At(28, LabUI.CardTop + 210f, W - 56, 34);
        _monoBar   = LabUI.Box(card, "mb", LabTheme.Green).At(28, LabUI.CardTop + 210f, 10, 34);
        _nativeBar = LabUI.Box(card, "nb", LabTheme.Red).At(28, LabUI.CardTop + 210f, 10, 34);
        LabUI.Label(card, "leg", "green: the managed heap, which is the only part the garbage collector can touch",
                    LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 252f, W - 56, 24);

        LabUI.Label(card, "b",
            "<b>Most of a game's memory is not C#.</b>  Textures, meshes, audio clips, animation and the engine's " +
            "own data all live on the native side, and the garbage collector has no reach there at all.\n\n" +
            "Which is why a build can be using 900 MB with a 40 MB managed heap - and why studying GC will not " +
            "help you with the crash.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 286f, W - 56, 76);
    }

    Text Stat(Transform card, float x, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, w, 166);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 24, w - 44, 36);
        return LabUI.Label(box.transform, "v", "-", 42, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 66, w - 44, 80);
    }

    void BuildMaker()
    {
        var card = LabUI.Card(Root, "M", "Make some real textures and watch which number moves", 0, 420, W, 360);

        _sizeLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 500, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 500, 22, 256f, 2048f, _size, LabTheme.Amber,
                     v => { _size = Mathf.ClosestPowerOfTwo(Mathf.RoundToInt(v)); Refresh(); });

        LabUI.Chip(card, "Create 5 textures",  28,  LabUI.CardTop + 62f, 230, 46, LabTheme.Red,   Make).AsAction();
        LabUI.Chip(card, "Destroy them all",   274, LabUI.CardTop + 62f, 220, 46, LabTheme.Green, DestroyAll).AsAction();
        LabUI.Chip(card, "Unload unused",      510, LabUI.CardTop + 62f, 200, 46, LabTheme.Blue,
                   () => { Resources.UnloadUnusedAssets(); }).AsAction();

        _madeLabel = LabUI.Label(card, "ml", "", 20, LabTheme.Ink).At(28, LabUI.CardTop + 124f, 700, 30);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(760, LabUI.CardTop, W - 816, 280);

        LabUI.Label(card, "note",
            "<b>Each texture here is uncompressed RGBA32</b>, so it costs width x height x 4 bytes - and it is " +
            "created in code, so it is native memory that no amount of collecting will free. Only destroying it " +
            "will.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 166f, 700, 100);

        Refresh();
    }

    void Make()
    {
        for (int i = 0; i < 5; i++)
        {
            var t = new Texture2D(_size, _size, TextureFormat.RGBA32, false);
            t.name = "Q55_" + _size + "_" + _made.Count;
            _made.Add(t);
        }
        Refresh();
    }

    void DestroyAll()
    {
        for (int i = 0; i < _made.Count; i++)
            if (_made[i] != null) Object.Destroy(_made[i]);
        _made.Clear();
        Refresh();
    }

    public override void Tick()
    {
        long total = Profiler.GetTotalAllocatedMemoryLong();
        long mono = Profiler.GetMonoUsedSizeLong();
        long native = Mathf.Max(0, (int)((total - mono) / 1024L)) * 1024L;

        _total.text  = Pretty(total);
        _mono.text   = Pretty(mono);
        _native.text = Pretty(native);

        float w = W - 56f;
        float monoFrac = total <= 0 ? 0f : Mathf.Clamp01(mono / (float)total);
        _monoBar.At(28, LabUI.CardTop + 210f, Mathf.Max(6f, w * monoFrac), 34);
        _nativeBar.At(28 + w * monoFrac, LabUI.CardTop + 210f, Mathf.Max(6f, w * (1f - monoFrac)), 34);
    }

    void Refresh()
    {
        float mb = _size * (float)_size * 4f / (1024f * 1024f);
        _sizeLabel.text = "TEXTURE SIZE   " + _size + " x " + _size + "   =   " + mb.ToString("0.0") + " MB each";
        _madeLabel.text = _made.Count + " texture" + (_made.Count == 1 ? "" : "s") + " alive  -  about " +
                          (_made.Count * mb).ToString("0.0") + " MB of native memory";

        _verdict.text = _made.Count == 0
            ? "Press <b>Create 5 textures</b> and watch the two numbers above. The managed heap will barely move; " +
              "the native figure will jump by about " + (5f * mb).ToString("0") + " MB.\n\n" +
              "That is the whole point of this question. The garbage collector is not involved in any of it."
            : LabTheme.Tag(LabTheme.Red) + "<b>The native number moved. The managed one did not.</b></color>\n\n" +
              "These are real Texture2D objects. The small C# wrapper is on the managed heap; the pixels are not.\n\n" +
              "<b>And a misconception worth killing:</b> destroying a GameObject does not free its textures. The " +
              "object goes; the material and the texture are assets, and they stay in memory until nothing " +
              "references them and something unloads them.\n\n" +
              "Press Destroy, then Unload unused, and watch the native figure come back down.";
    }

    static string Pretty(long b)
    {
        if (b >= 1073741824) return (b / 1073741824f).ToString("0.00") + " GB";
        if (b >= 1048576)    return (b / 1048576f).ToString("0.0") + " MB";
        if (b >= 1024)       return (b / 1024f).ToString("0.0") + " KB";
        return b + " B";
    }
}
