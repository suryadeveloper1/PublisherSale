using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the four ways to move a Rigidbody, running side by side into the
/// same wall. Only the teleport is not stopped by it.
/// </summary>
public class Q17MoversPanel : LabPanel
{
    public override string TabName { get { return "Four movers"; } }

    const float LaneW = 1290f, LaneH = 78f;
    const float WallX = 980f;

    class Mover
    {
        public RectTransform Body;
        public float X, V;
        public bool Stopped;
        public int Kind;      // 0 transform, 1 MovePosition, 2 velocity, 3 AddForce
        public Text Stat;
    }

    readonly Mover[] _m = new Mover[4];
    float _t;

    static readonly string[] Names = { "transform.position +=", "rb.MovePosition(...)", "rb.velocity = v", "rb.AddForce(f)" };
    static readonly string[] Subs =
    {
        "a teleport - physics is never told, nothing in between is checked",
        "moves to the target by the next step, sweeping the path",
        "sets the speed outright - momentum is thrown away",
        "a push - mass, drag and momentum all apply",
    };
    static readonly Color[] Tints = { LabTheme.Red, LabTheme.Green, LabTheme.Blue, LabTheme.Amber };

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Lanes", "The same wall, four ways of arriving at it", 0, 0, W, 470);
        LabUI.CardNote(card, "only one of them is not stopped by it");

        for (int i = 0; i < 4; i++) _m[i] = Lane(card, i);

        BuildTable();
        ResetRun();
    }

    Mover Lane(Transform card, int i)
    {
        float y = LabUI.CardTop + i * 96;

        LabUI.Label(card, "n", Names[i], 18, Tints[i], TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 400, 24);
        LabUI.Label(card, "s", Subs[i], LabTheme.Caption, LabTheme.InkDim).At(28, y + 24, 400, 36);

        var lane = LabUI.Box(card, "l", LabTheme.Bg).At(444, y, LaneW, LaneH);
        lane.gameObject.AddComponent<RectMask2D>();

        LabUI.Box(lane.transform, "wall", LabTheme.InkMid).At(WallX, 8f, 10f, LaneH - 16f);

        var m = new Mover { Kind = i };
        m.Body = (RectTransform)LabUI.Centered(lane.transform, "b", Tints[i], 8, 0, 0, 44, 40).transform;
        m.Stat = LabUI.Label(card, "st", "", LabTheme.Caption, LabTheme.InkDim).At(444, y + LaneH + 2, LaneW, 18);
        return m;
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Which one, and when", 0, 494, W, 286);

        LabUI.Label(card, "h1", "METHOD",        LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 340, 20);
        LabUI.Label(card, "h2", "WHAT HAPPENS",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(400,  LabUI.CardTop, 640, 20);
        LabUI.Label(card, "h3", "WHEN",          LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1080, LabUI.CardTop, 684, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 104, LabTheme.Red,   "transform.position = x",
            "A teleport. Physics never learns about it and the path is not checked.",
            "Respawns and teleports only. Never for movement that happens every frame.");
        Row(card, 148, LabTheme.Green, "rb.MovePosition(x)",
            "Moves smoothly to the target by the next step, sweeping on the way.",
            "Kinematic bodies - moving platforms, lifts, grid movement.");
        Row(card, 192, LabTheme.Blue,  "rb.velocity = v",
            "Speed is set outright, so whatever momentum it had is gone.",
            "Tight arcade control - platformers, top-down runners.");
        Row(card, 236, LabTheme.Amber, "rb.AddForce(f)",
            "A push. Mass, drag and momentum all take part.",
            "Cars, balls, ragdolls - anything that should feel heavy.");
    }

    void Row(Transform card, float y, Color c, string a, string b, string cc)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 24);
        LabUI.Label(card, "a", a,  17, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 350, 30);
        LabUI.Label(card, "b", b,  16, LabTheme.Ink,    TextAnchor.UpperLeft).At(400,  y, 660, 30);
        LabUI.Label(card, "c", cc, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1080, y, 684, 30);
    }

    // =========================================================================
    void ResetRun()
    {
        _t = 0f;
        for (int i = 0; i < 4; i++)
        {
            _m[i].X = 40f;
            _m[i].V = 0f;
            _m[i].Stopped = false;
        }
    }

    public override void OnShow() { ResetRun(); }

    public override void Tick()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.033f);
        _t += dt;
        if (_t > 5f) { ResetRun(); return; }

        for (int i = 0; i < 4; i++)
        {
            var m = _m[i];
            if (m.Stopped) continue;

            float before = m.X;

            switch (m.Kind)
            {
                case 0: m.X += 420f * dt; break;                       // teleport
                case 1: m.X += 420f * dt; break;                       // swept
                case 2: m.V = 420f; m.X += m.V * dt; break;            // velocity set
                case 3: m.V += 500f * dt; m.V *= 0.995f; m.X += m.V * dt; break;  // force builds up
            }

            // Everything that stays inside the simulation is stopped. Only the
            // straight write to transform.position slips past.
            bool sweeps = m.Kind != 0;
            bool crossed = sweeps ? (before < WallX && m.X >= WallX - 22f)
                                  : false;
            if (crossed) { m.X = WallX - 22f; m.Stopped = true; }

            m.Body.anchoredPosition = new Vector2(m.X - LaneW * 0.5f + 22f, 0f);

            m.Stat.text = m.Stopped
                ? LabTheme.Tag(LabTheme.Green) + "stopped at the wall</color>"
                : m.X > WallX + 40f
                    ? LabTheme.Tag(LabTheme.Red) + "went straight through - nothing checked the gap</color>"
                    : "speed " + (m.Kind == 3 ? m.V : 420f).ToString("0") + " u/s";
        }
    }
}
