using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - what the waiting actually costs, with the arithmetic on sliders.
/// </summary>
public class Q63CostPanel : LabPanel
{
    public override string TabName { get { return "What waiting costs"; } }

    int _devs = 10;
    float _minutesEach = 30f;
    float _rate = 40f;

    Text _devLabel, _minLabel, _rateLabel, _hours, _cost, _verdict;
    Image _bar;

    protected override void Build()
    {
        BuildCalc();
        BuildArgue();
        Refresh();
    }

    void BuildCalc()
    {
        var card = LabUI.Card(Root, "C", "Editor speed is developer time, and it adds up quickly", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        _devLabel = LabUI.Label(card, "dk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 620, 22, 1f, 40f, _devs, LabTheme.Blue,
                     v => { _devs = Mathf.RoundToInt(v); Refresh(); });

        _minLabel = LabUI.Label(card, "mk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 62f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 86f, 620, 22, 2f, 90f, _minutesEach, LabTheme.Amber,
                     v => { _minutesEach = v; Refresh(); });

        _rateLabel = LabUI.Label(card, "rk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 124f, 620, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 148f, 620, 22, 10f, 120f, _rate, LabTheme.Green,
                     v => { _rate = v; Refresh(); });

        LabUI.Label(card, "hk", "HOURS LOST PER WEEK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(720, LabUI.CardTop, 500, 18);
        _hours = LabUI.Label(card, "h", "", 62, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(720, LabUI.CardTop + 22f, 500, 76);

        LabUI.Label(card, "ck", "AND WHAT THAT COSTS, PER YEAR", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(720, LabUI.CardTop + 110f, 500, 18);
        _cost = LabUI.Label(card, "c", "", 46, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(720, LabUI.CardTop + 132f, 500, 60);

        LabUI.Box(card, "tr", LabTheme.Surface2).At(720, LabUI.CardTop + 202f, 620, 24);
        _bar = LabUI.Box(card, "b", LabTheme.Amber).At(720, LabUI.CardTop + 202f, 10, 24);
        LabUI.Label(card, "sc", "against one full-time person's year", LabTheme.Caption, LabTheme.InkDim)
            .At(720, LabUI.CardTop + 232f, 500, 20);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(28, LabUI.CardTop + 200f, 620, 170);

        LabUI.Label(card, "n",
            "The hourly rate is here only to turn hours into a number a manager will act on. Set it to whatever is " +
            "plausible where you are - the point is the shape, not the currency.",
            LabTheme.Small, LabTheme.InkDim).At(720, LabUI.CardTop + 262f, W - 776, 60);
    }

    void BuildArgue()
    {
        var card = LabUI.Card(Root, "A", "Which is why this is worth arguing for", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 172);
        LabUI.Box(a.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "The framing that works", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "\"Editor speed is developer time. I treat it as a performance problem, not an inconvenience.\"\n\n" +
            "That sentence separates somebody who thinks about the team from somebody who only talks about " +
            "gameplay - and it is true, which helps.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 116);

        var b = LabUI.Round(card, "B", LabTheme.Blue.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 172);
        LabUI.Box(b.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "And the order to do it in", 21, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "Accelerator first - it is one machine and it fixes the worst number.\n\n" +
            "Then Auto Refresh off, then asmdefs, then splitting the heaviest scenes. Each of those is a day at " +
            "most, and each is permanent.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 116);

        LabUI.Label(card, "f",
            "<b>Four minutes, on your own project:</b> look at the size of Library and of Assets. Then turn Auto " +
            "Refresh off for a day and press Ctrl+R when you want a compile. The difference in how the day feels " +
            "is larger than the number suggests.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Refresh()
    {
        _devLabel.text = _devs + " DEVELOPERS";
        _minLabel.text = "WAITING " + _minutesEach.ToString("0") + " MINUTES EACH, PER DAY";
        _rateLabel.text = "AT " + _rate.ToString("0") + " AN HOUR";

        float hoursWeek = _devs * (_minutesEach / 60f) * 5f;
        float costYear = hoursWeek * 46f * _rate;

        _hours.text = hoursWeek.ToString("0") + " h";
        _cost.text = costYear >= 1000f ? (costYear / 1000f).ToString("0") + "K" : costYear.ToString("0");
        _cost.color = hoursWeek > 40f ? LabTheme.Red : hoursWeek > 15f ? LabTheme.Amber : LabTheme.Green;
        _bar.color = _cost.color;
        _bar.At(720, LabUI.CardTop + 202f, Mathf.Max(10f, 620f * Mathf.Clamp01(hoursWeek / 40f)), 24);

        _verdict.text =
            hoursWeek >= 40f
                ? LabTheme.Tag(LabTheme.Red) + "<b>More than a full-time person.</b></color>\n\n" +
                  "The team is spending an entire salary on waiting, every year, and nobody has ever written it " +
                  "down.\n\nA Unity Accelerator is one machine on the network and would take most of this back."
                : hoursWeek >= 15f
                ? LabTheme.Tag(LabTheme.Amber) + "<b>" + hoursWeek.ToString("0") + " hours a week.</b></color>\n\n" +
                  "That is most of a working day, spread thinly enough that nobody notices it going.\n\n" +
                  "Which is exactly why it never gets prioritised - and why putting a number on it is the useful " +
                  "part."
                : LabTheme.Tag(LabTheme.Green) + "<b>Manageable.</b></color>\n\n" +
                  "Drag the developer count up, or the waiting time. Both grow faster than people expect, and both " +
                  "grow on their own as a project gets larger.";
    }
}
