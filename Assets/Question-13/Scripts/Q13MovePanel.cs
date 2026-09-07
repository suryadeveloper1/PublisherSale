using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - once it is kinematic, move it with MovePosition rather than
/// writing straight to transform.position.
/// </summary>
public class Q13MovePanel : LabPanel
{
    public override string TabName { get { return "MovePosition"; } }

    const float LaneW = 856f, LaneH = 190f;
    RectTransform _laneA, _laneB;
    Text _stat;
    float _t;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Lanes", "The same platform, moved two ways", 0, 0, W, 430);
        LabUI.CardNote(card, "the pale blocks are where physics believes it was, step by step");

        _laneA = Lane(card, LabUI.CardPad,                 LabTheme.Red,
                      "transform.position +=",  "each step it appears somewhere new - the gap between is never checked");
        _laneB = Lane(card, LabUI.CardPad + LaneW + 24f,   LabTheme.Green,
                      "rb.MovePosition(...)",   "physics sweeps the whole path between one step and the next");

        _stat = LabUI.Label(card, "s", "", LabTheme.Body, LabTheme.InkMid).At(28, 356, W - 56, 60);

        BuildCode();
    }

    RectTransform Lane(Transform card, float x, Color c, string title, string sub)
    {
        LabUI.Label(card, "t", title, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x, LabUI.CardTop, LaneW, 26);
        LabUI.Label(card, "s", sub, LabTheme.Caption, LabTheme.InkDim).At(x, LabUI.CardTop + 26, LaneW, 20);

        var lane = LabUI.Box(card, "l", LabTheme.Bg).At(x, 122, LaneW, LaneH);
        lane.gameObject.AddComponent<RectMask2D>();
        return (RectTransform)lane.transform;
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "Code", "Why the sweep matters", 0, 454, W, 326);

        LabUI.Label(card, "c1",
            "<color=#FB7185>// WRONG - a teleport, fifty times a second</color>\n" +
            "void FixedUpdate()\n" +
            "{\n" +
            "    transform.position += Vector3.right * speed * Time.fixedDeltaTime;\n" +
            "}\n\n" +
            "<color=#97A6BE>// The player standing on it slides, jitters, or falls\n" +
            "// through, because nothing checked the space in between.</color>",
            LabTheme.Small, LabTheme.Ink).At(LabUI.CardPad, LabUI.CardTop, 820, 160);

        LabUI.Label(card, "c2",
            "<color=#4ADE80>// RIGHT - tell physics where you are going</color>\n" +
            "void FixedUpdate()\n" +
            "{\n" +
            "    rb.MovePosition(rb.position + Vector3.right * speed * Time.fixedDeltaTime);\n" +
            "}\n\n" +
            "<color=#97A6BE>// MovePosition sweeps from here to there, so contacts\n" +
            "// along the way are found and the rider comes with it.</color>",
            LabTheme.Small, LabTheme.Ink).At(880, LabUI.CardTop, 884, 160);

        LabUI.Label(card, "iv",
            "<b>In an interview:</b>  \"Writing to transform.position skips physics entirely - it is a teleport, and " +
            "nothing between the old spot and the new one is checked. For a kinematic body I use MovePosition, " +
            "which interpolates to the target by the next step and picks up contacts on the way. That is what keeps " +
            "a player standing on a moving platform instead of sliding off it.\"",
            LabTheme.Small, LabTheme.InkMid).At(LabUI.CardPad, 244, W - 56, 60);
    }

    // =========================================================================
    public override void Tick()
    {
        _t += Time.deltaTime;
        Draw();
    }

    void Draw()
    {
        BeginPool();

        // one "physics step" every 0.02 s of the loop, over a 2 s cycle
        const int Steps = 9;
        float loop = 2.6f;
        float p = Mathf.Repeat(_t, loop) / loop;
        int shown = Mathf.Clamp(Mathf.FloorToInt(p * (Steps + 2)), 0, Steps);

        DrawLane(_laneA, shown, false);
        DrawLane(_laneB, shown, true);

        EndPool();

        _stat.text = LabTheme.Tag(LabTheme.Red) + "Left:</color> physics only ever sees the blocks. What happened " +
                     "between two of them is a blank.        " +
                     LabTheme.Tag(LabTheme.Green) + "Right:</color> the band is the swept path - anything standing " +
                     "in it is found and carried along.";
    }

    void DrawLane(RectTransform lane, int shown, bool sweep)
    {
        float x0 = 40f, step = 82f, y = 70f;

        // the wall the platform is carrying a rider past
        var g = PoolBox(lane);
        g.color = LabTheme.Line;
        g.At(0, LaneH - 34f, LaneW, 2);

        if (sweep && shown > 0)
        {
            var band = PoolBox(lane);
            band.color = LabTheme.Green.A(0.16f);
            band.At(x0, y, Mathf.Max(1f, shown * step), 60f);
        }

        for (int i = 0; i <= shown; i++)
        {
            var b = PoolBox(lane);
            bool latest = i == shown;
            b.color = latest ? (sweep ? LabTheme.Green : LabTheme.Red)
                             : (sweep ? LabTheme.Green.A(0.30f) : LabTheme.Red.A(0.22f));
            b.sprite = LabTheme.RoundedRect(6);
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1f;
            b.At(x0 + i * step, y, 66f, 60f);
        }

        var lbl = PoolText(lane);
        lbl.text = sweep ? "swept path is checked" : "the gaps are never checked";
        lbl.fontSize = 13;
        lbl.color = sweep ? LabTheme.Green : LabTheme.Red;
        lbl.alignment = TextAnchor.MiddleLeft;
        lbl.At(40, 144, 500, 24);
    }
}
