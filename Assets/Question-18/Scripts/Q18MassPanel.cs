using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - two spheres, one heavy, one light, given the same number.
/// Impulse on the left, VelocityChange on the right.
/// </summary>
public class Q18MassPanel : LabPanel
{
    public override string TabName { get { return "Mass, or not"; } }

    const float ArenaH = 250f;
    const float Gravity = -900f;
    const float Value = 520f;      // the number we hand to AddForce

    class Ball
    {
        public RectTransform Body;
        public float Y, VY, Mass;
        public Text Stat;
        public float Peak;
    }

    readonly Ball[] _b = new Ball[4];   // 0,1 = impulse light/heavy   2,3 = velocitychange light/heavy
    float _t;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "M", "The same AddForce value, two masses, two modes", 0, 0, W, 470);
        LabUI.CardNote(card, "they are re-launched every three seconds");

        float cw = (W - 24f) / 2f;

        Arena(card, 0,        cw, LabTheme.Amber, "ForceMode.Impulse",
              "mass counts, so the heavy one barely leaves the ground", 0);
        Arena(card, cw + 24f, cw, LabTheme.Green, "ForceMode.VelocityChange",
              "mass is ignored, so both reach exactly the same height", 2);

        BuildWhy();
        Launch();
    }

    void Arena(Transform card, float x, float cw, Color c, string title, string sub, int idx)
    {
        LabUI.Label(card, "t", title, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x + 28, LabUI.CardTop, cw - 56, 26);
        LabUI.Label(card, "s", sub, LabTheme.Caption, LabTheme.InkDim).At(x + 28, LabUI.CardTop + 26, cw - 56, 20);

        var arena = LabUI.Box(card, "a", LabTheme.Bg).At(x + 28, 124, cw - 56, ArenaH);
        arena.gameObject.AddComponent<RectMask2D>();
        float aw = cw - 56f;
        LabUI.Box(arena.transform, "g", LabTheme.Line).At(0, ArenaH - 26f, aw, 3);

        _b[idx]     = MakeBall(card, arena.transform, c, -aw * 0.22f, 1f,  "1 kg",  38f, x, cw, 0);
        _b[idx + 1] = MakeBall(card, arena.transform, c,  aw * 0.22f, 50f, "50 kg", 74f, x, cw, 1);
    }

    Ball MakeBall(Transform card, Transform arena, Color c, float ox, float mass, string label, float size, float x, float cw, int slot)
    {
        var img = LabUI.Centered(arena, "b", c, 20, ox, 0f, size, size);
        LabUI.Label(img.transform, "l", label, 12, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        var stat = LabUI.Label(card, "st", "", LabTheme.Small, LabTheme.InkMid)
            .At(x + 28 + slot * (cw - 56f) * 0.5f, 386, (cw - 56f) * 0.5f - 10f, 60);

        return new Ball { Body = (RectTransform)img.transform, Mass = mass, Stat = stat };
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "The one line that explains all four", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "For <b>Impulse</b> the change in speed is the value divided by the mass. Hand it 520 and a 1 kg ball " +
            "gains 520 of speed, while a 50 kg ball gains about 10. That is real physics and it is exactly what you " +
            "want for a blast or a bullet impact.\n\n" +
            "For <b>VelocityChange</b> the mass never enters the arithmetic. Hand it 520 and everything gains 520, " +
            "whatever it weighs.\n\n" +
            "So the question to ask is not \"which is correct\" but <b>\"should this feel heavy?\"</b> A cannonball " +
            "hitting a crate: yes, use Impulse. A dash button: no, the dash should feel the same every time, so " +
            "VelocityChange.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "n",
            "<b>Try it in five minutes</b>\n\n" +
            "Two spheres, mass 1 and mass 50. Give both:\n" +
            "AddForce(Vector3.up * 5, ForceMode.Impulse)\n\n" +
            "The small one flies. The big one twitches.\n\n" +
            "Now change Impulse to VelocityChange and run it again. They bounce to exactly the same height, and " +
            "you will never mix the two up again.",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void Launch()
    {
        _t = 0f;
        for (int i = 0; i < 4; i++)
        {
            var b = _b[i];
            b.Y = -ArenaH * 0.5f + 50f;
            b.Peak = 0f;
            // Impulse divides by mass. VelocityChange does not.
            b.VY = i < 2 ? Value / b.Mass : Value;
        }
    }

    public override void OnShow() { Launch(); }

    public override void Tick()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.033f);
        _t += dt;
        if (_t > 3f) { Launch(); return; }

        float floor = -ArenaH * 0.5f + 50f;

        for (int i = 0; i < 4; i++)
        {
            var b = _b[i];
            b.VY += Gravity * dt;
            b.Y += b.VY * dt;
            if (b.Y < floor) { b.Y = floor; b.VY = 0f; }
            b.Peak = Mathf.Max(b.Peak, b.Y - floor);

            var p = b.Body.anchoredPosition;
            b.Body.anchoredPosition = new Vector2(p.x, b.Y);

            bool impulse = i < 2;
            b.Stat.text = string.Format("{0} kg   launch speed {1}{2:0}</color>\npeak height {3:0} px",
                b.Mass.ToString("0"),
                LabTheme.Tag(impulse && b.Mass > 1f ? LabTheme.Red : LabTheme.Green),
                impulse ? Value / b.Mass : Value,
                b.Peak);
        }
    }
}
