using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the slow-motion trap, with the arithmetic run live and the fix
/// applied to the real Time settings.
/// </summary>
public class Q46SlowMoPanel : LabPanel
{
    public override string TabName { get { return "The slow-motion trap"; } }

    const float BaseFixed = 0.02f;

    bool _scaleFixed;
    LabChip _fixChip;
    Text _tsLabel, _stepsLabel, _rateLabel, _verdict;
    Image _stepBar;

    protected override void Build()
    {
        BuildTrap();
        BuildNote();
        Refresh();
    }

    void BuildTrap()
    {
        var card = LabUI.Card(Root, "T", "timeScale scales the clock. It does not scale the step.", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        _tsLabel = LabUI.Label(card, "tk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 640, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 640, 24, 0.05f, 1f, Mathf.Clamp(Time.timeScale, 0.05f, 1f),
                     LabTheme.Violet, v => { Time.timeScale = v; Apply(); });

        _fixChip = LabUI.Chip(card, "scale fixedDeltaTime too", 28, LabUI.CardTop + 66f, 300, 46, LabTheme.Green,
                              () => { _scaleFixed = !_scaleFixed; Apply(); }, 16);
        LabUI.Chip(card, "Back to normal", 344, LabUI.CardTop + 66f, 200, 46, LabTheme.InkDim,
                   () => { Time.timeScale = 1f; _scaleFixed = false; Apply(); }).AsAction();

        LabUI.Label(card, "sk", "PHYSICS STEPS PER REAL SECOND", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 132f, 640, 18);
        _stepsLabel = LabUI.Label(card, "s", "", 58, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 154f, 640, 72);
        LabUI.Box(card, "tr", LabTheme.Surface2).At(28, LabUI.CardTop + 234f, 640, 22);
        _stepBar = LabUI.Box(card, "sb", LabTheme.Amber).At(28, LabUI.CardTop + 234f, 10, 22);
        _rateLabel = LabUI.Label(card, "r", "", LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 264f, 640, 24);

        LabUI.Label(card, "code",
            "<color=#FB7185>// what most people write</color>\n" +
            "Time.timeScale = 0.2f;\n\n" +
            "<color=#4ADE80>// what it should be</color>\n" +
            "Time.timeScale      = 0.2f;\n" +
            "Time.fixedDeltaTime = 0.02f * Time.timeScale;\n\n" +
            "<color=#97A6BE>// and on the way back, reset both</color>\n" +
            "Time.timeScale      = 1f;\n" +
            "Time.fixedDeltaTime = 0.02f;",
            17, LabTheme.InkMid).At(720, LabUI.CardTop, 620, 250);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(1380, LabUI.CardTop, W - 1436, 300);
    }

    void BuildNote()
    {
        var card = LabUI.Card(Root, "N", "Why this one is worth knowing", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 172);
        LabUI.Box(a.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "What the player sees", 20, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        LabUI.Label(a.transform, "b",
            "Bullet time that judders. The camera is smooth, the animation is smooth, and anything driven by " +
            "physics moves in visible increments - because it genuinely is being updated five times a second " +
            "instead of fifty.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 110);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 172);
        LabUI.Box(b.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "And do not forget the reset", 20, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        LabUI.Label(b.transform, "b",
            "fixedDeltaTime is a global. Set it during slow motion and forget to put it back, and the whole game " +
            "runs its physics at the slow-motion rate afterwards - which is a bug that will be reported as \"the " +
            "game feels wrong after using the ability\".",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 110);

        LabUI.Label(card, "f",
            "Very few candidates mention scaling fixedDeltaTime, which is what makes it worth having ready. It is " +
            "one line, it is the difference between bullet time looking expensive and looking broken, and it comes " +
            "with a reset you have to remember.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Apply()
    {
        Time.fixedDeltaTime = _scaleFixed ? BaseFixed * Mathf.Max(0.01f, Time.timeScale) : BaseFixed;
        Refresh();
    }

    void Refresh()
    {
        if (_tsLabel == null) return;

        float ts = Time.timeScale;
        _fixChip.SetSelected(_scaleFixed);

        // Physics advances timeScale seconds of game time per real second, in
        // steps of fixedDeltaTime - so this is the real rate.
        float steps = ts / Mathf.Max(0.0001f, Time.fixedDeltaTime);

        _tsLabel.text = "Time.timeScale   " + ts.ToString("0.00") +
                        "      fixedDeltaTime   " + Time.fixedDeltaTime.ToString("0.0000");
        _stepsLabel.text = steps.ToString("0");
        _stepsLabel.color = steps < 20f ? LabTheme.Red : steps < 45f ? LabTheme.Amber : LabTheme.Green;
        _stepBar.color = _stepsLabel.color;
        _stepBar.At(28, LabUI.CardTop + 234f, Mathf.Max(10f, 640f * Mathf.Clamp01(steps / 60f)), 22);
        _rateLabel.text = "at normal speed this is 50 steps a second";

        _verdict.text = _scaleFixed
            ? LabTheme.Tag(LabTheme.Green) + "<b>Held at 50 steps a second.</b></color>\n\n" +
              "Shrinking fixedDeltaTime by the same factor as timeScale keeps the number of physics steps per real " +
              "second constant - so the simulation stays as smooth as it was, and only the game's clock is slowed.\n\n" +
              "The cost is honest and worth stating: at timeScale 0.2 you are running the same number of physics " +
              "steps per second as before, over five times as much real time, so slow motion now costs five times " +
              "the physics work for the same amount of game time."
            : LabTheme.Tag(steps < 45f ? LabTheme.Red : LabTheme.InkDim) +
              "<b>" + steps.ToString("0") + " steps a second.</b></color>\n\n" +
              "fixedDeltaTime is still 0.02, so each step still covers 20 ms of <b>game</b> time - and at timeScale " +
              ts.ToString("0.00") + " only " + ts.ToString("0.00") + " seconds of game time pass per real second.\n\n" +
              "So physics updates " + steps.ToString("0") + " times a second instead of 50, and everything driven by " +
              "it moves in visible jumps. Turn the switch on and watch the number go back to 50.";
    }
}
