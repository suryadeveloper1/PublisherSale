using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - build 200 real renderers and colour them three different ways,
/// reading the batch count, the material count and the heap each time. The
/// numbers are whatever this machine reports.
/// </summary>
public class Q66BatchPanel : LabPanel
{
    public override string TabName { get { return "Colour a thousand crates"; } }

    const int Count = 200;

    static readonly string[] ModeName = { "One shared material", "renderer.material", "Property block" };

    Q66Rig _rig;
    int _mode = -1;
    readonly LabChip[] _chips = new LabChip[3];

    Text _draws, _passes, _inst, _mats, _assets, _heap, _verdict, _live;
    long _heapAtBuild;
    int  _assetsAtBuild;

    protected override void Build()
    {
        BuildExperiment();
        BuildConditions();
    }

    // ---- The experiment ----------------------------------------------------
    void BuildExperiment()
    {
        var card = LabUI.Card(Root, "E", "Two hundred real cubes, coloured three different ways", 0, 0, W, 428);
        LabUI.CardNote(card, Count + " renderers in this scene, measured live");

        for (int i = 0; i < 3; i++)
        {
            int k = i;
            _chips[i] = LabUI.Chip(card, ModeName[i], 28 + i * 262f, 104, 250, 44,
                                   i == 1 ? LabTheme.Red : i == 2 ? LabTheme.Green : LabTheme.Blue,
                                   () => Apply(k), 17);
        }

        _live = LabUI.Label(card, "live",
            "Press one. The cubes are real and in front of the camera, behind this panel - so the first three " +
            "numbers are the renderer's own, read from the editor's statistics rather than drawn as a diagram.",
            LabTheme.Small, LabTheme.InkDim).At(818, 104, W - 874, 46);

        float bw = (W - 56f - 60f) / 6f;
        _draws  = Stat(card, 28 + (bw + 12f) * 0f, 176, bw, "DRAW CALLS",      LabTheme.Amber);
        _passes = Stat(card, 28 + (bw + 12f) * 1f, 176, bw, "SETPASS CALLS",   LabTheme.Amber);
        _inst   = Stat(card, 28 + (bw + 12f) * 2f, 176, bw, "INSTANCED DRAWS", LabTheme.Green);
        _mats   = Stat(card, 28 + (bw + 12f) * 3f, 176, bw, "DISTINCT MATS",   LabTheme.Violet);
        _assets = Stat(card, 28 + (bw + 12f) * 4f, 176, bw, "MATERIALS ALIVE", LabTheme.Red);
        _heap   = Stat(card, 28 + (bw + 12f) * 5f, 176, bw, "HEAP SINCE BUILD", LabTheme.Cyan);

        _verdict = LabUI.Label(card, "v",
            "<b>The straight way to do this is the wrong one.</b>  Touching <b>renderer.material</b> clones the " +
            "material for that one object - so a thousand crates become a thousand materials, a thousand batches, " +
            "and a thousand assets that nothing will ever free.",
            LabTheme.Body, LabTheme.InkMid).At(28, 306, W - 56, 100);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 32, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    void Apply(int mode)
    {
        if (_rig == null)
        {
            _rig = Q66Rig.Build("Q66 Crates", Count);
            _assetsAtBuild = LiveMaterials();
            _heapAtBuild   = GC.GetTotalMemory(false);
        }

        _mode = mode;
        for (int i = 0; i < 3; i++) _chips[i].SetSelected(i == mode);

        if (mode == 0)      _rig.Plain();
        else if (mode == 1) _rig.ColourByMaterial();
        else              { _rig.Plain(); _rig.ColourByBlock(); }

        _verdict.text =
            mode == 0
            ? LabTheme.Tag(LabTheme.Blue) + "<b>One material, so they batch - but they are all the same colour.</b></color>  " +
              "This is the cheap case and the useless one. The whole question is how to keep this batch count while " +
              "giving each crate its own colour."
            : mode == 1
            ? LabTheme.Tag(LabTheme.Red) + "<b>Every cube now owns a private copy of the material.</b></color>  " +
              "Three numbers move at once: distinct materials goes to " + Count + ", the draw calls follow it, and " +
              "the live material count climbs and stays there. Press it a second time and " + Count + " more are " +
              "created - the previous ones are still in memory, because a material a renderer made is an asset that " +
              "nobody owns."
            : LabTheme.Tag(LabTheme.Green) + "<b>Same colours, one material, nothing allocated.</b></color>  " +
              "The property block writes a per-renderer override into the draw, so the material is still shared and " +
              "the objects can still go out together. This is the answer to the question - with GPU Instancing " +
              "ticked on the material, which the rig does in code.";
    }

    static int LiveMaterials()
    {
        return Resources.FindObjectsOfTypeAll<Material>().Length;
    }

    public override void Tick()
    {
        if (_rig == null) return;

#if UNITY_EDITOR
        _draws.text  = UnityEditor.UnityStats.drawCalls.ToString();
        _passes.text = UnityEditor.UnityStats.setPassCalls.ToString();
        _inst.text   = UnityEditor.UnityStats.instancedBatchedDrawCalls.ToString();
#else
        if (_draws.text != "editor")
        {
            _draws.text = _passes.text = _inst.text = "editor";
            _draws.color = _passes.color = _inst.color = LabTheme.InkDim;
        }
#endif
        _mats.text   = _rig.DistinctMaterials().ToString();
        _assets.text = "+" + (LiveMaterials() - _assetsAtBuild);
        _heap.text   = "+" + ((GC.GetTotalMemory(false) - _heapAtBuild) / 1024L) + " KB";
    }

    public void Teardown()
    {
        if (_rig == null) return;
        UnityEngine.Object.Destroy(_rig.gameObject);
        _rig = null;
    }

    // ---- The three conditions ---------------------------------------------
    void BuildConditions()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "C", "Instancing has three conditions, and silence when one fails", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Green).At(0, 0, cw, 3);

        Cond(a, LabUI.CardTop,        cw, "1", "Enable GPU Instancing is ticked on the material.");
        Cond(a, LabUI.CardTop + 62f,  cw, "2", "The shader declares the per-instance property inside an instancing buffer. Shader Graph does this for you.");
        Cond(a, LabUI.CardTop + 138f, cw, "3", "Every object uses the same mesh and the same material - not a copy of it.");

        LabUI.Label(a, "f",
            "Break one and Unity does not warn you. It quietly stops instancing, and the only place that says so is " +
            "the <b>Frame Debugger</b>, which prints the reason next to the draw in plain words.",
            LabTheme.Body, LabTheme.InkMid).At(28, 258, cw - 56, 62);

        var b = LabUI.Card(Root, "F", "So the first thing to check is not the shader", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "\"I turned instancing on and nothing happened\" is nearly always one line somewhere touching " +
            "<b>.material</b> - a colour tween, a hit flash, a selection tint. One of them is enough to give that " +
            "object its own material, and an instanced batch cannot include it.\n\n" +
            "So the fix goes in this order:\n\n" +
            "<b>Search the project for .material first.</b>  Then property block. Then instancing. Then Frame " +
            "Debugger to confirm the batch is actually forming.\n\n" +
            "Doing it the other way round is how people spend an afternoon on a shader that was never the problem.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }

    void Cond(Transform card, float y, float cw, string n, string text)
    {
        LabUI.Label(card, "n", n, 24, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 30, 32);
        LabUI.Label(card, "t", text, LabTheme.Body, LabTheme.InkMid).At(66, y, cw - 122, 70);
    }
}
