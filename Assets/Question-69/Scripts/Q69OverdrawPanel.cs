using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a real ParticleSystem with the count and the size on sliders, so
/// the "fewer particles" instinct can be tested against the arithmetic.
/// </summary>
public class Q69OverdrawPanel : LabPanel
{
    public override string TabName { get { return "Count is the small reason"; } }

    Q69Rig _rig;
    int _count = 500;
    float _size = 0.5f;

    Text _countLabel, _sizeLabel, _live, _area, _ms, _verdict;
    LabChip _bigChip, _smallChip;
    float _smoothed = 16f;

    protected override void Build()
    {
        BuildControls();
        BuildWhy();
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "C", "The same effect, two ways round", 0, 0, W, 428);
        LabUI.CardNote(card, "a real ParticleSystem, driven live");

        _bigChip   = LabUI.Chip(card, "50 big particles",   28,  84, 230, 44, LabTheme.Red,   () => Preset(50, 5f), 17);
        _smallChip = LabUI.Chip(card, "500 small particles", 272, 84, 250, 44, LabTheme.Green, () => Preset(500, 0.5f), 17);

        _countLabel = LabUI.Label(card, "cl", "", LabTheme.Caption, LabTheme.InkDim,
                                  TextAnchor.UpperLeft, FontStyle.Bold).At(28, 148, 494, 18);
        LabUI.Slider(card, 28, 172, 494, 22, 10f, 2000f, _count, LabTheme.Blue,
                     v => { _count = Mathf.RoundToInt(v); Push(); });

        _sizeLabel = LabUI.Label(card, "sl", "", LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(28, 210, 494, 18);
        LabUI.Slider(card, 28, 234, 494, 22, 0.2f, 6f, _size, LabTheme.Amber,
                     v => { _size = v; Push(); });

        float bw = 246f;
        _live = Stat(card, 560 + (bw + 12f) * 0f, 84, bw, "PARTICLES ALIVE",   LabTheme.Blue);
        _area = Stat(card, 560 + (bw + 12f) * 1f, 84, bw, "TOTAL QUAD AREA",   LabTheme.Red);
        _ms   = Stat(card, 560 + (bw + 12f) * 2f, 84, bw, "FRAME MS",          LabTheme.Amber);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(560, 212, W - 616, 100);

        LabUI.Label(card, "n",
            "<b>Particles alive</b> is read from the system. <b>Total quad area</b> is that count times the square of " +
            "the particle size - the amount of surface being shaded, which is the number that actually matters. " +
            "<b>Frame ms</b> is measured here, but a desktop GPU will shrug at all of this; on a phone the same " +
            "change is the frame rate.",
            LabTheme.Small, LabTheme.InkDim).At(28, 288, 494, 124);

        LabUI.Label(card, "f",
            "Try it: 50 particles at size 5 is a far larger bill than 500 at size 0.5, and it looks worse. That is " +
            "the whole answer to this question.",
            LabTheme.Body, LabTheme.InkMid).At(560, 324, W - 616, 60);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    public override void OnShow()
    {
        if (_rig == null) _rig = Q69Rig.Build();
        Push();
    }

    void Preset(int count, float size)
    {
        _count = count;
        _size = size;
        Push();
    }

    void Push()
    {
        _countLabel.text = "MAX PARTICLES  " + _count;
        _sizeLabel.text  = "START SIZE  " + _size.ToString("0.0");
        _bigChip.SetSelected(_size > 3f);
        _smallChip.SetSelected(_size <= 1f);
        if (_rig != null) _rig.Apply(_count, _size);

        float area = _count * _size * _size;
        _verdict.text = area > 400f
            ? LabTheme.Tag(LabTheme.Red) + "<b>This is an expensive effect</b></color>, and reducing the count will " +
              "barely help. The bill is the shaded area, and every one of these particles is a large transparent " +
              "square drawn over the ones behind it."
            : LabTheme.Tag(LabTheme.Green) + "<b>This is a cheap effect</b></color>, however many particles are in " +
              "it. Small quads overlap less, so far fewer pixels get written more than once - and overlapping " +
              "transparent pixels is where nearly all of the cost lives.";
    }

    public override void Tick()
    {
        if (_rig == null) return;
        _smoothed = Mathf.Lerp(_smoothed, Time.unscaledDeltaTime * 1000f, 0.1f);
        _live.text = _rig.LiveParticles().ToString();
        _area.text = Mathf.RoundToInt(_rig.QuadArea()) + " m2";
        _area.color = _rig.QuadArea() > 400f ? LabTheme.Red : LabTheme.Green;
        _ms.text = _smoothed.ToString("0.0");
    }

    public void Teardown()
    {
        if (_rig == null) return;
        Object.Destroy(_rig.gameObject);
        _rig = null;
    }

    // ---- Why ---------------------------------------------------------------
    void BuildWhy()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "W", "Three reasons a particle effect is expensive", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);

        Reason(a, LabUI.CardTop,        cw, "1", "Overdraw",
               "Particles are transparent, so ten stacked over one pixel means that pixel is shaded ten times. This is ninety per cent of it.");
        Reason(a, LabUI.CardTop + 84f,  cw, "2", "Screen area",
               "One particle covering the whole screen costs more than a hundred small ones. Area goes with the square of the size.");
        Reason(a, LabUI.CardTop + 168f, cw, "3", "CPU simulation",
               "Shuriken simulates every particle on the main thread. In the Profiler it shows up as ParticleSystem.Update.");

        var b = LabUI.Card(Root, "S", "So the fixes are about area, not count", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>Smaller particles and shorter lifetimes.</b>  Both cut overlap directly, and both are one field.\n\n" +
            "<b>Trim the empty edges out of the texture.</b>  A smoke sprite is mostly transparent corner, and the " +
            "GPU shades those corners anyway. A tighter mesh is free performance.\n\n" +
            "<b>Turn off Soft Particles and the Lights module on mobile.</b>  Soft particles need the depth texture, " +
            "which is a pass you may not otherwise be paying for.\n\n" +
            "<b>Pool the ones that repeat</b> - hits, footsteps - with Stop Action set to Disable rather than Destroy.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);
    }

    void Reason(Transform card, float y, float cw, string n, string name, string body)
    {
        LabUI.Label(card, "n", n, 24, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 30, 32);
        LabUI.Label(card, "t", name, 19, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(66, y, 260, 28);
        LabUI.Label(card, "b", body, LabTheme.Body, LabTheme.InkMid).At(66, y + 30f, cw - 122, 52);
    }
}
