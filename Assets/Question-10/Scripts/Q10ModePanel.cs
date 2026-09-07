using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - Single wipes, Additive stacks.
///
/// The scene stack on the right is a model, not real scene loading. The counter
/// on the Bootstrap manager is real though: load Single and it stops, because
/// the object that was running it is gone.
/// </summary>
public class Q10ModePanel : LabPanel
{
    public override string TabName { get { return "Single or Additive"; } }

    class Loaded
    {
        public string Name;
        public string Holds;
        public Color Tint;
        public bool IsBootstrap;
    }

    readonly List<Loaded> _stack = new List<Loaded>();
    int _levelNo = 1;

    float _counter;
    bool  _managerAlive;
    Text  _counterText, _story;
    RectTransform _stackHost;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Stack", "What is loaded right now", 0, 0, W, 470);
        LabUI.CardNote(card, "a model of the scene stack - the counter underneath is real");

        LabUI.Chip(card, "LoadScene(Level, Single)", 28, LabUI.CardTop, 320, 46, LabTheme.Red,
                   () => Load(false), 16).AsAction();
        LabUI.Chip(card, "LoadScene(Level, Additive)", 364, LabUI.CardTop, 340, 46, LabTheme.Green,
                   () => Load(true), 16).AsAction();
        LabUI.Chip(card, "UnloadSceneAsync(oldest level)", 720, LabUI.CardTop, 350, 46, LabTheme.Amber,
                   Unload, 16).AsAction();
        LabUI.Chip(card, "Start over", 1086, LabUI.CardTop, 180, 46, LabTheme.Ink, Reset, 16).AsAction();

        _stackHost = LabUI.NewRect(card, "Host").At(28, 132, 900, 250);

        var box = LabUI.Round(card, "cnt", LabTheme.Surface2, 12).At(956, 132, 808, 250);
        LabUI.Label(box.transform, "k", "THE MANAGER IN THE BOOTSTRAP SCENE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 700, 20);
        LabUI.Label(box.transform, "s", "It counts up every frame. Watch what each button does to it.",
                    LabTheme.Small, LabTheme.InkDim).At(24, 44, 700, 24);
        _counterText = LabUI.Label(box.transform, "v", "", 52, LabTheme.Ink,
                                   TextAnchor.UpperLeft, FontStyle.Bold).At(24, 86, 500, 60);
        _story = LabUI.Label(box.transform, "st", "", LabTheme.Small, LabTheme.InkMid).At(24, 152, 760, 80);

        BuildDiagram();
        Reset();
    }

    void BuildDiagram()
    {
        var card = LabUI.Card(Root, "Why", "Why big projects load additively", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "<b>Single</b> destroys everything in the old scene and loads the new one on its own. Managers, audio, " +
            "the player - all gone. It also calls Resources.UnloadUnusedAssets for you.\n\n" +
            "<b>Additive</b> loads the new scene on top. Nothing is destroyed, and you decide what to unload and " +
            "when.\n\n" +
            "So the common shape for a real project is a small <b>Bootstrap</b> scene that stays loaded forever, " +
            "holding the managers and the audio, with levels coming and going additively on top of it. Do that and " +
            "you never need DontDestroyOnLoad at all - which is the whole of the next question.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "code",
            "<color=#97A6BE>// additive, and then make the level the active scene so\n" +
            "// new objects, lighting and the skybox come from it</color>\n" +
            "var op = SceneManager.LoadSceneAsync(\"Level_2\", LoadSceneMode.Additive);\n" +
            "yield return op;\n" +
            "SceneManager.SetActiveScene(SceneManager.GetSceneByName(\"Level_2\"));\n\n" +
            "<color=#97A6BE>// and later</color>\n" +
            "yield return SceneManager.UnloadSceneAsync(\"Level_1\");\n" +
            "yield return Resources.UnloadUnusedAssets();   <color=#97A6BE>// memory really drops here</color>",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void Reset()
    {
        _stack.Clear();
        _stack.Add(new Loaded { Name = "Bootstrap", Holds = "GameManager, AudioManager", Tint = LabTheme.Violet, IsBootstrap = true });
        _stack.Add(new Loaded { Name = "Level_1", Holds = "the level geometry and enemies", Tint = LabTheme.Blue });
        _levelNo = 1;
        _counter = 0f;
        _managerAlive = true;
        Redraw();
    }

    void Load(bool additive)
    {
        _levelNo++;
        var lvl = new Loaded { Name = "Level_" + _levelNo, Holds = "the level geometry and enemies", Tint = LabTheme.Blue };

        if (additive)
        {
            _stack.Add(lvl);
        }
        else
        {
            // Single throws away everything that was loaded, Bootstrap included.
            _stack.Clear();
            _stack.Add(lvl);
            _managerAlive = false;
            _counter = 0f;
        }
        Redraw();
    }

    void Unload()
    {
        for (int i = 0; i < _stack.Count; i++)
        {
            if (_stack[i].IsBootstrap) continue;
            _stack.RemoveAt(i);
            break;
        }
        Redraw();
    }

    public override void OnShow() { Reset(); }

    public override void Tick()
    {
        if (_managerAlive) _counter += Time.deltaTime;

        _counterText.text = _managerAlive
            ? _counter.ToString("0.00") + " s"
            : LabTheme.Tag(LabTheme.Red) + "stopped</color>";

        _story.text = _managerAlive
            ? (_stack.Count > 2
                ? LabTheme.Tag(LabTheme.Green) + "Still running.</color>  Additive did not touch the Bootstrap " +
                  "scene, so the manager never noticed the new level arriving."
                : "<color=#97A6BE>Try Additive first, then Single, and watch this number.</color>")
            : LabTheme.Tag(LabTheme.Red) + "Gone.</color>  Single destroyed every object in every loaded scene, " +
              "including the manager that was counting. This is exactly the moment people reach for " +
              "DontDestroyOnLoad - and exactly the moment a Bootstrap scene would have made it unnecessary.";
    }

    void Redraw()
    {
        BeginPool();

        for (int i = 0; i < _stack.Count && i < 5; i++)
        {
            var s = _stack[i];
            float y = i * 58f;

            var b = PoolBox(_stackHost);
            b.color = s.Tint.A(s.IsBootstrap ? 0.20f : 0.13f);
            b.sprite = LabTheme.RoundedRect(8);
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1f;
            b.At(0, y, 900, 50);

            var n = PoolText(_stackHost);
            n.text = s.Name + (s.IsBootstrap ? "   (never unloaded)" : "");
            n.fontSize = 18;
            n.fontStyle = FontStyle.Bold;
            n.color = s.Tint;
            n.alignment = TextAnchor.MiddleLeft;
            n.At(16, y, 420, 50);

            var h = PoolText(_stackHost);
            h.text = s.Holds;
            h.fontSize = 14;
            h.fontStyle = FontStyle.Normal;
            h.color = LabTheme.InkDim;
            h.alignment = TextAnchor.MiddleRight;
            h.At(440, y, 444, 50);
        }

        EndPool();
    }
}
