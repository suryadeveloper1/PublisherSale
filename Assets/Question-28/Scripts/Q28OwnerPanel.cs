using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - who moves the character, and the slide you get when the two
/// answers disagree. The mismatch is animated, not described.
/// </summary>
public class Q28OwnerPanel : LabPanel
{
    public override string TabName { get { return "Who moves the character"; } }

    const float TrackW = 700f;

    float _animSpeed = 2f;      // metres per second the clip was authored for
    float _codeSpeed = 4f;      // metres per second the script moves at
    float _bodyX, _footX;

    Image _body, _foot;
    Text  _animLabel, _codeLabel, _slide, _verdict;

    protected override void Build()
    {
        BuildChoice();
        BuildSlide();
        Refresh();
    }

    void BuildChoice()
    {
        var card = LabUI.Card(Root, "C", "One question, and it has to have exactly one answer", 0, 0, W, 336);

        float cw = (W - 56f - 24f) / 2f;

        Side(card, 28, cw, LabTheme.Green, "Root Motion ON",
             "Apply Root Motion is ticked. The clip moves the object.",
             new[] {
                 "The character travels exactly as far as the animation says it does.",
                 "No foot sliding, ever - the feet and the ground agree by construction.",
                 "Good for melee combat, dodge rolls, cutscenes, anything where the animation is the truth.",
                 "The cost: speed belongs to the animator, not to your code. A double-speed power-up is not a number you can change." });

        Side(card, 28 + cw + 24f, cw, LabTheme.Blue, "Root Motion OFF  (in place)",
             "The clip runs on the spot. Your script sets the position.",
             new[] {
                 "Full control of speed - a power-up is one multiplier.",
                 "Easy to reconcile with physics, with a CharacterController, and with networking.",
                 "Good for platformers, shooters, mobile games.",
                 "The cost: foot sliding, whenever your speed and the animation's speed disagree." });
    }

    void Side(Transform card, float x, float cw, Color c, string head, string sub, string[] points)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 232);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "h", head, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "s", sub, LabTheme.Small, LabTheme.Ink).At(24, 54, cw - 48, 24);
        for (int i = 0; i < points.Length; i++)
        {
            float y = 86f + i * 36f;
            LabUI.Box(box.transform, "d", c).At(24, y + 5, 3, 16);
            LabUI.Label(box.transform, "p", points[i], LabTheme.Caption, LabTheme.InkMid).At(38, y, cw - 66, 34);
        }
    }

    // ---- The slide, animated ------------------------------------------------
    void BuildSlide()
    {
        var card = LabUI.Card(Root, "S", "Foot sliding is one subtraction", 0, 360, W, 420);
        LabUI.CardNote(card, "root motion off, and the two speeds disagreeing");

        _animLabel = LabUI.Label(card, "ak", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, TrackW, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, TrackW, 22, 0.5f, 8f, _animSpeed, LabTheme.Violet,
                     v => { _animSpeed = v; Refresh(); });

        _codeLabel = LabUI.Label(card, "ck", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 62f, TrackW, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 86f, TrackW, 22, 0.5f, 8f, _codeSpeed, LabTheme.Blue,
                     v => { _codeSpeed = v; Refresh(); });

        // Two runners on one track: the body, and where the feet think they are.
        LabUI.Label(card, "t1", "WHERE THE SCRIPT PUTS THE BODY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 132f, TrackW, 18);
        LabUI.Box(card, "tr1", LabTheme.Surface2).At(28, LabUI.CardTop + 156f, TrackW, 26);
        _body = LabUI.Box(card, "b", LabTheme.Blue).At(28, LabUI.CardTop + 156f, 26, 26);

        LabUI.Label(card, "t2", "WHERE THE FEET WOULD HAVE CARRIED IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 196f, TrackW, 18);
        LabUI.Box(card, "tr2", LabTheme.Surface2).At(28, LabUI.CardTop + 220f, TrackW, 26);
        _foot = LabUI.Box(card, "f", LabTheme.Violet).At(28, LabUI.CardTop + 220f, 26, 26);

        LabUI.Label(card, "sk", "SLIDE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(792, LabUI.CardTop + 132f, 300, 18);
        _slide = LabUI.Label(card, "s", "", 54, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(792, LabUI.CardTop + 154f, 320, 68);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(792, LabUI.CardTop, W - 848, 124);

        LabUI.Label(card, "fix",
            "<b>Two fixes, and only two</b>\n\n" +
            "Match the code's speed to the clip's - which means asking the animator what the clip was authored for, " +
            "and treating that number as a constraint.\n\n" +
            "Or feed the blend tree's Speed parameter the real velocity, so the clip plays faster as the character " +
            "moves faster and the feet keep up on their own. This is the one that scales.",
            LabTheme.Body, LabTheme.InkMid).At(792, LabUI.CardTop + 232f, W - 848, 160);
    }

    public override void Tick()
    {
        float dt = Time.deltaTime;
        _bodyX += _codeSpeed * dt * 26f;
        _footX += _animSpeed * dt * 26f;

        float span = TrackW - 26f;
        if (_bodyX > span || _footX > span) { _bodyX = 0f; _footX = 0f; }

        _body.At(28 + _bodyX, LabUI.CardTop + 156f, 26, 26);
        _foot.At(28 + _footX, LabUI.CardTop + 220f, 26, 26);
    }

    void Refresh()
    {
        _animLabel.text = "THE CLIP WAS AUTHORED FOR   " + _animSpeed.ToString("0.0") + " m/s";
        _codeLabel.text = "YOUR SCRIPT MOVES AT   " + _codeSpeed.ToString("0.0") + " m/s";

        float ratio = _codeSpeed / Mathf.Max(0.01f, _animSpeed);
        float slidePct = Mathf.Abs(ratio - 1f) * 100f;

        _slide.text = slidePct.ToString("0") + "%";
        _slide.color = slidePct < 8f ? LabTheme.Green : slidePct < 40f ? LabTheme.Amber : LabTheme.Red;

        _verdict.text = slidePct < 8f
            ? LabTheme.Tag(LabTheme.Green) + "<b>The feet and the ground agree.</b></color>  The two markers below " +
              "travel together, and the character looks like it is walking rather than being dragged."
            : ratio > 1f
            ? LabTheme.Tag(LabTheme.Red) + "<b>The body is outrunning its own feet.</b></color>  The script moves " +
              ratio.ToString("0.0") + " times faster than the clip was built for, so each footstep covers " +
              ratio.ToString("0.0") + " times the ground it was drawn to cover. That is skating."
            : LabTheme.Tag(LabTheme.Amber) + "<b>The feet are outrunning the body.</b></color>  The clip is drawn " +
              "for a faster walk than the script is doing, so the character shuffles - the same fault, mirrored.";
    }
}
