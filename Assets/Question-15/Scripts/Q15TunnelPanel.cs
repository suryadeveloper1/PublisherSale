using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - watch a bullet go through a wall.
///
/// The dots are where the physics engine actually looked. Discrete only asks
/// "am I inside something?" at each one, so a fast enough bullet is never inside
/// the wall at the moment anybody checks.
/// </summary>
public class Q15TunnelPanel : LabPanel
{
    public override string TabName { get { return "Watch it happen"; } }

    const float LaneW = 1736f, LaneH = 150f;
    const float WallX = 1180f;      // where the wall sits along the lane
    const float WallThick = 14f;

    float _speed = 900f;            // units per second
    bool  _continuous;

    LabChip _discrete, _cont;
    RectTransform _laneA, _laneB;
    Text _stat, _speedText;

    float _t;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Lane", "One bullet, one thin wall", 0, 0, W, 470);
        LabUI.CardNote(card, "each dot is one physics step - that is all the engine ever sees");

        LabUI.Label(card, "l", "COLLISION DETECTION ON THE BULLET", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 500, 20);
        _discrete = LabUI.Chip(card, "Discrete", 28, 94, 220, 44, LabTheme.Red, () => SetMode(false), 16);
        _cont     = LabUI.Chip(card, "Continuous", 264, 94, 240, 44, LabTheme.Green, () => SetMode(true), 16);

        LabUI.Label(card, "sl", "BULLET SPEED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(560, LabUI.CardTop, 400, 20);
        LabUI.Slider(card, 560, 106, 500, 18, 150f, 1600f, _speed, LabTheme.Amber, v => _speed = v);
        _speedText = LabUI.Label(card, "sv", "", 18, LabTheme.Ink, TextAnchor.MiddleLeft, FontStyle.Bold)
            .At(1080, 94, 300, 44);

        _laneA = Lane(card, 168, "WHAT THE ENGINE CHECKED");
        _laneB = Lane(card, 320, "WHAT ACTUALLY HAPPENED ON SCREEN");

        _stat = LabUI.Label(card, "st", "", LabTheme.Body, LabTheme.InkMid).At(28, 410, W - 56, 50);

        BuildWhy();
        SetMode(false);
    }

    RectTransform Lane(Transform card, float y, string title)
    {
        LabUI.Label(card, "t", title, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, y - 22, 800, 20);
        var lane = LabUI.Box(card, "l", LabTheme.Bg).At(28, y, LaneW, LaneH * 0.8f);
        lane.gameObject.AddComponent<RectMask2D>();
        return (RectTransform)lane.transform;
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "Why it happens at all", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "Physics does not watch the world continuously. It takes a photograph every 0.02 seconds and asks each " +
            "object one question: <b>am I overlapping anything right now?</b>\n\n" +
            "A bullet moving at 900 units per second covers 18 units in one step. A wall 0.3 units thick is not " +
            "even close to wide enough to catch it, so in photo one the bullet is in front of the wall and in " +
            "photo two it is behind it. It was never inside. Nothing was ever wrong, and nothing was detected.\n\n" +
            "<b>Continuous</b> changes the question. Instead of asking where the bullet is, it sweeps the shape " +
            "along the whole path from the last step to this one and asks what that sweep touched.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "m",
            "<b>The arithmetic</b>\n\n" +
            "distance per step  =  speed x 0.02\n\n" +
            "If that is larger than the collider is thick, you have a tunnelling bug. Not sometimes - by " +
            "construction.\n\n" +
            "Drag the speed slider down until the dots land inside the wall and the discrete version starts " +
            "working again. That crossover point is the whole answer.",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void SetMode(bool cont)
    {
        _continuous = cont;
        _discrete.SetSelected(!cont);
        _cont.SetSelected(cont);
        _t = 0f;
    }

    public override void OnShow() { SetMode(false); _t = 0f; }

    public override void Tick()
    {
        _t += Time.deltaTime;
        if (_t > 3.2f) _t = 0f;

        float stepDist = _speed * 0.02f;
        bool passesThrough = !_continuous && stepDist > WallThick;

        Draw(stepDist, passesThrough);

        _speedText.text = _speed.ToString("0") + " u/s      " +
                          LabTheme.Tag(stepDist > WallThick ? LabTheme.Red : LabTheme.Green) +
                          stepDist.ToString("0.0") + " units per step</color>      wall is " + WallThick + " thick";

        _stat.text = _continuous
            ? LabTheme.Tag(LabTheme.Green) + "Continuous: the whole path between steps is swept.</color>  " +
              "The bullet stops at the wall no matter how fast it is going. Costs more CPU, so put it on bullets " +
              "and cars, not on everything."
            : stepDist > WallThick
                ? LabTheme.Tag(LabTheme.Red) + "Discrete, and it moves " + stepDist.ToString("0.0") +
                  " units per step through a " + WallThick + "-unit wall.</color>  It is in front, then it is " +
                  "behind. It was never inside, so nothing was ever detected."
                : LabTheme.Tag(LabTheme.Amber) + "Discrete, but slow enough to work.</color>  At this speed a step " +
                  "lands inside the wall, so the check catches it. Push the slider up and watch it break.";
    }

    void Draw(float stepDist, bool passesThrough)
    {
        BeginPool();

        float pxPerUnit = 1.2f;
        float travelled = Mathf.Repeat(_t, 3.2f) * _speed * pxPerUnit * 0.35f;
        float stopAt = passesThrough ? float.MaxValue : WallX - 20f;
        float x = Mathf.Min(travelled, stopAt);

        DrawLane(_laneA, stepDist * pxPerUnit * 0.35f, x, true, passesThrough);
        DrawLane(_laneB, 0f, x, false, passesThrough);

        EndPool();
    }

    void DrawLane(RectTransform lane, float stepPx, float x, bool showSteps, bool through)
    {
        float h = LaneH * 0.8f;

        // the wall
        var wall = PoolBox(lane);
        wall.color = LabTheme.InkMid;
        wall.At(WallX, 10f, 8f, h - 20f);

        var wl = PoolText(lane);
        wl.text = "wall";
        wl.fontSize = 12;
        wl.color = LabTheme.InkDim;
        wl.alignment = TextAnchor.UpperCenter;
        wl.At(WallX - 40f, h - 22f, 90f, 18f);

        if (showSteps && stepPx > 2f)
        {
            // where the engine actually looked
            for (float p = 40f; p < Mathf.Min(x + stepPx, 1700f); p += stepPx)
            {
                var d = PoolBox(lane);
                bool inside = p > WallX - 6f && p < WallX + 14f;
                d.color = inside ? LabTheme.Green : LabTheme.Red.A(0.55f);
                d.sprite = LabTheme.RoundedRect(4);
                d.type = Image.Type.Sliced;
                d.pixelsPerUnitMultiplier = 1f;
                d.At(p - 9f, h * 0.5f - 9f, 18f, 18f);
            }
        }
        else if (showSteps)
        {
            var band = PoolBox(lane);
            band.color = LabTheme.Green.A(0.20f);
            band.At(40f, h * 0.5f - 12f, Mathf.Max(1f, x - 40f), 24f);
        }

        // the bullet
        var b = PoolBox(lane);
        b.color = through ? LabTheme.Red : LabTheme.Amber;
        b.sprite = LabTheme.RoundedRect(6);
        b.type = Image.Type.Sliced;
        b.pixelsPerUnitMultiplier = 1f;
        b.At(Mathf.Min(x, 1710f), h * 0.5f - 10f, 26f, 20f);
    }
}
