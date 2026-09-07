using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Base class for one tab's content.</summary>
public abstract class LabPanel
{
    public RectTransform Root;
    public float W, H;

    /// <summary>Label shown on the tab.</summary>
    public abstract string TabName { get; }

    public void Create(Transform parent, float w, float h)
    {
        W = w; H = h;
        Root = LabUI.NewRect(parent, "Panel_" + GetType().Name);
        Root.anchoredPosition = Vector2.zero;
        Root.sizeDelta = new Vector2(w, h);
        Build();
    }

    protected abstract void Build();

    public virtual void Tick()      { }   // from the scene's Update
    public virtual void FixedTick() { }   // from the scene's FixedUpdate
    public virtual void OnShow()    { }

    public void SetVisible(bool v)
    {
        if (Root == null) return;
        Root.gameObject.SetActive(v);
        if (v) OnShow();
    }

    // ---- Reusable elements for anything drawn fresh every frame -------------
    readonly List<Image> _boxPool  = new List<Image>();
    readonly List<Text>  _textPool = new List<Text>();
    int _boxUsed, _textUsed;

    protected void BeginPool() { _boxUsed = 0; _textUsed = 0; }

    protected Image PoolBox(Transform parent)
    {
        while (_boxPool.Count <= _boxUsed)
            _boxPool.Add(LabUI.Box(parent, "block", Color.white));
        var b = _boxPool[_boxUsed++];
        b.gameObject.SetActive(true);
        return b;
    }

    protected Text PoolText(Transform parent)
    {
        while (_textPool.Count <= _textUsed)
            _textPool.Add(LabUI.Label(parent, "t", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.MiddleCenter));
        var t = _textPool[_textUsed++];
        t.gameObject.SetActive(true);
        return t;
    }

    protected void EndPool()
    {
        for (int i = _boxUsed;  i < _boxPool.Count;  i++) _boxPool[i].gameObject.SetActive(false);
        for (int i = _textUsed; i < _textPool.Count; i++) _textPool[i].gameObject.SetActive(false);
    }
}
