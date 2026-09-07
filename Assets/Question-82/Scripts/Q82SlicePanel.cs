using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - the same work, four ways, measured.</summary>
public class Q82SlicePanel : LabPanel
{
    public override string TabName { get { return "Nine milliseconds, or one"; } }

    static readonly string[] ModeName =
    {
        "Every enemy, every frame", "Frame buckets", "Budget cursor", "AI level of detail",
    };

    readonly Q82Director _dir = new Q82Director();
    readonly LabChip[] _chips = new LabChip[4];
    int _count = 200;

    Text _countLabel, _thinkers, _ms, _avg, _perEnemy, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildTable();
        _dir.Populate(_count);
        Push();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "Two hundred enemies, and the same thinking spread four ways", 0, 0, W, 428);
        LabUI.CardNote(card, "a Stopwatch around the real work");

        for (int i = 0; i < 4; i++)
        {
            int k = i;
            _chips[i] = LabUI.Chip(card, ModeName[i], 28 + i * 340f, LabUI.CardTop, 328, 46,
                                   i == 0 ? LabTheme.Red : LabTheme.Green,
                                   () => { _dir.Current = (Q82Director.Mode)k; Push(); }, 17);
        }

        _countLabel = LabUI.Label(card, "cl", "", LabTheme.Caption, LabTheme.InkDim,
                                  TextAnchor.UpperLeft, FontStyle.Bold).At(28, 140, 560, 18);
        LabUI.Slider(card, 28, 164, 560, 22, 20f, 800f, _count, LabTheme.Blue,
                     v => { _count = Mathf.RoundToInt(v); _dir.Populate(_count); Push(); });

        float bw = 250f;
        _thinkers = Stat(card, 640 + (bw + 12f) * 0f, 128, bw, "THINKING THIS FRAME", LabTheme.Blue);
        _ms       = Stat(card, 640 + (bw + 12f) * 1f, 128, bw, "THINKING MS",         LabTheme.Amber);
        _avg      = Stat(card, 640 + (bw + 12f) * 2f, 128, bw, "AVERAGE OVER 60",     LabTheme.Green);
        _perEnemy = Stat(card, 640 + (bw + 12f) * 3f, 128, bw, "ENEMIES",             LabTheme.Cyan);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 256, W - 84, 160);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 106);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(18, 18, w - 36, 18);
        return LabUI.Label(box.transform, "v", "-", 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(18, 44, w - 36, 46);
    }

    void Push()
    {
        for (int i = 0; i < 4; i++) _chips[i].SetSelected((int)_dir.Current == i);
        _countLabel.text = "ENEMIES  " + _count;

        _verdict.text =
            _dir.Current == Q82Director.Mode.EveryFrame
            ? LabTheme.Tag(LabTheme.Red) + "<b>Everyone thinks, every frame.</b></color>  This is what the question " +
              "describes, and the cost is simply the count times the cost of one think. Nothing here is wrong - it " +
              "is just answering a question nobody asked, because the player cannot see two hundred decisions in " +
              "one frame. They can only see that everything is moving."
            : _dir.Current == Q82Director.Mode.Buckets
            ? LabTheme.Tag(LabTheme.Green) + "<b>One bucket per frame.</b></color>  Each enemy has an id, and it " +
              "thinks only when its id lands on this frame. Ten slices means a tenth of the work per frame - and it " +
              "is one line of change.\n\n" +
              "Note that the think is given ten times the delta, because ten frames have passed for that enemy. " +
              "Forgetting that is where cooldowns and timers quietly go wrong."
            : _dir.Current == Q82Director.Mode.Budget
            ? LabTheme.Tag(LabTheme.Green) + "<b>A cursor walking the list.</b></color>  Each frame it processes a " +
              "fixed share and remembers where it stopped, so the frame time is bounded no matter how many enemies " +
              "there are.\n\n" +
              "This is the version that scales: at a thousand enemies the buckets get bigger, but a budget stays a " +
              "budget."
            : LabTheme.Tag(LabTheme.Cyan) + "<b>Level of detail, for thinking.</b></color>  " + _dir.Near +
              " enemies near the player think every frame, " + _dir.Mid + " in the middle think every fifth, and " +
              _dir.Far + " distant ones think every thirtieth.\n\n" +
              "The ones the player is looking at behave perfectly, and the ones they are not are almost free. This " +
              "is usually the best answer, because it spends the budget where it can be seen.";
    }

    public override void Tick()
    {
        _dir.Advance(Time.deltaTime);

        _thinkers.text = _dir.ThoughtsThisFrame.ToString();
        _ms.text  = _dir.LastMs.ToString("0.00");
        _avg.text = _dir.AverageMs.ToString("0.00");
        _avg.color = _dir.AverageMs > 3d ? LabTheme.Red : _dir.AverageMs > 1d ? LabTheme.Amber : LabTheme.Green;
        _perEnemy.text = _dir.All.Count.ToString();
    }

    // ---- The four approaches ----------------------------------------------
    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four ways to spread it", 0, 452, W, 328);

        LabUI.Label(card, "h1", "APPROACH", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 56, 320, 18);
        LabUI.Label(card, "h2", "HOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(368, 56, 560, 18);
        LabUI.Label(card, "h3", "WHAT YOU GET", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(948, 56, W - 1004, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 92, LabTheme.Green, "Frame bucket",
            "Give every enemy an id, and think only when id % 10 equals frame % 10.",
            "Nine milliseconds becomes about one. A single line of change.");
        Row(card, 152, LabTheme.Blue, "Update manager",
            "Remove the per-enemy Update entirely; one manager loops a list and does a share of it.",
            "The MonoBehaviour Update overhead goes too, and the ordering is yours.");
        Row(card, 212, LabTheme.Cyan, "AI level of detail",
            "Near enemies every frame, middle ones every fifth, distant ones every thirtieth.",
            "Whatever the player is looking at is perfect; the rest is nearly free.");
        Row(card, 272, LabTheme.Violet, "Budget based",
            "Process until two milliseconds have gone, then carry on from there next frame.",
            "The frame time never blows out, at any enemy count.");
    }

    void Row(Transform card, float y, Color c, string name, string how, string what)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 42);
        LabUI.Label(card, "n", name, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 320, 44);
        LabUI.Label(card, "h", how, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(368, y, 560, 50);
        LabUI.Label(card, "w", what, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(948, y, W - 1004, 50);
    }
}
