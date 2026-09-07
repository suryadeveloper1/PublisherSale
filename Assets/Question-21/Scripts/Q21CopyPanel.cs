using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - three real cubes on one real material asset. Touch .material and
/// watch the names, the instance ids and the sharing count change for real.
/// </summary>
public class Q21CopyPanel : LabPanel
{
    public override string TabName { get { return "The copy you never asked for"; } }

    Q21Rig _rig;
    readonly Text[] _name = new Text[Q21Rig.Count];
    readonly Text[] _id   = new Text[Q21Rig.Count];
    readonly Text[] _tag  = new Text[Q21Rig.Count];
    Text _sharing, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildPicture();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "Live", "Three renderers, one material asset - until you touch .material", 0, 0, W, 452);
        _sharing = LabUI.CardNote(card, "");

        LabUI.Chip(card, "renderer.sharedMaterial.color = ...", 28,  104, 320, 40, LabTheme.Green, TintShared).AsAction();
        LabUI.Chip(card, "renderer.material.color = ...",       364, 104, 300, 40, LabTheme.Red,   TintInstanced).AsAction();
        LabUI.Chip(card, "Rebuild the three",                   680, 104, 190, 40, LabTheme.InkDim, Rebuild).AsAction();

        LabUI.Label(card, "note",
            "Both lines look like they are setting a colour. Only one of them quietly allocates.",
            LabTheme.Small, LabTheme.InkDim).At(888, 114, W - 944, 24);

        LabUI.Hairline(card, 28, 168, W - 56);
        LabUI.Label(card, "h1", "RENDERER",          LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  182, 200, 18);
        LabUI.Label(card, "h2", "sharedMaterial.name", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(240, 182, 380, 18);
        LabUI.Label(card, "h3", "INSTANCE ID",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(640, 182, 240, 18);
        LabUI.Label(card, "h4", "POINTING AT",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(900, 182, 360, 18);

        for (int i = 0; i < Q21Rig.Count; i++)
        {
            float y = 210f + i * 52f;
            LabUI.Box(card, "d", LabTheme.Blue).At(28, y + 4, 3, 30);
            LabUI.Label(card, "n", "Enemy " + (i + 1), 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y + 6, 200, 24);
            _name[i] = LabUI.Label(card, "m", "-", 17, LabTheme.InkMid).At(240, y + 6, 400, 24);
            _id[i]   = LabUI.Label(card, "i", "-", 17, LabTheme.InkDim).At(640, y + 6, 240, 24);
            _tag[i]  = LabUI.Label(card, "t", "-", 17, LabTheme.Green).At(900, y + 6, 380, 24);
        }

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 378, W - 56, 62);
    }

    void BuildPicture()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "A", "sharedMaterial - one asset, three arrows", 0, 476, cw, 304);
        LabUI.Box(a, "acc", LabTheme.Green).At(0, 0, cw, 3);
        Diagram(a, cw, true);

        var b = LabUI.Card(Root, "B", ".material - three assets, three arrows", cw + 24f, 476, cw, 304);
        LabUI.Box(b, "acc", LabTheme.Red).At(0, 0, cw, 3);
        Diagram(b, cw, false);
    }

    void Diagram(Transform card, float cw, bool shared)
    {
        Color c = shared ? LabTheme.Green : LabTheme.Red;
        float boxW = (cw - 56f - 24f) / 3f;

        if (shared)
        {
            var top = LabUI.Round(card, "asset", c.A(0.16f), LabUI.ChipRadius).At((cw - 240f) / 2f, LabUI.CardTop, 240, 42);
            LabUI.Label(top.transform, "t", "Enemy_Red.mat", 17, c, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                var top = LabUI.Round(card, "asset", c.A(0.16f), LabUI.ChipRadius)
                    .At(28 + i * (boxW + 12f), LabUI.CardTop, boxW, 42);
                LabUI.Label(top.transform, "t", "Enemy_Red\n(Instance)", 13, c, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
            }
        }

        for (int i = 0; i < 3; i++)
        {
            LabUI.Box(card, "wire", LabTheme.Line).At(28 + i * (boxW + 12f) + boxW * 0.5f, LabUI.CardTop + 46, 1, 30);
            var e = LabUI.Round(card, "e", LabTheme.Surface2, LabUI.ChipRadius)
                .At(28 + i * (boxW + 12f), LabUI.CardTop + 78, boxW, 42);
            LabUI.Label(e.transform, "t", "Enemy " + (i + 1), 16, LabTheme.Ink, TextAnchor.MiddleCenter).Fill();
        }

        LabUI.Label(card, "cap",
            shared ? "One material, so the renderer state is set once and all three go out together. Change the asset "
                   + "and every enemy in the game changes with it."
                   : "Three materials, so three SetPass changes and three objects sitting in memory that nothing "
                   + "will ever collect for you.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 138, cw - 56, 96);
    }

    public override void OnShow()
    {
        if (_rig == null) Rebuild();
    }

    void Rebuild()
    {
        if (_rig != null) Object.Destroy(_rig.gameObject);
        _rig = Q21Rig.Build("Q21 Rig");
        Refresh();
    }

    void TintShared()
    {
        if (_rig == null) return;
        _rig.TintShared(new Color(0.35f, 0.71f, 1f));
        Refresh();
    }

    void TintInstanced()
    {
        if (_rig == null) return;
        _rig.TintInstanced(new Color(1f, 0.71f, 0.33f));
        Refresh();
    }

    void Refresh()
    {
        if (_rig == null) return;
        int sharing = _rig.SharingAsset();

        for (int i = 0; i < Q21Rig.Count; i++)
        {
            bool onAsset = _rig.Renderers[i].sharedMaterial == _rig.Shared;
            _name[i].text = _rig.MaterialName(i);
            _name[i].color = onAsset ? LabTheme.InkMid : LabTheme.Red;
            _id[i].text   = _rig.MaterialId(i);
            _tag[i].text  = onAsset ? "the asset" : "its own copy";
            _tag[i].color = onAsset ? LabTheme.Green : LabTheme.Red;
        }

        _sharing.text = sharing + " of 3 still on the asset";
        _verdict.text = sharing == Q21Rig.Count
            ? LabTheme.Tag(LabTheme.Green) + "<b>All three ids match.</b></color>  Writing through sharedMaterial " +
              "changed the asset itself, so nothing was allocated and nothing was left behind."
            : LabTheme.Tag(LabTheme.Red) + "<b>Three different ids, and the name now ends in (Instance).</b></color>  " +
              "Unity made a copy the moment .material was read - the assignment had nothing to do with it. " +
              "Copies made so far: " + _rig.Orphaned + ".";
    }
}
