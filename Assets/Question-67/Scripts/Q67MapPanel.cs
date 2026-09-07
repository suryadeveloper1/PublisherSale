using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a real second camera, a real RenderTexture and a real minimap,
/// with the numbers read back off them.
/// </summary>
public class Q67MapPanel : LabPanel
{
    public override string TabName { get { return "A minimap, actually running"; } }

    static readonly int[] Sizes = { 64, 128, 256, 512 };

    Q67Map _map;
    RawImage _view;
    readonly LabChip[] _sizeChips = new LabChip[4];
    LabChip _thirdChip, _maskChip;
    Text _mem, _rps, _ms, _seen, _note;

    protected override void Build()
    {
        BuildLive();
        BuildCost();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "M", "One orthographic camera, one RenderTexture, one RawImage", 0, 0, W, 428);
        LabUI.CardNote(card, "rendering live, in this scene");

        var frame = LabUI.Round(card, "F", LabTheme.Surface2, LabUI.CardRadius).At(28, 76, 300, 300);
        _view = LabUI.NewRect(frame.transform, "View").At(4, 4, 292, 292).gameObject.AddComponent<RawImage>();

        for (int i = 0; i < 4; i++)
        {
            int k = i;
            _sizeChips[i] = LabUI.Chip(card, Sizes[i] + " px", 356 + i * 100f, 76, 92, 40,
                                       LabTheme.Blue, () => SetSize(k), 16);
        }
        _thirdChip = LabUI.Chip(card, "Every 3rd frame", 356, 128, 200, 40, LabTheme.Amber, ToggleThird, 16);
        _maskChip  = LabUI.Chip(card, "Culling Mask: markers only", 568, 128, 300, 40, LabTheme.Green, ToggleMask, 16);

        float bw = (W - 28f - 356f - 36f) / 4f;
        _mem  = Stat(card, 356 + (bw + 12f) * 0f, 190, bw, "RENDER TEXTURE MEMORY", LabTheme.Red);
        _rps  = Stat(card, 356 + (bw + 12f) * 1f, 190, bw, "RENDERS PER SECOND",    LabTheme.Blue);
        _ms   = Stat(card, 356 + (bw + 12f) * 2f, 190, bw, "CPU MS PER RENDER",     LabTheme.Amber);
        _seen = Stat(card, 356 + (bw + 12f) * 3f, 190, bw, "THROUGH THE MASK",      LabTheme.Green);

        _note = LabUI.Label(card, "n",
            "<b>Every number here is read off the objects themselves.</b>  The memory is what Unity reports for this " +
            "RenderTexture, the millisecond figure is a Stopwatch around the actual <b>Render()</b> call, and the " +
            "last box counts the renderers this camera's culling mask lets through.",
            LabTheme.Body, LabTheme.InkMid).At(356, 314, W - 384, 100);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 32, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    public override void OnShow()
    {
        if (_map != null) return;
        _map = Q67Map.Build();
        _view.texture = _map.RT;
        SetSize(2);
    }

    void SetSize(int i)
    {
        if (_map == null) return;
        _map.Resize(Sizes[i]);
        _view.texture = _map.RT;
        for (int k = 0; k < 4; k++) _sizeChips[k].SetSelected(k == i);
    }

    void ToggleThird()
    {
        if (_map == null) return;
        _map.Every = _map.Every == 1 ? 3 : 1;
        _thirdChip.SetSelected(_map.Every == 3);
    }

    void ToggleMask()
    {
        if (_map == null) return;
        _map.MarkersOnly = !_map.MarkersOnly;
        _maskChip.SetSelected(_map.MarkersOnly);
    }

    public override void Tick()
    {
        if (_map == null) return;
        _mem.text  = (_map.MemoryBytes() / 1024L) + " KB";
        _rps.text  = _map.RendersPerSecond.ToString();
        _ms.text   = _map.LastMs.ToString("0.00");
        _seen.text = _map.VisibleRenderers().ToString();
    }

    public void Teardown()
    {
        if (_map == null) return;
        Object.Destroy(_map.gameObject);
        _map = null;
    }

    // ---- What it costs -----------------------------------------------------
    void BuildCost()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "C", "A second camera is not free", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "Each camera runs its own culling, its own sorting and its own render. Two full-screen cameras is close " +
            "to twice the GPU work - which is why a minimap that renders the whole city at full resolution every " +
            "frame is such a common and such an expensive mistake.\n\n" +
            "<b>Four knobs, in the order they pay off:</b>\n\n" +
            "Keep the RenderTexture small. Narrow the culling mask so the second camera draws almost nothing. Update " +
            "it every third frame rather than every frame. And turn post-processing off on that camera entirely.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);

        var b = LabUI.Card(Root, "S", "Camera stacking, and its two rules", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "In URP a Base camera has a <b>Stack</b> list, and you put Overlay cameras in it.\n\n" +
            "<b>One Base camera, everything else Overlay.</b>  Two Base cameras drawing to the same target is a " +
            "configuration mistake, not a technique.\n\n" +
            "<b>An Overlay clears depth only.</b>  So it draws on top of what is already there without erasing it - " +
            "which is exactly what a first-person weapon needs.\n\n" +
            "On mobile, keep the stack to two or three. Each entry is another full pass over the frame.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);
    }
}
