using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the three doors, running. A real camera sweeps a real grid; the
/// frustum test is Unity's own, the wall test is a real linecast against a real
/// collider, and the LOD level comes from the real on-screen size.
/// </summary>
public class Q70CullPanel : LabPanel
{
    public override string TabName { get { return "Three doors, running"; } }

    const float MapSize = 452f;
    const float Half = 38f;                       // world metres shown either side of centre

    Q70World _world;
    RectTransform _map;
    LabChip _occChip, _lodChip;
    Text _out, _occ, _lod, _drawn, _tris, _verdict;

    protected override void Build()
    {
        BuildMap();
        BuildOrder();
    }

    void BuildMap()
    {
        var card = LabUI.Card(Root, "M", "One camera turning on the spot, and what survives each test", 0, 0, W, 540);
        LabUI.CardNote(card, "169 real objects, classified every frame");

        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, MapSize, MapSize);
        _map = LabUI.NewRect(frame.transform, "Map").At(0, 0, MapSize, MapSize);

        _occChip = LabUI.Chip(card, "Occlusion culling", 512, 76, 240, 44, LabTheme.Amber, ToggleOcc, 17);
        _lodChip = LabUI.Chip(card, "LOD", 764, 76, 140, 44, LabTheme.Cyan, ToggleLod, 17);
        LabUI.Label(card, "fc",
            "Frustum culling has no switch here, because it has none in Unity either - it always runs.",
            LabTheme.Small, LabTheme.InkDim).At(920, 76, W - 976, 44);

        float bw = (W - 28f - 512f - 48f) / 5f;
        _out   = Stat(card, 512 + (bw + 12f) * 0f, 140, bw, "OUTSIDE FRUSTUM", LabTheme.InkDim);
        _occ   = Stat(card, 512 + (bw + 12f) * 1f, 140, bw, "BEHIND THE WALL", LabTheme.Amber);
        _lod   = Stat(card, 512 + (bw + 12f) * 2f, 140, bw, "DROPPED BY LOD",  LabTheme.Violet);
        _drawn = Stat(card, 512 + (bw + 12f) * 3f, 140, bw, "ACTUALLY DRAWN",  LabTheme.Green);
        _tris  = Stat(card, 512 + (bw + 12f) * 4f, 140, bw, "TRIANGLES SENT",  LabTheme.Blue);

        Legend(card, 512, 268);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(512, 322, W - 568, 100);

        LabUI.Label(card, "n",
            "<b>What is measured and what is not.</b>  The frustum test is <b>GeometryUtility.TestPlanesAABB</b> " +
            "against the real camera's planes - the same test Unity runs. The wall test is a real " +
            "<b>Physics.Linecast</b> against a real collider, which is the idea of occlusion culling rather than " +
            "Unity's baked version. The LOD level comes from the object's real on-screen height; the triangle counts " +
            "per level are a plausible asset (10k / 4k / 1.5k), not a measurement.",
            LabTheme.Small, LabTheme.InkDim).At(512, 428, W - 568, 96);
    }

    void Legend(Transform card, float x, float y)
    {
        Key(card, x,        y, LabTheme.Green,  "drawn at LOD0");
        Key(card, x + 190f, y, LabTheme.Cyan,   "LOD1 or LOD2");
        Key(card, x + 370f, y, LabTheme.Amber,  "hidden by the wall");
        Key(card, x + 590f, y, LabTheme.Violet, "culled by LOD");
        Key(card, x + 780f, y, LabTheme.InkDim, "outside the frustum");
    }

    void Key(Transform card, float x, float y, Color c, string text)
    {
        LabUI.Round(card, "k", c, 4).At(x, y + 4, 12, 12);
        LabUI.Label(card, "t", text, LabTheme.Caption, LabTheme.InkDim).At(x + 20f, y, 170, 20);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    public override void OnShow()
    {
        if (_world != null) return;
        _world = Q70World.Build();
        _occChip.SetSelected(_world.UseOcclusion);
        _lodChip.SetSelected(_world.UseLod);
    }

    void ToggleOcc()
    {
        if (_world == null) return;
        _world.UseOcclusion = !_world.UseOcclusion;
        _occChip.SetSelected(_world.UseOcclusion);
    }

    void ToggleLod()
    {
        if (_world == null) return;
        _world.UseLod = !_world.UseLod;
        _lodChip.SetSelected(_world.UseLod);
    }

    public override void Tick()
    {
        if (_world == null) return;

        _out.text   = _world.Outside.ToString();
        _occ.text   = _world.Occluded.ToString();
        _lod.text   = _world.LodCulled.ToString();
        _drawn.text = _world.Drawn.ToString();
        _tris.text  = (_world.Triangles / 1000L) + "K";

        int total = _world.Items.Count;
        int sent = _world.Drawn;
        _verdict.text =
            "<b>" + total + " objects in the scene, " + sent + " going to the GPU this frame.</b>  " +
            "Everything else was stopped at one of the three doors - and the fastest triangle is the one that was " +
            "never submitted. Turn the two switches off and watch the last two numbers climb.";

        Draw();
    }

    void Draw()
    {
        BeginPool();

        float s = MapSize / (Half * 2f);
        Vector3 eye = _world.ProbePos;
        Vector2 e = ToMap(eye, s);

        // the wall
        Line(ToMap(_world.WallA, s), ToMap(_world.WallB, s), LabTheme.Red.A(0.8f), 5f);

        // the frustum, as its two edges and the far chord
        float yaw = _world.ProbeRot.eulerAngles.y;
        float half = _world.Fov * 0.5f;
        Vector2 l = ToMap(eye + Dir(yaw - half) * _world.Far, s);
        Vector2 r = ToMap(eye + Dir(yaw + half) * _world.Far, s);
        Line(e, l, LabTheme.Blue.A(0.55f), 2f);
        Line(e, r, LabTheme.Blue.A(0.55f), 2f);
        Line(l, r, LabTheme.Blue.A(0.25f), 2f);

        // the objects
        for (int i = 0; i < _world.Items.Count; i++)
        {
            Vector2 p = ToMap(_world.Items[i].localPosition, s);
            Color c;
            float size = 8f;
            switch (_world.State[i])
            {
                case Q70World.Vis.Lod0:     c = LabTheme.Green;               break;
                case Q70World.Vis.Lod1:     c = LabTheme.Cyan;                break;
                case Q70World.Vis.Lod2:     c = LabTheme.Cyan.A(0.55f);       break;
                case Q70World.Vis.Occluded: c = LabTheme.Amber;               break;
                case Q70World.Vis.TooFar:   c = LabTheme.Violet.A(0.75f);     break;
                default:                    c = LabTheme.InkDim.A(0.22f); size = 6f; break;
            }
            Put(p.x - size * 0.5f, p.y - size * 0.5f, size, size, 0f, c);
        }

        // the camera itself
        Put(e.x - 6f, e.y - 6f, 12f, 12f, 0f, LabTheme.Ink);

        EndPool();
    }

    static Vector3 Dir(float yawDeg)
    {
        float r = yawDeg * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
    }

    static Vector2 ToMap(Vector3 world, float s)
    {
        return new Vector2((world.x + Half) * s, (Half - world.z) * s);
    }

    void Line(Vector2 a, Vector2 b, Color c, float thickness)
    {
        Vector2 d = b - a;
        float len = d.magnitude;
        // map y grows downward, UI y grows upward - so the vertical term flips
        float angle = Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg;
        Put(a.x, a.y - thickness * 0.5f, len, thickness, angle, c);
    }

    void Put(float x, float y, float w, float h, float angle, Color c)
    {
        var img = PoolBox(_map);
        img.color = c;
        img.raycastTarget = false;
        var rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void Teardown()
    {
        if (_world == null) return;
        Object.Destroy(_world.gameObject);
        _world = null;
    }

    // ---- The order to open the doors ---------------------------------------
    void BuildOrder()
    {
        var card = LabUI.Card(Root, "O", "Measure first, then open the cheapest door", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 36f) / 4f;
        Step(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Green, "1", "Shadow distance",
             "Shadows are their own render pass. 150 metres down to 40 nearly halves it.");
        Step(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Cyan, "2", "Per-layer cull distance",
             "camera.layerCullDistances - grass to 25 m, props to 60, buildings to 500.");
        Step(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Blue, "3", "LOD groups",
             "On the heavy and the repeated things only. Each level under half the last, then Culled.");
        Step(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Amber, "4", "Occlusion bake",
             "Last, because it costs CPU every frame and puts data into the build.");
    }

    void Step(Transform card, float x, float cw, Color c, string n, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, LabUI.CardTop, cw, 118);
        LabUI.Label(box.transform, "n", n, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 16, 24, 26);
        LabUI.Label(box.transform, "t", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(48, 16, cw - 68, 26);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(20, 48, cw - 40, 60);
    }
}
