using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - copy a struct and copy a class, change the copy, and read both
/// back. The values shown are the real ones.
/// </summary>
public class Q51CopyPanel : LabPanel
{
    public override string TabName { get { return "Copy one of each"; } }

    Q51Point _sa, _sb;
    Q51Node  _ca, _cb;
    bool _done;

    Text _structA, _structB, _classA, _classB, _verdict;

    protected override void Build()
    {
        BuildDemo();
        BuildWhy();
        Reset();
    }

    void BuildDemo()
    {
        var card = LabUI.Card(Root, "D", "The same three lines, on a struct and on a class", 0, 0, W, 452);

        LabUI.Chip(card, "b = a;   then   b.x = 9;", 28, LabUI.CardTop, 300, 46, LabTheme.Blue, Run).AsAction();
        LabUI.Chip(card, "Start over", 344, LabUI.CardTop, 170, 46, LabTheme.InkDim, Reset).AsAction();

        float cw = (W - 56f - 24f) / 2f;

        var s = LabUI.Round(card, "S", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop + 66f, cw, 268);
        LabUI.Box(s.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(s.transform, "n", "struct Q51Point", 22, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(s.transform, "c", "Q51Point a = new Q51Point(1, 2);\nQ51Point b = a;\nb.x = 9;",
                    16, LabTheme.InkMid).At(24, 58, cw - 48, 76);
        _structA = Value(s.transform, 24, 144, cw - 48, "a  IS NOW");
        _structB = Value(s.transform, 24, 200, cw - 48, "b  IS NOW");

        var c = LabUI.Round(card, "C", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop + 66f, cw, 268);
        LabUI.Box(c.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(c.transform, "n", "class Q51Node", 22, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(c.transform, "c", "Q51Node a = new Q51Node(1, 2);\nQ51Node b = a;\nb.x = 9;",
                    16, LabTheme.InkMid).At(24, 58, cw - 48, 76);
        _classA = Value(c.transform, 24, 144, cw - 48, "a  IS NOW");
        _classB = Value(c.transform, 24, 200, cw - 48, "b  IS NOW");

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 372, W - 56, 66);
    }

    Text Value(Transform parent, float x, float y, float w, string kicker)
    {
        LabUI.Label(parent, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(x, y, w, 18);
        return LabUI.Label(parent, "v", "-", 30, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, y + 20, w, 38);
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "W", "Why Unity made each choice", 0, 476, W, 304);

        LabUI.Label(card, "h1", "TYPE",     LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 420, 18);
        LabUI.Label(card, "h2", "WHICH",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(468, LabUI.CardTop, 160, 18);
        LabUI.Label(card, "h3", "AND WHY",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(648, LabUI.CardTop, W - 704, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green, "Vector3, Quaternion, Color", "struct",
            "Twelve to sixteen bytes, created hundreds of thousands of times. On the heap, every position calculation would be an allocation and the collector would run constantly.");
        Row(card, 178, LabTheme.Amber, "Transform, GameObject, Rigidbody", "class",
            "These are identities. There is one Transform for that object in the scene, and copying it would mean nothing - it is also tied to an object on the C++ side.");
        Row(card, 248, LabTheme.Green, "RaycastHit, ContactPoint", "struct",
            "Hundreds a frame, so zero allocation is the requirement - which is also where RaycastNonAlloc comes from.");
    }

    void Row(Transform card, float y, Color c, string name, string which, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 48);
        LabUI.Label(card, "n", name,  18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 420, 48);
        LabUI.Label(card, "w", which, 19, c,            TextAnchor.UpperLeft, FontStyle.Bold).At(468, y, 160, 26);
        LabUI.Label(card, "y", why,   16, LabTheme.InkMid).At(648, y, W - 704, 56);
    }

    void Reset()
    {
        _sa = new Q51Point(1, 2);
        _sb = _sa;
        _ca = new Q51Node(1, 2);
        _cb = _ca;
        _done = false;
        Refresh();
    }

    void Run()
    {
        _sb = _sa;      // a copy of the data
        _sb.x = 9;

        _cb = _ca;      // a copy of the address
        _cb.x = 9;

        _done = true;
        Refresh();
    }

    void Refresh()
    {
        _structA.text = _sa.ToString();
        _structB.text = _sb.ToString();
        _classA.text  = _ca.ToString();
        _classB.text  = _cb.ToString();

        _structA.color = LabTheme.Green;
        _structB.color = LabTheme.Green;
        _classA.color  = _done ? LabTheme.Red : LabTheme.Ink;
        _classB.color  = _done ? LabTheme.Red : LabTheme.Ink;

        _verdict.text = !_done
            ? "Press the button. Both start at (1, 2), and both get the same three lines run on them."
            : LabTheme.Tag(LabTheme.Green) + "<b>The struct's a is untouched.</b></color>  b got a copy of the " +
              "data, so changing it changed nothing else.\n\n" +
              LabTheme.Tag(LabTheme.Red) + "<b>The class's a changed too.</b></color>  b got a copy of the " +
              "address, and there is only one object at that address. This is the photocopy against the key to the " +
              "cupboard, and every other difference between the two follows from it.";
    }
}
