using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the one line that quietly switches gravity off.
/// </summary>
public class Q17VelocityPanel : LabPanel
{
    public override string TabName { get { return "The velocity trap"; } }

    const float ArenaH = 220f;

    RectTransform _bad, _good;
    float _badY, _badVY, _goodY, _goodVY, _t;
    Text _badStat, _goodStat;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "V", "Setting velocity every frame, two ways", 0, 0, W, 430);
        LabUI.CardNote(card, "both are walking left and right - only one of them can fall");

        float cw = (W - 24f) / 2f;

        _bad  = Arena(card, 0,        cw, LabTheme.Red,
                      "rb.velocity = new Vector3(x, 0, z);",
                      "the Y is written to zero fifty times a second, so gravity never accumulates",
                      out _badStat);
        _good = Arena(card, cw + 24f, cw, LabTheme.Green,
                      "rb.velocity = new Vector3(x, rb.velocity.y, z);",
                      "the Y is handed back untouched, so gravity keeps building the way it should",
                      out _goodStat);

        BuildWhy();
        ResetSim();
    }

    RectTransform Arena(Transform card, float x, float cw, Color c, string code, string sub, out Text stat)
    {
        LabUI.Label(card, "c", code, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x + 28, LabUI.CardTop, cw - 56, 26);
        LabUI.Label(card, "s", sub, LabTheme.Caption, LabTheme.InkDim).At(x + 28, LabUI.CardTop + 26, cw - 56, 36);

        var arena = LabUI.Box(card, "a", LabTheme.Bg).At(x + 28, 136, cw - 56, ArenaH);
        arena.gameObject.AddComponent<RectMask2D>();
        LabUI.Box(arena.transform, "g", LabTheme.Line).At(0, ArenaH - 24f, cw - 56, 3);

        var body = LabUI.Centered(arena.transform, "p", c, 8, 0, 0, 56, 56);
        LabUI.Label(body.transform, "pl", "player", 12, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        stat = LabUI.Label(card, "st", "", LabTheme.Small, LabTheme.InkMid).At(x + 28, 366, cw - 56, 50);
        return (RectTransform)body.transform;
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "Why it looks fine right up until it does not", 0, 454, W, 326);

        LabUI.Label(card, "b",
            "Gravity does not move the object directly. Every physics step it adds a little downward speed to " +
            "rb.velocity, and the object falls because that number keeps growing.\n\n" +
            "Write <b>rb.velocity = new Vector3(x, 0, z)</b> in FixedUpdate and you erase that number fifty times a " +
            "second, before it ever gets a chance to do anything. The player does not float upwards or behave " +
            "strangely - it just calmly refuses to fall, and gravity looks broken.\n\n" +
            "The fix is to leave the component you are not responsible for alone. You are setting horizontal " +
            "speed; hand the vertical one straight back.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "c",
            "void FixedUpdate()\n" +
            "{\n" +
            "    Vector3 input = new Vector3(h, 0f, v) * speed;\n" +
            "\n" +
            "    <color=#FB7185>// rb.velocity = input;                       // gravity is gone</color>\n" +
            "    <color=#4ADE80>rb.velocity = new Vector3(input.x, rb.velocity.y, input.z);</color>\n" +
            "}\n\n" +
            "<color=#97A6BE>// and the same thought for a jump - add to Y, do not replace\n" +
            "// the whole vector, or you cancel whatever else was happening</color>",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void ResetSim()
    {
        _t = 0f;
        _badY = 40f; _badVY = 0f;
        _goodY = 40f; _goodVY = 0f;
    }

    public override void OnShow() { ResetSim(); }

    public override void Tick()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.033f);
        _t += dt;

        float x = Mathf.Sin(_t * 1.1f) * 230f;
        float floor = -ArenaH * 0.5f + 42f;

        // the broken one: vertical speed is overwritten with zero every step
        _badVY = 0f;
        _badY += _badVY * dt;

        // the correct one: vertical speed is left alone, so gravity accumulates
        _goodVY -= 950f * dt;
        _goodY += _goodVY * dt;
        if (_goodY < floor) { _goodY = floor; _goodVY = 0f; }

        _bad.anchoredPosition  = new Vector2(x, _badY);
        _good.anchoredPosition = new Vector2(x, _goodY);

        _badStat.text = LabTheme.Tag(LabTheme.Red) +
            "rb.velocity.y is 0.00 and always will be.</color>  It walks perfectly and hangs in the air, and " +
            "nothing in the Inspector looks wrong.";

        _goodStat.text = _goodY <= floor + 0.5f
            ? LabTheme.Tag(LabTheme.Green) + "On the ground.</color>  Gravity did its job, then stopped when it landed."
            : LabTheme.Tag(LabTheme.Green) + "Falling.</color>  rb.velocity.y = " + _goodVY.ToString("0.0") +
              " and still building.";
    }
}
