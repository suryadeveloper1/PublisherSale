using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the coin, the channel and four real listeners. Add a fifth
/// without touching the coin.
/// </summary>
public class Q43WirePanel : LabPanel
{
    public override string TabName { get { return "Add a listener, live"; } }

    static readonly string[][] Systems =
    {
        new[] { "Score",        "score += value" },
        new[] { "UI",           "coin counter flashes" },
        new[] { "Audio",        "plays the pickup sound" },
        new[] { "Achievements", "checks \"collect 100 coins\"" },
        new[] { "Particles",    "spawns a sparkle" },
        new[] { "Analytics",    "logs the pickup event" },
    };

    GameObject _host;
    Q43Channel _channel;
    readonly List<Q43Listener> _listeners = new List<Q43Listener>();

    Transform _rows;
    Text _raised, _coupling, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildCoupling();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "One coin, one line of code, however many systems care", 0, 0, W, 500);
        _raised = LabUI.CardNote(card, "");

        LabUI.Chip(card, "Collect a coin", 28, LabUI.CardTop, 220, 46, LabTheme.Amber, Collect).AsAction();
        LabUI.Chip(card, "Add another listener", 264, LabUI.CardTop, 250, 46, LabTheme.Green, AddListener).AsAction();
        LabUI.Chip(card, "Start over", 530, LabUI.CardTop, 160, 46, LabTheme.InkDim, Rebuild).AsAction();

        LabUI.Label(card, "code",
            "<color=#FFB454>// the entire coin script</color>\n" +
            "[SerializeField] CoinCollectedChannel coinCollected;\n" +
            "void OnTriggerEnter(Collider c) => coinCollected.Raise(value);",
            17, LabTheme.InkMid).At(720, LabUI.CardTop + 4f, 700, 90);

        LabUI.Hairline(card, 28, LabUI.CardTop + 62f, 660);
        LabUI.Label(card, "h1", "SYSTEM",   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop + 74f, 240, 18);
        LabUI.Label(card, "h2", "REACTION", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(288, LabUI.CardTop + 74f, 300, 18);
        LabUI.Label(card, "h3", "HEARD",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(600, LabUI.CardTop + 74f, 100, 18);

        _rows = LabUI.NewRect(card, "Rows").At(28, LabUI.CardTop + 100f, 700, 250);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(760, LabUI.CardTop + 110f, W - 816, 300);
    }

    void BuildCoupling()
    {
        var card = LabUI.Card(Root, "C", "The reason this matters is not the wiring. It is what happens next.", 0, 524, W, 256);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 156);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "The coin calls four managers", 20, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        LabUI.Label(a.transform, "b",
            "It works. And now the coin script depends on four systems, cannot be tested alone, cannot be reused in " +
            "another project, and adding a fifth reaction means editing it again.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 96);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 156);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "The coin says a coin was collected", 20, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        LabUI.Label(b.transform, "b",
            "It knows nothing else. Adding particles tomorrow is a new listener and not one character of change to " +
            "the coin - which is what open for extension, closed for modification means in practice.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 96);

        _coupling = LabUI.Label(card, "cp", "", LabTheme.Body, LabTheme.InkMid).At(28, 210, W - 56, 40);
    }

    public override void OnShow()
    {
        if (_channel == null) Rebuild();
    }

    void Rebuild()
    {
        if (_host != null) Object.Destroy(_host);
        _listeners.Clear();

        _host = new GameObject("Q43 Systems");
        _host.transform.position = new Vector3(0f, 0f, 400f);

        _channel = ScriptableObject.CreateInstance<Q43Channel>();
        _channel.name = "CoinCollected";

        for (int i = 0; i < 4; i++) AddListener();
        Draw();
    }

    void AddListener()
    {
        if (_channel == null || _listeners.Count >= Systems.Length) return;
        int i = _listeners.Count;
        var go = new GameObject(Systems[i][0]);
        go.transform.SetParent(_host.transform, false);
        var l = go.AddComponent<Q43Listener>();
        l.Listen(_channel, Systems[i][0], Systems[i][1]);
        _listeners.Add(l);
        Draw();
    }

    void Collect()
    {
        if (_channel == null) return;
        _channel.Raise(10);
        Draw();
    }

    void Draw()
    {
        if (_channel == null || _rows == null) return;

        BeginPool();
        for (int i = 0; i < _listeners.Count; i++)
        {
            var l = _listeners[i];
            float y = i * 40f;

            var n = PoolText(_rows); n.text = l.Label; n.fontSize = 18;
            n.color = LabTheme.Ink; n.alignment = TextAnchor.MiddleLeft; n.fontStyle = FontStyle.Bold;
            n.At(0, y, 250, 32);

            var r = PoolText(_rows); r.text = l.Reaction; r.fontSize = 16;
            r.color = LabTheme.InkMid; r.alignment = TextAnchor.MiddleLeft; r.fontStyle = FontStyle.Normal;
            r.At(260, y, 300, 32);

            var h = PoolText(_rows); h.text = l.Heard.ToString(); h.fontSize = 20;
            h.color = l.Heard > 0 ? LabTheme.Green : LabTheme.InkDim;
            h.alignment = TextAnchor.MiddleLeft; h.fontStyle = FontStyle.Bold;
            h.At(572, y, 120, 32);
        }
        EndPool();

        _raised.text = _channel.RaiseCount + " coin" + (_channel.RaiseCount == 1 ? "" : "s") + " collected  -  " +
                       _channel.Listeners + " listener" + (_channel.Listeners == 1 ? "" : "s");

        _verdict.text =
            "<b>The coin has been edited zero times.</b>\n\n" +
            "There are now " + _listeners.Count + " systems reacting to a coin pickup, and the coin script still " +
            "contains one line and mentions none of them.\n\n" +
            "Press <b>Add another listener</b> again. The new system starts hearing coins immediately, and nothing " +
            "that already worked was opened, recompiled or re-tested.\n\n" +
            "That is the whole argument, and it is worth demonstrating rather than describing - because the " +
            "alternative also works, right up until the day somebody asks for a sixth reaction.";

        int direct = _listeners.Count;
        _coupling.text =
            "Direct calls would give the coin <b>" + direct + " dependencies</b> and each new reaction would add " +
            "another. Through the channel it has <b>1</b>, whatever happens next.";
    }
}
