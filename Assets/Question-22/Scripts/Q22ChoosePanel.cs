using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the decision, driven by the only two questions that decide it.
/// </summary>
public class Q22ChoosePanel : LabPanel
{
    public override string TabName { get { return "Choosing, in two questions"; } }

    static readonly string[] Targets =
        { "Phone or Quest", "PC and console", "An existing project" };
    static readonly string[] Goals =
        { "Ship it, on a budget", "Photoreal lighting", "Stylised or 2D" };

    readonly LabChip[] _targetChips = new LabChip[3];
    readonly LabChip[] _goalChips   = new LabChip[3];
    int _target = 0, _goal = 0;

    Text _answer, _because, _caveat;
    Image _accent;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Q", "Two questions, and the answer falls out", 0, 0, W, 300);

        LabUI.Label(card, "q1", "1.  WHAT WILL IT RUN ON?", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 500, 18);
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            _targetChips[i] = LabUI.Chip(card, Targets[i], 28 + i * 268f, LabUI.CardTop + 26f, 254, 46,
                                         LabTheme.Blue, () => { _target = k; Refresh(); }, 17);
        }

        LabUI.Label(card, "q2", "2.  WHAT ARE YOU OPTIMISING FOR?", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 96f, 500, 18);
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            _goalChips[i] = LabUI.Chip(card, Goals[i], 28 + i * 268f, LabUI.CardTop + 122f, 254, 46,
                                       LabTheme.Amber, () => { _goal = k; Refresh(); }, 17);
        }

        LabUI.Label(card, "note",
            "There is no third question. Everything else - Shader Graph, volumetrics, how modern it looks - follows " +
            "from these two, and an interviewer is listening for whether you decide from the device or from the trend.",
            LabTheme.Small, LabTheme.InkDim).At(840, LabUI.CardTop + 26f, W - 896, 90);

        var answer = LabUI.Card(Root, "A", "The answer", 0, 324, W, 456);
        _accent = LabUI.Box(answer, "acc", LabTheme.Green).At(0, 0, W, 3);
        _answer  = LabUI.Label(answer, "a", "", 54, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 560, 70);
        _because = LabUI.Label(answer, "b", "", LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 560, 220);
        _caveat  = LabUI.Label(answer, "c", "", LabTheme.Body, LabTheme.InkMid).At(620, LabUI.CardTop, W - 676, 320);

        Refresh();
    }

    void Refresh()
    {
        for (int i = 0; i < 3; i++)
        {
            _targetChips[i].SetSelected(i == _target);
            _goalChips[i].SetSelected(i == _goal);
        }

        string name; Color c; string why; string caveat;

        if (_target == 2)
        {
            name = "Stay put";
            c = LabTheme.InkDim;
            why = "Whatever it is on now. Porting a working project to a new pipeline buys you nothing a player can " +
                  "see, and costs every material, every custom shader and the whole lighting setup.";
            caveat = "<b>The exception</b>\n\nYou are already rewriting the art anyway, or you are stuck on Built-in " +
                     "and need something only URP has - a Renderer Feature, Shader Graph, the SRP Batcher. Then it is " +
                     "a real project with a real schedule, not an afternoon.\n\n" +
                     "The upgrade tools convert the easy materials. They do not convert your custom shaders, and they " +
                     "do not relight the game.";
        }
        else if (_target == 0)
        {
            name = "URP";
            c = LabTheme.Green;
            why = _goal == 1
                ? "Still URP. HDRP does not run on mobile or on Quest - there is no trade-off to weigh here, the " +
                  "option simply is not available. You get your look from art direction, baked lighting and a good " +
                  "post stack instead."
                : "It is built for this. Light enough for a phone, and the things you will actually reach for - " +
                  "Shader Graph, the SRP Batcher, Renderer Features - all come with it.";
            caveat = "<b>What you get on day one</b>\n\n" +
                     "The <b>SRP Batcher</b>, which cuts the per-draw material cost without you doing anything.\n\n" +
                     "<b>Shader Graph</b>, so shader work stops being a specialism.\n\n" +
                     "<b>Renderer Features</b> - your own pass, dropped into the middle of the pipeline. Outlines, " +
                     "enemies visible through walls, screen distortion. On Built-in these were camera hacks.";
        }
        else if (_goal == 1)
        {
            name = "HDRP";
            c = LabTheme.Violet;
            why = "Photoreal on hardware that can afford it is the one case HDRP is genuinely for. Real-world " +
                  "lighting units, volumetrics and ray tracing are not things you bolt onto URP afterwards.";
            caveat = "<b>What you are signing up for</b>\n\n" +
                     "Mobile is off the table permanently, so if a Switch or a phone port is even a maybe, this is " +
                     "the wrong answer.\n\n" +
                     "The team has to learn physical lighting units, and the frame budget starts much fuller.\n\n" +
                     "Say the trade-off out loud in an interview. Naming HDRP without naming its cost reads as " +
                     "having heard of it rather than shipped on it.";
        }
        else
        {
            name = "URP";
            c = LabTheme.Green;
            why = _goal == 0
                ? "On PC and console you could afford HDRP, but you would be paying for lighting fidelity you are not " +
                  "selling. URP ships sooner and leaves the frame budget to gameplay."
                : "A stylised or 2D look does not want physically correct lighting - it wants control. URP with " +
                  "Shader Graph and a Renderer Feature or two gives you exactly that, on any machine.";
            caveat = "<b>The honest version of this answer</b>\n\n" +
                     "HDRP is not the more advanced choice, it is the more specific one. It is right when the look " +
                     "is the product.\n\n" +
                     "If what you are making is a game rather than a render, URP is almost always the answer on " +
                     "any platform - and it is the one that stays true if the target list grows later.";
        }

        _answer.text = name;
        _answer.color = c;
        _accent.color = c;
        _because.text = why;
        _caveat.text = caveat;
    }
}
