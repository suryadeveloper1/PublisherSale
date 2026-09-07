using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The screen overlay. Built with the same LabKit primitives the question scenes
/// use, so it needs no imported font and no TextMeshPro assets.
///
/// It answers three questions at every stop: what am I looking at, what do I
/// actually do, and why does it happen here rather than later.
/// </summary>
public class EnvHud : MonoBehaviour
{
    public EnvRig Rig;
    public EnvHeroStage Hero;

    const float MX = 56f;
    const float CardW = 580f;

    RectTransform _root;
    Text _stepNumber, _stepName, _headline, _doList, _settingsList, _why, _chapters;
    Image _accentBar;
    RectTransform _sideCard;
    Text _sideTitle, _sideBody;
    Text _heroLine;
    readonly List<LabChip> _chips = new List<LabChip>();
    bool _visible = true;

    public static EnvHud Build(Transform parent, EnvRig rig, EnvHeroStage hero)
    {
        var go = EnvBuild.Empty(parent, "---HUD---");
        var hud = go.AddComponent<EnvHud>();
        hud.Rig = rig;
        hud.Hero = hero;
        hud.Compose();
        return hud;
    }

    void Compose()
    {
        // ---- canvas ---------------------------------------------------------
        var cgo = new GameObject("Canvas", typeof(RectTransform));
        cgo.transform.SetParent(transform, false);

        var canvas = cgo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = cgo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        cgo.AddComponent<GraphicRaycaster>();

        _root = LabUI.NewRect(cgo.transform, "Root");
        _root.anchorMin = _root.anchorMax = new Vector2(0.5f, 0.5f);
        _root.pivot = new Vector2(0f, 1f);
        _root.sizeDelta = new Vector2(1920f, 1080f);
        _root.anchoredPosition = new Vector2(-960f, 540f);

        LabUI.EnsureEventSystem(transform);

        // ---- masthead --------------------------------------------------------
        LabUI.Label(_root, "Title", EnvContent.Title, 32, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(MX, 34, 900, 44);
        LabUI.Label(_root, "Sub", EnvContent.Subtitle, LabTheme.Small, LabTheme.InkDim)
             .At(MX, 74, 900, 24);

        BuildStepCard();
        BuildSideCard();
        BuildControlBar();
    }

    // ==========================================================================
    void BuildStepCard()
    {
        var card = LabUI.Round(_root, "Step Card", LabTheme.Surface.A(0.93f), LabUI.CardRadius)
                        .At(MX, 118, CardW, 800);
        var c = card.transform;

        _accentBar = LabUI.Box(c, "Accent", LabTheme.Amber).At(0f, 0f, 6f, 800f);

        _stepNumber = LabUI.Label(c, "Number", "0", 64, LabTheme.Amber,
                                  TextAnchor.UpperLeft, FontStyle.Bold).At(30, 22, 120, 72);
        _stepName = LabUI.Label(c, "Name", "SETUP", 30, LabTheme.Ink,
                                TextAnchor.LowerLeft, FontStyle.Bold).At(112, 30, 420, 40);
        _chapters = LabUI.Label(c, "Chapters", "", LabTheme.Caption, LabTheme.InkDim,
                                TextAnchor.UpperLeft).At(114, 74, 420, 20);

        LabUI.Hairline(c, 30, 108, CardW - 60);

        _headline = LabUI.Label(c, "Headline", "", 19, LabTheme.Ink, TextAnchor.UpperLeft)
                         .At(30, 124, CardW - 60, 60);

        LabUI.Label(c, "DoTitle", "WHAT YOU DO", LabTheme.Caption, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(30, 200, 300, 20);
        _doList = LabUI.Label(c, "Do", "", LabTheme.Small, LabTheme.InkMid, TextAnchor.UpperLeft)
                       .At(30, 226, CardW - 60, 150);

        LabUI.Label(c, "SetTitle", "SETTINGS", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(30, 400, 300, 20);
        _settingsList = LabUI.Label(c, "Settings", "", LabTheme.Small, LabTheme.Cyan,
                                    TextAnchor.UpperLeft).At(30, 426, CardW - 60, 130);

        LabUI.Label(c, "WhyTitle", "WHY HERE, AND NOT LATER", LabTheme.Caption, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(30, 578, 400, 20);
        _why = LabUI.Label(c, "Why", "", LabTheme.Small, LabTheme.InkDim, TextAnchor.UpperLeft)
                    .At(30, 604, CardW - 60, 170);
    }

    void BuildSideCard()
    {
        var card = LabUI.Round(_root, "Side Card", LabTheme.Surface.A(0.93f), LabUI.CardRadius)
                        .At(1920f - MX - CardW, 118, CardW, 330);
        _sideCard = (RectTransform)card.transform;

        _sideTitle = LabUI.Label(_sideCard, "Side Title", "", LabTheme.Caption, LabTheme.Amber,
                                 TextAnchor.UpperLeft, FontStyle.Bold).At(30, 26, CardW - 60, 20);
        _sideBody = LabUI.Label(_sideCard, "Side Body", "", LabTheme.Small, LabTheme.InkMid,
                                TextAnchor.UpperLeft).At(30, 56, CardW - 60, 250);
    }

    void BuildControlBar()
    {
        var bar = LabUI.Round(_root, "Bar", LabTheme.Surface.A(0.93f), LabUI.CardRadius)
                       .At(MX, 962, 1920f - MX * 2f, 82);
        var b = bar.transform;

        // one chip per stop, so the whole walk is clickable as well as typeable
        float x = 20f;
        for (int i = 0; i < Rig.Stops.Count; i++)
        {
            int idx = i;
            var stop = Rig.Stops[i];
            string label = stop.Step == 0 ? "0 SETUP"
                         : stop.Step == 11 ? "LIVE DEMO"
                         : stop.Step + "  " + stop.Name;
            float w = stop.Step == 0 ? 96f : stop.Step == 11 ? 128f : 30f + label.Length * 9.6f;

            var chip = LabUI.Chip(b, label, x, 14f, w, 34f,
                                  EnvAccentFor(stop), () => Rig.GoTo(idx), 14);
            _chips.Add(chip);
            x += w + 8f;
        }

        LabUI.Label(b, "Keys",
            "<b>1-9, 0</b> station   <b>Tab</b> setup   <b>Enter</b> live demo   "
            + "<b>[  ]</b> step the demo   <b>R</b> reset   <b>T</b> finish   "
            + "<b>WASD + right-drag</b> fly   <b>H</b> hide this",
            LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft).At(20, 56, 1600, 20);

        _heroLine = LabUI.Label(b, "Hero", "", LabTheme.Caption, LabTheme.Amber,
                                TextAnchor.UpperRight, FontStyle.Bold).At(20, 56, 1760, 20);
    }

    static Color EnvAccentFor(EnvStop stop)
    {
        if (stop.Step == 0) return LabTheme.Amber;
        if (stop.Step == 11) return LabTheme.Violet;
        return EnvTheme.Accent(stop.Step);
    }

    // ==========================================================================
    public void ShowStop(EnvStop stop)
    {
        for (int i = 0; i < _chips.Count; i++)
            _chips[i].SetSelected(i == Rig.Index);

        if (stop.Step >= 1 && stop.Step <= EnvContent.Steps.Length)
        {
            var s = EnvContent.Steps[stop.Step - 1];
            _accentBar.color = s.Accent;
            _stepNumber.color = s.Accent;
            _stepNumber.text = s.Index.ToString();
            _stepName.text = s.Name;
            _chapters.text = s.Chapters;
            _headline.text = s.Headline;
            _doList.text = Bullets(s.Do);
            _settingsList.text = Bullets(s.Settings);
            _why.text = s.Why;
            ShowSideForStep(s);
        }
        else if (stop.Step == 0)
        {
            _accentBar.color = LabTheme.Amber;
            _stepNumber.color = LabTheme.Amber;
            _stepNumber.text = "0";
            _stepName.text = "SETUP";
            _chapters.text = "Chapters 2, 3, 20";
            _headline.text = "Five settings that have to be right before step one, "
                           + "because everything after them assumes they are.";
            _doList.text = Bullets(new[]
            {
                "Project Settings > Player > Colour Space = Linear",
                "URP Asset > Quality > HDR",
                "URP Asset > Rendering > Depth Texture",
                "Camera > Post Processing",
                "URP Asset > Rendering Path = Forward+",
            });
            _settingsList.text = "<b>Read the gate.</b>\nGreen means set, red means not, "
                               + "amber means it could not be read from a script.";
            _why.text = "Without Linear the light maths is wrong. Without HDR there is no "
                      + "Bloom. Without Depth Texture there is no fog, no depth of field and "
                      + "no SSAO. Without Post Processing on the camera, nothing in your "
                      + "Volume happens at all - and that last one is the single most common "
                      + "reason people think URP is broken.";
            ShowHealthSide();
        }
        else
        {
            _accentBar.color = LabTheme.Violet;
            _stepNumber.color = LabTheme.Violet;
            _stepNumber.text = "*";
            _stepName.text = "LIVE DEMO";
            _chapters.text = "Chapter 39";
            _headline.text = "One ruin, and the ten steps added back one at a time.";
            _doList.text = Bullets(new[]
            {
                "Press [ and ] to move the pipeline level",
                "R takes it back to nothing, T finishes it",
                "Watch the ring: one lamp per completed step",
                "Compare against the ten fixed stations behind you",
            });
            _settingsList.text = "<b>Stop at level 8.</b>\nThat is where the handbook says "
                               + "to check your work. If it does not look right there, no "
                               + "amount of grading will save it.";
            _why.text = "This is the argument the whole gallery is making: the geometry never "
                      + "changes. Not once. Every difference between level 0 and level 10 is "
                      + "lighting, material, atmosphere and grading - which is why those are "
                      + "worth learning before you buy another model pack.";
            ShowSideDemo();
        }
    }

    void ShowSideForStep(EnvStep s)
    {
        _sideCard.gameObject.SetActive(true);
        _sideTitle.text = "ON THE PLINTH";
        _sideTitle.color = s.Accent;
        _sideBody.text =
            "<b>The ruin</b> is the same model at every station. Here it is showing the "
            + "scene as it stands after step " + s.Index + ".\n\n"
            + "<b>The exhibit</b> beside it isolates this step's idea:\n"
            + EnvStationProps.Caption(s.Index) + "\n\n"
            + "<b>Compare</b> with station " + Mathf.Max(1, s.Index - 1)
            + " to see what this one step alone did.";
    }

    void ShowSideDemo()
    {
        _sideCard.gameObject.SetActive(true);
        _sideTitle.text = "WHAT THE LEVEL CHANGES";
        _sideTitle.color = LabTheme.Violet;
        _sideBody.text =
            "<b>3</b>  a key light appears, and with it, shape\n"
            + "<b>4</b>  ambient turns cool - warm key, cool fill\n"
            + "<b>5</b>  tonemapping switches from None to ACES\n"
            + "<b>6</b>  greybox materials swap for finished ones\n"
            + "<b>7</b>  a warm bounce light stands in for baked GI\n"
            + "<b>8</b>  fog, fog cards and dust motes\n"
            + "<b>9</b>  grass, stains and rubble\n"
            + "<b>10</b> bloom, grading, vignette, grain\n\n"
            + "Everything else - the geometry, the camera, the scale - is identical at "
            + "every level.";
    }

    void ShowHealthSide()
    {
        _sideCard.gameObject.SetActive(true);
        _sideTitle.text = "THIS PROJECT, RIGHT NOW";
        _sideTitle.color = LabTheme.Amber;

        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < EnvContent.SetupChecks.Length; i++)
        {
            bool? v = EnvHealth.Check(i);
            Color c = !v.HasValue ? LabTheme.Amber : (v.Value ? LabTheme.Green : LabTheme.Red);
            string mark = !v.HasValue ? "?" : (v.Value ? "OK" : "X");
            sb.Append(LabTheme.Tag(c)).Append("[").Append(mark).Append("]</color>  ");
            sb.Append(EnvContent.SetupChecks[i].Replace("\n", " > "));
            sb.Append("   ").Append(LabTheme.Tag(LabTheme.InkDim))
              .Append(EnvHealth.Detail(i)).Append("</color>\n");
        }
        sb.Append("\nNothing in this scene writes to your settings. If a line is red, "
                + "that is yours to change.");
        _sideBody.text = sb.ToString();
    }

    static string Bullets(string[] lines)
    {
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < lines.Length; i++)
        {
            sb.Append(LabTheme.Tag(LabTheme.InkDim)).Append("-  </color>");
            sb.Append(lines[i]);
            if (i < lines.Length - 1) sb.Append('\n');
        }
        return sb.ToString();
    }

    // ==========================================================================
    public void ToggleVisible()
    {
        _visible = !_visible;
        _root.gameObject.SetActive(_visible);
    }

    void Update()
    {
        if (_heroLine != null && Hero != null)
            _heroLine.text = "LIVE DEMO LEVEL  " + Hero.Level + " / 10";
    }
}
