using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - every MonoBehaviour is really two objects joined by a pointer.
///
/// The three buttons do the real thing: `new`, `AddComponent` and `Destroy`.
/// The diagram just reports which half currently exists.
/// </summary>
public class Q4HalvesPanel : LabPanel
{
    public override string TabName { get { return "Two halves"; } }

    enum State { Empty, NewOnly, Both, Destroyed }
    State _state = State.Empty;

    GameObject _go;
    Q4Probe _comp;
    Q4Probe _newed;

    Image _leftBox, _rightBox, _leftBadge, _rightBadge;
    Text  _leftBadgeText, _rightBadgeText, _status;
    Image _wireFull, _wireL, _wireR, _wireBreak;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Halves", "Every MonoBehaviour is two objects", 0, 0, W, 470);
        LabUI.CardNote(card, "the buttons below really call new, AddComponent and Destroy");

        LabUI.Label(card, "hl", "THE C# HALF   -   MANAGED", LabTheme.Caption, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(190, LabUI.CardTop, 560, 20);
        LabUI.Label(card, "hr", "THE NATIVE HALF   -   C++ ENGINE", LabTheme.Caption, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(1040, LabUI.CardTop, 560, 20);

        _leftBox  = Half(card, 190,  "Enemy   (script object)",
                         "Your script instance - its fields, its methods, and the reference you hold in a variable. " +
                         "The garbage collector owns this half.", out _leftBadge, out _leftBadgeText);
        _rightBox = Half(card, 1040, "GameObject + Transform",
                         "The real engine data - transform, renderer, the entry in Unity's update lists. " +
                         "Destroy() owns this half.", out _rightBadge, out _rightBadgeText);

        // the pointer between them
        _wireFull  = LabUI.Box(card, "wire",  LabTheme.Green).At(750, 192, 290, 5);
        _wireL     = LabUI.Box(card, "wireL", LabTheme.Red).At(750, 192, 108, 5);
        _wireR     = LabUI.Box(card, "wireR", LabTheme.Red).At(932, 192, 108, 5);
        _wireBreak = LabUI.Round(card, "brk",   LabTheme.Red.A(0.22f), 8).At(866, 178, 34, 34);
        LabUI.Label(_wireBreak.transform, "x", "X", 17, LabTheme.Red, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        LabUI.Label(card, "cl", "freed by the garbage collector, once nothing references it",
                    14, LabTheme.InkDim).At(190, 300, 560, 44);
        LabUI.Label(card, "cr", "freed by Destroy(), at the end of the frame",
                    14, LabTheme.InkDim).At(1040, 300, 560, 44);

        LabUI.Chip(card, "new Enemy()",           190,  360, 250, 42, LabTheme.Red,    DoNew,       16).AsAction();
        LabUI.Chip(card, "AddComponent<Enemy>()", 456,  360, 310, 42, LabTheme.Green,  DoAdd,       16).AsAction();
        LabUI.Chip(card, "Destroy(enemy)",        782,  360, 250, 42, LabTheme.Amber,  DoDestroy,   16).AsAction();
        LabUI.Chip(card, "Reset",                 1048, 360, 160, 42, LabTheme.Ink,    DoReset,     16).AsAction();

        _status = LabUI.Label(card, "st", "", 17, LabTheme.InkMid).At(190, 414, 1410, 46);

        BuildAdvice();
        Refresh();
    }

    Image Half(Transform card, float x, string title, string body, out Image badge, out Text badgeText)
    {
        var box = LabUI.Round(card, "box", LabTheme.Surface2, 12).At(x, 100, 560, 190);

        LabUI.Label(box.transform, "t", title, 20, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(24, 20, 512, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid)
            .At(24, 56, 512, 80);

        badge = LabUI.Round(box.transform, "badge", LabTheme.InkDim.A(0.18f), 8).At(24, 142, 190, 32);
        badgeText = LabUI.Label(badge.transform, "bt", "", 14, LabTheme.InkDim,
                                TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
        return box;
    }

    void BuildAdvice()
    {
        var card = LabUI.Card(Root, "Advice", "So what do you write instead", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "<b>new</b> only ever builds the C# half. There is no native object behind it, so Unity never calls " +
            "Update on it, it has no transform, and it is not in the scene. Unity logs an error the moment you try.\n\n" +
            "<b>Destroy</b> is the mirror image: it kills the native half immediately (at the end of the frame) " +
            "while your C# reference stays perfectly alive in the variable that holds it. The wire snaps; the box " +
            "on the left does not disappear.\n\n" +
            "That gap between the two halves is the whole reason for the next section.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 190);

        LabUI.Label(card, "code",
            "<color=#FB7185>// wrong - only the C# half exists</color>\n" +
            "Enemy e = new Enemy();\n\n" +
            "<color=#4ADE80>// right - both halves, on an object in the scene</color>\n" +
            "Enemy e = go.AddComponent<Enemy>();\n" +
            "Enemy e = Instantiate(prefab).GetComponent<Enemy>();\n\n" +
            "<color=#97A6BE>// a plain C# class that is NOT a MonoBehaviour\n" +
            "// is perfectly fine to new - it has no native half at all</color>\n" +
            "var stats = new DamageTable();",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 190);
    }

    // =========================================================================
    void DoNew()
    {
        DoReset();
        try
        {
            // Unity logs an error here on purpose - look at the Console.
            _newed = new Q4Probe();
        }
        catch (System.Exception) { _newed = null; }
        _state = State.NewOnly;
        Refresh();
    }

    void DoAdd()
    {
        DoReset();
        _go = new GameObject("Enemy");
        _comp = _go.AddComponent<Q4Probe>();
        _state = State.Both;
        Refresh();
    }

    void DoDestroy()
    {
        if (_state != State.Both) return;
        Object.Destroy(_go);
        _state = State.Destroyed;
        Refresh();
    }

    void DoReset()
    {
        if (_go != null) Object.Destroy(_go);
        _go = null;
        _comp = null;
        _newed = null;
        _state = State.Empty;
        Refresh();
    }

    public override void OnShow() { DoReset(); }

    // =========================================================================
    void Refresh()
    {
        bool leftAlive  = _state == State.NewOnly || _state == State.Both || _state == State.Destroyed;
        bool rightAlive = _state == State.Both;

        Paint(_leftBox,  _leftBadge,  _leftBadgeText,  leftAlive,
              leftAlive ? "C# object alive" : "not created", LabTheme.Blue);

        string rightLabel = _state == State.NewOnly   ? "never created"
                          : _state == State.Destroyed ? "destroyed"
                          : rightAlive                ? "native object alive"
                          : "not created";
        Paint(_rightBox, _rightBadge, _rightBadgeText, rightAlive, rightLabel, LabTheme.Amber);

        bool joined = _state == State.Both;
        bool broken = _state == State.Destroyed;
        _wireFull.gameObject.SetActive(joined);
        _wireL.gameObject.SetActive(broken);
        _wireR.gameObject.SetActive(broken);
        _wireBreak.gameObject.SetActive(broken);

        switch (_state)
        {
            case State.Empty:
                _status.text = "Nothing exists yet. Press a button.";
                break;
            case State.NewOnly:
                _status.text = LabTheme.Tag(LabTheme.Red) +
                    "new gave you half an object.</color>  There is no native GameObject behind it, so no Update, " +
                    "no transform, nothing in the scene - and Unity has just logged an error in the Console.";
                break;
            case State.Both:
                _status.text = LabTheme.Tag(LabTheme.Green) +
                    "Both halves exist and the pointer joins them.</color>  This object is in the Hierarchy right now - " +
                    "go and look for \"Enemy\".";
                break;
            case State.Destroyed:
                _status.text = LabTheme.Tag(LabTheme.Amber) +
                    "Destroy killed the native half only.</color>  Your C# reference is still sitting in the variable, " +
                    "pointing at nothing. That is exactly the object the next section calls a fake null.";
                break;
        }
    }

    void Paint(Image box, Image badge, Text badgeText, bool alive, string label, Color accent)
    {
        box.color = alive ? accent.A(0.13f) : LabTheme.Surface2;
        badge.color = alive ? accent.A(0.22f) : LabTheme.Red.A(0.16f);
        badgeText.text = label;
        badgeText.color = alive ? accent : LabTheme.Red;
    }
}
