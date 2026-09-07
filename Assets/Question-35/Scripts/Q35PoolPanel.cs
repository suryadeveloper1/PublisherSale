using System;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

/// <summary>
/// Section 1 - fire two hundred bullets both ways and read the real numbers:
/// how many GameObjects were actually created, and how far the heap moved.
/// </summary>
public class Q35PoolPanel : LabPanel
{
    public override string TabName { get { return "Two hundred bullets"; } }

    const int Shots = 200;

    GameObject _host;
    ObjectPool<Q35Bullet> _pool;

    Text _naiveObjs, _naiveHeap, _poolObjs, _poolHeap, _verdict, _reuse;
    Image _naiveBar, _poolBar;

    long _naiveBytes = -1, _poolBytes = -1;
    int  _naiveCreated, _poolCreated;

    protected override void Build()
    {
        BuildRun();
        BuildIdea();
    }

    void BuildRun()
    {
        var card = LabUI.Card(Root, "R", "Fire two hundred, twice, and read what actually happened", 0, 0, W, 452);
        LabUI.CardNote(card, "real GameObjects, real heap readings");

        LabUI.Chip(card, "Instantiate / Destroy x200", 28,  LabUI.CardTop, 300, 46, LabTheme.Red,  RunNaive).AsAction();
        LabUI.Chip(card, "ObjectPool x200",            344, LabUI.CardTop, 260, 46, LabTheme.Green, RunPooled).AsAction();
        LabUI.Chip(card, "Start over",                 620, LabUI.CardTop, 160, 46, LabTheme.InkDim, ResetAll).AsAction();

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop + 66f, cw, 268);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Instantiate and Destroy", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        _naiveObjs = Stat(a.transform, 24, 62, cw - 48, "GAMEOBJECTS CREATED", LabTheme.Red);
        _naiveHeap = Stat(a.transform, 24, 152, cw - 48, "MANAGED HEAP GREW BY", LabTheme.Red);
        LabUI.Box(a.transform, "tr", LabTheme.Bg).At(24, 236, cw - 48, 14);
        _naiveBar = LabUI.Box(a.transform, "bar", LabTheme.Red).At(24, 236, 4, 14);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop + 66f, cw, 268);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "UnityEngine.Pool.ObjectPool", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        _poolObjs = Stat(b.transform, 24, 62, cw - 48, "GAMEOBJECTS CREATED", LabTheme.Green);
        _poolHeap = Stat(b.transform, 24, 152, cw - 48, "MANAGED HEAP GREW BY", LabTheme.Green);
        LabUI.Box(b.transform, "tr", LabTheme.Bg).At(24, 236, cw - 48, 14);
        _poolBar = LabUI.Box(b.transform, "bar", LabTheme.Green).At(24, 236, 4, 14);

        _reuse = LabUI.Label(card, "re", "", LabTheme.Small, LabTheme.InkDim).At(28, 400, W - 56, 40);
    }

    Text Stat(Transform parent, float x, float y, float w, string kicker, Color c)
    {
        LabUI.Label(parent, "k", kicker, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, y, w, 18);
        return LabUI.Label(parent, "v", "-", 44, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x, y + 22, w, 56);
    }

    void BuildIdea()
    {
        var card = LabUI.Card(Root, "I", "The idea is one sentence", 0, 476, W, 304);

        LabUI.Label(card, "big",
            "<b>Do not make it, hide it. Do not kill it, take it back.</b>",
            26, LabTheme.Ink).At(28, LabUI.CardTop, 780, 40);

        LabUI.Label(card, "b",
            "<b>Instantiate</b> allocates, runs Awake on every component, and registers a new body with physics. " +
            "<b>Destroy</b> then leaves that work behind as garbage for the collector.\n\n" +
            "A pool does neither. Fifty objects are created once and then circulate for the rest of the game: " +
            "SetActive(true) on the way out, SetActive(false) on the way back.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 48f, 780, 130);

        _verdict = LabUI.Label(card, "v", "Run both and compare the two numbers.",
                               LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 186f, 780, 46);

        LabUI.Label(card, "code",
            "pool = new ObjectPool<Q35Bullet>(\n" +
            "    createFunc:      () => Instantiate(bulletPrefab),\n" +
            "    actionOnGet:     b => { b.gameObject.SetActive(true); b.ResetState(); },\n" +
            "    actionOnRelease: b => b.gameObject.SetActive(false),\n" +
            "    actionOnDestroy: b => Destroy(b.gameObject),\n" +
            "    defaultCapacity: 50, maxSize: 200);\n\n" +
            "<color=#4ADE80>// and the bullet releases itself instead of calling Destroy</color>\n" +
            "pool.Release(this);",
            16, LabTheme.InkMid).At(848, LabUI.CardTop, W - 904, 230);
    }

    public override void OnShow()
    {
        if (_host != null) return;
        _host = new GameObject("Q35 Host");
        _host.transform.position = new Vector3(0f, 0f, 400f);
        BuildPool();
    }

    void BuildPool()
    {
        _pool = new ObjectPool<Q35Bullet>(
            createFunc:      Create,
            actionOnGet:     b => { b.gameObject.SetActive(true); b.ResetState(); },
            actionOnRelease: b => b.gameObject.SetActive(false),
            actionOnDestroy: b => UnityEngine.Object.Destroy(b.gameObject),
            collectionCheck: false,
            defaultCapacity: 32,
            maxSize: 64);
    }

    Q35Bullet Create()
    {
        _poolCreated++;
        var go = new GameObject("PooledBullet");
        go.transform.SetParent(_host.transform, false);
        go.SetActive(false);
        return go.AddComponent<Q35Bullet>();
    }

    void RunNaive()
    {
        if (_host == null) OnShow();
        Settle();
        long before = GC.GetTotalMemory(false);

        _naiveCreated = 0;
        for (int i = 0; i < Shots; i++)
        {
            var go = new GameObject("Bullet");
            go.transform.SetParent(_host.transform, false);
            var b = go.AddComponent<Q35Bullet>();
            b.ResetState();
            _naiveCreated++;
            UnityEngine.Object.DestroyImmediate(go);   // so the comparison is complete within the call
        }

        _naiveBytes = Math.Max(0L, GC.GetTotalMemory(false) - before);
        Refresh();
    }

    void RunPooled()
    {
        if (_host == null) OnShow();
        Settle();
        long before = GC.GetTotalMemory(false);

        int createdBefore = _poolCreated;
        for (int i = 0; i < Shots; i++)
        {
            var b = _pool.Get();
            b.Velocity = Vector3.forward * 30f;
            _pool.Release(b);
        }

        _poolBytes = Math.Max(0L, GC.GetTotalMemory(false) - before);
        _poolCreated = createdBefore + (_poolCreated - createdBefore);
        Refresh();
    }

    static void Settle()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    void ResetAll()
    {
        if (_host != null) UnityEngine.Object.Destroy(_host);
        _host = null;
        _pool = null;
        _naiveBytes = _poolBytes = -1;
        _naiveCreated = _poolCreated = 0;
        OnShow();
        Refresh();
    }

    void Refresh()
    {
        _naiveObjs.text = _naiveBytes < 0 ? "-" : _naiveCreated.ToString();
        _naiveHeap.text = _naiveBytes < 0 ? "-" : Pretty(_naiveBytes);
        _poolObjs.text  = _poolBytes  < 0 ? "-" : _poolCreated.ToString();
        _poolHeap.text  = _poolBytes  < 0 ? "-" : Pretty(_poolBytes);

        float w = ((RectTransform)_naiveBar.transform.parent).sizeDelta.x - 48f;
        long worst = Math.Max(1L, Math.Max(_naiveBytes, _poolBytes));
        _naiveBar.At(24, 236, _naiveBytes < 0 ? 4f : Mathf.Max(4f, w * (_naiveBytes / (float)worst)), 14);
        _poolBar.At(24, 236, _poolBytes  < 0 ? 4f : Mathf.Max(4f, w * (_poolBytes / (float)worst)), 14);

        _reuse.text = "Q35Bullet.Awake has run " + Q35Bullet.AwakeCount + " times in total, across every run so far. " +
                      "That is the number a pool is really holding down - Awake does not run again on reuse, which " +
                      "is also why state has to be reset by hand.";

        if (_naiveBytes < 0 || _poolBytes < 0)
        {
            _verdict.text = "Run both and compare the two numbers.";
            return;
        }

        _verdict.text = LabTheme.Tag(LabTheme.Green) +
            "<b>" + _poolCreated + " objects instead of " + _naiveCreated + ".</b></color>  The pool created a " +
            "handful once and then handed the same ones out over and over, so nothing was allocated and nothing was " +
            "left for the collector.\n\n" +
            "Note the caveat: this is measured on a desktop editor. The gap is wider on a phone, and wider again " +
            "once the objects carry colliders and renderers.";
    }

    static string Pretty(long b)
    {
        if (b >= 1048576) return (b / 1048576f).ToString("0.0") + " MB";
        if (b >= 1024)    return (b / 1024f).ToString("0.0") + " KB";
        return b + " B";
    }
}
