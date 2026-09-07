using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the four ForceModes fall out of two questions.
/// Does mass count, and is this one shove or a continuous push?
/// </summary>
public class Q18MapPanel : LabPanel
{
    public override string TabName { get { return "The four modes"; } }

    float _mass = 1f;
    Text _massText;
    readonly Text[] _result = new Text[4];
    readonly Image[] _row = new Image[4];

    static readonly string[] Modes = { "ForceMode.Force", "ForceMode.Impulse", "ForceMode.Acceleration", "ForceMode.VelocityChange" };
    static readonly bool[] UsesMass = { true, true, false, false };
    static readonly Color[] Tints = { LabTheme.Blue, LabTheme.Amber, LabTheme.Violet, LabTheme.Green };

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Map", "Two questions, four answers", 0, 0, W, 470);
        LabUI.CardNote(card, "the same number 5, applied four ways");

        // ---- the 2 x 2 map --------------------------------------------------
        LabUI.Label(card, "cx", "ONE SHOVE   ->", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperRight, FontStyle.Bold).At(28, LabUI.CardTop, 800, 20);
        LabUI.Label(card, "cy", "MASS COUNTS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 400, 20);

        Quad(card, 28,  100, LabTheme.Blue,   "Force",
             "a continuous push - engines, rockets, wind", "mass counts  -  every step");
        Quad(card, 448, 100, LabTheme.Amber,  "Impulse",
             "one hit - a jump, a blast, the kick of a gun", "mass counts  -  one shot");
        Quad(card, 28,  250, LabTheme.Violet, "Acceleration",
             "like gravity - heavy and light fall the same", "mass ignored  -  every step");
        Quad(card, 448, 250, LabTheme.Green,  "VelocityChange",
             "just set the speed - a dash, a bounce pad", "mass ignored  -  one shot");

        LabUI.Label(card, "note",
            "The two on the top row care what the object weighs. The two on the bottom row do not - one kilo or a " +
            "hundred, the result is identical.",
            LabTheme.Small, LabTheme.InkDim).At(28, 400, 820, 50);

        // ---- the live comparison ---------------------------------------------
        LabUI.Label(card, "ml", "MASS OF THE OBJECT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(900, LabUI.CardTop, 400, 20);
        LabUI.Slider(card, 900, 96, 600, 20, 1f, 50f, 1f, LabTheme.Ink, v => { _mass = v; Refresh(); });
        _massText = LabUI.Label(card, "mv", "", 20, LabTheme.Ink, TextAnchor.MiddleLeft, FontStyle.Bold)
            .At(1530, 86, 234, 40);

        LabUI.Label(card, "rh", "SPEED YOU END UP WITH, GIVEN THE SAME 5", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(900, 148, 700, 20);
        LabUI.Hairline(card, 900, 172, 864);

        for (int i = 0; i < 4; i++)
        {
            float y = 184 + i * 56;
            _row[i] = LabUI.Round(card, "r", LabTheme.Surface2.A(0.5f), 8).At(900, y, 864, 48);
            LabUI.Label(_row[i].transform, "n", Modes[i], 17, Tints[i],
                        TextAnchor.MiddleLeft, FontStyle.Bold).At(16, 0, 400, 48);
            LabUI.Label(_row[i].transform, "m", UsesMass[i] ? "divided by mass" : "mass ignored",
                        LabTheme.Caption, LabTheme.InkDim, TextAnchor.MiddleLeft).At(400, 0, 240, 48);
            _result[i] = LabUI.Label(_row[i].transform, "v", "", 22, LabTheme.Ink,
                                     TextAnchor.MiddleRight, FontStyle.Bold).At(600, 0, 248, 48);
        }

        BuildWhy();
        Refresh();
    }

    void Quad(Transform card, float x, float y, Color c, string name, string use, string tag)
    {
        LabUI.Round(card, "q", c.A(0.13f), 12).At(x, y, 400, 138);
        LabUI.Label(card, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x + 20, y + 18, 360, 28);
        LabUI.Label(card, "u", use, 15, LabTheme.InkMid).At(x + 20, y + 50, 360, 44);
        LabUI.Label(card, "t", tag, LabTheme.Caption, c).At(x + 20, y + 104, 360, 20);
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "Why the same number gives different answers", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "<b>AddForce(Vector3.up * 5, ForceMode.Force)</b> will lift a 1 kg box gently and will not move a 50 kg " +
            "box at all. The same 5 with <b>VelocityChange</b> gives both of them exactly the same speed.\n\n" +
            "That is the whole reason jumps use Impulse or VelocityChange. A jump should reach the same height " +
            "whatever the player weighs - and if you use Force, tuning the player's mass silently retunes the " +
            "jump as well.\n\n" +
            "Drag the mass slider and watch which two numbers move.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "c",
            "rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);   <color=#97A6BE>// jump - one hit, mass counts</color>\n\n" +
            "rb.AddForce(transform.forward * thrust);                  <color=#97A6BE>// default is Force, every step</color>\n\n" +
            "rb.AddForce(dir * 10f, ForceMode.VelocityChange);         <color=#97A6BE>// dash - same for any mass</color>\n\n" +
            "rb.AddExplosionForce(700f, blastPos, 6f, 1f);             <color=#97A6BE>// blast - falls off with distance</color>",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void Refresh()
    {
        _massText.text = _mass.ToString("0.0") + " kg";

        // applying the value 5, and reading the speed one second later
        float[] v = { 5f / _mass, 5f / _mass, 5f, 5f };

        for (int i = 0; i < 4; i++)
        {
            _result[i].text = v[i].ToString("0.00") + " u/s";
            bool affected = UsesMass[i] && _mass > 1.05f;
            _result[i].color = affected ? LabTheme.Red : LabTheme.Green;
            _row[i].color = affected ? LabTheme.Red.A(0.10f) : LabTheme.Surface2.A(0.5f);
        }
    }

    public override void OnShow() { Refresh(); }
}
