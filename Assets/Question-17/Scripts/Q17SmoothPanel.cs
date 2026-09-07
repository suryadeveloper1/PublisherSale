using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - Interpolate, and the case for not using a Rigidbody at all.
/// </summary>
public class Q17SmoothPanel : LabPanel
{
    public override string TabName { get { return "Interpolate"; } }

    const float LaneW = 1736f, LaneH = 90f;

    RectTransform _laneA, _laneB;
    float _t, _stepped, _lastStep, _nextStep, _stepTimer;
    Text _stat;

    const float StepEvery = 0.16f;   // an exaggerated physics step, so you can see it
    const float Speed = 300f;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "I", "Physics steps at 50 Hz, the screen draws at 60 to 144", 0, 0, W, 330);
        LabUI.CardNote(card, "the step here is slowed right down so you can see it");

        _laneA = Lane(card, LabUI.CardTop + 22, LabTheme.Red,   "Interpolate: None",
                      "the object sits still, then jumps, because it only ever moves on a physics step");
        _laneB = Lane(card, LabUI.CardTop + 138, LabTheme.Green, "Interpolate: Interpolate",
                      "Unity draws it partway between the last two steps, so every frame gets a new position");

        _stat = LabUI.Label(card, "s", "", LabTheme.Small, LabTheme.InkMid).At(28, 282, W - 56, 40);

        BuildCC();
        BuildInterview();
    }

    RectTransform Lane(Transform card, float y, Color c, string title, string sub)
    {
        LabUI.Label(card, "t", title, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y - 22, 700, 24);
        LabUI.Label(card, "s", sub, LabTheme.Caption, LabTheme.InkDim).At(430, y - 20, 1300, 20);

        var lane = LabUI.Box(card, "l", LabTheme.Bg).At(28, y + 4, LaneW, LaneH * 0.7f);
        lane.gameObject.AddComponent<RectMask2D>();
        return (RectTransform)lane.transform;
    }

    void BuildCC()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "CC", "You might not want a Rigidbody at all", 0, 354, cw, 426);

        LabUI.Label(card, "b",
            "If all you need is \"do not walk through walls\", and not real physics, a <b>CharacterController</b> " +
            "is usually the better tool.\n\n" +
            "Its Move() handles slopes, steps and collision for you, it runs in Update rather than FixedUpdate, " +
            "and it does not get shoved around by every crate it brushes past. Most third-person games are built " +
            "on it rather than on a Rigidbody.\n\n" +
            "The trade is that you get no momentum for free. Knockback, ragdolls and anything that should feel " +
            "heavy is on you to write - and at that point a Rigidbody starts to earn its place again.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 220);

        LabUI.Label(card, "c",
            "void Update()\n" +
            "{\n" +
            "    Vector3 move = transform.right * h + transform.forward * v;\n" +
            "    controller.Move(move * speed * Time.deltaTime);\n" +
            "\n" +
            "    velocityY += gravity * Time.deltaTime;\n" +
            "    controller.Move(Vector3.up * velocityY * Time.deltaTime);\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(28, 300, cw - 56, 120);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", cw + 24f, 354, cw, 426);

        LabUI.Label(card, "t",
            "\"transform.position is a teleport - physics never sees the path, so I only use it for respawns.\n\n" +
            "MovePosition is for kinematic bodies like a moving platform, because it sweeps the route rather than " +
            "jumping.\n\n" +
            "Setting velocity gives tight arcade control, but I leave the Y component alone - writing zero into it " +
            "every frame is what kills gravity.\n\n" +
            "AddForce is for when weight and momentum should be felt, like a car.\n\n" +
            "All of it goes in FixedUpdate, and I turn Interpolate on for the player and the camera target so it " +
            "still looks smooth above 60 FPS - but not on every object, because it is not free.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 290);

        LabUI.Hairline(card, 28, 372, cw - 56);
        LabUI.Label(card, "n",
            "<b>The bicycle version:</b>  picking it up and putting it down (transform), pushing it along by hand " +
            "(MovePosition), writing 20 on the speedometer (velocity), and pedalling (AddForce - you feel the " +
            "weight).",
            LabTheme.Small, LabTheme.InkMid).At(28, 386, cw - 56, 60);
    }

    // =========================================================================
    public override void OnShow() { _t = 0f; _stepped = 60f; _lastStep = 60f; _nextStep = 60f; _stepTimer = 0f; }

    public override void Tick()
    {
        float dt = Time.deltaTime;
        _t += dt;

        _stepTimer += dt;
        if (_stepTimer >= StepEvery)
        {
            _stepTimer -= StepEvery;
            _lastStep = _nextStep;
            _nextStep += Speed * StepEvery;
            if (_nextStep > LaneW - 80f) { _lastStep = 60f; _nextStep = 60f + Speed * StepEvery; }
            _stepped = _nextStep;
        }

        float alpha = Mathf.Clamp01(_stepTimer / StepEvery);
        float smooth = Mathf.Lerp(_lastStep, _nextStep, alpha);

        BeginPool();
        Draw(_laneA, _stepped, LabTheme.Red);
        Draw(_laneB, smooth,   LabTheme.Green);
        EndPool();

        _stat.text = "Both objects are moving at exactly the same speed and land in exactly the same place at every " +
                     "physics step. " + LabTheme.Tag(LabTheme.Green) + "Interpolate only changes what is drawn " +
                     "between two steps</color> - it does not change the simulation at all.";
    }

    void Draw(RectTransform lane, float x, Color c)
    {
        var b = PoolBox(lane);
        b.color = c;
        b.sprite = LabTheme.RoundedRect(8);
        b.type = Image.Type.Sliced;
        b.pixelsPerUnitMultiplier = 1f;
        b.At(x - 26f, LaneH * 0.35f - 22f, 52f, 44f);
    }
}
