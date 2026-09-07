using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the four attributes that turn a field into something a designer
/// can use without asking you first. The mock Inspector on the left is live.
/// </summary>
public class Q8AttributesPanel : LabPanel
{
    public override string TabName { get { return "Inspector attributes"; } }

    Text _speedVal, _dialogue;

    protected override void Build()
    {
        BuildInspector();
        BuildCode();
        BuildWhy();
    }

    void BuildInspector()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Insp", "What the designer sees", 0, 0, cw, 470);
        LabUI.CardNote(card, "the slider really works");

        var panel = LabUI.Round(card, "p", LabTheme.Surface2, 10).At(28, LabUI.CardTop, cw - 56, 356);
        float pw = cw - 56f;

        // [Header("Combat")]
        LabUI.Label(panel.transform, "h", "Combat", 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 18, pw - 40, 24);
        LabUI.Hairline(panel.transform, 20, 44, pw - 40);

        // [Range(1, 20)]
        LabUI.Label(panel.transform, "sl", "Speed", 17, LabTheme.InkMid, TextAnchor.MiddleLeft).At(20, 62, 180, 40);
        LabUI.Slider(panel.transform, 200, 74, pw - 300, 16, 1f, 20f, 5f, LabTheme.Blue, OnSpeed);
        _speedVal = LabUI.Label(panel.transform, "sv", "5.0", 17, LabTheme.Ink, TextAnchor.MiddleRight, FontStyle.Bold)
            .At(pw - 90, 62, 70, 40);

        // [Tooltip]
        LabUI.Label(panel.transform, "dl", "Dash Speed", 17, LabTheme.InkMid, TextAnchor.MiddleLeft).At(20, 118, 200, 40);
        var field = LabUI.Round(panel.transform, "df", LabTheme.Surface, 6).At(200, 126, pw - 300, 26);
        LabUI.Label(field.transform, "dv", "18", 16, LabTheme.Ink, TextAnchor.MiddleLeft).At(10, 0, 200, 26);

        var tip = LabUI.Round(panel.transform, "tip", LabTheme.Ink, 8).At(200, 158, 300, 34);
        LabUI.Label(tip.transform, "tt", "Meters per second", 14, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
        field.raycastTarget = true;
        LabUI.Tooltip(field, (RectTransform)tip.transform);
        LabUI.Label(panel.transform, "th", "hover the box", 12, LabTheme.InkDim, TextAnchor.MiddleLeft)
            .At(pw - 150, 118, 130, 40);

        // [Header("Dialogue")] + [TextArea]
        LabUI.Label(panel.transform, "h2", "Dialogue", 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 208, pw - 40, 24);
        LabUI.Hairline(panel.transform, 20, 234, pw - 40);

        var area = LabUI.Round(panel.transform, "ta", LabTheme.Surface, 6).At(20, 250, pw - 40, 88);
        _dialogue = LabUI.Label(area.transform, "tav",
            "You should not have come here.\nTurn back while the gate is still open.",
            16, LabTheme.Ink).At(12, 10, pw - 64, 70);
    }

    void BuildCode()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Code", "What you wrote to get it", cw + 24f, 0, cw, 470);

        LabUI.Label(card, "c",
            "[Header(\"Combat\")]\n" +
            "<color=#97A6BE>// a heading, so the Inspector is not one long list</color>\n\n" +
            "[SerializeField] [Range(1f, 20f)]\n" +
            "private float speed = 5f;\n" +
            "<color=#97A6BE>// a slider, and an impossible value becomes impossible</color>\n\n" +
            "[SerializeField] [Tooltip(\"Meters per second\")]\n" +
            "private float dashSpeed = 18f;\n" +
            "<color=#97A6BE>// the designer stops asking you what the unit is</color>\n\n" +
            "[Header(\"Dialogue\")]\n" +
            "[SerializeField] [TextArea]\n" +
            "private string dialogue;\n" +
            "<color=#97A6BE>// a real text box instead of a one-line field</color>",
            LabTheme.Small, LabTheme.Ink).At(28, LabUI.CardTop, cw - 56, 356);
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "Why bother", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "Every one of these is doing the same job: moving a decision out of your head and into the Inspector, " +
            "where the person tuning the game can reach it.\n\n" +
            "<b>Range</b> is the one that earns its keep quickest. A field that cannot be set to a nonsense value " +
            "is a whole class of bug report that never gets filed - and it costs you eleven characters.\n\n" +
            "None of them need the field to be public. <b>[SerializeField] private</b> keeps the field yours while " +
            "still handing the Inspector everything it needs.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 190);

        LabUI.Label(card, "more",
            "<b>A few more worth knowing</b>\n\n" +
            "[Space(10)]  -  breathing room between groups\n" +
            "[Min(0)]  -  a floor without a ceiling\n" +
            "[HideInInspector] public  -  serialized, but not shown\n" +
            "[System.NonSerialized] public  -  public, but never saved\n" +
            "[SerializeField] private  -  hidden from code, shown to the designer",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 190);
    }

    void OnSpeed(float v)
    {
        _speedVal.text = v.ToString("0.0");
    }
}
