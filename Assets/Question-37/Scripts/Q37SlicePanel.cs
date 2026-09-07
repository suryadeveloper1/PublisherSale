using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 3 - time slicing, and when this whole pattern is not worth it.</summary>
public class Q37SlicePanel : LabPanel
{
    public override string TabName { get { return "Time slicing, and when not to"; } }

    int _objects = 2000;
    int _slice = 4;
    Text _objLabel, _sliceLabel, _perFrame, _rate, _verdict;
    Image _fill;

    protected override void Build()
    {
        BuildSlice();
        BuildWhenNot();
        Refresh();
    }

    void BuildSlice()
    {
        var card = LabUI.Card(Root, "S", "Not everything has to think every frame", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#97A6BE>// every object, every frame</color>\n" +
            "for (int i = 0; i < all.Count; i++) all[i].Tick(dt);\n\n" +
            "<color=#5EEAD4>// a quarter of them each frame - each object every 4th frame</color>\n" +
            "int start = Time.frameCount % 4;\n" +
            "for (int i = start; i < all.Count; i += 4) all[i].Tick(dt * 4f);",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 740, 150);

        LabUI.Label(card, "note",
            "Note the <b>dt * 4</b>. Each object is now seeing four frames' worth of time, so anything it integrates " +
            "has to be told that - otherwise everything slows to a quarter speed.",
            LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 160f, 740, 50);

        _objLabel = LabUI.Label(card, "ok", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 222f, 740, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 246f, 740, 22, 100f, 8000f, _objects, LabTheme.Blue,
                     v => { _objects = Mathf.RoundToInt(v / 100f) * 100; Refresh(); });

        _sliceLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 282f, 740, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 306f, 740, 22, 1f, 10f, _slice, LabTheme.Cyan,
                     v => { _slice = Mathf.RoundToInt(v); Refresh(); });

        LabUI.Label(card, "pk", "TICKS PER FRAME", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(820, LabUI.CardTop, 400, 18);
        _perFrame = LabUI.Label(card, "p", "", 58, LabTheme.Cyan, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(820, LabUI.CardTop + 22f, 400, 72);
        _rate = LabUI.Label(card, "r", "", 20, LabTheme.InkDim, TextAnchor.UpperLeft).At(820, LabUI.CardTop + 98f, 460, 30);

        LabUI.Box(card, "tr", LabTheme.Surface2).At(820, LabUI.CardTop + 140f, 620, 22);
        _fill = LabUI.Box(card, "fl", LabTheme.Cyan).At(820, LabUI.CardTop + 140f, 4, 22);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(820, LabUI.CardTop + 176f, W - 876, 160);
    }

    void BuildWhenNot()
    {
        var card = LabUI.Card(Root, "N", "And the honest half of the answer", 0, 452, W, 328);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "What it costs to adopt", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Every object now depends on a manager existing, and on registering and unregistering correctly. " +
            "Forgetting the unregister leaves destroyed objects in the list.\n\n" +
            "Debugging gets slightly harder too: a stack trace that used to say Enemy.Update now says " +
            "TickManager.Update, and you have to look one level further to find out which enemy.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 132);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "So when to actually do it", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "When the Profiler shows thousands of Update calls and they add up to something worth having. Not " +
            "before.\n\n" +
            "For fifty objects this is a pattern with no benefit and a real cost - and saying that out loud is what " +
            "makes the rest of the answer credible rather than dogmatic.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 132);

        LabUI.Label(card, "f",
            "Time slicing, though, is worth reaching for much earlier - it costs one line and it is usually the " +
            "larger of the two wins. Distance-based is better still: enemies near the player think every frame, " +
            "distant ones every eighth.",
            LabTheme.Body, LabTheme.InkMid).At(28, 282, W - 56, 44);
    }

    void Refresh()
    {
        int per = Mathf.CeilToInt(_objects / (float)_slice);
        _objLabel.text   = _objects + " OBJECTS";
        _sliceLabel.text = _slice == 1 ? "EVERY OBJECT, EVERY FRAME" : "EACH OBJECT EVERY " + _slice + " FRAMES";

        _perFrame.text = per.ToString();
        _rate.text = _slice == 1
            ? "every object updates 60 times a second"
            : "each object updates " + (60f / _slice).ToString("0") + " times a second";

        _fill.At(820, LabUI.CardTop + 140f, Mathf.Max(4f, 620f * (per / (float)_objects)), 22);

        _verdict.text = _slice == 1
            ? "The baseline. Everything thinks every frame, whether it needs to or not - including the enemy behind " +
              "a wall two hundred metres away."
            : LabTheme.Tag(LabTheme.Green) + "<b>" + (100f - 100f / _slice).ToString("0") + "% less work per frame" +
              "</b></color>, and for most AI nobody can tell.\n\n" +
              "At " + (60f / _slice).ToString("0") + " decisions a second an enemy still reacts within " +
              (_slice / 60f * 1000f).ToString("0") + " ms, which is well inside the time a player takes to notice " +
              "anything.\n\n" +
              "The cases where it shows are the ones that have to be exact: aiming, hit detection, anything the " +
              "player is looking straight at. Those stay on every frame.";
    }
}
