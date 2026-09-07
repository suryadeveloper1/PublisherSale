using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - load three objects for real and print the order Unity used.
/// Nothing here is scripted: the rows come out of Q1Probe.Log.
/// </summary>
public class Q1PhasesPanel : LabPanel
{
    public override string TabName { get { return "The four phases"; } }

    static readonly string[] Names   = { "Player", "Enemy", "Manager" };
    static readonly Color[]  Colours = new Color[3];

    GameObject _batch;
    Transform  _rows;
    Text       _verdict, _count;
    bool       _dirty;

    protected override void Build()
    {
        Colours[0] = LabTheme.Blue;
        Colours[1] = LabTheme.Amber;
        Colours[2] = LabTheme.Violet;

        BuildDiagram();
        BuildLive();
    }

    // ---- The picture -------------------------------------------------------
    void BuildDiagram()
    {
        var card = LabUI.Card(Root, "Phases", "Unity walks the scene column by column, not row by row", 0, 0, W, 336);
        LabUI.CardNote(card, "three objects, four phases");

        float x0 = 28f, colW = (W - 56f - 36f) / 4f, gap = 12f;

        Phase(card, x0 + (colW + gap) * 0f, colW, "PHASE 1", "Awake", LabTheme.Blue,
              "every object's own setup", true);
        Phase(card, x0 + (colW + gap) * 1f, colW, "PHASE 2", "OnEnable", LabTheme.Cyan,
              "every object subscribes", true);
        Phase(card, x0 + (colW + gap) * 2f, colW, "PHASE 3", "Start", LabTheme.Green,
              "now everyone exists", true);
        Phase(card, x0 + (colW + gap) * 3f, colW, "PHASE 4", "Update loop", LabTheme.InkDim,
              "and on, every frame", false);

        LabUI.Label(card, "key",
            "While Player's <b>Awake</b> is running, Manager's <b>Awake</b> has not happened yet. That single fact is " +
            "the whole answer to this question.",
            LabTheme.Body, LabTheme.InkMid).At(28, 282, W - 56, 44);
    }

    void Phase(Transform card, float x, float w, string kicker, string name, Color c, string note, bool listed)
    {
        float y = LabUI.CardTop;
        LabUI.Label(card, "k", kicker, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, y, w, 18);
        LabUI.Label(card, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x, y + 22, w, 28);

        var body = LabUI.Round(card, "b", LabTheme.Surface2, LabUI.ChipRadius).At(x, y + 58, w, 112);

        if (listed)
        {
            for (int i = 0; i < 3; i++)
            {
                LabUI.Box(body.transform, "d", Colours[i]).At(16, 18 + i * 30, 3, 18);
                LabUI.Label(body.transform, "t", Names[i], 16, LabTheme.Ink).At(28, 16 + i * 30, w - 44, 22);
            }
        }
        else
        {
            LabUI.Label(body.transform, "t", "Update\nLateUpdate\n...  every frame",
                        16, LabTheme.InkMid).At(16, 16, w - 32, 84);
        }

        LabUI.Label(card, "no", note, LabTheme.Small, LabTheme.InkDim).At(x, y + 178, w, 36);
    }

    // ---- The live run --------------------------------------------------------
    void BuildLive()
    {
        var card = LabUI.Card(Root, "Live", "Load them for real, and read back what Unity actually did", 0, 360, W, 420);
        _count = LabUI.CardNote(card, "");

        LabUI.Chip(card, "Load the three objects", 28, 108, 260, 40, LabTheme.Green, RunLoad).AsAction();
        LabUI.Label(card, "how",
            "Three GameObjects, one Q1Probe each, activated together. Every callback stamps a sequence number and " +
            "the frame it ran in - the table below is that log, unedited.",
            LabTheme.Small, LabTheme.InkDim).At(300, 108, W - 356, 44);

        LabUI.Hairline(card, 28, 170, W - 56);
        LabUI.Label(card, "h1", "#",        LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  184, 60,  18);
        LabUI.Label(card, "h2", "OBJECT",   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(96,  184, 220, 18);
        LabUI.Label(card, "h3", "CALLBACK", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(330, 184, 220, 18);
        LabUI.Label(card, "h4", "FRAME",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(560, 184, 160, 18);

        _rows = LabUI.NewRect(card, "Rows").At(28, 208, 760, 190);

        _verdict = LabUI.Label(card, "v", "Press the button.", LabTheme.Body, LabTheme.InkDim)
            .At(830, 184, W - 886, 200);
    }

    void RunLoad()
    {
        if (_batch != null) Object.Destroy(_batch);
        Q1Probe.Reset();

        _batch = new GameObject("Q1 Batch");
        _batch.SetActive(false);                       // so nothing fires until the whole set exists
        for (int i = 0; i < Names.Length; i++)
        {
            var go = new GameObject(Names[i]);
            go.transform.SetParent(_batch.transform, false);
            go.AddComponent<Q1Probe>().Who = Names[i];
        }
        _batch.SetActive(true);                        // Awake and OnEnable happen inside this call
        _dirty = true;
    }

    public override void Tick()
    {
        // Start lands a little after the activation, so keep redrawing until it settles.
        if (!_dirty) return;
        Draw();
        if (Q1Probe.Log.Count >= Names.Length * 3) _dirty = false;
    }

    void Draw()
    {
        BeginPool();
        int shown = Mathf.Min(Q1Probe.Log.Count, 9);
        for (int i = 0; i < shown; i++)
        {
            var e = Q1Probe.Log[i];
            Color c = PhaseColour(e.Phase);
            float y = i * 21f;

            var n = PoolText(_rows); n.text = e.Seq.ToString(); n.fontSize = 16;
            n.color = LabTheme.InkDim; n.alignment = TextAnchor.MiddleLeft; n.At(0, y, 60, 20);

            var o = PoolText(_rows); o.text = e.Who; o.fontSize = 16;
            o.color = LabTheme.Ink; o.alignment = TextAnchor.MiddleLeft; o.At(68, y, 220, 20);

            var p = PoolText(_rows); p.text = e.Phase; p.fontSize = 16;
            p.color = c; p.alignment = TextAnchor.MiddleLeft; p.At(302, y, 220, 20);

            var f = PoolText(_rows); f.text = "frame " + e.Frame; f.fontSize = 16;
            f.color = LabTheme.InkDim; f.alignment = TextAnchor.MiddleLeft; f.At(532, y, 200, 20);
        }
        EndPool();

        _count.text = Q1Probe.Log.Count + " calls recorded";
        _verdict.text = Summarise();
    }

    static Color PhaseColour(string phase)
    {
        if (phase == "Awake")    return LabTheme.Blue;
        if (phase == "OnEnable") return LabTheme.Cyan;
        return LabTheme.Green;
    }

    string Summarise()
    {
        var log = Q1Probe.Log;
        if (log.Count < Names.Length * 3) return "Waiting for Start...";

        bool grouped = true;
        for (int i = 0; i < 3; i++)
            if (log[i].Phase != "Awake" || log[i + 3].Phase != "OnEnable" || log[i + 6].Phase != "Start")
                grouped = false;

        string s = grouped
            ? LabTheme.Tag(LabTheme.Green) + "<b>Three clean blocks.</b></color>\n\n" +
              "All three Awakes, then all three OnEnables, then all three Starts. Not Player-Player-Player, " +
              "Enemy-Enemy-Enemy.\n\n"
            : LabTheme.Tag(LabTheme.Amber) + "<b>Read the order above.</b></color>\n\n";

        int awakeFrame = log[0].Frame, startFrame = log[log.Count - 1].Frame;
        s += "Awake ran in frame " + awakeFrame + " and Start in frame " + startFrame + ".\n\n" +
             (startFrame > awakeFrame
                ? "Start is a later frame entirely, which is exactly why it is safe: everything else finished long ago."
                : "Same frame, but strictly after every Awake - which is what makes it safe.");
        return s;
    }
}
