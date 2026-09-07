using UnityEngine;
using UnityEngine.UI;

/// <summary>Section 1 - six questions, and what to listen for in the answers.</summary>
public class Q100AskPanel : LabPanel
{
    public override string TabName { get { return "Six worth asking"; } }

    int _selected;
    readonly LabChip[] _chips = new LabChip[6];
    Text _tells, _good, _worry;

    protected override void Build()
    {
        BuildList();
        BuildClose();
        Refresh();
    }

    void BuildList()
    {
        var card = LabUI.Card(Root, "L", "These ten minutes are the part where you are interviewing them",
                              0, 0, W, 540);
        LabUI.CardNote(card, "pick one to see what its answer tells you");

        for (int i = 0; i < Q100Questions.All.Length; i++)
        {
            int k = i;
            var a = Q100Questions.All[i];
            _chips[i] = LabUI.Chip(card, a.Question, 28, 76 + i * 74f, 900, 62,
                                   a.Tint, () => { _selected = k; Refresh(); }, 16);
        }

        float x = 968f, cw = W - 28f - x;

        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(x, 76, cw, 140);
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "k", "WHAT THE ANSWER TELLS YOU", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 18);
        _tells = LabUI.Label(box.transform, "v", "", 19, LabTheme.Ink, TextAnchor.UpperLeft).At(24, 54, cw - 48, 70);

        var g = LabUI.Round(card, "G", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(x, 232, cw, 150);
        LabUI.Box(g.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(g.transform, "k", "A GOOD ANSWER SOUNDS LIKE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 18);
        _good = LabUI.Label(g.transform, "v", "", 18, LabTheme.Green, TextAnchor.UpperLeft).At(24, 54, cw - 48, 80);

        var wbox = LabUI.Round(card, "W", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(x, 398, cw, 150);
        LabUI.Box(wbox.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(wbox.transform, "k", "AND A WORRYING ONE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 18);
        _worry = LabUI.Label(wbox.transform, "v", "", 18, LabTheme.Red, TextAnchor.UpperLeft).At(24, 54, cw - 48, 80);
    }

    void Refresh()
    {
        for (int i = 0; i < _chips.Length; i++) _chips[i].SetSelected(i == _selected);
        var a = Q100Questions.All[_selected];
        _tells.text = a.Tells;
        _good.text = a.Good;
        _worry.text = a.Worrying;
    }

    void BuildClose()
    {
        var card = LabUI.Card(Root, "C", "And one question that is worth more than the other six", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"You work on this team - what do you like most about it, and what would you change?\"",
            26, LabTheme.Violet).At(28, LabUI.CardTop, 1020, 50);

        LabUI.Label(card, "b",
            "<b>It is a question from one person to another</b>, and the answer tells you things no job description " +
            "ever will - including how safe they feel being honest with a stranger.\n\n" +
            "On the day you have two offers, you will remember which team answered this one properly.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 56f, 1020, 110);

        var box = LabUI.Round(card, "E", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 120);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "AND THE LAST LINE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "\"It was good to talk today - especially about [the thing you actually talked about]. I am genuinely " +
            "interested in this role.\"  Only say it if it is true. If it is, say it.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, bw - 48, 62);
    }
}
