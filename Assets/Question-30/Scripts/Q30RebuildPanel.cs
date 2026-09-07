using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the unit of rebuild is the canvas. Change one element and the
/// whole canvas it lives in lights up.
/// </summary>
public class Q30RebuildPanel : LabPanel
{
    public override string TabName { get { return "The unit is the canvas"; } }

    const int Cols = 24, Rows = 8;
    const int Total = Cols * Rows;      // 192 elements

    int _canvases = 1;
    int _changed  = -1;                 // index of the element being written to

    readonly Image[] _cell = new Image[Total];
    Text _canvasLabel, _count, _verdict;

    static readonly Color[] Group =
    {
        default(Color), default(Color), default(Color), default(Color),
        default(Color), default(Color), default(Color), default(Color)
    };

    protected override void Build()
    {
        Group[0] = LabTheme.Blue;   Group[1] = LabTheme.Amber; Group[2] = LabTheme.Green;  Group[3] = LabTheme.Violet;
        Group[4] = LabTheme.Cyan;   Group[5] = LabTheme.Red;   Group[6] = LabTheme.Blue;   Group[7] = LabTheme.Green;

        BuildGrid();
        BuildControls();
        Refresh();
    }

    void BuildGrid()
    {
        var card = LabUI.Card(Root, "G", "One screen of UI, 192 elements", 0, 0, W, 400);
        LabUI.CardNote(card, "each square is one Image or Text");

        float gw = 1180f, cell = (gw - (Cols - 1) * 4f) / Cols;
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                int i = r * Cols + c;
                _cell[i] = LabUI.Round(card, "c", LabTheme.Surface2, 4)
                    .At(28 + c * (cell + 4f), LabUI.CardTop + 20f + r * (cell + 4f), cell, cell);
            }
        }

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(1240, LabUI.CardTop, W - 1296, 300);
    }

    void BuildControls()
    {
        var card = LabUI.Card(Root, "C", "Split the canvas and change one number", 0, 424, W, 356);

        _canvasLabel = LabUI.Label(card, "ck", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 640, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 640, 24, 1f, 8f, _canvases, LabTheme.Cyan,
                     v => { _canvases = Mathf.RoundToInt(v); Refresh(); });

        LabUI.Chip(card, "scoreText.text = \"1240\"", 28, LabUI.CardTop + 66f, 300, 46, LabTheme.Red,
                   () => { _changed = Random.Range(0, Total); Refresh(); }).AsAction();
        LabUI.Chip(card, "Nothing changed", 344, LabUI.CardTop + 66f, 220, 46, LabTheme.InkDim,
                   () => { _changed = -1; Refresh(); }).AsAction();

        LabUI.Label(card, "nk", "ELEMENTS REBUILT BY THAT ONE WRITE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 132f, 640, 18);
        _count = LabUI.Label(card, "n", "", 64, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 154f, 640, 80);

        LabUI.Label(card, "b",
            "<b>The rule that generates every UI performance problem in Unity</b>\n\n" +
            "When anything inside a canvas changes, the whole canvas rebuilds its mesh - not just the element that " +
            "changed. That is why one score text on a 200-element HUD can cost real milliseconds on a phone.\n\n" +
            "The fix follows straight from the rule. A sub-canvas rebuilds independently of its parent, so putting " +
            "the things that change on their own canvas confines the work to them.\n\n" +
            "In practice that is usually three canvases: the static background art that never changes, the numbers " +
            "that change constantly, and popups that appear and disappear.",
            LabTheme.Body, LabTheme.InkMid).At(720, LabUI.CardTop, W - 776, 280);
    }

    void Refresh()
    {
        int per = Mathf.CeilToInt(Total / (float)_canvases);
        _canvasLabel.text = _canvases + " CANVAS" + (_canvases == 1 ? "" : "ES") +
                            "   -   about " + per + " elements each";

        int changedGroup = _changed < 0 ? -1 : Mathf.Min(_canvases - 1, _changed / per);

        for (int i = 0; i < Total; i++)
        {
            int g = Mathf.Min(_canvases - 1, i / per);
            bool dirty = g == changedGroup;
            bool isTheOne = i == _changed;

            _cell[i].color = isTheOne ? LabTheme.Red
                           : dirty    ? Group[g % Group.Length].A(0.55f)
                                      : LabTheme.Surface2;
        }

        int rebuilt = _changed < 0 ? 0 : CountIn(changedGroup, per);
        _count.text = _changed < 0 ? "-" : rebuilt.ToString();
        _count.color = rebuilt > 100 ? LabTheme.Red : rebuilt > 40 ? LabTheme.Amber : LabTheme.Green;

        _verdict.text = _changed < 0
            ? "Press the button. One text element is written to, and the squares that light up are the ones whose " +
              "mesh has to be rebuilt because of it."
            : (_canvases == 1
                ? LabTheme.Tag(LabTheme.Red) + "<b>All " + rebuilt + " of them.</b></color>\n\n" +
                  "One canvas, so one unit of work - and it is the whole screen. Every image, every label, every " +
                  "border, re-meshed because a number went from 1239 to 1240.\n\n" +
                  "Drag the slider and watch the number fall."
                : LabTheme.Tag(rebuilt > 40 ? LabTheme.Amber : LabTheme.Green) + "<b>" + rebuilt +
                  " of " + Total + ".</b></color>\n\n" +
                  "The other canvases were not touched. Their meshes are still valid, so Unity leaves them alone.\n\n" +
                  "Note that the total element count has not changed at all - the same UI, drawn the same way. The " +
                  "only difference is where the boundaries are.");
    }

    int CountIn(int group, int per)
    {
        int n = 0;
        for (int i = 0; i < Total; i++)
            if (Mathf.Min(_canvases - 1, i / per) == group) n++;
        return n;
    }
}
