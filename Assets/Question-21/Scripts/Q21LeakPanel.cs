using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - run the leak as an experiment and print the four counts. The
/// numbers are whatever this machine reports, not a story about what should
/// happen.
/// </summary>
public class Q21LeakPanel : LabPanel
{
    public override string TabName { get { return "Two costs at once"; } }

    const int Spawn = 40;

    enum Step { Idle, Spawned, Destroyed, Unloaded }

    Step _step = Step.Idle;
    int  _base, _afterTouch, _afterDestroy, _afterUnload;
    int  _frames;
    bool _destroyMaterials;
    GameObject _host;

    Text _n0, _n1, _n2, _n3, _delta, _verdict;
    LabChip _tidy;

    protected override void Build()
    {
        BuildExperiment();
        BuildBatching();
    }

    static int LiveMaterials()
    {
        return Resources.FindObjectsOfTypeAll<Material>().Length;
    }

    // ---- The experiment ---------------------------------------------------
    void BuildExperiment()
    {
        var card = LabUI.Card(Root, "Exp", "Cost one: the copy outlives the object", 0, 0, W, 428);
        LabUI.CardNote(card, Spawn + " renderers, measured on this machine");

        LabUI.Chip(card, "Run it", 28, 104, 140, 40, LabTheme.Red, Run).AsAction();
        _tidy = LabUI.Chip(card, "Destroy(mat) as we go", 184, 104, 250, 40, LabTheme.Green, ToggleTidy);
        _tidy.SetSelected(false);
        LabUI.Label(card, "note",
            "Spawn " + Spawn + " renderers, touch .material on each, destroy the GameObjects, then ask Unity to " +
            "unload what nothing references. The material count is read four times along the way.",
            LabTheme.Small, LabTheme.InkDim).At(452, 104, W - 508, 44);

        float bw = (W - 56f - 36f) / 4f;
        _n0 = StepBox(card, 28 + (bw + 12f) * 0f, 176, bw, "1  BEFORE",           LabTheme.InkDim);
        _n1 = StepBox(card, 28 + (bw + 12f) * 1f, 176, bw, "2  AFTER .material",  LabTheme.Red);
        _n2 = StepBox(card, 28 + (bw + 12f) * 2f, 176, bw, "3  AFTER Destroy",    LabTheme.Amber);
        _n3 = StepBox(card, 28 + (bw + 12f) * 3f, 176, bw, "4  AFTER unload",     LabTheme.Green);

        _delta = LabUI.Label(card, "d", "", 26, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, 306, W - 56, 34);
        _verdict = LabUI.Label(card, "v",
            "Press Run. Then tick <b>Destroy(mat) as we go</b> and run it again - the difference between the two is " +
            "the whole of this question.",
            LabTheme.Body, LabTheme.InkMid).At(28, 344, W - 56, 66);
    }

    Text StepBox(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 34, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 44, w - 40, 48);
    }

    void ToggleTidy()
    {
        _destroyMaterials = !_destroyMaterials;
        _tidy.SetSelected(_destroyMaterials);
    }

    void Run()
    {
        if (_step != Step.Idle) return;
        if (_host != null) Object.Destroy(_host);

        _base = LiveMaterials();
        _n0.text = _base.ToString();
        _n1.text = _n2.text = _n3.text = "-";
        _delta.text = "";

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        var shared = new Material(shader);
        shared.name = "Q21_Batch";

        _host = new GameObject("Q21 Leak Host");
        _host.transform.position = new Vector3(0f, 0f, 400f);
        for (int i = 0; i < Spawn; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.SetParent(_host.transform, false);
            Object.Destroy(go.GetComponent<Collider>());
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = shared;
            r.material.color = Color.white;                 // this is the line that allocates
            if (_destroyMaterials) go.AddComponent<Q21Tidy>();
        }

        _afterTouch = LiveMaterials();
        _n1.text = _afterTouch.ToString();
        _step = Step.Spawned;
        _frames = 0;
    }

    public override void Tick()
    {
        if (_step == Step.Idle) return;
        _frames++;

        if (_step == Step.Spawned && _frames > 2)
        {
            Object.Destroy(_host);
            _host = null;
            _step = Step.Destroyed;
            _frames = 0;
            return;
        }

        if (_step == Step.Destroyed && _frames > 2)
        {
            _afterDestroy = LiveMaterials();
            _n2.text = _afterDestroy.ToString();
            Resources.UnloadUnusedAssets();
            _step = Step.Unloaded;
            _frames = 0;
            return;
        }

        if (_step == Step.Unloaded && _frames > 8)
        {
            _afterUnload = LiveMaterials();
            _n3.text = _afterUnload.ToString();
            Report();
            _step = Step.Idle;
        }
    }

    void Report()
    {
        int made = _afterTouch - _base;
        int left = _afterUnload - _base;

        _delta.text = LabTheme.Tag(made > 0 ? LabTheme.Red : LabTheme.InkDim) + "+" + made + " created</color>" +
                      LabTheme.Tag(LabTheme.InkDim) + "   ->   </color>" +
                      LabTheme.Tag(left > 0 ? LabTheme.Red : LabTheme.Green) + left + " still alive" +
                      " after the objects were destroyed</color>";

        _verdict.text = _destroyMaterials
            ? "With <b>Destroy(mat)</b> in OnDestroy the copies go when the objects go. This is the tax you agree to " +
              "pay the moment you touch .material - and forgetting it in one script is enough."
            : (left > 0
                ? "Nothing collected them, because the copy is not the GameObject's property - it is an asset the " +
                  "renderer happened to make. " + Spawn + " enemies is " + Spawn + " of these. A wave every thirty " +
                  "seconds is a slope on the memory graph that nobody can trace back to a line of code."
                : "This build cleaned them up on unload. Do not lean on that: the moment anything still holds a " +
                  "reference, or unload does not run, the copies stay. Owning them explicitly is the only version " +
                  "that always works.");
    }

    // ---- Cost two --------------------------------------------------------------
    void BuildBatching()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "B", "Cost two: it takes batching with it", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "Batching groups objects that share a material. The moment each enemy has its own copy, that grouping is " +
            "gone - and the copies are identical, which is what makes it so annoying.\n\n" +
            "Forty enemies that used to go out together now cost forty SetPass changes, and every one of them was " +
            "bought by a single line that only wanted to change a colour.\n\n" +
            "The Frame Debugger names it plainly: <b>objects have different materials</b>.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);

        var b = LabUI.Card(Root, "E", "And in the editor, sharedMaterial has its own trap", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "Writing to <b>sharedMaterial</b> writes to the asset file. In the editor that happens during Play too, " +
            "and it survives pressing Stop - your test tint is now committed to the project.\n\n" +
            "So the pair of rules is not symmetrical:\n\n" +
            "<b>sharedMaterial</b> - read it, do not write it.\n" +
            "<b>.material</b> - only when you genuinely want one object to own a different material, and then you " +
            "own destroying it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);
    }
}

/// <summary>Cleans up the material this renderer was given, the way you should.</summary>
public class Q21Tidy : MonoBehaviour
{
    void OnDestroy()
    {
        var r = GetComponent<Renderer>();
        if (r != null && r.sharedMaterial != null) Object.Destroy(r.sharedMaterial);
    }
}
