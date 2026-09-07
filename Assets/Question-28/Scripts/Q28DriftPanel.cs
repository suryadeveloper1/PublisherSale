using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - what happens when both owners move the character at once, shown
/// as a real sum, and the middle road through OnAnimatorMove.
/// </summary>
public class Q28DriftPanel : LabPanel
{
    public override string TabName { get { return "The drift bug"; } }

    bool _rootOn = true, _scriptOn = true;
    LabChip _rootChip, _scriptChip;
    Image _rootBar, _scriptBar, _totalBar;
    Text _totalLabel, _verdict;

    protected override void Build()
    {
        BuildDrift();
        BuildMiddle();
        Refresh();
    }

    void BuildDrift()
    {
        var card = LabUI.Card(Root, "D", "Two owners, one transform", 0, 0, W, 428);

        LabUI.Label(card, "big",
            "Root motion is not a setting that makes movement nicer. It is an answer to <b>who writes to the " +
            "transform</b> - and if two things answer it, they both write.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 740, 68);

        _rootChip   = LabUI.Chip(card, "Apply Root Motion", 28, LabUI.CardTop + 84f, 260, 46, LabTheme.Violet,
                                 () => { _rootOn = !_rootOn; Refresh(); }, 16);
        _scriptChip = LabUI.Chip(card, "transform.position +=", 304, LabUI.CardTop + 84f, 260, 46, LabTheme.Blue,
                                 () => { _scriptOn = !_scriptOn; Refresh(); }, 16);

        float tw = 740f;
        Track(card, LabUI.CardTop + 152f, tw, "ROOT MOTION CONTRIBUTES", LabTheme.Violet, out _rootBar);
        Track(card, LabUI.CardTop + 212f, tw, "THE SCRIPT CONTRIBUTES", LabTheme.Blue, out _scriptBar);
        LabUI.Hairline(card, 28, LabUI.CardTop + 266f, tw);
        Track(card, LabUI.CardTop + 280f, tw, "WHAT THE CHARACTER ACTUALLY DOES", LabTheme.Amber, out _totalBar);

        _totalLabel = LabUI.Label(card, "t", "", 30, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(800, LabUI.CardTop + 84f, 400, 40);
        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(800, LabUI.CardTop + 130f, W - 856, 200);
    }

    void Track(Transform card, float y, float w, string label, Color c, out Image bar)
    {
        LabUI.Label(card, "k", label, LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, y, w, 18);
        LabUI.Box(card, "tr", LabTheme.Surface2).At(28, y + 22, w, 22);
        bar = LabUI.Box(card, "b", c).At(28, y + 22, 4, 22);
    }

    void BuildMiddle()
    {
        var card = LabUI.Card(Root, "M", "The middle road, when you genuinely want both", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#97A6BE>// Runs instead of Unity applying root motion itself.</color>\n" +
            "<color=#97A6BE>// You are handed the animation's own delta, and you decide.</color>\n" +
            "void OnAnimatorMove()\n" +
            "{\n" +
            "    Vector3 delta = animator.deltaPosition;      <color=#97A6BE>// what the clip wants</color>\n" +
            "    delta.y = 0f;                                 <color=#97A6BE>// gravity is mine</color>\n" +
            "    controller.Move(delta + externalVelocity * Time.deltaTime);\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 820, 190);

        LabUI.Label(card, "b",
            "This is the arrangement most third-person action games end up with: the animation supplies the horizontal " +
            "movement, so attacks and dodges land exactly where they were drawn to, and the code still owns gravity, " +
            "knockback and anything the animator could not have known about.\n\n" +
            "Note that it is still <b>one</b> owner. OnAnimatorMove does not let both write - it lets you read what " +
            "the animation wanted and decide what to do with it.",
            LabTheme.Body, LabTheme.InkMid).At(880, LabUI.CardTop, W - 936, 230);
    }

    void Refresh()
    {
        _rootChip.SetSelected(_rootOn);
        _scriptChip.SetSelected(_scriptOn);

        float w = 740f;
        float r = _rootOn ? 0.5f : 0f;
        float s = _scriptOn ? 0.5f : 0f;
        float total = r + s;

        _rootBar.At(28, LabUI.CardTop + 174f, Mathf.Max(4f, w * r), 22);
        _scriptBar.At(28, LabUI.CardTop + 234f, Mathf.Max(4f, w * s), 22);
        _totalBar.At(28, LabUI.CardTop + 302f, Mathf.Max(4f, w * Mathf.Min(1f, total)), 22);
        _totalBar.color = total > 0.75f ? LabTheme.Red : total > 0.25f ? LabTheme.Green : LabTheme.InkDim;

        if (_rootOn && _scriptOn)
        {
            _totalLabel.text = "2x speed, and drifting";
            _totalLabel.color = LabTheme.Red;
            _verdict.text =
                LabTheme.Tag(LabTheme.Red) + "<b>Both are writing.</b></color>  The character travels about twice as " +
                "far as either one intended, and any difference in direction between them shows up as a slow sideways " +
                "drift.\n\n" +
                "This is the bug that gets reported as \"the character feels wrong\" rather than as a movement bug, " +
                "because nothing is obviously broken - it is just consistently a bit too much.\n\n" +
                "It is also easy to end up here by accident: root motion is on by default on a humanoid Animator, so " +
                "adding movement code to a character somebody else set up is enough.";
        }
        else if (_rootOn)
        {
            _totalLabel.text = "The animation drives";
            _totalLabel.color = LabTheme.Violet;
            _verdict.text =
                "One owner. The clip decides how far the character travels, so the feet always match the ground.\n\n" +
                "What you give up is a speed you can change from code. If the design needs a haste power-up or a " +
                "slow field, this is the wrong side of the switch.";
        }
        else if (_scriptOn)
        {
            _totalLabel.text = "The script drives";
            _totalLabel.color = LabTheme.Blue;
            _verdict.text =
                "One owner. Position is a number you control, which is what shooters, platformers and anything " +
                "networked want.\n\n" +
                "The price is foot sliding whenever the code's speed and the clip's speed disagree - which is the " +
                "first tab.";
        }
        else
        {
            _totalLabel.text = "Nothing moves";
            _totalLabel.color = LabTheme.InkDim;
            _verdict.text =
                "Root motion off and no movement code. The clip plays on the spot and the character stays where it " +
                "is - which, incidentally, is exactly what an in-place animation looks like before you write the " +
                "controller.";
        }
    }
}
