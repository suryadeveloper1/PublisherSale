using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - four different questions, four different functions.
///
/// Pick one and the arena draws the shape it actually tests, and reports which
/// of the scattered objects it would return.
/// </summary>
public class Q16QueriesPanel : LabPanel
{
    public override string TabName { get { return "Four questions"; } }

    static readonly string[] Names = { "Physics.Raycast", "Physics.SphereCast", "Physics.OverlapSphere", "Physics.RaycastAll" };
    static readonly string[] Asks  = { "What is the first thing on this line?",
                                       "What is the first thing on this line, allowing for width?",
                                       "Who is inside this area right now?",
                                       "Everything on this line, in no particular order." };
    static readonly string[] Uses  = { "Bullets, mouse clicks, ground checks",
                                       "Camera collision, a wide character checking ahead",
                                       "Blast damage, an aura, nearby enemies",
                                       "A bullet that passes through, an x-ray view" };
    static readonly Color[] Tints = { LabTheme.Blue, LabTheme.Amber, LabTheme.Green, LabTheme.Violet };

    // scattered targets, in arena-local coordinates
    static readonly Vector2[] Targets =
    {
        new Vector2(-180f,  10f), new Vector2(-40f, 62f), new Vector2(60f, -8f),
        new Vector2(210f, 48f),   new Vector2(330f, -14f), new Vector2(120f, -84f),
    };

    int _pick;
    readonly LabChip[] _chips = new LabChip[4];
    RectTransform _arena;
    Text _result;
    const float ArenaW = 1080f, ArenaH = 300f;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Q", "Pick the question you are actually asking", 0, 0, W, 470);
        LabUI.CardNote(card, "the shaded shape is what the engine really tests");

        for (int i = 0; i < 4; i++)
        {
            int idx = i;
            var chip = LabUI.Chip(card, "", 28, LabUI.CardTop + i * 82, 600, 70, Tints[i], () => Pick(idx));
            chip.Label.gameObject.SetActive(false);
            LabUI.Label(chip.Root, "n", Names[i], 19, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(18, 8, 560, 24);
            LabUI.Label(chip.Root, "a", Asks[i], LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft)
                .At(18, 34, 560, 18);
            LabUI.Label(chip.Root, "u", Uses[i], LabTheme.Caption, Tints[i], TextAnchor.UpperLeft)
                .At(18, 50, 560, 18);
            _chips[i] = chip;
        }

        var arena = LabUI.Box(card, "a", LabTheme.Bg).At(656, LabUI.CardTop, ArenaW, ArenaH);
        arena.gameObject.AddComponent<RectMask2D>();
        _arena = (RectTransform)arena.transform;

        _result = LabUI.Label(card, "r", "", LabTheme.Body, LabTheme.InkMid).At(656, 392, ArenaW, 60);

        BuildTable();
        Pick(0);
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "And the one that catches everybody", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "The four are not interchangeable, and picking the wrong one produces bugs that look like physics " +
            "problems.\n\n" +
            "<b>SphereCast</b> is the one people reach for too late. A thin ray from the camera slips through the " +
            "gap beside a pillar; a sphere of the camera's own radius does not. Same for a wide character checking " +
            "whether it can walk forward.\n\n" +
            "<b>RaycastAll does not sort its results.</b> If you want the nearest one you sort by hit.distance " +
            "yourself. Assuming index 0 is closest works right up until it does not.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "c",
            "<color=#97A6BE>// nearest hit out of all of them</color>\n" +
            "RaycastHit[] hits = Physics.RaycastAll(origin, dir, range, mask);\n" +
            "System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));\n\n" +
            "<color=#97A6BE>// a ground check that does not hit its own collider</color>\n" +
            "bool IsGrounded() =>\n" +
            "    Physics.Raycast(transform.position + Vector3.up * 0.1f,\n" +
            "                    Vector3.down, 0.25f, groundMask);",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void Pick(int i)
    {
        _pick = i;
        for (int k = 0; k < 4; k++) _chips[k].SetSelected(k == i);
        Draw();
    }

    public override void OnShow() { Pick(0); }

    public override void Tick() { Draw(); }

    void Draw()
    {
        BeginPool();

        float cx = ArenaW * 0.5f, cy = ArenaH * 0.5f;
        float originX = 90f, lineY = cy;
        float sphereR = 46f;
        float overlapR = 150f;
        float overlapCX = cx + 40f;

        // the query shape
        if (_pick == 0)
        {
            var l = PoolBox(_arena);
            l.color = LabTheme.Blue.A(0.75f);
            l.At(originX, lineY - 2f, ArenaW - originX - 40f, 4f);
        }
        else if (_pick == 1)
        {
            var band = PoolBox(_arena);
            band.color = LabTheme.Amber.A(0.18f);
            band.At(originX, lineY - sphereR, ArenaW - originX - 40f, sphereR * 2f);
            var l = PoolBox(_arena);
            l.color = LabTheme.Amber.A(0.7f);
            l.At(originX, lineY - 2f, ArenaW - originX - 40f, 4f);
        }
        else if (_pick == 2)
        {
            var c = PoolBox(_arena);
            c.color = LabTheme.Green.A(0.18f);
            c.sprite = LabTheme.RoundedRect(60);
            c.type = Image.Type.Sliced;
            c.pixelsPerUnitMultiplier = 1f;
            c.At(overlapCX - overlapR, cy - overlapR, overlapR * 2f, overlapR * 2f);
        }
        else
        {
            var l = PoolBox(_arena);
            l.color = LabTheme.Violet.A(0.75f);
            l.At(originX, lineY - 2f, ArenaW - originX - 40f, 4f);
        }

        // the targets
        int hits = 0;
        float nearest = float.MaxValue;
        int nearestIdx = -1;

        for (int i = 0; i < Targets.Length; i++)
        {
            float tx = cx + Targets[i].x, ty = cy + Targets[i].y;
            bool hit = false;

            switch (_pick)
            {
                case 0: hit = Mathf.Abs(ty - lineY) < 26f && tx > originX; break;
                case 1: hit = Mathf.Abs(ty - lineY) < sphereR + 22f && tx > originX; break;
                case 2: hit = Vector2.Distance(new Vector2(tx, ty), new Vector2(overlapCX, cy)) < overlapR + 20f; break;
                case 3: hit = Mathf.Abs(ty - lineY) < 26f && tx > originX; break;
            }

            // Raycast and SphereCast stop at the first thing they meet
            if ((_pick == 0 || _pick == 1) && hit)
            {
                if (tx < nearest) { nearest = tx; nearestIdx = i; }
                hit = false;
            }
            else if (hit) hits++;

            var b = PoolBox(_arena);
            b.color = hit ? Tints[_pick] : LabTheme.Surface2;
            b.sprite = LabTheme.RoundedRect(8);
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1f;
            b.At(tx - 22f, ty - 22f, 44f, 44f);
        }

        if (nearestIdx >= 0)
        {
            float tx = cx + Targets[nearestIdx].x, ty = cy + Targets[nearestIdx].y;
            var b = PoolBox(_arena);
            b.color = Tints[_pick];
            b.sprite = LabTheme.RoundedRect(8);
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1f;
            b.At(tx - 22f, ty - 22f, 44f, 44f);
            hits = 1;
        }

        // the origin marker
        var o = PoolBox(_arena);
        o.color = LabTheme.Ink;
        o.sprite = LabTheme.RoundedRect(8);
        o.type = Image.Type.Sliced;
        o.pixelsPerUnitMultiplier = 1f;
        o.At(originX - 16f, cy - 16f, 32f, 32f);

        EndPool();

        _result.text = _pick == 0 ? "Returns <b>one</b> hit - the first thing the line meets, and nothing behind it."
                     : _pick == 1 ? "Returns <b>one</b> hit, but the line has width, so it catches things the thin ray slipped past."
                     : _pick == 2 ? "Returns <b>" + hits + "</b> colliders. There is no line and no first - just everything inside the shape."
                                  : "Returns <b>" + hits + "</b> hits, everything along the line. And they are <b>not sorted by distance</b>.";
    }
}
