using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the duplicate manager.
///
/// The Awake guard is real: turn it off, walk Menu -> Game -> Menu, and a second
/// manager really does survive. The count comes from the live objects.
/// </summary>
public class Q11DuplicatePanel : LabPanel
{
    public override string TabName { get { return "The duplicate"; } }

    static readonly string[] Route = { "Menu", "Game", "Menu", "Game" };
    int _step;

    LabChip _naive, _guardedChip;
    Text _count, _story, _trail;
    Image _countBox;
    string _path = "";

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Dup", "Walk between two scenes and count the managers", 0, 0, W, 470);
        LabUI.CardNote(card, "the Awake guard below really runs");

        LabUI.Label(card, "m", "HOW AWAKE IS WRITTEN", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 400, 20);
        _naive       = LabUI.Chip(card, "No guard", 28, 94, 200, 44, LabTheme.Red,   () => SetGuard(false), 16);
        _guardedChip = LabUI.Chip(card, "With the guard", 244, 94, 240, 44, LabTheme.Green, () => SetGuard(true), 16);

        LabUI.Label(card, "n", "MOVE BETWEEN SCENES", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 158, 400, 20);
        LabUI.Chip(card, "Load the next scene", 28, 184, 300, 46, LabTheme.Blue, Next, 16).AsAction();
        LabUI.Chip(card, "Start over", 344, 184, 180, 46, LabTheme.Ink, Restart, 16).AsAction();

        _trail = LabUI.Label(card, "tr", "", 17, LabTheme.InkMid).At(28, 248, 500, 60);

        _code = LabUI.Label(card, "code", "", LabTheme.Small, LabTheme.Ink).At(28, 316, 500, 130);

        _countBox = LabUI.Round(card, "cb", LabTheme.Surface2, 12).At(560, LabUI.CardTop, W - 588, 180);
        LabUI.Label(_countBox.transform, "k", "AUDIOMANAGER INSTANCES ALIVE RIGHT NOW",
                    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28, 22, 700, 20);
        _count = LabUI.Label(_countBox.transform, "v", "", 64, LabTheme.Ink,
                             TextAnchor.UpperLeft, FontStyle.Bold).At(28, 50, 400, 74);
        LabUI.Label(_countBox.transform, "s", "There should only ever be one.",
                    LabTheme.Small, LabTheme.InkDim).At(28, 132, 700, 24);

        _story = LabUI.Label(card, "st", "", LabTheme.Body, LabTheme.InkMid).At(560, 272, W - 588, 174);

        BuildExplain();

        SetGuard(false);
    }

    Text _code;

    void BuildExplain()
    {
        var card = LabUI.Card(Root, "Why", "Why the second one appears at all", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "The manager sits in the Menu scene, and it calls DontDestroyOnLoad on itself so it survives into the " +
            "Game scene. Fine so far.\n\n" +
            "Then you go back to Menu. Unity loads the Menu scene, and the Menu scene <b>contains a manager</b> - " +
            "so it makes one. The one that survived is still there. Now there are two: two audio sources, two " +
            "score counters, two of every event handler.\n\n" +
            "The guard is four lines, and the <b>return</b> in the middle of it is the part people leave out. " +
            "Without it, Awake carries on and the duplicate overwrites Instance on its way to being destroyed.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "c",
            "void Awake()\n" +
            "{\n" +
            "    if (Instance != null && Instance != this)\n" +
            "    {\n" +
            "        Destroy(gameObject);   <color=#4ADE80>// I am the duplicate</color>\n" +
            "        return;                <color=#FB7185>// this line is not optional</color>\n" +
            "    }\n" +
            "\n" +
            "    Instance = this;\n" +
            "    DontDestroyOnLoad(gameObject);\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void SetGuard(bool on)
    {
        Q11Manager.Guarded = on;
        _naive.SetSelected(!on);
        _guardedChip.SetSelected(on);
        Restart();
    }

    void Restart()
    {
        Q11Manager.Clear();
        _step = 0;
        _path = "";
        Spawn();      // the Menu scene contains one, so entering Menu creates one
        _path = "Menu";
    }

    void Next()
    {
        _step++;
        string scene = Route[_step % Route.Length];
        _path += "   ->   " + scene;

        // Every scene in this walk happens to contain a manager of its own, which
        // is precisely the situation that produces the bug.
        Spawn();
    }

    void Spawn()
    {
        var go = new GameObject("AudioManager");
        go.transform.SetParent(Root, false);
        go.AddComponent<Q11Manager>();
    }

    public override void OnShow() { SetGuard(false); }

    public override void Tick()
    {
        int n = 0;
        for (int i = 0; i < Q11Manager.Alive.Count; i++)
            if (Q11Manager.Alive[i] != null) n++;

        _count.text = n.ToString();
        _count.color = n == 1 ? LabTheme.Green : LabTheme.Red;
        _countBox.color = n == 1 ? LabTheme.Green.A(0.12f) : LabTheme.Red.A(0.12f);

        _trail.text = "Scenes visited:\n" + _path;

        _code.text = Q11Manager.Guarded
            ? "void Awake()\n{\n    if (Instance != null && Instance != this)\n    {\n" +
              "        Destroy(gameObject);\n        return;\n    }\n    Instance = this;\n" +
              "    DontDestroyOnLoad(gameObject);\n}"
            : "void Awake()\n{\n    Instance = this;\n    DontDestroyOnLoad(gameObject);\n}\n\n" +
              "<color=#FB7185>// no check at all</color>";

        if (n == 1 && Q11Manager.Guarded)
            _story.text = LabTheme.Tag(LabTheme.Green) + "Still one.</color>  Every new manager checks whether one " +
                          "already exists and destroys itself. Keep pressing - the number will not move.";
        else if (n == 1)
            _story.text = "<color=#97A6BE>One so far. Now press \"Load the next scene\" a few times.</color>";
        else
            _story.text = LabTheme.Tag(LabTheme.Red) + n + " managers.</color>  The one that survived is still " +
                          "here, and each scene brought its own. Every sound plays " + n + " times, every score " +
                          "event fires " + n + " times. Switch the guard on and start over.";
    }
}
