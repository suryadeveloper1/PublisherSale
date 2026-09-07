using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - who collides with whom.
///
/// Pick a setup for each object and the panel tells you which callbacks you get.
/// The whole matrix comes down to one rule: nothing happens unless at least one
/// side has a Rigidbody, and OnCollision needs a dynamic one.
/// </summary>
public class Q14MatrixPanel : LabPanel
{
    public override string TabName { get { return "Who collides"; } }

    static readonly string[] Kinds = { "Static collider", "Kinematic Rigidbody", "Dynamic Rigidbody" };
    static readonly Color[]  Tints = { LabTheme.Blue, LabTheme.Amber, LabTheme.Green };

    int _a = 0, _b = 0;
    readonly LabChip[] _aChips = new LabChip[3];
    readonly LabChip[] _bChips = new LabChip[3];

    Image _collBox, _trigBox, _objA, _objB;
    Text _collText, _trigText, _rule;
    float _t;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Pick", "Set both objects up and see what you get", 0, 0, W, 470);
        LabUI.CardNote(card, "the answer comes from one rule, not from memory");

        Picker(card, 28,  "OBJECT A", _aChips, i => { _a = i; Refresh(); });
        Picker(card, 400, "OBJECT B", _bChips, i => { _b = i; Refresh(); });

        // the two of them overlapping
        var arena = LabUI.Box(card, "ar", LabTheme.Bg).At(772, LabUI.CardTop, 420, 300);
        arena.gameObject.AddComponent<RectMask2D>();
        _objA = LabUI.Centered(arena.transform, "A", LabTheme.Blue, 10, -55, 0, 130, 130);
        LabUI.Label(_objA.transform, "al", "A", 24, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
        _objB = LabUI.Centered(arena.transform, "B", LabTheme.Blue, 10, 55, 0, 130, 130);
        LabUI.Label(_objB.transform, "bl", "B", 24, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        _collBox = LabUI.Round(card, "cb", LabTheme.Surface2, 12).At(1220, LabUI.CardTop, 544, 140);
        LabUI.Label(_collBox.transform, "k", "OnCollisionEnter", 20, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 400, 26);
        _collText = LabUI.Label(_collBox.transform, "v", "", 17, LabTheme.InkMid).At(24, 54, 496, 70);

        _trigBox = LabUI.Round(card, "tb", LabTheme.Surface2, 12).At(1220, 228, 544, 140);
        LabUI.Label(_trigBox.transform, "k", "OnTriggerEnter", 20, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 400, 26);
        _trigText = LabUI.Label(_trigBox.transform, "v", "", 17, LabTheme.InkMid).At(24, 54, 496, 70);

        _rule = LabUI.Label(card, "r", "", LabTheme.Body, LabTheme.InkMid).At(28, 390, W - 56, 60);

        BuildTable();
        Refresh();
    }

    void Picker(Transform card, float x, string title, LabChip[] chips, System.Action<int> pick)
    {
        LabUI.Label(card, "t", title, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(x, LabUI.CardTop, 340, 20);

        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            chips[i] = LabUI.Chip(card, Kinds[i], x, 96 + i * 62, 340, 52, Tints[i], () => pick(idx), 16);
        }
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "Matrix", "The whole matrix", 0, 494, W, 286);

        LabUI.Label(card, "h1", "OBJECT A", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 400, 20);
        LabUI.Label(card, "h2", "OBJECT B", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(460,  LabUI.CardTop, 400, 20);
        LabUI.Label(card, "h3", "WHAT YOU GET", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(900, LabUI.CardTop, 864, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        MRow(card, 104, "Static collider",    "Static collider",    LabTheme.Red,   "Nothing. Neither one can move, so Unity never even checks.");
        MRow(card, 140, "Static collider",    "Kinematic Rigidbody",LabTheme.Amber, "Trigger only.");
        MRow(card, 176, "Static collider",    "Dynamic Rigidbody",  LabTheme.Green, "Both.");
        MRow(card, 212, "Kinematic Rigidbody","Kinematic Rigidbody",LabTheme.Amber, "Trigger only.");
        MRow(card, 248, "Kinematic Rigidbody","Dynamic Rigidbody",  LabTheme.Green, "Both.");
    }

    void MRow(Transform card, float y, string a, string b, Color c, string result)
    {
        LabUI.Label(card, "a", a, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(28,  y, 420, 24);
        LabUI.Label(card, "b", b, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(460, y, 420, 24);
        LabUI.Label(card, "r", result, 16, c, TextAnchor.UpperLeft, FontStyle.Bold).At(900, y, 864, 24);
    }

    // =========================================================================
    void Refresh()
    {
        for (int i = 0; i < 3; i++)
        {
            _aChips[i].SetSelected(i == _a);
            _bChips[i].SetSelected(i == _b);
        }

        _objA.color = Tints[_a];
        _objB.color = Tints[_b];

        bool anyRigidbody = _a > 0 || _b > 0;
        bool anyDynamic   = _a == 2 || _b == 2;

        Set(_collBox, _collText, anyDynamic,
            anyDynamic ? "Fires. At least one side is a dynamic Rigidbody, which is what a real collision needs."
                       : anyRigidbody ? "Silent. A kinematic body moves, but it is not simulated - there is no collision response to report."
                                      : "Silent. Two static colliders are never even tested against each other.");

        Set(_trigBox, _trigText, anyRigidbody,
            anyRigidbody ? "Fires, as long as one of the colliders has isTrigger ticked. A trigger only needs something that moves."
                         : "Silent. Neither object can move, so nothing can ever enter anything.");

        _rule.text = anyRigidbody
            ? (anyDynamic
                ? LabTheme.Tag(LabTheme.Green) + "Both callbacks work here.</color>  This is the setup you want for anything that physically bumps into things."
                : LabTheme.Tag(LabTheme.Amber) + "Trigger yes, collision no.</color>  Triggers are the lenient one - a kinematic body is enough. Collisions are not.")
            : LabTheme.Tag(LabTheme.Red) + "Nothing will ever fire.</color>  This is the single most common cause of \"my trigger is not working\": no Rigidbody anywhere.";
    }

    void Set(Image box, Text txt, bool ok, string body)
    {
        box.color = ok ? LabTheme.Green.A(0.12f) : LabTheme.Red.A(0.10f);
        txt.text = (ok ? LabTheme.Tag(LabTheme.Green) + "<b>fires</b></color>   " : LabTheme.Tag(LabTheme.Red) + "<b>never fires</b></color>   ") + body;
    }

    public override void Tick()
    {
        // drift them together and apart so the overlap reads as contact
        _t += Time.deltaTime;
        float d = 55f + Mathf.Sin(_t * 1.4f) * 22f;
        ((RectTransform)_objA.transform).anchoredPosition = new Vector2(-d, 0f);
        ((RectTransform)_objB.transform).anchoredPosition = new Vector2( d, 0f);
    }
}
