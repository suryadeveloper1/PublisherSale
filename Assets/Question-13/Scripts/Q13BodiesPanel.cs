using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the three setups, running side by side.
/// The same ball is dropped on each. Only one of them reacts.
/// </summary>
public class Q13BodiesPanel : LabPanel
{
    public override string TabName { get { return "Three setups"; } }

    class Col
    {
        public RectTransform Arena, Box, Ball;
        public float BoxX, BoxY, BoxVX, BoxVY;
        public float BallY, BallVY;
        public bool Dynamic;
    }

    readonly Col[] _c = new Col[3];
    float _t;

    static readonly string[] Titles = { "Collider only", "Collider + Rigidbody\nisKinematic = true", "Collider + Rigidbody\nisKinematic = false" };
    static readonly string[] Kinds  = { "STATIC", "KINEMATIC", "DYNAMIC" };
    static readonly string[] Notes  = { "Physics files it under \"never moves\"",
                                        "Moves, but nothing can push it",
                                        "Gravity and collisions both apply" };

    protected override void Build()
    {
        float cw = (W - 56f - 48f) / 3f;

        for (int i = 0; i < 3; i++)
            _c[i] = Column(i, cw, i == 0 ? LabTheme.Blue : i == 1 ? LabTheme.Amber : LabTheme.Green);

        BuildTable();
        ResetSim();
    }

    Col Column(int i, float cw, Color c)
    {
        float x = i * (cw + 24f);
        var card = LabUI.Card(Root, "C" + i, Kinds[i], x, 0, cw, 470);
        LabUI.CardNote(card, "");

        LabUI.Label(card, "t", Titles[i], 17, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, cw - 56, 50);
        LabUI.Label(card, "n", Notes[i], LabTheme.Caption, LabTheme.InkDim)
            .At(28, LabUI.CardTop + 52, cw - 56, 20);

        var arena = LabUI.Box(card, "a", LabTheme.Bg).At(28, 152, cw - 56, 230);
        arena.gameObject.AddComponent<RectMask2D>();
        float aw = cw - 56f;

        LabUI.Box(arena.transform, "ground", LabTheme.Line).At(0, 200, aw, 2);

        var col = new Col { Arena = (RectTransform)arena.transform, Dynamic = i == 2 };
        col.Box  = (RectTransform)LabUI.Centered(col.Arena, "Box", c, 8, 0, -40, 110, 46).transform;
        col.Ball = (RectTransform)LabUI.Centered(col.Arena, "Ball", LabTheme.Ink, 12, 0, 90, 30, 30).transform;

        Check(card, cw, 396, i == 2, "falls under gravity");
        Check(card, cw, 422, i == 2, "pushed by a collision");

        return col;
    }

    void Check(Transform card, float cw, float y, bool ok, string label)
    {
        LabUI.Label(card, "m", ok ? "+" : "-", 16, ok ? LabTheme.Green : LabTheme.Red,
                    TextAnchor.MiddleLeft, FontStyle.Bold).At(28, y, 24, 22);
        LabUI.Label(card, "l", label, LabTheme.Small, LabTheme.InkMid, TextAnchor.MiddleLeft)
            .At(50, y, cw - 78, 22);
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "Table", "The three setups, and what each one is for", 0, 494, W, 286);

        LabUI.Label(card, "h1", "SETUP",              LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 400, 20);
        LabUI.Label(card, "h2", "WHAT PHYSICS THINKS",LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(460,  LabUI.CardTop, 560, 20);
        LabUI.Label(card, "h3", "USE IT FOR",         LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1060, LabUI.CardTop, 704, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 106, LabTheme.Blue,  "Collider, no Rigidbody",
            "Static. It will never move, so I can pre-compute where it is.",
            "Walls, ground, rocks. Anything that stands still for the whole game.");
        Row(card, 158, LabTheme.Amber, "Rigidbody, isKinematic on",
            "It moves, but forces do not affect it. You drive it.",
            "Moving platforms, lifts, doors, a boss driven by animation.");
        Row(card, 210, LabTheme.Green, "Rigidbody, isKinematic off",
            "Fully simulated. Gravity, collisions, momentum.",
            "The player, a car, a crate, a ball - anything that really falls.");
    }

    void Row(Transform card, float y, Color c, string setup, string think, string use)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 30);
        LabUI.Label(card, "a", setup, 17, c,              TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 410, 40);
        LabUI.Label(card, "b", think, 16, LabTheme.Ink,   TextAnchor.UpperLeft).At(460,  y, 580, 40);
        LabUI.Label(card, "c", use,   16, LabTheme.InkMid,TextAnchor.UpperLeft).At(1060, y, 704, 40);
    }

    // =========================================================================
    void ResetSim()
    {
        _t = 0f;
        for (int i = 0; i < 3; i++)
        {
            var c = _c[i];
            c.BoxX = 0f; c.BoxY = -40f; c.BoxVX = 0f; c.BoxVY = 0f;
            c.BallY = 90f; c.BallVY = 0f;
        }
    }

    public override void OnShow() { ResetSim(); }

    public override void Tick()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.033f);
        _t += dt;

        for (int i = 0; i < 3; i++)
        {
            var c = _c[i];

            // the ball is a plain dynamic body in all three arenas
            c.BallVY -= 900f * dt;
            c.BallY += c.BallVY * dt;

            float boxTop = c.BoxY + 23f;
            if (c.BallY - 15f <= boxTop && c.BallY > c.BoxY - 40f)
            {
                c.BallY = boxTop + 15f;
                c.BallVY = 420f;                       // it bounces off either way
                if (c.Dynamic) { c.BoxVY -= 220f; c.BoxVX += 90f; }   // only this one is pushed
            }

            if (c.Dynamic)
            {
                c.BoxVY -= 900f * dt;
                c.BoxY += c.BoxVY * dt;
                c.BoxX += c.BoxVX * dt;
                float floor = -75f;
                if (c.BoxY < floor) { c.BoxY = floor; c.BoxVY = 0f; c.BoxVX *= 0.86f; }
            }

            c.Box.anchoredPosition  = new Vector2(c.BoxX, c.BoxY);
            c.Ball.anchoredPosition = new Vector2(c.BoxX * 0.35f, c.BallY);
        }

        if (_t > 6f) ResetSim();
    }
}
