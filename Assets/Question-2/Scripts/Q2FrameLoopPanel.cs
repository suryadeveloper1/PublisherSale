using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tab 1 - the answer to "how many times does each run per frame".
///
/// Top: three live counters for the current frame.
/// Bottom: the last second drawn on a real time axis, so you can see that render
/// frames change length while the physics step never does.
/// </summary>
public class Q2FrameLoopPanel : Q2Panel
{
    public override string TabName { get { return "The frame loop"; } }

    const double WindowSec = 1.0;
    const float  StripX    = LabUI.CardPad;

    // Row offsets inside the timeline card.
    const float RowFramesY = 88f,  RowFramesH = 70f;
    const float RowTicksY  = 200f, RowTicksH  = 52f;
    const float RowCountY  = 258f, RowCountH  = 20f;
    const float RowAxisY   = 284f;

    RectTransform _strip;
    float _stripW;

    Text[] _big = new Text[3];
    Text[] _sub = new Text[3];
    Text _dist;

    readonly int[] _buckets = new int[4];

    protected override void Build()
    {
        // ---- Live counters --------------------------------------------------
        var top = LabUI.Card(Root, "ThisFrame", "This frame", 0, 0, W, 246);
        LabUI.CardNote(top, "resets every frame");

        float pw = (W - LabUI.CardPad * 2f - 36f) / 3f;
        Counter(top, 0, LabUI.CardPad,                    pw, LabTheme.Amber,  "FixedUpdate", "fixed 0.02 s step");
        Counter(top, 1, LabUI.CardPad + pw + 18f,         pw, LabTheme.Blue,   "Update",      "once per render frame");
        Counter(top, 2, LabUI.CardPad + (pw + 18f) * 2f,  pw, LabTheme.Violet, "LateUpdate",  "after every Update");

        // ---- Timeline --------------------------------------------------------
        _strip = LabUI.Card(Root, "Timeline", "The last second", 0, 270, W, 386);
        LabUI.CardNote(_strip, "oldest on the left    ->    now on the right");
        _stripW = W - StripX * 2f;

        LabUI.Label(_strip, "CapA", "RENDER FRAMES   -   block width = that frame's real duration",
                   LabTheme.Caption, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(StripX, 64, 900, 20);

        LabUI.Label(_strip, "CapB", "FIXEDUPDATE   -   one tick every fixedDeltaTime, always the same gap",
                   LabTheme.Caption, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(StripX, 176, 900, 20);

        LabUI.Hairline(_strip, StripX, 326, _stripW);

        LabUI.Label(_strip, "Take",
            "Frame length changes. The physics step never does.",
            LabTheme.Small, LabTheme.InkMid).At(StripX, 344, 800, 24);

        _dist = LabUI.Label(_strip, "Dist", "", LabTheme.Small, LabTheme.InkMid, TextAnchor.UpperRight)
            .At(StripX, 344, _stripW, 24);
    }

    void Counter(Transform card, int i, float x, float w, Color c, string name, string sub)
    {
        var box = LabUI.Round(card, "Slot " + name, LabTheme.Surface2, 12).At(x, LabUI.CardTop, w, 150);

        LabUI.Label(box.transform, "N", name, 16, c, TextAnchor.UpperCenter, FontStyle.Bold)
            .At(0, 20, w, 22);
        _big[i] = LabUI.Label(box.transform, "V", "0", LabTheme.Number, c, TextAnchor.UpperCenter, FontStyle.Bold)
            .At(0, 44, w, 78);
        _sub[i] = LabUI.Label(box.transform, "S", sub, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperCenter)
            .At(0, 122, w, 20);
    }

    // =========================================================================
    public override void Tick()
    {
        if (P == null) return;
        PaintCounters();
        DrawTimeline();
    }

    void PaintCounters()
    {
        int n = P.FixedThisFrame;
        _big[0].text = n.ToString();
        _big[1].text = "1";
        _big[2].text = "1";

        _sub[0].text = n == 0 ? "did not run this frame"
                     : n >= 2 ? "catching up"
                     : "fixed 0.02 s step";
        _sub[0].color = n == 0 ? LabTheme.Red : n >= 2 ? LabTheme.Amber : LabTheme.InkDim;

        P.Distribution(150, _buckets);
        float total = Mathf.Max(1, P.SampleSize(150));
        _dist.text = string.Format(
            "Last 150 frames - FixedUpdate ran {0}0x in {1:0}%{2}   -   1x in {3:0}%   -   2x or more in {4:0}%",
            LabTheme.Tag(LabTheme.Amber), 100f * _buckets[0] / total, "</color>",
            100f * _buckets[1] / total,
            100f * (_buckets[2] + _buckets[3]) / total);
    }

    void DrawTimeline()
    {
        BeginPool();

        double t0 = P.Now - WindowSec;

        // ---- render frames ----------------------------------------------------
        int drawn = 0;
        for (int i = 0; i < P.FrameCount && drawn < 240; i++)
        {
            var f = P.GetFrame(i);
            if (f.End < t0) continue;

            float x0 = Mathf.Max(0f, MapX(f.Start, t0));
            float x1 = Mathf.Min(_stripW, MapX(f.End, t0));
            float w  = x1 - x0;
            if (w < 0.6f) continue;
            drawn++;

            var b = PoolBox(_strip);
            b.color = f.Spike           ? LabTheme.Red.A(0.85f)
                    : f.FixedCount >= 2 ? LabTheme.Amber.A(0.75f)
                    : LabTheme.Blue.A(i % 2 == 0 ? 0.38f : 0.24f);
            Soften(b, w);
            b.At(StripX + x0, RowFramesY, Mathf.Max(1f, w - 2f), RowFramesH);

            if (w > 54f)
            {
                var t = PoolText(_strip);
                t.text = (f.Length * 1000.0).ToString("0") + " ms";
                t.fontSize = 14;
                t.color = LabTheme.Ink.A(0.9f);
                t.alignment = TextAnchor.MiddleCenter;
                t.At(StripX + x0, RowFramesY, w, RowFramesH);
            }

            if (w > 16f)
            {
                var n = PoolText(_strip);
                n.text = f.FixedCount.ToString();
                n.fontSize = f.FixedCount >= 2 ? 17 : 14;
                n.color = f.FixedCount == 0 ? LabTheme.InkDim
                        : f.FixedCount >= 2 ? LabTheme.Amber : LabTheme.Amber.A(0.75f);
                n.alignment = TextAnchor.MiddleCenter;
                n.At(StripX + x0, RowCountY, w, RowCountH);
            }
        }

        // ---- physics ticks ------------------------------------------------------
        for (int i = 0; i < P.TickCount; i++)
        {
            double t = P.GetTick(i);
            if (t < t0) continue;
            float x = MapX(t, t0);
            if (x < 0f || x > _stripW) continue;

            var b = PoolBox(_strip);
            b.color = LabTheme.Amber;
            Soften(b, 0f);
            b.At(StripX + x - 1.5f, RowTicksY, 3f, RowTicksH);
        }

        // ---- time axis ------------------------------------------------------------
        const int TotalMs = (int)(WindowSec * 1000.0);
        for (int ms = 0; ms <= TotalMs; ms += 200)
        {
            float x = _stripW - (ms / (float)TotalMs) * _stripW;

            var g = PoolBox(_strip);
            g.color = LabTheme.Line;
            Soften(g, 0f);
            g.At(StripX + x, RowAxisY, 1f, 7f);

            var t = PoolText(_strip);
            t.text = ms == 0 ? "now" : "-" + (ms / 1000f).ToString("0.0") + "s";
            t.fontSize = 12;
            t.color = LabTheme.InkDim;
            t.alignment = TextAnchor.UpperCenter;
            t.At(StripX + x - 30f, RowAxisY + 10f, 60f, 18f);
        }

        EndPool();
    }

    /// <summary>Wide blocks get soft corners, thin ones stay crisp.</summary>
    static void Soften(Image img, float w)
    {
        if (w > 14f)
        {
            img.sprite = LabTheme.RoundedRect(3);
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f;
        }
        else if (img.sprite != null)
        {
            img.sprite = null;
            img.type = Image.Type.Simple;
        }
    }

    float MapX(double t, double t0)
    {
        return (float)((t - t0) / WindowSec) * _stripW;
    }
}
