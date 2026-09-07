using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the five fixes, cheapest first, with a budget that comes down as
/// you apply them. The millisecond figures are a plausible model, not a
/// measurement, and the panel says so.
/// </summary>
public class Q19BudgetPanel : LabPanel
{
    public override string TabName { get { return "Five fixes"; } }

    const float Start = 8.0f;

    static readonly string[] Names =
    {
        "1.  Clear out the Layer Collision Matrix",
        "2.  Replace Mesh Colliders with primitives",
        "3.  Fix which objects have a Rigidbody",
        "4.  Check the Fixed Timestep",
        "5.  Let bodies fall asleep",
    };
    static readonly string[] How =
    {
        "Project Settings, Physics. Bullets do not need to collide with bullets, pickups not with pickups. Every tick you remove deletes thousands of pair checks.",
        "Two or three Box or Capsule colliders instead of one Mesh Collider. Primitives are several times cheaper. If a mesh is unavoidable, tick Convex and give it a simplified mesh.",
        "Nothing static should have a Rigidbody, and anything that moves must have one. A moving platform without one rebuilds the static tree every step.",
        "0.02 is right for mobile. If somebody has set 0.0166 or 0.01, physics is already 20 to 100 percent more expensive. This slider is quietly wrong surprisingly often.",
        "A Rigidbody that has stopped puts itself to sleep and costs nothing. Nudging every body every frame, or calling WakeUp on everything, means none of them ever get to.",
    };
    static readonly float[] Saves = { 2.4f, 1.9f, 1.1f, 1.4f, 0.7f };
    static readonly string[] Effort = { "one minute", "an afternoon", "one afternoon", "one minute", "a careful look" };
    static readonly Color[] Tints = { LabTheme.Green, LabTheme.Amber, LabTheme.Blue, LabTheme.Green, LabTheme.Violet };

    readonly bool[] _done = new bool[5];
    readonly LabChip[] _chips = new LabChip[5];
    readonly Text[] _saveText = new Text[5];

    Image _barFill;
    Text _barText, _verdict;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "B", "Physics is taking 8 ms a frame. What do you change first?", 0, 0, W, 470);
        LabUI.CardNote(card, "the millisecond figures are a plausible model, not a measurement");

        for (int i = 0; i < 5; i++)
        {
            int idx = i;
            float y = LabUI.CardTop + i * 78;

            var chip = LabUI.Chip(card, "", 28, y, 1160, 68, Tints[i], () => Toggle(idx));
            chip.Label.gameObject.SetActive(false);
            _chips[i] = chip;

            LabUI.Label(chip.Root, "n", Names[i], 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(18, 8, 700, 24);
            LabUI.Label(chip.Root, "h", How[i], LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft)
                .At(18, 32, 1000, 32);
            _saveText[i] = LabUI.Label(chip.Root, "s", "", 17, Tints[i],
                                       TextAnchor.MiddleRight, FontStyle.Bold).At(940, 0, 200, 68);
        }

        var box = LabUI.Round(card, "bar", LabTheme.Surface2, 12).At(1216, LabUI.CardTop, 548, 200);
        LabUI.Label(box.transform, "k", "PHYSICS TIME PER FRAME", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 500, 20);
        _barText = LabUI.Label(box.transform, "v", "", 44, LabTheme.Ink,
                               TextAnchor.UpperLeft, FontStyle.Bold).At(24, 44, 400, 52);
        LabUI.Round(box.transform, "t", LabTheme.Surface, 8).At(24, 108, 500, 26);
        _barFill = LabUI.Round(box.transform, "f", LabTheme.Red, 8).At(24, 108, 500, 26);
        LabUI.Label(box.transform, "budget", "a 60 FPS frame is 16.6 ms in total", LabTheme.Caption, LabTheme.InkDim)
            .At(24, 144, 500, 20);

        _verdict = LabUI.Label(card, "vd", "", LabTheme.Body, LabTheme.InkMid).At(1216, 300, 548, 150);

        BuildMeasure();
        Refresh();
    }

    void BuildMeasure()
    {
        var card = LabUI.Card(Root, "M", "Measure before you change anything", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "The order above is cheapest-effort first, which is what an interviewer is listening for. But the very " +
            "first move is not on the list: <b>open the Profiler</b>.\n\n" +
            "Look at where the Physics row is actually spending its time. Physics.Processing is the simulation " +
            "itself. Physics.UpdateBodies is the cost of moving things. And a large slice of it is often not " +
            "physics at all - it is your own OnTriggerStay and OnCollisionStay callbacks, which run per pair per " +
            "step and get attributed to Physics.\n\n" +
            "It is genuinely common to find that the simulation is fine and one callback is doing a GetComponent " +
            "fifty times a second.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "q",
            "<b>\"Why does a Mesh Collider have to be Convex?\"</b>\n\n" +
            "PhysX works out contacts on convex shapes - ones with no dents. On those, \"is this point inside?\" " +
            "has a cheap answer.\n\n" +
            "So a concave Mesh Collider can only ever be static. To put one on a Rigidbody you have to tick Convex, " +
            "and Unity then wraps it in a simplified 255-face shell.\n\n" +
            "Which is why a cup or a donut never collides correctly around its hole - the right answer there is " +
            "several small primitive colliders instead.",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void Toggle(int i) { _done[i] = !_done[i]; Refresh(); }

    public override void OnShow()
    {
        for (int i = 0; i < 5; i++) _done[i] = false;
        Refresh();
    }

    void Refresh()
    {
        float ms = Start;
        int n = 0;
        for (int i = 0; i < 5; i++)
        {
            if (_done[i]) { ms -= Saves[i]; n++; }
            _chips[i].Bg.color = _done[i] ? Tints[i].A(0.18f) : LabTheme.Surface2;
            _saveText[i].text = (_done[i] ? "-" : "saves ") + Saves[i].ToString("0.0") + " ms\n" +
                                "<color=#97A6BE>" + Effort[i] + "</color>";
        }
        ms = Mathf.Max(0.5f, ms);

        _barText.text = ms.ToString("0.0") + " ms";
        _barText.color = ms > 5f ? LabTheme.Red : ms > 2.5f ? LabTheme.Amber : LabTheme.Green;

        ((RectTransform)_barFill.transform).sizeDelta = new Vector2(500f * Mathf.Clamp01(ms / Start), 26f);
        _barFill.color = _barText.color;

        _verdict.text = n == 0
            ? "<color=#97A6BE>Eight milliseconds of a sixteen millisecond frame is half your budget gone before " +
              "anything is drawn. Start with the cheapest fix.</color>"
            : n < 5
                ? n + " of 5 applied. " + LabTheme.Tag(LabTheme.Green) + (Start - ms).ToString("0.0") +
                  " ms back</color> so far.\n\nNotice that the two one-minute fixes are worth more than the two " +
                  "that cost you an afternoon. That ordering is the actual answer to this question."
                : LabTheme.Tag(LabTheme.Green) + "All five.</color>  From 8.0 down to " + ms.ToString("0.0") +
                  " ms, and most of it came from two settings screens rather than from rewriting anything.";
    }
}
