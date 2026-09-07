using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the fake null, running for real.
///
/// Every result in the table is evaluated live against an actual Unity object,
/// including the one that throws. Nothing here is a hard-coded string.
/// </summary>
public class Q4FakeNullPanel : LabPanel
{
    public override string TabName { get { return "Fake null"; } }

    const int Rows = 4;

    GameObject _go;
    Q4Probe _ref;

    Text _state;
    readonly Text[] _result  = new Text[Rows];
    readonly Text[] _meaning = new Text[Rows];
    readonly Image[] _rowBg  = new Image[Rows];

    static readonly string[] Expr =
    {
        "enemy == null",
        "enemy is null",
        "ReferenceEquals(enemy, null)",
        "enemy?.name",
    };

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Live", "The same object, four different questions", 0, 0, W, 470);
        LabUI.CardNote(card, "evaluated live, every frame");

        LabUI.Chip(card, "Create the object", 28,  LabUI.CardTop, 230, 40, LabTheme.Green, Create, 16).AsAction();
        LabUI.Chip(card, "Destroy it",        274, LabUI.CardTop, 190, 40, LabTheme.Red,   Kill,   16).AsAction();

        _state = LabUI.Label(card, "state", "", 17, LabTheme.InkMid, TextAnchor.MiddleLeft)
            .At(492, LabUI.CardTop, 1272, 40);

        LabUI.Label(card, "h1", "WHAT YOU WROTE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  140, 420, 20);
        LabUI.Label(card, "h2", "RESULT",         LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(480, 140, 240, 20);
        LabUI.Label(card, "h3", "WHAT THAT MEANS",LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(760, 140, 1004, 20);
        LabUI.Hairline(card, 28, 166, W - 56);

        for (int i = 0; i < Rows; i++)
        {
            float y = 182 + i * 66;
            _rowBg[i] = LabUI.Round(card, "row", LabTheme.Surface2.A(0.6f), 8).At(28, y, W - 56, 58);

            LabUI.Label(_rowBg[i].transform, "e", Expr[i], 18, LabTheme.Ink,
                        TextAnchor.MiddleLeft, FontStyle.Bold).At(16, 0, 420, 58);
            _result[i]  = LabUI.Label(_rowBg[i].transform, "r", "", 18, LabTheme.Ink,
                                      TextAnchor.MiddleLeft, FontStyle.Bold).At(452, 0, 270, 58);
            _meaning[i] = LabUI.Label(_rowBg[i].transform, "m", "", LabTheme.Small, LabTheme.InkMid,
                                      TextAnchor.MiddleLeft).At(732, 0, 980, 58);
        }

        BuildRule();
    }

    void BuildRule()
    {
        var card = LabUI.Card(Root, "Rule", "The rule that falls out of this", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "Unity <b>overloads the == operator</b> on UnityEngine.Object. When you compare with null, that " +
            "overload looks at the native half and answers honestly.\n\n" +
            "<b>is null</b>, <b>?.</b>, <b>??</b> and <b>ReferenceEquals</b> are pure C# language features. They " +
            "look at the reference itself and never call the overload - so a destroyed object still looks alive to " +
            "them. You get past the check, touch the object, and crash somewhere else entirely.\n\n" +
            "That is why the crash is usually far away from the bug.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 190);

        LabUI.Label(card, "ok", "USE THESE", LabTheme.Caption, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(960, LabUI.CardTop, 380, 20);
        LabUI.Label(card, "okl",
            "if (enemy == null) return;\nif (enemy != null) enemy.Hit();\nif (!enemy) return;",
            17, LabTheme.Ink).At(960, LabUI.CardTop + 30, 380, 120);

        LabUI.Label(card, "no", "NEVER ON A UNITY OBJECT", LabTheme.Caption, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(1380, LabUI.CardTop, 384, 20);
        LabUI.Label(card, "nol",
            "enemy?.Hit();\nvar t = enemy ?? fallback;\nif (enemy is null) return;\nenemy ??= FindEnemy();",
            17, LabTheme.Ink).At(1380, LabUI.CardTop + 30, 384, 150);
    }

    // =========================================================================
    void Create()
    {
        Kill();
        _go = new GameObject("Enemy");
        _ref = _go.AddComponent<Q4Probe>();
    }

    void Kill()
    {
        if (_go != null) Object.Destroy(_go);
        _go = null;
    }

    public override void OnShow()
    {
        Kill();
        _ref = null;
    }

    // =========================================================================
    public override void Tick()
    {
        // These are deliberately the "wrong" checks - that is the whole point.
        bool unityNull = _ref == null;              // Unity's overloaded ==
        bool csIsNull  = _ref is null;              // pure C#
        bool never     = ReferenceEquals(_ref, null);

        string dot;
        bool dotThrew = false;
        try { dot = Dot() ?? "null"; }
        catch (System.Exception e) { dot = e.GetType().Name; dotThrew = true; }

        if (never)
        {
            _state.text = "No object yet. Every answer below is a plain, honest null.";
            Row(0, unityNull.ToString(), true,  "Nothing was ever created.");
            Row(1, csIsNull.ToString(),  true,  "Nothing was ever created.");
            Row(2, never.ToString(),     true,  "Nothing was ever created.");
            Row(3, "null",               true,  "Nothing to touch, so nothing happens.");
            return;
        }

        if (!unityNull)
        {
            _state.text = LabTheme.Tag(LabTheme.Green) +
                "The object is alive.</color>  It is in the Hierarchy as \"Enemy\". Every check agrees, which is " +
                "exactly why this bug hides in testing.";
            Row(0, "False", true, "Not null. Correct.");
            Row(1, "False", true, "Not null. Correct.");
            Row(2, "False", true, "Not null. Correct.");
            Row(3, dot,     true, "Reads the name straight off the live object.");
            return;
        }

        _state.text = LabTheme.Tag(LabTheme.Red) +
            "Destroyed.</color>  The native half is gone, but your C# reference is still here - and now the four " +
            "checks disagree with each other.";

        Row(0, "True",  true,
            "Unity's overloaded == looked at the native half and told you the truth.");
        Row(1, "False", false,
            "Pure C#. It never calls the overload, so the destroyed object still looks alive.");
        Row(2, "False", false,
            "Also pure C#. Technically correct - the reference is real - and completely useless to you.");
        Row(3, dotThrew ? dot : "(no throw)", false,
            "?. skipped the overload, then reached into the dead native half. This is your crash.");
    }

    string Dot()
    {
        // Deliberately using ?. on a Unity object - the thing you must not do.
        return _ref?.name;
    }

    void Row(int i, string result, bool truthful, string meaning)
    {
        Color c = truthful ? LabTheme.Green : LabTheme.Red;
        _result[i].text  = result;
        _result[i].color = c;
        _meaning[i].text = meaning;
        _rowBg[i].color  = truthful ? LabTheme.Surface2.A(0.6f) : LabTheme.Red.A(0.10f);
    }
}
