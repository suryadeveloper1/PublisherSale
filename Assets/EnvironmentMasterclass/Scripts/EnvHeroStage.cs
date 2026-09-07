using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The stage at the end of the hall, where the ten steps happen live.
///
/// The gallery behind you is the reference: ten fixed exhibits you can compare
/// against each other. This is the demonstration: one ruin, and a level from 0 to
/// 10 that adds the steps back one at a time. It is the shot worth recording.
/// </summary>
public class EnvHeroStage : MonoBehaviour
{
    public EnvDiorama Ruin;
    public EnvLook Look;

    public int Level { get; private set; }

    // Serialized, because this stage is also saved to disk as a real scene and
    // has to come back knowing what it is made of.
    [SerializeField, HideInInspector] GameObject[] _ringLamps;
    [SerializeField, HideInInspector] Renderer[] _ringRenderers;
    [SerializeField, HideInInspector] GameObject[] _ringNumbers;
    [SerializeField, HideInInspector] Text _levelLabel;
    [SerializeField, HideInInspector] Text _stepLabel;
    [SerializeField, HideInInspector] Transform _numberHost;
    [SerializeField, HideInInspector] GameObject _currentNumber;
    [SerializeField, HideInInspector] GameObject _framing;   // composition guide, step 2 only

    static readonly Color RingOff = EnvTheme.Hex("2A3140");

    public static EnvHeroStage Build(Transform root)
    {
        var go = EnvBuild.Empty(root, "---HERO STAGE (live 0-10)---");
        go.transform.localPosition = new Vector3(0f, 0f, EnvGallery.HeroZ);
        var hero = go.AddComponent<EnvHeroStage>();
        hero.Compose();
        return hero;
    }

    void Compose()
    {
        var t = transform;
        var plinth = EnvTheme.Lit(EnvTheme.Plinth, 0.28f);
        var trim = EnvTheme.Lit(EnvTheme.HallTrim, 0.4f);

        // ---- the round stage --------------------------------------------------
        EnvBuild.Cyl(t, "Stage", new Vector3(0f, 0.22f, 0f), new Vector3(19f, 0.22f, 19f), plinth);
        EnvBuild.Cyl(t, "Stage Trim", new Vector3(0f, 0.44f, 0f), new Vector3(19.4f, 0.03f, 19.4f), trim);
        EnvBuild.Cyl(t, "Stage Step", new Vector3(0f, 0.08f, 0f), new Vector3(21.5f, 0.16f, 21.5f), trim);

        // steps up from the walkway
        EnvBuild.Box(t, "Approach", new Vector3(0f, 0.12f, -11.5f), new Vector3(5.2f, 0.24f, 4f), trim);

        // ---- the ruin, at twice the station size ------------------------------
        var ruinGo = EnvDiorama.Build(t, "Hero Ruin", 10, 1.85f, EnvTheme.Hex("FFB454"), 7717);
        ruinGo.transform.localPosition = new Vector3(0.4f, 0.44f, 1.6f);
        // Turned to face back down the hall, and then a little further, so the
        // approach gets a three-quarter view of the arch instead of a flat wall.
        ruinGo.transform.localEulerAngles = new Vector3(0f, 205f, 0f);
        Ruin = ruinGo.GetComponent<EnvDiorama>();

        // ---- the composition guide, which only belongs at step 2 ---------------
        _framing = EnvBuild.Empty(t, "Framing Guide");
        var guide = EnvTheme.Emissive(EnvTheme.Hex("5EEAD4"), 1.6f);
        float w = 9f, h = 5f, gy = 3.6f, gz = -6.5f;
        EnvBuild.Box(_framing.transform, "T", new Vector3(0f, gy + h * 0.5f, gz), new Vector3(w, 0.06f, 0.06f), guide);
        EnvBuild.Box(_framing.transform, "B", new Vector3(0f, gy - h * 0.5f, gz), new Vector3(w, 0.06f, 0.06f), guide);
        EnvBuild.Box(_framing.transform, "L", new Vector3(-w * 0.5f, gy, gz), new Vector3(0.06f, h, 0.06f), guide);
        EnvBuild.Box(_framing.transform, "R", new Vector3(w * 0.5f, gy, gz), new Vector3(0.06f, h, 0.06f), guide);
        for (int i = 1; i <= 2; i++)
        {
            EnvBuild.Box(_framing.transform, "Third V",
                new Vector3(-w * 0.5f + w * i / 3f, gy, gz), new Vector3(0.03f, h, 0.03f), guide);
            EnvBuild.Box(_framing.transform, "Third H",
                new Vector3(0f, gy - h * 0.5f + h * i / 3f, gz), new Vector3(w, 0.03f, 0.03f), guide);
        }

        // ---- the level ring ----------------------------------------------------
        // Ten lamps around the stage. They fill up as the level climbs, so the
        // viewer can see how far through the pipeline the scene is.
        _ringLamps = new GameObject[10];
        _ringRenderers = new Renderer[10];
        _ringNumbers = new GameObject[10];
        for (int i = 0; i < 10; i++)
        {
            // A straight row across the front of the stage - a progress bar you can
            // read at a glance, rather than a ring that turns into scenery.
            var pos = new Vector3(Mathf.Lerp(-6.3f, 6.3f, i / 9f), 0.5f, -7.4f);

            var post = EnvBuild.Box(t, "Step Post " + (i + 1), pos + new Vector3(0f, 0.1f, 0f),
                                    new Vector3(1.35f, 0.5f, 0.7f), plinth);
            var lamp = EnvBuild.Box(t, "Step Lamp " + (i + 1), pos + new Vector3(0f, 0.38f, -0.02f),
                                    new Vector3(1.2f, 0.08f, 0.62f), EnvTheme.Emissive(RingOff, 1f));
            EnvBuild.NoShadow(post);
            EnvBuild.NoShadow(lamp);

            // The walk arrives from -Z, so the numerals read facing +Z.
            var num = EnvBuild.Number(t, i + 1, pos + new Vector3(0f, 0.86f, 0f), 0.5f, 0.085f,
                                      EnvTheme.Emissive(RingOff, 1f));

            _ringLamps[i] = lamp;
            _ringNumbers[i] = num;
            _ringRenderers[i] = lamp.GetComponent<Renderer>();
        }

        // ---- the big level numeral and its captions -----------------------------
        _numberHost = EnvBuild.Empty(t, "Level Number").transform;
        _numberHost.localPosition = new Vector3(-8.6f, 4.6f, 6.0f);

        _levelLabel = EnvBuild.WorldLabel(t, "Level Label", "",
            new Vector3(0f, 8.4f, 4.6f), Vector3.zero, 16f, 1.2f, 52,
            EnvTheme.Hex("FFFFFF"), TextAnchor.UpperCenter, FontStyle.Bold);
        _stepLabel = EnvBuild.WorldLabel(t, "Step Label", "",
            new Vector3(0f, 7.2f, 4.6f), Vector3.zero, 17f, 1.6f, 34,
            EnvTheme.Hex("C9D6E8"), TextAnchor.UpperCenter);

        EnvBuild.WorldLabel(t, "Stage Title",
            "<b>THE SAME SCENE, TEN TIMES</b>",
            new Vector3(0f, 9.5f, 4.6f), Vector3.zero, 14f, 0.8f, 36,
            EnvTheme.Hex("FFB454"), TextAnchor.UpperCenter);
        // Kept close to the stage rather than the camera: at the viewing position
        // this used to be four metres from the lens and swamped the frame.
        EnvBuild.WorldLabel(t, "Stage Hint",
            "[  and  ]  step the pipeline        R  resets to 0        T  jumps to 10",
            new Vector3(0f, 0.55f, -3.1f), new Vector3(62f, 0f, 0f), 11f, 0.6f, 26,
            EnvTheme.Hex("8B9BB2"), TextAnchor.UpperCenter);

        // ---- stage lighting ------------------------------------------------------
        // These stay on at every level: they light the stage furniture, not the ruin.
        // The window at the end of the hall sits directly behind the ruin, so without
        // a front wash the whole demo would be a silhouette.
        EnvBuild.Spot(t, "Stage Wash", new Vector3(0f, 12f, -11f),
            new Vector3(46f, 0f, 0f), EnvTheme.Kelvin(5200f), 430f, 38f, 74f);
        EnvBuild.Point(t, "Stage Fill", new Vector3(-6f, 4.5f, -5f),
            EnvTheme.Kelvin(7000f), 90f, 22f);
    }

    // ==========================================================================
    public void SetLevel(int level)
    {
        Level = Mathf.Clamp(level, 0, 10);

        // Level 0 and level 1 are the same scene: a blockout is what you have
        // before you have done anything, and after you have done step one.
        if (Ruin != null) Ruin.SetStage(Mathf.Max(1, Level));
        if (Look != null) Look.Apply(Level);
        if (_framing != null) _framing.SetActive(Level == 2);

        for (int i = 0; _ringRenderers != null && i < _ringRenderers.Length; i++)
        {
            bool on = i < Level;
            var lit = on ? EnvTheme.Emissive(EnvTheme.Accent(i + 1), 2.6f)
                         : EnvTheme.Emissive(RingOff, 0.6f);

            if (_ringRenderers[i] != null) _ringRenderers[i].sharedMaterial = lit;

            // The numeral above each lamp lights with it, so the row reads as a
            // count of completed steps rather than a row of lamps.
            if (_ringNumbers == null || i >= _ringNumbers.Length || _ringNumbers[i] == null) continue;
            var glyph = on ? EnvTheme.Emissive(EnvTheme.Accent(i + 1), 2.2f)
                           : EnvTheme.Emissive(EnvTheme.Hex("3A4356"), 0.8f);
            foreach (var mr in _ringNumbers[i].GetComponentsInChildren<Renderer>(true))
                mr.sharedMaterial = glyph;
        }

        // the big numeral
        if (_currentNumber != null)
        {
            if (Application.isPlaying) Destroy(_currentNumber); else DestroyImmediate(_currentNumber);
        }
        var accent = Level == 0 ? EnvTheme.Hex("59617A") : EnvTheme.Accent(Level);
        if (_numberHost != null)
            _currentNumber = EnvBuild.Number(_numberHost, Level, Vector3.zero, 2.6f, 0.4f,
                                             EnvTheme.Emissive(accent, 2.6f));

        if (_levelLabel != null)
            _levelLabel.text = Level == 0
                ? "STEP 0  -  nothing done yet"
                : "STEP " + Level + "  -  " + EnvContent.Steps[Level - 1].Name;

        if (_stepLabel != null)
            _stepLabel.text = Level == 0
                ? "Grey boxes under flat light. This is where every scene starts."
                : EnvContent.Steps[Level - 1].Headline;
    }

    public void Step(int delta) { SetLevel(Level + delta); }
}
