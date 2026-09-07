using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the compile error everybody meets, demonstrated by doing the
/// same thing to a real Transform in the two ways.
/// </summary>
public class Q51ErrorPanel : LabPanel
{
    public override string TabName { get { return "The error everybody hits"; } }

    GameObject _probe;
    Text _pos, _verdict;

    protected override void Build()
    {
        BuildError();
        BuildLive();
    }

    void BuildError()
    {
        var card = LabUI.Card(Root, "E", "transform.position.x = 5f;  does not compile", 0, 0, W, 396);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 172);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "k", "ERROR CS1612", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(a.transform, "c", "transform.position.x = 5f;", 20, LabTheme.InkMid).At(24, 48, cw - 48, 34);
        LabUI.Label(a.transform, "b",
            "\"Cannot modify the return value because it is not a variable.\"",
            LabTheme.Small, LabTheme.InkDim).At(24, 90, cw - 48, 64);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 172);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "k", "WHAT TO WRITE INSTEAD", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(b.transform, "c",
            "Vector3 p = transform.position;\np.x = 5f;\ntransform.position = p;",
            18, LabTheme.InkMid).At(24, 48, cw - 48, 100);

        LabUI.Label(card, "b",
            "<b>position is a property, not a field.</b>  Reading it calls a method that hands you back a Vector3 - " +
            "and because Vector3 is a struct, what you get is a copy.\n\n" +
            "So writing to that copy's x would change a temporary value and then throw it away. Nothing in the " +
            "scene would move, and nothing would tell you why.\n\n" +
            "C# refuses to compile it rather than let you write a line that silently does nothing - which is the " +
            "compiler doing you a considerable favour, even though it never feels like one at the time.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 190f, W - 56, 170);
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "On a real Transform", 0, 420, W, 360);

        LabUI.Chip(card, "Read a copy and change the copy", 28, LabUI.CardTop, 340, 46, LabTheme.Amber, ChangeCopy).AsAction();
        LabUI.Chip(card, "Set the whole Vector3 back", 384, LabUI.CardTop, 310, 46, LabTheme.Green, SetWhole).AsAction();
        LabUI.Chip(card, "Reset", 710, LabUI.CardTop, 140, 46, LabTheme.InkDim, ResetIt).AsAction();

        LabUI.Label(card, "pk", "THE TRANSFORM'S ACTUAL POSITION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 68f, 700, 18);
        _pos = LabUI.Label(card, "p", "-", 40, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 90f, 700, 54);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(28, LabUI.CardTop + 156f, W - 84, 130);
    }

    public override void OnShow()
    {
        if (_probe == null)
        {
            _probe = new GameObject("Q51 Probe");
            _probe.transform.position = new Vector3(0f, 0f, 400f);
        }
        Refresh();
    }

    void ChangeCopy()
    {
        if (_probe == null) return;
        // This is exactly what the illegal line would have done, if it were legal.
        Vector3 copy = _probe.transform.position;
        copy.x = 5f;
        // ...and then nothing is written back, which is the whole point.
        _verdict.text = LabTheme.Tag(LabTheme.Red) + "<b>Nothing moved.</b></color>\n\n" +
                        "The copy's x is 5 now. The Transform's is not, because the copy was never handed back.\n\n" +
                        "That is precisely the line C# refuses to compile - it would have looked like it worked and " +
                        "done nothing at all.";
        Refresh();
    }

    void SetWhole()
    {
        if (_probe == null) return;
        Vector3 p = _probe.transform.position;
        p.x = 5f;
        _probe.transform.position = p;
        _verdict.text = LabTheme.Tag(LabTheme.Green) + "<b>Moved.</b></color>\n\n" +
                        "Same three steps, with the third one actually present: read the copy, change the copy, " +
                        "assign the whole thing back.\n\n" +
                        "The assignment is what calls the setter, and the setter is what talks to the engine.";
        Refresh();
    }

    void ResetIt()
    {
        if (_probe == null) return;
        _probe.transform.position = new Vector3(0f, 0f, 400f);
        _verdict.text = "Back to the start. Try the left button, then the right one.";
        Refresh();
    }

    void Refresh()
    {
        if (_probe == null || _pos == null) return;
        Vector3 p = _probe.transform.position;
        _pos.text = "(" + p.x.ToString("0.0") + ", " + p.y.ToString("0.0") + ", " + p.z.ToString("0.0") + ")";
        _pos.color = Mathf.Abs(p.x - 5f) < 0.01f ? LabTheme.Green : LabTheme.Ink;
    }
}
