using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the fix real shooters actually use: do not give the bullet a
/// Rigidbody at all. Move it yourself and raycast the segment you just covered.
/// </summary>
public class Q15RaycastBulletPanel : LabPanel
{
    public override string TabName { get { return "The raycast bullet"; } }

    const float LaneW = 1736f, LaneH = 170f;
    const float WallX = 1240f;

    RectTransform _lane;
    Text _stat;
    float _t, _lastX, _x;
    bool _hit;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Ray", "No Rigidbody at all - just a ray along the path you covered", 0, 0, W, 430);
        LabUI.CardNote(card, "the pale band is the segment that gets raycast each frame");

        var lane = LabUI.Box(card, "l", LabTheme.Bg).At(28, LabUI.CardTop, LaneW, LaneH);
        lane.gameObject.AddComponent<RectMask2D>();
        _lane = (RectTransform)lane.transform;

        _stat = LabUI.Label(card, "s", "", LabTheme.Body, LabTheme.InkMid).At(28, 260, W - 56, 50);

        LabUI.Label(card, "c",
            "private Vector3 lastPos;\n\n" +
            "void Update()\n" +
            "{\n" +
            "    transform.position += transform.forward * speed * Time.deltaTime;\n" +
            "\n" +
            "    Vector3 delta = transform.position - lastPos;\n" +
            "    if (Physics.Raycast(lastPos, delta.normalized, out RaycastHit hit, delta.magnitude, hitMask))\n" +
            "        HitSomething(hit);      <color=#4ADE80>// the whole gap is covered - tunnelling cannot happen</color>\n" +
            "\n" +
            "    lastPos = transform.position;\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(28, 316, W - 56, 100);

        BuildFixes();
    }

    void BuildFixes()
    {
        var card = LabUI.Card(Root, "Fix", "Three ways out, and what each one costs", 0, 454, W, 326);

        LabUI.Label(card, "h1", "FIX",            LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 380, 20);
        LabUI.Label(card, "h2", "HOW",            LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(440,  LabUI.CardTop, 640, 20);
        LabUI.Label(card, "h3", "WHAT IT COSTS",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1120, LabUI.CardTop, 644, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 106, LabTheme.Amber, "Continuous collision",
            "Rigidbody, Collision Detection, Continuous. Continuous Dynamic if it spins fast as well.",
            "More CPU per body. Put it on the bullet and the car, never on everything.");
        Row(card, 162, LabTheme.Red, "Smaller Fixed Timestep",
            "Project Settings, Time, 0.02 down to 0.01.",
            "Doubles the cost of ALL your physics to fix one object. Last resort.");
        Row(card, 218, LabTheme.Green, "Raycast the bullet instead",
            "Do not give it a Rigidbody. Move it in Update and raycast from the last position to this one.",
            "Cheapest and the most reliable. This is what shipped shooters do.");
    }

    void Row(Transform card, float y, Color c, string fix, string how, string cost)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 30);
        LabUI.Label(card, "a", fix,  18, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 390, 44);
        LabUI.Label(card, "b", how,  16, LabTheme.Ink,    TextAnchor.UpperLeft).At(440,  y, 660, 44);
        LabUI.Label(card, "c", cost, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1120, y, 644, 44);
    }

    // =========================================================================
    public override void OnShow() { _t = 0f; _x = 40f; _lastX = 40f; _hit = false; }

    public override void Tick()
    {
        _t += Time.deltaTime;

        if (!_hit)
        {
            _lastX = _x;
            _x += 1250f * Time.deltaTime;

            // the ray covers everything between lastX and x, so the wall cannot be missed
            if (_lastX < WallX && _x >= WallX) { _hit = true; _x = WallX; }
        }
        else if (_t > 2.4f)
        {
            _t = 0f; _x = 40f; _lastX = 40f; _hit = false;
        }

        Draw();

        _stat.text = _hit
            ? LabTheme.Tag(LabTheme.Green) + "Hit, at exactly the wall.</color>  The bullet had already moved past " +
              "it this frame, but the ray covered the gap, so the hit was found and the position corrected."
            : "Moving " + (1250f * Time.deltaTime).ToString("0") + " units this frame. The pale band behind it is " +
              "the segment being raycast, so nothing can slip between two frames.";
    }

    void Draw()
    {
        BeginPool();

        var wall = PoolBox(_lane);
        wall.color = LabTheme.InkMid;
        wall.At(WallX, 12f, 8f, LaneH - 24f);

        var wl = PoolText(_lane);
        wl.text = "thin wall";
        wl.fontSize = 12;
        wl.color = LabTheme.InkDim;
        wl.alignment = TextAnchor.UpperCenter;
        wl.At(WallX - 50f, LaneH - 26f, 110f, 18f);

        var band = PoolBox(_lane);
        band.color = LabTheme.Green.A(0.22f);
        band.At(_lastX, LaneH * 0.5f - 14f, Mathf.Max(2f, _x - _lastX), 28f);

        var lp = PoolText(_lane);
        lp.text = "lastPos";
        lp.fontSize = 12;
        lp.color = LabTheme.InkDim;
        lp.alignment = TextAnchor.UpperCenter;
        lp.At(_lastX - 50f, LaneH * 0.5f + 20f, 100f, 18f);

        var b = PoolBox(_lane);
        b.color = _hit ? LabTheme.Green : LabTheme.Amber;
        b.sprite = LabTheme.RoundedRect(6);
        b.type = Image.Type.Sliced;
        b.pixelsPerUnitMultiplier = 1f;
        b.At(_x - 14f, LaneH * 0.5f - 11f, 28f, 22f);

        if (_hit)
        {
            var flash = PoolBox(_lane);
            flash.color = LabTheme.Green.A(0.5f);
            flash.sprite = LabTheme.RoundedRect(12);
            flash.type = Image.Type.Sliced;
            flash.pixelsPerUnitMultiplier = 1f;
            flash.At(WallX - 26f, LaneH * 0.5f - 26f, 52f, 52f);
        }

        EndPool();
    }
}
