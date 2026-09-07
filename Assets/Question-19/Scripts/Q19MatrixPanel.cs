using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the Layer Collision Matrix, and how quickly the pair count falls.
/// Untick a box and the number of pairs the engine has to consider really does
/// drop by that much - the arithmetic here is exact.
/// </summary>
public class Q19MatrixPanel : LabPanel
{
    public override string TabName { get { return "The matrix"; } }

    const int N = 7;
    static readonly string[] Layers = { "Default", "Player", "Enemy", "Bullet", "Pickup", "Ground", "Ragdoll" };
    static readonly int[] Counts    = { 40, 1, 60, 220, 90, 30, 24 };   // objects on each layer

    readonly bool[,] _on = new bool[N, N];
    readonly Image[,] _cell = new Image[N, N];

    Text _pairs, _story;
    Image _barFill;
    int _startPairs;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "M", "Project Settings, Physics, Layer Collision Matrix", 0, 0, W, 470);
        LabUI.CardNote(card, "click a box to stop those two layers ever being tested");

        float cell = 54f, ox = 220f, oy = 130f;

        for (int c = 0; c < N; c++)
            LabUI.Label(card, "ch", Layers[c], LabTheme.Caption, LabTheme.InkDim,
                        TextAnchor.LowerCenter).At(ox + c * cell - 20f, oy - 74f, cell + 40f, 70f);

        for (int r = 0; r < N; r++)
        {
            LabUI.Label(card, "rh", Layers[r] + "   (" + Counts[r] + ")", LabTheme.Caption, LabTheme.InkDim,
                        TextAnchor.MiddleRight).At(28, oy + r * cell, 180, cell);

            for (int c = 0; c <= r; c++)
            {
                int rr = r, cc = c;
                _on[r, c] = true;
                var chip = LabUI.Chip(card, "", ox + c * cell, oy + r * cell, cell - 6f, cell - 6f,
                                      LabTheme.Green, () => Toggle(rr, cc));
                chip.Label.gameObject.SetActive(false);
                _cell[r, c] = chip.Bg;
            }
        }

        var box = LabUI.Round(card, "b", LabTheme.Surface2, 12).At(660, oy - 62f, W - 688, 210);
        LabUI.Label(box.transform, "k", "PAIRS THE ENGINE HAS TO CONSIDER", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 600, 20);
        _pairs = LabUI.Label(box.transform, "v", "", 48, LabTheme.Ink,
                             TextAnchor.UpperLeft, FontStyle.Bold).At(24, 46, 500, 56);
        LabUI.Round(box.transform, "t", LabTheme.Surface, 8).At(24, 116, W - 760, 24);
        _barFill = LabUI.Round(box.transform, "f", LabTheme.Red, 8).At(24, 116, W - 760, 24);
        LabUI.Label(box.transform, "n", "worst case, before any spatial culling - but the ratio is what matters",
                    LabTheme.Caption, LabTheme.InkDim).At(24, 150, 700, 20);

        _story = LabUI.Label(card, "s", "", LabTheme.Body, LabTheme.InkMid).At(660, 320, W - 688, 130);

        BuildWhy();

        _startPairs = TotalPairs();
        Refresh();
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "Why this is the first thing to try", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "Every physics step, the engine has to work out which pairs of colliders might be touching. The matrix " +
            "is how you tell it which pairs are not worth asking about at all.\n\n" +
            "Some of them are obvious once you look: bullets do not need to collide with other bullets, pickups do " +
            "not need to collide with pickups, ragdoll parts do not need to test against bullets. Each of those is " +
            "one tick, and each one deletes a whole rectangle of work.\n\n" +
            "It costs a minute, it changes no code, and it cannot introduce a bug anywhere except in the pairs you " +
            "deliberately switched off. That is why it goes first.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "t",
            "<b>The ones worth unticking first</b>\n\n" +
            "Bullet x Bullet          -  they never interact\n" +
            "Pickup x Pickup       -  same\n" +
            "Ragdoll x Bullet      -  usually not wanted\n" +
            "Enemy x Pickup       -  enemies do not collect things\n" +
            "Ground x Ground     -  nothing to say\n\n" +
            "<color=#97A6BE>The largest layers are the ones to look at first. Two layers with 200 objects each are " +
            "worth far more than two with five.</color>",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void Toggle(int r, int c) { _on[r, c] = !_on[r, c]; Refresh(); }

    public override void OnShow()
    {
        for (int r = 0; r < N; r++)
            for (int c = 0; c <= r; c++) _on[r, c] = true;
        Refresh();
    }

    int TotalPairs()
    {
        int total = 0;
        for (int r = 0; r < N; r++)
            for (int c = 0; c <= r; c++)
            {
                if (!_on[r, c]) continue;
                total += r == c ? Counts[r] * (Counts[r] - 1) / 2 : Counts[r] * Counts[c];
            }
        return total;
    }

    void Refresh()
    {
        for (int r = 0; r < N; r++)
            for (int c = 0; c <= r; c++)
                _cell[r, c].color = _on[r, c] ? LabTheme.Green.A(0.20f) : LabTheme.Surface2;

        int pairs = TotalPairs();
        _pairs.text = pairs.ToString("N0");

        float ratio = _startPairs > 0 ? (float)pairs / _startPairs : 1f;
        _pairs.color = ratio > 0.75f ? LabTheme.Red : ratio > 0.4f ? LabTheme.Amber : LabTheme.Green;
        ((RectTransform)_barFill.transform).sizeDelta = new Vector2((W - 760f) * ratio, 24f);
        _barFill.color = _pairs.color;

        _story.text = ratio > 0.99f
            ? "<color=#97A6BE>Everything is ticked, which is the default. Start unticking the pairs that make no " +
              "sense and watch the number fall.</color>"
            : string.Format("Down to {0}{1:0}%</color> of what it was, and nothing in the game behaves differently. " +
                            "The largest wins come from the layers with the most objects on them - unticking two " +
                            "layers of 200 removes forty thousand pairs on its own.",
                            LabTheme.Tag(_pairs.color), ratio * 100f);
    }
}
