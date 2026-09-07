using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - the day, hour by hour, with the budget arithmetic live.</summary>
public class Q94PlanPanel : LabPanel
{
    public override string TabName { get { return "Hour by hour"; } }

    float _smoothed = 16f;
    Text _ms, _fps, _budget, _headroom;

    protected override void Build()
    {
        BuildPlan();
        BuildBudget();
    }

    void BuildPlan()
    {
        var card = LabUI.Card(Root, "P", "One day, and the first hour is the one nobody wants to spend", 0, 0, W, 540);

        LabUI.Label(card, "h1", "WHEN", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 76, 200, 18);
        LabUI.Label(card, "h2", "WHAT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(248, 76, 560, 18);
        LabUI.Label(card, "h3", "WHY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(828, 76, W - 884, 18);
        LabUI.Hairline(card, 28, 98, W - 56);

        Row(card, 116, LabTheme.Blue, "0 - 1",
            "Measure. Development build on the device, with the Profiler attached. CPU bound or GPU bound?",
            "Without this you are guessing, and a day spent on the wrong side is the whole day. This is the hour that feels like a waste and is not.");

        Row(card, 182, LabTheme.Green, "1 - 2",
            "Turn the cheapest large knobs. Render Scale 0.8, shadow distance halved, cascades to 1, heavy post-FX off.",
            "One-line changes, near-zero risk, and in a GPU-bound case they often give thirty to forty per cent on their own.");

        Row(card, 248, LabTheme.Amber, "2 - 5",
            "The top three hotspots in the Profiler. Not the fourth.",
            "In a day you can fix three things properly, not thirty. They just have to be the right three - which is what hour one bought.");

        Row(card, 314, LabTheme.Cyan, "5 - 6",
            "Content settings: texture max size, LOD, particle size, lights nobody needs.",
            "Often a bigger saving than the code work, and much safer to change the day before a deadline.");

        Row(card, 380, LabTheme.Violet, "6 - 7",
            "Measure again, and run for ten minutes.",
            "Thermal throttling arrives after about two minutes. A thirty-second test will tell you it is fixed when it is not.");

        Row(card, 446, LabTheme.Red, "Last hour",
            "Build it, play it, and write down what you did - and what you did not.",
            "The publisher needs a build, not a half-finished fix. And the list of what you did not do is what the next sprint is made of.");
    }

    void Row(Transform card, float y, Color c, string when, string what, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 48);
        LabUI.Label(card, "t", when, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 200, 30);
        LabUI.Label(card, "w", what, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(248, y, 560, 56);
        LabUI.Label(card, "y", why, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(828, y, W - 884, 56);
    }

    void BuildBudget()
    {
        var card = LabUI.Card(Root, "B", "And the budget you are actually working against", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);
        LabUI.CardNote(card, "this machine, right now");

        float bw = 250f;
        _ms       = Stat(card, 28 + (bw + 12f) * 0f, 66, bw, "FRAME MS HERE",  LabTheme.Amber);
        _fps      = Stat(card, 28 + (bw + 12f) * 1f, 66, bw, "WHICH IS FPS",   LabTheme.Green);
        _budget   = Stat(card, 28 + (bw + 12f) * 2f, 66, bw, "MEETS",          LabTheme.Blue);
        _headroom = Stat(card, 28 + (bw + 12f) * 3f, 66, bw, "SPARE AT 30 FPS", LabTheme.Cyan);

        LabUI.Label(card, "b",
            "<b>Sixty frames a second is 16.7 milliseconds. Thirty is 33.3.</b>  A frame budget is not a target, it " +
            "is a shape: everything - gameplay, physics, rendering, UI - has to fit inside one of those two " +
            "numbers.\n\n" +
            "<b>And this is the line that lifts the whole answer:</b>  if a day is not enough to reach 60, lock to " +
            "30, make that steady, and tell the team plainly what 60 would need. A stable 30 beats an unreliable " +
            "60 every time - and saying so shows you understand shipping rather than only optimising.",
            LabTheme.Body, LabTheme.InkMid).At(28 + (bw + 12f) * 4f, 66, W - 84 - (bw + 12f) * 4f, 130);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 28, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    public override void Tick()
    {
        _smoothed = Mathf.Lerp(_smoothed, Time.unscaledDeltaTime * 1000f, 0.05f);

        _ms.text = _smoothed.ToString("0.0");
        _fps.text = Mathf.RoundToInt(1000f / Mathf.Max(0.01f, _smoothed)).ToString();

        bool sixty = _smoothed <= 16.7f;
        bool thirty = _smoothed <= 33.3f;
        _budget.text = sixty ? "60 fps" : thirty ? "30 fps" : "neither";
        _budget.color = sixty ? LabTheme.Green : thirty ? LabTheme.Amber : LabTheme.Red;

        float spare = 33.3f - _smoothed;
        _headroom.text = (spare >= 0f ? "+" : "") + spare.ToString("0.0") + " ms";
        _headroom.color = spare >= 0f ? LabTheme.Cyan : LabTheme.Red;
    }
}
